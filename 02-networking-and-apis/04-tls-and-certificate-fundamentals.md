# TLS and certificate fundamentals

[Previous reading](../02-networking-and-apis/03-http-and-https.md) · [Module](README.md)

**Learning goal** · Explain how a client checks a server’s identity, draw the protection boundary and diagnose a partial renewal.

**Before you begin** · Recall the difference between a hostname and an IP address. A public key can be distributed. Its paired private key must remain under the owner’s control.

## What it means

**Transport Layer Security (TLS)** is a protocol that establishes protected communication between two endpoints. During the opening exchange, called the *handshake*, the peers agree on keys for encrypting data and detecting changes. In a typical website connection the server presents a **certificate**, a signed statement linking a public key to names, and proves it controls the corresponding private key.

## Why it matters

A client needs confidence about who receives its data as well as privacy while sending it. Checking the certificate’s name, validity and chain of trust ties the encrypted connection to the server the client intended to reach.

## Apply the concept

**How does a client know which server it reached?**

Like checking an identity card, the verifier must recognize the issuer and check the name. Unlike a printed card, the server also proves possession of the corresponding private key.

### A typical fresh TLS 1.3 handshake

The client offers supported parameters and a key share. The server chooses parameters and sends its share. Both derive handshake keys. The server sends its certificate chain and signs handshake context. The client checks the chain against its trust anchors, the requested hostname, the validity interval and the handshake proof. Finished messages authenticate the transcript. Application data uses negotiated traffic keys.

A gateway that terminates TLS can read the request. A protected gateway-to-service hop requires its own secure configuration. A certificate for the gateway gives the buyer no permission to modify someone else’s cart.

### Diagnose a rollout

If only one region fails after renewal, compare the served names, expiry and intermediate certificates across endpoints. Check client time and the name requested during negotiation. Monitor the certificate actually served. A replacement file on disk might never have been loaded.

## A certificate renewal reaches only one gateway

The cinema uses two gateways for tickets.example. Both route to the same seat service. A buyer resolves the hostname, connects to a gateway and checks the identity it presents before sending the booking details.

1. Gateway A loads the renewed certificate. Gateway B still serves the previous one.
2. At the old certificate’s expiry, new connections to B begin failing validation. Existing connections can continue carrying requests until the next handshake.
3. The application dashboard stays green because the rejected connections never deliver an HTTP request.
4. The operator checks the certificate actually presented by each gateway, removes the unhealthy endpoint from rotation if capacity permits, reloads the correct chain and verifies fresh connections before restoring traffic.

```mermaid
sequenceDiagram
    participant C as Browser
    participant G as Gateway
    participant S as Booking service
    C->>G: Start TLS for tickets.example
    G-->>C: Certificate chain and proof
    C->>C: Check trust, name and time
    C->>G: Encrypted booking request
    Note over G: Gateway can read the request
    G->>S: Separate protected connection
```

Assume 800 fresh connection attempts in a minute and a 75/25 split. If all 200 reaching B fail before HTTP, the backend can see 600 successful requests out of 600 received. The user-facing success fraction for these attempts is 600 / 800 = 75%. This calculation assumes one request per fresh connection and no retries. Measure existing connections separately.

**Trade-off.** Decrypting at a gateway permits routing by HTTP path. It also places the gateway inside the boundary where booking information is readable. Verify the upstream server on its own connection and keep sensitive fields out of logs.

## Try it yourself · Compare the gateway and application denominators

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline and uses only the standard library.

```python
attempts = {"A": 600, "B": 200}

def report(healthy):
    reached = sum(count for node, count in attempts.items() if node in healthy)
    return reached, reached / sum(attempts.values())

assert report({"A"}) == (600, 0.75)
for nodes in [{"A"}, {"A", "B"}]:
    count, fraction = report(nodes)
    print(count, f"{fraction:.0%}")
```

<details>
<summary>Expected output and what to change</summary>

```text
600 75%
800 100%
```

The second line models recovery after both gateways pass validation. Swap their traffic weights to see how routing affects the failure fraction. This is a counting model. It assumes the validation outcomes and performs no certificate checks itself.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/04-reverse-proxy/README.md).** Locate the client-to-proxy and proxy-to-inventory hops. The lab uses local HTTP. Mark the names and trust relationships you would have to configure to protect both hops in deployment.

## The parcel locker and its public name

Suppose the mobile app connects to parcels.example. A certificate associates a name with a public key. The client checks that name and the chain of signatures leading to a trusted root. During the handshake the server demonstrates control of the matching private key. The peers derive traffic keys for the encrypted conversation. A copy of the public certificate alone cannot complete the proof.

Follow the data one hop farther. If a gateway decrypts the request so it can route it, the gateway sees the parcel address. When it opens a second TLS connection to the sorting service, that second client-server pair establishes a new trust relationship. Draw a boundary around every place that can read the plaintext before deciding where sensitive fields may be logged.

**Make a prediction.** A certificate covers parcels.example, while a test app requests sorting.example at the same IP. Why can validation fail?

<details>
<summary>Compare your reasoning</summary>

The expected identity comes from the requested name. Sharing a machine or IP does not grant authority for every name on it. Check the configured hostname and the certificate’s covered names.

</details>

## Check your reasoning

A valid certificate covers api.example.org. A test client connects by IP and fails validation. What should change?

<details>
<summary>Worked solution</summary>

Use the intended DNS name with matching routing or provision a certificate with the correct IP identity where appropriate. Keep verification enabled.

</details>

## Interview follow-up

Why can early data be risky for a booking?

<details>
<summary>Compare your answer</summary>

TLS 1.3 early data may be replayed. Avoid accepting replay-sensitive operations in early data and enforce application-level deduplication.

</details>

## Design review

**Only newly connected phones fail. Which evidence would you collect first?**

<details>
<summary>Worked answer</summary>

Inspect handshake failures by endpoint, the certificate actually served and the requested name. A reused connection may never have seen the new configuration.

</details>

**Why can two clients disagree about the same server chain?**

<details>
<summary>Worked answer</summary>

Their trusted roots, clocks or available intermediate certificates may differ. Compare chain construction, time and expected hostname using normal validation. Fix the server chain or client configuration responsible for the difference.

</details>

## What to remember

Check identity at every protected hop. Monitor handshake outcomes alongside HTTP results so a failure before the application receives a request remains visible.

[Next lesson · HTTP/1.1, HTTP/2 and HTTP/3](05-http-1-1-http-2-and-http-3.md)

[Further reading · TLS 1.3](https://www.rfc-editor.org/rfc/rfc8446)
