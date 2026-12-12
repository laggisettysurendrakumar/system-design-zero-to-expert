# Weighted Round Robin

[Previous lesson](03-round-robin.md) · [Module index](README.md) · [Next lesson](05-least-connections.md)

**Learning objective.** Derive weights from measured capacity and check whether a rollout is safe.

**Before you start.** Be comfortable with ratios and the rotating pointer in round robin.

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

## Choosing a split for the cinema premiere

After a hardware upgrade, a fresh benchmark shows A handles 240 seat lookups per second within the response target and B handles 120. Divide both by 120 to get weights 2 and 1. Each unit represents one third of incoming traffic. At 300 lookups per second, A gets about 200 and B gets 100. Both use about 83% of their measured limits. An equal split would send B 150, exceeding its limit by 30 while A has room.

If the payment mix cuts B to 60 requests per second while A stays at 240, the new ratio is 4 to 1. At 300 per second that leaves zero margin. To keep 20% of capacity free, reduce admitted traffic to 240 per second or add capacity. Restore the old ratio only after replaying the changed mix against the repaired version.

**Document conversion.** A fast machine converts three small invoices while a slower machine converts one. A 3 to 1 split makes sense for invoices. A scanned contract can occupy either machine for a minute. Separate scans before benchmarking, or a large batch of contracts will invalidate the invoice weights.

```mermaid
flowchart TD
  A[Measure capacity by workload] --> B[Compute shares]
  B --> C{Within target on both?}
  C -->|No| D[Limit demand or add workers]
  D --> A
  C -->|Yes| E[Apply weights gradually]
  E --> F{Latency rising on B?}
  F -->|Yes| G[Reduce B share and retest]
  G --> A
  F -->|No| H[Keep monitoring route mix]
```

## Experiment — Smooth out consecutive turns

Predict the output, then save this as `demo.py` and run `python3 demo.py` with Python 3.

```python
weights = [2, 1]
credit = [0, 0]
order = []
for _ in range(6):
    credit = [c + w for c, w in zip(credit, weights)]
    winner = credit.index(max(credit))
    order.append("AB"[winner])
    credit[winner] -= sum(weights)
print("".join(order), credit)
```

Expected output

```text
ABAABA [0, 0]
```

Credit tracks turns owed. After the first pick the scores are −1 and 1. Adding weights again gives 1 and 2, so B wins next. A simple repeated AAB list gives the same totals with a different starting burst. Try weights 1 and 1. The first tied score goes to A. This demonstration assumes a fixed healthy pool.

**[C# lab](../hands-on-labs/csharp/03-nginx-load-balancing/README.md)** — Locate the upstream server entries. In a disposable local copy give A weight 2 and B weight 1. Count responses over many fresh requests with both healthy. Compare the long-run share with the model before stopping B.

## Design tradeoffs and production signals

Weights should reflect measured capacity for the real mix, not just CPU counts. Use them for known capacity differences or a gradual rollout, not as a substitute for readiness checks and load shedding. Small samples and long-lived connections can diverge significantly from the expected percentages. During a rollout, compare errors and latency by version and have a rollback threshold.

## Practice

A:B is 3:1 and the total arrival rate is 200 requests/s. B can handle 70 requests/s. How much traffic does B normally get, and what if A disappears?

<details>
<summary>Worked answer</summary>

B normally gets about 50 requests/s. If A disappears, B can face 200 requests/s, which exceeds its measured capacity by 130 requests/s. Design for that failure with spare capacity, backpressure, or an explicit degraded mode.

</details>

## Interview scenarios

1. With weights 2 and 1, how many of 900 requests should reach B over complete cycles? What if A disappears?
2. Should a new release get weight 1 against an old release with weight 9 to guarantee exactly ten percent of customers?

<details>
<summary>Worked answers</summary>

1. B gets 300 while both participate. If B remains the only eligible target, all admitted traffic goes there. Enforce its rate limit independently.
2. That targets a share of assignments. One customer can make many requests. For stable customer cohorts use a deterministic customer assignment and monitor traffic per cohort.

</details>

## Key takeaways

Weights express relative capacity for a particular mix. Recalculate the absolute load after every pool change.

## References

[Primary reading](https://nginx.org/en/docs/http/ngx_http_upstream_module.html)
