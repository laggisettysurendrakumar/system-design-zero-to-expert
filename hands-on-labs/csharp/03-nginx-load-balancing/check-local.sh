#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
project="sd-course-nginx-check-$$"
compose() { docker compose -p "$project" "$@"; }
cleanup() { compose down >/dev/null 2>&1 || true; }
trap cleanup EXIT
compose build backend-a
compose up -d --no-build
if ! python3 smoke.py both; then
  compose logs --tail=80
  exit 1
fi
compose stop backend-b
if ! python3 smoke.py only-a; then
  compose logs --tail=80
  exit 1
fi
