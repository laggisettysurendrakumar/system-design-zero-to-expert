# Service Discovery

[Previous lesson](04-service-oriented-architecture.md) · [Module index](README.md) · [Next lesson](06-circuit-breaker.md)

**Before you start.** Know that a service name may resolve to changing endpoints.

**Learning objective.** Explain why a healthy replacement can coexist with connection errors.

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

## Decision walkthrough — Resolve booking endpoint

Booking has three instances. A deployment removes one address and adds another. A caller with an old connection may keep trying the retired address after discovery has changed. Stop routing new work before shutdown, allow active work to finish and rotate connections within a bounded lifetime. A failed read can try another ready endpoint. A failed hold needs an outcome lookup using its original attempt ID before any repeat.

```mermaid
flowchart TD
  A["Resolve booking endpoint"] --> B{"Ready endpoint cached?"}
  B -->|Yes| C["Connect within deadline"]
  B -->|No| D["Refresh service membership"]
  D --> E{"Ready endpoint found?"}
  E -->|Yes| C
  E -->|No| F["Fail fast or use safe fallback"]
```

**A second domain.** A courier app resolves a dispatch service. If clients cache addresses for 60 seconds while instances drain for only 15 seconds, a client that resolved immediately before withdrawal could retain an unusable address for about 45 seconds.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
old = {"A","B","C"}
current = {"B","C","D"}
print(sorted(old-current),sorted(current-old),len(old.intersection(current)))
```

Expected output

```text
['A'] ['D'] 2
```

A is stale and D is newly available. The two shared endpoints can continue serving. In Lab 21 identify the stable service name and the changing workloads behind it.

## Design tradeoffs and production signals

Choose the deployment platform's supported discovery when possible. Client-side discovery gives callers control but spreads complexity; a proxy can centralize policy and become a dependency. Track stale endpoints, name lookup errors, readiness changes, connection churn and routing latency.

## Practice

A new worker registered an address but is still loading its cache. Should discovery send it full traffic immediately?

<details>
<summary>Worked answer</summary>

Not necessarily. Use readiness and gradual admission where appropriate. Registration is a fact about existence, not a proof that the worker can meet service targets.

</details>

## Interview scenario

The registry is unreachable. Should clients discard their entire last known list?

<details>
<summary>Worked answer</summary>

For a short bounded period use known healthy endpoints if policy permits. Limit stale use, observe failures and refresh gradually. Exclusive write authority still needs separate validation.

</details>

## What to remember

Discovery locates candidates. Readiness, connection reuse and safe retries determine request behavior.

## Further reading and practice

[C# lab — kubernetes deployment](../hands-on-labs/csharp/21-kubernetes-deployment/README.md)

[Primary reading](https://kubernetes.io/docs/concepts/services-networking/service/)
