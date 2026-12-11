# SLOs

[Previous lesson](06-slis.md) · [Module index](README.md) · [Next lesson](08-slas.md)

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

## Design tradeoffs and production signals

Avoid starting at 100% unless the definition and failure assumptions genuinely make sense. Review objectives as usage changes. Monitor burn rates and measurement coverage, not a single healthy instant. Document data source, team owner and release policy.

## Practice

A service reports “99.9% reliable” without saying which requests or period it measured. Is that an actionable SLO?

<details>
<summary>Worked answer</summary>

No. Without an indicator definition, scope and window, operators cannot distinguish improvement from a change in counting.

</details>

[Primary reading](https://sre.google/sre-book/service-level-objectives/)
