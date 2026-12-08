#!/usr/bin/env bash
# Sarfiyum sunucu kurulumu (Ubuntu 22.04/24.04, x86_64). Root olarak çalıştırılır; tekrar
# çalıştırmak güvenlidir (idempotent) — eksik olanı tamamlar, var olana dokunmaz.
#
#   İlk kurulum:
#     sudo ./setup-server.sh --email <letsencrypt-eposta> --runner-token <github-runner-token>
#
#   DNS'i sonradan yönlendirilen domainlere sertifika almak için yeniden çalıştırmak yeterli:
#     sudo /opt/sarfiyum/setup-server.sh --email <eposta>
#
# Yaptıkları: Docker kurulumu, swap, Oracle Cloud iptables 80/443 izni, github-runner kullanıcısı,
# /opt/sarfiyum dizinleri, .env (SQL sa şifresi + JWT anahtarı üretir), Let's Encrypt sertifikaları,
# GitHub Actions self-hosted runner, günlük veritabanı yedeği (cron).
set -euo pipefail

DEPLOY_DIR=/opt/sarfiyum
RUNNER_USER=github-runner
RUNNER_DIR=/home/$RUNNER_USER/actions-runner
REPO_URL=https://github.com/yvzsylu/SarfiyumAPI
PUBLIC_IP="${PUBLIC_IP:-130.61.19.201}"
SRC="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

EMAIL=""
RUNNER_TOKEN=""
while [ $# -gt 0 ]; do
    case "$1" in
        --email)        EMAIL="$2"; shift 2 ;;
        --runner-token) RUNNER_TOKEN="$2"; shift 2 ;;
        *) echo "Bilinmeyen parametre: $1" >&2; exit 1 ;;
    esac
done

log()  { echo -e "\n==> $*"; }
warn() { echo "UYARI: $*" >&2; }
die()  { echo "HATA: $*" >&2; exit 1; }

[ "$(id -u)" -eq 0 ] || die "root olarak çalıştırın: sudo $0 ..."
[ -f "$SRC/domains.txt" ] || die "domains.txt bulunamadı; script deploy/ klasörüyle birlikte çalıştırılmalı."

# ---------------------------------------------------------------- 1. Ön kontroller
log "1/9 Sistem kontrolü"
ARCH="$(uname -m)"
[ "$ARCH" = "x86_64" ] || die "Mimari $ARCH. Microsoft SQL Server Docker imajı yalnızca x86_64 (amd64) destekler.
       Oracle Cloud'da AMD şekilli (ör. VM.Standard.E4.Flex / E5.Flex) bir instance gerekir."
MEM_MB=$(awk '/MemTotal/{print int($2/1024)}' /proc/meminfo)
echo "Mimari: $ARCH, RAM: ${MEM_MB} MB"
[ "$MEM_MB" -ge 2000 ] || die "SQL Server en az 2 GB RAM ister (mevcut ${MEM_MB} MB)."

# ---------------------------------------------------------------- 2. Paketler + Docker
log "2/9 Paketler ve Docker"
export DEBIAN_FRONTEND=noninteractive
apt-get update -y
apt-get install -y ca-certificates curl git jq rsync dnsutils certbot cron iptables-persistent
if ! command -v docker >/dev/null 2>&1; then
    curl -fsSL https://get.docker.com | sh
fi
systemctl enable --now docker
docker compose version >/dev/null || die "docker compose eklentisi yok."

# ---------------------------------------------------------------- 3. Swap
log "3/9 Swap"
if [ "$(swapon --show --noheadings | wc -l)" -eq 0 ]; then
    fallocate -l 4G /swapfile && chmod 600 /swapfile && mkswap /swapfile && swapon /swapfile
    grep -q '^/swapfile' /etc/fstab || echo '/swapfile none swap sw 0 0' >> /etc/fstab
    echo "4 GB swap oluşturuldu (Angular + .NET build sırasında bellek taşmasını önler)."
else
    echo "Swap zaten var."
fi

# ---------------------------------------------------------------- 4. Güvenlik duvarı
log "4/9 Güvenlik duvarı (80/443)"
# Oracle Cloud Ubuntu imajları iptables'ta 22 dışındaki her şeyi REJECT eder.
for port in 80 443; do
    if ! iptables -C INPUT -p tcp --dport "$port" -m state --state NEW -j ACCEPT 2>/dev/null; then
        reject_line=$(iptables -L INPUT --line-numbers -n | awk '/REJECT/{print $1; exit}')
        if [ -n "$reject_line" ]; then
            iptables -I INPUT "$reject_line" -p tcp --dport "$port" -m state --state NEW -j ACCEPT
        else
            iptables -A INPUT -p tcp --dport "$port" -m state --state NEW -j ACCEPT
        fi
    fi
