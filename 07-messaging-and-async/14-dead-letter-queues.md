# Dead Letter Queues

[Previous lesson](13-backpressure.md) · [Module index](README.md) · [Next lesson](15-message-ordering.md)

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

## Design tradeoffs and production signals

Use DLQs to isolate and learn, not to hide failures. Define retention, access, expiry, disposition and who owns them. Some brokers move messages automatically; others need application handling. Track oldest age, reasons, replay success and unresolved effects, not just total entries.

## Practice

A DLQ becomes empty after expiry. Is that evidence that every failed receipt was sent?

<details>
<summary>Worked answer</summary>

No. The messages may have been discarded by policy. Verify business completion and recovery records rather than using the queue count as proof.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-dead-letter-queues)
