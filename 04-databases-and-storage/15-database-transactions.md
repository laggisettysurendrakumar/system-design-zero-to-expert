# Database Transactions

[Previous lesson](14-partitioning.md) · [Module index](README.md) · [Next lesson](16-acid-properties.md)

**Before you start.** Know how an update changes a row and how a unique key prevents duplicates.

**Learning objective.** Choose what must commit together and recover from a missing payment response.

## What it means

A **transaction** groups database operations into one unit of work. A **commit** asks the database to make the unit's changes permanent under its configured durability guarantees. A **rollback** gives up its uncommitted changes. How concurrent transactions see and affect one another depends on the isolation level.

## Why it matters

Booking often changes several records together. Without a transaction, a service crash could mark a seat held but fail to create the hold record. A good transaction boundary reflects the promise the product wants to make.

## Everyday analogy

A cashier writes the seat claim and the receipt record, then stamps the batch accepted. If the batch fails before acceptance, neither entry should count. The picture stops at the boundary: a bank payment already completed elsewhere is not erased by tearing up the local receipt.

## Follow a booking request

1. Start a transaction and attempt to mark the chosen seat held only if it is available.
2. Check the write result. If no seat was claimed, roll back and return an availability conflict.
3. Insert the hold record and commit. If insertion fails, roll back the seat update too.
4. If the client loses the commit response, retry via the original unique attempt ID or query the known outcome instead of assuming the transaction rolled back.

## Worked example

A payment API takes two seconds on a bad day. Calling it while the seat row is locked can block the next writer for most of those two seconds. Prefer a short database transaction to create a time-bounded hold, then call the external payment outside that lock, then finalize with a guarded write and a clear reconciliation path.

## What exactly should the cinema undo?

A buyer requests A12. The booking service changes its state to held and creates hold H7 with an expiry. If the second write fails, the first must disappear too. Otherwise the seat looks busy but no customer can use the hold. Commit both changes before telling the buyer that H7 exists.

Suppose the database work takes 20 ms. With one continuously contested row and strictly sequential access, that gives a theoretical ceiling of 50 such operations per second. Holding the same lock for another two seconds drops the ceiling to about 0.5 per second. Real throughput also depends on scheduling and other work.

After the first commit, submit payment using a stable operation ID. If the provider times out, check that ID before charging again. A late success may arrive after H7 expires. Finalize only if the hold still belongs to this buyer and is valid. Otherwise record a refund or review case without displacing a later buyer.

**Warehouse transfer.** Subtracting five items from shelf A and adding five to B belong together when both balances share a database. Physical delivery needs a separate in-transit state. A rollback cannot move a box back across the warehouse.

```mermaid
flowchart TD
A[Guard seat update] --> B{Hold insert succeeds?}
B -->|No| C[Roll back seat update]
B -->|Yes| D[Commit hold]
D --> E[Request payment]
E --> F{Outcome known?}
F -->|No| G[Look up payment ID]
F -->|Paid| H[Check live hold before confirming]
F -->|Declined| I[Release matching hold]
```

## Experiment — Fail the second write

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
import sqlite3
db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE seat(id TEXT PRIMARY KEY, state TEXT)")
db.execute("CREATE TABLE hold(id TEXT PRIMARY KEY, seat TEXT)")
db.execute("INSERT INTO seat VALUES('A12','free')")
db.execute("INSERT INTO hold VALUES('H6','B10')")
db.commit()
for hold in ["H6", "H7"]:
    try:
        with db:
            n = db.execute("UPDATE seat SET state='held' WHERE id='A12' AND state='free'").rowcount
            if n != 1:
                raise RuntimeError("unavailable")
            db.execute("INSERT INTO hold VALUES(?, 'A12')", (hold,))
    except sqlite3.IntegrityError:
        print("duplicate")
    print(db.execute("SELECT state FROM seat").fetchone()[0])
```

Expected output

```text
duplicate
free
held
```

H6 deliberately collides with an existing identifier. The exception escapes the transaction block and triggers rollback before the handler runs. H7 succeeds. This isolated test uses Python’s default SQLite transaction handling and a synthetic conflicting record.

**[C# lab](../hands-on-labs/csharp/09-postgres-transaction-isolation/README.md)** — Identify the instant another session can observe a committed change. Explain why a payment call placed before that commit extends the waiting period for another writer.

## Design tradeoffs and production signals

Transactions do not make all race patterns safe under every isolation level. Express important constraints in the database, retry only retriable transaction failures and design retries to be safe. Monitor transaction duration, rolled-back work, lock waits, conflict errors, and uncertainty after timeouts. Test failure before, during, and after commit.

## Practice

A transaction inserts a hold and updates seat state. Halfway through, an insert fails. Should the service issue a separate “release seat” update?

<details>
<summary>Worked answer</summary>

Normally no. Roll back the original transaction so its uncommitted update disappears. A separate release can be wrong if ownership has changed; use distinct compensation only when a prior independent action actually committed.

</details>

## Interview scenarios

1. What happens if the database commits but the client disconnects?
2. Why check the affected row count?

<details>
<summary>Worked answers</summary>

1. The result is unknown to the caller. Query by the original request ID and return the saved outcome. Generating a fresh ID may create another purchase.
2. A guarded update can succeed as a statement while changing zero rows. Creating a hold after that would promise inventory the buyer did not acquire.

</details>

## Key takeaways

Keep local changes atomic and short. Give external actions their own identity, status lookup and recovery path.

## References

[Primary reading](https://www.postgresql.org/docs/current/tutorial-transactions.html)
