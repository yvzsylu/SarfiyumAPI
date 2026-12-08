#!/usr/bin/env bash
# Sarfiyum veritabanının tam yedeğini /opt/sarfiyum/backups altına alır (pg_dump, custom format),
# 7 günden eskileri siler. cron ile her gece çalışır (setup-server.sh). Elle: sudo /opt/sarfiyum/backup-db.sh
set -euo pipefail

DEPLOY_DIR=/opt/sarfiyum
KEEP_DAYS="${KEEP_DAYS:-7}"
mkdir -p "$DEPLOY_DIR/backups"

name="sarfiyum_$(date +%Y%m%d_%H%M%S).dump"
tmp="$DEPLOY_DIR/backups/.$name.part"
docker exec sarfiyum_postgres pg_dump -U sarfiyum -d sarfiyum -Fc > "$tmp"
mv "$tmp" "$DEPLOY_DIR/backups/$name"
chmod 600 "$DEPLOY_DIR/backups/$name"

find "$DEPLOY_DIR/backups" -name 'sarfiyum_*.dump' -mtime +"$KEEP_DAYS" -delete
echo "$(date -Iseconds) yedek alındı: $DEPLOY_DIR/backups/$name ($(du -h "$DEPLOY_DIR/backups/$name" | cut -f1))"
