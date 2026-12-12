#!/bin/sh
set -e

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<'SQL'
CREATE ROLE lab_repl WITH REPLICATION LOGIN PASSWORD 'lab_replication_only';
CREATE TABLE markers (id text PRIMARY KEY, created_at timestamptz NOT NULL DEFAULT now());
SQL

# The Compose network is private; PostgreSQL has no published host port.
printf '\nhost replication lab_repl all scram-sha-256\n' >> "$PGDATA/pg_hba.conf"
