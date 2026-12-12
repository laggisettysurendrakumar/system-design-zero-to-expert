#!/usr/bin/env bash
set -euo pipefail
psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname postgres <<'SQL'
\getenv orders_secret ORDERS_PASSWORD
\getenv inventory_secret INVENTORY_PASSWORD
\getenv payments_secret PAYMENTS_PASSWORD
CREATE ROLE orders_lab LOGIN PASSWORD :'orders_secret';
CREATE ROLE inventory_lab LOGIN PASSWORD :'inventory_secret';
CREATE ROLE payments_lab LOGIN PASSWORD :'payments_secret';
CREATE DATABASE orders_lab OWNER orders_lab;
CREATE DATABASE inventory_lab OWNER inventory_lab;
CREATE DATABASE payments_lab OWNER payments_lab;
REVOKE ALL ON DATABASE orders_lab FROM PUBLIC;
REVOKE ALL ON DATABASE inventory_lab FROM PUBLIC;
REVOKE ALL ON DATABASE payments_lab FROM PUBLIC;
SQL
