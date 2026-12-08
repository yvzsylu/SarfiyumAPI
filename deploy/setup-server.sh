#!/usr/bin/env bash
# Sarfiyum sunucu kurulumu (Ubuntu 22.04/24.04, x86_64 veya ARM64). Root olarak çalıştırılır;
# tekrar çalıştırmak güvenlidir (idempotent) — eksik olanı tamamlar, var olana dokunmaz.
#
#   İlk kurulum:
#     sudo ./setup-server.sh --runner-token <github-runner-token> [--email <letsencrypt-eposta>]
#
#   DNS'i sonradan yönlendirilen domainlere sertifika almak için (yalnızca sertifika + nginx adımı):
#     sudo /opt/sarfiyum/setup-server.sh --certs [--email <eposta>]
#
# Sunucu PAYLAŞIMLIDIR: 80/443 host'taki nginx'tedir ve başka siteler de çalışır. Bu script
# nginx'in genel ayarlarına dokunmaz; yalnızca sarfiyum-* dosyalarını ekler (sarfiyum-nginx-apply).
#
# Yaptıkları: Docker, (RAM azsa) swap, iptables 80/443 izni, github-runner kullanıcısı,
# /opt/sarfiyum dizinleri, .env (PostgreSQL şifresi + JWT anahtarı + admin şifresi üretir),
# nginx yardımcısı + sudoers, Let's Encrypt (webroot), GitHub Actions runner, günlük yedek (cron).
set -euo pipefail

DEPLOY_DIR=/opt/sarfiyum
RUNNER_USER=github-runner
RUNNER_DIR=/home/$RUNNER_USER/actions-runner
REPO_URL=https://github.com/yvzsylu/SarfiyumAPI
PUBLIC_IP="${PUBLIC_IP:-130.61.19.201}"
ACME_ROOT=/var/www/sarfiyum-acme
APPLY=/usr/local/sbin/sarfiyum-nginx-apply
SRC="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

EMAIL=""
RUNNER_TOKEN=""
CERTS_ONLY=0
while [ $# -gt 0 ]; do
    case "$1" in
        --email)        EMAIL="$2"; shift 2 ;;
        --runner-token) RUNNER_TOKEN="$2"; shift 2 ;;
        --certs)        CERTS_ONLY=1; shift ;;
        *) echo "Bilinmeyen parametre: $1" >&2; exit 1 ;;
    esac
done

log()  { echo -e "\n==> $*"; }
warn() { echo "UYARI: $*" >&2; }
die()  { echo "HATA: $*" >&2; exit 1; }

[ "$(id -u)" -eq 0 ] || die "root olarak çalıştırın: sudo $0 ..."
[ -f "$SRC/domains.txt" ] || die "domains.txt bulunamadı; script deploy/ klasörüyle birlikte çalıştırılmalı."

# Repodaki deploy/ dosyalarını /opt/sarfiyum'a kopyalar (deploy.sh de her deploy'da aynısını yapar).
sync_files() {
    mkdir -p "$DEPLOY_DIR"/{nginx/snippets,nginx/sites,web,uploads/logos,backups}
    for f in domains.txt docker-compose.yml; do
        [ "$SRC/$f" -ef "$DEPLOY_DIR/$f" ] || install -m 644 "$SRC/$f" "$DEPLOY_DIR/$f"
    done
    for f in sarfiyum-http.conf site.conf.template site-http.conf.template snippets/sarfiyum-app.conf; do
        [ "$SRC/nginx/$f" -ef "$DEPLOY_DIR/nginx/$f" ] || install -m 644 "$SRC/nginx/$f" "$DEPLOY_DIR/nginx/$f"
    done
    for s in render-sites.sh backup-db.sh restore-db.sh setup-server.sh sarfiyum-nginx-apply.sh auto-certs.sh; do
        [ "$SRC/$s" -ef "$DEPLOY_DIR/$s" ] || install -m 755 "$SRC/$s" "$DEPLOY_DIR/$s"
    done
}

