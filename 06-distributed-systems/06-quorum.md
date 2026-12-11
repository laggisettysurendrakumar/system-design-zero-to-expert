# Quorum

[Previous lesson](05-read-your-writes.md) · [Module index](README.md) · [Next lesson](07-leader-election.md)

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

## Design tradeoffs and production signals

Choose quorum settings from the actual protocol and failure assumptions. A larger required group can reduce tolerated outages and raise latency; count distinct failure domains as well as machines. Observe acknowledgement latency, leader state and failed quorum opportunities, and test network partitions without compromising writes.

## Practice

Three nodes are required in a five-node majority scheme. Can two remaining nodes safely lower the threshold to two during an outage?

<details>
<summary>Worked answer</summary>

Not merely because they are reachable. Another group might still be alive, and changing the threshold can create conflicting decisions. Use a safe, predesigned reconfiguration/recovery process or stop serving writes.

</details>

[Primary reading](https://www.allthingsdistributed.com/files/amazon-dynamo-sosp2007.pdf)
