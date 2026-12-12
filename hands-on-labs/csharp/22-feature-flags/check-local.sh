#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
work=$(mktemp -d)
pid=
cleanup() {
  rc=$?
  trap - EXIT
  if [[ -n "$pid" ]]; then kill "$pid" 2>/dev/null || true; wait "$pid" 2>/dev/null || true; fi
  if ((rc)); then cat "$work/app.log" 2>/dev/null || true; fi
  rm -rf -- "$work"
  exit "$rc"
}
trap cleanup EXIT
cp flags.json "$work/flags.json"
dotnet build -c Release --nologo
: >"$work/app.log"
dotnet bin/Release/net10.0/FlagLab.dll "$work/flags.json" >"$work/app.log" 2>&1 & pid=$!
python3 verify.py "$work"
