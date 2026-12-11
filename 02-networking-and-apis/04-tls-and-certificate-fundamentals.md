# TLS and certificate fundamentals

[Previous reading](../02-networking-and-apis/03-http-and-https.md) · [Module](README.md)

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

```mermaid
flowchart LR
    A["Client trust store"] --> B["Gateway certificate"]
    B --> C["Protected HTTP exchange"]
```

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

[Further reading · TLS 1.3](https://www.rfc-editor.org/rfc/rfc8446)
