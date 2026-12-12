# Azure Service Bus

[Previous lesson](10-rabbitmq.md) · [Module index](README.md) · [Next lesson](12-azure-event-hubs.md)

**Before you start.** Know when a worker acknowledges a queue delivery.

**Learning objective.** Choose a command queue or topic and recover after losing a processing lock.

## What it means

**Azure Service Bus** is a managed broker for queues and publish/subscribe topics. A **session** can group related messages for ordered processing under its rules. In a typical Peek-Lock receive, a worker temporarily holds a delivery and later settles it by completing, abandoning, or dead-lettering it.

## Why it matters

It is useful for business work that needs explicit completion, controlled retries, filtering, or isolation between subscribers. A lock is not an everlasting proof of ownership, and successfully sending a message does not complete the customer workflow.

## Everyday analogy

A managed dispatch office accepts work orders and gives a clerk a temporary claim on each. If the clerk stops responding, the order can be assigned again. The office tracks dispatch; another system may still own the official result.

## Follow a booking request

1. Send a GenerateReceipt command to a queue, or publish BookingConfirmed to a topic if several independent subscribers need it.
2. Preserve a stable message ID and choose a booking ID as the session grouping only when ordering across related messages is required and configured.
3. Process under the lock and complete only after the required durable outcome. Renew or bound processing so lock expiry does not surprise you.
4. Handle duplicate delivery with a consumer record. Inspect isolated failures in the dead-letter subqueue and replay only after understanding the cause.

## Worked example

A receipt worker spends longer than its effective lock window generating a PDF. Another worker may get the same command. Decide whether you can use a bounded lock renewal or split the job, and use a stable receipt ID regardless; lock renewal does not remove uncertainty after crashes.

## Decision walkthrough — Receive receipt command

One cinema worker should create receipt R42. A queue with competing workers suits that command. A BookingConfirmed fact needed by billing and analytics belongs on a topic with independent subscriptions. In a hypothetical 60-second lock window, waiting 20 seconds in a local buffer and rendering for 45 seconds leaves the worker five seconds late even before settlement. Bound prefetch or renew while work is healthy. After lock loss, verify the durable result before another worker regenerates the file.

```mermaid
flowchart TD
  A["Receive receipt command"] --> B{"Verified file exists?"}
  B -->|Yes| C["Complete valid delivery"]
  B -->|No| D["Render under bounded lock"]
  D --> E{"File saved and lock valid?"}
  E -->|Yes| C
  E -->|No| F["Reconcile on redelivery"]
```

**A second domain.** A school generates one certificate per student. The office and alumni portal independently need the graduation announcement. Separating the print command from the announcement avoids printing one certificate per subscriber.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for wait,work in [(0,45),(20,45),(10,35)]:
    remaining = 60-wait-work
    print(remaining,end=" ")
```

Expected output

```text
15 -5 15
```

Negative margin signals possible redelivery. These are assumed timings. Lab 12 demonstrates acknowledgment and repeated work using RabbitMQ. It does not exercise Azure lock renewal.

## Design tradeoffs and production signals

Choose Service Bus for commands and business messaging rather than assuming it is an unlimited event-history store. Verify current features, limits and tiers for the actual namespace. Monitor oldest messages, lock loss, dead-letter growth, active sessions and end-to-end completion. Duplicate detection on sending is not a universal substitute for consumer idempotency.

## Practice

If a Service Bus client completes a message before charging a customer, does the broker guarantee the customer was charged?

<details>
<summary>Worked answer</summary>

No. Completion settles the broker delivery. The charge isn't part of that acknowledgement. Protect and verify the business effect independently.

</details>

## Interview scenario

Can completing the message before rendering prevent duplicate receipts?

<details>
<summary>Worked answer</summary>

It can lose the job when a worker fails after completion. Persist and verify the receipt first, then settle. Give repeated deliveries the same output identity.

</details>

## What to remember

Match commands to one logical handler and budget the whole interval from delivery through settlement.

## Further reading and practice

[C# lab — rabbitmq processing](../hands-on-labs/csharp/12-rabbitmq-processing/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-queues-topics-subscriptions)
