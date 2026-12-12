#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
work=$(mktemp -d)
export KUBECONFIG="$work/kubeconfig"
cluster="quotes-$RANDOM-$$"
namespace=course-quotes
k=(kubectl --context "kind-$cluster" -n "$namespace")
forward=
cleanup() {
    rc=$?
    trap - EXIT
    if [[ -n "$forward" ]]; then kill "$forward" 2>/dev/null || true; wait "$forward" 2>/dev/null || true; fi
    if ((rc)); then
        "${k[@]}" get all -o wide || true
        "${k[@]}" describe pods || true
        cat "$work"/forward.log 2>/dev/null || true
    fi
    kind delete cluster --name "$cluster" >/dev/null 2>&1 || true
    rm -rf -- "$work"
    exit "$rc"
}
trap cleanup EXIT
docker build -t course/kubernetes-lab:v1 .
kind create cluster --name "$cluster" --wait 100s
kind load docker-image course/kubernetes-lab:v1 --name "$cluster"
"${k[@]}" create namespace "$namespace"
"${k[@]}" apply -f lab.yaml
"${k[@]}" rollout status deployment/quotes --timeout=120s
probe() {
    "${k[@]}" get endpointslices -l kubernetes.io/service-name=quotes -o json > "$work/endpoints.json"
    "${k[@]}" port-forward --address 127.0.0.1 svc/quotes :80 > "$work/forward.log" 2>&1 & forward=$!
    python3 verify.py "$work" "$1" "${2:-}"
    kill "$forward"
    wait "$forward" || true
    forward=
}
probe v1
old=$("${k[@]}" get pods -l app=quotes -o jsonpath='{.items[0].metadata.name}')
"${k[@]}" delete pod "$old" --wait=true --timeout=60s
"${k[@]}" wait pods -l app=quotes --for=condition=Ready --timeout=90s
probe v1 "$old"
"${k[@]}" set env deployment/quotes COURSE_REVISION=v2
"${k[@]}" rollout status deployment/quotes --timeout=120s
probe v2
"${k[@]}" rollout undo deployment/quotes
"${k[@]}" rollout status deployment/quotes --timeout=120s
probe v1
