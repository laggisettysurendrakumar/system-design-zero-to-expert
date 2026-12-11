# Chaos Engineering

[Previous lesson](25-incident-management.md) · [Module index](README.md) · [Next lesson](27-infrastructure-as-code.md)

## What it means

**Chaos engineering** is a controlled experiment that tests what happens when part of a system fails. It starts with a measured normal behavior and a hypothesis, then changes one condition under strict limits.

## Why it matters

Design diagrams often assume a failover or fallback works. A deliberate drill can reveal shared dependencies and recovery defects before an unplanned incident reaches customers.

## Everyday analogy

A theater conducts a supervised evacuation drill with clear boundaries and a stop signal. It learns whether people can get out without randomly blocking doors during an actual show.

## Follow a booking request

1. Establish a measurable steady state, such as successful checkout and no duplicate seat claims.
2. Choose an approved safe environment or bounded authorized scope. Set a stop condition, owner and restoration path.
3. Simulate loss of one test backend or add a bounded delay to a test dependency, then observe real outcome indicators and resource limits.
4. Restore normal operation, compare evidence to the hypothesis, and fix gaps before expanding scope.

## Worked example

A team believes losing one backend leaves enough checkout capacity. A controlled experiment shows success remains stable but pool waits approach the deadline. It did not cause an outage, yet revealed how little headroom is available for the next failure.

## Design tradeoffs and production signals

Start small, have authorization and avoid experiments whose effects cannot be bounded. Compare baseline and experiment, don't inject unrelated failures at once, and clean up. Track guardrail breaches and remediation completion rather than number of experiments alone.

## Practice

If the dashboard stays green but nobody tried confirming a seat, did the drill verify booking correctness?

<details>
<summary>Worked answer</summary>

No. It verified the observed metrics only. Include representative booking operations and check invariants with safe test data.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/reliability/testing-strategy)
