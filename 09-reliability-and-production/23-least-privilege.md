# Least Privilege

[Previous lesson](22-secrets-management.md) · [Module index](README.md) · [Next lesson](24-zero-trust-fundamentals.md)

**Before you start.** Know that services can run under different identities.

**Learning objective.** Translate a service’s responsibilities into a minimal permission set.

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

## Decision walkthrough — Review requested action

A cinema catalog process reads public titles. A booking process writes reservations. A receipt worker reads confirmed receipt jobs and creates files in its assigned area. Giving all three a common role containing four operations yields twelve potential service-operation pairs. If their actual workloads need one, one and two operations, eight grants are unnecessary. Remove broad grants in stages and test both the allowed tasks and expected refusals. If a legitimate job fails, restore only its missing scope after review.

```mermaid
flowchart TD
  A["Review requested action"] --> B{"Required within assigned scope?"}
  B -->|Yes| C["Allow scoped operation"]
  B -->|No| D["Check documented exception"]
  D --> E{"Approved limited exception?"}
  E -->|Yes| C
  E -->|No| F["Deny and log safe category"]
```

**A second domain.** A university librarian needs loan records while an instructor needs course rosters. Shared employment alone does not justify access to both datasets. Revisit permissions when staff roles change.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
needs = {"catalog":{"titles"},"booking":{"reserve"},"receipt":{"jobs","store"}}
all_ops = set().union(*needs.values())
print(len(needs)*len(all_ops),sum(map(len,needs.values())))
```

Expected output

```text
12 4
```

The count measures permission pairs, not the severity of each grant. In Lab 20 list what the catalog and booking processes need independently before assigning infrastructure permissions.

## Design tradeoffs and production signals

Avoid sharing identities across unrelated roles. Be precise about inheritance and implicit rights, and keep a safe break-glass path without making it the default. Monitor unused grants, elevation, denied actions and policy drift. Reducing privilege should not silently remove recovery access without testing.

## Practice

The service only reads a cache in production. Should it keep delete-all rights to make testing easier?

<details>
<summary>Worked answer</summary>

No. Give the production identity only the needed operations, and use separate authorized test tooling and environments for destructive checks.

</details>

## Interview scenario

An emergency operator needs extra access for one recovery. How should it end?

<details>
<summary>Worked answer</summary>

Use a time-limited approved scope, record actions and verify the access expires when recovery ends. Avoid leaving the exceptional role attached to routine workers.

</details>

## What to remember

Grant the operation on the required resource for the necessary duration and test what should be refused.

## Further reading and practice

[C# lab — docker microservices](../hands-on-labs/csharp/20-docker-microservices/README.md)

[Primary reading](https://csrc.nist.gov/glossary/term/least_privilege)
