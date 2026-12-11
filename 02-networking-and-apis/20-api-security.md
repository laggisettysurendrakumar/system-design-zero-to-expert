# API security

[Previous lesson](19-api-pagination.md) · [Module index](README.md)

**Design question** · How do you turn a booking threat model into acceptance tests?

Start with the assets and trust boundaries. A buyer may read their own hold, a payment worker may confirm a verified payment and an operator may investigate a failure. Each needs different actions and data. Protect transport, validate input shape and size, authorize each resource and project only approved response fields.

## Follow the request

At checkout the server calculates price from the authoritative catalog, accepts a seat reference and applies the ownership condition in the transaction. Enforce bounded page sizes and request budgets to keep expensive reads from exhausting shared capacity. Log the outcome, operation ID and a safe reason code. Limit who can read logs and avoid credentials or full payment details.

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
