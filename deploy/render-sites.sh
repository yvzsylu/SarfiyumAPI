#!/usr/bin/env bash
# nginx/certs.txt'te kayıtlı (sertifikası alınmış) her site için sites-enabled/<cert>.conf üretir.
# Hem setup-server.sh hem deploy.sh çağırır. Kullanım: render-sites.sh [/opt/sarfiyum]
set -euo pipefail

DEPLOY_DIR="${1:-/opt/sarfiyum}"
TEMPLATE="$DEPLOY_DIR/nginx/site.conf.template"
CERTS="$DEPLOY_DIR/nginx/certs.txt"
OUT="$DEPLOY_DIR/nginx/sites-enabled"

mkdir -p "$OUT"
rm -f "$OUT"/*.conf

[ -f "$CERTS" ] || { echo "[render-sites] certs.txt yok, etkin site yok."; exit 0; }
[ -f "$TEMPLATE" ] || { echo "[render-sites] şablon yok: $TEMPLATE" >&2; exit 1; }

while read -r names; do
    [ -z "$names" ] && continue
    cert="${names%% *}"
    sed -e "s|__CERT__|$cert|g" -e "s|__SERVER_NAMES__|$names|g" "$TEMPLATE" > "$OUT/$cert.conf"
    echo "[render-sites] etkin: $names"
done < "$CERTS"
