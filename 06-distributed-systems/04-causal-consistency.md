# Causal Consistency

[Previous lesson](03-eventual-consistency.md) · [Module index](README.md) · [Next lesson](05-read-your-writes.md)

## What it means

**Causal consistency** preserves the order of changes that depend on one another. If someone observes an event and creates a response to it, any observer that sees the response should be able to see the event it depended on. Unrelated concurrent changes need not appear in the same order everywhere.

## Why it matters

Across replicas, the service can look broken if a reply appears before the thing it replies to. Causality can preserve the meaningful order without requiring every operation to fit the same real-time sequence seen by all clients.

## Everyday analogy

A noticeboard should not display “The second show has also moved” before the announcement that the first show moved. Independent notices about the café and parking can be read in either order without confusion. Real systems must track dependencies rather than relying on a clerk to remember them.

## Follow a booking request

1. An event organizer publishes a schedule update and receives a version or dependency token.
2. After seeing that update, another service adds a public explanation that depends on it.
3. A region receiving the explanation first defers it, fetches the prerequisite, or serves only a view that includes both in the right dependency order.
4. Keep independent changes separate so the system need not coordinate everything for every update.

## Worked example

Region B has event version 3 but receives an announcement “doors open one hour after the revised show time,” which depends on version 4. Showing it before version 4 can give readers the wrong time. Track the dependency rather than sorting simply by the author's wall-clock timestamp.

## Design tradeoffs and production signals

Use for workflows with meaningful parent–child or observed-write dependencies. Verify what the actual datastore or service token guarantees, including across sessions and services; a session token is not automatically system-wide causality. Monitor stalled dependencies, delayed visibility, and parentless details.

## Practice

Two staff members independently update the café hours and parking instructions without seeing one another's changes. Must all readers see these two changes in the same order?

<details>
<summary>Worked answer</summary>

Not under causal consistency alone. If neither depends on the other, either order is permitted. You need a stronger total-order design only if the product requires it.

</details>

[Primary reading](https://www.cs.cmu.edu/~dga/papers/cops-sosp2011.pdf)
