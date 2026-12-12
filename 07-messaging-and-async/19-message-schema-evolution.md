# Message schema evolution

[Previous lesson](18-event-driven-architecture.md) · [Module index](README.md) · [Next lesson](20-consumer-idempotency.md)

**Before you start.** Understand required fields and optional defaults.

**Learning objective.** Roll out a message change without breaking retained records.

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

## Decision walkthrough — Decode stored event

The cinema adds a language field to receipts. An old event without language can use a documented default if that matches the historical contract. A missing currency is different. Guessing it could misstate the amount. Deploy readers that understand old and new representations before enabling new producers. Keep historical examples in tests until the oldest replayable message and backups have been addressed.

```mermaid
flowchart TD
  A["Decode stored event"] --> B{"Current schema valid?"}
  B -->|Yes| C["Process normalized event"]
  B -->|No| D["Run version-specific conversion"]
  D --> E{"Conversion validated?"}
  E -->|Yes| C
  E -->|No| F["Quarantine ambiguous input"]
```

**A second domain.** A shipping service moves from grams to kilograms. Changing the meaning of an existing number can turn 500 grams into 500 kilograms, a thousandfold error. Introduce explicit units and validate both versions before retiring the previous field.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
def grams(row):
    if "grams" in row:
        return row["grams"]
    return round(row["kg"]*1000)
print([grams(x) for x in [{"grams":500},{"kg":0.5}]])
```

Expected output

```text
[500, 500]
```

Both producer versions describe the same weight. Production validation should reject ambiguous records with conflicting fields. In Lab 11 consider what happens when a fresh consumer reads historical records.

## Design tradeoffs and production signals

Treat field names, units, requiredness, default values and permitted ranges as a public contract. A schema registry can help check structure but cannot guarantee semantic compatibility. Watch parse errors, unsupported versions, fallback defaults and replay outcomes. Verify compatibility direction using examples, not labels alone.

## Practice

Is changing a field from “total amount” to “amount before tax” safe if both versions store integers?

<details>
<summary>Worked answer</summary>

No. It's a semantic break. Use an explicitly named new field or version, update consumers, and test retained events under both interpretations.

</details>

## Interview scenario

Is an optional new field always safe?

<details>
<summary>Worked answer</summary>

A strict older reader may reject unknown fields. Test old reader with new writer and new reader with old writer. Also verify that default behavior preserves business meaning.

</details>

## What to remember

Compatibility includes units, meaning and replay behavior as well as parsable syntax.

## Further reading and practice

[C# lab — kafka producer consumer](../hands-on-labs/csharp/11-kafka-producer-consumer/README.md)

[Primary reading](https://avro.apache.org/docs/current/specification/)
