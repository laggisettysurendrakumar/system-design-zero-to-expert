# Exactly-Once Semantics and their scope

[Previous lesson](05-at-least-once-delivery.md) · [Module index](README.md) · [Next lesson](07-apache-kafka.md)

## What it means

**Exactly-once semantics** means an effect is observed once within a precisely defined boundary. A system may retry internal deliveries and still provide one committed result at that boundary. It does not mean all external services automatically apply only one effect.

## Why it matters

Teams often hear “exactly once” and assume an email, charge and database update are protected together. Correct design identifies which records and acknowledgement or progress markers can actually be committed in one scope.

## Everyday analogy

A bookkeeper writes “processed” and adds points in the same ledger transaction. They can do both or neither. A phone call to a bank is outside that ledger unless a separate protocol makes the external effect safe.

## Follow a booking request

1. Name the boundary: for example, Kafka input offsets and output Kafka records in a supported transaction, or a consumer's database effect and deduplication row in a local transaction.
2. Configure readers to observe committed outputs where required and test crashes on either side of commitment.
3. For payment or email outside that boundary, use supported idempotency keys or reconciliation. Do not treat a broker feature as authority over those systems.
4. Preserve identifiers across replay, and define whether historical rebuilding suppresses external effects.

## Worked example

A processor writes a Kafka output and commits its input offsets atomically. The corresponding email call happened immediately beforehand and is not part of that transaction. If the process died before Kafka commit, a retry might send a second email. Move sending to a durable, idempotent consumer or reconcile delivery with the vendor.

## Design tradeoffs and production signals

Promise exactly one observable result only where you can demonstrate it. Distinguish duplicate requests from duplicated effects, inspect commit scopes, and test acknowledgement loss and restart. Track external reconciliation and provider behavior separately from broker metrics.

## Practice

Can a broker alone guarantee exactly one card charge when a worker calls an arbitrary payment API?

<details>
<summary>Worked answer</summary>

No. The payment endpoint needs its own supported request identity or other safe recovery. The broker cannot roll back an already accepted external charge.

</details>

[Primary reading](https://kafka.apache.org/documentation/#semantics)
