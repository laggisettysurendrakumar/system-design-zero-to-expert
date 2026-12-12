# Quorum

[Previous lesson](05-read-your-writes.md) · [Module index](README.md) · [Next lesson](07-leader-election.md)

**Before you start.** Understand sets, intersections and a fixed group of replicas.

**Learning objective.** Calculate minimum overlap and explain why intersecting responses alone cannot select the latest value.

## What it means

A **quorum** is enough participants to make a decision under a protocol’s rules. In a simple fixed replica set, a strict majority is any set of more than half, so two majorities always overlap. Other quorum designs exist.

## Why it matters

When computers disagree or cannot communicate, requiring enough participants can prevent isolated groups from independently making incompatible promises. Intersection helps, but you still need a protocol that handles versions, authority, and failures.

## Everyday analogy

For a five-person committee, require three approvals. Two groups of three cannot avoid sharing at least one member. The meeting still needs rules about what that member may approve and what happens if the committee changes.

## Follow a booking request

1. In a five-member cluster, three compatible participants can form a majority.
2. During a 3–2 network split, only the side with three could make progress in a correct majority-based protocol, assuming it can establish authority.
3. The minority might serve explicitly stale public data if policy allows, but should not acknowledge a conflicting seat claim as committed.
4. Membership changes must preserve the required overlap; never treat a replacement list as safe merely because it also contains five names.

## Worked example

For the same five fixed replicas, a read from three and a write durable on three overlap numerically because 3 + 3 > 5. That does not by itself make reads linearizable: read selection, version ordering, incomplete writes and failure/reconfiguration rules also matter. In systems with substitute replicas, a simple count can hide missing intersection.

## Decision walkthrough — Collect replica replies

A cinema stores seat A12 on A, B, C, D and E. A write reaches A, B and C. A read contacts C, D and E. Only C has evidence of that write. Taking the first two old replies would lose the intersection. Wait for the required responses and apply the protocol’s version rules. Even choosing the largest number needs a definition of which writes were committed and how concurrent writers are ordered.

```mermaid
flowchart TD
  A["Collect replica replies"] --> B{"Required responses received?"}
  B -->|Yes| C["Apply protocol version rules"]
  B -->|No| D["Wait within deadline"]
  D --> E{"Threshold reached?"}
  E -->|Yes| C
  E -->|No| F["Report insufficient responses"]
```

**A second domain.** Five warehouse coordinators vote on a dispatch assignment. Any two groups of three overlap. A shared voter prevents competing decisions only if it follows the voting rules and remembers its prior commitments after restart. A 3–2 network split leaves only the larger side with a majority.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
from itertools import combinations
members = "ABCDE"
for r,w in [(3,3),(2,3),(2,4)]:
    overlaps = [len(set(a).intersection(b)) for a in combinations(members,r) for b in combinations(members,w)]
    print(min(overlaps),end=" ")
```

Expected output

```text
1 0 1
```

The code checks every possible pair of response sets. Minimum overlap is max(0, R + W − N) for a fixed membership. Lab 10 has a primary and standby. Its replay demonstration does not implement a five-voter consensus protocol.

## Design tradeoffs and production signals

Choose quorum settings from the actual protocol and failure assumptions. A larger required group can reduce tolerated outages and raise latency; count distinct failure domains as well as machines. Observe acknowledgement latency, leader state and failed quorum opportunities, and test network partitions without compromising writes.

## Practice

Three nodes are required in a five-node majority scheme. Can two remaining nodes safely lower the threshold to two during an outage?

<details>
<summary>Worked answer</summary>

Not merely because they are reachable. Another group might still be alive, and changing the threshold can create conflicting decisions. Use a safe, predesigned reconfiguration/recovery process or stop serving writes.

</details>

## Interview scenario

With five fixed replicas, what changes when reads require two responses and writes require four?

<details>
<summary>Worked answer</summary>

Reads can complete with three unavailable members while writes tolerate only one unavailable member, assuming the required members can communicate. The minimum read/write overlap stays one. Two missing members now stop writes. Never lower the write threshold mid-incident without a safe reconfiguration protocol.

</details>

## What to remember

Count overlap, identify whose responses qualify and explain how the protocol handles partial writes and membership changes.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://www.allthingsdistributed.com/files/amazon-dynamo-sosp2007.pdf)
