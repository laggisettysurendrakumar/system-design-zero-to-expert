# Functional and non-functional requirements

[Previous reading](../01-foundations/06-back-of-the-envelope-estimation.md) · [Module](README.md)

## What it means

A **requirement** is a statement of what a system must deliver or respect. A **functional requirement** defines what action is possible, who can take it and what result follows. A **non-functional requirement** describes a quality or constraint on that behavior, such as response time under load, how much data loss is acceptable or how long records must be kept.

## Why it matters

Two systems can offer the same feature and give users very different experiences. Engineers need the behavior to decide what to build and the quality targets to decide how to test and operate it. Define the conditions and the pass criterion early enough that the team and the user can agree on what counts as success.

## Apply the concept

**How do we turn “fast and reliable” into a testable agreement?**

Ordering a meal is a function. Serving nine out of ten lunches within ten minutes is a quality target. Software also needs rules for retries and partially completed work.

### Write the contract

A signed-in buyer can hold one available seat for five minutes. The response includes the hold identifier and authoritative expiry. A retry with the same operation key and payload returns the same hold without extending it. A changed payload under that key is rejected.

Define a service objective for valid requests in the launch region. For example, at 500 attempts per second over 15 minutes, 99% must yield a correct result within 300 milliseconds at the gateway. Count timeouts as bad. Record sold-out results separately from internal errors. Check that two buyers never own overlapping valid holds for the same seat.

An application timer alone cannot enforce expiry if a worker restarts. Store expiry durably and check it during the atomic claim. Decide what happens if payment completes just after expiry before implementing a callback.

```mermaid
flowchart LR
    A["Buyer intent"] --> B["Hold contract"]
    B --> C["Acceptance tests"]
```

## Turn a vague file-upload request into acceptance tests

“Staff can submit expense receipts quickly” contains several decisions. Ask who may submit, which file types are accepted, how large one receipt may be and when it counts as received. A possible function is to accept a PDF of up to 5 MB and give the employee a receipt ID. A possible quality target is that 95% of valid uploads finish within three seconds on a specified office connection under a stated load.

Run three tests. Submit a small valid PDF and retrieve it by ID. Submit a 6 MB file and verify a comprehensible rejection. Cut the connection after storage succeeds but before the response arrives, then retry. The last test forces a decision about whether the two attempts should represent one expense. Clarify that rule with the expense owner.

**Make a prediction.** Why is “p95 under three seconds” incomplete as written?

<details>
<summary>Compare your reasoning</summary>

Define the start and end events, traffic mix, file sizes, network boundary and handling of failed attempts. A server timer that starts after the body arrives excludes the employee’s upload time.

</details>

## Check your reasoning

Write tests for the five-minute boundary, two simultaneous buyers and a lost response.

<details>
<summary>Worked solution</summary>

At the exact expiry instant treat the previous hold as expired under a half-open interval. Race two claims and assert one winner. Drop the winner’s response, retry the same operation and compare identifiers and expiration.

</details>

## Interview follow-up

Which requirement can we relax under load?

<details>
<summary>Compare your answer</summary>

Defer recommendations or reduce image quality. Preserving unique ownership protects a business invariant. Agree with product owners on what a degraded success looks like.

</details>

[Further reading · Service level objectives](https://sre.google/sre-book/service-level-objectives/)
