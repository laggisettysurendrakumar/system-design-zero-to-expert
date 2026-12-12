#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
work=$(mktemp -d)
suffix=$(printf '%s' "${work##*.}" | tr '[:upper:]' '[:lower:]')
dc=(docker compose --project-name "notices-$suffix")
cleanup() {
  rc=$?
  trap - EXIT
  if ((rc)); then "${dc[@]}" logs || true; cat "$work"/*.log 2>/dev/null || true; fi
  "${dc[@]}" down -v --remove-orphans >/dev/null 2>&1 || true
  rm -rf -- "$work"
  exit "$rc"
}
trap cleanup EXIT
run() { "${dc[@]}" run --rm -T --no-deps toolbox "$@"; }
"${dc[@]}" build toolbox
"${dc[@]}" up -d --wait --wait-timeout 90 rabbit redis
run publish notice-a welcome
run publish notice-b reminder
run publish notice-a welcome
run publish notice-a reminder
[[ $(run counts) == 'COUNTS 4 0' ]]
[[ $(run inspect notice-a) == 'PENDING' && $(run inspect notice-b) == 'PENDING' ]]

set +e
"${dc[@]}" run --rm -T --no-deps -e LAB_CRASH_ID=notice-a toolbox worker >"$work/crash.log" 2>&1
exit_code=$?
set -e
[[ "$exit_code" == 73 ]]
grep -Fx 'CRASH BEFORE ACK notice-a' "$work/crash.log"
run inspect notice-a >"$work/before.json"

# Retry is delivered by RabbitMQ when the dead consumer's connection is closed.
run worker-drain 4 >"$work/recovery.log"
grep -Fx 'REDELIVERED notice-a' "$work/recovery.log"
[[ $(grep -Fxc 'DUPLICATE notice-a' "$work/recovery.log") == 2 ]]
grep -Fx 'DELIVERED notice-b' "$work/recovery.log"
grep -Fx 'REJECTED CONFLICT notice-a' "$work/recovery.log"
for ((i=0; i<12; i++)); do
  seen=$(run counts)
  [[ "$seen" == 'COUNTS 0 1' ]] && break
  sleep 0.2
done
[[ "$seen" == 'COUNTS 0 1' ]]
run peek-dead >"$work/dead.json"
run inspect notice-a >"$work/after.json"
run inspect notice-b >"$work/second.json"
python3 - "$work" <<'PY'
import json
from pathlib import Path
import sys
root = Path(sys.argv[1])
before, after, second = [json.loads((root / name).read_text()) for name in ("before.json", "after.json", "second.json")]
assert before == after and after["Notice"] == {"Id": "notice-a", "Template": "welcome"}
assert second["Notice"] == {"Id": "notice-b", "Template": "reminder"}
assert json.loads((root / "dead.json").read_text()) == {"Notice": {"Id": "notice-a", "Template": "reminder"}, "Reason": "rejected"}
assert after["DeliveryId"] and second["DeliveryId"] and after["DeliveryId"] != second["DeliveryId"]
print("PASS stopped-worker backlog, crash/redelivery, one unchanged inbox receipt, conflict isolated")
PY
