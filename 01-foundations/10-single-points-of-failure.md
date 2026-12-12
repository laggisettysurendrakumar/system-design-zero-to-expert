# Single points of failure

[Previous reading](../01-foundations/09-availability-calculations.md) · [Module](README.md)

**Learning goal** · Find a hidden shared dependency, distinguish optional work from essential work and design a recovery rehearsal.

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
flowchart TD
    G[Gateway] --> A[Worker A]
    G --> B[Worker B]
    A --> D[Seat database]
    B --> D
    A -.-> S[Optional suggestions]
    B -.-> S
```

## Find the dependency hidden behind the spare

A pharmacy has two checkout terminals, two card readers and one network switch. Both terminal health screens are green. When the switch loses power, neither terminal can authorize a card. Draw each path from a customer action to a completed sale, including cables, DNS, identity and payment authorization. Mark the first shared dependency on both paths.

Now consider two failures separately. If an optional loyalty lookup fails, the shop might complete a sale and add points later. If mandatory payment authorization fails, releasing goods may violate the business rule. Engineering can offer alternatives only after the business defines which delayed actions it accepts.

**Make a prediction.** Would adding another switch guarantee checkout survives maintenance?

<details>
<summary>Compare your reasoning</summary>

Only if each necessary path can actually use the spare, its power and uplink survive independently, and clients fail over within the required time. Test a purchase during an isolated failover rehearsal and time it from the customer’s side.

</details>

## Trace two independent-looking paths

The cinema operates two application workers. Either can process a reservation. Both need a gateway and the same seat database. Both also call a recommendation service. Product agrees that suggestions may disappear while booking stays available.

| Failure | Before isolating recommendations | After isolation |
| --- | --- | --- |
| Worker A stops | B can serve if it has capacity | Same capacity requirement |
| Recommendations stall | Both workers can run out of waiting slots | A short independent deadline lets checkout proceed |
| Seat database fails | Ownership cannot be recorded | Confirmation still needs a working authority |

List the smallest sets of failures that block a booking. Losing the gateway alone or the database alone suffices. With independent, adequately sized workers, losing both A and B also stops booking. The latter requires two failures. A shared power supply could turn that pair back into one failure.

**Rehearse in a disposable environment.** Begin with a known synthetic booking. Delay only the optional dependency. Check that a second booking succeeds within its deadline, that the UI omits suggestions, and that the fallback count rises. Restore the dependency and verify normal behavior returns. Run a separate database-unavailable test and check that no false confirmation is sent.

## Try it yourself

Save the code as `exercise.py` and run `python3 exercise.py` with Python 3 and its standard library. Predict the printed result before running it.

```python
paths = [{"gateway", "A", "database"}, {"gateway", "B", "database"}]
shared = set.intersection(*paths)
assert shared == {"gateway", "database"}
assert any("A" not in path for path in paths)
print(sorted(shared))
```

<details>
<summary>Expected result and experiment</summary>

```text
['database', 'gateway']
```

Add a shared identity provider to both sets and inspect the result. A set intersection finds mandatory components common to every listed path. It cannot discover omitted dependencies or prove the spare has enough capacity.

</details>

**Connect it to the [implementation lab](../hands-on-labs/csharp/20-docker-microservices/README.md).** Trace the dependencies between containers and check which caller behavior changes when a downstream service recovers.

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

## Design review

**Can a cached configuration hide a single point of failure?**

<details>
<summary>Worked answer</summary>

Running workers may keep serving while every new worker fails to start. Include a cold restart and a credential refresh in the recovery rehearsal.

</details>

**How should we prove failover worked?**

<details>
<summary>Worked answer</summary>

Observe a completed user action, measure the interruption from the user boundary and reconcile the durable state. A new leader’s health indicator alone cannot establish that acknowledged writes survived.

</details>

[Continue to Stateful and stateless systems](11-stateful-and-stateless-systems.md)

[Further reading · Addressing cascading failures](https://sre.google/sre-book/addressing-cascading-failures/)
