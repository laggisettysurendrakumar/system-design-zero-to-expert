# OAuth 2.0

[Previous lesson](14-json-web-tokens.md) · [Module index](README.md)

**Learning goal** · Map the parties in a delegated calendar operation and keep the paid booking safe when calendar access fails.

**Before you begin** · Review the difference between identity and permission. An access token can have a provider-defined format. OAuth defines how a client obtains and uses delegated access.

## What it means

**OAuth 2.0** is a framework for granting an application limited access to a protected service. An **authorization server** issues an access token to the client application. The client presents it to the **resource server**, the API holding the protected data or action. A **scope** describes a range of access the client is requesting or has received.

## Why it matters

A user may want one application to perform a limited task at another service while keeping their sign-in credentials private. Delegation lets the provider control what access is granted and for how long. The resource server still enforces the grant for each operation.

## Apply the concept

**How does a ticket app gain limited access to a calendar?**

Restrict scopes to the operation, such as adding a calendar event, and limit the audience.

In authorization code flow with Proof Key for Code Exchange (PKCE), the client creates a random verifier and sends its derived challenge during authorization. After the redirect, the client exchanges the short-lived code and original verifier at the token endpoint. The server checks the binding before issuing a token. Bind the redirect to the initiating session, validate state when used and register exact redirect URIs. Public clients cannot protect a shared client secret.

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

## The ticket is confirmed but the calendar is empty

Mira wants her cinema app to put a 7 PM show on her personal calendar. The cinema has already confirmed H7. Treat the calendar as a separate optional operation. Imagine a provider with an event-creation permission and an API that supports a client-supplied stable event identifier.

1. Mira chooses Add to calendar. The app remembers H7 and the pending authorization transaction in her session. It requests only the permission needed for event creation.
2. The calendar provider authenticates Mira and asks for consent. If she declines, the app returns to the confirmed ticket and reports that calendar access was declined.
3. After an approved redirect, the app checks the transaction binding and exchanges the code with its original verifier. It checks what the provider granted before attempting the calendar operation.
4. The calendar API receives the access token and the event. The app records the returned event reference. If the response is lost, it reconciles the stable event identifier with the provider before retrying.

```mermaid
flowchart TD
    T[Confirmed ticket H7] --> A{Calendar access granted?}
    A -->|No| K[Keep ticket and show optional action]
    A -->|Yes| W[Create calendar event]
    W --> R{Outcome known?}
    R -->|Yes| S[Save event reference]
    R -->|No| L[Look up stable event identifier]
    L --> F{Event exists?}
    F -->|Yes| S
    F -->|No| B[Retry under provider contract]
```

Suppose 1,000 people buy tickets. Of these, 300 choose calendar export, 240 grant access and 228 event creations are immediately confirmed. Consent among interested users is 240 / 300 = 80%. Immediate confirmation among grants is 228 / 240 = 95%. The 12 uncertain outcomes need reconciliation. A single 22.8% rate across all ticket buyers would obscure both the optional choice and the delivery issue.

A provider may offer only broad calendar permissions or lack a safe event lookup. Explain the actual access before asking for it. If the operation is one-time, a downloadable calendar file may be enough. If the provider cannot resolve an uncertain write, show the uncertainty before creating another event.

## Try it yourself · Reconcile a lost calendar response

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
events = {}

def export(allowed, event_id, lose_reply=False):
    if not allowed:
        return "declined"
    if event_id in events:
        return "already present"
    events[event_id] = "7 PM cinema show"
    return "unknown" if lose_reply else "created"

print(export(False, "H7"))
assert not events
print(export(True, "H7", lose_reply=True))
print(export(True, "H7"))
assert len(events) == 1
```

<details>
<summary>Expected output and what to change</summary>

```text
declined
unknown
already present
```

The dictionary represents an illustrative provider with a stable event key. In a real integration scope the key to the account, calendar and booking. Try a different ID on the last call and observe the failed uniqueness assertion. This models side-effect recovery after consent. OAuth itself supplies no event deduplication.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/02-jwt-auth/README.md).** Trace the resource server’s scope decision. Draw the authorization server and consent steps that would precede that API call in a delegated flow. The lab uses local development credentials and exercises the recipient side.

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

## Design review

**Does the code verifier prevent duplicate calendar events?**

<details>
<summary>Worked answer</summary>

It binds code redemption to the client transaction that initiated authorization. The event creation operation needs its own identity and recovery contract.

</details>

**Mira disconnects her calendar. What should happen to future exports and existing tickets?**

<details>
<summary>Worked answer</summary>

Stop queued exports, remove retained credentials according to policy and use the provider’s supported revocation mechanism. Describe the treatment of previously created events separately. The underlying paid ticket remains valid.

</details>

## What to remember

Separate consent, token issuance and the business operation. Each step has its own evidence of success and its own recovery path.

[Next lesson · OpenID Connect](16-openid-connect.md)

[Primary reading](https://www.rfc-editor.org/rfc/rfc9700)
