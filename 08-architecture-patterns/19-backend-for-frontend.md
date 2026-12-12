# Backend for Frontend

[Previous lesson](18-strangler-fig.md) · [Module index](README.md) · [Next lesson](20-sidecar-pattern.md)

**Before you start.** Understand why a phone and a desktop need different response shapes.

**Learning objective.** Design a client-specific response without duplicating inventory rules.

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

## Decision walkthrough — Build mobile card

A cinema mobile app needs a compact poster, show time and availability hint. A desktop dashboard also needs cast and sales trends. A mobile backend can combine three calls in parallel, returning essential details while omitting a delayed recommendation. At latencies of 80, 120 and 200 ms, sequential calls take 400 ms. Parallel completion takes about 200 ms plus overhead. If the slowest field is optional, a 150 ms cutoff can preserve the required screen.

```mermaid
flowchart TD
  A["Build mobile card"] --> B{"Required fields ready?"}
  B -->|Yes| C["Return card with available extras"]
  B -->|No| D["Wait within screen deadline"]
  D --> E{"Required fields arrive?"}
  E -->|Yes| C
  E -->|No| F["Return explicit unavailable state"]
```

**A second domain.** A delivery driver needs the next stop and a contact action. A dispatcher needs the fleet map. Separate response shapes reduce transfer while the central dispatch service still decides which driver owns a route.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
calls = {"show":80,"availability":120,"suggestions":200}
print(sum(calls.values()), max(calls.values()), [k for k,v in calls.items() if v<=150])
```

Expected output

```text
400 200 ['show', 'availability']
```

The model assumes independent calls starting together. Lab 04 demonstrates forwarding. A backend for a frontend also aggregates and maps fields. Mark which responses require personalized access checks.

## Design tradeoffs and production signals

Use when client needs genuinely differ. An API gateway handles broad edge concerns; a BFF typically owns experience-specific composition. Too many BFFs can duplicate authentication and business rules. Track per-client latency, payload and cross-service calls.

## Practice

Should mobile and web BFFs decide differently about whether one customer can own the same seat?

<details>
<summary>Worked answer</summary>

No. They can format and compose views differently. The Booking service must enforce one consistent underlying ownership rule.

</details>

## Interview scenario

What if the mobile backend and desktop backend calculate different cancellation fees?

<details>
<summary>Worked answer</summary>

Move the calculation to the authoritative booking capability. Let each frontend backend format the same quote. Include a quote ID and expiry so stale previews are recognizable.

</details>

## What to remember

Adapt the response to the screen. Keep shared business decisions with the service that owns them.

## Further reading and practice

[C# lab — reverse proxy](../hands-on-labs/csharp/04-reverse-proxy/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/backends-for-frontends)
