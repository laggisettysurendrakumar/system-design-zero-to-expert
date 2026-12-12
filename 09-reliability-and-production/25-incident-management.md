# Incident Management

[Previous lesson](24-zero-trust-fundamentals.md) · [Module index](README.md) · [Next lesson](26-chaos-engineering.md)

**Before you start.** Read a timeline and identify an affected customer action.

**Learning objective.** Organize mitigation, communication and reconciliation during an incident.

## What it means

**Incident management** is the coordinated response to a service failure: identify impact, assign ownership, mitigate harm, keep stakeholders informed, and learn afterward. A **postmortem** records what happened and what will change.

## Why it matters

Production failures involve several people and incomplete information. Clear roles prevent repeated interventions and help the team focus on restoring users rather than arguing about the first theory.

## Everyday analogy

When a theater loses power, one person leads restoration, another looks after the audience, and someone records decisions. Not everyone should independently switch the same equipment.

## Follow a booking request

1. Declare an incident appropriate to checkout impact and name a response lead and communications owner.
2. Record a timeline, the affected scope and the strongest observations. Avoid declaring a root cause before evidence supports it.
3. Mitigate with a verified safe action such as isolating reports or rolling back a compatible release. Check real booking outcomes.
4. Reconcile uncertain transactions and hold a blameless review with concrete follow-up owners and dates.

## Worked example

Checkout failures rise immediately after release. Rolling back fixed the errors, but it does not prove the code was the only cause. Preserve traces and rollout details to investigate a mixed-version migration or resource contention. Keep the immediate mitigation and later conclusions separate.

## Decision walkthrough — Assess checkout incident

At minute zero the cinema observes 30 failed confirmations per minute. At minute four the incident lead freezes deployments. A responder disables a recent change at minute seven. The error rate returns to baseline at minute nine. Roughly 270 attempts may be affected under constant demand. These are attempts, not necessarily distinct buyers. A second responder reconciles booking IDs against payment status. Publish confirmed impact and the next update time while investigation continues. Keep a timeline of changes and observed effects.

```mermaid
flowchart TD
  A["Assess checkout incident"] --> B{"Customer outcomes restored?"}
  B -->|Yes| C["Reconcile affected attempts"]
  B -->|No| D["Apply reversible mitigation"]
  D --> E{"Outcome checks recover?"}
  E -->|Yes| C
  E -->|No| F["Escalate and limit further harm"]
```

**A second domain.** A school’s enrollment page fails while applications remain saved. Restoring the page and checking whether submissions were lost are separate tasks. Communicate both and avoid asking everyone to resubmit until records have been reconciled.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
attempts = ["A","A","B","C","C"]
confirmed = {"B","C"}
print(len(attempts),len(set(attempts)),sorted(set(attempts)-confirmed))
```

Expected output

```text
5 3 ['A']
```

Five failed responses represent three operation IDs. A still needs review. Lab 19 helps reconstruct request timing. Join traces to a durable operation record before deciding which buyers need follow-up.

## Design tradeoffs and production signals

Prepare playbooks, comms cadence and emergency access before incidents. Track detection time, restoration, customer impact and follow-through. Avoid keeping the incident open solely to find one universal root cause; do not close it while real customer effects are unresolved without ownership.

## Practice

The database is healthy again but some customers still do not know whether their bookings succeeded. Is work finished?

<details>
<summary>Worked answer</summary>

No. Restore service and reconcile uncertain customer outcomes. Record what remains, who owns it, and how customers will receive a verified answer.

</details>

## Interview scenario

The dashboard improves immediately after rollback. Can the incident close?

<details>
<summary>Worked answer</summary>

Verify sustained customer recovery, unresolved financial outcomes, delayed queues and fallback health. Assign remaining actions to owners and preserve the evidence for review.

</details>

## What to remember

Separate mitigation from explanation and recovery from reconciliation. Communicate what is known and what remains uncertain.

## Further reading and practice

[C# lab — opentelemetry tracing](../hands-on-labs/csharp/19-opentelemetry-tracing/README.md)

[Primary reading](https://sre.google/sre-book/managing-incidents/)
