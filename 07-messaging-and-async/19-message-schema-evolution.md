# Message schema evolution

[Previous lesson](18-event-driven-architecture.md) · [Module index](README.md) · [Next lesson](20-consumer-idempotency.md)

## What it means

A **message schema** describes the fields and types in an event. **Schema evolution** changes that contract over time while producers and consumers deploy at different speeds. Backward and forward compatibility describe which old and new readers can understand which writer versions.

## Why it matters

A booking event can stay in retention longer than a deployment cycle. A new service must read older messages, and older services may need to survive new producer fields. A field that keeps its type can still change meaning in a breaking way.

## Everyday analogy

A theatre adds a “wheelchair access” field to a form. Old clerks may ignore the field, while new clerks must still understand older forms without it. Changing the meaning of “price” from rupees to paise is dangerous even when the blank accepts the same kind of number.

## Follow a booking request

1. Identify current consumers and how long events can be replayed.
2. Add an optional field with defined behavior when absent and verify your format's reader rules. Keep old field meaning stable.
3. For breaking semantic changes, introduce a new field or version and plan producer and consumer rollout in a compatible order.
4. Use contract and historical replay fixtures. Observe unknown or invalid versions rather than silently guessing at meanings.

## Worked example

One consumer reads price as rupees. A new producer quietly starts emitting paise under the same name. A purchase that cost ₹500 now appears as ₹50,000 even though both schemas still say integer. Publish an explicit amount-unit contract or a new field and migrate with checks.

## Design tradeoffs and production signals

Treat field names, units, requiredness, default values and permitted ranges as a public contract. A schema registry can help check structure but cannot guarantee semantic compatibility. Watch parse errors, unsupported versions, fallback defaults and replay outcomes. Verify compatibility direction using examples, not labels alone.

## Practice

Is changing a field from “total amount” to “amount before tax” safe if both versions store integers?

<details>
<summary>Worked answer</summary>

No. It's a semantic break. Use an explicitly named new field or version, update consumers, and test retained events under both interpretations.

</details>

[Primary reading](https://avro.apache.org/docs/current/specification/)
