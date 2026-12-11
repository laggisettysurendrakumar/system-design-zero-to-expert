# Transactional Outbox Pattern

[Previous lesson](23-network-partitions.md) · [Module index](README.md) · [Next module](../07-messaging-and-async/README.md)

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

## Design tradeoffs and production signals

Use when a database change and eventual message are both required. Budget storage, relay lag, and cleanup. Define what happens to permanently failing events, retries, ordering gaps, and historical replays. Track oldest unpublished age, relay throughput, duplicate rate and reconciled business outcomes.

## Practice

The booking transaction rolled back. Will the relay still see its intended event?

<details>
<summary>Worked answer</summary>

Not if the outbox record was written in the same transaction and the relay sees only committed data. If it can see the record anyway, investigate the transaction boundary or the relay's visibility rules.

</details>

[Primary reading](https://docs.aws.amazon.com/prescriptive-guidance/latest/cloud-design-patterns/transactional-outbox.html)
