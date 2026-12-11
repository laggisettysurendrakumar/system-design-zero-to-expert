# Incident Management

[Previous lesson](24-zero-trust-fundamentals.md) · [Module index](README.md) · [Next lesson](26-chaos-engineering.md)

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

## Design tradeoffs and production signals

Prepare playbooks, comms cadence and emergency access before incidents. Track detection time, restoration, customer impact and follow-through. Avoid keeping the incident open solely to find one universal root cause; do not close it while real customer effects are unresolved without ownership.

## Practice

The database is healthy again but some customers still do not know whether their bookings succeeded. Is work finished?

<details>
<summary>Worked answer</summary>

No. Restore service and reconcile uncertain customer outcomes. Record what remains, who owns it, and how customers will receive a verified answer.

</details>

[Primary reading](https://sre.google/sre-book/managing-incidents/)
