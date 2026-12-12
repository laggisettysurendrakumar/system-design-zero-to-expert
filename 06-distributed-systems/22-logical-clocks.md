# Logical Clocks

[Previous lesson](21-clock-skew.md) · [Module index](README.md) · [Next lesson](23-network-partitions.md)

**Before you start.** Understand sending and receiving a message.

**Learning objective.** Compute Lamport timestamps and distinguish ordering from proof of causation.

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

## Decision walkthrough — Process event

The cinema booking worker sends a hold event at counter 5. A receipt worker at 8 receives it and advances to max of 8 and 5 plus one, giving 9. Its next local action gets 10. An unrelated poster worker can also reach 10. Sorting by counter and worker ID supplies a deterministic display order but cannot show that one equal-time action caused the other. Carry parent IDs for an explanatory trace.

```mermaid
flowchart TD
  A["Process event"] --> B{"Incoming counter present?"}
  B -->|Yes| C["Advance above both counters"]
  B -->|No| D["Inspect event origin"]
  D --> E{"Remote metadata recovered?"}
  E -->|Yes| C
  E -->|No| F["Increment locally or flag missing context"]
```

**A second domain.** A document editor may receive two independent comments after revision 4. Ordering comments for display is useful. Deciding whether one author saw the other comment requires more information, such as dependency metadata.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
clock = 8
history = []
for incoming in [5,None,14,2]:
    clock = max(clock,incoming or 0)+1
    history.append(clock)
print(history)
```

Expected output

```text
[9, 10, 15, 16]
```

None denotes a local event. An older arriving message still advances the receiver. Lab 11 provides event transport. Compare a partition offset with a counter carried across several communicating processes.

## Design tradeoffs and production signals

Use logical order for causal reasoning, conflict metadata or tracing, when wall clocks are the wrong tool. It does not tell you whether a hold expired five minutes later or how long a request took. Track version regressions and missing dependencies; plan how counters and node identities survive process restarts.

## Practice

Two unrelated events have Lamport times 8 and 12. Can you claim the event at 8 happened before the event at 12 in the causal sense?

<details>
<summary>Worked answer</summary>

No. If causality exists the counter must increase, but a larger counter does not establish causality. Additional dependency information is needed.

</details>

## Interview scenario

Can you conclude event 5 caused event 9 from their numbers alone?

<details>
<summary>Worked answer</summary>

No. Causation implies increasing Lamport time but the converse fails. Inspect message links or use richer causal metadata when that distinction changes the outcome.

</details>

## What to remember

Logical time orders known dependencies. It does not measure seconds or prove a dependency from a smaller number.

## Further reading and practice

[C# lab — kafka producer consumer](../hands-on-labs/csharp/11-kafka-producer-consumer/README.md)

[Primary reading](https://lamport.azurewebsites.net/pubs/time-clocks.pdf)
