#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
work=$(mktemp -d)
export KUBECONFIG="$work/kubeconfig"
suffix=$(printf '%s' "${work##*.}" | tr '[:upper:]' '[:lower:]')
cluster="expert-$suffix"
gateway_image="course/expert-gateway:$suffix"
commerce_image="course/expert-commerce:$suffix"
k6_image="grafana/k6:2.0.0"
k=(kubectl --context "kind-$cluster")
pfpid=
cleanup() {
  rc=$?
  trap - EXIT
  if [[ -n "$pfpid" ]]; then kill "$pfpid" 2>/dev/null || true; wait "$pfpid" 2>/dev/null || true; fi
  if ((rc)); then
    for ns in source recovered; do
      "${k[@]}" -n "$ns" get pods,pvc,jobs -o wide || true
      for deploy in gateway postgres rabbit orders inventory payments; do
        "${k[@]}" -n "$ns" logs "deployment/$deploy" --tail=60 || true
      done
      "${k[@]}" -n "$ns" logs job/gateway-load --tail=40 || true
    done
    cat "$work/forward.log" 2>/dev/null || true
  fi
  kind delete cluster --name "$cluster" >/dev/null 2>&1 || true
  docker image rm "$gateway_image" "$commerce_image" >/dev/null 2>&1 || true
  rm -rf -- "$work"
  exit "$rc"
}
trap cleanup EXIT

docker build -t "$gateway_image" .
docker build -t "$commerce_image" ../03-event-driven-commerce
docker pull "$k6_image"
kind create cluster --name "$cluster" --wait 120s
kind load docker-image "$gateway_image" "$commerce_image" "$k6_image" --name "$cluster"

bootstrap() {
  local ns=$1 admin orders inventory payments broker signing
  admin=$(openssl rand -hex 16)
  orders=$(openssl rand -hex 16)
  inventory=$(openssl rand -hex 16)
  payments=$(openssl rand -hex 16)
  broker=$(openssl rand -hex 16)
  signing=$(openssl rand -base64 48)
  "${k[@]}" create namespace "$ns"
  "${k[@]}" -n "$ns" create configmap database-init --from-file=10-create.sh=infra/init.sh
  "${k[@]}" -n "$ns" create secret generic postgres-credentials \
    --from-literal=POSTGRES_USER=postgres --from-literal=POSTGRES_PASSWORD="$admin" \
    --from-literal=ORDERS_PASSWORD="$orders" --from-literal=INVENTORY_PASSWORD="$inventory" \
    --from-literal=PAYMENTS_PASSWORD="$payments"
  "${k[@]}" -n "$ns" create secret generic app-postgres \
    --from-literal="orders=Host=postgres;Database=orders_lab;Username=orders_lab;Password=$orders;Timeout=4;Command Timeout=6;SSL Mode=Disable" \
    --from-literal="inventory=Host=postgres;Database=inventory_lab;Username=inventory_lab;Password=$inventory;Timeout=4;Command Timeout=6;SSL Mode=Disable" \
    --from-literal="payments=Host=postgres;Database=payments_lab;Username=payments_lab;Password=$payments;Timeout=4;Command Timeout=6;SSL Mode=Disable"
  "${k[@]}" -n "$ns" create secret generic broker-credentials \
    --from-literal=RABBITMQ_DEFAULT_USER=expert_lab --from-literal=RABBITMQ_DEFAULT_PASS="$broker"
  "${k[@]}" -n "$ns" create secret generic gateway-key --from-literal=key="$signing"
  "${k[@]}" -n "$ns" apply -f infra/services.yaml
  "${k[@]}" -n "$ns" rollout status deploy/postgres --timeout=180s
  "${k[@]}" -n "$ns" rollout status deploy/rabbit --timeout=180s
  "${k[@]}" -n "$ns" rollout status deploy/redis --timeout=180s
}
apply_apps() {
  local ns=$1 role
  sed -e "s|course/expert-gateway:local|$gateway_image|g" \
      -e "s|course/expert-commerce:local|$commerce_image|g" infra/apps.yaml |
    "${k[@]}" -n "$ns" apply -f -
  for role in orders inventory payments gateway; do
    "${k[@]}" -n "$ns" rollout status "deployment/$role" --timeout=120s
  done
}
setup_gateway() {
  local ns=$1 attempt port
  if [[ -n "$pfpid" ]]; then kill "$pfpid" 2>/dev/null || true; wait "$pfpid" || true; fi
  "${k[@]}" -n "$ns" port-forward --address 127.0.0.1 svc/gateway :8080 >"$work/forward.log" 2>&1 & pfpid=$!
  port=
  for ((attempt=0; attempt<40; attempt++)); do
    port=$(sed -n 's/^Forwarding from 127\.0\.0\.1:\([0-9][0-9]*\) ->.*$/\1/p' "$work/forward.log")
    [[ -n "$port" ]] && break
    sleep 0.2
  done
  [[ "$port" =~ ^[1-9][0-9]*$ ]]
  origin="http://127.0.0.1:$port"
  read_token=$("${k[@]}" -n "$ns" exec deploy/gateway -- dotnet Gateway.dll mint shop:read)
  write_token=$("${k[@]}" -n "$ns" exec deploy/gateway -- dotnet Gateway.dll mint shop:write)
}
probe() {
  EXPERT_READ_TOKEN="$read_token" EXPERT_WRITE_TOKEN="$write_token" python3 verify.py "$1" "$origin"
}
write_pg() {
  local ns=$1 database=$2 query=$3
  "${k[@]}" -n "$ns" exec deploy/postgres -- psql -qAt -v ON_ERROR_STOP=1 -U postgres -d "$database" -c "$query"
}
wait_absent() {
  local selector=$1 attempt pods
  for ((attempt=0; attempt<60; attempt++)); do
    pods=$("${k[@]}" -n source get pods -l "$selector" -o name) || return 1
    [[ -z "$pods" ]] && return 0
    sleep 1
  done
  return 1
}
drained() {
  local db queue_stats pending=0
  queue_stats=$("${k[@]}" -n source exec deploy/rabbit -- rabbitmqctl -q list_queues name messages_ready messages_unacknowledged) || return 1
  for db in orders_lab inventory_lab payments_lab; do
    local count
    count=$(write_pg source "$db" 'SELECT count(*) FROM outbox WHERE NOT sent') || return 1
    pending=$((pending+count))
  done
  [[ "$pending" == 0 ]] &&
    awk '$1 ~ /^course\.commerce\./ {n++; bad += $2+$3} END {exit !(n==3 && bad==0)}' <<<"$queue_stats"
}
quiesce() {
  local attempt
  # Do not admit new writes while establishing the backup cutoff.
  "${k[@]}" -n source scale deploy/gateway --replicas=0
  wait_absent "app=gateway"
  for ((attempt=0; attempt<30; attempt++)); do
    if drained; then break; fi
    sleep 0.5
  done
  [[ "$attempt" -lt 30 ]]
  "${k[@]}" -n source scale deploy/orders deploy/inventory deploy/payments --replicas=0
  wait_absent "app in (orders,inventory,payments)"
  drained
}
resume() {
  "${k[@]}" -n source scale deploy/orders deploy/inventory deploy/payments --replicas=1
  for role in orders inventory payments; do
    "${k[@]}" -n source rollout status "deploy/$role" --timeout=90s
  done
  "${k[@]}" -n source scale deploy/gateway --replicas=1
  "${k[@]}" -n source rollout status deploy/gateway --timeout=90s
}
snapshot() {
  local ns=$1
  write_pg "$ns" orders_lab "SELECT id, quantity, decline, status FROM orders ORDER BY id" &&
    write_pg "$ns" inventory_lab "SELECT id, quantity, state FROM holds ORDER BY id" &&
    write_pg "$ns" inventory_lab "SELECT sku, available FROM stock ORDER BY sku" &&
    write_pg "$ns" payments_lab "SELECT id, declined FROM payments ORDER BY id"
}

