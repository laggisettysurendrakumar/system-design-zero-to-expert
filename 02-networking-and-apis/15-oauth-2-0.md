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
