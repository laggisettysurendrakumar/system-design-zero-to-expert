# Strong Consistency

[Previous lesson](01-distributed-systems-fundamentals.md) · [Module index](README.md) · [Next lesson](03-eventual-consistency.md)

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

## Design tradeoffs and production signals

Use a verified strong path for high-impact decisions and read visibility when required. Linearizability for individual values does not automatically make an invariant over multiple rows safe; use appropriate transactions or coordination. Track strong-read latency, quorum failures and observed version regressions.

## Practice

A stale replica returns “free” after a hold has fully completed. The app then successfully rejects B's conflicting write. Was the read linearizable?

<details>
<summary>Worked answer</summary>

No, assuming no intervening release. The write path protected correctness but the read path did not honor the promised visibility. Document those guarantees separately.

</details>

[Primary reading](https://cs.brown.edu/~mph/HerlihyW90/p463-herlihy.pdf)
