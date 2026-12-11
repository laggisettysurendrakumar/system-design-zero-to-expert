# OAuth 2.0

[Previous lesson](14-json-web-tokens.md) · [Module index](README.md)

**Design question** · How does a ticket app gain limited access to a calendar?

OAuth delegates authorization. The resource owner approves a client’s requested access at an authorization server. The client presents an access token to the resource server. Restrict scopes to the operation, such as adding a calendar event, and limit the audience.

## Follow the request

In authorization code flow with PKCE, the client creates a random verifier and sends its derived challenge during authorization. After the redirect, the client exchanges the short-lived code and original verifier at the token endpoint. The server checks the binding before issuing a token. Bind the redirect to the initiating session, validate state when used and register exact redirect URIs. Public clients cannot protect a shared client secret.

```mermaid
sequenceDiagram
    participant App
    participant Identity as Authorization server
    participant API as Calendar API
    App->>Identity: Start authorization with challenge
    Identity-->>App: Redirect with authorization code
    App->>Identity: Exchange code and verifier
    Identity-->>App: Scoped access token
    App->>API: Request with access token
```

## Let a photo printer access one album

A customer wants a print shop to read photos from an online album. Four roles make the exchange easier to follow. The customer owns the resource, the print app is the client, the photo API serves the protected photos and the provider’s authorization server issues credentials.

1. The print app starts consent for a limited permission and records the pending transaction.
2. The customer signs in with the provider and approves the requested access.
3. The provider redirects back with a short-lived code. With PKCE, the print app must also present its original verifier when redeeming the code.
4. The print app sends its access token to the photo API. The API checks the recipient and permission. Enforce album boundaries through the provider’s supported resource restrictions and application policy.

A broad “read photos” scope might cover every album. The product must communicate the actual granted range.

**Make a prediction.** The customer approves access for printing, then closes the tab. Is that the same as revocation?

<details>
<summary>Compare your reasoning</summary>

Closing the tab ends a browser interaction. Existing token validity follows the provider’s expiration and revocation policy. Design a clear disconnect action and explain when it takes effect.

</details>

## Practice

Sketch which credential appears on the callback and which goes to the calendar.

<details>
<summary>Worked answer</summary>

The browser callback carries the authorization code. The client exchanges it for the access token and presents that token to the calendar API. Keep codes, verifiers and tokens out of logs.

</details>

## Interview follow-up

Why request a narrower scope than the user’s full permissions?

<details>
<summary>Compare your reasoning</summary>

Delegation should constrain what this particular client may do. A limited token reduces consequences if the client later loses it.

</details>

[Primary reading](https://www.rfc-editor.org/rfc/rfc9700)
