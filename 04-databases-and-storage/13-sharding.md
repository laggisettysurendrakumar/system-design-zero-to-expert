# Sharding

[Previous lesson](12-multi-leader-replication.md) · [Module index](README.md) · [Next lesson](14-partitioning.md)

**Before you start.** Understand primary keys and the difference between a copy and a subset.

**Learning objective.** Choose a shard key from transaction boundaries and quantify skew before moving data.

## What it means

**Sharding** spreads distinct subsets of a dataset across separate database instances or cluster partitions that can scale independently. A **shard key** is the field or combination used to decide which subset owns a record. Replication copies data; sharding divides it. A shard can itself have replicas.

## Why it matters

One database eventually faces limits on storage or throughput. Sharding grows capacity, but a query or update that touches several shards becomes harder to run, coordinate, and recover.

## Everyday analogy

A city has several libraries, each responsible for a different neighborhood's loans. A local loan stays simple; a city-wide query needs results from multiple branches. If one neighborhood is unusually busy, dividing by neighborhood doesn't guarantee equal work.

## Follow a booking request

1. Consider routing all seats for an event by `event_id` so adjacent-seat holds and event seat maps can stay local.
2. Map keys through a routing layer or directory rather than embedding permanent server addresses in the application.
3. Identify operations that cross shards, such as a customer's bookings for many events. Use a customer-oriented projection or merge explicitly when the latency and freshness goals allow it.
4. Plan how to copy, catch up, validate, and switch ownership when moving data. Ensure only the correct shard accepts each write during cutover.

## Worked example

Ten shards may each handle 1,000 operations/s, but if one event draws 2,000 seat operations/s on one shard, the aggregate 10,000/s capacity does not fix that event. Isolate the hot event, remove unnecessary read traffic from its write shard, or reconsider the division only if invariants still hold.

## Where should a family booking live?

A cinema customer chooses A12 and A13 together. Routing by event ID puts both seats on one shard so a local transaction can reserve them together. Routing by customer ID would place different buyers on different shards even when competing for A12. The design would then need a separate authority for inventory.

A customer’s booking history now spans events. Asking ten shards for their newest 20 results can return up to 200 candidates for the application to merge into one page of 20. A customer-indexed history view reduces that work but needs a repair path if updates are delayed. Return a confirmed receipt directly while the view catches up.

To move a hot event, copy a consistent snapshot to the destination, replay changes since the snapshot, briefly stop source writes and verify the final position. Switch the routing version and reject old routes at the source. If copying fails before cutover, keep the source authoritative. Once destination writes begin, switching back requires reconciling those newer changes first.

**Delivery platform.** Grouping parcels by depot makes a dispatch manifest local. A national tracking lookup needs a way to find the current depot. Keep a directory by parcel ID and handle stale routes during transfers with a bounded refresh and retry.

```mermaid
flowchart TD
A[Seat request] --> B[Resolve event and routing version]
B --> C{Owner accepts version?}
C -->|Yes| D[Claim seats in one transaction]
C -->|No| E[Refresh directory]
E --> F{New owner verified?}
F -->|Yes| G[Retry with same request ID]
F -->|No| H[Defer and reconcile]
```

## Experiment — Find the overloaded shard

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
from collections import Counter
traffic = {10: 2000, 11: 300, 12: 400, 20: 100}
for count in [10, 20]:
    loads = Counter()
    for event, rate in traffic.items():
        loads[event % count] += rate
    print(count, sorted(loads.items()), max(loads.values()))
```

Expected output

```text
10 [(0, 2100), (1, 300), (2, 400)] 2100
20 [(0, 100), (10, 2000), (11, 300), (12, 400)] 2000
```

The first number is the shard count. Only nonempty shards appear. Doubling the pool separates events 10 and 20 but leaves event 10 above the 1,000 operations/s target. This toy remainder rule also moves keys when the divisor changes. A versioned directory permits more selective moves.

**[C# lab](../hands-on-labs/csharp/09-postgres-transaction-isolation/README.md)** — Trace the competing buyers on one database. Identify the shared row they depend on and explain what would break if each shard held its own writable copy.

## Design tradeoffs and production signals

Pick keys based on query locality, growth, and traffic skew. A uniformly distributed key can scatter reads; a locality-friendly key can concentrate writes. Monitor per-shard traffic, storage, tail latency, cross-shard query rates and migration lag. Verify global requirements, including uniqueness and transactions, against the database's actual cross-shard guarantees.

## Practice

Why not shard by random booking ID if all booking IDs are evenly distributed?

<details>
<summary>Worked answer</summary>

It balances storage but scatters bookings for an event. Unless another mechanism owns seat claims, it also makes the key booking invariant a cross-shard problem. Choose a key around the important correctness and access patterns, not distribution alone.

</details>

## Interview scenarios

1. Of 2,000 operations per second, 1,400 are public map reads. Can caching help?
2. A history query loses one shard. Is a page of 20 results sufficient?

<details>
<summary>Worked answers</summary>

1. Serving 80% of those reads elsewhere removes 1,120 operations per second. The remaining 880 fit a 1,000-operation budget if the measured capacity holds for the new mix.
2. The missing shard may contain the newest booking. Retry within a deadline or label the page incomplete. Avoid advancing a permanent cursor past unseen results.

</details>

## Key takeaways

Keep competing claims together. Check the busiest shard, cross-shard queries and ownership changes before expanding the pool.

## References

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/sharding)
