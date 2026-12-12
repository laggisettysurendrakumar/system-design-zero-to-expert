# Zero Trust fundamentals

[Previous lesson](23-least-privilege.md) · [Module index](README.md) · [Next lesson](25-incident-management.md)

**Before you start.** Understand service identities and resource ownership.

**Learning objective.** Evaluate each service request using identity, scope and current policy.

## What it means

**Zero trust** is an approach that does not grant implicit access just because a request comes from a trusted network location. Access decisions are tied to identity, resource, policy and relevant context, and access should be limited to what is needed.

## Why it matters

A request arriving from an internal network can still come from the wrong workload or a compromised identity. Explicit authorization helps keep one failure from exposing every service inside the same perimeter.

## Everyday analogy

Entering the theater building does not automatically grant access to the cash office or staff ledger. Each sensitive door checks an appropriate credential.

## Follow a booking request

1. Give services distinct workload identities and require authenticated connections at meaningful boundaries.
2. Authorize a catalog service to read only the booking facts it is allowed to see, not the ability to confirm or cancel seats.
3. Apply policy per resource, and ensure identities and access can be revoked.
4. Observe authorization outcomes and maintain continuity during identity-provider failures without reverting to unrestricted access.

## Worked example

A process in the same protected subnet calls the receipt store. A network rule may allow the connection, but the application must check its workload identity and role before returning personal data. Network segmentation and explicit identity checks complement each other.

## Decision walkthrough — Request sensitive operation

A cinema gateway accepts a signed-in buyer. The receipt service still needs evidence of the calling workload and the buyer’s right to this booking. Treat those as separate decisions. A trusted network path does not establish either fact. If the permission source is unavailable, decline sensitive operations until authorization can be established. Public show listings can continue under their separate policy. With three callers and four operations, document all twelve decisions instead of assuming every internal call is allowed.

```mermaid
flowchart TD
  A["Request sensitive operation"] --> B{"Identity and scope valid?"}
  B -->|Yes| C["Perform permitted action"]
  B -->|No| D["Refresh current policy"]
  D --> E{"Authorization established?"}
  E -->|Yes| C
  E -->|No| F["Decline sensitive operation"]
```

**A second domain.** A payroll application permits staff to see their own statements. The export service has a different workload identity and reads only its assigned batch. Reevaluate both identities when an employee changes responsibilities.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
def decide(identity,scope,current):
    return all((identity,scope,current))
print([decide(*case) for case in [(1,1,1),(1,0,1),(1,1,0),(0,1,1)]])
```

Expected output

```text
[True, False, False, False]
```

The model assumes trusted decision inputs and a policy requiring all three conditions. Lab 02 supplies an authentication example. Add a separate policy table for object-level decisions before using a protected record.

## Design tradeoffs and production signals

Zero trust is not a single product, nor a requirement to ask a human for every operation. Use short-lived scoped credentials, appropriate policy and audited emergency paths. Monitor identity errors, denial/revocation effectiveness, and availability of critical access decisions.

## Practice

If two services already communicate over a private network link, is that the same as zero trust?

<details>
<summary>Worked answer</summary>

No. The private link helps limit reachability but doesn't define what identity is calling or which resources and actions it is authorized to use.

</details>

## Interview scenario

Should every service receive a copy of every customer credential?

<details>
<summary>Worked answer</summary>

No. Give each workload a distinct identity and pass only the scoped context needed for that operation. Avoid unnecessary retention and evaluate access at the resource boundary.

</details>

## What to remember

Use verifiable identity and explicit authorization. Network location alone cannot establish a caller’s rights.

## Further reading and practice

[C# lab — jwt auth](../hands-on-labs/csharp/02-jwt-auth/README.md)

[Primary reading](https://csrc.nist.gov/pubs/sp/800/207/final)
