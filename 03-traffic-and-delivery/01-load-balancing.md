# Load Balancing

[Module index](README.md) · [Next lesson](02-layer-4-vs-layer-7.md)

**Learning objective.** Calculate how much demand survives a server loss and decide when to turn work away.

**Before you start.** Know how to convert requests per second into a count over time.

## What it means

A **load balancer** is a front door that chooses which of several servers handles incoming work. A **backend** is one of the servers behind that door. The front door gives clients one stable address even when the set of backends changes.

## Why it matters

A booking site might do fine with one server on an ordinary Tuesday, then fall behind when a concert goes on sale. Sharing work among healthy servers can increase capacity and keep serving when a server fails. It cannot create more database capacity or make competing writes correct.

## Everyday analogy

Think of a cinema attendant directing each guest to an open counter. This helps while the counters can serve independently. If every counter needs the same slow ticket printer, another counter won't speed up printing.

## Follow a booking request

1. A customer sends a seat reservation to the booking service's public address.
2. The balancer chooses a backend that is ready to serve requests. Depending on the type of balancer, that decision may be made per connection or per HTTP request.
3. The backend asks the database to reserve the seat. A database transaction or constraint protects against selling it twice, even if competing requests went to different backends.
4. If the reply is lost, the customer cannot tell whether the reservation succeeded. A retry should use the same **idempotency key**, a unique identifier that lets the server recognize the same booking attempt and return its existing outcome.

## Worked example

Three identical backends can each handle 200 requests a second at the target response time. With one down, the remaining capacity is 400 requests a second under those same conditions. At 450 requests a second, redistributing evenly still sends about 225 to each. For a short burst, a bounded queue can buy time. For sustained traffic, scale, reduce optional work, or reject excess traffic before waits snowball.

## How long can a cinema hide an outage?

At the premiere, the team allows 100 waiting requests. Each second that a server is offline adds 50 more than the survivors can handle. Two seconds exhaust the buffer. A customer at the back then waits roughly 100 / 400 = 0.25 seconds just to start service under steady first-in, first-out processing. If the entire response budget is 200 ms, even that small queue is too long.

A readiness check asks whether a server should receive new work. A server can be alive while it loads the seating plan. Keep it out of rotation until ready, then ramp up gradually. During a planned restart, stop new assignments first and allow existing requests to finish. Record any uncertain reservations for lookup by booking key.

**Parcel sorting.** Four scanners read 80 parcels per minute each, but the common conveyor carries 220. Losing one scanner leaves 240 scans per minute. Losing a second drops throughput to 160. At an arrival rate of 200, the first loss is invisible in the dispatch count. Track available scanners too, or the next failure will be a surprise.

```mermaid
flowchart TD
  A[New reservation] --> B{Ready capacity?}
  B -->|Yes| C[Try atomic seat claim]
  B -->|No| D{Room within deadline?}
  D -->|Yes| E[Wait briefly]
  E --> B
  D -->|No| F[Reject before writing]
  C --> G{Reply received?}
  G -->|No| H[Look up booking key]
  G -->|Yes| I[Show result]
```

## Experiment — Lose a server for three seconds

Predict the output, then save this as `demo.py` and run `python3 demo.py` with Python 3.

```python
waiting = 0
for servers in [3, 2, 2, 2, 3]:
    excess = max(0, waiting + 450 - servers * 200)
    waiting = min(100, excess)
    print(servers, waiting, excess - waiting)
```

Expected output

```text
3 0 0
2 50 0
2 100 0
2 100 50
3 0 0
```

Read each row as ready servers, requests still waiting and requests turned away this second. On recovery, 600 slots cover 450 arrivals and 100 queued requests. Try changing the queue limit to 50. Rejection starts one second earlier. The model counts whole seconds and cannot predict individual timeouts.

**[C# lab](../hands-on-labs/csharp/03-nginx-load-balancing/README.md)** — Find the check that stops backend B. Explain why a successful call to A proves reachability but says little about surviving peak demand.

## Design tradeoffs and production signals

Use a balancer when several backends can safely serve the same work. Where possible, keep session state in a shared store rather than on one backend. Provide redundant front doors, remove unhealthy targets, and let targets finish in-flight work before a planned shutdown. Track traffic, errors, and 95th-percentile latency (the time at or below which 95% of requests finish) by backend. If all backends slow down together, check shared dependencies before replacing servers.

## Practice

Traffic is 350 requests/s. Two surviving app servers can handle 200 requests/s each, but their shared database can process only 250 booking writes/s. Can routing alone sustain the traffic if every request writes?

<details>
<summary>Worked answer</summary>

No. The app tier has enough capacity, but the database limits booking throughput to roughly 250 writes/s. Reduce the write load or improve database throughput. If you queue excess work, keep the queue bounded and make the wait visible.

</details>

## Interview scenarios

1. How many 200-request/s servers cover 450 requests/s after one loss?
2. All servers report healthy but bookings time out. What would you inspect first?

<details>
<summary>Worked answers</summary>

1. Round 450 / 200 up to three healthy servers and add one spare. Four covers this simplified target if traffic spreads evenly and dependencies keep up.
2. Compare queue time with database wait time for the same slow requests. If seat locks dominate, limit competing writes per show and measure lock waits again before expanding the app pool.

</details>

## Key takeaways

Size for the surviving pool. Choose a queue limit from the time customers can afford to wait.

## References

[Primary reading](https://sre.google/sre-book/handling-overload/)
