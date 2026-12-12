# Event Replay

[Previous lesson](15-message-ordering.md) · [Module index](README.md) · [Next lesson](17-poison-messages.md)

**Before you start.** Know how a projection derives a view from events.

**Learning objective.** Rebuild a view without repeating irreversible actions.

## What it means

**Event replay** processes previously recorded events again, from a chosen point or range. A **projection** is a derived result that can often be rebuilt by reading those facts. Replay is not automatically harmless, because a handler may send something or change real accounts.

## Why it matters

Replay lets a team repair derived data or verify a new calculation against history. If run as ordinary live processing, it may repeat charges, emails or rewards meant to happen only once.

## Everyday analogy

A theatre re-reads yesterday's sales journal to recalculate totals. Staff do not reprint and send every receipt to customers unless they intentionally decide to.

## Follow a booking request

1. Choose the retained source, the ID/time boundary, and the expected result.
2. Use a separate consumer group, destination or replay mode to isolate the rebuild. Suppress external side effects unless specifically intended and safeguarded.
3. Decode old schemas, apply events by the relevant business order, and verify counts and sample states against the source.
4. Reconcile changes arriving during the rebuild and switch readers only after the replacement view is caught up and validated.

## Worked example

A new projection rebuilds 1 million events at 500/s. Ignoring contention and pauses, it takes about 2,000 seconds, or 33 minutes. If 400/s live events keep arriving in the same pipeline, net catch-up may be only 100/s. Size and isolate accordingly.

## Decision walkthrough — Rebuild projection

The cinema changes how it counts sold tickets. Restore a compatible snapshot at position 100, then process positions 101 onward into a separate view. Keep the original dashboard available. Compare paid and cancelled totals for several shows at the same source position before switching readers. Suppress email and payment handlers during historical replay. If verification fails, discard the rebuilt view and correct the transformation.

```mermaid
flowchart TD
  A["Rebuild projection"] --> B{"At target and totals match?"}
  B -->|Yes| C["Switch readers"]
  B -->|No| D["Inspect missing or duplicate events"]
  D --> E{"Corrected replay verified?"}
  E -->|Yes| C
  E -->|No| F["Keep original view"]
```

**A second domain.** A bookstore rebuilds category totals after recategorizing titles. Replay 600,000 purchases at 2,000 per second while 500 per second arrive. At 1,500 net per second the catch-up takes 400 seconds. Replaying purchase confirmations to customers would be a separate unintended effect.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
snapshot = 10
events = [(100,2),(101,3),(102,-1)]
print(snapshot+sum(delta for pos,delta in events if pos>100))
```

Expected output

```text
12
```

The snapshot already includes position 100. Starting there again would produce 14. Lab 18 illustrates reconstruction. Verify whether the stored checkpoint names the last included or next unread record.

## Design tradeoffs and production signals

Check retention, version compatibility, privacy deletion requirements and replay costs. Test rollback of the projection switch. Monitor progress, remaining age, mismatch counts, and unexpected external effects. Keep replay tools bounded and auditable.

## Practice

Can you reset the main receipt consumer offset to yesterday as the first step in rebuilding analytics?

<details>
<summary>Worked answer</summary>

No. Separate the analytics rebuild from the receipt consumer. Replaying it could repeat customer communications or delay live work. Use a new view or group with handlers that avoid external effects.

</details>

## Interview scenario

Can a new projection use every old snapshot?

<details>
<summary>Worked answer</summary>

Only if the snapshot retains all required inputs and its schema is compatible. A total alone cannot reconstruct totals by language. Start earlier or use archived facts.

</details>

## What to remember

Define the replay boundary, isolate side effects and compare both views at one position.

## Further reading and practice

[C# lab — event sourcing](../hands-on-labs/csharp/18-event-sourcing/README.md)

[Primary reading](https://kafka.apache.org/documentation/)
