# JSON Web Tokens

[Previous lesson](13-authentication-and-authorization.md) · [Module index](README.md)

## What it means

A **JSON Web Token (JWT)** is a standard format for carrying **claims**, statements made by an issuer. A commonly used signed JWT has a header describing how it is protected, a payload containing the claims and a signature. Encoding makes the token portable. In a signed-only token, the payload remains readable.

## Why it matters

Several services may need to verify a statement made by the same trusted issuer. A signed token allows them to verify its origin and integrity using trusted keys. Each recipient must still check that the statement was intended for it, is current enough and allows the requested operation.

## Apply the concept

**What does the booking API need to trust in a token?**

Configure the expected issuer, API audience and allowed algorithms. Select verification keys from the trusted issuer configuration. Verify the signature and applicable lifetime claims with bounded clock tolerance, then evaluate required scopes and resource permissions. An unfamiliar key ID can reflect rotation. Refresh trusted key metadata using bounded, cached retrieval and fail closed for unverifiable tokens.

## Read the claims on a sample pass

Imagine a signed pass for a document service. Its issuer (iss) identifies the organization making the assertion. Its audience (aud) identifies the intended recipient. Its subject (sub) identifies an entity in the issuer’s namespace. Its expiry (exp) limits the time for acceptance. These are claims. A service must validate the token under its own trust rules before relying on them.

Suppose a token was issued by the expected identity provider and expires at noon. At 11:50 a calendar API receives it, but the audience is the document service. Even with a valid signature and time window, the calendar must reject it. At 12:10 the document service must also reject an expired token beyond its configured clock tolerance. An unexpired, valid token still requires a permission check on the specific document.

**Make a prediction.** A user’s display name changes one minute after issuance. Will the token text change?

<details>
<summary>Compare your reasoning</summary>

No. A signed token is a snapshot. Decide which information can be stale until expiry and which decisions require a current lookup. Avoid storing sensitive profile details in a readable token.

</details>

## Practice

The signature verifies but the audience is the reporting API. Should checkout accept it?

<details>
<summary>Worked answer</summary>

Reject it at checkout. The issuer intended the credential for another recipient. Add a negative test for an otherwise valid token with the wrong audience.

</details>

## Interview follow-up

How can key rotation avoid a burst of failures?

<details>
<summary>Compare your reasoning</summary>

Publish the new public key before issuing new tokens, allow caches to refresh and retain old verification keys for the intended overlap unless emergency revocation is required. Monitor validation failures by reason without logging token values.

</details>

[Primary reading](https://www.rfc-editor.org/rfc/rfc8725)
