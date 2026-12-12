# Modular Monolith

[Previous lesson](01-monolithic-architecture.md) · [Module index](README.md) · [Next lesson](03-microservices-architecture.md)

**Before you start.** Recognize a public interface and an implementation detail.

**Learning objective.** Protect module ownership inside a single application.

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

## Decision walkthrough — Request seat change

The cinema’s Booking module exposes ReserveSeat. Catalog can request a public availability summary but cannot update Booking tables directly. Payments returns an authorization identity rather than editing inventory. These boundaries let the team enforce one expiry rule. When a payment arrives late, route it through Booking’s confirmation operation and return a recovery decision. If each of three modules can edit every other module’s tables, six directed bypasses are possible. Prohibit those dependencies in tests.

```mermaid
flowchart TD
  A["Request seat change"] --> B{"Through owning module?"}
  B -->|Yes| C["Run booking rules"]
  B -->|No| D["Review direct table access"]
  D --> E{"Can use public operation?"}
  E -->|Yes| C
  E -->|No| F["Reject dependency and design contract"]
```

**A second domain.** A school’s Admissions module owns enrollment. Billing asks for enrollment status through an interface. Updating tuition rules should not require understanding how waitlists are stored.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
allowed = {("Checkout","Booking"),("Checkout","Payments")}
actual = allowed.union({("Catalog","BookingTable")})
print(sorted(actual-allowed))
```

Expected output

```text
[('Catalog', 'BookingTable')]
```

This small dependency test flags a forbidden shortcut. In a real build inspect references and database access too. Lab 17 separates commands and queries, a useful boundary within one deployment.

## Design tradeoffs and production signals

Choose when teams want local calls or one deployment but need firm business boundaries. Measure boundary violations, testability, and frequency of coordinated changes. Module calls remain in the same failure domain, so memory leaks or pool exhaustion can still affect the whole app.

## Practice

Does a single database make a modular monolith impossible?

<details>
<summary>Worked answer</summary>

No. State ownership can be enforced through module APIs and selective database access. The critical question is whether other modules can bypass the owning module's rules.

</details>

## Interview scenario

Can modules share one database server?

<details>
<summary>Worked answer</summary>

Yes. Assign schema ownership and explicit access rules. A shared server reduces operational work but still creates shared capacity and recovery concerns. Test migrations against dependent modules.

</details>

## What to remember

A module boundary matters when it controls who can change the data.

## Further reading and practice

[C# lab — cqrs](../hands-on-labs/csharp/17-cqrs/README.md)

[Primary reading](https://martinfowler.com/bliki/MonolithFirst.html)
