# Transactional Outbox Pattern

[Previous lesson](23-network-partitions.md) · [Module index](README.md) · [Next module](../07-messaging-and-async/README.md)

**Before you start.** Know how a local transaction commits multiple rows.

**Learning objective.** Close the gap between saving a booking and publishing its event.

## What it means

A **transactional outbox** stores incoming work's business update and an outgoing event record in one local database transaction. A **relay** later publishes the event to a broker, a system that stores or forwards messages.

## Why it matters

Writing a booking and publishing its event separately creates a gap. A crash could leave a confirmed booking with no event, or an event that announces a booking that never committed. An outbox eliminates that local dual-write gap while still requiring reliable delivery and consumer handling.

## Everyday analogy

A cashier records both a confirmed ticket and a note saying “send receipt” in the same official ledger. A courier picks up notes. If delivery happens twice, the receiver still needs to identify the duplicate.

## Follow a booking request

1. In the database transaction, update seat state and insert an outbox record with a stable event ID, type, relevant payload and version.
2. After commit, a relay reads pending records or tracks committed changes and publishes them to the broker.
3. Mark or checkpoint delivery without assuming that the network acknowledgement can never be lost. A relay crash can cause a duplicate publication.
4. Consumers deduplicate or make processing idempotent. Order by the required business key where appropriate, and keep sensitive data out of events that do not need it.

## Worked example

A relay publishes booking event E to the broker and crashes before marking E sent. On restart it may publish E again. A points consumer should apply E once with a durable unique event record and the points update in the same local transaction. The outbox promised one durable intent, not exactly one external delivery.

## Decision walkthrough — Inspect pending event

The cinema commits booking B42 and event E42 in one database transaction. A relay later publishes E42 and receives confirmation. If it crashes before recording delivery, E42 may be published again. Preserve the ID and make the consumer’s effect repeat-safe. If the broker is unavailable for two minutes at 50 events per second, the outbox grows by 6,000. With 80 sends per second and 50 new arrivals, recovery takes 200 seconds.

```mermaid
flowchart TD
  A["Inspect pending event"] --> B{"Confirmed delivery recorded?"}
  B -->|Yes| C["Skip further publication"]
  B -->|No| D["Publish with original event ID"]
  D --> E{"Broker acknowledgment saved?"}
  E -->|Yes| C
  E -->|No| F["Keep pending for retry"]
```

**A second domain.** An online shop commits an order and a shipment request together. The warehouse records the event ID beside its packing task. Replaying a shipment request can then return the task already created.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
pending = ["E42"]
sent = []
for crash in [True,False]:
    sent.extend(pending)
    if not crash:
        pending.clear()
print(sent,len(set(sent)),pending)
```

Expected output

```text
['E42', 'E42'] 1 []
```

Two sends represent one intended event. The first simulated crash loses only the local delivery marker. Run Lab 14 and locate the transaction, the relay and the consumer’s separate responsibility.

## Design tradeoffs and production signals

Use when a database change and eventual message are both required. Budget storage, relay lag, and cleanup. Define what happens to permanently failing events, retries, ordering gaps, and historical replays. Track oldest unpublished age, relay throughput, duplicate rate and reconciled business outcomes.

## Practice

The booking transaction rolled back. Will the relay still see its intended event?

<details>
<summary>Worked answer</summary>

Not if the outbox record was written in the same transaction and the relay sees only committed data. If it can see the record anyway, investigate the transaction boundary or the relay's visibility rules.

</details>

## Interview scenario

Why not mark the event sent before contacting the broker?

<details>
<summary>Worked answer</summary>

A crash between marking and sending would silently lose the event. Prefer detectable duplicates, monitor the oldest pending event and retain enough history for reconciliation.

</details>

## What to remember

Atomic local intent avoids lost handoffs. Independent publication still needs acknowledgment, replay and duplicate handling.

## Further reading and practice

[C# lab — transactional outbox](../hands-on-labs/csharp/14-transactional-outbox/README.md)

[Primary reading](https://docs.aws.amazon.com/prescriptive-guidance/latest/cloud-design-patterns/transactional-outbox.html)
