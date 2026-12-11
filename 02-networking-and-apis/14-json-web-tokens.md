# JSON Web Tokens

[Previous lesson](13-authentication-and-authorization.md) · [Module index](README.md)

**Design question** · What does the booking API need to trust in a token?

A JSON Web Token (JWT) is a compact claims representation. A typical signed access token has a header, payload and signature. Its encoded payload is readable. A signature lets a verifier check integrity and issuer authenticity under its configured trust policy.

## Follow the request

Configure the expected issuer, API audience and allowed algorithms. Select verification keys from the trusted issuer configuration. Verify the signature and applicable lifetime claims with bounded clock tolerance, then evaluate required scopes and resource permissions. An unfamiliar key ID can reflect rotation. Refresh trusted key metadata using bounded, cached retrieval and fail closed for unverifiable tokens.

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
