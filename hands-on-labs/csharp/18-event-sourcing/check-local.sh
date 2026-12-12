#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
project="sd-course-event-sourcing-check-$$"
compose() { docker compose -p "$project" "$@"; }
trap 'compose down -v >/dev/null 2>&1 || true' EXIT
compose up -d --wait postgres
compose run --rm --build demo
