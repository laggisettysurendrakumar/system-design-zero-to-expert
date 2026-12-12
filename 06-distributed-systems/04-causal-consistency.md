# Causal Consistency

[Previous lesson](03-eventual-consistency.md) · [Module index](README.md) · [Next lesson](05-read-your-writes.md)

**Before you start.** Understand a version number and a prerequisite.

**Learning objective.** Recognize when one update depends on another and decide what a replica can safely display.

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

## Decision walkthrough — Receive dependent notice

A cinema revises its screening from 18:00 to 20:00. The organizer sees version 4 and publishes a notice referring to the revised time. A replica still showing version 3 must defer that notice. An unrelated poster correction can proceed. If the schedule arrives after 12 seconds, only dependent content must wait those 12 seconds. If it never arrives, fetch the prerequisite directly or withhold the notice and raise a repair alert.

```mermaid
flowchart TD
  A["Receive dependent notice"] --> B{"Required version visible?"}
  B -->|Yes| C["Publish notice"]
  B -->|No| D["Fetch prerequisite"]
  D --> E{"Dependency satisfied?"}
  E -->|Yes| C
  E -->|No| F["Hold notice for repair"]
```

**A second domain.** A student replies to a teacher’s assignment. Showing the reply before the assignment makes the conversation confusing. Record the parent ID and revision. Independent replies can appear in different orders because neither author saw the other reply.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
pending = {"notice":4,"poster":0}
for version in [3,4]:
    visible = [k for k,v in pending.items() if version>=v]
    print(visible,end=" ")
```

Expected output

```text
['poster'] ['notice', 'poster']
```

The poster has no dependency. The notice needs at least version four on the same history. For dependencies on several records check every required version. Use Lab 10 to identify the point at which a prerequisite becomes visible.

## Design tradeoffs and production signals

Use for workflows with meaningful parent–child or observed-write dependencies. Verify what the actual datastore or service token guarantees, including across sessions and services; a session token is not automatically system-wide causality. Monitor stalled dependencies, delayed visibility, and parentless details.

## Practice

Two staff members independently update the café hours and parking instructions without seeing one another's changes. Must all readers see these two changes in the same order?

<details>
<summary>Worked answer</summary>

Not under causal consistency alone. If neither depends on the other, either order is permitted. You need a stronger total-order design only if the product requires it.

</details>

## Interview scenario

Why not sort everything by publication time?

<details>
<summary>Worked answer</summary>

Clocks can disagree and timestamps alone do not establish what the author observed. Carry explicit dependency information. A total ordering of unrelated posts adds coordination without solving missing content.

</details>

## What to remember

Track what an update depends on. Let independent work proceed while missing prerequisites are repaired.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://www.cs.cmu.edu/~dga/papers/cops-sosp2011.pdf)
