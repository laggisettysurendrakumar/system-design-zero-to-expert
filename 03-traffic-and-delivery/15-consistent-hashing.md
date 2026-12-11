# Consistent Hashing

[Previous lesson](14-sliding-window.md) · [Module index](README.md) · [Next lesson](16-health-checks.md)

## What it means

**Consistent hashing** maps a key to a server in a way designed to move relatively few keys when servers join or leave. In the common **ring** model, keys and server positions share a circle; each key is assigned to the first server position clockwise, wrapping around if necessary.

## Why it matters

If you choose a server with `hash(key) % serverCount`, changing the count can relocate many keys. In a cache, that can create a wave of misses against the database. Consistent hashing reduces unnecessary movement; it does not guarantee even traffic or preserve cached copies when a server disappears.

## Everyday analogy

Imagine letterboxes along a circular street. Each address uses the next letterbox clockwise. Adding a letterbox changes which box nearby addresses use, but not every address. Real hashes distribute positions numerically, and popular addresses can still get much more mail than others.

## Follow a booking request

1. Route public event seat-map cache keys, not authoritative reservation writes, by event ID.
2. On a toy ring from 0 to 99, place A at 20, B at 50, and C at 80. A key at 42 goes to B; a key at 90 wraps to A.
3. Add D at 65. A key at 60 now goes to D instead of C, and a key at 70 still goes to C. Only the interval after B through D changes ownership in this example.
4. In production, give each server several **virtual nodes**, or positions on the ring, to spread the size of its intervals. Clients need a consistent version of the membership and mapping.

## Worked example

Previously C owned integer positions 51 through 80. After D joins at 65, D gets 51 through 65 and C retains 66 through 80. That is 15 of the 100 possible positions remapped, not a promise of exactly 15% of requests. If the most popular event hashes to 60, the traffic impact may be much bigger.

## Design tradeoffs and production signals

Use this mapping for caches or routing where limited reshuffling matters. Data stores also need explicit replicas, ownership transfer, and an authoritative rebalancing plan; the ring alone guarantees none of them. Account for hot keys separately with replication, load-aware routing, or better key design when semantics allow. Watch cache miss spikes, per-node traffic, and membership propagation; protect the source during cold starts.

## Practice

On the four-node toy ring, D at 65 fails. Where do keys 60 and 70 go, and does that make the old cached bytes reappear?

<details>
<summary>Worked answer</summary>

Both route to C at 80. Key 70 was already there. Key 60 is reassigned, but C may have no current copy and need to load it again. If this is a durable datastore, replicas and repair are separate requirements.

</details>

[Primary reading](https://www.allthingsdistributed.com/files/amazon-dynamo-sosp2007.pdf)
