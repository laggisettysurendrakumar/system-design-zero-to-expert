# Publish/Subscribe

[Previous lesson](02-message-queues.md) · [Module index](README.md) · [Next lesson](04-at-most-once-delivery.md)

**Before you start.** Recognize an event and a worker queue.

**Learning objective.** Distinguish independent subscribers from workers sharing one subscription.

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

## Decision walkthrough — Handle subscription delivery

A cinema publishes one confirmation for each of 100 bookings. Receipts and analytics need separate subscriptions. Two receipt workers share the receipt subscription. They should divide its 100 jobs, while analytics receives another 100 deliveries before retries. Giving each worker its own subscription would instead duplicate the intended receipt work. Keep a stable consumer identity when scaling workers.

```mermaid
flowchart TD
  A["Handle subscription delivery"] --> B{"Effect already recorded?"}
  B -->|Yes| C["Acknowledge this subscription"]
  B -->|No| D["Apply subscriber action"]
  D --> E{"Action saved?"}
  E -->|Yes| C
  E -->|No| F["Retry only this subscriber"]
```

**A second domain.** A university announces graduation. The library and alumni office each need the full list. Additional library staff divide the library’s tasks. A delayed alumni office should be able to recover its own backlog independently.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
events = list(range(100))
workers = [events[i::2] for i in range(2)]
print([len(w) for w in workers],len(events),len(set(workers[0]).intersection(workers[1])))
```

Expected output

```text
[50, 50] 100 0
```

The model assigns equal turns deliberately. Real delivery can be uneven. Lab 12 provides a queue baseline. Add a separate logical subscription on paper and track which failures affect it.

## Design tradeoffs and production signals

Use pub/sub to fan out completed facts. Avoid events with unclear ownership or private data that every subscriber can see needlessly. Track age and processing success per subscription, and know what happens when a subscriber is created after publication.

## Practice

If you add two workers to the receipt subscription, does that automatically give analytics its own copy?

<details>
<summary>Worked answer</summary>

No. Competing workers in one subscription share that subscription's work. Analytics needs its own subscription or independently managed read position.

</details>

## Interview scenario

One subscriber is offline for a day. Does publishing alone guarantee recovery?

<details>
<summary>Worked answer</summary>

Check whether its subscription existed, whether messages were retained and whether expiry or backlog limits were exceeded. Rebuild from an authoritative source if the missing history is gone.

</details>

## What to remember

Count deliveries per subscription and divide each subscription’s work among its workers.

## Further reading and practice

[C# lab — rabbitmq processing](../hands-on-labs/csharp/12-rabbitmq-processing/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/publisher-subscriber)
