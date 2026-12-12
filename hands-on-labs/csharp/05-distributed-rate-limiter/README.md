# Lab 05: Share a rate limit across two C# instances with Redis

A process-local counter gives each API instance its own allowance. Run two copies of one ASP.NET Core application and have them share one **four-request, twelve-second fixed window** per synthetic client in real Redis. This exercise uses local Docker Compose, Bash and Python 3. No actual booking is made.

Read the [rate-limiting lesson](../../../03-traffic-and-delivery/10-rate-limiting.md) if the terms are unfamiliar.

## 1. Run the complete exercise

From the repository root:

```sh
bash hands-on-labs/csharp/05-distributed-rate-limiter/check-local.sh
```

Ten concurrent requests alternate between ports 5087 and 5088. Across both processes you should get exactly four HTTP 200 results and six HTTP 429 results. The script checks that a second client has its own allowance, the original client gets a fresh window after expiry, and both warmed APIs return 503 after Redis stops. It uses a dedicated Compose project and removes it on exit.

## 2. See the HTTP boundary

In the lab directory, start manual mode:

```sh
docker compose build api-a
docker compose up -d --no-build
```

Once both apps are live, send eight requests using the **same synthetic ID**. This loop helps all eight land within one window:

```sh
for port in 5087 5088 5087 5088 5087 5088 5087 5088; do
  curl -s -o /dev/null -w '%{http_code}\n' -X POST "http://127.0.0.1:$port/admissions/manual-demo"
done
```

Run them within one twelve-second window. The first four across both ports succeed; denied calls return 429 with `Retry-After`. A syntactically invalid client ID returns 400. Stop Redis with `docker compose stop redis` and try again: you should get 503 because the limiter cannot confirm admission. Clean up with `docker compose down`. Redis has no published host port.

## 3. Follow one admission

1. [Program.cs](Program.cs) checks the synthetic identifier and calls a shared Redis connection. With several API copies, using one Redis key per client and policy version makes the counter shared.
2. [FixedWindow.cs](FixedWindow.cs) performs the read, allowed increment, and expiry decision as one Redis script. The first accepted admission starts a countdown using Redis TTL. Subsequent decisions do not slide that window. Redis serializes script execution, so two instances cannot both consume the last permit.
3. The script returns an admission decision, usage count and remaining time. The HTTP handler distinguishes policy denial (429) from missing or unavailable authority (503). Redis connection and command timeouts are bounded in the sample.
4. [Compose](compose.yaml) starts real Redis and two distinct app containers from one image. [The test](smoke.py) samples both; it does not model a globally replicated Redis cluster.

## 4. Reason about the limits

A caller can spend one permit to start a window, three near its end, and four more just after expiry. This policy does not guarantee a sliding twelve-second maximum. The route ID is a lab fixture, not trusted production identity: authenticate users and derive keys server-side. A timed-out mutation might have reached Redis even if the API could not read its reply; this lab rejects rather than granting uncertain work. Redis restart or failover may lose or reset counts; production safety may need separately bounded backend capacity and a measured recovery plan.

**Practice:** Change the sample limit to two and update the test's expectations. Then explain why returning 429 during Redis downtime would be misleading: denial should mean the authority found the budget exhausted, not that the authority could not be reached.

[Redis counter and rate-limiter patterns](https://redis.io/docs/latest/commands/incr/)
