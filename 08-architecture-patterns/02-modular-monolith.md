# Modular Monolith

[Previous lesson](01-monolithic-architecture.md) · [Module index](README.md) · [Next lesson](03-microservices-architecture.md)

## What it means

A **modular monolith** is one deployable application divided into modules with explicit boundaries. A module exposes a small public interface and hides its implementation, even when other modules run in the same process.

## Why it matters

It keeps simple deployment while reducing the chance that one feature reaches into everyone else's code or tables. Clear boundaries also make eventual extraction easier, without making extraction a goal by itself.

## Everyday analogy

A theater has departments in one building, each with a service window and its own records. Staff can speak directly, but they should not silently rewrite another department's register.

## Follow a booking request

1. Make Catalog, Booking, and Payments separate modules, each owning its domain rules.
2. Let Booking call Catalog through a stable interface; it cannot edit Catalog's tables directly.
3. Put seating invariants within Booking's transaction. Deliberately document any coordination that crosses modules.
4. Add dependency checks to prevent direct access to internal code. Treat a common database as an implementation choice, not permission to bypass ownership.

## Worked example

A catalog schema change breaks a query hidden inside the payment module. This shows the module boundary was only a naming convention. Replace the direct query with a catalog-owned interface or view that has an explicit compatibility contract.

## Design tradeoffs and production signals

Choose when teams want local calls or one deployment but need firm business boundaries. Measure boundary violations, testability, and frequency of coordinated changes. Module calls remain in the same failure domain, so memory leaks or pool exhaustion can still affect the whole app.

## Practice

Does a single database make a modular monolith impossible?

<details>
<summary>Worked answer</summary>

No. State ownership can be enforced through module APIs and selective database access. The critical question is whether other modules can bypass the owning module's rules.

</details>

[Primary reading](https://martinfowler.com/bliki/MonolithFirst.html)
