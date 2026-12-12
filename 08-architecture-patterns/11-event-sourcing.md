# Event Sourcing

[Previous lesson](10-cqrs.md) · [Module index](README.md) · [Next lesson](12-multi-region-architecture.md)

**Before you start.** Understand immutable facts and ordered versions.

**Learning objective.** Rebuild a booking from history and verify that a snapshot preserves the same result.

## What it means

**Event sourcing** stores the ordered changes to an entity as the authoritative record, rather than only its latest state. Current state is derived by applying those events. A **snapshot** can speed up rebuilding by saving a known intermediate state.

## Why it matters

A booking team may need to explain how a seat went from held to sold to canceled. An authoritative history supports that reasoning, but requires stable event meanings and safe replay for as long as history is used.

## Everyday analogy

A bank statement lists changes instead of only today's balance. You can reconstruct the balance if the history is complete and you understand its units. Not all activity logs are an authoritative statement.

## Follow a booking request

1. Append SeatHeld, BookingConfirmed and BookingCanceled to a booking's event stream only after checking expected version and domain rules.
2. Derive current seat or booking state from the ordered history, optionally starting from a verified snapshot.
3. Build separate read projections where useful. Track lag and replay independently.
4. Suppress external side effects during rebuild. Plan schema evolution, data retention and deletion obligations before claiming events can be kept forever.

## Worked example

A booking snapshot is at version 90, while the event log has version 100. Rebuild by applying versions 91 through 100 rather than all 100 events. If the snapshot schema changes, verify compatibility or rebuild it from the authoritative events. A snapshot is a convenience, not a substitute for the committed log.

## Decision walkthrough — Load booking

The cinema records SeatHeld, BookingConfirmed and BookingCanceled. The cancellation remains part of the history. Changing only a display row would let the next rebuild resurrect the ticket. Append a correcting event after validating the current version. If two workers both expect version 2, only one append at that position may succeed. The loser reloads the history and re-evaluates its command. With a snapshot every 100 changes, a current snapshot can leave at most 99 subsequent changes before the next snapshot boundary.

```mermaid
flowchart TD
  A["Load booking"] --> B{"Trusted compatible snapshot?"}
  B -->|Yes| C["Replay remaining history"]
  B -->|No| D["Reconstruct earlier events"]
  D --> E{"Verified baseline available?"}
  E -->|Yes| C
  E -->|No| F["Report incomplete history"]
```

**A second domain.** A loyalty ledger records credits and redemptions. A correction is a new adjustment. Replaying balances must never resend reward emails. Keep outward effects separate from state reconstruction.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
history = [("earn",50),("spend",-20),("adjust",5)]
full = sum(v for _,v in history)
snapshot = 30
tail = sum(v for _,v in history[2:])
print(full,snapshot+tail)
assert full == snapshot+tail
```

Expected output

```text
35 35
```

Both paths must agree. Starting the tail at index one would count the redemption twice. Lab 18 compares full replay with a saved snapshot and tail for booking state.

## Design tradeoffs and production signals

Use when domain history and reconstructability justify complexity. A simple current-state database and audit trail can be enough for many products. Event sourcing is not merely emitting an event, and CQRS is optional. Monitor append conflicts, projection lag, replay time and version coverage.

## Practice

Two clients append conflicting hold events using expected version 8. What should the event store do?

<details>
<summary>Worked answer</summary>

Accept at most one append at that expected version under a suitable conditional-write rule. The other operation reloads the stream and re-evaluates the domain invariant before deciding whether to retry.

</details>

## Interview scenario

Can old events be deleted after saving a snapshot?

<details>
<summary>Worked answer</summary>

Only if every required audit, rebuild and migration can start from retained information. A snapshot may omit facts a future view needs. Test recovery and archival access before retiring history.

</details>

## What to remember

The event stream is authoritative. Snapshots accelerate reconstruction and must be verifiable.

## Further reading and practice

[C# lab — event sourcing](../hands-on-labs/csharp/18-event-sourcing/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/event-sourcing)
