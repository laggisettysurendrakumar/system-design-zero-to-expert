# OpenID Connect

[Previous lesson](15-oauth-2-0.md) · [Module index](README.md)

## What it means

**OpenID Connect (OIDC)** is a sign-in protocol built on OAuth 2.0. An application requests the `openid` scope. The identity provider authenticates the user and issues an **ID token** describing the sign-in to that application. The application validates the token and uses the provider and its user identifier to recognize the account.

## Why it matters

An application can rely on a trusted provider to authenticate users while keeping responsibility for its own accounts and permissions. OIDC gives the application a defined way to learn who signed in. Calling a protected API is a separate action that uses an access token intended for that API.

## Apply the concept

**How does a web app know who signed in?**

The app starts a sign-in transaction and can bind it with a nonce. On return it checks the response belongs to the initiating session, exchanges the code using the configured flow and validates the ID token against the provider metadata, signature, issuer, audience, expiry and applicable nonce and authorized-party rules. Identify local accounts by the pair of issuer and subject.

## Sign in to a training portal

A training portal offers “Sign in with your employer.” The employer verifies the learner and returns an ID token intended for this portal. After validating it, the portal associates the issuer and subject with a local learner record and starts a session. The portal decides whether that learner is an instructor. Login alone cannot assign the course role.

Now a calendar integration needs to add a class date. This is a second decision. The integration requests an access token that the calendar recognizes for that operation. Carrying an ID token for the training portal does not establish calendar permission. Draw the destination on each credential before deciding which one to send.

**Make a prediction.** The learner changes their email but keeps the same issuer and subject. What happens to course history?

<details>
<summary>Compare your reasoning</summary>

The local account can continue using the stable identity pair and update the display email through a trusted path. Using email as the sole key risks losing history or merging unrelated accounts.

</details>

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
