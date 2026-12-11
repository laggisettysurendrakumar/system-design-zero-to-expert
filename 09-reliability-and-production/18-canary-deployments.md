# Canary Deployments

[Previous lesson](17-blue-green-deployments.md) · [Module index](README.md) · [Next lesson](19-rollbacks.md)

## What it means

A **canary deployment** exposes a new release to a small part of live traffic before expanding it. Operators compare the **canary** group with a stable **control** group using predefined safety measures.

## Why it matters

Real traffic can reveal errors missed in a test environment. A limited exposure reduces the blast radius while the team gathers evidence, provided the group and the metrics represent the relevant risks.

## Everyday analogy

A theater tries a new check-in process at one entrance and compares the queues and errors with another. Trying it only on a quiet weekday does not prove it works at a weekend premiere.

## Follow a booking request

1. Route a small comparable cohort to the new booking release and label outcomes by version.
2. Compare correct confirmations, tail latency, duplicate attempts and resource saturation against the old version.
3. Require enough eligible traffic and monitor long enough for key failure modes, without waiting through severe damage.
4. Stop or expand by predefined gates and verify whether rollback is actually safe.

## Worked example

At 1% of 1,000 requests, the canary sees only about ten. Zero failures among ten is weak evidence for a rare error. Expose a safe representative group, wait for useful traffic, and use business checks with aggregate indicators.

## Design tradeoffs and production signals

Segment by region, device and feature so a quiet canary does not hide a launch problem. Check shared dependencies and schema changes: a small user cohort can still affect common state. Track sample size, error budget and rollback time.

## Practice

Can the global error rate stay green while the canary is failing?

<details>
<summary>Worked answer</summary>

Yes. A small release can be diluted in total traffic. Compare canary and control directly, and inspect customer outcome by release.

</details>

[Primary reading](https://sre.google/workbook/canarying-releases/)
