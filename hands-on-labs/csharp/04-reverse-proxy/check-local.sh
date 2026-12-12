#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
log_dir="$(mktemp -d)"
pids=()
cleanup() {
  for pid in "${pids[@]}"; do kill "$pid" 2>/dev/null || true; done
  for pid in "${pids[@]}"; do wait "$pid" 2>/dev/null || true; done
  rm -rf "$log_dir"
}
trap cleanup EXIT
dotnet build ReverseProxyLab.csproj -c Release
dll=bin/Release/net10.0/ReverseProxyLab.dll
dotnet "$dll" catalog > "$log_dir/catalog.log" 2>&1 &
pids+=("$!")
dotnet "$dll" inventory > "$log_dir/inventory.log" 2>&1 &
inventory_pid=$!
pids+=("$inventory_pid")
dotnet "$dll" proxy > "$log_dir/proxy.log" 2>&1 &
pids+=("$!")

if ! python3 smoke.py routes; then cat "$log_dir"/*.log; exit 1; fi
for pid in "${pids[@]}"; do
  if ! kill -0 "$pid" 2>/dev/null; then
    echo "A lab process exited; ensure ports 5084–5086 aren't already in use." >&2
    cat "$log_dir"/*.log
    exit 1
  fi
done
kill "$inventory_pid"
wait "$inventory_pid" || true
if ! python3 smoke.py offline; then cat "$log_dir"/*.log; exit 1; fi
