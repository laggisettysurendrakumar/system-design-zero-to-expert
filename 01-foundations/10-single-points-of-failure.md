# Single points of failure

[Previous reading](../01-foundations/09-availability-calculations.md) · [Module](README.md)

## What it means

A **dependency** is something an operation needs in order to finish. A **single point of failure** is one component or shared dependency whose failure alone can stop that operation. The component can be hardware, software or configuration. Always name the user action you are evaluating, because the same dependency can be optional for one action and mandatory for another.

## Why it matters

Buying a second copy of a service helps only when the surviving copy can complete the user’s action. Tracing shared dependencies reveals where one failure could disable both paths. That lets you decide where a real independent backup is worth its cost, where a feature can degrade gracefully and which recovery paths to test.

## Apply the concept

**Which single failure can stop every booking?**

A shop may have two registers connected to one payment terminal. Software has less visible shared dependencies such as credentials, routing configuration and storage.

### Trace the dependency graph

Walk from browser to name lookup, gateway, application, database and payment provider. Mark mandatory steps. Then trace startup and recovery. Existing workers may keep running while new workers cannot retrieve configuration. That becomes an outage during a rollout.

For each dependency ask what detects failure, who redirects work, how long recovery takes and whether the replacement has current state. A standby database can protect against machine loss but replicate a mistaken deletion. Restore a separate backup into an isolated environment and compare record counts and recent bookings.

Try removing recommendations from the critical path. Give the optional call a short deadline and an independent concurrency limit. If it fails, return checkout without suggestions. Simulate a slow response locally, since a fast error alone will miss worker exhaustion.

```mermaid
flowchart LR
    A["Two application replicas"] --> B["One connection endpoint"]
    B --> C["Primary database"]
```

## Find the dependency hidden behind the spare

A pharmacy has two checkout terminals, two card readers and one network switch. Both terminal health screens are green. When the switch loses power, neither terminal can authorize a card. Draw each path from a customer action to a completed sale, including cables, DNS, identity and payment authorization. Mark the first shared dependency on both paths.

Now consider two failures separately. If an optional loyalty lookup fails, the shop might complete a sale and add points later. If mandatory payment authorization fails, releasing goods may violate the business rule. Engineering can offer alternatives only after the business defines which delayed actions it accepts.

**Make a prediction.** Would adding another switch guarantee checkout survives maintenance?

<details>
<summary>Compare your reasoning</summary>

Only if each necessary path can actually use the spare, its power and uplink survive independently, and clients fail over within the required time. Test a purchase during an isolated failover rehearsal and time it from the customer’s side.

</details>

## Check your reasoning

Draw a deployment with two zones that still fails after a single configuration change. Describe the smallest useful test.

<details>
<summary>Worked solution</summary>

Both zones read one routing rule. In a disposable copy, direct a canary to an unavailable target. Verify the health signal, stop promotion and time the return to the last working rule.

</details>

## Interview follow-up

Why can automatic failover increase risk?

<details>
<summary>Compare your answer</summary>

A false failure signal may produce two writers. Require a mechanism that prevents the old writer from accepting updates before transferring ownership.

</details>

[Further reading · Addressing cascading failures](https://sre.google/sre-book/addressing-cascading-failures/)