done
netfilter-persistent save >/dev/null 2>&1 || true
if command -v ufw >/dev/null && ufw status | grep -q "Status: active"; then
    ufw allow 80/tcp; ufw allow 443/tcp
fi
echo "Not: Oracle Cloud konsolunda VCN Security List'e de 80 ve 443 için ingress kuralı eklenmeli."

# ---------------------------------------------------------------- 5. Kullanıcı + dizinler
log "5/9 Kullanıcı ve dizinler"
id "$RUNNER_USER" >/dev/null 2>&1 || useradd -m -s /bin/bash "$RUNNER_USER"
usermod -aG docker "$RUNNER_USER"

mkdir -p "$DEPLOY_DIR"/{nginx/snippets,nginx/sites-enabled,web,uploads/logos,backups}
install -m 644 "$SRC/domains.txt"              "$DEPLOY_DIR/domains.txt"
install -m 644 "$SRC/docker-compose.yml"       "$DEPLOY_DIR/docker-compose.yml"
install -m 644 "$SRC/nginx/nginx.conf"         "$DEPLOY_DIR/nginx/nginx.conf"
install -m 644 "$SRC/nginx/site.conf.template" "$DEPLOY_DIR/nginx/site.conf.template"
install -m 644 "$SRC/nginx/snippets/"*.conf    "$DEPLOY_DIR/nginx/snippets/"
for s in render-sites.sh backup-db.sh restore-db.sh setup-server.sh; do
    [ "$SRC/$s" -ef "$DEPLOY_DIR/$s" ] || install -m 755 "$SRC/$s" "$DEPLOY_DIR/$s"
done
[ -f "$DEPLOY_DIR/web/index.html" ] || echo '<!doctype html><meta charset="utf-8"><title>Sarfiyum</title><p>Kurulum devam ediyor.</p>' > "$DEPLOY_DIR/web/index.html"

chown -R "$RUNNER_USER:$RUNNER_USER" "$DEPLOY_DIR"
chown 10001:10001 "$DEPLOY_DIR/backups"   # mssql container kullanıcısı
chmod 770 "$DEPLOY_DIR/backups"

# ---------------------------------------------------------------- 6. .env (sırlar)
log "6/9 Sırlar (.env)"
ENV_FILE="$DEPLOY_DIR/.env"
if [ ! -f "$ENV_FILE" ]; then
    # SQL Server karmaşıklık kuralı: büyük + küçük harf + rakam. '$' içermemeli (compose değişkeni sanır).
    SA_PASS="Sf$(openssl rand -hex 12)Q9"
    JWT_KEY="$(openssl rand -hex 48)"
    SQL_MEM=$(( MEM_MB / 3 )); [ "$SQL_MEM" -gt 4096 ] && SQL_MEM=4096; [ "$SQL_MEM" -lt 1024 ] && SQL_MEM=1024
    cat > "$ENV_FILE" <<EOF
# Sarfiyum production sırları — git'e KOYMAYIN. Oluşturulma: $(date -Iseconds)
MSSQL_SA_PASSWORD=$SA_PASS
JWT_KEY=$JWT_KEY
MSSQL_MEMORY_LIMIT_MB=$SQL_MEM
EOF
    echo ".env oluşturuldu (SQL sa şifresi ve JWT anahtarı rastgele üretildi)."
else
    echo ".env zaten var, dokunulmadı."
fi
# Seed admin (yvzsylu) şifresi. Eski şifre git geçmişinde olduğu için app açılışta bunu uygular
# (AdminPasswordBootstrapper). Sonradan eklenen değişken olduğu için var olan .env'e de eklenir.
if ! grep -q "^SEED_ADMIN_PASSWORD=" "$ENV_FILE"; then
    echo "SEED_ADMIN_PASSWORD=Ad$(openssl rand -hex 10)Z7" >> "$ENV_FILE"
    echo "SEED_ADMIN_PASSWORD eklendi. Admin girişi için: sudo grep SEED_ADMIN_PASSWORD $ENV_FILE"
fi
chown "$RUNNER_USER:$RUNNER_USER" "$ENV_FILE"
chmod 600 "$ENV_FILE"

