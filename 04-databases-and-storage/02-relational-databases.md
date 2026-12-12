# Relational Databases

[Previous lesson](01-sql-vs-nosql.md) · [Module index](README.md) · [Next lesson](03-document-databases.md)

**Before you start.** Know that a row represents one record and columns describe it.

**Learning objective.** Choose a composite key and show how a transaction protects a group booking.

## What it means

A **relational database** organizes information as tables. A row represents one record and columns describe its fields. A **primary key** identifies a row; a **foreign key** requires a reference to point to a valid row in another table (or the same table). A **join** combines related rows when you read them.

## Why it matters

Booking records depend on shared facts: the event must exist, the seat must belong to it, and a current seat claim cannot silently conflict with another. Constraints let the database check rules at the write boundary instead of relying on every application path to remember them.

## Everyday analogy

A school uses separate registers for students, classes, and enrollments. Enrollment records refer to student and class IDs instead of copying both registers. A database can additionally reject an enrollment with a nonexistent ID, something a paper register cannot do by itself.

## Follow a booking request

1. Store events in `Events`, and bookable seats in `EventSeats` with a composite primary key of `(event_id, seat_number)`. Composite means the columns together identify the row.
2. Reference that pair from a hold or booking record so it cannot point to a nonexistent seat for that event. Decide how you model the difference between current and historical claims.
3. Claim the current seat with a conditional update inside a transaction. When two requests race, one can update the available row; the other checks that zero rows changed or handles the database's conflict result.
4. To display a booking, join it to the event and seat data. The join is for reading; the conditional update, constraints, and transaction protect the write.

## Worked example

Seat A12 is available. Both customers read that state. A performs a conditional update that succeeds only while the seat is available, and commits. B must still perform its own conditional update, not rely on its earlier read. Once A's claim prevails, B gets no available row (or a conflict the application must handle, depending on engine and isolation). Tell B the seat is no longer available rather than overwriting it.

## What if the customer needs two seats together?

The cinema sells A12 for show 7 and again for show 8. A unique seat number alone would block that second sale. The pair of show and seat distinguishes the two performances. A booking line can reference the pair through a foreign key, a rule requiring the referenced row to exist. That rule alone does not stop two lines from claiming the same seat.

For a family booking, update A12 and A13 inside one transaction. Count the rows changed. If only one of two requested seats was available, roll back both changes. If both succeeded, insert the booking lines and commit together. Check that the requested seat numbers are distinct before comparing counts. Keep the transaction short and use an expiring hold while waiting for payment.

**Course registration.** A student can enroll once per section. A unique student and section pair prevents duplicate enrollment. A section with 30 places still needs a separate capacity rule. With 29 enrolled and two new students, both pairs are unique. Decrement the remaining place conditionally and insert the enrollment in the same transaction.

```mermaid
flowchart TD
A[Begin group claim] --> B[Update available requested seats]
B --> C{All requested rows changed?}
C -->|No| D[Roll back entire group]
C -->|Yes| E[Insert booking lines]
E --> F{Constraints satisfied?}
F -->|No| D
F -->|Yes| G[Commit together]
```

## Experiment — Roll back a partial group claim in SQLite

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
import sqlite3
db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE seats(show_id INT, seat TEXT, buyer TEXT, PRIMARY KEY(show_id, seat))")
db.executemany("INSERT INTO seats VALUES(7, ?, ?)", [("A12", None), ("A13", "B")])
db.commit()
for wanted in [("A12", "A13"), ("A12",)]:
    count = 0
    for seat in wanted:
        sql = "UPDATE seats SET buyer='A' WHERE show_id=7 AND seat=? AND buyer IS NULL"
        count += db.execute(sql, (seat,)).rowcount
    if count == len(wanted):
        db.commit()
    else:
        db.rollback()
    print(db.execute("SELECT seat,buyer FROM seats ORDER BY seat").fetchall())
```

Expected output

```text
[('A12', None), ('A13', 'B')]
[('A12', 'A'), ('A13', 'B')]
```

The setup commit keeps B’s earlier purchase outside the experiment’s rollback. The first transaction changes A12 temporarily and then undoes it. The second request explicitly accepts a single seat. This uses Python’s default SQLite transaction handling and one connection. It demonstrates atomicity without simulating concurrent sessions.

**[C# lab](../hands-on-labs/csharp/09-postgres-transaction-isolation/README.md)** — Compare the two-session visibility exercise with this rollback. Explain why repeating a read cannot reserve a seat for the reader.

## Design tradeoffs and production signals

Use constraints for invariants the database can express. Not every rule can be represented by a foreign key: expiry and allowed state transitions may need explicit transactional logic. Add indexes for measured queries, not to every column; indexes speed some reads and add write and storage cost. Monitor slow plans, lock waits, deadlocks, and conflict rates. Keep transactions short and don't hold a seat row lock while calling an external payment provider.

## Practice

A foreign key confirms that an event and seat exist. Does that stop two customers from claiming the same seat?

<details>
<summary>Worked answer</summary>

No. It guarantees the seat reference is valid, not that a current claim is unique. Enforce the latter with a sound data model and a uniqueness or guarded-update rule under the transaction semantics you have verified.

</details>

## Interview scenarios

1. How many inventory rows do 12 shows with 250 seats each require?
2. What if the connection drops during commit?

<details>
<summary>Worked answers</summary>

1. The pair identifies one seat per show, so 12 × 250 = 3,000 rows. A separate venue layout can describe the 250 physical seats once.
2. The client cannot know whether rollback occurred. Look up a unique booking request ID recorded in the same transaction. Retry under the same ID only through a duplicate-safe operation.

</details>

## Key takeaways

Keys identify records, constraints enforce relationships and transactions let a group of changes succeed or fail together.

## References

[Primary reading](https://www.postgresql.org/docs/current/ddl-constraints.html)
