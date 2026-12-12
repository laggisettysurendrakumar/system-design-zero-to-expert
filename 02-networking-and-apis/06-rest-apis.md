# REST APIs

[Previous lesson](05-http-1-1-http-2-and-http-3.md) · [Module index](README.md)

**Learning goal** · Design a seat-hold resource and decide what the client should do when another device changes it first.

**Before you begin** · Review HTTP methods and status codes in [HTTP and HTTPS](03-http-and-https.md). A hold reserves one seat temporarily.

## What it means

**REST** (Representational State Transfer) is an architectural style for networked applications. A **resource** is something the service gives an identity. A **representation** is the data describing its state. In a REST-style HTTP API, a client addresses resources using URLs and uses standard HTTP methods to express its intent. Each request carries the context the server needs to understand it.

## Why it matters

A stable resource identity lets several clients refer to the same thing across its lifetime. Standard method meanings help clients reason about reading, changing and retrying operations. The API still has to define its business rules and what a caller should do when two changes compete.

## Apply the concept

**What resource does a buyer create when selecting a seat?**

Represent a hold as a resource with an identity, expiry and owner. POST /holds asks the service to create it. A successful response can return 201 Created, a Location header and the representation. GET /holds/123 retrieves its current state. Stable resource names allow clients to follow a hold through payment and expiry.

Two requests for the same seat may both pass a preliminary availability check. Commit the claim atomically and map the losing claim to a documented conflict response. To support retries, store the caller, operation key, request fingerprint and outcome in the same transaction. A timeout after commit can then be resolved without issuing a second hold.

## Two screens edit one hold

A mobile app and a browser both display Mira’s hold H7. She can change the contact email while the hold is active. If both screens send edits based on old information, the second save could silently erase the first. The server can attach a **strong entity tag** (ETag) to the representation. Think of the tag as an opaque label for the exact version the client saw.

1. Both clients read `GET /holds/H7`. Each receives the strong tag `"v7"`.
2. The phone sends a PATCH request with `If-Match: "v7"`. The service checks ownership and expiry, then compares the stored version and changes the email in one atomic write. It returns the updated representation with tag `"v8"`.
3. The browser submits its own edit with the old tag. The server returns **412 Precondition Failed**. The stored email stays intact.
4. The browser fetches the latest representation, shows the difference and asks Mira to confirm her intent. Automatically resending the old edit with the new tag would defeat the protection.

```mermaid
sequenceDiagram
    participant P as Phone
    participant S as Hold service
    participant B as Browser
    P->>S: Read H7
    S-->>P: Version 7
    B->>S: Read H7
    S-->>B: Version 7
    P->>S: Update if version 7
    S-->>P: Saved version 8
    B->>S: Update if version 7
    S-->>B: 412 Precondition Failed
    B->>S: Reload H7
    S-->>B: Current version 8
```

At 2,000 edits per minute, suppose 3% carry a stale tag. That gives 60 rejected edits and up to 60 follow-up reads if each affected client refreshes once. A rising 412 rate may reflect users editing from multiple devices or an app holding stale data. Track it separately from server errors.

| Problem | Protection | What it establishes |
| --- | --- | --- |
| A creation response went missing | Operation key | Whether this buyer already made this request |
| Two devices edited one resource | Conditional write | Whether the representation is still current |
| Two buyers requested A1 | Unique active claim per show and seat | Which buyer acquired the seat |

Requiring a version adds conflict handling to clients. Use it where overwriting another change is costly. Even a current version must pass permission and business checks. If a hold has expired, the cinema should explain that the buyer needs a new hold.

## Try it yourself · Simulate an atomic version check

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE holds (id TEXT PRIMARY KEY, contact TEXT, version INTEGER)")
db.execute("INSERT INTO holds VALUES ('H7', 'original', 7)")

def edit(contact, expected):
    with db:
        changed = db.execute(
            "UPDATE holds SET contact = ?, version = version + 1 "
            "WHERE id = ? AND version = ?", (contact, "H7", expected)
        ).rowcount
    return 200 if changed else 412

print(edit("phone", 7), edit("browser", 7))
row = db.execute("SELECT contact, version FROM holds WHERE id = 'H7'").fetchone()
assert row == ("phone", 8)
print(row)
db.close()
```

<details>
<summary>Expected output and what to change</summary>

```text
200 412
('phone', 8)
```

The comparison happens inside the update. Reverse the order of the edits and change the assertion to expect the browser to win. This single-row experiment assumes H7 exists and has already been authorized. It models the storage decision behind the HTTP response.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/01-rest-api/README.md).** Try creating the same hold twice with the same attempt key, then use another key for that seat. Identify which of the three protections above the lab demonstrates. Sketch the additional version field you would need for edits.

## A library loan with a lifecycle

Model the thing the library needs to remember. A loan records the copy, borrower, due date and return time. A possible contract accepts POST /loans with a copy identifier, returns 201 and Location: /loans/742, then lets the borrower GET /loans/742 to see the due date. The server derives the borrower from the authenticated session.

Two people submit claims for the final copy. Checking availability on a screen is only a preview. The server must make the availability check and claim an indivisible operation. Document what clients see for a successful loan, an unavailable copy and a repeated submission after the borrower lost the first response.

**Make a prediction.** Should returning a book erase the loan resource?

<details>
<summary>Compare your reasoning</summary>

Choose according to the domain. If fines or audits need its history, record a returned state or a return event and allow authorized readers to retrieve the closed loan. The underlying business lifecycle guides the API.

</details>

## Practice

Sketch the result of submitting the same operation key with a different seat.

<details>
<summary>Worked answer</summary>

Reject the conflicting reuse under the API contract. Returning the original hold silently would misrepresent the second request. Define how long the server remembers keys.

</details>

## Interview follow-up

When is PUT a sensible alternative?

<details>
<summary>Compare your reasoning</summary>

When the client knows the target resource identity and can supply the intended representation. Repeating the same PUT has an idempotent intended effect. Concurrency may still require a version precondition.

</details>

## Design review

**Why can a replayed POST return the same hold even though POST has no general idempotency guarantee?**

<details>
<summary>Worked answer</summary>

The service adds a documented rule for that operation. Store the key with the buyer, request fingerprint and outcome so a repeat can be recognized even after a restart.

</details>

**Should a client treat 409 and 412 identically?**

<details>
<summary>Worked answer</summary>

A failed If-Match suggests refreshing the version. A 409 for an occupied seat may require the buyer to choose another seat. Return a stable reason code so clients can distinguish business conflicts.

</details>

## What to remember

Design the resource, its allowed transitions and its conflict responses together. A retry key, version check and seat constraint each address a different failure.

[Next lesson · GraphQL](07-graphql.md)

[Primary reading](https://www.rfc-editor.org/rfc/rfc9110)
