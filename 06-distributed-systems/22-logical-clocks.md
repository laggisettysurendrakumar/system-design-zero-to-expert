# Logical Clocks

[Previous lesson](21-clock-skew.md) · [Module index](README.md) · [Next lesson](23-network-partitions.md)

## What it means

A **logical clock** labels events so the system can reason about order without relying on wall-clock time. In a Lamport clock, a process increments its counter for local events, carries it in messages, and on receipt advances to at least one past the larger of the local and received values.

## Why it matters

Event order matters even when computer clocks disagree. If a payment result caused a booking update, that update should appear after its cause. Logical clocks capture that kind of relationship, not elapsed time.

## Everyday analogy

Two notebooks number their steps and raise their numbers whenever a message reports a larger one. A reply gets a bigger number than the request. Separate notebooks can still assign the same number to unrelated events.

## Follow a booking request

1. Booking process A sends a hold event with counter 5.
2. Payment process B has local counter 2. At receive it takes `max(2, 5) + 1 = 6`.
3. B increments again for its payment result and replies with 7. A advances its clock beyond both its local value and 7 on receipt.
4. Preserve operation IDs and dependencies too. A synthetic total order for equal timestamps can use a stable tie-breaker, but it does not demonstrate real causation.

## Worked example

Event U has logical time 6 and V has 9. If U caused V, the ordering is compatible. But these numbers alone do not prove that U caused V: separate machines could have recorded independent events. Vector clocks can preserve additional information about causal comparison, at extra metadata cost.

## Design tradeoffs and production signals

Use logical order for causal reasoning, conflict metadata or tracing, when wall clocks are the wrong tool. It does not tell you whether a hold expired five minutes later or how long a request took. Track version regressions and missing dependencies; plan how counters and node identities survive process restarts.

## Practice

Two unrelated events have Lamport times 8 and 12. Can you claim the event at 8 happened before the event at 12 in the causal sense?

<details>
<summary>Worked answer</summary>

No. If causality exists the counter must increase, but a larger counter does not establish causality. Additional dependency information is needed.

</details>

[Primary reading](https://lamport.azurewebsites.net/pubs/time-clocks.pdf)
