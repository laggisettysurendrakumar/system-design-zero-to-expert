# Forward Proxy

[Previous lesson](07-reverse-proxy.md) · [Module index](README.md) · [Next lesson](09-cdn-and-edge-computing.md)

## What it means

A **forward proxy** is an intermediary that makes outbound connections on behalf of clients. A browser, workstation, or network can be configured to send eligible traffic through it. A reverse proxy fronts the destination service instead.

## Why it matters

An organization may need a shared way to enforce outbound rules or see where applications connect. A forward proxy can centralize that policy, but it also adds a hop and may become a bottleneck or a point of failure.

## Everyday analogy

A company mailroom sends outgoing parcels on behalf of employees. This is the sender's intermediary, unlike the receiving company's front desk. But an encrypted envelope may prevent the mailroom from seeing the message, just as a tunnel can hide HTTP contents from an ordinary proxy.

## Follow a booking request

1. A ticketing company configures its back-office reconciliation application to use a forward proxy for outbound requests.
2. The application asks for a tunnel to the payment provider's HTTPS destination. With HTTP, the method used to request such a tunnel is called `CONNECT`.
3. If allowed, the proxy opens a connection to the destination and relays the encrypted bytes. In an ordinary passthrough tunnel it can see the requested destination, but not the encrypted HTTP path or body.
4. The payment provider sees a connection arriving from the organization's proxy network. The application still validates the provider's certificate and applies its own timeout.

## Worked example

A company routes 500 requests/s through a proxy. If its mean active transit time is 200 ms in stable operation, the average number of requests in flight is about 500 × 0.2 = 100. Short bursts, long downloads, or reuse of connections can change what resources this requires; monitor waits and active tunnels rather than choosing a socket limit from that average alone.

## Design tradeoffs and production signals

Use a forward proxy when an outbound control point is useful and clients can tolerate the extra dependency. A standard tunnel is not a content-inspection tool. Design redundancy, decide how unavailable policy enforcement should affect traffic, and monitor denials, connection setup latency, resolution failures, and saturation at the proxy. A destination allowlist should be explicit; the service still needs its own authentication and input rules.

## Practice

A forward proxy permits HTTPS tunnels to the payment provider. Can it tell whether a tunnel carried a refund request by reading the URL path?

<details>
<summary>Worked answer</summary>

Not in a normal encrypted tunnel. It knows the requested destination, but the path is inside the encrypted session. Use the application or provider's authorized audit logs to verify what operation occurred.

</details>

[Primary reading](https://www.rfc-editor.org/rfc/rfc9110.html)
