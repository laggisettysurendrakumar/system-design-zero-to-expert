#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
work=$(mktemp -d)
front=
inventory=
cleanup() {
    status=$?
    trap - EXIT
    for pid in "$front" "$inventory"; do
        if [[ -n "$pid" ]]; then kill "$pid" 2>/dev/null || true; wait "$pid" 2>/dev/null || true; fi
    done
    if (( status != 0 )); then cat "$work"/*.log 2>/dev/null || true; fi
    rm -rf -- "$work"
    exit "$status"
}
trap cleanup EXIT
python3 - <<'PY'
import socket
for port in (5090, 5091):
    for family, host in [(socket.AF_INET, '127.0.0.1'), (socket.AF_INET6, '::1')]:
        try:
            probe = socket.socket(family)
        except OSError:
            continue
        with probe:
            probe.settimeout(0.1)
            if probe.connect_ex((host, port)) == 0:
                raise SystemExit(f"Stop the application already listening on {host}:{port}.")
PY
dotnet build TracingLab.csproj -c Release --nologo
dll=bin/Release/net10.0/TracingLab.dll
dotnet "$dll" inventory >"$work/inventory.log" 2>&1 & inventory=$!
dotnet "$dll" front >"$work/front.log" 2>&1 & front=$!
python3 verify.py healthy "$work"
kill -TERM "$inventory"
wait "$inventory" || true
inventory=
python3 verify.py unavailable "$work"
