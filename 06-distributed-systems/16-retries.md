# Retries

[Previous lesson](15-idempotency.md) · [Module index](README.md) · [Next lesson](17-exponential-backoff-and-jitter.md)

## What it means

A **retry** is another attempt at an operation that did not return a usable result. A **transient error** is one likely to clear, such as a short network interruption. A retry must still fit the overall deadline and the operation must be safe to repeat.

## Why it matters

Retries can recover brief failures. They can also pile onto a service already overloaded, and a timeout may hide a successful change. Treat a retry as a production policy, not a reflex.

## Everyday analogy

If a call drops while asking a cinema to check hours, calling again is usually fine. If you asked them to charge a card, you first need to identify the prior attempt rather than starting a fresh purchase.

## Follow a booking request

1. Set an end-to-end deadline for a booking request and reserve time for a usable reply.
2. Classify responses: validation and permission failures are not cured by repetition; overload may call for slower traffic rather than immediate retry.
3. Repeat only safe operations, or reuse the original idempotency key and inspect the outcome where needed.
4. Pick which layer owns retries, bound attempts and duration, and add delay/jitter when appropriate.

## Worked example

A gateway makes three attempts total, and the upstream client used by that gateway also makes three attempts per call. One user request can now produce up to nine downstream attempts. Retrying at several layers multiplies pressure precisely when the dependency is least able to handle it.

## Design tradeoffs and production signals

Prefer bounded retries with explicit deadlines, cancellation, and a retry budget. Honor supported retry hints. Measure attempts per request, retry recoveries, timeouts, latency and remaining capacity. Even a retryable class should stop when the action cannot complete within the remaining user budget.

## Practice

The service returns “seat already sold.” Should the client retry the same hold three times?

<details>
<summary>Worked answer</summary>

No. This is an expected business outcome, not a transient transport failure. Offer a fresh seat selection; don't hide the result behind extra calls.

</details>

[Primary reading](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
