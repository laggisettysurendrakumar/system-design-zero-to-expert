# Clean Architecture

[Previous lesson](14-active-passive-architecture.md) · [Module index](README.md) · [Next lesson](16-hexagonal-architecture.md)

**Before you start.** Recognize an HTTP handler and a domain rule.

**Learning objective.** Keep the decision to confirm a hold testable without a running server.

## What it means

**Clean Architecture** separates business policy from delivery and infrastructure details. The usual dependency rule is that source-code dependencies point inward, toward business use cases and rules, rather than making them depend on web frameworks or database drivers.

## Why it matters

The core booking rule should remain testable when the database, HTTP framework or job scheduler changes. The pattern clarifies ownership, but unnecessary layers can make a simple feature harder to read.

## Everyday analogy

A theater's refund policy is a set of rules independent of whether requests arrive by phone or website. The office can change the form without changing the policy. Real code still needs some implementation to validate callers and persist results.

## Follow a booking request

1. Put the decision “can this hold be confirmed?” in a domain or use-case layer independent of HTTP types.
2. Define an interface for loading and saving booking state at a layer that owns the contract.
3. Implement it with a database adapter and connect everything at the application's composition boundary.
4. Test the rule directly and test the adapter under real concurrency and transaction conditions. An in-memory fake will not reveal database isolation problems.

## Worked example

A payment provider changes its response shape. A separate adapter can translate provider fields to a stable authorization result. If raw provider status codes fill the booking core, the dependency direction is broken even if the files sit in folders named “Clean Architecture.”

## Decision walkthrough — Confirm hold

The cinema must reject confirmation after expiry even when the caller comes from a background worker. Put that decision in a use case that accepts the current time, expiry and authorization state. The HTTP endpoint maps the result to a response. A worker maps it to a workflow step. If two endpoints and three workers each implement the check, five copies can drift. Share the rule and enforce the guarded update in storage before promising success.

```mermaid
flowchart TD
  A["Confirm hold"] --> B{"Valid and authorized?"}
  B -->|Yes| C["Attempt atomic confirmation"]
  B -->|No| D["Refresh uncertain payment"]
  D --> E{"Still valid and authorized?"}
  E -->|Yes| C
  E -->|No| F["Decline or reconcile"]
```

**A second domain.** A school accepts assignments until a cutoff. A browser and a mobile app can format errors differently while using the same eligibility rule. An offline submission needs an explicit policy for which timestamp counts.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
def eligible(now,expiry,paid):
    return paid and now<expiry
print([eligible(t,600,True) for t in [599,600,601]],eligible(599,600,False))
```

Expected output

```text
[True, False, False] False
```

Expiry is exclusive. Tests can supply exact boundary times. In Lab 17 locate the command decision and distinguish it from the query used to display the result.

## Design tradeoffs and production signals

Use where policy is significant and interfaces are likely to change. Do not create interfaces solely because files belong to layers. Track cycles, framework imports into business rules, adapter test coverage and whether changes spread across unrelated modules. A folder diagram doesn't guarantee good boundaries.

## Practice

Can a project follow Clean Architecture if the domain calls a repository interface?

<details>
<summary>Worked answer</summary>

Yes, if the interface belongs on the inward side appropriate to that policy and the implementation stays outside. The domain must not import the concrete database driver or depend on its data schema without reason.

</details>

## Interview scenario

Does an independent domain function prevent simultaneous confirmations?

<details>
<summary>Worked answer</summary>

No. It expresses a decision on supplied inputs. Enforce the condition on the authoritative write, check the outcome and handle another writer winning first.

</details>

## What to remember

Keep the rule independent of delivery mechanisms and verify its effect where state changes.

## Further reading and practice

[C# lab — cqrs](../hands-on-labs/csharp/17-cqrs/README.md)

[Primary reading](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
