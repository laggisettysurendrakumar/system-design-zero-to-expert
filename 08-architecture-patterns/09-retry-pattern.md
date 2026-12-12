# Retry Pattern

[Previous lesson](08-bulkhead.md) · [Module index](README.md) · [Next lesson](10-cqrs.md)

**Before you start.** Know which operations can be repeated safely.

**Learning objective.** Place retry ownership at one layer and calculate maximum downstream demand.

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

## Decision walkthrough — Lookup payment status

A cinema gateway retries three times in total. Its client library also attempts each call three times. One status lookup can become nine requests. At 100 user lookups per second that is up to 900 attempts per second during an outage. Assign the status client three total attempts and disable the redundant layer. Stop on a definitive result, a permanent rejection or an exhausted deadline. A charge request with unknown outcome needs the existing operation ID and reconciliation.

```mermaid
flowchart TD
  A["Lookup payment status"] --> B{"First call definitive?"}
  B -->|Yes| C["Return known result"]
  B -->|No| D["Classify failure and retry within budget"]
  D --> E{"Outcome established?"}
  E -->|Yes| C
  E -->|No| F["Show pending and reconcile"]
```

**A second domain.** A shipping address lookup may recover after a transient network failure. A rejected postal format needs corrected data. Record failure classes separately so a broken input form cannot trigger a retry storm.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
from math import prod
for attempts in [[3,3],[1,3],[1,1]]:
    print(prod(attempts)*100,end=" ")
```

Expected output

```text
900 300 100
```

These are upper bounds on attempts attributable to one second of input. Delays may spread them over later seconds. In Lab 16 inspect how many calls reach the dependency while the circuit is open.

## Design tradeoffs and production signals

Use for transient failures, not permanent errors. Combine with a circuit breaker for prolonged failures and backpressure for overload. Track recovery rate, duplicate effects, latency and attempts. Budget retries alongside initial deadline and reserved capacity.

## Practice

Why is a new idempotency key on every retry the wrong default?

<details>
<summary>Worked answer</summary>

To the receiver it can look like a new operation. Preserve the identity of the original attempt so retries can retrieve or safely resolve its existing result.

</details>

## Interview scenario

Why stop retrying before the user’s deadline expires?

<details>
<summary>Worked answer</summary>

A useful attempt needs time for transmission, processing and the final response. If that time is unavailable, a late request adds load and may create another uncertain write.

</details>

## What to remember

Budget attempts across the entire call chain and nominate one owner.

## Further reading and practice

[C# lab — polly circuit breaker](../hands-on-labs/csharp/16-polly-circuit-breaker/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/retry)
