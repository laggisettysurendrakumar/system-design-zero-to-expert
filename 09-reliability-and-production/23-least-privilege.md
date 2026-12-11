# Least Privilege

[Previous lesson](22-secrets-management.md) · [Module index](README.md) · [Next lesson](24-zero-trust-fundamentals.md)

## What it means

**Least privilege** means giving an identity only the permissions it needs for its role, limited by resources, actions and time where possible. It applies to people, applications, automation and recovery tooling.

## Why it matters

A receipt worker that can modify seat inventory has unnecessary power. A mistake or stolen credential can do more damage when the available permissions are broader than the intended job.

## Everyday analogy

A theater's cleaning crew may open the auditorium, but it does not need the payment safe. Staff can use a separately approved emergency key when a rare situation calls for it.

## Follow a booking request

1. List the exact resources and operations each service needs.
2. Give the receipt worker read access to confirmed booking facts and narrow write access to receipt storage, not reservation updates.
3. Use distinct identities for deployment, runtime and emergency recovery.
4. Test allowed and denied cases, review access regularly, and make emergency elevation time-limited and auditable.

## Worked example

A CI job can manage every database because a convenient administrator credential was used once. Narrow it to the specific deployment operations and environments. A separate approved migration identity can hold the schema rights without granting them to ordinary app instances.

## Design tradeoffs and production signals

Avoid sharing identities across unrelated roles. Be precise about inheritance and implicit rights, and keep a safe break-glass path without making it the default. Monitor unused grants, elevation, denied actions and policy drift. Reducing privilege should not silently remove recovery access without testing.

## Practice

The service only reads a cache in production. Should it keep delete-all rights to make testing easier?

<details>
<summary>Worked answer</summary>

No. Give the production identity only the needed operations, and use separate authorized test tooling and environments for destructive checks.

</details>

[Primary reading](https://csrc.nist.gov/glossary/term/least_privilege)