# ---------------------------------------------------------------- 7. Sertifikalar
log "7/9 Let's Encrypt sertifikaları"
CERTS_FILE="$DEPLOY_DIR/nginx/certs.txt"
: > "$CERTS_FILE.new"
while read -r line; do
    line="${line%%#*}"; [ -z "${line// }" ] && continue
    primary="${line%% *}"
    ok_names=()
    for name in $line; do
        resolved="$(dig +short A "$name" @1.1.1.1 | tail -1)"
        if [ "$resolved" = "$PUBLIC_IP" ]; then
            ok_names+=("$name")
        else
            warn "$name → '${resolved:-yok}' (beklenen $PUBLIC_IP). DNS yönlendirilince script'i yeniden çalıştırın."
        fi
    done
    if [ "${ok_names[0]:-}" != "$primary" ]; then
        if [ -f "/etc/letsencrypt/live/$primary/fullchain.pem" ]; then
            echo "$primary DNS'i bu sunucuyu göstermiyor ama mevcut sertifika korunuyor."
            echo "$line" | xargs >> "$CERTS_FILE.new"
        fi
        continue
    fi
    if [ -z "$EMAIL" ]; then
        if [ -f "/etc/letsencrypt/live/$primary/fullchain.pem" ]; then
            echo "${ok_names[*]}" >> "$CERTS_FILE.new"; continue
        fi
        warn "$primary için sertifika gerekiyor ama --email verilmedi; atlandı."
        continue
    fi
    args=()
    for n in "${ok_names[@]}"; do args+=(-d "$n"); done
    # Standalone: sertifika alınırken/yenilenirken nginx birkaç saniye durdurulur.
    # Hook'lar renewal yapılandırmasına kaydedilir; certbot.timer yenilemeyi otomatik yapar.
    if certbot certonly --standalone --non-interactive --agree-tos -m "$EMAIL" \
        --cert-name "$primary" "${args[@]}" --keep-until-expiring --expand \
        --pre-hook "docker stop sarfiyum_nginx >/dev/null 2>&1 || true" \
        --post-hook "docker start sarfiyum_nginx >/dev/null 2>&1 || true"; then
        echo "${ok_names[*]}" >> "$CERTS_FILE.new"
    else
        warn "$primary için sertifika alınamadı (Oracle Security List'te 80 açık mı?)."
    fi
done < "$DEPLOY_DIR/domains.txt"
mv "$CERTS_FILE.new" "$CERTS_FILE"
chown "$RUNNER_USER:$RUNNER_USER" "$CERTS_FILE"
sudo -u "$RUNNER_USER" bash "$DEPLOY_DIR/render-sites.sh" "$DEPLOY_DIR"
systemctl enable --now certbot.timer >/dev/null 2>&1 || true
if docker ps --format '{{.Names}}' | grep -qx sarfiyum_nginx; then
    docker exec sarfiyum_nginx nginx -t && docker exec sarfiyum_nginx nginx -s reload
fi

# ---------------------------------------------------------------- 8. GitHub Actions runner
log "8/9 GitHub Actions self-hosted runner"
if [ -f "$RUNNER_DIR/.runner" ]; then
    echo "Runner zaten kayıtlı."
elif [ -z "$RUNNER_TOKEN" ]; then
    warn "--runner-token verilmedi; runner kurulmadı."
else
    case "$ARCH" in x86_64) RARCH=x64 ;; aarch64) RARCH=arm64 ;; esac
    VER="$(curl -fsSL https://api.github.com/repos/actions/runner/releases/latest | jq -r .tag_name | sed 's/^v//')"
    mkdir -p "$RUNNER_DIR"
    curl -fsSL "https://github.com/actions/runner/releases/download/v$VER/actions-runner-linux-$RARCH-$VER.tar.gz" \
        | tar -xz -C "$RUNNER_DIR"
    chown -R "$RUNNER_USER:$RUNNER_USER" "$RUNNER_DIR"
    "$RUNNER_DIR/bin/installdependencies.sh"
    sudo -u "$RUNNER_USER" bash -c "cd '$RUNNER_DIR' && ./config.sh --unattended --replace \
        --url '$REPO_URL' --token '$RUNNER_TOKEN' --name sarfiyum-prod --labels sarfiyum --work _work"
    (cd "$RUNNER_DIR" && ./svc.sh install "$RUNNER_USER" && ./svc.sh start)
    echo "Runner kuruldu (etiket: sarfiyum)."
fi

# ---------------------------------------------------------------- 9. Günlük yedek
log "9/9 Günlük veritabanı yedeği (03:30, son 7 gün)"
echo "30 3 * * * root $DEPLOY_DIR/backup-db.sh >> /var/log/sarfiyum-backup.log 2>&1" > /etc/cron.d/sarfiyum-backup
chmod 644 /etc/cron.d/sarfiyum-backup

log "Kurulum tamam."
echo "Etkin siteler:"; cat "$CERTS_FILE" 2>/dev/null || true
echo
echo "Sıradaki adım: GitHub'da SarfiyumAPI → Actions → 'Sarfiyum Deploy' → Run workflow"
echo "(veya master'a push). İlk deploy SQL Server'ı başlatır ve veritabanı şemasını oluşturur."
