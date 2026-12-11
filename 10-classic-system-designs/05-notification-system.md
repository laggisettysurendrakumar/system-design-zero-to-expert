# Notification System

[Previous case](04-social-media-news-feed.md) · [Case index](README.md) · [Next case](06-file-storage-system.md)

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

## Tradeoffs and production signals

Use separate lanes for urgent transactional and optional traffic. Provider fallback trades availability for duplicate or compliance risk; implement only where the consent policy and state resolution allow. Avoid putting identifiers or secrets in metrics and previews.

## Practice

A reminder scheduled before the user opted out is still in the queue. What should happen?

<details>
<summary>Worked answer</summary>

Recheck the current preference at send time for optional traffic and suppress it if it is no longer allowed. A decision made when it entered the queue may be out of date.

</details>

[Further reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/queue-based-load-leveling)
