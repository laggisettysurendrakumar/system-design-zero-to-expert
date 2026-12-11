# Network Partitions

[Previous lesson](22-logical-clocks.md) · [Module index](README.md) · [Next lesson](24-transactional-outbox.md)

## What it means

A **network partition** is a communication failure that prevents parts of a system from exchanging messages even though some of the computers are still running. It can be asymmetric: a packet or reply may succeed in one direction but not the other.

## Why it matters

A process cannot always distinguish a long delay from a disconnected peer. Regions may be independently reachable by customers, so the system must decide which operations can continue without coordination and which must stop.

## Everyday analogy

Two box offices lose the line between them. Both can still welcome customers, but neither knows whether the other is selling the last seat. Only a pre-agreed ownership or coordination rule keeps the promises compatible.

## Follow a booking request

1. Draw which clients and services can still reach each other during a split.
2. Keep serving safe stale catalog features where the product permits. Label uncertain results appropriately.
3. Send reservation writes only to a side that can demonstrate valid authority; otherwise fail safely or expose a non-confirming pending state.
4. After recovery, verify leader term, replication position and effects of timed-out requests before restoring normal traffic.

## Worked example

A cluster splits 3–2. A client can reach only the two-node side. Returning a confirmed booking there would risk conflicting with the majority. A useful response can say checkout is temporarily unavailable while still serving public event details. This is a per-operation choice, not a single label for the application.

## Design tradeoffs and production signals

Design the split behavior before deciding how to route traffic. A majority may still be unavailable due to client reachability or other dependencies. Watch peer reachability, authority, and successful business operations by region. Test recovery and retries as well as the start of the partition.

## Practice

If the minority cannot commit writes, does it have to stop every request?

<details>
<summary>Worked answer</summary>

No. It can serve requests whose promises are safe with its local information, such as approved stale public metadata. An authoritative booking confirmation is a different operation.

</details>

[Primary reading](https://www.cs.princeton.edu/courses/archive/spring18/cos418/papers/cap.pdf)
