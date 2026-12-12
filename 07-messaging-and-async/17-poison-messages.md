# Poison Messages

[Previous lesson](16-event-replay.md) · [Module index](README.md) · [Next lesson](18-event-driven-architecture.md)

**Before you start.** Know how a consumer validates input.

**Learning objective.** Detect repeated deterministic failures without quarantining a whole dependency outage.

## What it means

A **poison message** repeatedly fails because of its content, schema, business state or a persistent bug, rather than a brief dependency outage. Retry alone is unlikely to make it succeed.

## Why it matters

An endless retry can pin a queue or ordered stream behind one record. Dropping it silently can lose a real customer action. Isolation and explicit resolution keep the rest of the system moving without losing track of the failure.

## Everyday analogy

A form with a missing required field goes back to the same clerk again and again. Printing more copies does not fill in the field. Someone needs to correct the data, update the rules or decide it cannot be processed.

## Follow a booking request

1. Validate the event shape and required business fields before causing external effects.
2. Classify a permission, schema or permanent validation problem separately from a transient timeout.
3. Use bounded retries, then isolate the message with its reason and stable ID. For an ordered key, decide what later events require the failed one.
4. Repair the consumer or data, replay deliberately, and verify the customer outcome. Do not infer resolution from deletion.

## Worked example

Version 4 events fail on a version 3 consumer and block a busy partition. Repeating the same handler won't add compatibility. Pause or isolate under the ordering contract, deploy a compatible parser, probe a few messages, and then recover the full affected range.

## Decision walkthrough — Validate receipt

A receipt job contains an impossible quantity. Every worker fails on that same event while neighboring jobs succeed. Reject it before generating a PDF, retain its ID and classify the invalid field. If every job suddenly fails after a release, investigate the consumer first. With 50 workers retrying one failure every two seconds, even a broken deployment can generate 1,500 failures per minute. Pause intake and restore a known compatible version.

```mermaid
flowchart TD
  A["Validate receipt"] --> B{"Supported and complete?"}
  B -->|Yes| C["Process job"]
  B -->|No| D["Check schema and decoder"]
  D --> E{"Compatible decoder succeeds?"}
  E -->|Yes| C
  E -->|No| F["Quarantine or pause affected version"]
```

**A second domain.** A payroll import contains one record with a missing employee ID. Isolate that row when independent records can proceed. If the file header defines amounts for the whole batch, stop and validate the complete file instead.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
jobs = [{"qty":2},{"qty":0},{},{"qty":"2"}]
print([i for i,j in enumerate(jobs) if type(j.get("qty")) is not int or j["qty"]<1])
```

Expected output

```text
[1, 2, 3]
```

Indexes start at zero. The model rejects zero, absence and a numeric string under a strict contract. Lab 12 shows why a parsing failure needs a different path from a temporary processing error.

## Design tradeoffs and production signals

Plan ownership of isolation and recovery. Store only needed diagnostic details and protect retained payloads. Monitor repeat frequency by reason, time blocked, affected business keys and unresolved items. Do not classify every repeated failure as poison before checking shared dependency health.

## Practice

A retryable database outage causes 100 consecutive failed messages. Are all 100 necessarily poison?

<details>
<summary>Worked answer</summary>

No. A shared transient dependency can make valid records fail together. Pause or back off, restore service, and isolate only messages that still show a persistent per-message problem under a healthy path.

</details>

## Interview scenario

Why not always skip a failing message and continue?

<details>
<summary>Worked answer</summary>

Later changes to the same booking may depend on it. Pause that key or partition when required and repair the missing predecessor before applying dependent work.

</details>

## What to remember

Compare failure rates across IDs and versions before deciding whether the message or the consumer needs repair.

## Further reading and practice

[C# lab — rabbitmq processing](../hands-on-labs/csharp/12-rabbitmq-processing/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-dead-letter-queues)
