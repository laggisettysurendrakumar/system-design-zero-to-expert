# Publish/Subscribe

[Previous lesson](02-message-queues.md) · [Module index](README.md) · [Next lesson](04-at-most-once-delivery.md)

## What it means

**Publish/subscribe**, or **pub/sub**, lets a producer publish to a named channel, often a **topic**, without selecting every recipient. A **subscription** describes how an interested consumer receives relevant events, often with its own delivery state.

## Why it matters

One booking confirmation can affect receipts, analytics and notifications without making the booking service call those systems directly. Each subscriber can run at its own speed, but that also means each can fall behind or fail independently.

## Everyday analogy

A theatre posts one bulletin and delivers it to several notice lists. People on each list can read at different times. Two staff members sharing one list may split its work instead of both receiving independent copies.

## Follow a booking request

1. Publish a stable BookingConfirmed event after the transaction commits.
2. Create separate subscriptions for receipts and analytics, with only the fields they need and filters when useful.
3. Scale receipt workers together within the same subscription if their job is to share work; create another subscription for a different independent outcome.
4. Define retry, dead-letter, and retention behavior per subscription. The booking service must not infer that publication means all subscribers finished.

## Worked example

At 300 events/s and three independent subscriptions, a broker may need to deliver around 900 messages/s, ignoring filters, duplicates and retries. A slow analytics subscription should not be allowed to exhaust the receipt sender's resources or prevent checkout from completing.

## Design tradeoffs and production signals

Use pub/sub to fan out completed facts. Avoid events with unclear ownership or private data that every subscriber can see needlessly. Track age and processing success per subscription, and know what happens when a subscriber is created after publication.

## Practice

If you add two workers to the receipt subscription, does that automatically give analytics its own copy?

<details>
<summary>Worked answer</summary>

No. Competing workers in one subscription share that subscription's work. Analytics needs its own subscription or independently managed read position.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/publisher-subscriber)
