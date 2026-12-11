# Authentication and authorization

[Previous lesson](12-long-polling.md) · [Module index](README.md)

## What it means

**Authentication** establishes who is making a request by checking evidence of identity. **Authorization** decides whether that caller is allowed to perform a particular action on a particular resource. A service may need the caller’s role, the resource’s owner and its current state to make that decision.

## Why it matters

Knowing a caller’s identity is only the beginning of a permission decision. Different people can sign in successfully and still have different rights over the same record. Keeping the two decisions explicit helps teams handle expired logins, denied actions and changes of ownership correctly.

## Apply the concept

**Can a signed-in buyer read any hold?**

A ticket identifies its holder while a seating assignment limits where the holder may sit. A backend may need tenant, ownership, role and resource state to make its decision.

Authenticate the request, validate the requested action and query the hold within the caller’s tenant and ownership scope. Recheck write conditions during the state change. A check performed before a separate unconditional update can become stale. Use a documented policy for absent or inaccessible resources and avoid disclosing another tenant’s identifiers in errors.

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

[Primary reading](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
