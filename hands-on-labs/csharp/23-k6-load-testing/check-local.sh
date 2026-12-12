#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
work=$(mktemp -d)
suffix=${work##*.}
suffix=$(printf '%s' "$suffix" | tr '[:upper:]' '[:lower:]')
network="course-k6-$suffix"
api="course-k6-api-$suffix"
image="course/k6-lab:$suffix"
runner="grafana/k6:2.0.0"
created_network=false
created_image=false
created_api=false
cleanup() {
    rc=$?
    trap - EXIT
    if ((rc)); then
        if "$created_api"; then docker logs "$api" || true; fi
        cat "$work"/*.log 2>/dev/null || true
    fi
    if "$created_api"; then docker rm -f "$api" >/dev/null 2>&1 || true; fi
    if "$created_network"; then docker network rm "$network" >/dev/null 2>&1 || true; fi
    if "$created_image"; then docker image rm "$image" >/dev/null 2>&1 || true; fi
    rm -rf -- "$work"
    exit "$rc"
}
trap cleanup EXIT
docker build -t "$image" .
created_image=true
docker pull "$runner"
docker network create --internal "$network"
created_network=true
docker run -d --name "$api" --network "$network" --network-alias quote-api "$image"
created_api=true
for ((attempt=0; attempt<30; attempt++)); do
    if docker exec "$api" dotnet LoadLab.dll --probe; then break; fi
    sleep 0.25
done
docker exec "$api" dotnet LoadLab.dll --probe

run_k6() {
    docker run --rm -i --network "$network" -e "COURSE_PROFILE=$1" "$runner" run - <quotes.js
}
run_k6 baseline | tee "$work/baseline.log"
set +e
run_k6 fault 2>&1 | tee "$work/fault.log"
fault_code=${PIPESTATUS[0]}
set -e
if [[ "$fault_code" != 99 ]] || ! grep -q 'COURSE_OBSERVED_SYNTHETIC_503' "$work/fault.log"; then
    printf 'Expected k6 threshold failure (99) with a confirmed synthetic 503, got %s\n' "$fault_code" >&2
    exit 1
fi
echo "PASS baseline met thresholds; fault run returned synthetic HTTP 503 and failed thresholds"
