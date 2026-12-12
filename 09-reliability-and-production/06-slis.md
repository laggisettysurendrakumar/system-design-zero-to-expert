# SLIs

[Previous lesson](05-opentelemetry.md) · [Module index](README.md) · [Next lesson](07-slos.md)

**Before you start.** Calculate a percentage and identify a deadline.

**Learning objective.** Define which checkout attempts belong in the denominator and what counts as good.

## What it means

A **service level indicator (SLI)** measures one customer-relevant quality of a service, such as which eligible attempts succeed or how many finish within a delay threshold. Define **good events** and the population of **eligible events** precisely.

## Why it matters

A server's health check can be green while paying customers cannot finish checkout. An SLI helps the team evaluate the result the customer actually receives.

## Everyday analogy

A box office measures how many valid customers leave with an answer, not whether the lights are on or the clerk opens the register. Different measures can be useful, but they answer different questions.

## Follow a booking request

1. Define an eligible checkout attempt, separately identifying invalid input and expected seat conflicts.
2. Define good outcomes with explicit semantics, such as a correct terminal response in 800 ms.
3. Collect at a user-facing boundary, not just inside the last service to return.
4. Compare counts to an independent signal and check coverage by region, client version and sale event.

## Worked example

1,000 valid checkouts include 990 correct answers and 970 correct answers within 800 ms. A result SLI is 99%; a combined correct-and-fast SLI is 97%. Avoid switching definitions when one number looks better.

## Decision walkthrough — Classify eligible attempt

For the cinema’s 1,000 eligible attempts, 990 are correct and 970 are both correct and fast. That leaves 20 correct but late and ten incorrect. A fast error cannot improve the combined indicator. If timeouts disappear because only completed requests are logged, success looks better during an outage. Count at the request boundary and reconcile starts with terminal outcomes after allowing the deadline to pass. Document whether a correct sold-out answer meets the promise.

```mermaid
flowchart TD
  A["Classify eligible attempt"] --> B{"Correct and timely?"}
  B -->|Yes| C["Count good"]
  B -->|No| D["Check missing outcome"]
  D --> E{"Verified timely result recovered?"}
  E -->|Yes| C
  E -->|No| F["Count bad under defined policy"]
```

**A second domain.** A courier promises an accurate tracking response within two seconds. A quick response showing the wrong parcel fails. Decide whether a well-formed unknown tracking number is an eligible correct negative result.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
outcomes = [(True,700),(True,800),(True,801),(False,50),(False,None)]
good = sum(ok and ms is not None and ms<=800 for ok,ms in outcomes)
print(good,len(outcomes),100*good/len(outcomes))
```

Expected output

```text
2 5 40.0
```

The fast error and timeout both fail. The exact deadline counts as good. In Lab 23 compare HTTP completion measurements with the additional business assertion needed for correctness.

## Design tradeoffs and production signals

Write numerator, denominator, window and exclusions where people can see them. Avoid excluding infrastructure errors and missing data simply because they're inconvenient. Track both customer-facing metrics and diagnostic signals. Validate low-volume slices against actual impact.

## Practice

Are all HTTP 200 responses automatically good events?

<details>
<summary>Worked answer</summary>

No. A 200 could carry an error or a misleading result. Validate the semantics and timing, not only the status code.

</details>

## Interview scenario

One region has 99 good out of 100, another has 1 out of 10. Is the global result 54.5%?

<details>
<summary>Worked answer</summary>

That is an unweighted regional average. An event-weighted indicator is 100 divided by 110, about 90.91%. Report the struggling region independently too.

</details>

## What to remember

Define eligibility, correctness, deadline and measurement point together. Count missing outcomes deliberately.

## Further reading and practice

[C# lab — k6 load testing](../hands-on-labs/csharp/23-k6-load-testing/README.md)

[Primary reading](https://sre.google/sre-book/service-level-objectives/)