# Sertifika adımı: DNS'i bu sunucuyu gösteren her domain için Let's Encrypt (webroot, kesintisiz).
do_certs() {
    log "Let's Encrypt sertifikaları"
    mkdir -p "$ACME_ROOT"
    # Önce ACME doğrulamasına cevap veren HTTP blokları etkin olmalı.
    sudo -u "$RUNNER_USER" bash "$DEPLOY_DIR/render-sites.sh" "$DEPLOY_DIR"
    "$APPLY"

    local certs_file="$DEPLOY_DIR/nginx/certs.txt"
    : > "$certs_file.new"
    local have_account=0
    [ -n "$(ls -A /etc/letsencrypt/accounts 2>/dev/null)" ] && have_account=1

    while read -r line; do
        line="${line%%#*}"; line="$(echo "$line" | xargs)"; [ -z "$line" ] && continue
        local primary="${line%% *}" ok_names=() name resolved
        for name in $line; do
            resolved="$(dig +short A "$name" @1.1.1.1 | tail -1)"
            if [ "$resolved" = "$PUBLIC_IP" ]; then
                ok_names+=("$name")
            else
                warn "$name → '${resolved:-yok}' (beklenen $PUBLIC_IP). DNS yönlenince: sudo $DEPLOY_DIR/setup-server.sh --certs"
            fi
        done
        if [ "${ok_names[0]:-}" != "$primary" ]; then
            if [ -f "/etc/letsencrypt/live/$primary/fullchain.pem" ]; then
                echo "$primary DNS'i bu sunucuyu göstermiyor ama mevcut sertifika korunuyor."
                echo "$line" >> "$certs_file.new"
            fi
            continue
        fi
        local args=() reg=()
        for name in "${ok_names[@]}"; do args+=(-d "$name"); done
        if [ -n "$EMAIL" ]; then reg=(-m "$EMAIL")
        elif [ "$have_account" -eq 0 ]; then
            warn "$primary: certbot hesabı yok ve --email verilmedi; atlandı."; continue
        fi
        if certbot certonly --webroot -w "$ACME_ROOT" --non-interactive --agree-tos "${reg[@]}" \
            --cert-name "$primary" "${args[@]}" --keep-until-expiring --expand \
            --deploy-hook "systemctl reload nginx"; then
            echo "${ok_names[*]}" >> "$certs_file.new"
        else
            warn "$primary için sertifika alınamadı (Oracle Security List'te 80 açık mı?)."
        fi
    done < "$DEPLOY_DIR/domains.txt"
    mv "$certs_file.new" "$certs_file"
    chown "$RUNNER_USER:$RUNNER_USER" "$certs_file"

    sudo -u "$RUNNER_USER" bash "$DEPLOY_DIR/render-sites.sh" "$DEPLOY_DIR"
    "$APPLY"
    systemctl enable --now certbot.timer >/dev/null 2>&1 || true
    echo "Sertifikalı siteler:"; cat "$certs_file"
}

if [ "$CERTS_ONLY" -eq 1 ]; then
    id "$RUNNER_USER" >/dev/null 2>&1 || die "Önce tam kurulum yapılmalı (setup-server.sh --runner-token ...)."
    sync_files
    chown -R "$RUNNER_USER:$RUNNER_USER" "$DEPLOY_DIR/nginx"
    do_certs
    exit 0
fi

# ---------------------------------------------------------------- 1. Ön kontroller
log "1/9 Sistem kontrolü"
ARCH="$(uname -m)"
MEM_MB=$(awk '/MemTotal/{print int($2/1024)}' /proc/meminfo)
echo "Mimari: $ARCH, RAM: ${MEM_MB} MB"
case "$ARCH" in x86_64|aarch64) ;; *) die "Desteklenmeyen mimari: $ARCH" ;; esac
[ "$MEM_MB" -ge 2000 ] || die "En az 2 GB RAM gerekir (mevcut ${MEM_MB} MB)."
command -v nginx >/dev/null || die "Host nginx kurulu değil. Bu kurulum, sunucudaki nginx'in 80/443'ü yönettiğini varsayar."

# ---------------------------------------------------------------- 2. Paketler + Docker
log "2/9 Paketler ve Docker"
export DEBIAN_FRONTEND=noninteractive
apt-get update -y
apt-get install -y ca-certificates curl git jq rsync dnsutils certbot cron
if ! command -v docker >/dev/null 2>&1; then
    curl -fsSL https://get.docker.com | sh
fi
systemctl enable --now docker
docker compose version >/dev/null || die "docker compose eklentisi yok."

# ---------------------------------------------------------------- 3. Swap
log "3/9 Swap"
if [ "$(swapon --show --noheadings | wc -l)" -gt 0 ]; then
    echo "Swap zaten var."
elif [ "$MEM_MB" -ge 8000 ]; then
    echo "RAM ${MEM_MB} MB; swap gerekmiyor."
else
    fallocate -l 4G /swapfile && chmod 600 /swapfile && mkswap /swapfile && swapon /swapfile
    grep -q '^/swapfile' /etc/fstab || echo '/swapfile none swap sw 0 0' >> /etc/fstab
    echo "4 GB swap oluşturuldu (Angular + .NET build sırasında bellek taşmasını önler)."
fi

# ---------------------------------------------------------------- 4. Güvenlik duvarı
log "4/9 Güvenlik duvarı (80/443)"
# Oracle Cloud Ubuntu imajları iptables'ta 22 dışındaki her şeyi REJECT eder.
changed=0
for port in 80 443; do
    if ! iptables -C INPUT -p tcp --dport "$port" -m state --state NEW -j ACCEPT 2>/dev/null; then
        reject_line=$(iptables -L INPUT --line-numbers -n | awk '/REJECT/{print $1; exit}')
        if [ -n "$reject_line" ]; then
            iptables -I INPUT "$reject_line" -p tcp --dport "$port" -m state --state NEW -j ACCEPT
        else
            iptables -A INPUT -p tcp --dport "$port" -m state --state NEW -j ACCEPT
        fi
        changed=1
    fi
