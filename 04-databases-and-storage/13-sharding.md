# Sharding

[Previous lesson](12-multi-leader-replication.md) · [Module index](README.md) · [Next lesson](14-partitioning.md)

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

## Design tradeoffs and production signals

Pick keys based on query locality, growth, and traffic skew. A uniformly distributed key can scatter reads; a locality-friendly key can concentrate writes. Monitor per-shard traffic, storage, tail latency, cross-shard query rates and migration lag. Verify global requirements, including uniqueness and transactions, against the database's actual cross-shard guarantees.

## Practice

Why not shard by random booking ID if all booking IDs are evenly distributed?

<details>
<summary>Worked answer</summary>

It balances storage but scatters bookings for an event. Unless another mechanism owns seat claims, it also makes the key booking invariant a cross-shard problem. Choose a key around the important correctness and access patterns, not distribution alone.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/sharding)
