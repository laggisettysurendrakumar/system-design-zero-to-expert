# Service Discovery

[Previous lesson](04-service-oriented-architecture.md) · [Module index](README.md) · [Next lesson](06-circuit-breaker.md)

## What it means

**Service discovery** lets software find a usable address for a service by name, even when its running instance addresses change. A registry or name service maps a stable name to endpoints; the caller or a proxy then routes the connection.

## Why it matters

App instances are restarted and scaled. Hard-coded addresses can send requests to dead machines or prevent new instances from receiving traffic. Discovery gives deployments a way to move without changing every caller.

## Everyday analogy

A switchboard directs calls to whichever cashier is available instead of asking customers to memorize every extension. A printed list saved yesterday may be out of date.

## Follow a booking request

1. Deploy several booking backends and expose a stable service name.
2. Mark eligible endpoints through readiness. DNS or a registry can advertise addresses or a front-door address for routing.
3. A client or proxy looks up the name and connects. Cached records and existing connections may keep some clients on an older path.
4. During rollout, stop new traffic to retiring instances and drain in-flight work within a deadline.

## Worked example

An instance is removed from discovery at noon, but a caller retains a connection for another minute. Updating the registry alone does not move that existing connection. Coordinate backend draining, client connection policy and discovery freshness instead of assuming routing changes are immediate.

## Design tradeoffs and production signals

Choose the deployment platform's supported discovery when possible. Client-side discovery gives callers control but spreads complexity; a proxy can centralize policy and become a dependency. Track stale endpoints, name lookup errors, readiness changes, connection churn and routing latency.

## Practice

A new worker registered an address but is still loading its cache. Should discovery send it full traffic immediately?

<details>
<summary>Worked answer</summary>

Not necessarily. Use readiness and gradual admission where appropriate. Registration is a fact about existence, not a proof that the worker can meet service targets.

</details>

[Primary reading](https://kubernetes.io/docs/concepts/services-networking/service/)