done
if [ "$changed" -eq 1 ]; then
    if command -v netfilter-persistent >/dev/null; then netfilter-persistent save >/dev/null 2>&1 || true
    else warn "iptables kuralı eklendi ama kalıcı değil (netfilter-persistent yok)."; fi
else
    echo "80/443 zaten açık."
fi
echo "Not: Oracle Cloud konsolunda VCN Security List'e de 80 ve 443 için ingress kuralı eklenmeli."

# ---------------------------------------------------------------- 5. Kullanıcı + dizinler + nginx yardımcısı
log "5/9 Kullanıcı, dizinler ve nginx yardımcısı"
id "$RUNNER_USER" >/dev/null 2>&1 || useradd -m -s /bin/bash "$RUNNER_USER"
usermod -aG docker "$RUNNER_USER"

sync_files
[ -f "$DEPLOY_DIR/web/index.html" ] || echo '<!doctype html><meta charset="utf-8"><title>Sarfiyum</title><p>Kurulum devam ediyor.</p>' > "$DEPLOY_DIR/web/index.html"
chown -R "$RUNNER_USER:$RUNNER_USER" "$DEPLOY_DIR"
chmod 755 "$DEPLOY_DIR"
chmod -R a+rX "$DEPLOY_DIR/web" "$DEPLOY_DIR/uploads"   # host nginx (www-data) okur
chown root:root "$DEPLOY_DIR/backups"; chmod 700 "$DEPLOY_DIR/backups"
mkdir -p "$ACME_ROOT"

# Kök yetkisiyle çalışan yardımcı root'a aittir; runner onu DEĞİŞTİREMEZ, yalnızca çalıştırabilir.
# Repodaki sürüm değişirse bu script yeniden çalıştırılınca güncellenir.
install -o root -g root -m 755 "$SRC/sarfiyum-nginx-apply.sh" "$APPLY"
cat > /etc/sudoers.d/sarfiyum.tmp <<EOF
# Sarfiyum deploy kullanıcısı yalnızca nginx yardımcısını root olarak çalıştırabilir.
$RUNNER_USER ALL=(root) NOPASSWD: $APPLY
EOF
visudo -cf /etc/sudoers.d/sarfiyum.tmp >/dev/null || die "sudoers dosyası geçersiz."
install -m 440 /etc/sudoers.d/sarfiyum.tmp /etc/sudoers.d/sarfiyum && rm -f /etc/sudoers.d/sarfiyum.tmp

# ---------------------------------------------------------------- 6. .env (sırlar)
log "6/9 Sırlar (.env)"
ENV_FILE="$DEPLOY_DIR/.env"
if [ ! -f "$ENV_FILE" ]; then
    echo "# Sarfiyum production sırları — git'e KOYMAYIN. Oluşturulma: $(date -Iseconds)" > "$ENV_FILE"
fi
add_secret() {   # yalnızca eksikse ekler; var olan değere asla dokunmaz
    grep -q "^$1=" "$ENV_FILE" || { echo "$1=$2" >> "$ENV_FILE"; echo "$1 üretildi."; }
}
# '$' içermemeli (compose değişkeni sanır); hex güvenli.
add_secret POSTGRES_PASSWORD "$(openssl rand -hex 24)"
add_secret JWT_KEY "$(openssl rand -hex 48)"
# Seed admin (yvzsylu) şifresi; app açılışta uygular (AdminPasswordBootstrapper).
add_secret SEED_ADMIN_PASSWORD "Ad$(openssl rand -hex 10)Z7"
chown "$RUNNER_USER:$RUNNER_USER" "$ENV_FILE"
chmod 600 "$ENV_FILE"
echo "Admin şifresi: sudo grep SEED_ADMIN_PASSWORD $ENV_FILE"

# ---------------------------------------------------------------- 7. Sertifikalar + nginx
log "7/9 nginx + sertifikalar"
do_certs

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

# DNS bu sunucuya yönlendiği anda sertifikayı kendiliğinden alır (auto-certs.sh). İş yoksa sessiz çıkar.
echo "*/5 * * * * root $DEPLOY_DIR/auto-certs.sh >> /var/log/sarfiyum-certs.log 2>&1" > /etc/cron.d/sarfiyum-certs
chmod 644 /etc/cron.d/sarfiyum-certs
echo "Otomatik sertifika kontrolü kuruldu (5 dakikada bir)."

log "Kurulum tamam."
echo "Sıradaki adım: GitHub'da SarfiyumAPI → Actions → 'Sarfiyum Deploy' → Run workflow"
echo "(veya master'a push). İlk deploy PostgreSQL'i başlatır ve veritabanı şemasını oluşturur."
