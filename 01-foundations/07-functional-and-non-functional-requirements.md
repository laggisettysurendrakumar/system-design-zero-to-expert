# Functional and non-functional requirements

[Previous reading](../01-foundations/06-back-of-the-envelope-estimation.md) · [Module](README.md)

**Learning goal** · Turn a product sentence into observable behavior, a measurable target and a rule for handling an ambiguous outcome.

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
stateDiagram-v2
    [*] --> Held
    Held --> Cancelled: Owner cancels before expiry
    Held --> Confirmed: Payment succeeds before expiry
    Held --> Expired: Deadline reached
```

## Turn a vague file-upload request into acceptance tests

“Staff can submit expense receipts quickly” contains several decisions. Ask who may submit, which file types are accepted, how large one receipt may be and when it counts as received. A possible function is to accept a PDF of up to 5 MB and give the employee a receipt ID. A possible quality target is that 95% of valid uploads finish within three seconds on a specified office connection under a stated load.

Run three tests. Submit a small valid PDF and retrieve it by ID. Submit a 6 MB file and verify a comprehensible rejection. Cut the connection after storage succeeds but before the response arrives, then retry. The last test forces a decision about whether the two attempts should represent one expense. Clarify that rule with the expense owner.

**Make a prediction.** Why is “p95 under three seconds” incomplete as written?

<details>
<summary>Compare your reasoning</summary>

Define the start and end events, traffic mix, file sizes, network boundary and handling of failed attempts. A server timer that starts after the body arrives excludes the employee’s upload time.

</details>

## Write a test that two teams interpret the same way

“Let buyers cancel quickly” leaves the hardest details undecided. Ask when a cancellation takes effect, who may request it and which clock decides the deadline. Suppose the product owner permits the owner to cancel a held seat strictly before expiry. Confirmation and cancellation must compete for one state change.

| Starting state | Action | Expected result |
| --- | --- | --- |
| Held, one second remaining | Owner cancels | Release the seat and record cancellation |
| Held, exactly at expiry | Owner cancels | Report expired |
| Already confirmed | Owner cancels a hold | Reject the transition and direct the buyer to the refund policy |
| Already cancelled | Owner repeats cancellation | Return the previous cancellation outcome |

For the quality target, start the clock when the gateway receives the request and stop when the complete response leaves it. Include timeouts. At 100 eligible requests per second for ten minutes, a 99% timely-result target permits 600 late or missing responses out of 60,000. Measure authorization and state correctness independently. A timing allowance never authorizes a wrong cancellation.

If payment confirmation and cancellation arrive together, an atomic check of the stored state must select a winner. Rechecking the screen before clicking cannot enforce that rule.

## Try it yourself

Save the code as `exercise.py` and run `python3 exercise.py` with Python 3 and its standard library. Predict the printed result before running it.

```python
def cancel(state, now, expiry):
    if state != "held":
        return state
    return "cancelled" if now < expiry else "expired"

assert cancel("held", 299, 300) == "cancelled"
assert cancel("held", 300, 300) == "expired"
assert cancel("confirmed", 299, 300) == "confirmed"
print(cancel("cancelled", 301, 300))
```

<details>
<summary>Expected result and experiment</summary>

```text
cancelled
```

Change the strict comparison to include the boundary and watch the expiry test fail. This function checks policy for an already authorized owner. A database transaction must enforce the rule against concurrent writers.

</details>

**Connect it to the [implementation lab](../hands-on-labs/csharp/01-rest-api/README.md).** Locate the five-minute hold lifetime and its expiry check. Write a boundary test for an instant just before expiry and one exactly at expiry.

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

## Design review

**Which requirement is missing from “allow cancellation within five minutes”?**

<details>
<summary>Worked answer</summary>

Define when the interval starts, which clock is authoritative, whether the boundary is inclusive and whether a confirmed ticket can be cancelled under the same rule.

</details>

**What if the database commits but the client sees a timeout?**

<details>
<summary>Worked answer</summary>

Record a durable result keyed to the operation. A retry should retrieve the prior outcome. Count the original timeout against the latency objective even if recovery succeeds.

</details>

[Continue to Capacity planning](08-capacity-planning.md)

[Further reading · Service level objectives](https://sre.google/sre-book/service-level-objectives/)
