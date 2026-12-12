# Exactly-Once Semantics and their scope

[Previous lesson](05-at-least-once-delivery.md) · [Module index](README.md) · [Next lesson](07-apache-kafka.md)

**Before you start.** Recognize a transaction boundary.

**Learning objective.** State precisely which effect can happen once and where that guarantee ends.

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

## Decision walkthrough — Replay receipt event

A cinema consumer records event E7 and inserts one receipt record in a local transaction. A replay finds the stored record. Sending email is another system’s operation. If the email succeeds before the worker records delivery, a second send remains possible. Save a durable email request, pass a stable identity to a provider that supports it and show an uncertain status when the provider cannot confirm the outcome.

```mermaid
flowchart TD
  A["Replay receipt event"] --> B{"Local result committed?"}
  B -->|Yes| C["Use saved receipt"]
  B -->|No| D["Attempt atomic insert"]
  D --> E{"Verified commit?"}
  E -->|Yes| C
  E -->|No| F["Retry local transaction"]
```

**A second domain.** A payroll service generates one payslip row per employee and month. Printing two physical copies after a jam does not violate the database uniqueness constraint. The external delivery requirement needs its own evidence.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
events = ["E7","E7","E8"]
rows = set()
emails = []
for e in events:
    rows.add(e)
    emails.append(e)
print(len(rows),len(emails))
```

Expected output

```text
2 3
```

Two unique records coexist with three delivery attempts. The code intentionally sends on every delivery. Compare the marker and local change in Lab 13 with the extra work needed for email.

## Design tradeoffs and production signals

Promise exactly one observable result only where you can demonstrate it. Distinguish duplicate requests from duplicated effects, inspect commit scopes, and test acknowledgement loss and restart. Track external reconciliation and provider behavior separately from broker metrics.

## Practice

Can a broker alone guarantee exactly one card charge when a worker calls an arbitrary payment API?

<details>
<summary>Worked answer</summary>

No. The payment endpoint needs its own supported request identity or other safe recovery. The broker cannot roll back an already accepted external charge.

</details>

## Interview scenario

A team says its pipeline is exactly once. What evidence would you request?

<details>
<summary>Worked answer</summary>

Ask which input, state store and output share the guarantee. Stop a worker after each commit boundary, replay the input and compare durable effects including external calls.

</details>

## What to remember

Qualify every once-only claim with its effect, scope and recovery assumptions.

## Further reading and practice

[C# lab — idempotent consumer](../hands-on-labs/csharp/13-idempotent-consumer/README.md)

[Primary reading](https://kafka.apache.org/documentation/#semantics)
