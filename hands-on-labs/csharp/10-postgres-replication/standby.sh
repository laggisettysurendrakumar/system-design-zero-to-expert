#!/bin/sh
set -eu
if [ ! -s "$PGDATA/PG_VERSION" ]; then
  scratch="$(mktemp -d /tmp/course-base.XXXXXX)"
  pg_basebackup -d "host=primary port=5432 user=lab_repl password=lab_replication_only connect_timeout=5" \
    -D "$scratch" -X stream -R
  mv "$scratch" "$PGDATA"
fi
exec postgres -D "$PGDATA" -c "listen_addresses=*"
