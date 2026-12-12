# Canary Deployments

[Previous lesson](17-blue-green-deployments.md) · [Module index](README.md) · [Next lesson](19-rollbacks.md)

**Before you start.** Calculate failure rates for two populations.

**Learning objective.** Judge whether a small release sample can expose the failure you care about.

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

## Decision walkthrough — Review release cohort

A cinema sends 1% of 1,000 checkouts to a new version. That is roughly ten observations. If each independent checkout has a 1% failure probability, the chance of seeing zero failures in ten is about 90.4%. With 300 comparable observations it falls to about 4.9%. Decide how much evidence is needed before expanding. Compare the same payment routes and show types. Pause immediately for a confirmed duplicate booking, even when the sample is small.

```mermaid
flowchart TD
  A["Review release cohort"] --> B{"Enough evidence and no regression?"}
  B -->|Yes| C["Expand gradually"]
  B -->|No| D["Collect comparable outcomes"]
  D --> E{"Guardrails pass with adequate sample?"}
  E -->|Yes| C
  E -->|No| F["Pause or withdraw release"]
```

**A second domain.** A courier rolls out a new route planner to one depot. Rural and urban stops differ, so compare against similar routes rather than every other depot combined. Include late deliveries that are still pending.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for n in [10,100,300]:
    print(round(100*0.99**n,1),end=" ")
```

Expected output

```text
90.4 36.6 4.9
```

The calculation assumes independent attempts and a fixed underlying rate. Correlated traffic weakens that interpretation. Lab 23 provides a controlled workload. Add release labels before comparing outcomes.

## Design tradeoffs and production signals

Segment by region, device and feature so a quiet canary does not hide a launch problem. Check shared dependencies and schema changes: a small user cohort can still affect common state. Track sample size, error budget and rollback time.

## Practice

Can the global error rate stay green while the canary is failing?

<details>
<summary>Worked answer</summary>

Yes. A small release can be diluted in total traffic. Compare canary and control directly, and inspect customer outcome by release.

</details>

## Interview scenario

A canary is faster but accepts fewer purchases. Should it expand?

<details>
<summary>Worked answer</summary>

Check whether fast refusals are lowering latency. Compare correct completions, seat conflicts and customer populations. Hold expansion until the success difference is explained.

</details>

## What to remember

Choose guardrails before starting and distinguish a small exposure from adequate evidence.

## Further reading and practice

[C# lab — k6 load testing](../hands-on-labs/csharp/23-k6-load-testing/README.md)

[Primary reading](https://sre.google/workbook/canarying-releases/)
