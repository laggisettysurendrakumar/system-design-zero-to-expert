#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
project="sd-course-redis-rate-check-$$"
compose() { docker compose -p "$project" "$@"; }
trap 'compose down >/dev/null 2>&1 || true' EXIT
compose build api-a
compose up -d --no-build
if ! python3 smoke.py live; then
  compose logs --tail=80
  exit 1
fi
compose stop redis
if ! python3 smoke.py down; then
  compose logs --tail=80
  exit 1
fi