bootstrap source
apply_apps source
setup_gateway source
probe source
"${k[@]}" -n source logs deploy/gateway >"$work/gateway.log"
"${k[@]}" -n source logs deploy/orders >"$work/orders.log"
python3 verify.py trace "$origin" "$work/gateway.log" "$work/orders.log"

"${k[@]}" -n source scale deploy/inventory --replicas=0
"${k[@]}" -n source rollout status deploy/inventory --timeout=60s
probe outage
"${k[@]}" -n source scale deploy/inventory --replicas=1
"${k[@]}" -n source rollout status deploy/inventory --timeout=90s
probe available

"${k[@]}" -n source create configmap k6-script --from-file=load.js
"${k[@]}" -n source create secret generic k6-auth --from-literal=token="$read_token"
"${k[@]}" -n source apply -f infra/load-job.yaml
"${k[@]}" -n source wait --for=condition=complete job/gateway-load --timeout=60s
"${k[@]}" -n source logs job/gateway-load

quiesce
cutoff=$(date +%s)
snapshot source >"$work/cutoff.tsv"
for db in orders_lab inventory_lab payments_lab; do
  "${k[@]}" -n source exec deploy/postgres -- pg_dump -U postgres -Fc "$db" >"$work/$db.dump"
  [[ -s "$work/$db.dump" ]]
done
resume
setup_gateway source
probe witness
[[ $(write_pg source inventory_lab "SELECT available FROM stock WHERE sku='train'") == 7 ]]

disaster=$(date +%s)
bootstrap recovered
for db in orders_lab inventory_lab payments_lab; do
  "${k[@]}" -n recovered exec -i deploy/postgres -- pg_restore -U postgres -d "$db" --exit-on-error <"$work/$db.dump"
done
apply_apps recovered
setup_gateway recovered
probe restored
snapshot recovered >"$work/restored.tsv"
diff -u "$work/cutoff.tsv" "$work/restored.tsv"
[[ $(write_pg recovered inventory_lab "SELECT available FROM stock WHERE sku='train'") == 8 ]]
[[ $(write_pg recovered payments_lab "SELECT declined FROM payments WHERE id='durable-1'") == f ]]
[[ $(write_pg recovered payments_lab "SELECT count(*) FROM payments WHERE id='after-cutoff'") == 0 ]]
rto=$(($(date +%s)-disaster))
rpo=$(($disaster-$cutoff))
printf 'Observed lab recovery: RTO=%ss (objective <=300s); backup cutoff age=%ss (objective <=150s).\n' "$rto" "$rpo"
[[ "$rto" -le 300 && "$rpo" -le 150 ]]
setup_gateway source
probe source-witness
[[ $(write_pg source inventory_lab "SELECT available FROM stock WHERE sku='train'") == 7 ]]
echo "PASS isolated restore: original order and stock recovered; post-cutoff witness absent only from recovery"
