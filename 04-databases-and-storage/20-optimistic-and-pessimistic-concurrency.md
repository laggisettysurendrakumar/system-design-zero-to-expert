# Optimistic vs Pessimistic Concurrency

[Previous lesson](19-read-anomalies.md) · [Module index](README.md) · [Next lesson](21-object-and-blob-storage.md)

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

## Design tradeoffs and production signals

Choose based on conflict frequency, how expensive retries are, and how long a decision needs to hold a lock. Locks can deadlock or time out; version checks can starve a busy caller under repeated conflicts. Track deadlocks, wait time, conflict/retry rates, and user-visible failures. Concurrency control does not replace a uniqueness constraint or idempotent request handling.

## Practice

A seat exchange locks two seats and competing requests sometimes deadlock. What simple change reduces the chance?

<details>
<summary>Worked answer</summary>

Acquire locks in a stable order, such as by sorted seat ID, regardless of move direction. Keep transactions short and still handle deadlock errors safely; consistent local ordering doesn't fix all dependency cycles.

</details>

[Primary reading](https://www.postgresql.org/docs/current/explicit-locking.html)
