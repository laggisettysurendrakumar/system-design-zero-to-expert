# Strong Consistency

[Previous lesson](01-distributed-systems-fundamentals.md) · [Module index](README.md) · [Next lesson](03-eventual-consistency.md)

**Before you start.** Identify when a request starts and when its response finishes.

**Learning objective.** Check whether a single-seat history can satisfy linearizability.

## What it means

**Strong consistency** is an umbrella term; here it means **linearizability** for an operation on a shared value. Each completed operation looks as if it took effect at one instant between its start and finish. A read that starts after a write finishes cannot return an older value unless another valid write intervenes.

## Why it matters

Customers should not see an acknowledged reservation disappear just because a request reaches a different replica. Stronger visibility makes this easier to reason about, but can require coordination and can reduce availability during a split.

## Everyday analogy

A theatre has one official ledger. Once a clerk finishes recording “A12 held,” a later clerk reading that ledger sees the update. A distributed database must create that illusion across machines; it cannot rely on all clocks agreeing.

## Follow a booking request

1. Customer A completes a hold for A12 and receives success.
2. Customer B starts a read after A's operation completes. A linearizable read must reflect the hold or a legitimate later change.
3. A lagging replica cannot serve that read on its own without a mechanism that proves it is sufficiently current.
4. If the necessary authority is unavailable, return a clear unavailable response rather than quietly pretending an older value satisfies the contract.

## Worked example

A read overlaps the write, starting before the write finishes and ending afterward. It may legally see the old or new value depending on where it takes effect. By contrast, a read beginning after the write's success cannot return the old version. Distinguish overlapping operations from a definite real-time order.

## Decision walkthrough — Read after confirmed hold

A cinema hold begins at 100 ms and returns success at 180 ms. A read from 150 to 210 overlaps the hold. It can return free if it logically took effect before the claim. A second read beginning at 181 must see the claim or a later valid change. Assume no cancellation. A replica that has only the old state cannot answer that second read correctly. Wait for evidence of freshness, route through the authority or decline within the deadline.

```mermaid
flowchart TD
  A["Read after confirmed hold"] --> B{"Current authority reachable?"}
  B -->|Yes| C["Perform authoritative read"]
  B -->|No| D["Seek verified replacement"]
  D --> E{"Exclusive up-to-date authority established?"}
  E -->|Yes| C
  E -->|No| F["Return unavailable"]
```

**A second domain.** A warehouse assigns the last loading bay. After assignment completes, a fresh availability check must show it occupied. During a network break, rejecting an uncertain request reduces availability but avoids giving two drivers the same instruction.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
write_start, write_end = 100, 180
for start,end in [(20,90),(150,210),(181,220)]:
    print("free" if end<write_start else "held" if start>write_end else "overlap",end=" ")
```

Expected output

```text
free overlap held
```

The model classifies intervals for one write and independent reads. Multiple overlapping operations must also fit one shared order. Compare the standby marker in Lab 10 with what a read at an arbitrary time can establish.

## Design tradeoffs and production signals

Use a verified strong path for high-impact decisions and read visibility when required. Linearizability for individual values does not automatically make an invariant over multiple rows safe; use appropriate transactions or coordination. Track strong-read latency, quorum failures and observed version regressions.

## Practice

A stale replica returns “free” after a hold has fully completed. The app then successfully rejects B's conflicting write. Was the read linearizable?

<details>
<summary>Worked answer</summary>

No, assuming no intervening release. The write path protected correctness but the read path did not honor the promised visibility. Document those guarantees separately.

</details>

## Interview scenario

Can two buyers safely read free and then each write held using individually linearizable operations?

<details>
<summary>Worked answer</summary>

Both reads can finish before either write. Use one atomic conditional claim that returns whether the seat was still free. Strong individual reads do not combine separate steps.

</details>

## What to remember

Mark invocation and completion times. Respect definite real-time order and protect the complete decision.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://cs.brown.edu/~mph/HerlihyW90/p463-herlihy.pdf)
