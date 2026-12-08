#!/usr/bin/env bash
# SarfiyumDB'nin tam yedeğini /opt/sarfiyum/backups altına alır, 7 günden eskileri siler.
# cron ile her gece çalışır (setup-server.sh). Elle: sudo /opt/sarfiyum/backup-db.sh
set -euo pipefail

DEPLOY_DIR=/opt/sarfiyum
KEEP_DAYS="${KEEP_DAYS:-7}"
set -a; . "$DEPLOY_DIR/.env"; set +a

name="SarfiyumDB_$(date +%Y%m%d_%H%M%S).bak"
docker exec sarfiyum_mssql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -b \
    -Q "BACKUP DATABASE [SarfiyumDB] TO DISK = N'/var/opt/mssql/backup/$name' WITH INIT, CHECKSUM"

find "$DEPLOY_DIR/backups" -name 'SarfiyumDB_*.bak' -mtime +"$KEEP_DAYS" -delete
echo "$(date -Iseconds) yedek alındı: $DEPLOY_DIR/backups/$name"
