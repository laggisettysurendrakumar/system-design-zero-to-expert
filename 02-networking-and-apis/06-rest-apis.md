# REST APIs

[Previous lesson](05-http-1-1-http-2-and-http-3.md) · [Module index](README.md)

## What it means

**REST** (Representational State Transfer) is an architectural style for networked applications. A **resource** is something the service gives an identity. A **representation** is the data describing its state. In a REST-style HTTP API, a client addresses resources using URLs and uses standard HTTP methods to express its intent. Each request carries the context the server needs to understand it.

## Why it matters

A stable resource identity lets several clients refer to the same thing across its lifetime. Standard method meanings help clients reason about reading, changing and retrying operations. The API still has to define its business rules and what a caller should do when two changes compete.

## Apply the concept

**What resource does a buyer create when selecting a seat?**

Represent a hold as a resource with an identity, expiry and owner. POST /holds asks the service to create it. A successful response can return 201 Created, a Location header and the representation. GET /holds/123 retrieves its current state. Stable resource names allow clients to follow a hold through payment and expiry.

Two requests for the same seat may both pass a preliminary availability check. Commit the claim atomically and map the losing claim to a documented conflict response. To support retries, store the caller, operation key, request fingerprint and outcome in the same transaction. A timeout after commit can then be resolved without issuing a second hold.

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

[Primary reading](https://www.rfc-editor.org/rfc/rfc9110)
