#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
work=$(mktemp -d)
project="containers-${work##*.}"
project=${project,,}
compose=(docker compose --project-name "$project")
trap 'rc=$?; trap - EXIT; if ((rc)); then "${compose[@]}" logs || true; fi; "${compose[@]}" down --timeout 5 --remove-orphans >/dev/null 2>&1 || true; rm -rf -- "$work"; exit "$rc"' EXIT

export BOOKING_PORT
BOOKING_PORT=$(python3 - <<'PY'
import socket
with socket.socket() as port:
    port.bind(("127.0.0.1", 0))
    print(port.getsockname()[1])
PY
)
"${compose[@]}" build catalog
"${compose[@]}" up -d --no-build
booking=$("${compose[@]}" ps -q booking)
catalog=$("${compose[@]}" ps -q catalog)
for container in "$booking" "$catalog"; do
    uid=$(docker exec "$container" id -u)
    [[ "$uid" =~ ^[0-9]+$ && "$uid" -gt 0 ]]
    [[ $(docker inspect -f '{{.HostConfig.ReadonlyRootfs}}' "$container") == true ]]
done
[[ $(docker inspect -f '{{len .HostConfig.PortBindings}}' "$catalog") == 0 ]]
python3 verify.py healthy
"${compose[@]}" stop catalog
python3 verify.py unavailable
"${compose[@]}" start catalog
python3 verify.py recovered
