# Authentication and authorization

[Previous lesson](12-long-polling.md) · [Module index](README.md)

**Design question** · Can a signed-in buyer read any hold?

Authentication establishes the caller’s identity. Authorization evaluates an action on a particular resource. A ticket identifies its holder while a seating assignment limits where the holder may sit. A backend may need tenant, ownership, role and resource state to make its decision.

## Follow the request

Authenticate the request, validate the requested action and query the hold within the caller’s tenant and ownership scope. Recheck write conditions during the state change. A check performed before a separate unconditional update can become stale. Use a documented policy for absent or inaccessible resources and avoid disclosing another tenant’s identifiers in errors.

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
