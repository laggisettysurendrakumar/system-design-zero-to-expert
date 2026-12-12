# Cache Stampede

[Previous lesson](17-distributed-caching.md) · [Module index](README.md) · [Next lesson](19-cache-penetration.md)

**Before you start.** Understand a cache miss and concurrent callers.

**Learning objective.** Estimate duplicate source loads and decide how waiting readers recover.

## What it means

A **cache stampede** happens when many callers see the same popular key missing or expired and try to rebuild it simultaneously. **Request coalescing** means sharing one ongoing load among callers that need the same value.

## Why it matters

One expensive read might be fine. Hundreds of identical reads at the same moment can overload the origin, stretch latency, and trigger more timeouts. The cache can make ordinary traffic fast while hiding this failure path.

## Everyday analogy

A timetable disappears from the reception desk. If every visitor calls the office independently, the phone lines jam. The clerk can request one fresh copy and tell the others it is on its way.

## Follow a booking request

1. An event page entry expires during a launch. The first miss starts a bounded source fetch.
2. Other requests for the same key join that operation instead of launching their own; each caller has its own wait deadline.
3. If allowed, serve a bounded stale public copy while the source refreshes. Do not use stale data to confirm reservations.
4. After a failed fill, retry under backoff and origin limits. If coordination spans instances, account for lease expiry, duplicate loaders and delayed writes.

## Worked example

Five hundred readers arrive during an 80 ms miss. Without coalescing there can be 500 source calls. If 10 independent app instances each coalesce locally and callers are spread across them, there may still be up to 10 source calls. Shared coordination can reduce that further, but adds failure modes you should measure.

## Decision walkthrough — Request missing card

A cinema summary expires while 500 requests per second arrive. A source load takes 200 ms. About 100 callers can observe the same miss before the first response. Combine concurrent requests for that key so one worker loads while the others await its result. Give the leader a deadline. If it fails, release waiters and clear the in-flight entry even on exceptions. Let only one new attempt refresh after a short delay.

```mermaid
flowchart TD
  A["Request missing card"] --> B{"Refresh already running?"}
  B -->|Yes| C["Await shared result"]
  B -->|No| D["Attempt to start refresh"]
  D --> E{"Leader assigned?"}
  E -->|Yes| C
  E -->|No| F["Release waiters and clear pending work"]
```

**A second domain.** A weather map needs one expensive render per city. A single global lock would make Pune wait for Hyderabad. Use one in-flight operation per city and map version so unrelated renders can progress.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
requests = ["A"]*100 + ["B"]*5
leaders = set(requests)
print(len(requests),len(leaders),len(requests)-len(leaders))
```

Expected output

```text
105 2 103
```

Assuming complete overlap within each group, two loads serve 105 requests. The set counts potential leaders without implementing synchronization. Run Lab 07 to observe actual concurrent callers sharing a refresh.

## Design tradeoffs and production signals

Use per-key coalescing or refresh ahead for reused costly values. Do not let a stuck loader block indefinitely. Keep freshness and cancellation semantics explicit, and monitor concurrent fills, waiter time, source peak rate and shared-fill errors. Stagger expiry for many keys; that addresses a related but different problem.

## Practice

Will randomizing the TTL of one hot key prevent all requests that see it expire from starting their own fill?

<details>
<summary>Worked answer</summary>

No. It changes when that key expires, but callers can still pile onto the same miss. Use coalescing, early refresh, or permitted stale reuse for this per-key problem.

</details>

## Interview scenario

Eight processes each combine requests locally. Is the database guaranteed a single call?

<details>
<summary>Worked answer</summary>

Up to eight leaders can still exist for one key. Compare that cost with the complexity of cross-process coordination. Bound total database concurrency either way.

</details>

## What to remember

Combine work per key, limit waiting and make failure release the next refresh.

## Further reading and practice

[C# lab — cache stampede](../hands-on-labs/csharp/07-cache-stampede/README.md)

[Primary reading](https://redis.io/docs/latest/develop/use/patterns/distributed-locks/)
