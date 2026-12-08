#!/usr/bin/env bash
# GitHub Actions self-hosted runner tarafından çalıştırılır (.github/workflows/deploy.yml).
# Beklenen düzen: repo kökü = SarfiyumAPI, ./SarfiyumUI = UI reposu (Dockerfile ikisini birden build eder).
#
# Adımlar: imaj build → config senkronu → app'i yeniden oluştur → sağlık kontrolü
#          (başarısızsa önceki imaja geri dön) → Angular dosyalarını nginx'e ver → nginx reload.
set -euo pipefail

DEPLOY_DIR=/opt/sarfiyum
REPO_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
SRC="$REPO_DIR/deploy"
SHA="$(git -C "$REPO_DIR" rev-parse --short HEAD)"

log() { echo -e "\n==> $*"; }
die() { echo "HATA: $*" >&2; exit 1; }

[ -f "$DEPLOY_DIR/.env" ] || die "$DEPLOY_DIR/.env yok. Önce sunucuda setup-server.sh çalıştırılmalı."
[ -f "$REPO_DIR/SarfiyumUI/package.json" ] || die "SarfiyumUI checkout edilmemiş ($REPO_DIR/SarfiyumUI)."

log "1/6 Docker imajı build ediliyor (sarfiyum-app:$SHA)"
docker build --pull -t "sarfiyum-app:$SHA" "$REPO_DIR"

log "2/6 Yapılandırma sunucuya kopyalanıyor"
mkdir -p "$DEPLOY_DIR/nginx/snippets" "$DEPLOY_DIR/web" "$DEPLOY_DIR/uploads/logos"
install -m 644 "$SRC/docker-compose.yml"        "$DEPLOY_DIR/docker-compose.yml"
install -m 644 "$SRC/domains.txt"               "$DEPLOY_DIR/domains.txt"
install -m 644 "$SRC/nginx/nginx.conf"          "$DEPLOY_DIR/nginx/nginx.conf"
install -m 644 "$SRC/nginx/site.conf.template"  "$DEPLOY_DIR/nginx/site.conf.template"
install -m 644 "$SRC/nginx/snippets/"*.conf     "$DEPLOY_DIR/nginx/snippets/"
for s in render-sites.sh backup-db.sh restore-db.sh setup-server.sh; do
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
docker compose up -d --remove-orphans mssql app

log "5/6 Backend sağlık kontrolü"
healthy=0
for i in $(seq 1 60); do
    # aspnet imajında curl yok; bash /dev/tcp ile container içinden HTTP isteği atılır.
    status=$(docker exec sarfiyum_backend bash -c \
        'exec 3<>/dev/tcp/127.0.0.1/8080 && printf "GET /index.html HTTP/1.0\r\nHost: localhost\r\n\r\n" >&3 && head -1 <&3' \
        2>/dev/null || true)
    if [[ "$status" =~ HTTP/1\.[01]\ [23] ]]; then healthy=1; break; fi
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

log "6/6 Angular dosyaları nginx'e veriliyor + nginx reload"
tmp="$(mktemp -d)"
cid="$(docker create sarfiyum-app:latest)"
docker cp "$cid:/app/wwwroot/." "$tmp/"
docker rm "$cid" >/dev/null
rm -rf "$tmp/uploads"
# Bind mount'un inode'u değişmesin diye klasör yerinde senkronlanır (mv kullanılmaz).
rsync -a --delete --exclude 'index.html' "$tmp/" "$DEPLOY_DIR/web/"
cp "$tmp/index.html" "$DEPLOY_DIR/web/index.html"   # en son: yeni bundle'lar hazır olduktan sonra
rm -rf "$tmp"

docker compose up -d nginx
docker exec sarfiyum_nginx nginx -t
docker exec sarfiyum_nginx nginx -s reload

log "Temizlik"
docker images sarfiyum-app --format '{{.Tag}}' | grep -vE '^(latest|previous)$' \
    | xargs -r -I{} docker rmi "sarfiyum-app:{}" >/dev/null 2>&1 || true
docker image prune -f >/dev/null

if [ -z "$(ls -A "$DEPLOY_DIR/nginx/sites-enabled" 2>/dev/null)" ]; then
    echo "UYARI: Hiç etkin site yok (sertifika alınmamış). Sunucuda: sudo /opt/sarfiyum/setup-server.sh --certs <email>"
fi

log "Deploy tamam: $SHA"
docker compose ps
