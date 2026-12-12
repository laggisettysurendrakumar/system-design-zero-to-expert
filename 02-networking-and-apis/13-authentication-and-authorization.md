# Authentication and authorization

[Previous lesson](12-long-polling.md) · [Module index](README.md)

**Learning goal** · Write access rules for a booking, choose meaningful HTTP outcomes and keep permissions correct when state changes.

**Before you begin** · Read [REST APIs](06-rest-apis.md). A tenant is an organization whose records must be isolated from those of other organizations.

## What it means

**Authentication** establishes who is making a request by checking evidence of identity. **Authorization** decides whether that caller is allowed to perform a particular action on a particular resource. A service may need the caller’s role, the resource’s owner and its current state to make that decision.

## Why it matters

Knowing a caller’s identity is only the beginning of a permission decision. Different people can sign in successfully and still have different rights over the same record. Keeping the two decisions explicit helps teams handle expired logins, denied actions and changes of ownership correctly.

## Apply the concept

**Can a signed-in buyer read any hold?**

A ticket identifies its holder while a seating assignment limits where the holder may sit. A backend may need tenant, ownership, role and resource state to make its decision.

Authenticate the request, validate the requested action and query the hold within the caller’s tenant and ownership scope. Recheck write conditions during the state change. A check performed before a separate unconditional update can become stale. Use a documented policy for absent or inaccessible resources and avoid disclosing another tenant’s identifiers in errors.

## Decide who can cancel hold H7

Mira owns H7 at the East cinema. Ravi is another customer at East. Dee works for a different cinema. The service has a policy requiring a cancellation permission, ownership, the correct tenant and a hold that is still active. The request contains a hold ID. Identity and permissions come from the verified sign-in context.

1. Establish the caller. A missing or invalid credential produces a 401 challenge under this API’s contract.
2. Check the action. A signed-in caller with read-only access receives 403 when requesting cancellation.
3. Find H7 within the authenticated tenant and buyer’s records. This private API uses 404 for both an absent hold and a hold outside that view.
4. Check the current state and expiry in the same conditional operation that releases the seat. A confirmed ticket must follow the refund process. A known owner whose hold has already changed can receive a documented 409 conflict.

```mermaid
flowchart TD
    I{Identity verified?} -->|No| U[401 Challenge]
    I -->|Yes| A{May cancel holds?}
    A -->|No| F[403 Forbidden]
    A -->|Yes| O{Visible to this buyer?}
    O -->|No| N[404 No visible hold]
    O -->|Yes| W{Conditional update succeeded?}
    W -->|Yes| S[204 Cancelled]
    W -->|No| C[Recheck current authorized state]
```

**Why check again during the write?** Mira opens the page at 10:00. Her payment completes at 10:01. A cancellation sent from the old screen arrives at 10:02. If the service relies on the earlier screen it could release a paid seat. The write should match the buyer, tenant, hold ID, active state and a valid expiry together. If no row changes, re-evaluate what the caller may learn before reporting a conflict.

For two tenants, three caller relationships, two actions and three hold states, a full test matrix has 2 × 3 × 2 × 3 = 36 combinations before anonymous and expired-credential cases. Prioritize the rows that change money or ownership. Verify the resulting database state as well as the HTTP response.

## Try it yourself · Test one cancellation policy

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
def decision(user, rights, state):
    if user is None:
        return 401
    if "cancel" not in rights:
        return 403
    if user != ("East", "Mira"):
        return 404
    return 204 if state == "active" else 409

owner = ("East", "Mira")
cases = [None, ("East", "Ravi"), ("West", "Mira"), owner]
print([decision(user, {"cancel"}, "active") for user in cases])
assert decision(owner, {"read"}, "active") == 403
assert decision(owner, {"cancel"}, "confirmed") == 409
```

<details>
<summary>Expected output and what to change</summary>

```text
[401, 404, 404, 204]
```

The same display name in a different tenant cannot establish ownership. In an application use stable authenticated IDs. The function models a decision using already verified inputs and a precomputed state. A database must enforce the same rule when updating the record.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/02-jwt-auth/README.md).** Compare the lab’s owner and non-owner reads. Identify the additional state and action checks required for cancellation. Record which outcomes the client can distinguish and which are intentionally identical.

## A teacher, a parent and the same report card

Signing in establishes which person is using the school portal. The next decision involves a person, an action and a particular record. A parent may read their own child’s marks. An assigned teacher may edit marks during the grading window. The same teacher may lose edit permission after publication while retaining read access.

| Caller and resource | Requested action | Expected decision under this policy |
| --- | --- | --- |
| Parent of Mira, Mira’s report | Read | Allow |
| Parent of Mira, another student’s report | Read | Deny |
| Assigned teacher, published report | Edit | Deny |

Enforce these rules where the service reads or changes the record. The interface can hide an edit button, but other authorized clients can also call the API. Apply the same policy to list exports and individual records.

**Make a prediction.** Why can a check for “teacher” alone produce the wrong result?

<details>
<summary>Compare your reasoning</summary>

It omits assignment, the specific student and the grading window. Include each condition in the decision and test the instant the window closes.

</details>

## Practice

Construct an access matrix for owner, support viewer and anonymous caller.

<details>
<summary>Worked answer</summary>

For a private hold, allow its owner to read and cancel an active hold. Permit scoped support staff to inspect only authorized fields. Require authentication for anonymous requests. Test all roles across two tenants and after expiry.

</details>

## Interview follow-up

What does a valid login establish after a support role was removed?

<details>
<summary>Compare your reasoning</summary>

Identity may still be valid. Permission freshness depends on policy lookup, token lifetime and revocation design. Define the maximum acceptable delay for privileged actions.

</details>

## Design review

**A support agent may inspect a booking. Should that grant cancellation too?**

<details>
<summary>Worked answer</summary>

Define independent actions and limit the fields returned to support. Add a separate audited transition for any exceptional cancellation authority and test the normal read-only case.

</details>

**What if the permission service times out?**

<details>
<summary>Worked answer</summary>

For a sensitive change without sufficient current evidence, leave the hold intact and return a temporary service error. Distinguish this operational failure from a policy denial in metrics so a dependency outage is visible.

</details>

## What to remember

Make a permission decision for one caller, action, resource and moment. Enforce it at the state change and test that rejected requests leave the record intact.

[Next lesson · JSON Web Tokens](14-json-web-tokens.md)

[Primary reading](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
