# OpenID Connect

[Previous lesson](15-oauth-2-0.md) · [Module index](README.md)

**Design question** · How does a web app know who signed in?

OpenID Connect adds authentication to OAuth. A client requests the openid scope. An ID token describes an authentication event for that client. An access token authorizes calls to a protected resource. The two have different recipients and validation rules.

## Follow the request

The app starts a sign-in transaction and can bind it with a nonce. On return it checks the response belongs to the initiating session, exchanges the code using the configured flow and validates the ID token against the provider metadata, signature, issuer, audience, expiry and applicable nonce and authorized-party rules. Identify local accounts by the pair of issuer and subject.

## Practice

Two providers return the same email but different subject identifiers. Should their accounts automatically merge?

<details>
<summary>Worked answer</summary>

Keep the identities distinct. Email can change and provider verification policies differ. Link accounts only through an explicit procedure proving control.

</details>

## Interview follow-up

Can the frontend send its ID token to authorize a booking API call?

<details>
<summary>Compare your reasoning</summary>

The ID token is addressed to the client. Obtain an access token intended for the booking API and let that API evaluate its authorization policy.

</details>

[Primary reading](https://openid.net/specs/openid-connect-core-1_0.html)
