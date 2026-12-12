# Layer 4 vs Layer 7 Load Balancers

[Previous lesson](01-load-balancing.md) · [Module index](README.md) · [Next lesson](03-round-robin.md)

**Learning objective.** Choose the point where traffic can be split and explain what an encrypted connection hides.

**Before you start.** Recall that HTTP requests can share a TCP connection and that TLS protects their contents.

## What it means

**Layer 4** load balancing routes network traffic using transport information such as addresses and ports. **Layer 7** load balancing understands an application protocol such as HTTP, so it can use information like the host, path, or headers. An HTTP **request** is one operation; several requests can share a **connection**.

## Why it matters

Choose the layer by asking what you must know to route correctly. Routing a raw TCP connection to any healthy server needs no HTTP context. Sending seat searches and reservations to different services requires a router that can tell those operations apart.

## Everyday analogy

A receptionist can send every call to one available extension without hearing the conversation. Another receptionist can listen to the request and route billing calls to a different team. Unlike the analogy, an HTTP-aware proxy does not have to inspect every byte of a request body to make a decision.

## Follow a booking request

1. A browser opens one encrypted connection and sends ten booking requests on it.
2. A typical Layer 4 TCP balancer selects one backend for that connection. It can pass encryption through and does not see the HTTP paths. All ten requests follow that connection.
3. A Layer 7 HTTP proxy can terminate TLS, meaning it decrypts the client-side traffic, and can route each request by path and policy. It can also encrypt the connection to the backend again.
4. The proxy might send `GET /shows` to the catalog service and `POST /holds` to the booking service. Long-lived upgraded streams typically stay on the chosen backend; routing a new request is not the same as moving a live stream.

## Worked example

Suppose server B is slow and the booking app has two peers. Under Layer 4, clients with existing connections to B may remain slow even after new connections are routed elsewhere. A Layer 7 proxy can route *new requests* away from B when policy and health signals allow. An in-flight reservation might still commit, so do not blindly retry a timed-out write. Backend logs and the original idempotency key can help resolve the outcome.

## Which decision can the cinema actually make?

An address and port can identify the cinema service. They cannot distinguish a poster download from a seat hold on the same encrypted connection. To route by path, the proxy must obtain the HTTP request, usually by ending client TLS there. A separate protected connection can carry the request onward. That adds certificate management and makes the proxy responsible for handling sensitive headers.

For ten simultaneous requests, assume two identical workers, one slot each and 40 ms per request. A single pinned connection needs ten waves of work, or 400 ms. Splitting evenly needs five waves, or 200 ms, before proxy overhead. If the ten requests must run sequentially because each depends on the previous answer, both designs still need ten waves.

**Online classes.** A school uses a custom encrypted desktop protocol for remote labs and HTTP for course pages. Give the desktop service a dedicated port with connection routing. On the web endpoint, route lecture images separately from quiz submissions. When a quiz worker fails, check the saved submission ID before offering a retry. An established desktop session instead needs reconnection and restoration of its saved workspace.

```mermaid
flowchart TD
  A[Incoming TLS connection] --> B{Who ends client TLS?}
  B -->|Backend| C[Select one TCP target]
  C --> D[All requests stay there]
  B -->|HTTP proxy| E{Request path?}
  E -->|Posters| F[Media pool]
  E -->|Holds| G[Booking pool]
  E -->|Unknown| H[Reject route]
```

## Experiment — Trace two long-lived connections

Predict the output, then save this as `demo.py` and run `python3 demo.py` with Python 3.

```python
connections = [9, 1]
for per_request in [False, True]:
    counts = [0, 0]
    for conn, size in enumerate(connections):
        for _ in range(size):
            target = sum(counts) % 2 if per_request else conn % 2
            counts[target] += 1
    print(counts)
```

Expected output

```text
[9, 1]
[5, 5]
```

The first policy alternates connections. The second alternates requests using the number already assigned. Try sizes 5 and 5. Equal counts alone cannot reveal which layer made the decision. This simulation omits TLS processing and assumes both workers are eligible for every request.

**[C# lab](../hands-on-labs/csharp/04-reverse-proxy/README.md)** — Trace the catalog and inventory paths through YARP. Identify the HTTP field used to distinguish them and predict the result for an unmatched path.

## Design tradeoffs and production signals

A Layer 7 proxy can add routing, request metrics, and policy, but becomes responsible for HTTP behavior, limits, and certificate handling. Layer 4 is a good fit for non-HTTP TCP or TLS passthrough where routing does not require HTTP fields. Measure connection counts and lifetimes for Layer 4, and route/backend latency, status codes, and upstream errors for Layer 7. Neither choice inherently guarantees a more even workload or lower latency.

## Practice

There are two open TCP connections. One carries 100 requests and the other carries one. A Layer 4 balancer routes one connection to each backend. Is traffic evenly shared?

<details>
<summary>Worked answer</summary>

Connections are balanced, requests are not: one backend sees 100 requests and the other one. HTTP-aware per-request balancing can help if both backends support the same operation, but you still need to measure work per request.

</details>

## Interview scenarios

1. A TCP router sends half of 100 connections to each worker. Each connection on A carries 20 requests and each on B carries two. What share reaches A?
2. The team requires end-to-end client TLS to the backend and path routing at the edge. What must change?

<details>
<summary>Worked answers</summary>

1. A handles 1,000 of 1,100 requests, about 91%. Compare requests per connection before increasing the connection pool.
2. An opaque TCP edge cannot read that path. Offer distinct ports or addresses chosen by the client, or agree to terminate TLS at a trusted HTTP proxy and protect the upstream hop separately.

</details>

## Key takeaways

Name the unit being assigned and the information visible where the assignment happens.

## References

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/load-balancing-overview)
