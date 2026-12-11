# Reverse Proxy

[Previous lesson](06-ip-hashing.md) · [Module index](README.md) · [Next lesson](08-forward-proxy.md)

## What it means

A **reverse proxy** receives requests on behalf of one or more services and forwards them to an internal destination. To a customer it looks like the service's front door. The **upstream** is the server the proxy contacts to do the work.

## Why it matters

Clients can use one public address while backend addresses and service ownership change. That front door can also handle HTTPS certificates, route paths, or apply a common deadline. A reverse proxy doesn't have to balance across multiple servers; it can forward to just one.

## Everyday analogy

A theatre's box office accepts public requests and passes each one to the right staff member. Customers can't see the internal desks. But a proxy doesn't necessarily understand the business rules the people behind a box office would know.

## Follow a booking request

1. A browser sends `POST /holds` to the public booking domain.
2. The reverse proxy accepts the public HTTPS connection, selects the upstream for `/holds`, and starts a separate upstream connection or uses an idle one.
3. The booking service checks permissions and seat state, records the hold, and returns its reply through the proxy.
4. If the upstream exceeds the proxy's deadline, a gateway timeout can reach the browser even though the hold was committed. An outcome lookup or a retry with the same idempotency key can resolve uncertainty.

## Worked example

Suppose the public deadline is 600 ms and the proxy budgets 40 ms for its own work. All upstream work, including any allowed retry and queues, must fit in the remaining 560 ms. Two full 400 ms upstream attempts cannot fit. Forward the remaining deadline where possible, and retry a reservation only when the operation is designed to handle repetition.

## Design tradeoffs and production signals

Route by business ownership, keep authorization at the service’s data boundary, and restrict which systems can call upstreams directly. A proxy that appends forwarding headers should replace or carefully validate untrusted values; downstream services should trust these headers only from configured proxies. Monitor proxy latency separately from upstream latency, plus upstream connection errors, timeouts by route, and per-backend response codes. Prefer redundant proxies and validate changes gradually.

## Practice

The proxy reports a timeout after a customer submits a hold. Does this prove that the backend never wrote it?

<details>
<summary>Worked answer</summary>

No. The proxy only knows it did not receive a response before its deadline. The application's record and the original attempt identifier are needed to determine the outcome.

</details>

[Primary reading](https://www.rfc-editor.org/rfc/rfc9110.html)
