#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
work=$(mktemp -d)
suffix=$(printf '%s' "${work##*.}" | tr '[:upper:]' '[:lower:]')
dc=(docker compose --project-name "commerce-$suffix")
cleanup() {
  rc=$?
  trap - EXIT
  if ((rc)); then "${dc[@]}" logs || true; fi
  "${dc[@]}" down -v --remove-orphans >/dev/null 2>&1 || true
  docker image rm "$COMMERCE_IMAGE" >/dev/null 2>&1 || true
  rm -rf -- "$work"
  exit "$rc"
}
trap cleanup EXIT
export ORDERS_PORT=0 INVENTORY_PORT=0 CRASH_ON_RELEASE=1 COMMERCE_IMAGE="course/commerce-lab:$suffix"
"${dc[@]}" build orders
"${dc[@]}" up -d --no-build
orders=$("${dc[@]}" port orders 8080)
inventory=$("${dc[@]}" port inventory 8080)
[[ "$orders" =~ ^127\.0\.0\.1:[0-9]+$ && "$inventory" =~ ^127\.0\.0\.1:[0-9]+$ ]]
python3 verify.py before "$orders" "$inventory"
inv_id=$("${dc[@]}" ps -aq inventory)
for ((i=0; i<140; i++)); do
  state=$(docker inspect -f '{{.State.Status}} {{.State.ExitCode}}' "$inv_id")
  [[ "$state" == 'exited 74' ]] && break
  sleep 0.25
done
[[ "$state" == 'exited 74' ]]
"${dc[@]}" start inventory
inventory=$("${dc[@]}" port inventory 8080)
python3 verify.py after "$orders" "$inventory"
"${dc[@]}" logs --no-color --no-log-prefix inventory orders payments >"$work/events.log"
python3 verify.py trace "$orders" "$inventory" "$work/events.log"
