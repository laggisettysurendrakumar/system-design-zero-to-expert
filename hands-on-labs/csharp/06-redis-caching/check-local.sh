#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
project="sd-course-cache-aside-check-$$"
compose() { docker compose -p "$project" "$@"; }
trap 'compose down >/dev/null 2>&1 || true' EXIT
compose up -d --build
if ! python3 smoke.py live; then
  compose logs --tail=80
  exit 1
fi
compose exec -T redis redis-cli SET course:lab06:public-catalog:v1:evt-11 '{"Id":"evt-11"}' EX 30 >/dev/null
if ! python3 smoke.py invalid; then
  compose logs --tail=80
  exit 1
fi
compose stop redis
if ! python3 smoke.py down; then
  compose logs --tail=80
  exit 1
fi
