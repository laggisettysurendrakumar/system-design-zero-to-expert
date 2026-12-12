# Rate Limiting

[Previous lesson](09-cdn-and-edge-computing.md) · [Module index](README.md) · [Next lesson](11-token-bucket.md)

**Before you start.** Know how to count arrivals over a time interval and identify an authenticated account.

**Learning objective.** Combine per-customer fairness with a service budget and explain how to recover after rejection.

## What it means

A **rate limit** decides how many requests a caller, group, or service can make in a period of time. A **quota** is the allowance; the **key** tells the system whose allowance to check, such as a customer account and an operation.

## Why it matters

An event launch sends thousands of requests to a service with finite capacity. Without an admission rule, a few heavy callers can consume resources and slow down everyone. A rate limit can keep the critical work responsive, but it is not the same as adding capacity.

## Everyday analogy

A cinema lets each buyer start a limited number of ticket purchases per minute. That gives others a turn. The rule counts attempts; it doesn't guarantee that a seat is still available or that each purchase takes the same effort.

## Follow a booking request

1. The edge authenticates a customer and selects a rate-limit key for `POST /holds`. Keep anonymous traffic under a separate rule rather than treating an IP address as identity.
2. The limiter checks both the customer allowance and, where needed, a broader service allowance. A request must satisfy both. Decide which attempts count and document the rule.
3. If the caller goes over its limit, the service can return HTTP `429 Too Many Requests`. It can include `Retry-After` when it knows when to try again.
4. The booking application still enforces valid seat state and idempotency. A rate limiter counts arrivals; it does not prevent duplicate writes or double booking.

## Worked example

The booking database can sustain 200 writes/s at the target latency. Set an initial global cap of 160 hold attempts/s to leave headroom, then adjust based on measurements. A customer cap of 4 attempts per 10 seconds doesn't replace the global cap: 1,000 distinct customers can still arrive at once. Also cap in-flight work if latency rises; a requests-per-second limit alone need not bound the queue.

## Which limit should reject the fifth hold?

Suppose one customer sends five holds while the cinema still has 100 service slots. A four-attempt customer allowance rejects the fifth. Now suppose 161 distinct customers each request one hold in the same one-second window. The service budget of 160 binds first. Neither rule by itself covers both patterns.

A one-second window can spend all 160 slots in its first few milliseconds. Even evenly paced arrivals can accumulate when writes slow down. At 160 admitted attempts per second and a mean duration of 250 ms, expect about 40 active attempts in steady state. At one second per attempt the estimate rises to 160. Protect the database with a separate cap on simultaneous work and stop admitting more when the queue exceeds its deadline.

**Report exports.** A payroll platform might allow two exports per user per hour and ten simultaneous exports across a tenant. A user can have quota left while all workers are busy. Show when a personal allowance resets, and offer a bounded queue for temporary worker shortages. A client retrying a lost export response should reuse the job key.

```mermaid
flowchart TD
  A[Hold attempt] --> B{Customer quota left?}
  B -->|No| C[Return customer reset time]
  B -->|Yes| D{Service allowance left?}
  D -->|No| E[Decline excess demand]
  D -->|Yes| F[Consume both allowances atomically]
  F --> G{Existing booking key?}
  G -->|Yes| H[Return saved result]
  G -->|No| I[Attempt seat transaction]
```

## Experiment — Trace two counters across a reset

Predict the output, then save this as `demo.py` and run `python3 demo.py`.

```python
used = {}
service = {}
for second, user in [(0,"A"), (0,"A"), (0,"A"), (0,"B"), (0,"C"), (1,"A"), (1,"C")]:
    key = (user, second // 10)
    if used.get(key, 0) >= 2:
        result = "customer"
    elif service.get(second, 0) >= 3:
        result = "service"
    else:
        used[key] = used.get(key, 0) + 1
        service[second] = service.get(second, 0) + 1
        result = "accepted"
    print(second, user, result)
```

Expected output

```text
0 A accepted
0 A accepted
0 A customer
0 B accepted
0 C service
1 A customer
1 C accepted
```

The small model allows two admissions per customer per ten seconds and three overall each second. Only accepted attempts consume quota. At second one the service window has reset while A still has to wait until second ten. Concurrent servers need a shared atomic check and update to reproduce this serial decision. Expire old counters to bound memory.

**[C# lab](../hands-on-labs/csharp/05-distributed-rate-limiter/README.md)** — Follow one synthetic client across both instances. Compare the lab’s four requests per twelve seconds with this simulation. Predict how many admissions two independent local counters could allow.

## Design tradeoffs and production signals

Pick keys, scopes, and units that match the scarce resource: searches may be cheap and holds expensive. Use a shared count or an explicitly allocated budget when the cap must span instances. A local 160/s rule on four servers may admit up to 640/s. Decide what happens if the limiter store fails: open may protect availability but overload a dependency; closed may protect writes but reject legitimate traffic. Measure allowed and blocked traffic, HTTP 429 rates by route, queue depth, and cancellation/checkout success.

## Practice

The service rejects 2% of requests, yet checkout latency is still rising. Is that proof the per-customer rate limit is too low?

<details>
<summary>Worked answer</summary>

No. Check the total accepted load, in-flight work, and downstream saturation. A few expensive requests can dominate the database even when callers stay within their individual quotas. Tune the rule against the real bottleneck.

</details>

## Interview scenarios

1. Two instances each enforce four requests per window locally. How many can one caller obtain?
2. The shared counter becomes unavailable during a premiere. Should every call proceed?

<details>
<summary>Worked answers</summary>

1. Up to eight if it reaches both instances. A shared atomic counter for that caller restores the intended four across the pool.
2. Separate low-cost public reads from scarce seat writes. For holds, use a conservative fallback with known aggregate capacity or temporarily decline writes. Signal service unavailability rather than claiming the customer exceeded a measured quota. Restore gradually and monitor duplicate retries.

</details>

## Key takeaways

Define the key, window and counting rule. Rate controls arrivals while concurrency limits protect occupied resources.

## References

[Primary reading](https://www.rfc-editor.org/rfc/rfc6585.html#section-4)
