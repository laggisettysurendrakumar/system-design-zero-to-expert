# Poison Messages

[Previous lesson](16-event-replay.md) · [Module index](README.md) · [Next lesson](18-event-driven-architecture.md)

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

## Design tradeoffs and production signals

Plan ownership of isolation and recovery. Store only needed diagnostic details and protect retained payloads. Monitor repeat frequency by reason, time blocked, affected business keys and unresolved items. Do not classify every repeated failure as poison before checking shared dependency health.

## Practice

A retryable database outage causes 100 consecutive failed messages. Are all 100 necessarily poison?

<details>
<summary>Worked answer</summary>

No. A shared transient dependency can make valid records fail together. Pause or back off, restore service, and isolate only messages that still show a persistent per-message problem under a healthy path.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-dead-letter-queues)
