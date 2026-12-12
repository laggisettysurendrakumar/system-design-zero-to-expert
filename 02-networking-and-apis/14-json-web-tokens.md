# JSON Web Tokens

[Previous lesson](13-authentication-and-authorization.md) · [Module index](README.md)

**Learning goal** · Explain a signed token’s role, check the recipient and validity window, and distinguish token acceptance from permission to read a seat hold.

**Before you begin** · Read [authentication and authorization](13-authentication-and-authorization.md). A claim is a statement made by an issuer. A verifier decides which issuers and keys it trusts.

## What it means

A **JSON Web Token (JWT)** is a standard format for carrying **claims**, statements made by an issuer. A commonly used signed JWT has a header describing how it is protected, a payload containing the claims and a signature. Encoding makes the token portable. In a signed-only token, the payload remains readable.

## Why it matters

Several services may need to verify a statement made by the same trusted issuer. A signed token allows them to verify its origin and integrity using trusted keys. Each recipient must still check that the statement was intended for it, is current enough and allows the requested operation.

## Apply the concept

**What does the booking API need to trust in a token?**

Configure the expected issuer, API audience and allowed algorithms. Select verification keys from the trusted issuer configuration. Verify the signature and applicable lifetime claims with bounded clock tolerance, then evaluate required scopes and resource permissions. An unfamiliar key ID can reflect rotation. Refresh trusted key metadata using bounded, cached retrieval and fail closed for unverifiable tokens.

## Trace a cinema pass from sign-in to booking lookup

Mira’s browser asks for booking H7. The cinema uses a signed JWT access token. Its policy requires a trusted issuer, an audience that includes the booking API, an expiry and a booking-read permission. These requirements belong to this API’s token profile. Different applications may use different profiles.

1. The API’s authentication middleware verifies the token under its configured issuer, key and algorithm policy. A string that happens to decode into readable JSON has established no trust yet.
2. The middleware checks the intended recipient and time window. The audience identifies a service. The subject identifies the principal in the issuer’s namespace.
3. The application evaluates the booking-read scope. Even an accepted token can lack that permission.
4. The service loads H7 within Mira’s authorized records. A permission to read bookings still requires a decision about this particular booking.

```mermaid
flowchart TD
    T[Presented access token] --> V{Trusted signature and token profile?}
    V -->|No| U[401]
    V -->|Yes| A{Audience and time valid?}
    A -->|No| U
    A -->|Yes| P{Read scope granted?}
    P -->|No| F[403]
    P -->|Yes| B[Check booking ownership]
    B --> R[Return only authorized data]
```

Assume a token becomes valid at 10:00 and expires at 10:15. With zero clock tolerance, 10:14:59 is inside the interval and 10:15:00 is outside it. If the issuer removes a role at 10:03 and the API relies entirely on the original claims, the old permission could remain effective for another twelve minutes. Shorter lifetimes reduce that window while increasing renewal work. A current permission lookup can shorten the delay further but adds a service dependency.

**Recover from a signing-key change.** Keep trusted issuer metadata available, bound refresh attempts and observe failures by issuer and category. If verification cannot establish trust, reject the credential. Record safe failure categories without copying token contents into logs.

## Try it yourself · Check the edges of a validity window

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
def accepts_context(audiences, now, valid_from, expires):
    return "booking" in audiences and valid_from <= now < expires

minutes = [599, 600, 614, 615]
print([accepts_context({"booking"}, t, 600, 615) for t in minutes])
assert not accepts_context({"reporting"}, 605, 600, 615)
assert accepts_context({"booking", "reports"}, 605, 600, 615)
```

<details>
<summary>Expected output and what to change</summary>

```text
[False, True, True, False]
```

These are invented minutes after midnight and previously verified audience values. Real JWT time claims use seconds since the Unix epoch. This model isolates the recipient and time decisions. Use the platform’s token validation middleware for parsing, signature verification and the complete profile.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/02-jwt-auth/README.md).** Run the development checks for wrong audience, expired credential, missing scope and a booking owned by another buyer. Explain the different reasons for 401, 403 and 404 before opening the expected results.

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

## Design review

**Can a service assume every access token contains a readable subject?**

<details>
<summary>Worked answer</summary>

The provider may use opaque tokens. Follow the resource server’s configured validation or introspection contract. A client should use the documented sign-in identity for user display.

</details>

**Only one region starts rejecting newly issued tokens. What would you compare?**

<details>
<summary>Worked answer</summary>

Compare effective issuer settings, trusted key refresh times, clock synchronization and validation failure categories across regions. Verify the fix with synthetic authorized requests and keep token material out of diagnostic output.

</details>

## What to remember

Trust comes from verification under a defined profile. Audience and time narrow the token’s use. Ownership and current business rules determine which booking can be returned.

[Next lesson · OAuth 2.0](15-oauth-2-0.md)

[Primary reading](https://www.rfc-editor.org/rfc/rfc8725)
