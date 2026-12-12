#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
project="sd-course-replication-check-$$"
compose() { docker compose -p "$project" "$@"; }
cleanup() {
  rc=$?
  if (( rc != 0 )); then compose logs --tail=100 || true; fi
  compose down -v >/dev/null 2>&1 || true
}
trap cleanup EXIT
compose up -d --wait primary standby
compose build demo
compose run --rm --no-deps demo initial
compose stop standby
compose run --rm --no-deps demo while-offline
compose up -d --wait standby
compose run --rm --no-deps demo catch-up
