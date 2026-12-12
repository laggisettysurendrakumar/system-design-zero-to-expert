# SLOs

[Previous lesson](06-slis.md) · [Module index](README.md) · [Next lesson](08-slas.md)

**Before you start.** Know how to compute a good-event fraction.

**Learning objective.** Select a service objective and translate it into an allowable failure count.

## What it means

A **service level objective (SLO)** is the target value of an SLI over a defined window. An example is “99.9% of eligible checkout attempts receive a correct result in 800 ms or less over 30 days.”

## Why it matters

The objective gives teams a shared definition of acceptable reliability. It helps decide when to work on resilience versus ship changes and makes an otherwise vague “be fast” requirement testable.

## Everyday analogy

A theater promises itself that nearly all customers in a valid line receive a clear answer within two minutes. The target is specific enough to compare busy evenings with normal operation.

## Follow a booking request

1. Identify the experience that matters to buyers and define its SLI.
2. Pick a target, time window and scope from user needs and measured baseline.
3. Measure against that same definition, and add guardrails for neglected cohorts when a global number hides an underserved group.
4. Agree what actions follow when the objective is threatened. Result and latency SLOs may be separate or explicitly combined.

## Worked example

At one million eligible attempts per month, a 99.9% good-event objective allows 1,000 not-good events. An objective of 99.99% allows only 100. Each extra nine changes operating effort, and it only makes sense if users need that guarantee.

## Decision walkthrough — Evaluate service objective

A cinema sees 200,000 eligible checkouts per week. A 99.9% objective allows 200 misses. A single release producing 150 misses uses three quarters of that allowance. Before tightening to 99.99%, ask whether reducing tolerated misses to 20 justifies extra redundancy and slower changes. Specify whether the window rolls daily or resets at a calendar boundary. Keep a separate view of premiere traffic so a short launch failure cannot hide inside a quiet month.

```mermaid
flowchart TD
  A["Evaluate service objective"] --> B{"Eligible good fraction meets target?"}
  B -->|Yes| C["Continue measured rollout"]
  B -->|No| D["Check scope and missing outcomes"]
  D --> E{"Corrected measurement meets target?"}
  E -->|Yes| C
  E -->|No| F["Prioritize reliability work"]
```

**A second domain.** A library’s search page can tolerate short periods of stale data while exam registration has a deadline. Separate objectives reflect the different costs of failure. A combined average may hide a missed registration window.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
from decimal import Decimal
for target in ["0.999","0.9999"]:
    print(int(200000*(1-Decimal(target))),end=" ")
```

Expected output

```text
200 20
```

Decimal arithmetic avoids rounding a boundary down because of binary representation. In Lab 23 identify which threshold applies to one test run and which production evidence would be needed for a weekly objective.

## Design tradeoffs and production signals

Avoid starting at 100% unless the definition and failure assumptions genuinely make sense. Review objectives as usage changes. Monitor burn rates and measurement coverage, not a single healthy instant. Document data source, team owner and release policy.

## Practice

A service reports “99.9% reliable” without saying which requests or period it measured. Is that an actionable SLO?

<details>
<summary>Worked answer</summary>

No. Without an indicator definition, scope and window, operators cannot distinguish improvement from a change in counting.

</details>

## Interview scenario

Can a short passing load test establish a monthly SLO?

<details>
<summary>Worked answer</summary>

No. It samples a controlled workload and lacks actual incident history. Use it as a release signal alongside production measurements over the stated window.

</details>

## What to remember

Choose a target based on the consequence of failure and name the service, population and time window.

## Further reading and practice

[C# lab — k6 load testing](../hands-on-labs/csharp/23-k6-load-testing/README.md)

[Primary reading](https://sre.google/sre-book/service-level-objectives/)
