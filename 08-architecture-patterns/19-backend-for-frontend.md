# Backend for Frontend

[Previous lesson](18-strangler-fig.md) · [Module index](README.md) · [Next lesson](20-sidecar-pattern.md)

## What it means

A **Backend for Frontend (BFF)** is a backend tailored to one client experience, such as a mobile app or a web dashboard. It can combine several business-service calls and return data shaped for that client.

## Why it matters

A mobile screen may need a compact payload and fewer network calls, while a desktop dashboard needs more detail. A tailored backend can reduce client complexity without giving each client a separate source of business truth.

## Everyday analogy

Different theater desks can prepare a short program for visitors and a detailed schedule for staff. Both draw on the same official show records.

## Follow a booking request

1. The mobile booking screen asks its BFF for show details, account context and seat display data in one call.
2. The BFF calls owning services with scoped authorization and a deadline. Make optional recommendations independent of required inventory information.
3. Keep authoritative seat and payment rules in their owning services, not scattered across mobile and web BFFs.
4. Measure payload size, fan-out and the effect of partial failures on each frontend.

## Worked example

A mobile client would make three serial network calls taking 100 ms each. A BFF can sometimes parallelize independent internal work and return a smaller single payload. If one call must depend on another result, it cannot be parallelized just because they're in the same BFF.

## Design tradeoffs and production signals

Use when client needs genuinely differ. An API gateway handles broad edge concerns; a BFF typically owns experience-specific composition. Too many BFFs can duplicate authentication and business rules. Track per-client latency, payload and cross-service calls.

## Practice

Should mobile and web BFFs decide differently about whether one customer can own the same seat?

<details>
<summary>Worked answer</summary>

No. They can format and compose views differently. The Booking service must enforce one consistent underlying ownership rule.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/backends-for-frontends)
