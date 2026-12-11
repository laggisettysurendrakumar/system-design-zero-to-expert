# SLIs

[Previous lesson](05-opentelemetry.md) · [Module index](README.md) · [Next lesson](07-slos.md)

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

## Design tradeoffs and production signals

Write numerator, denominator, window and exclusions where people can see them. Avoid excluding infrastructure errors and missing data simply because they're inconvenient. Track both customer-facing metrics and diagnostic signals. Validate low-volume slices against actual impact.

## Practice

Are all HTTP 200 responses automatically good events?

<details>
<summary>Worked answer</summary>

No. A 200 could carry an error or a misleading result. Validate the semantics and timing, not only the status code.

</details>

[Primary reading](https://sre.google/sre-book/service-level-objectives/)
