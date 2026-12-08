#!/usr/bin/env bash
# Sarfiyum'un nginx dosyalarını HOST nginx'e kurar ve nginx'i yeniden yükler.
# setup-server.sh bunu root'a ait /usr/local/sbin/sarfiyum-nginx-apply olarak kurar; deploy
# kullanıcısı (github-runner) yalnızca bu komutu sudo ile çalıştırabilir (/etc/sudoers.d/sarfiyum).
#
# Sunucu PAYLAŞIMLI: yalnızca "sarfiyum" adlı dosyalara dokunulur. nginx -t başarısız olursa
# önceki dosyalar geri konur ve reload YAPILMAZ — diğer siteler hiçbir koşulda etkilenmez.
set -euo pipefail

SRC=/opt/sarfiyum/nginx
NGX=/etc/nginx
[ "$(id -u)" -eq 0 ] || { echo "root olarak çalıştırın." >&2; exit 1; }
[ -f "$SRC/sarfiyum-http.conf" ] && [ -f "$SRC/snippets/sarfiyum-app.conf" ] \
    || { echo "HATA: $SRC eksik (önce deploy/render-sites çalışmalı)." >&2; exit 1; }

backup="$(mktemp -d)"
trap 'rm -rf "$backup"' EXIT
mkdir -p "$backup/sa" "$backup/se"
cp -a "$NGX/conf.d/sarfiyum.conf"            "$backup/" 2>/dev/null || true
cp -a "$NGX/snippets/sarfiyum-app.conf"      "$backup/" 2>/dev/null || true
cp -a "$NGX/sites-available/sarfiyum-"*.conf "$backup/sa/" 2>/dev/null || true
cp -a "$NGX/sites-enabled/sarfiyum-"*.conf   "$backup/se/" 2>/dev/null || true

restore() {
    echo "nginx -t BAŞARISIZ — önceki Sarfiyum dosyaları geri konuyor, reload yapılmadı." >&2
    rm -f "$NGX/conf.d/sarfiyum.conf" "$NGX/snippets/sarfiyum-app.conf" \
          "$NGX/sites-available/sarfiyum-"*.conf "$NGX/sites-enabled/sarfiyum-"*.conf
    cp -a "$backup/sarfiyum.conf"     "$NGX/conf.d/"   2>/dev/null || true
    cp -a "$backup/sarfiyum-app.conf" "$NGX/snippets/" 2>/dev/null || true
    cp -a "$backup/sa/." "$NGX/sites-available/"
    cp -a "$backup/se/." "$NGX/sites-enabled/"
    nginx -t >/dev/null 2>&1 || echo "UYARI: geri dönüşten sonra da nginx -t başarısız; elle bakın." >&2
}

rm -f "$NGX/sites-available/sarfiyum-"*.conf "$NGX/sites-enabled/sarfiyum-"*.conf
install -m 644 "$SRC/sarfiyum-http.conf"         "$NGX/conf.d/sarfiyum.conf"
install -m 644 "$SRC/snippets/sarfiyum-app.conf" "$NGX/snippets/sarfiyum-app.conf"
for f in "$SRC/sites/"sarfiyum-*.conf; do
    [ -e "$f" ] || continue
    name="$(basename "$f")"
    [[ "$name" =~ ^sarfiyum-[a-z0-9.-]+\.conf$ ]] || { echo "Geçersiz dosya adı atlandı: $name" >&2; continue; }
    install -m 644 "$f" "$NGX/sites-available/$name"
    ln -sf "$NGX/sites-available/$name" "$NGX/sites-enabled/$name"
done

if ! nginx -t; then restore; exit 1; fi
systemctl reload nginx
echo "nginx: Sarfiyum yapılandırması uygulandı ve yeniden yüklendi."
