# Relational Databases

[Previous lesson](01-sql-vs-nosql.md) · [Module index](README.md) · [Next lesson](03-document-databases.md)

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

## Design tradeoffs and production signals

Use constraints for invariants the database can express. Not every rule can be represented by a foreign key: expiry and allowed state transitions may need explicit transactional logic. Add indexes for measured queries, not to every column; indexes speed some reads and add write and storage cost. Monitor slow plans, lock waits, deadlocks, and conflict rates. Keep transactions short and don't hold a seat row lock while calling an external payment provider.

## Practice

A foreign key confirms that an event and seat exist. Does that stop two customers from claiming the same seat?

<details>
<summary>Worked answer</summary>

No. It guarantees the seat reference is valid, not that a current claim is unique. Enforce the latter with a sound data model and a uniqueness or guarded-update rule under the transaction semantics you have verified.

</details>

[Primary reading](https://www.postgresql.org/docs/current/ddl-constraints.html)
