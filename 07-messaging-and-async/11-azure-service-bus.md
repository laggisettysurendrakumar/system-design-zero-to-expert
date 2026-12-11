# Azure Service Bus

[Previous lesson](10-rabbitmq.md) · [Module index](README.md) · [Next lesson](12-azure-event-hubs.md)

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

## Design tradeoffs and production signals

Choose Service Bus for commands and business messaging rather than assuming it is an unlimited event-history store. Verify current features, limits and tiers for the actual namespace. Monitor oldest messages, lock loss, dead-letter growth, active sessions and end-to-end completion. Duplicate detection on sending is not a universal substitute for consumer idempotency.

## Practice

If a Service Bus client completes a message before charging a customer, does the broker guarantee the customer was charged?

<details>
<summary>Worked answer</summary>

No. Completion settles the broker delivery. The charge isn't part of that acknowledgement. Protect and verify the business effect independently.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-queues-topics-subscriptions)
