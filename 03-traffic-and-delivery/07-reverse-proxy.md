# Reverse Proxy

[Previous lesson](06-ip-hashing.md) · [Module index](README.md) · [Next lesson](08-forward-proxy.md)

**Before you start.** Know that HTTP requests have a method and path and that a timeout ends a wait.

**Learning objective.** Trace a request across two connections and decide when a second attempt fits.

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

## Where did the 600 milliseconds go?

Start the clock when the cinema gateway receives the request. Reserve 40 ms for its own processing. Suppose waiting for a free upstream connection takes 70 ms and the first attempt consumes 300 ms. Only 190 ms remain for another attempt. A 30 ms pause reduces that to 160 ms. Giving each service a fresh 600 ms deadline can leave expensive work running after the browser gives up.

For a poster lookup that normally needs 120 ms, one more attempt may fit. For a seat hold, the upstream may have saved the hold just before the connection closed. Return an operation ID the client already knows, such as its original request key, and expose a status lookup. If the first attempt is still processing, show pending. A missing reply alone cannot tell you to release the seat.

**Parcel tracking.** One domain routes tracking reads to a replicated service and label purchases to a billing service. A tracking replica can be replaced on a failed read. For label purchases, save the purchase key and label ID together so a retry can retrieve the original label. Separate connection pools keep slow purchases from occupying every tracking slot, at the cost of idle slots when demand is uneven.

```mermaid
flowchart TD
  A[Public request] --> B{Matched route?}
  B -->|No| C[Return 404]
  B -->|Yes| D[Call upstream within deadline]
  D --> E{Reply arrived?}
  E -->|Yes| F[Relay result]
  E -->|No| G{Safe read and time left?}
  G -->|Yes| H[Try one alternate]
  G -->|No| I[Stop and reconcile uncertain writes]
```

## Experiment — Budget a second attempt

Predict the output, then save this as `demo.py` and run `python3 demo.py`.

```python
for queued in [70, 140]:
    left = 600 - 40 - queued - 300 - 30
    for method in ["GET", "POST"]:
        retry = method == "GET" and left >= 120
        print(queued, method, left, retry)
```

Expected output

```text
70 GET 160 True
70 POST 160 False
140 GET 90 False
140 POST 90 False
```

The model allows one repeat of a safe read and conservatively disables automatic writes. Increasing queue time by 70 ms removes the read opportunity. Even with 160 ms left, a slow read might fail. Set an actual deadline on that call and record its duration.

**[C# lab](../hands-on-labs/csharp/04-reverse-proxy/README.md)** — Trace the catalog and inventory routes to their local destinations. Identify where you would measure time waiting for an upstream separately from time inside its handler.

## Design tradeoffs and production signals

Route by business ownership, keep authorization at the service’s data boundary, and restrict which systems can call upstreams directly. A proxy that appends forwarding headers should replace or carefully validate untrusted values; downstream services should trust these headers only from configured proxies. Monitor proxy latency separately from upstream latency, plus upstream connection errors, timeouts by route, and per-backend response codes. Prefer redundant proxies and validate changes gradually.

## Practice

The proxy reports a timeout after a customer submits a hold. Does this prove that the backend never wrote it?

<details>
<summary>Worked answer</summary>

No. The proxy only knows it did not receive a response before its deadline. The application's record and the original attempt identifier are needed to determine the outcome.

</details>

## Interview scenarios

1. How much queue time can this policy tolerate and still try the read?
2. Users report a gateway timeout but the booking dashboard shows success. What evidence would you collect?

<details>
<summary>Worked answers</summary>

1. Subtract 40, 300, 30 and 120 from 600. The boundary is 110 ms with no extra margin. At 111 ms the policy declines.
2. Correlate the proxy request ID with the booking key, commit timestamp and upstream response time. A commit followed by a late response explains both observations. Return the recorded result on a verified lookup.

</details>

## Key takeaways

Track the remaining deadline across hops. Separate the question of whether a retry fits from whether repeating the operation is safe.

## References

[Primary reading](https://www.rfc-editor.org/rfc/rfc9110.html)
