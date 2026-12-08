#!/usr/bin/env bash
# Bir .bak dosyasını SarfiyumDB olarak geri yükler (mevcut veritabanının ÜZERİNE yazar).
#   sudo /opt/sarfiyum/restore-db.sh /yol/SarfiyumDB.bak
# Backend geri yükleme süresince durdurulur; açılışta eksik migration'lar otomatik uygulanır.
set -euo pipefail

DEPLOY_DIR=/opt/sarfiyum
BAK="${1:-}"
[ -f "$BAK" ] || { echo "Kullanım: $0 <dosya.bak>" >&2; exit 1; }
[ "$(id -u)" -eq 0 ] || { echo "root olarak çalıştırın." >&2; exit 1; }
set -a; . "$DEPLOY_DIR/.env"; set +a

sql() {
    docker exec sarfiyum_mssql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -b "$@"
}

fname="restore_$(date +%s).bak"
install -o 10001 -g 10001 -m 640 "$BAK" "$DEPLOY_DIR/backups/$fname"
path="/var/opt/mssql/backup/$fname"

read -r -p "SarfiyumDB '$BAK' ile DEĞİŞTİRİLECEK. Devam? (evet/hayır) " ans
[ "$ans" = "evet" ] || { rm -f "$DEPLOY_DIR/backups/$fname"; echo "İptal."; exit 1; }

# Yedeğin içindeki mantıksal dosya adları (veri = D, log = L).
list="$(sql -h -1 -W -s '|' -Q "SET NOCOUNT ON; RESTORE FILELISTONLY FROM DISK = N'$path'")"
data_name="$(echo "$list" | awk -F'|' '$3=="D"{print $1; exit}')"
log_name="$(echo "$list"  | awk -F'|' '$3=="L"{print $1; exit}')"
[ -n "$data_name" ] && [ -n "$log_name" ] || { echo "Yedek okunamadı:"; echo "$list"; exit 1; }

cd "$DEPLOY_DIR"
docker compose stop app
sql -Q "IF DB_ID('SarfiyumDB') IS NOT NULL ALTER DATABASE [SarfiyumDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE [SarfiyumDB] FROM DISK = N'$path' WITH REPLACE, RECOVERY,
  MOVE N'$data_name' TO N'/var/opt/mssql/data/SarfiyumDB.mdf',
  MOVE N'$log_name'  TO N'/var/opt/mssql/data/SarfiyumDB_log.ldf';
ALTER DATABASE [SarfiyumDB] SET MULTI_USER;"
docker compose start app
rm -f "$DEPLOY_DIR/backups/$fname"
echo "Geri yükleme tamam. Backend logu: docker logs -f sarfiyum_backend"
