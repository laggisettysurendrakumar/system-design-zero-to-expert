# Clock Skew

[Previous lesson](20-split-brain-problems.md) · [Module index](README.md) · [Next lesson](22-logical-clocks.md)

**Before you start.** Distinguish wall time from elapsed duration.

**Learning objective.** Choose a clock for hold expiry and estimate visible error.

## What it means

**Clock skew** here means a difference between the time reported by different computers. **Drift** describes their clocks running at slightly different rates. A **monotonic clock** is designed not to move backward and is useful for local elapsed durations; it is not a shared calendar clock.

## Why it matters

Distributed code may compare expiry timestamps, sort events or measure latency across machines. If the clocks disagree, a record can look expired early or appear to be created before the action that caused it.

## Everyday analogy

Two cashiers use watches that are 30 seconds apart. Their receipts do not prove who served first. A stopwatch can still measure how long one cashier took, but one stopwatch's reading isn't comparable with another's start time.

## Follow a booking request

1. Define which system is authoritative for whether a hold is expired, rather than trusting arbitrary client clocks.
2. Persist business timestamps in UTC where useful and make time zones presentation concerns.
3. Use a monotonic elapsed-time source for local request and retry deadlines; propagate a budget or use a documented clock-aware deadline protocol.
4. Use durable versions, ordering information or coordination where correctness depends on which event happened before another.

## Worked example

Server A is 20 seconds ahead and creates an expiry five minutes after its local time. If server B is 20 seconds behind and blindly uses its own clock to expire the hold, its decision can be 40 seconds late. Making clocks better helps, but a correctness guarantee still needs a chosen authority or explicit uncertainty bound.

## Decision walkthrough — Submit hold

The cinema server sets expiry at second 600. At server time 590 a phone that runs 20 seconds fast shows the hold expired while ten seconds remain. A phone 20 seconds slow suggests 30 seconds remain. Send the server’s remaining duration for display, reduce it using a local elapsed timer and recheck at checkout. After a device sleeps or reconnects, refresh the remaining duration from the authority.

```mermaid
flowchart TD
  A["Submit hold"] --> B{"Authority confirms still valid?"}
  B -->|Yes| C["Proceed with guarded claim"]
  B -->|No| D["Refresh authoritative status"]
  D --> E{"Valid on recheck?"}
  E -->|Yes| C
  E -->|No| F["Show expiry or uncertainty"]
```

**A second domain.** An exam portal uses a server deadline and displays an approximate countdown. A clock correction can change the display. Preserve a server receipt timestamp for submissions so a participant’s device clock cannot decide acceptance.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for offset in [-20,0,20]:
    wall = 590 + offset
    print(max(0,600-wall),end=" ")
```

Expected output

```text
30 10 0
```

Only the middle display matches server time. This ignores network delay, which adds another error source. In Lab 15 identify the workflow owner that should decide whether a delayed authorization can still finalize.

## Design tradeoffs and production signals

Synchronize hosts and monitor offsets, corrections and uncertainty. Test forward and backward wall-clock steps in a safe environment. Do not assume synchronization eliminates disagreement, and do not use timestamps alone to fence stale processes or resolve money-related conflicts.

## Practice

A monitoring trace shows service B began 10 ms before service A sent the request. Is that proof B processed a request before it existed?

<details>
<summary>Worked answer</summary>

No. Separate clocks and measurement uncertainty can explain the trace. Use causal spans and local elapsed times to reconstruct the order.

</details>

## Interview scenario

Can two servers compare their local elapsed timers to order bookings?

<details>
<summary>Worked answer</summary>

Elapsed timers measure intervals relative to local origins. They have no common epoch. Use a shared ordering authority or recorded dependencies for cross-machine ordering.

</details>

## What to remember

Use elapsed time for local waits and one authoritative rule for business deadlines.

## Further reading and practice

[C# lab — saga pattern](../hands-on-labs/csharp/15-saga-pattern/README.md)

[Primary reading](https://www.rfc-editor.org/rfc/rfc5905.html)
