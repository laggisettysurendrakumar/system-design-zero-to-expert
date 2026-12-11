# SLAs

[Previous lesson](07-slos.md) · [Module index](README.md) · [Next lesson](09-error-budgets.md)

## What it means

A **service level agreement (SLA)** is an external commitment defining covered service targets and, often, remedies or terms if they are missed. An internal **SLO** is a management target; the two may use different definitions and windows.

## Why it matters

Teams must not promise a customer a contract they cannot measure or support. Dependencies with their own targets may not even cover the same operation that a customer uses.

## Everyday analogy

A theater may aim internally to seat most customers promptly, while a rental agreement specifies covered delays and compensation. The agreement has precise scope and terms beyond the operational target.

## Follow a booking request

1. Identify what the actual customer agreement covers, such as an API, tenant or region.
2. Measure that exact scope and window rather than substituting a more favorable internal metric.
3. Set a stronger internal target with a safety margin if feasible.
4. During a breach, preserve evidence and follow the appropriate contractual and support process.

## Worked example

An internal checkout indicator counts correct results within 800 ms. A provider's SLA only covers availability of a public API by a different method. Even if the provider met its SLA, the checkout could miss its internal objective because of dependency latency.

## Design tradeoffs and production signals

Use precise definitions and have appropriate owners review enforceable commitments. Track external and internal measurements separately. Avoid multiplying published percentages without considering common failure domains and how the definitions combine.

## Practice

If checkout misses its internal SLO, does it automatically owe customers SLA credits?

<details>
<summary>Worked answer</summary>

No. That depends on the actual agreement's scope, measurement, thresholds and terms. Investigate customer impact without conflating the two measures.

</details>

[Primary reading](https://sre.google/sre-book/service-level-objectives/)
