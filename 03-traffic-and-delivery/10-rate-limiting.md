# Rate Limiting

[Previous lesson](09-cdn-and-edge-computing.md) · [Module index](README.md) · [Next lesson](11-token-bucket.md)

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

## Design tradeoffs and production signals

Pick keys, scopes, and units that match the scarce resource: searches may be cheap and holds expensive. Use a shared count or an explicitly allocated budget when the cap must span instances. A local 160/s rule on four servers may admit up to 640/s. Decide what happens if the limiter store fails: open may protect availability but overload a dependency; closed may protect writes but reject legitimate traffic. Measure allowed and blocked traffic, HTTP 429 rates by route, queue depth, and cancellation/checkout success.

## Practice

The service rejects 2% of requests, yet checkout latency is still rising. Is that proof the per-customer rate limit is too low?

<details>
<summary>Worked answer</summary>

No. Check the total accepted load, in-flight work, and downstream saturation. A few expensive requests can dominate the database even when callers stay within their individual quotas. Tune the rule against the real bottleneck.

</details>

[Primary reading](https://www.rfc-editor.org/rfc/rfc6585.html#section-4)
