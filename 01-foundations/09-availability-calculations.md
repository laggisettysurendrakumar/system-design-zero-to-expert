# Availability calculations

[Previous reading](../01-foundations/08-capacity-planning.md) · [Module](README.md)

**Learning goal** · Convert a service objective into an error budget and interpret an incident using the correct denominator.

## What it means

An **availability calculation** measures the fraction of a defined observation window in which a service met its usability promise. For a request-based measure, divide good eligible requests by all eligible requests. For a time-based measure, divide usable time by total observed time. Multiply the fraction by 100 to express it as a percentage. Define “good,” the window and the measurement point before doing the arithmetic.

## Why it matters

A percentage lets a team turn “usually works” into a promise it can check. The fraction outside the target is the **error budget**, the amount of failure allowed over that window. The choice of measure matters because one minute at peak traffic can affect more people than an hour overnight.

## Apply the concept

**How much failure can a launch absorb?**

A store that closes during its busiest minute loses more customers than one that closes at dawn. Request weighting captures part of that difference.

### Compute two budgets

A 30-day month contains 43,200 minutes. A time target of 99.95% allows 21.6 bad minutes. With ten million eligible requests, a separate request target of 99.95% allows 5,000 bad requests. An outage affecting 200 requests a second spends that entire request budget in 25 seconds.

For two independent mandatory components each available 99.9% of the time, simultaneous availability is 0.999 × 0.999 = 99.8001%. For two interchangeable independent replicas where either can serve all traffic and failover is perfect, both fail with probability 0.001 squared. The resulting 99.9999% estimate collapses if they depend on a shared failing database.

Measure at the user boundary. A failed gateway may prevent requests from reaching server logs. Add external probes and compare them with client observations.

```mermaid
flowchart TD
    A[Eligible attempts] --> B{Correct answer by deadline?}
    B -->|Yes| G[Good]
    B -->|No| F[Bad]
    F --> T[Compare count with allowance]
    T --> R{Enough time to roll back?}
    R -->|Yes| W[Monitor remaining allowance]
    R -->|No| P[Reduce exposure immediately]
```

## Count a partial outage

A search app serves two cities. In a ten-minute window City A sends 9,000 eligible searches and all succeed. City B sends 1,000 and 200 fail. Fleet request availability is 9,800 / 10,000 = 98%. The local experience in City B is 800 / 1,000 = 80%. A simple average of the two city percentages gives 90%, which answers a different question by assigning equal weight to cities.

A 99.9% request objective for these 10,000 searches allows ten failures. Observing 200 failures consumes twenty times that window’s allowance. For a monthly objective, calculate the monthly budget separately. Ten bad minutes alone do not determine how many monthly requests failed.

**Make a prediction.** Which two charts should the incident lead see?

<details>
<summary>Compare your reasoning</summary>

Show the overall count of good and eligible requests plus the same ratio split by city. Keep denominators visible so a tiny sample does not look as decisive as thousands of failures.

</details>

## Measure a launch incident minute by minute

A gateway records 100,000 eligible attempts per hour. The objective is 99.9% good attempts over that hour. A bad deployment reaches one region. The region reports 12 bad requests per minute while all other regions serve normally.

| Time since deployment | Total bad attempts | Hourly allowance used |
| --- | ---: | ---: |
| 1 minute | 12 | 12% |
| 5 minutes | 60 | 60% |
| 8 minutes | 96 | 96% |
| 9 minutes | 108 | 108% |

The assumed hour permits 100 failures. At a constant 12 per minute, exhaustion takes eight minutes and twenty seconds. A five-minute detection delay leaves only three minutes and twenty seconds for mitigation. If rollback takes five minutes, start acting earlier or reduce exposure with a smaller rollout.

During an ongoing hour the final volume is unknown. Recompute the forecast when traffic changes. Report counts next to percentages and count failures seen before the application, including gateway timeouts.

## Try it yourself

Save the code as `exercise.py` and run `python3 exercise.py` with Python 3 and its standard library. Predict the printed result before running it.

```python
from fractions import Fraction

total = 100_000
target = Fraction(999, 1000)
allowed = int(total * (1 - target))
assert allowed == 100
assert 8 * 12 <= allowed < 9 * 12
print(allowed * 60 // 12)
```

<details>
<summary>Expected result and experiment</summary>

```text
500
```

The output is seconds to consume the allowance under a steady rate. Use 50,000 eligible requests with the same failure rate. The allowance halves. Exact fractions avoid a rounding error at a whole-request boundary.

</details>

**Connect it to the [implementation lab](../hands-on-labs/csharp/19-opentelemetry-tracing/README.md).** Follow the trace for an unavailable dependency. Decide whether the caller received a usable result and which boundary should record it.

## Check your reasoning

A release causes 800 bad requests out of the monthly allowance above. What fraction remains?

<details>
<summary>Worked solution</summary>

4,200 remain, or 84%, assuming no other failures and the same final request volume. Reassess the denominator as volume changes.

</details>

## Interview follow-up

Can two replicas meet five nines if their only gateway is available 99.9% of the time?

<details>
<summary>Compare your answer</summary>

The gateway is mandatory, so end-to-end time availability cannot exceed its availability in this design.

</details>

## Design review

**Can a quiet region have a serious outage while the fleet stays within target?**

<details>
<summary>Worked answer</summary>

Yes. A small region contributes few attempts to the overall ratio. Inspect each required customer segment and decide whether any needs a separate objective.

</details>

**What if monitoring sees no requests for ten minutes?**

<details>
<summary>Worked answer</summary>

An empty denominator leaves the request ratio undefined. Compare an external probe and upstream traffic before treating the gap as healthy or unavailable.

</details>

[Continue to Single points of failure](10-single-points-of-failure.md)

[Further reading · Service level objectives](https://sre.google/sre-book/service-level-objectives/)
