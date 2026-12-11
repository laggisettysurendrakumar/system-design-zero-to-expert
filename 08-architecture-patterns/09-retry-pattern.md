# Retry Pattern

[Previous lesson](08-bulkhead.md) · [Module index](README.md) · [Next lesson](10-cqrs.md)

## What it means

The **retry pattern** defines when and how an operation is tried again after a temporary failure. It includes what counts as retryable, a total deadline, attempt limits, and protection against duplicate effects.

## Why it matters

A retry can hide small network failures, but it can also repeat a payment or amplify overload. The pattern belongs at a deliberate architecture boundary rather than in every library and service.

## Everyday analogy

A clerk can redial after a busy signal. If the last call may have booked a seat, asking for the same attempt is safer than asking to make another one.

## Follow a booking request

1. Choose a single primary retry layer for the outbound payment status lookup.
2. Retry temporary connection failures within the request budget. Do not retry validation, authorization or definitive seat conflict responses.
3. Use bounded backoff with jitter and respect valid provider retry hints.
4. Carry a stable identity over repeated side-effect attempts or inspect the known state first. Stop once the outcome is known or the deadline is exhausted.

## Worked example

Three layers each allow three attempts total for the same operation. In the worst aligned case one user request generates up to 27 backend attempts. Centralize the retry owner and measure attempts per request to spot accidental amplification.

## Design tradeoffs and production signals

Use for transient failures, not permanent errors. Combine with a circuit breaker for prolonged failures and backpressure for overload. Track recovery rate, duplicate effects, latency and attempts. Budget retries alongside initial deadline and reserved capacity.

## Practice

Why is a new idempotency key on every retry the wrong default?

<details>
<summary>Worked answer</summary>

To the receiver it can look like a new operation. Preserve the identity of the original attempt so retries can retrieve or safely resolve its existing result.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/retry)
