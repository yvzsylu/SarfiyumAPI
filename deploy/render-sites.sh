#!/usr/bin/env bash
# domains.txt'teki her satır için nginx/sites/sarfiyum-<ilk ad>.conf üretir:
#   - nginx/certs.txt'te kayıtlıysa (sertifikası alınmış) → site.conf.template (80→443 + TLS)
#   - değilse                                          → site-http.conf.template (yalnızca ACME)
# Dosyalar host nginx'e sarfiyum-nginx-apply ile kurulur. Hem setup-server.sh hem deploy.sh çağırır.
# Kullanım: render-sites.sh [/opt/sarfiyum]
set -euo pipefail

DEPLOY_DIR="${1:-/opt/sarfiyum}"
NG="$DEPLOY_DIR/nginx"
CERTS="$NG/certs.txt"
OUT="$NG/sites"

mkdir -p "$OUT"
rm -f "$OUT"/*.conf
touch "$CERTS" 2>/dev/null || true

while read -r line; do
    line="${line%%#*}"; line="$(echo "$line" | xargs)"
    [ -z "$line" ] && continue
    primary="${line%% *}"
    certified="$(awk -v p="$primary" '$1==p' "$CERTS" 2>/dev/null | head -1)"
    if [ -n "$certified" ]; then
        sed -e "s|__CERT__|$primary|g" -e "s|__SERVER_NAMES__|$certified|g" \
            "$NG/site.conf.template" > "$OUT/sarfiyum-$primary.conf"
        echo "[render-sites] HTTPS : $certified"
    else
        sed -e "s|__SERVER_NAMES__|$line|g" \
            "$NG/site-http.conf.template" > "$OUT/sarfiyum-$primary.conf"
        echo "[render-sites] yalnızca ACME (sertifika yok): $line"
    fi
done < "$DEPLOY_DIR/domains.txt"
