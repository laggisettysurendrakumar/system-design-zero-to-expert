# Stateful and stateless systems

[Previous reading](../01-foundations/10-single-points-of-failure.md) · [Module](README.md)

**Learning goal** · Locate the owner of each piece of state and prevent one browser tab from silently overwriting another.

## What it means

**State** is information the system remembers and needs later. A **stateful worker** keeps information it needs from an earlier interaction, so a later request may depend on reaching that worker or recovering its state. A **stateless worker** can handle the next request using the request itself and any shared services it can reach. The application can still keep durable records in a database.

## Why it matters

Requests may reach different workers, and any worker may restart. Choosing where state lives determines whether work survives that restart, whether you can add a new worker easily and how two simultaneous changes are reconciled. Classify what can be recreated and what the system has promised to remember before choosing a storage location.

## Apply the concept

**Can the next request go to any healthy worker?**

Think of a numbered cloakroom ticket. Any attendant can use it because the storage area and claim records are shared. A copied digital ticket also needs an ownership check.

### Move a cart safely

In a process-local cart, worker A stores items in memory. A later request reaches B and sees an empty cart. Sticky routing sends a buyer back to A, but a restart still loses the items.

Give the client an opaque cart identifier. Authenticate the buyer and check ownership. Load the shared cart with a version. Save changes only if the version still matches. If two tabs start from version 7, the first saves version 8 and the second must reload or merge. Blindly replacing the cart loses an update.

A shared store adds a network hop and a failure dependency. Cache disposable catalog data locally. Keep acknowledged purchases durable. A long-lived socket still has local connection state, so reconnect using a last-seen event position.

```mermaid
sequenceDiagram
    participant P as Phone
    participant D as Cart database
    participant L as Laptop
    P->>D: Save A1 and A2 if revision 7
    D-->>P: Saved revision 8
    L->>D: Save empty cart if revision 7
    D-->>L: Conflict
    L->>D: Reload revision 8
    L->>D: Remove A1 if revision 8
    D-->>L: Revision 9 contains A2
```

## A quiz that survives a refresh

A quiz app keeps the current question in worker A’s memory. After a refresh the load balancer sends the student to worker B. B has no record of the previous answers. Pinning the student to A works until A restarts. Instead, persist answers under an attempt ID and let any worker load them after checking the student’s identity.

Suppose two tabs both read revision 4. The first writes answer C and advances to revision 5. The other tries to replace revision 4 with answer B. A conditional write succeeds only when the stored revision is still 4. On conflict, send the current answer back and ask which edit to keep. Each request handler can be replaceable even though the quiz has durable state.

**Make a prediction.** What can safely disappear on a worker restart?

<details>
<summary>Compare your reasoning</summary>

A cached question explanation that can be reloaded. An answer already acknowledged as saved needs the durability promised to the student. Specify the acknowledgement point before choosing where state lives.

</details>

## Separate a replaceable worker from durable information

A buyer adds seat A1 on a phone, then opens the same cart on a laptop. The phone sends an identifier. The service authenticates the caller, loads the buyer’s cart and returns its revision. A revision is a number that changes every time a write succeeds.

| Information | Suitable home | Consequence if lost |
| --- | --- | --- |
| Generated page layout | Worker memory | Rebuild the page |
| Buyer’s saved cart | Shared persistent store | Acknowledged choices disappear |
| Current socket | Worker handling the connection | Reconnect and reload the saved state |
| Completed operation key | Durable record alongside the result | A retry can repeat a side effect |

Both devices read revision 7. The phone adds A2, advancing the cart to revision 8. The laptop removes A1 using its old view. Replacing the entire cart would also remove A2. Require the saved revision to equal the one the client read. When it differs, reload and reapply the requested removal only if the business rules permit it.

A database can enforce the comparison and update in one statement. A separate read followed by an unconditional save leaves a race. A revision protects against stale changes. The service must also check that the buyer owns the cart.

## Try it yourself

Save the code as `exercise.py` and run `python3 exercise.py` with Python 3 and its standard library. Predict the printed result before running it.

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE cart (revision INTEGER, seats TEXT)")
db.execute("INSERT INTO cart VALUES (7, 'A1')")
save = "UPDATE cart SET seats = ?, revision = revision + 1 WHERE revision = ?"
assert db.execute(save, ("A1,A2", 7)).rowcount == 1
assert db.execute(save, ("", 7)).rowcount == 0
current = db.execute("SELECT revision, seats FROM cart").fetchone()
assert current == (8, "A1,A2")
assert db.execute(save, ("A2", current[0])).rowcount == 1
print(db.execute("SELECT revision, seats FROM cart").fetchone())
db.close()
```

<details>
<summary>Expected result and experiment</summary>

```text
(9, 'A2')
```

This one-row example chooses the interleaving explicitly. A real query must also match the cart and its owner. Use a normal Python invocation with assertions enabled. Try replacing the revision condition with an unconditional update and observe which check fails.

</details>

**Connect it to the [implementation lab](../hands-on-labs/csharp/01-rest-api/README.md).** Find the in-memory dictionaries in HoldStore and list which promises survive a process restart. Design the smallest durable record needed to replay a successful hold.

## Check your reasoning

Stop worker A after adding an item. Retry through B and then submit two concurrent changes to the same version.

<details>
<summary>Worked solution</summary>

B should return the item after authenticating its owner. Exactly one conditional update should succeed at the old version. Reload and apply the second intent if it is still valid.

</details>

## Interview follow-up

When should we deliberately keep state on a worker?

<details>
<summary>Compare your answer</summary>

A live game room can benefit from a single ordered event loop. Define how clients find the owner, how to recover its state and how to prevent two owners during transfer.

</details>

## Design review

**Does moving a session to a shared store remove all failure risk?**

<details>
<summary>Worked answer</summary>

It permits worker replacement. It also makes session lookup a dependency. Decide how to handle a missing record, an expired record and a temporary store outage separately.

</details>

**When is sticky routing useful?**

<details>
<summary>Worked answer</summary>

It can preserve worker-local caches or long-running interactions. Define the reconnect path and persist essential progress before relying on affinity during deployments.

</details>

[Continue to Launch review for a small cinema](assessment.md)

[Further reading · Load balancing in the datacenter](https://sre.google/sre-book/load-balancing-datacenter/)
