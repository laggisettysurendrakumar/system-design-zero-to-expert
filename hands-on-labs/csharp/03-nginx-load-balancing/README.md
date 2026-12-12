# Lab 03: Put NGINX in front of two C# web servers

Run a real NGINX container and two copies of one ASP.NET Core app. Each backend identifies itself so you can see who served a request. You need Docker with Compose v2, Bash and Python 3 for the automated exercise. The container build supplies .NET 10. Start with the [load-balancing lesson](../../../03-traffic-and-delivery/01-load-balancing.md) if this is new.

## 1. Run the automated exercise

From the repository root:

```sh
bash hands-on-labs/csharp/03-nginx-load-balancing/check-local.sh
```

The script builds the shared image, starts the stack, observes both backend IDs, stops B and checks that A is still reachable. It also checks that a nonconfigured path returns 404 and POST is blocked. Only host loopback port 5083 is published. Stop any unrelated process using that port before starting.

## 2. Keep the containers open for manual practice

From this lab directory:

```sh
docker compose build backend-a
docker compose up -d --no-build
```

Wait until both apps are listening. Then sample the public route:

```sh
curl -sS http://127.0.0.1:5083/backend
curl -sS http://127.0.0.1:5083/backend
```

Now stop B and check the same route:

```sh
docker compose stop backend-b
curl -sS http://127.0.0.1:5083/backend
```

When finished, clean up with `docker compose down`.

Once both apps are ready, repeated requests show both `a` and `b`. Startup order is not readiness: check `docker compose logs` and retry if you made an early request. After stopping B, successful responses identify A. Never run this demonstration against real booking traffic.

## 3. Follow the implementation

1. [Program.cs](Program.cs) returns the instance marker. Each container runs the same image defined by the [Dockerfile](Dockerfile).
2. [Compose](compose.yaml) defines internal hostnames `backend-a` and `backend-b`, and publishes only the NGINX listener to the host.
3. [NGINX](nginx.conf) uses default round robin for the upstream group and has bounded connection/read waits. Failure detection is passive: NGINX learns from failed attempts. The route intentionally accepts reads only.
4. [The smoke test](smoke.py) compares actual HTTP responses before and immediately after Compose reports B stopped, without a test-harness retry. This does not prove there was no interruption during the stop itself. It does not claim an exact alternating order across arbitrary workloads or active health checks.

## 4. Explain the tradeoff

More backend replicas can keep catalog reads available after one failure. They don't make independent seat claims safe; write correctness needs a shared authority. The lab stops an existing container, not one recreated at a new address. Dynamic name updates, active health probes, draining and overload tests need additional configuration or exercises in real systems.

**Practice:** Why not copy the same automatic retry policy to `POST /holds`? An upstream may have committed before it lost the response. Retrying a write needs an idempotency/outcome contract, not just another server.

[NGINX HTTP load balancing](https://nginx.org/en/docs/http/load_balancing.html)
