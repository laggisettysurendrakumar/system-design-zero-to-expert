# Single points of failure

[Previous reading](../01-foundations/09-availability-calculations.md) · [Module](README.md)

**Design question** · Which single failure can stop every booking?

A single point of failure is a dependency whose loss defeats the required operation. A shop may have two registers connected to one payment terminal. Software has less visible shared dependencies such as credentials, routing configuration and storage.

### Trace the dependency graph

Walk from browser to name lookup, gateway, application, database and payment provider. Mark mandatory steps. Then trace startup and recovery. Existing workers may keep running while new workers cannot retrieve configuration. That becomes an outage during a rollout.

For each dependency ask what detects failure, who redirects work, how long recovery takes and whether the replacement has current state. A standby database can protect against machine loss but replicate a mistaken deletion. Restore a separate backup into an isolated environment and compare record counts and recent bookings.

Try removing recommendations from the critical path. Give the optional call a short deadline and an independent concurrency limit. If it fails, return checkout without suggestions. Simulate a slow response locally, since a fast error alone will miss worker exhaustion.

```mermaid
flowchart LR
    A["Two application replicas"] --> B["One connection endpoint"]
    B --> C["Primary database"]
```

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
