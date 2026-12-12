# Redis

[Previous lesson](14-cache-invalidation.md) · [Module index](README.md) · [Next lesson](16-memcached.md)

**Before you start.** Recognize a key, serialized value and expiry.

**Learning objective.** Design a Redis key that survives changes to language and value format.

## What it means

**Redis** is a networked data store commonly used for shared caching. It offers values and structures such as strings, hashes, counters and sorted sets. It can be configured with expiration, eviction, persistence and replication; those choices change its behavior.

## Why it matters

A fleet of booking API instances can reuse the same public event data instead of keeping separate copies. Redis still adds a network dependency and does not automatically load your database or enforce booking rules.

## Everyday analogy

A quick-access cabinet shared by all clerks can hold popular leaflets and counters. It is faster than repeatedly visiting the archive. If the cabinet runs out of room or is inaccessible, clerks need a safe way to continue without confusing the cabinet with the official ledger.

## Follow a booking request

1. Choose a key such as `catalog:v2:event:123:te` for a public event summary with Telugu text.
2. Read from Redis with a bounded timeout. On a miss, load from the source, set the value and its expiry together where possible, and protect concurrent fills.
3. Set a memory budget and choose an eviction policy that matches the role of this instance.
4. Authenticate and restrict service access. If records are important as more than a disposable cache, explicitly verify durability and failover; do not infer them from the name Redis.

## Worked example

A cache operation takes 3 ms, but a miss also needs an 80 ms origin call. Ignoring the fill and connection setup, a miss is roughly 83 ms, not 3 ms. The benefit depends on hit frequency and load saved; a rarely used key can add overhead on almost every request.

## Decision walkthrough — Read Redis card

The cinema changes its summary format from a title string to a structured card. Give the new reader a versioned namespace. Include language and the tenant wherever event IDs overlap. Deploy readers that can rebuild missing cards from the catalog before retiring the earlier namespace. With 10,000 shows, three languages and two live formats, a rollout could temporarily create 60,000 entries. At 2 kB each that is 120 MB before Redis overhead.

```mermaid
flowchart TD
  A["Read Redis card"] --> B{"Expected format and language?"}
  B -->|Yes| C["Return card"]
  B -->|No| D["Reload from catalog"]
  D --> E{"Valid rebuilt value?"}
  E -->|Yes| C
  E -->|No| F["Report catalog error"]
```

**A second domain.** A recipe application stores public ingredient lists by recipe and language. Personal substitutions belong outside that shared value. After a failed deployment, restore the previous reader with its own namespace and check source load as keys warm.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
def key(tenant,event,lang,version):
    return f"{tenant}:catalog:v{version}:event:{event}:{lang}"
keys = {key(t,123,l,v) for t in ["east","west"] for l in ["te","en"] for v in [1,2]}
print(len(keys),key("east",123,"te",2))
```

Expected output

```text
8 east:catalog:v2:event:123:te
```

The eight combinations must remain distinct. The model assumes controlled identifiers. Compare the Redis keys, serialization and expiration in Lab 06. A key name cannot substitute for authorization.

## Design tradeoffs and production signals

Choose Redis when shared low-latency lookups or its data structures are genuinely useful. Layer retries carefully during an outage and degrade within origin capacity. Monitor cache timeouts, memory use, evictions, connection counts, slow commands, and source pressure. Avoid mixing disposable cache and important state under an incompatible eviction policy.

## Practice

A Redis cache fails and every application instance starts querying SQL directly. What protects SQL besides restoring Redis?

<details>
<summary>Worked answer</summary>

Bound the number of concurrent fills, combine misses for popular keys, shed optional traffic, and serve approved stale local data where safe. Verify this failure path before depending on it.

</details>

## Interview scenario

What happens if a worker stops between setting the value and adding its expiry?

<details>
<summary>Worked answer</summary>

The entry may persist longer than intended. Use a single write with expiration where supported and inspect existing keys for missing expiry during recovery.

</details>

## What to remember

Version the representation and include every dimension that changes the shared value.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://redis.io/docs/latest/develop/use/)
