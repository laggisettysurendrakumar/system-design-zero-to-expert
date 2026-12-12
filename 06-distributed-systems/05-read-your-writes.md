# Read-Your-Writes Consistency

[Previous lesson](04-causal-consistency.md) · [Module index](README.md) · [Next lesson](06-quorum.md)

**Before you start.** Know why a standby might return an older value.

**Learning objective.** Trace a session’s minimum acceptable version through caches and replicas.

## What it means

**Read-your-writes** means that after you successfully change something, your later reads in the covered session see that change or a valid later version. It need not mean every other customer immediately sees it.

## Why it matters

A buyer who has just reserved a seat expects their booking to appear. Routing every request to a nearby follower can make their own update disappear temporarily, even if the system will eventually converge.

## Everyday analogy

A cashier who wrote your reservation should look at a ledger that already contains it before answering you. The next customer at another branch may still see an older summary. Online, a browser might use a different backend on its next request, so the minimum acceptable version needs to travel with the session.

## Follow a booking request

1. The booking writer commits version 18 and returns a token describing the version its session must observe.
2. The app's next account read includes that expectation.
3. The API uses a sufficiently current replica, waits within a bound, or goes to the writer. It does not overwrite its session notion of progress with an older token.
4. Clarify whether switching devices starts a separate session and whether account-level behavior must be stronger.

## Worked example

A mobile app receives confirmation at version 18, then reads from a region at 17. Sending an invalidation to the app cache and reloading from that same stale region may still show 17. The request needs a version-floor check or an authoritative route.

## Decision walkthrough — Open My Tickets

A buyer confirms booking version 18. The mobile app saves a token scoped to that booking and sends it with the next request. The nearest replica has 17. If it takes 30 ms to catch up and 15 ms to execute the query, a 40 ms remaining budget is insufficient. Route immediately to a sufficiently current writer if it fits. Otherwise preserve the confirmation and show a pending refresh instead of suggesting another purchase.

```mermaid
flowchart TD
  A["Open My Tickets"] --> B{"Replica meets session floor?"}
  B -->|Yes| C["Return eligible version"]
  B -->|No| D["Try authoritative route"]
  D --> E{"Required history visible?"}
  E -->|Yes| C
  E -->|No| F["Show saved confirmation and retry"]
```

**A second domain.** A writer saves an article and opens its preview on another device. A token stored only in the first browser cannot follow the writer. Carry the required revision through account state or fetch the authoritative draft for the preview.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
floor = 18
for copies in [[17,18],[19,18],[16,17]]:
    print(next((v for v in copies if v>=floor),"pending"),end=" ")
```

Expected output

```text
18 19 pending
```

A later version also satisfies this session’s own write. To prevent slipping back after seeing 19, raise the floor on successful reads too. Lab 10 provides a marker to test visibility with two database connections.

## Design tradeoffs and production signals

This pattern can avoid making all public reads globally strong. Its cost is occasional longer reads or cross-region hops. Track read-after-write misses, wait time, version-token routing failures, and transitions across login or devices. If the system cannot satisfy the token, report unavailable or pending under the product contract, not an older version as current.

## Practice

Does read-your-writes let you promise another user will immediately see your update?

<details>
<summary>Worked answer</summary>

No, the promise normally covers the writing session. Other readers need their own stated freshness or visibility guarantee.

</details>

## Interview scenario

Will pinning a user to one replica guarantee read-your-writes?

<details>
<summary>Worked answer</summary>

Only if the replica has applied the write and remains sufficiently current. After failover, verify the token against the replacement history or use a safe fallback. A routing preference alone cannot establish progress.

</details>

## What to remember

Carry a scoped minimum version through every read layer and define behavior when no copy qualifies.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/cosmos-db/consistency-levels)
