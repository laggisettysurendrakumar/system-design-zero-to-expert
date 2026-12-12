# ACID Properties

[Previous lesson](15-database-transactions.md) · [Module index](README.md) · [Next lesson](17-base-properties.md)

**Before you start.** Recall what commit and rollback do.

**Learning objective.** Turn each ACID property into a separate test for a ticket purchase.

## What it means

**ACID** names four characteristics of database transactions. **Atomicity** means all changes in the transaction take effect or none do. **Consistency** means valid operations preserve defined data rules. **Isolation** controls how concurrent transactions interact. **Durability** describes which committed changes survive failures under the stated setup.

## Why it matters

The four words answer different questions. They help a team avoid treating “we use a transaction” as proof that it cannot sell the same seat twice, lose a recent write on failover, or show an inconsistent result.

## Everyday analogy

Think of updating a shared ledger and issuing a ticket. Both entries land together, the ledger follows its rules, another clerk cannot observe forbidden intermediate states, and accepted entries still exist after a restart. Real databases expose different isolation levels and durability settings; those details are not visible in the analogy.

## Follow a booking request

1. Claim the seat and insert the hold together (**atomicity**).
2. Enforce valid references and one active claim per seat. Code must implement rules the schema does not express (**consistency**).
3. Run two simultaneous claims and check what each can see or update at the selected isolation level (**isolation**).
4. Test restart and failover against configured logging and acknowledgement rules (**durability**). A local durable commit and survival of a regional loss are different claims.

## Worked example

Two checkout transactions both decide a seat is free from an earlier query. If neither uses an appropriate constraint, conditional change, or isolation strategy, the data model may permit conflicting actions. Atomicity still works when each individual transaction either fully commits or fully rolls back. The problem is that other requirements were not enforced.

## Four questions about the same ticket

A cinema confirms booking B42 and records two seat assignments. Test atomicity by interrupting the operation after its first assignment. After rollback, neither assignment nor the booking header should remain. Test consistency by trying to insert the same show and seat twice. A unique constraint rejects the duplicate even when the second booking has a different ID.

Test isolation with two connections attempting the same claim. The acceptable customer result is one winner. Record whether the other transaction waits, changes zero rows or receives a conflict. Test durability by committing, restarting under controlled conditions and looking up B42. Document whether the test covers a process restart, machine failure or loss of an entire site.

A 200-seat hall can have 200 distinct bookings and still be wrong. If two bookings name A12 and nobody holds A13, the total looks perfect. Compare 200 assignments with 199 distinct seats. Enforce uniqueness on the show and seat together so that tomorrow’s performance can reuse A12.

**Loyalty points.** A transfer of 30 points from balances of 100 and 20 should leave 70 and 50. A transaction can atomically subtract 30 and add 20 if the code is wrong. Checking the total of 120 catches an error that simply checking for nonnegative balances misses.

```mermaid
flowchart TD
A[Begin booking] --> B[Insert assignments]
B --> C{Constraints pass?}
C -->|No| D[Roll back all changes]
C -->|Yes| E{Concurrent conflict?}
E -->|Abort| D
E -->|Resolved| F[Commit under durability policy]
F --> G[Verify after restart]
```

## Experiment — Compare two schemas after a clean reopen

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
import sqlite3, tempfile
from pathlib import Path
with tempfile.TemporaryDirectory() as folder:
    for name, rule in [("loose", ""), ("strict", ", UNIQUE(show_id, seat)")]:
        path = str(Path(folder) / name)
        db = sqlite3.connect(path)
        db.execute("CREATE TABLE claims(show_id INT, seat TEXT" + rule + ")")
        for _ in range(2):
            try:
                with db:
                    db.execute("INSERT INTO claims VALUES(7, 'A12')")
            except sqlite3.IntegrityError:
                print("rejected")
        db.close()
        db = sqlite3.connect(path)
        print(name, db.execute("SELECT count(*) FROM claims").fetchone()[0])
        db.close()
```

Expected output

```text
loose 2
rejected
strict 1
```

Both writes commit in the loose schema. The strict schema preserves the first commit when the second fails. Closing and reopening verifies persistence across a clean reconnect. This experiment does not simulate power loss or concurrent sessions.

**[C# lab](../hands-on-labs/csharp/09-postgres-transaction-isolation/README.md)** — Use the two sessions to isolate the visibility question. List the extra assertions needed to test uniqueness and recovery independently.

## Design tradeoffs and production signals

Write down the invariant and the failure assumptions before selecting settings. ACID consistency is about data rules, not the same “consistency” label used in the CAP theorem. Check the engine's exact isolation and durability behavior; monitor constraint failures, retries, log flush delays, replica acknowledgements, and restore outcomes.

## Practice

The app committed correctly on the leader, then an asynchronously replicated follower was promoted and the last row disappeared. Which promise should you investigate?

<details>
<summary>Worked answer</summary>

Investigate the configured durability and failover contract. Local commit durability and remote survival are different. Find out where the write was durable and which acknowledged changes the new leader was allowed to miss.

</details>

## Interview scenarios

1. Can a booking be durable and incorrect?
2. A backup restores yesterday’s bookings. Does that establish that every acknowledged purchase survived?

<details>
<summary>Worked answers</summary>

1. Yes. An incorrect show ID can persist perfectly if the database accepts it. Validate the requested performance and enforce references to valid inventory.
2. Compare restored request IDs with acknowledgments through the failure time. A backup alone can omit every purchase made since the snapshot.

</details>

## Key takeaways

State the business rule before relying on ACID. A rollback test, a conflict test and a recovery test answer different questions.

## References

[Primary reading](https://www.postgresql.org/docs/current/tutorial-transactions.html)
