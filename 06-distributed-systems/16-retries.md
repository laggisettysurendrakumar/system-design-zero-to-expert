# Retries

[Previous lesson](15-idempotency.md) · [Module index](README.md) · [Next lesson](17-exponential-backoff-and-jitter.md)

**Before you start.** Recognize timeouts and temporary failures.

**Learning objective.** Decide whether another attempt is safe and fits the remaining deadline.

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

## Decision walkthrough — Evaluate next attempt

The cinema has 800 ms to answer. Reserve 100 ms for the final response. The first call takes 350 ms and the planned delay is 80 ms. Only 270 ms remain for work. A 300 ms retry cannot fit. If payment may already have committed, use a status query under the original key. For a rejected seat claim, no retry budget can make the same seat available immediately.

```mermaid
flowchart TD
  A["Evaluate next attempt"] --> B{"Safe and within deadline?"}
  B -->|Yes| C["Send bounded request"]
  B -->|No| D["Check operation status"]
  D --> E{"Known absent and time remains?"}
  E -->|Yes| C
  E -->|No| F["Return outcome or pending"]
```

**A second domain.** A courier retries a temporarily unavailable postcode lookup. An invalid postcode instead needs a corrected address. Keep these outcomes separate in metrics so bad input cannot trigger unnecessary load.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for elapsed in [250,350,600]:
    left = 800-100-elapsed-80
    print(left>=300,end=" ")
```

Expected output

```text
True False False
```

Only the first situation has time for a complete retry. The remaining deadline must also cap the actual call. Use Lab 16 to see how an open breaker can prevent an otherwise eligible attempt.

## Design tradeoffs and production signals

Prefer bounded retries with explicit deadlines, cancellation, and a retry budget. Honor supported retry hints. Measure attempts per request, retry recoveries, timeouts, latency and remaining capacity. Even a retryable class should stop when the action cannot complete within the remaining user budget.

## Practice

The service returns “seat already sold.” Should the client retry the same hold three times?

<details>
<summary>Worked answer</summary>

No. This is an expected business outcome, not a transient transport failure. Offer a fresh seat selection; don't hide the result behind extra calls.

</details>

## Interview scenario

At 200 requests per second, 25% need one retry. What is the new rate?

<details>
<summary>Worked answer</summary>

Fifty additional attempts raise demand to 250 per second. Cap retries if the dependency cannot absorb that increase. Track first attempts separately from repeats.

</details>

## What to remember

Require a retryable cause, safe operation identity and sufficient remaining time.

## Further reading and practice

[C# lab — polly circuit breaker](../hands-on-labs/csharp/16-polly-circuit-breaker/README.md)

[Primary reading](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
