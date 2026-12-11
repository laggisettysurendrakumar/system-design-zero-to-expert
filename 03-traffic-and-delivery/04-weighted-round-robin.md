# Weighted Round Robin

[Previous lesson](03-round-robin.md) · [Module index](README.md) · [Next lesson](05-least-connections.md)

## What it means

**Weighted round robin** gives some backends a larger share of new assignments than others. A **weight** is a relative routing preference: weights 2 and 1 aim for roughly two-thirds and one-third of assignments while both backends are eligible.

## Why it matters

A big machine can serve more traffic than a small one. Equal routing can overload the smaller machine while the larger one has spare capacity. Weights also let a team send a small share of traffic to a new version for a controlled rollout.

## Everyday analogy

Imagine ticket counters where one can serve twice as many people as the other. Give the faster counter about two turns for each turn at the slower one. The rule still counts arrivals, not the difficulty of each request.

## Follow a booking request

1. Benchmark both servers using a representative booking workload and a response-time target.
2. A reliably serves 120 requests/s and B serves 60 requests/s. Start with weights 2:1 and leave room for a surge.
3. At 135 requests/s with similar costs, the assignments average about 90 requests/s for A and 45 for B. Some implementations spread the weighted turns smoothly rather than grouping them.
4. If A becomes unhealthy, B receives up to all eligible new traffic unless other policy caps or drops it. B cannot handle 135 requests/s simply because the weight changed.

## Worked example

Suppose B's version serves one unusual payment method much more slowly. Weight 2:1 may fit the benchmark but still violate latency targets when that payment method becomes popular. Compare per-route latency and actual per-target throughput, then revisit the weight or route design.

## Design tradeoffs and production signals

Weights should reflect measured capacity for the real mix, not just CPU counts. Use them for known capacity differences or a gradual rollout, not as a substitute for readiness checks and load shedding. Small samples and long-lived connections can diverge significantly from the expected percentages. During a rollout, compare errors and latency by version and have a rollback threshold.

## Practice

A:B is 3:1 and the total arrival rate is 200 requests/s. B can handle 70 requests/s. How much traffic does B normally get, and what if A disappears?

<details>
<summary>Worked answer</summary>

B normally gets about 50 requests/s. If A disappears, B can face 200 requests/s, which exceeds its measured capacity by 130 requests/s. Design for that failure with spare capacity, backpressure, or an explicit degraded mode.

</details>

[Primary reading](https://nginx.org/en/docs/http/ngx_http_upstream_module.html)
