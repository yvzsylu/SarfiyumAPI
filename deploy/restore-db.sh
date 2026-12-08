#!/usr/bin/env bash
# Bir pg_dump yedeğini (custom format, .dump) Sarfiyum veritabanı olarak geri yükler.
# Mevcut veritabanı SİLİNİP yeniden oluşturulur.
#   sudo /opt/sarfiyum/restore-db.sh /yol/sarfiyum.dump [--yes]
# Backend geri yükleme süresince durdurulur; açılışta eksik migration'lar otomatik uygulanır.
set -euo pipefail

DEPLOY_DIR=/opt/sarfiyum
DUMP="${1:-}"
[ -f "$DUMP" ] || { echo "Kullanım: $0 <dosya.dump> [--yes]" >&2; exit 1; }
[ "$(id -u)" -eq 0 ] || { echo "root olarak çalıştırın." >&2; exit 1; }

if [ "${2:-}" != "--yes" ]; then
    read -r -p "Sarfiyum veritabanı '$DUMP' ile DEĞİŞTİRİLECEK. Devam? (evet/hayır) " ans
    [ "$ans" = "evet" ] || { echo "İptal."; exit 1; }
fi

cd "$DEPLOY_DIR"
docker compose up -d postgres
for i in $(seq 1 30); do
    docker exec sarfiyum_postgres pg_isready -U sarfiyum -d postgres >/dev/null 2>&1 && break
    sleep 2
done

app_was_running=0
if docker ps --format '{{.Names}}' | grep -qx sarfiyum_backend; then
    app_was_running=1
    docker compose stop app
fi

psql() { docker exec -i sarfiyum_postgres psql -U sarfiyum -d postgres -v ON_ERROR_STOP=1 -q "$@"; }
psql -c "SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname='sarfiyum' AND pid <> pg_backend_pid();" >/dev/null
psql -c "DROP DATABASE IF EXISTS sarfiyum;"
psql -c "CREATE DATABASE sarfiyum OWNER sarfiyum;"
docker exec -i sarfiyum_postgres pg_restore -U sarfiyum -d sarfiyum --no-owner --role=sarfiyum --exit-on-error < "$DUMP"

docker exec sarfiyum_postgres psql -U sarfiyum -d sarfiyum -c \
  'SELECT (SELECT count(*) FROM "Tenants") AS firma, (SELECT count(*) FROM "TenantProducts") AS urun, (SELECT count(*) FROM "AspNetUsers") AS kullanici;'

if [ "$app_was_running" -eq 1 ]; then docker compose start app; fi
echo "Geri yükleme tamam. Backend logu: docker logs -f sarfiyum_backend"
