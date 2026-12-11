# Load Balancing

[Module index](README.md) · [Next lesson](02-layer-4-vs-layer-7.md)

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

## Design tradeoffs and production signals

Use a balancer when several backends can safely serve the same work. Where possible, keep session state in a shared store rather than on one backend. Provide redundant front doors, remove unhealthy targets, and let targets finish in-flight work before a planned shutdown. Track traffic, errors, and 95th-percentile latency (the time at or below which 95% of requests finish) by backend. If all backends slow down together, check shared dependencies before replacing servers.

## Practice

Traffic is 350 requests/s. Two surviving app servers can handle 200 requests/s each, but their shared database can process only 250 booking writes/s. Can routing alone sustain the traffic if every request writes?

<details>
<summary>Worked answer</summary>

No. The app tier has enough capacity, but the database limits booking throughput to roughly 250 writes/s. Reduce the write load or improve database throughput. If you queue excess work, keep the queue bounded and make the wait visible.

</details>

[Primary reading](https://sre.google/sre-book/handling-overload/)
