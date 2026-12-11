# Event Replay

[Previous lesson](15-message-ordering.md) · [Module index](README.md) · [Next lesson](17-poison-messages.md)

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

## Design tradeoffs and production signals

Check retention, version compatibility, privacy deletion requirements and replay costs. Test rollback of the projection switch. Monitor progress, remaining age, mismatch counts, and unexpected external effects. Keep replay tools bounded and auditable.

## Practice

Can you reset the main receipt consumer offset to yesterday as the first step in rebuilding analytics?

<details>
<summary>Worked answer</summary>

No. Separate the analytics rebuild from the receipt consumer. Replaying it could repeat customer communications or delay live work. Use a new view or group with handlers that avoid external effects.

</details>

[Primary reading](https://kafka.apache.org/documentation/)
