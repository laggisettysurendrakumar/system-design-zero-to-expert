# Lab 06: Implement Redis cache-aside in a C# web app

A cache saves a previously computed public catalog response. **Cache-aside** means the application, not Redis, decides how to fetch the source on a miss. The app uses a synthetic read-only source with an intentional 40 ms wait and real Redis in Docker. No external data or booking credentials are needed. Read the [cache-aside lesson](../../../05-caching/06-cache-aside.md) first if useful.

## 1. Run the complete exercise

Install Docker Compose v2, Bash and Python 3. From the repo root:

```sh
bash hands-on-labs/csharp/06-redis-caching/check-local.sh
```

The script builds the app, runs a real Redis container, and verifies miss, hit, five-second expiry, missing-record behavior, repair of an incomplete cached value, and an origin fallback after an already-running Redis stops. The HTTP port is 5089, published on loopback only. The temporary Compose project is removed when the test exits.

## 2. Inspect two identical requests

For manual practice, run `docker compose up -d --build` from this directory and wait for `/healthz` to respond. Then make two consecutive requests within five seconds:

```sh
curl -s http://127.0.0.1:5089/catalog/evt-10
curl -s http://127.0.0.1:5089/catalog/evt-10
```

The first response says `source`, the second `cache`, and the origin read count stays the same on a hit. Wait more than five seconds and repeat; the source is called again. Request `/catalog/unknown` twice to see two uncached 404 results. Stop Redis with `docker compose stop redis`, request an event, and look for `source-fallback`. Clean up with `docker compose down`.

## 3. Follow the code

1. [Program.cs](Program.cs) builds a bounded public key from the event ID and a versioned namespace. It reads a single, shared Redis connection.
2. On a hit it returns the JSON value; unreadable or incomplete data is treated as a miss. On a miss the application reads the synthetic origin. It fills Redis with a TTL only for a known event.
3. The demo returns the path it served and its process-local origin read count. These fields are test diagnostics, not a suggested production response contract.
4. If Redis is unavailable, the API can still consult the origin, but permits at most four simultaneous origin calls in this process. Beyond that it returns 503 rather than moving unlimited demand to the source. This is not a global limit across replicas. The smoke test verifies one fallback after startup; it does not directly exercise saturation of all four slots or a cold start without Redis.
5. [The black-box check](smoke.py) verifies the behavior through HTTP; [Compose](compose.yaml) keeps Redis on the private container network.

## 4. Know what this does not solve

The origin is deliberately immutable, so this lab does not implement update invalidation or protect against an old concurrent fill after an edit. For mutable data, specify your freshness promise, include access context in the cache key, and use an invalidation/version strategy that handles late fills. The short synthetic origin latency is not a benchmark. Per-key coalescing is a separate lab.

**Practice:** Why doesn't a 404 cached for five minutes always help? An event might be created before that marker expires. If you add negative caching, distinguish trusted absence from provider errors and decide how creation invalidates it.

[Cache-aside pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/cache-aside)
