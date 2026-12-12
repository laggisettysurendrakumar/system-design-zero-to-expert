# API security

[Previous lesson](19-api-pagination.md) · [Module index](README.md)

**Learning goal** · Define a booking endpoint’s trust boundary and turn its permissions, input limits and response fields into tests.

**Before you begin** · Review [authorization](13-authentication-and-authorization.md). An allowlist names exactly which inputs or outputs the contract permits.

## What it means

**API security** is the set of controls that lets intended callers perform permitted operations on the right data while protecting the service’s capacity. It covers identity, permissions, valid input, what information is returned and how requests are recorded. A **trust boundary** is a point where data or instructions arrive from a party whose claims the service must check.

## Why it matters

An API can be called independently of the screen a team built for it. A service therefore needs to enforce its own rules every time it reads or changes data. Writing those rules as testable decisions helps protect both private records and shared resources as the API evolves.

## Apply the concept

**How do you turn a booking threat model into acceptance tests?**

A buyer may read their own hold, a payment worker may confirm a verified payment and an operator may investigate a failure. Each needs different actions and data. Protect transport, validate input shape and size, authorize each resource and project only approved response fields.

At checkout the server calculates price from the authoritative catalog, accepts a seat reference and applies the ownership condition in the transaction. Enforce bounded page sizes and request budgets to keep expensive reads from exhausting shared capacity. Log the outcome, operation ID and a safe reason code. Limit who can read logs and avoid credentials or full payment details.

## Who decides the ticket price?

Mira chooses two seats at the cinema. The browser knows the selected show and seats. The cinema controls pricing, payment status and ownership. Write down who supplies each value before writing the request model.

| Value | Trusted source | Required decision |
| --- | --- | --- |
| Show and seat references | Buyer selection | Verify that the seats belong to this show and can be held |
| Account and tenant | Verified identity and current membership | Limit access to the correct records |
| Amount due | Current authorized quote | Reconfirm any change before payment |
| Paid status | Verified payment result | Apply the state change once |

1. Accept a bounded request containing a show and selected seat IDs. Check the input type, count and uniqueness.
2. Load permitted inventory and calculate the amount on the server. At ₹180 per seat, two seats cost ₹360 before any fees.
3. Recheck availability when writing the hold. If a seat was taken, return a conflict and release any partial allocation under an all-or-nothing contract.
4. Return the hold ID, expiry and price. Keep internal notes and payment-provider metadata out of the buyer response.

```mermaid
flowchart TD
    A[Request] --> V{Valid input shape?}
    V -->|No| R[Reject before allocation]
    V -->|Yes| P{Permitted for this show?}
    P -->|No| D[Deny access]
    P -->|Yes| Q[Calculate authoritative price]
    Q --> W{Atomic seat claim succeeds?}
    W -->|Yes| S[Return approved fields]
    W -->|No| C[Report conflict]
```

At 200 accepted requests per second and six seats per request, one operation can trigger up to 1,200 seat decisions per second. A request quota alone hides that multiplier. Observe both counts and cap expensive work. A cap on seat count does not replace a separate limit on request bytes or a customer-level purchase policy.

## Try it yourself · Test a narrow input and output contract

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
def quote(request):
    if set(request) != {"seats"}:
        raise ValueError("unexpected fields")
    seats = request["seats"]
    if not isinstance(seats, list) or not 1 <= len(seats) <= 6:
        raise ValueError("seat count")
    if any(code not in ("A1", "A2") for code in seats):
        raise ValueError("unknown seat")
    if len(set(seats)) != len(seats):
        raise ValueError("duplicate seat")
    return {"amountMinor": 18000 * len(seats), "currency": "INR"}

print(quote({"seats": ["A1", "A2"]}))
for sample in ({"seats": []}, {"seats": ["A1", "A1"]}, {"seats": ["A1"], "paid": True}):
    try:
        quote(sample)
    except ValueError as error:
        print(error)
    else:
        raise AssertionError("invalid input accepted")
```

<details>
<summary>Expected output and what to change</summary>

```text
{'amountMinor': 36000, 'currency': 'INR'}
seat count
duplicate seat
unexpected fields
```

The exercise uses a synthetic two-seat catalog for one preselected show. It checks a pure pricing function. A real service must additionally authenticate, authorize, check current inventory and record the transaction. Add an unknown seat and verify the documented rejection.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/02-jwt-auth/README.md).** Read the smoke checks for a buyer requesting another buyer’s booking. Extend the review on paper by listing the fields that even an authorized buyer should never receive.

## A leave-request API that accepts only employee input

An employee submits a start date, end date and reason. The server derives the employee identity from the authenticated request and computes approval state from its own workflow. Define separate input and response types. A response may legitimately display approvedBy, while only the supervisor action may set it.

Work through three transitions. A new request becomes pending after date and entitlement checks. A supervisor can approve only a pending request within their assigned team. An employee viewing the result sees the approved dates and status. Store the approval decision and audit entry consistently so a retry cannot create two conflicting outcomes.

**Make a prediction.** Which automated test would catch a permissions regression when HR adds a new payroll field?

<details>
<summary>Compare your reasoning</summary>

Assert the allowed field set for each caller’s response and accepted input. Include an ordinary employee, a team supervisor and an unrelated team. Test with synthetic records and check that application logs omit private reasons.

</details>

## Practice

Design three release checks for a private hold API.

<details>
<summary>Worked answer</summary>

An owner can read their hold. A second tenant receives the documented denial and no private fields. A request exceeding the page-size bound is rejected or clamped as documented. Check that logs contain correlation IDs and omit credentials.

</details>

## Interview follow-up

What is the difference between a quota and an authorization decision?

<details>
<summary>Compare your reasoning</summary>

A quota limits how much work an allowed caller can request. Authorization decides whether that caller may perform the requested operation at all. Both checks can apply to one request.

</details>

## Design review

**How can a new internal field become visible accidentally?**

<details>
<summary>Worked answer</summary>

Returning the database entity directly can serialize newly added fields. Use a dedicated response type and assert its exact public field set for each role.

</details>

**The inventory service is unavailable. Should checkout report sold out?**

<details>
<summary>Worked answer</summary>

Return a documented temporary failure or pending result, preserve the operation key and reconcile uncertain claims. Treat technical unavailability and verified lack of seats as different outcomes.

</details>

## What to remember

Identify each decision’s trusted source. Enforce the contract on the server, limit expensive operations and verify what the caller actually receives.

[Continue to Connection pooling](21-connection-pooling.md)

[Primary reading](https://cheatsheetseries.owasp.org/cheatsheets/REST_Security_Cheat_Sheet.html)
