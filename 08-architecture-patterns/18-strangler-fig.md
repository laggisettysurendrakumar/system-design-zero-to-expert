# Strangler Fig Pattern

[Previous lesson](17-domain-driven-design.md) · [Module index](README.md) · [Next lesson](19-backend-for-frontend.md)

**Before you start.** Recognize routing at a reverse proxy.

**Learning objective.** Move a single capability from a legacy system while retaining a recovery path.

## What it means

The **Strangler Fig pattern** replaces a legacy system gradually by routing selected capabilities to a new implementation while the remaining capabilities continue to use the old one. A routing layer or compatibility facade keeps the transition manageable.

## Why it matters

Changing everything at once makes faults hard to isolate and rollback difficult. Incremental migration reduces exposure, but both implementations must not claim conflicting authority over the same data.

## Everyday analogy

A theater renovates one wing at a time and directs visitors with signs. Staff can keep the rest open. If two ticket desks both believe they're the only official seller during a move, signs alone won't protect inventory.

## Follow a booking request

1. Put a controlled routing boundary in front of legacy booking routes.
2. Move a low-risk read, such as show listings, and compare outputs before exposing it broadly.
3. For a write migration, define which implementation owns each record, how to catch up data, and how to fence the old writer at cutover.
4. Watch errors and outcomes, retain a real rollback route where safe, and remove the legacy path only after dependencies are gone.

## Worked example

Five percent of listing traffic can go to the new service for comparison. Doing the same for seat writes without dividing authority can double-sell. Route by an ownership key such as event when migrating a writable domain; never mirror real payment effects just to measure the new path.

## Decision walkthrough — Migrate public search

The cinema moves public show search first. Mirror a sample of safe reads and compare event IDs, language and ordering. If 15 of 5,000 comparable responses differ, the mismatch rate is 0.3%. Investigate whether the differences reflect freshness or missing shows before shifting users. Keep seat claims on one authority. Before moving writes, synchronize history, freeze the old writer and verify the new route. A route reversal alone cannot undo new writes.

```mermaid
flowchart TD
  A["Migrate public search"] --> B{"New results verified?"}
  B -->|Yes| C["Route selected reads to new service"]
  B -->|No| D["Compare shadow results"]
  D --> E{"Differences resolved?"}
  E -->|Yes| C
  E -->|No| F["Keep legacy route"]
```

**A second domain.** A library replaces catalog search before loans. The old and new indexes can answer the same read for comparison. Sending a checkout command to both could create two loan records, so cut over that operation separately.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
legacy = {"A","B","C"}
new = {"B","C","D"}
print(sorted(legacy-new), sorted(new-legacy),len(legacy)==len(new))
```

Expected output

```text
['A'] ['D'] True
```

Equal counts hide one missing and one extra result. Lab 04 illustrates route selection. Decide how to compare a response without exposing both results to the customer.

## Design tradeoffs and production signals

Pick slices with clear ownership and rollback. Routing makes coexistence possible, not correctness automatic. Plan state migration, schema compatibility and observability across both systems. Track migrated paths, mismatch rates, lingering consumers and reversal feasibility.

## Practice

A new booking service writes a schema the old one cannot read. After switching writes, can you promise instant rollback by changing a routing rule?

<details>
<summary>Worked answer</summary>

No. A real rollback requires compatible state or a tested recovery strategy. Verify reversibility before switching production ownership.

</details>

## Interview scenario

When is it safe to retire the old endpoint?

<details>
<summary>Worked answer</summary>

Verify traffic including periodic jobs, remove hidden callers, preserve required history and rehearse recovery without that endpoint. Define an owner and date for deleting temporary routing rules.

</details>

## What to remember

Migrate by capability, compare behavior and give each write exactly one owner during the transition.

## Further reading and practice

[C# lab — reverse proxy](../hands-on-labs/csharp/04-reverse-proxy/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/strangler-fig)
