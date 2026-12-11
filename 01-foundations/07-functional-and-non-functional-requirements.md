# Functional and non-functional requirements

[Previous reading](../01-foundations/06-back-of-the-envelope-estimation.md) · [Module](README.md)

**Design question** · How do we turn “fast and reliable” into a testable agreement?

A functional requirement states what a user can do. A non-functional requirement constrains how well or under what conditions it happens. Ordering a meal is a function. Serving nine out of ten lunches within ten minutes is a quality target. Software also needs rules for retries and partially completed work.

### Write the contract

A signed-in buyer can hold one available seat for five minutes. The response includes the hold identifier and authoritative expiry. A retry with the same operation key and payload returns the same hold without extending it. A changed payload under that key is rejected.

Define a service objective for valid requests in the launch region. For example, at 500 attempts per second over 15 minutes, 99% must yield a correct result within 300 milliseconds at the gateway. Count timeouts as bad. Record sold-out results separately from internal errors. Check that two buyers never own overlapping valid holds for the same seat.

An application timer alone cannot enforce expiry if a worker restarts. Store expiry durably and check it during the atomic claim. Decide what happens if payment completes just after expiry before implementing a callback.

```mermaid
flowchart LR
    A["Buyer intent"] --> B["Hold contract"]
    B --> C["Acceptance tests"]
```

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
