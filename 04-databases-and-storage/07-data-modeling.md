# Data Modeling

[Previous lesson](06-wide-column-databases.md) · [Module index](README.md) · [Next lesson](08-indexing.md)

**Before you start.** Understand primary keys and transactions.

**Learning objective.** Turn a seat-switch policy into a constraint and test a failed move.

## What it means

**Data modeling** means deciding what information the system must remember, how facts relate to one another, and which rules the stored data must obey. An **entity** is something the system tracks, like an event or seat. An **invariant** is a rule that must always hold, such as “an active seat claim belongs to one customer.”

## Why it matters

A model determines which operations are easy, which rules can be checked reliably, and what happens when the business changes. Picking tables or documents before naming the rules often creates a convenient demo that breaks when people use it at the same time.

## Everyday analogy

Think of designing a paper form for a cinema. Do we record the room, showtime, and seat separately, or write only “A12”? The latter is shorter but ambiguous. A database model also needs to handle competing changes and preserve records for later.

## Follow a booking request

1. List the actors, operations, and required facts. Distinguish a physical seat, a scheduled show, and a claim on that seat for one show.
2. Choose stable IDs. Give each bookable seat the pair `(show_id, seat_id)`, rather than treating A12 as globally unique.
3. Define valid state transitions: available → held → sold, or held → available on expiry. Preserve receipt history separately from a view of current seat state.
4. Decide how to enforce each invariant and sketch actual queries before selecting indexes and storage. Document which read models may lag.

## Worked example

A customer moves from A12 to A13. Two unrelated writes can leave both seats held or neither held if a failure happens between them. Decide the product rule first: if the switch must be all-or-nothing, model it so both updates run in one transaction where possible. If systems cannot share a transaction, define intermediate states and a recovery plan rather than hiding them.

## Which facts survive a seat change?

Start with the customer promise. A failed move must leave A12 untouched. For a single-seat booking, give the booking a stable ID and store its current show and seat in one row. A unique pair of show and seat prevents another active booking from occupying the destination. Updating the existing row keeps the booking ID stable for the receipt.

For a family booking, one seat column cannot describe the group. Use a booking header and one active assignment per seat. A cinema selling 2,000 bookings with three seats each creates 2,000 headers and 6,000 assignments. Store the payment reference once on the header. A separate history records old assignments so that yesterday’s A12 does not block today’s buyer.

If a move succeeds but the response is lost, reload the booking by ID. A version number lets the application detect a later change before repeating an old request. Record the move and its history together if support must explain every change.

**Library loans.** A title can have five physical copies. A loan references a copy, while a search uses the title. Enforcing one active loan per title would leave four copies idle. Keep returned loans in history so the copy can circulate again.

```mermaid
flowchart TD
A[Find booking by ID] --> B{Expected version?}
B -->|No| C[Reload current assignment]
B -->|Yes| D[Attempt destination update]
D --> E{Seat conflict?}
E -->|Yes| F[Roll back and keep old seat]
E -->|No| G[Record move in transaction]
G --> H[Commit and return assignment]
```

## Experiment — Try an occupied destination

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
import sqlite3
db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE active(id INTEGER PRIMARY KEY, show_id INT NOT NULL, seat TEXT NOT NULL, UNIQUE(show_id,seat))")
db.executemany("INSERT INTO active VALUES(?,?,?)", [(1,7,"A12"), (2,7,"A13")])
db.commit()
for dest in ["A13", "A14"]:
    try:
        with db:
            db.execute("UPDATE active SET seat=? WHERE id=1", (dest,))
    except sqlite3.IntegrityError:
        print("occupied")
    print(db.execute("SELECT seat FROM active WHERE id=1").fetchone()[0])
```

Expected output

```text
occupied
A12
A14
```

The first update violates uniqueness and rolls back. The second succeeds. The example isolates the seat conflict. Add a reference to the show’s inventory in a full schema so a typo such as Z999 cannot invent a seat.

**[C# lab](../hands-on-labs/csharp/09-postgres-transaction-isolation/README.md)** — Observe when another session sees committed changes. Explain why checking availability in advance still requires a constraint when the move executes.

## Design tradeoffs and production signals

Keep stable facts in one authoritative place unless copying them solves a measured read problem. Copying historic receipt values may be intentional: today's seat price shouldn't change yesterday's receipt. Test concurrent updates and ownership boundaries; track consistency repairs, abandoned transitions, and query cost. Change schemas in stages so old and new code can coexist during deployment.

## Practice

A show reschedules, but the customer needs an audit of their original booking confirmation. Should that audit always join to the latest showtime?

<details>
<summary>Worked answer</summary>

No. Preserve the original confirmed time or a reference to a historical version. Separately expose the current showtime. Decide explicitly which records are snapshots and which should reflect the latest truth.

</details>

## Interview scenarios

1. Why include show ID in the unique pair?
2. Can support overwrite the current seat to correct a historical receipt?

<details>
<summary>Worked answers</summary>

1. Two performances can sell the same physical seat. The pair limits exclusivity to a single performance.
2. That could displace a live booking. Keep a receipt snapshot or versioned history and correct that record through an auditable process.

</details>

## Key takeaways

Choose the unit of ownership before choosing columns. Test the state left behind after a rejected change.

## References

[Primary reading](https://www.postgresql.org/docs/current/ddl.html)
