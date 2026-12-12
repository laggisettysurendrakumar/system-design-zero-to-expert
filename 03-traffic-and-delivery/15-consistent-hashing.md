# Consistent Hashing

[Previous lesson](14-sliding-window.md) · [Module index](README.md) · [Next lesson](16-health-checks.md)

**Before you start.** Read a sorted list and understand a cache miss.

**Learning objective.** Find a key’s owner after membership changes and distinguish moved keys from moved traffic.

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

## What happens to the premiere when D joins?

The cinema routes event 60 to D for the first time. D has no map yet. If 800 customers arrive together, letting every miss fetch independently can turn one moved key into 800 database reads. Let one worker fetch that version while others await its result for a bounded time. If the fetch fails, release the waiting callers and allow a later retry. Keep seat claims on the authoritative booking path.

Suppose event 60 generates 800 of 1,000 reads per second and every other moved key is idle. Although only 15 positions change, D inherits 80% of reads. More virtual nodes can distribute many different keys across machines. They cannot split one event ID. Consider replicated public snapshots with version checks for especially popular shows.

**Build cache.** A compiler stores reusable outputs by a digest of source files and build options. Losing a cache machine makes some builds slower while workers recompute missing outputs. The same loss in a system storing the only copy of a source file would destroy data. For durable storage, copy and verify data on replacement owners before withdrawing the old copies.

```mermaid
flowchart TD
A[Hash event ID] --> B{Position at or above hash?}
B -->|Yes| C[Choose first such position]
B -->|No| D[Wrap to smallest position]
C --> E{Current map cached?}
D --> E
E -->|Yes| F[Serve snapshot]
E -->|No| G[Share one origin fetch]
```

## Experiment — Check every position and then remove B

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
from bisect import bisect_left

def owners(ring):
    points = sorted(ring)
    return [ring[points[bisect_left(points, k) % len(points)]]
            for k in range(100)]

ring = {20: "A", 50: "B", 80: "C"}
before = owners(ring)
ring[65] = "D"
after = owners(ring)
del ring[50]
final = owners(ring)
for old, new in [(before, after), (after, final)]:
    moved = [k for k in range(100) if old[k] != new[k]]
    print(min(moved), max(moved), len(moved))
print(after[65], after[90])
```

Expected output

```text
51 65 15
21 50 30
D A
```

The search includes an exact match. The remainder wraps an index beyond the last position to zero. After B leaves, D inherits positions 21 through 50 in addition to its original fifteen. The model assumes at least one node. With no usable cache nodes, bound origin traffic or decline optional reads until capacity returns.

**[C# lab](../hands-on-labs/csharp/06-redis-caching/README.md)** — Trace the Redis cache-aside miss path and identify the point where a client could choose a cache owner. The lab demonstrates loading a missing value on one store, while this experiment models placement.

## Design tradeoffs and production signals

Use this mapping for caches or routing where limited reshuffling matters. Data stores also need explicit replicas, ownership transfer, and an authoritative rebalancing plan; the ring alone guarantees none of them. Account for hot keys separately with replication, load-aware routing, or better key design when semantics allow. Watch cache miss spikes, per-node traffic, and membership propagation; protect the source during cold starts.

## Practice

On the four-node toy ring, D at 65 fails. Where do keys 60 and 70 go, and does that make the old cached bytes reappear?

<details>
<summary>Worked answer</summary>

Both route to C at 80. Key 70 was already there. Key 60 is reassigned, but C may have no current copy and need to load it again. If this is a durable datastore, replicas and repair are separate requirements.

</details>

## Interview scenarios

1. After both changes, how much of the ring does A own?
2. Two clients disagree on event 60 after deployment. How would you investigate?

<details>
<summary>Worked answers</summary>

1. Positions 81 through 99 contribute 19 and positions 0 through 20 contribute 21. A owns 40 of 100 positions.
2. Compare the membership version, hash input bytes and ordered positions. An old client still picks C. Refresh membership and check the map version before returning cached content.

</details>

## Key takeaways

Measure movement by request volume as well as key count. A placement rule needs separate plans for cold caches and durable data.

## References

[Primary reading](https://www.allthingsdistributed.com/files/amazon-dynamo-sosp2007.pdf)
