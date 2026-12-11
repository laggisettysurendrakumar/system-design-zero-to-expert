# Failure Modes

[Previous lesson](09-error-budgets.md) · [Module index](README.md) · [Next lesson](11-graceful-degradation.md)

## What it means

A **failure mode** is a specific way a system can stop meeting a promise. A component can be down, too slow, wrong, overloaded, or reachable only from part of the system.

## Why it matters

A recovery plan for a crash may not cover corruption or a dependency that keeps replying slowly. Naming the mode helps you choose a detector and a response that address the actual problem.

## Everyday analogy

If a box office's light is off, it's obviously closed. A clerk taking ten minutes per customer is a different failure. A fast clerk selling canceled shows is worse in another way.

## Follow a booking request

1. Identify the user promise, like one confirmed claim per seat.
2. List where it can fail: wrong cache record, delayed database write, unavailable region or lost acknowledgement.
3. For each, note what the customer sees, which signal detects it, and the safe default behavior.
4. Exercise selected failures in a bounded test and verify real user outcomes, not merely that components restarted.

## Worked example

A payment provider is slow but never returns an error. A breaker configured only for explicit failure responses may remain closed while queues and deadlines accumulate. Measure latency and timeouts as well as response codes, and consider queue containment.

## Design tradeoffs and production signals

Prioritize by impact, plausibility, detectability and recovery cost. Include shared dependencies and dependencies between failure modes. Avoid assuming redundancy protects against shared credentials, deployments or configuration. Keep evidence and test assumptions against real incidents.

## Practice

A standby passes a health check but lacks access to ticket receipt storage. Which mode did the check miss?

<details>
<summary>Worked answer</summary>

Partial functional failure. The service process can respond while one customer path cannot finish. Add a focused end-to-end check and document dependency-specific actions.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/reliability/failure-mode-analysis)
