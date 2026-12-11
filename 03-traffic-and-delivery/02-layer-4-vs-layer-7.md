# Layer 4 vs Layer 7 Load Balancers

[Previous lesson](01-load-balancing.md) · [Module index](README.md) · [Next lesson](03-round-robin.md)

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

## Design tradeoffs and production signals

A Layer 7 proxy can add routing, request metrics, and policy, but becomes responsible for HTTP behavior, limits, and certificate handling. Layer 4 is a good fit for non-HTTP TCP or TLS passthrough where routing does not require HTTP fields. Measure connection counts and lifetimes for Layer 4, and route/backend latency, status codes, and upstream errors for Layer 7. Neither choice inherently guarantees a more even workload or lower latency.

## Practice

There are two open TCP connections. One carries 100 requests and the other carries one. A Layer 4 balancer routes one connection to each backend. Is traffic evenly shared?

<details>
<summary>Worked answer</summary>

Connections are balanced, requests are not: one backend sees 100 requests and the other one. HTTP-aware per-request balancing can help if both backends support the same operation, but you still need to measure work per request.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/load-balancing-overview)
