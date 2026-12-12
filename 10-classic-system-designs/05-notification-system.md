# Notification System

[Previous case](04-social-media-news-feed.md) · [Case index](README.md) · [Next case](06-file-storage-system.md)

**Before you start.** Understand a queue, a retry and an opt-in preference.

**Learning objective.** Schedule delivery within provider capacity and distinguish submission from confirmed delivery.

## What we are building

A notification system delivers customer messages through channels such as email, SMS, or in-app notices. It needs to answer whether a message was queued, accepted by a provider, or actually delivered, and those answers can differ.

## Scope and promises

Send booking receipts and opt-in reminders. Respect consent, preferences, quiet hours and transactional policy. Assume a launch emits 100,000 notifications over five minutes. Payment-sensitive details shouldn't be exposed in previews or logs.

## Size the first version

100,000 over 300 seconds is about 333 messages/s. If a provider safely accepts 200/s, backlog grows around 133/s during that peak absent another provider or channel. Estimate the maximum delay and expire reminders that are no longer useful.

## API and stored state

Record intent with account, template version, locale, category and unique delivery key. `GET /notifications/{id}` shows state such as queued, submitted, provider-confirmed, or failed. Store consent and provider references separately from message content retention.

## Follow the request

1. Booking commits and emits a receipt event via an outbox.
2. Resolve template and allowed channel, then enqueue delivery by priority and provider constraints.
3. Send using a deterministic identity where supported; acknowledge only after durable outcome tracking.
4. Validate and reconcile provider callbacks. Check current preferences before optional sends and avoid treating provider acceptance as delivery.

## Failure and recovery

A provider accepted a request but its response was lost. Retrying on a different provider could duplicate the message. Query the first provider by supported identity or mark pending and reconcile rather than racing multiple send paths. Track oldest pending delivery, throttling, duplicate complaints and consent enforcement.

## High-level design (HLD)

The booking service saves a notification intent with its transaction. A scheduler evaluates category, locale and delivery time. Separate urgent receipts from optional reminders so a promotion cannot delay a paid ticket. A sender adapter submits eligible messages and records the provider reference. A later status update can confirm delivery. Check preferences again at send time for categories where consent matters. Avoid putting private booking details in previews.

```mermaid
flowchart TD
  A["Booking service"] --> B["Notification coordinator"]
  B --> C["Preference and intent store"]
  B --> D["Priority queues"]
  D --> E["Channel worker"]
  E --> F["Provider and status callback"]
```

## Low-level design (LLD) and data model

Use Intent(id, bookingId, category, templateVersion, locale, dueAt, expiresAt, state) with a unique delivery key. Attempt(intentId, provider, providerReference, result) preserves delivery evidence. A worker claims a due intent for a limited interval. If submission times out, reconcile with the provider before switching channels. Deduplicate callback IDs and reject stale state transitions. An expired reminder must not be revived by a retry.

## Cinema walkthrough

1. The buyer confirms a ticket and gets a receipt intent. The cinema also schedules an optional reminder two hours before the show.
2. The buyer disables reminders. The worker rechecks preferences and suppresses the reminder while processing the receipt under its own policy.
3. The provider accepts the receipt but loses the response. Reconcile using the original reference and update the status without creating a new ticket.

**Compare another domain.** A parcel reminder loses its value after collection. Recheck shipment state just before sending. A delivered package should suppress a queued pickup alert even if the original notification was valid.

## Cost model and scaling stages

At 200 submissions per second over 300 seconds the provider can accept 60,000 of 100,000 messages. The remaining 40,000 need 200 more seconds with no new arrivals. At a hypothetical 0.003 units per submission, 100,000 sends cost 300 units. Five percent unnecessary repeats would add 15 units.

1. **Start.** Use one provider and a durable intent table with visible delivery state.
2. **Scale.** Separate channels and priority budgets when the oldest receipt approaches its deadline.
3. **Recover.** After an outage, expire stale reminders, reconcile uncertain submissions and drain valid messages within provider limits.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
jobs = [(0,600,True),(0,120,True),(0,600,False)]
now = 300
print(["send" if consent and start<=now<end else "skip" for start,end,consent in jobs])
```

Expected output

```text
['send', 'skip', 'skip']
```

Only the first optional message is current and permitted. Lab 14 verifies how intent can survive a publication failure. Provider acceptance and consent checks remain separate application responsibilities.

## Tradeoffs and production signals

Use separate lanes for urgent transactional and optional traffic. Provider fallback trades availability for duplicate or compliance risk; implement only where the consent policy and state resolution allow. Avoid putting identifiers or secrets in metrics and previews.

## Practice

A reminder scheduled before the user opted out is still in the queue. What should happen?

<details>
<summary>Worked answer</summary>

Recheck the current preference at send time for optional traffic and suppress it if it is no longer allowed. A decision made when it entered the queue may be out of date.

</details>

## Interview scenario

The provider acknowledges a submission but the buyer sees no email. Should the dashboard say delivered?

<details>
<summary>Worked answer</summary>

Show submitted until delivery evidence arrives. Offer an authorized download of the actual ticket. Check status callbacks and bounce reports before resending with a stable identity.

</details>

## What to remember

Preserve intent, reevaluate eligibility and report the strongest delivery evidence actually available.

## Further reading and practice

[C# lab — transactional outbox](../hands-on-labs/csharp/14-transactional-outbox/README.md)

[Further reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/queue-based-load-leveling)
