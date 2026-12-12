# OpenID Connect

[Previous lesson](15-oauth-2-0.md) · [Module index](README.md)

**Learning goal** · Identify a returning buyer across profile changes and explain where sign-in ends and booking permission begins.

**Before you begin** · Review the [OAuth authorization code flow](15-oauth-2-0.md). A subject is the provider’s identifier for an account.

## What it means

**OpenID Connect (OIDC)** is a sign-in protocol built on OAuth 2.0. An application requests the `openid` scope. The identity provider authenticates the user and issues an **ID token** describing the sign-in to that application. The application validates the token and uses the provider and its user identifier to recognize the account.

## Why it matters

An application can rely on a trusted provider to authenticate users while keeping responsibility for its own accounts and permissions. OIDC gives the application a defined way to learn who signed in. Calling a protected API is a separate action that uses an access token intended for that API.

## Apply the concept

**How does a web app know who signed in?**

The app starts a sign-in transaction and can bind it with a nonce. On return it checks the response belongs to the initiating session, exchanges the code using the configured flow and validates the ID token against the provider metadata, signature, issuer, audience, expiry and applicable nonce and authorized-party rules. Identify local accounts by the pair of issuer and subject.

## Which account owns Mira’s tickets?

Mira signs into the cinema using her university identity. The cinema stores the verified issuer and subject together. Her name and email are profile information that may change. The cinema assigns its own internal account number so that tickets remain associated with the same buyer.

1. The cinema creates a short-lived sign-in transaction, starts the code flow with PKCE and remembers a random nonce for this attempt. A nonce is a value the client expects the provider to include in the ID token.
2. The browser returns with a code. The cinema checks the transaction binding and exchanges the code through its configured provider. Its OIDC library verifies the ID token, including the expected issuer, client audience, signature, lifetime and nonce.
3. The cinema finds local account 17 using the verified pair (University, 42). A second provider can also issue subject 42 to a different person.
4. The cinema starts a local session and looks up tickets belonging to account 17. Access to another customer’s booking still requires a separate authorization decision.

```mermaid
sequenceDiagram
    participant M as Mira
    participant C as Cinema
    participant P as Identity provider
    participant D as Account store
    M->>C: Start sign-in
    C->>P: Request authentication via browser
    P-->>C: Return code via browser
    C->>P: Exchange code with verifier
    P-->>C: ID token
    C->>C: Validate token and transaction
    C->>D: Find issuer and subject
    D-->>C: Local account 17
    C-->>M: Start session
```

Suppose two providers each issue 1,000 distinct subject strings and 80 strings appear at both. A subject-only table has room for 1,920 distinct values. A composite key records all 2,000 identities. Even if a person controls two identities, linking them is a separate operation requiring proof and user intent.

If the provider is temporarily unavailable, keep the buyer’s existing bookings intact. Return a retryable sign-in error and start a fresh transaction on retry. A missing identity lookup during a database outage should never silently create a second account.

## Try it yourself · Keep a buyer’s history through an email change

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
accounts = {("university", "42"): 17, ("company", "42"): 29}

def lookup(profile):
    return accounts.get((profile["issuer"], profile["subject"]))

profile = {"issuer": "university", "subject": "42", "email": "old@example.org"}
print(lookup(profile))
profile["email"] = "new@example.org"
print(lookup(profile))
profile["issuer"] = "company"
print(lookup(profile))
assert lookup(dict(profile, subject="43")) is None
```

<details>
<summary>Expected output and what to change</summary>

```text
17
17
29
```

The inputs stand for already validated claims. Changing the email leaves the account unchanged. Changing the issuer selects another record. Try a new subject with the same email and explain why the app should request explicit account linking.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/02-jwt-auth/README.md).** Follow the audience check at the booking API. Draw a second validation point for the cinema web client and label which recipient expects an ID token and which expects an access token.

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

## Design review

**Should two apps always expect the same subject for the same person?**

<details>
<summary>Worked answer</summary>

A provider can issue pairwise identifiers for different clients or sectors. Confirm the provider’s subject policy before planning a migration. Preserve the existing mappings until the new associations are verified.

</details>

**What happens if two first-time sign-ins finish together?**

<details>
<summary>Worked answer</summary>

Use a unique constraint on the issuer and subject. Create the local account and its identity mapping atomically, and resolve any uniqueness conflict by reading the committed mapping.

</details>

## What to remember

Identify a user through verified issuer and subject claims. Keep mutable profile details, the local session and booking permissions separate.

[Continue to Session-based authentication](17-session-based-authentication.md)

[Primary reading](https://openid.net/specs/openid-connect-core-1_0.html)
