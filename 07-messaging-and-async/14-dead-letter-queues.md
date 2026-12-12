# Dead Letter Queues

[Previous lesson](13-backpressure.md) · [Module index](README.md) · [Next lesson](15-message-ordering.md)

**Before you start.** Distinguish a permanent validation failure from a transient timeout.

**Learning objective.** Quarantine failed work and replay it without duplicating customer effects.

## What it means

A **dead letter queue** (DLQ) or equivalent isolation area holds messages that could not be processed under normal delivery rules. **Redrive** is sending selected isolated messages back through a processing path after addressing the cause.

## Why it matters

One failed job should not block an entire queue forever. But putting it aside does not fix the missing customer outcome. The team needs monitoring, diagnosis and a safe decision about repair or removal.

## Everyday analogy

A mailroom places undeliverable letters in a separate bin. Sorting can continue, but someone must check whether the address can be corrected. Emptying the bin back onto the conveyor without reading it repeats the problem.

## Follow a booking request

1. A receipt event fails because its schema is unsupported. Record the message ID, reason and processing history without logging unnecessary personal data.
2. After the defined policy, isolate it. Alert the owner based on age, volume and customer impact.
3. Reproduce and fix the cause safely. Sample a small replay with the original identity and validate resulting effects.
4. Redrive the required set under bounded rates, or handle permanent failures through an audited decision.

## Worked example

A bad release isolates 50,000 jobs. Replaying all at once could overload receipt storage and cause another failure. First deploy the compatible consumer, test a small sample, then replay at a rate that preserves capacity for new work. Verify which customer outcomes are still missing.

## Decision walkthrough — Review quarantined event

A cinema receipt message uses an unrecognized schema. Retrying it every second can consume 3,600 attempts per hour without changing the input. Quarantine it with event ID, schema version, failure class and a redacted diagnostic. Assign an owner and alert on the oldest unresolved receipt. After adding support for the schema, replay a small sample with stable IDs. Check the actual PDFs before releasing the remaining backlog.

```mermaid
flowchart TD
  A["Review quarantined event"] --> B{"Corrected and validated?"}
  B -->|Yes| C["Replay under original identity"]
  B -->|No| D["Investigate failure class"]
  D --> E{"Safe correction verified?"}
  E -->|Yes| C
  E -->|No| F["Retain with owner and reason"]
```

**A second domain.** A carrier receives a malformed postcode. A fixed parser may repair formatting, but missing address information requires a corrected source record. Replaying every invalid label after a deployment can simply repeat the incident.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
jobs = [(1,"valid"),(2,"schema"),(3,"timeout")]
routes = {"valid":"done","schema":"review","timeout":"retry"}
print([(i,routes[c]) for i,c in jobs])
```

Expected output

```text
[(1, 'done'), (2, 'review'), (3, 'retry')]
```

The classification is the first decision. A transient timeout also needs a retry limit. Lab 12 separates an unparseable job from retryable work. Identify which information must survive quarantine.

## Design tradeoffs and production signals

Use DLQs to isolate and learn, not to hide failures. Define retention, access, expiry, disposition and who owns them. Some brokers move messages automatically; others need application handling. Track oldest age, reasons, replay success and unresolved effects, not just total entries.

## Practice

A DLQ becomes empty after expiry. Is that evidence that every failed receipt was sent?

<details>
<summary>Worked answer</summary>

No. The messages may have been discarded by policy. Verify business completion and recovery records rather than using the queue count as proof.

</details>

## Interview scenario

How long to clear 600 repaired jobs at 15 per second if 10 per second are reserved for live arrivals?

<details>
<summary>Worked answer</summary>

Five replay slots per second clear the backlog in 120 seconds. Start slower if corrected items might still fail. Pause on recurring errors.

</details>

## What to remember

A dead-letter queue needs a repair owner, a safe replay procedure and a completion check.

## Further reading and practice

[C# lab — rabbitmq processing](../hands-on-labs/csharp/12-rabbitmq-processing/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-dead-letter-queues)
