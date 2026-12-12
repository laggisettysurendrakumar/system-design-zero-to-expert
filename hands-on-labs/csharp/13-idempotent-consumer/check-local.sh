#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
project="sd-course-idempotent-consumer-check-$$"
compose() { docker compose -p "$project" "$@"; }
cleanup() {
  rc=$?
  if (( rc != 0 )); then compose logs --tail=100 || true; fi
  compose down -v >/dev/null 2>&1 || true
}
trap cleanup EXIT
compose up -d --wait rabbit postgres
compose run --rm --build demo
