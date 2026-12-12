# Forward Proxy

[Previous lesson](07-reverse-proxy.md) · [Module index](README.md) · [Next lesson](09-cdn-and-edge-computing.md)

**Before you start.** Understand the difference between a client opening a connection and a service accepting it.

**Learning objective.** Locate an outbound failure and estimate how many requests are active at once.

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

## Separate the tunnel from the payment request

A reconciliation job checks yesterday’s cinema payments. First it asks the proxy to establish a tunnel. A refusal here means the payment provider has received no payment lookup through this attempt. After the tunnel opens, the client establishes TLS with the provider. Only then does it send the encrypted lookup. A provider error at that point belongs to a different stage. Record the stage and elapsed time so the operator knows which team to contact.

Suppose 450 short lookups per second each take 100 ms on average and 50 statement downloads per second each take two seconds. The lookups occupy 45 active requests and downloads occupy 100. Just 10% of arrivals account for roughly 69% of active work. Reserving some capacity for lookups protects them during a reporting rush, but unused reservations can slow downloads.

**University library.** A campus client downloads journals through an outbound proxy. If the proxy is down, pause background downloads and reconnect gradually through an approved replacement. If the publisher declines access after a successful tunnel, investigate the subscription. Replacing the proxy will not renew it.

```mermaid
flowchart TD
  A[Finance client] --> B{Tunnel accepted?}
  B -->|No| C[Review proxy response]
  B -->|Yes| D{Provider TLS established?}
  D -->|No| E[Stop before sending lookup]
  D -->|Yes| F[Send encrypted lookup]
  F --> G{Result received?}
  G -->|Yes| H[Record provider result]
  G -->|No| I[Resume from saved checkpoint]
```

## Experiment — Count overlapping requests

Predict the output, then save this as `demo.py` and run `python3 demo.py`.

```python
for duration in [2, 5]:
    ends = []
    counts = []
    for tick in range(7):
        ends = [end for end in ends if end > tick]
        ends.extend([tick + duration] * 3)
        counts.append(len(ends))
    print(counts)
```

Expected output

```text
[3, 6, 6, 6, 6, 6, 6]
[3, 6, 9, 12, 15, 15, 15]
```

Three requests arrive at each tick. A request ending at the tick leaves before new work starts. Increasing duration from two to five ticks raises steady concurrency from six to fifteen with identical arrivals. This counts requests. Several requests may share a tunnel and an idle tunnel may stay open.

**[C# lab](../hands-on-labs/csharp/04-reverse-proxy/README.md)** — Use this reverse proxy as a comparison. Identify who configures the upstream destinations. Sketch the change in responsibility when the finance client instead asks an outbound proxy for a provider tunnel.

## Design tradeoffs and production signals

Use a forward proxy when an outbound control point is useful and clients can tolerate the extra dependency. A standard tunnel is not a content-inspection tool. Design redundancy, decide how unavailable policy enforcement should affect traffic, and monitor denials, connection setup latency, resolution failures, and saturation at the proxy. A destination allowlist should be explicit; the service still needs its own authentication and input rules.

## Practice

A forward proxy permits HTTPS tunnels to the payment provider. Can it tell whether a tunnel carried a refund request by reading the URL path?

<details>
<summary>Worked answer</summary>

Not in a normal encrypted tunnel. It knows the requested destination, but the path is inside the encrypted session. Use the application or provider's authorized audit logs to verify what operation occurred.

</details>

## Interview scenarios

1. Statement downloads slow to four seconds. How many active requests should you expect in steady state?
2. A provider sees no HTTP calls during an outage. Does that prove the proxy refused them?

<details>
<summary>Worked answers</summary>

1. Downloads occupy 50 × 4 = 200 requests. Add 45 lookups for 245. If the system cannot sustain that concurrency, queues or rejections invalidate the steady-state assumption.
2. No. Check tunnel establishment, client TLS completion and the application send step separately. A tunnel can open successfully while the client fails before transmitting HTTP.

</details>

## Key takeaways

A forward proxy acts for the caller. Diagnose each stage separately and size for the time each traffic class stays active.

## References

[Primary reading](https://www.rfc-editor.org/rfc/rfc9110.html)
