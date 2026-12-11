# Clean Architecture

[Previous lesson](14-active-passive-architecture.md) · [Module index](README.md) · [Next lesson](16-hexagonal-architecture.md)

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

## Design tradeoffs and production signals

Use where policy is significant and interfaces are likely to change. Do not create interfaces solely because files belong to layers. Track cycles, framework imports into business rules, adapter test coverage and whether changes spread across unrelated modules. A folder diagram doesn't guarantee good boundaries.

## Practice

Can a project follow Clean Architecture if the domain calls a repository interface?

<details>
<summary>Worked answer</summary>

Yes, if the interface belongs on the inward side appropriate to that policy and the implementation stays outside. The domain must not import the concrete database driver or depend on its data schema without reason.

</details>

[Primary reading](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
