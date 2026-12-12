# Optimistic vs Pessimistic Concurrency

[Previous lesson](19-read-anomalies.md) · [Module index](README.md) · [Next lesson](21-object-and-blob-storage.md)

**Before you start.** Understand a version field and a conditional update.

**Learning objective.** Choose between detecting a conflict and waiting for a lock.

## What it means

**Optimistic concurrency** proceeds without holding a long-lived lock and checks at write time whether relevant data changed. A common check compares a **version**, a value updated on each successful change. **Pessimistic concurrency** acquires a lock before making a decision that depends on the protected data, so competing writers must wait or fail according to policy.

## Why it matters

Users may edit or reserve the same record. Optimistic checks avoid waiting when collisions are rare. Locks can make conflicts easier to coordinate when they are common, but long locks can hold up the entire checkout lane.

## Everyday analogy

Two people updating a shared form can compare revision numbers at save time, or one can check the form out before editing. Databases may still use short locks internally for an optimistic conditional write; “optimistic” does not mean the engine has no locks.

## Follow a booking request

1. For optimistic edits, read A12 at version 7 and send an update with conditions for version 7 and the expected seat state. Update the data and version in the same statement.
2. If zero rows change, reload, decide whether the operation is still valid, and show a conflict or retry safely.
3. For a lock-based transaction, select the needed rows for update, decide, write, and commit promptly. Lock multiple rows in a consistent order when possible.
4. Do not hold the lock while waiting on a user or calling an external payment provider. Record a time-bounded hold and release the database lock.

## Worked example

Two customers read booking version 7. A moves its seat and writes version 8. B tries to change the old version and its update affects zero rows. The app must not automatically replace version 8 with B's stale copy. For independent fields, it can offer a reviewed merge; for seat ownership, re-evaluate the booking rule first.

## Decision walkthrough — Submit edit

Two cinema operators read seat A12 at version 7. One changes the price, producing version 8. The other tries to change the section using a form that still includes the old price. Rejecting the stale form protects the price. Reload and merge the section only if the original intent still makes sense. If 300 of 1,000 edits conflict, one retry each adds 30% more attempts. A short lock may help frequent conflicts, but holding it while an operator thinks can block everyone.

```mermaid
flowchart TD
  A["Submit edit"] --> B{"Version matches?"}
  B -->|Yes| C["Apply guarded change"]
  B -->|No| D["Reload current values"]
  D --> E{"Independent edit still valid?"}
  E -->|Yes| C
  E -->|No| F["Ask operator to resolve"]
```

**A second domain.** In a warehouse, many pickers decrement one stock counter. A short guarded decrement avoids a round trip to fetch a version. A negative result must be prevented inside the update.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
version = 7
results = []
for expected in [7,7,8]:
    ok = expected == version
    version += int(ok)
    results.append(ok)
print(results, version)
```

Expected output

```text
[True, False, True] 9
```

The last edit uses a fresh version. The loop serializes comparisons. A real database must compare and increment in one statement. A separate read and write would reopen the race.

## Design tradeoffs and production signals

Choose based on conflict frequency, how expensive retries are, and how long a decision needs to hold a lock. Locks can deadlock or time out; version checks can starve a busy caller under repeated conflicts. Track deadlocks, wait time, conflict/retry rates, and user-visible failures. Concurrency control does not replace a uniqueness constraint or idempotent request handling.

## Practice

A seat exchange locks two seats and competing requests sometimes deadlock. What simple change reduces the chance?

<details>
<summary>Worked answer</summary>

Acquire locks in a stable order, such as by sorted seat ID, regardless of move direction. Keep transactions short and still handle deadlock errors safely; consistent local ordering doesn't fix all dependency cycles.

</details>

## Interview scenario

Two transactions lock seats in opposite orders. How do you recover?

<details>
<summary>Worked answer</summary>

Acquire seats in sorted order to reduce deadlocks. If the database aborts a victim, roll back and retry the complete decision within a bounded deadline.

</details>

## What to remember

Measure conflict frequency and lock duration. Neither strategy makes an old decision valid automatically.

## Further reading and practice

[C# lab — postgres transaction isolation](../hands-on-labs/csharp/09-postgres-transaction-isolation/README.md)

[Primary reading](https://www.postgresql.org/docs/current/explicit-locking.html)
