# Network Partitions

[Previous lesson](22-logical-clocks.md) · [Module index](README.md) · [Next lesson](24-transactional-outbox.md)

**Before you start.** Recognize clients, service nodes and communication links.

**Learning objective.** Specify which operations can continue when parts of the network cannot communicate.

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

## Decision walkthrough — Claim ticket

A cinema cluster splits into three nodes and two nodes. A buyer on the smaller side can still load a poster and reach a local API. Those successes say nothing about reaching the seat authority. For a protocol requiring three voters, the smaller side must defer new commitments. Persist the buyer’s request key and query its outcome after connectivity returns. Reconcile timed-out attempts before inviting payment again.

```mermaid
flowchart TD
  A["Claim ticket"] --> B{"Authority reachable with quorum?"}
  B -->|Yes| C["Submit guarded claim"]
  B -->|No| D["Try approved alternate route"]
  D --> E{"Authority reachable now?"}
  E -->|Yes| C
  E -->|No| F["Keep browsing and defer claim"]
```

**A second domain.** A library branch loses its central link. It can show a dated catalog and record physical returns locally. A unique interbranch reservation must wait if no exclusive allocation is available. Reconcile local receipts by ID after recovery.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
links = {0:{1},1:{0,2},2:{1},3:{4},4:{3}}
for start in [0,3]:
    seen = {start}
    for _ in range(5):
        seen.update(set().union(*(links[n] for n in list(seen))))
    print(len(seen),len(seen)>=3,end=" ")
```

Expected output

```text
3 True 2 False
```

This model assumes symmetric links and a fixed voting group. Real failures may be one-way. Lab 10 interrupts replication, which lets you compare link failure with complete server failure.

## Design tradeoffs and production signals

Design the split behavior before deciding how to route traffic. A majority may still be unavailable due to client reachability or other dependencies. Watch peer reachability, authority, and successful business operations by region. Test recovery and retries as well as the start of the partition.

## Practice

If the minority cannot commit writes, does it have to stop every request?

<details>
<summary>Worked answer</summary>

No. It can serve requests whose promises are safe with its local information, such as approved stale public metadata. An authoritative booking confirmation is a different operation.

</details>

## Interview scenario

Does a healthy response from all five web endpoints prove the partition ended?

<details>
<summary>Worked answer</summary>

No. Verify communication between participants, established authority and replay progress. Then reopen the restricted operations gradually.

</details>

## What to remember

Test reachability for each required dependency and explain the degraded behavior per operation.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://www.cs.princeton.edu/courses/archive/spring18/cos418/papers/cap.pdf)
