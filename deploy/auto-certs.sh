#!/usr/bin/env bash
# DNS bu sunucuya yönlendiği anda sertifikayı KENDİLİĞİNDEN alır (cron, 5 dakikada bir, root).
# Sertifikası olmayan bir domain'in ana adı bu sunucunun IP'sine çözülüyorsa
# `setup-server.sh --certs` çalıştırılır: sertifika alınır, site HTTPS ile etkinleşir, nginx reload.
# Yapılacak bir şey yoksa sessizce çıkar. Log: /var/log/sarfiyum-certs.log
set -euo pipefail

DEPLOY_DIR=/opt/sarfiyum
PUBLIC_IP="${PUBLIC_IP:-130.61.19.201}"
CERTS="$DEPLOY_DIR/nginx/certs.txt"
LOCK=/run/sarfiyum-auto-certs.lock

exec 9>"$LOCK"
flock -n 9 || exit 0

pending=""
while read -r line; do
    line="${line%%#*}"; line="$(echo "$line" | xargs)"; [ -z "$line" ] && continue
    primary="${line%% *}"
    # Satırdaki bütün adlar sertifikadaysa bu domain tamam.
    certified="$(awk -v p="$primary" '$1==p' "$CERTS" 2>/dev/null | head -1)"
    missing=0
    for n in $line; do [[ " $certified " == *" $n "* ]] || missing=1; done
    [ "$missing" -eq 0 ] && continue
    # Eksik adlardan en az biri artık bu sunucuyu gösteriyor mu?
    for n in $line; do
        [[ " $certified " == *" $n "* ]] && continue
        if [ "$(dig +short A "$n" @1.1.1.1 | tail -1)" = "$PUBLIC_IP" ]; then
            pending="$pending $n"
        fi
    done
done < "$DEPLOY_DIR/domains.txt"

[ -z "$pending" ] && exit 0

# Aynı başarısız denemeyi her 5 dakikada tekrarlayıp Let's Encrypt limitine takılmamak için:
# son denemeden bu yana 30 dakika geçmediyse bekle.
STAMP=/var/lib/sarfiyum-auto-certs.last
if [ -f "$STAMP" ] && [ $(( $(date +%s) - $(stat -c %Y "$STAMP") )) -lt 1800 ]; then exit 0; fi
touch "$STAMP"

echo "$(date -Iseconds) DNS yönlenmiş, sertifika alınıyor:$pending"
"$DEPLOY_DIR/setup-server.sh" --certs
echo "$(date -Iseconds) bitti. Sertifikalı siteler: $(tr '\n' ';' < "$CERTS")"
