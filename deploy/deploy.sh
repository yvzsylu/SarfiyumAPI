#!/usr/bin/env bash
# GitHub Actions self-hosted runner tarafından çalıştırılır (.github/workflows/deploy.yml).
# Beklenen düzen: repo kökü = SarfiyumAPI, ./SarfiyumUI = UI reposu (Dockerfile ikisini birden build eder).
#
# Adımlar: imaj build → config senkronu → app'i yeniden oluştur → sağlık kontrolü
#          (başarısızsa önceki imaja geri dön) → Angular dosyalarını yayınla → host nginx'i uygula.
#
# Sunucu PAYLAŞIMLI: 80/443 host nginx'tedir. Bu script yalnızca /opt/sarfiyum'a, sarfiyum_*
# container'larına ve (sarfiyum-nginx-apply ile) nginx'teki sarfiyum-* dosyalarına dokunur.
set -euo pipefail

DEPLOY_DIR=/opt/sarfiyum
REPO_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
SRC="$REPO_DIR/deploy"
SHA="$(git -C "$REPO_DIR" rev-parse --short HEAD)"
HEALTH_URL="http://127.0.0.1:5080/index.html"

log() { echo -e "\n==> $*"; }
die() { echo "HATA: $*" >&2; exit 1; }

[ -f "$DEPLOY_DIR/.env" ] || die "$DEPLOY_DIR/.env yok. Önce sunucuda setup-server.sh çalıştırılmalı."
[ -f "$REPO_DIR/SarfiyumUI/package.json" ] || die "SarfiyumUI checkout edilmemiş ($REPO_DIR/SarfiyumUI)."

log "1/6 Docker imajı build ediliyor (sarfiyum-app:$SHA)"
docker build --pull -t "sarfiyum-app:$SHA" "$REPO_DIR"

log "2/6 Yapılandırma sunucuya kopyalanıyor"
mkdir -p "$DEPLOY_DIR/nginx/snippets" "$DEPLOY_DIR/web" "$DEPLOY_DIR/uploads/logos"
install -m 644 "$SRC/docker-compose.yml"            "$DEPLOY_DIR/docker-compose.yml"
install -m 644 "$SRC/domains.txt"                   "$DEPLOY_DIR/domains.txt"
install -m 644 "$SRC/nginx/sarfiyum-http.conf"      "$DEPLOY_DIR/nginx/sarfiyum-http.conf"
install -m 644 "$SRC/nginx/site.conf.template"      "$DEPLOY_DIR/nginx/site.conf.template"
install -m 644 "$SRC/nginx/site-http.conf.template" "$DEPLOY_DIR/nginx/site-http.conf.template"
install -m 644 "$SRC/nginx/snippets/"*.conf         "$DEPLOY_DIR/nginx/snippets/"
for s in render-sites.sh backup-db.sh restore-db.sh setup-server.sh sarfiyum-nginx-apply.sh auto-certs.sh; do
    install -m 755 "$SRC/$s" "$DEPLOY_DIR/$s"
done
bash "$DEPLOY_DIR/render-sites.sh" "$DEPLOY_DIR"

cd "$DEPLOY_DIR"

log "3/6 İmaj etiketleri (geri dönüş için önceki imaj 'previous' olarak saklanıyor)"
if docker image inspect sarfiyum-app:latest >/dev/null 2>&1; then
    docker tag sarfiyum-app:latest sarfiyum-app:previous
fi
docker tag "sarfiyum-app:$SHA" sarfiyum-app:latest

log "4/6 Container'lar güncelleniyor"
docker compose up -d --remove-orphans postgres app

log "5/6 Backend sağlık kontrolü"
healthy=0
for i in $(seq 1 60); do
    code="$(curl -s -o /dev/null -w '%{http_code}' --max-time 5 "$HEALTH_URL" || true)"
    if [[ "$code" =~ ^[23] ]]; then healthy=1; break; fi
    sleep 3
done

if [ "$healthy" -ne 1 ]; then
    echo "Backend 3 dakikada ayağa kalkmadı. Son loglar:"
    docker logs --tail 150 sarfiyum_backend || true
    if docker image inspect sarfiyum-app:previous >/dev/null 2>&1; then
        log "GERİ DÖNÜŞ: önceki imaja dönülüyor"
        docker tag sarfiyum-app:previous sarfiyum-app:latest
        docker compose up -d app
    fi
    die "Deploy başarısız."
fi
echo "Backend ayakta."

log "6/6 Angular dosyaları yayınlanıyor + host nginx"
tmp="$(mktemp -d)"
cid="$(docker create sarfiyum-app:latest)"
docker cp "$cid:/app/wwwroot/." "$tmp/"
docker rm "$cid" >/dev/null
rm -rf "$tmp/uploads"
# Yeni bundle'lar önce, index.html en son: yarım deploy'da eski index yeni dosyaları istemez.
rsync -a --delete --exclude 'index.html' "$tmp/" "$DEPLOY_DIR/web/"
cp "$tmp/index.html" "$DEPLOY_DIR/web/index.html"
rm -rf "$tmp"
chmod -R a+rX "$DEPLOY_DIR/web" "$DEPLOY_DIR/uploads"

# Kök dizine yalnızca root'un sahibi olduğu yardımcı yazabilir; sudoers'ta sadece bu komut izinli.
sudo -n /usr/local/sbin/sarfiyum-nginx-apply

log "Temizlik"
docker images sarfiyum-app --format '{{.Tag}}' | grep -vE '^(latest|previous)$' \
    | xargs -r -I{} docker rmi "sarfiyum-app:{}" >/dev/null 2>&1 || true
docker image prune -f >/dev/null

if ! grep -q . "$DEPLOY_DIR/nginx/certs.txt" 2>/dev/null; then
    echo "UYARI: Hiçbir domainin sertifikası yok; site dışarıdan erişilemez."
    echo "       DNS yönlenince auto-certs (cron, 5 dk) sertifikayı kendiliğinden alır."
fi

log "Deploy tamam: $SHA"
docker compose ps
