# API security

[Previous lesson](19-api-pagination.md) · [Module index](README.md)

## What it means

**API security** is the set of controls that lets intended callers perform permitted operations on the right data while protecting the service’s capacity. It covers identity, permissions, valid input, what information is returned and how requests are recorded. A **trust boundary** is a point where data or instructions arrive from a party whose claims the service must check.

## Why it matters

An API can be called independently of the screen a team built for it. A service therefore needs to enforce its own rules every time it reads or changes data. Writing those rules as testable decisions helps protect both private records and shared resources as the API evolves.

## Apply the concept

**How do you turn a booking threat model into acceptance tests?**

A buyer may read their own hold, a payment worker may confirm a verified payment and an operator may investigate a failure. Each needs different actions and data. Protect transport, validate input shape and size, authorize each resource and project only approved response fields.

At checkout the server calculates price from the authoritative catalog, accepts a seat reference and applies the ownership condition in the transaction. Enforce bounded page sizes and request budgets to keep expensive reads from exhausting shared capacity. Log the outcome, operation ID and a safe reason code. Limit who can read logs and avoid credentials or full payment details.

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

[Primary reading](https://cheatsheetseries.owasp.org/cheatsheets/REST_Security_Cheat_Sheet.html)
