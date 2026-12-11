# Zero Trust fundamentals

[Previous lesson](23-least-privilege.md) · [Module index](README.md) · [Next lesson](25-incident-management.md)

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

## Design tradeoffs and production signals

Zero trust is not a single product, nor a requirement to ask a human for every operation. Use short-lived scoped credentials, appropriate policy and audited emergency paths. Monitor identity errors, denial/revocation effectiveness, and availability of critical access decisions.

## Practice

If two services already communicate over a private network link, is that the same as zero trust?

<details>
<summary>Worked answer</summary>

No. The private link helps limit reachability but doesn't define what identity is calling or which resources and actions it is authorized to use.

</details>

[Primary reading](https://csrc.nist.gov/pubs/sp/800/207/final)
