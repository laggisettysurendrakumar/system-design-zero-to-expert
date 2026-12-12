# Connection pooling

[Previous lesson](20-api-security.md) · [Module index](README.md)

**Learning goal** · Calculate the connection budget across workers and separate database execution time from time waiting for a free connection.

**Before you begin** · Review [latency and throughput](../01-foundations/03-latency-and-throughput.md). A borrower holds a pooled connection until it returns it.

## What it means

**Connection pooling** means keeping a reusable set of network connections. Instead of opening and closing a physical connection for every operation, a caller borrows one and returns it when finished. A pool can limit concurrent use. If all usable connections are occupied, another caller may wait until one becomes available or a deadline expires.

## Why it matters

Creating connections costs time and consumes resources at both ends. Reuse avoids repeated setup, and a sensible limit helps protect the downstream service. Separating time spent waiting for a connection from time spent using it helps explain why an operation can feel slow even when the work itself is quick.

## Apply the concept

**Why does a fast database query sometimes take half a second?**

Eight workers each allow 30 database connections. The service could open 240 against a database limit of 200 before other services connect. Reserve 40 connections for other work. An initial cap of 20 per worker fits the remaining 160. Measure pool wait and transaction duration before raising limits. Release connections promptly, including on exceptions. Avoid holding one while awaiting a remote payment.

## A receipt email slows the next booking

The cinema’s checkout service writes a hold and sends an email. A developer keeps the database connection open through both operations. Assume a pool with ten connections and a workload of 100 checkouts per second.

1. Database work takes 20 ms. The email provider adds another 100 ms. Each checkout holds a connection for 120 ms even though the database finishes early.
2. At 100 arrivals per second that would require an average of 100 × 0.120 = 12 occupied connections to keep up. The pool can lend only ten.
3. Ten connections at 120 ms each give an ideal upper bound of about 83.3 completions per second. Under sustained arrivals the queue grows by roughly 16.7 requests per second before timeouts.
4. Commit the hold and a durable email instruction together, then release the connection. A worker can deliver the email later. If the revised database work takes 25 ms, the checkout path now needs an average of 2.5 connections under stable demand. Budget the worker’s own database use separately.

```mermaid
sequenceDiagram
    participant C as Checkout
    participant P as Database pool
    participant D as Database
    participant W as Mail worker
    C->>P: Borrow connection
    P-->>C: Connection available
    C->>D: Commit hold and email instruction
    D-->>C: Saved
    C->>P: Return connection
    C-->>W: Work available through stored instruction
    W->>W: Deliver with bounded retries
```

Moving delivery out of the request changes the promise. A successful response now means the hold is saved and the email is queued. Track oldest undelivered instruction, duplicate handling and retry exhaustion. If immediate email is required, still release the completed database transaction before contacting the provider.

**Rollout trap.** Eight workers with pools of 20 fit a 160-connection application budget exactly. Two temporary replacement workers raise the theoretical maximum to 200. Cap each at 16 for that overlap or reduce simultaneous replacements, then test acquisition latency. Pool maxima are limits, so actual usage depends on traffic and how many independent pools each process creates.

## Try it yourself · Calculate required occupancy and detect overload

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
def estimate(rate, hold_ms, size):
    demand = rate * hold_ms / 1000
    ceiling = size * 1000 / hold_ms
    return round(demand, 2), round(ceiling, 1)

for duration in (120, 25):
    print(estimate(100, duration, 10))
assert estimate(100, 120, 10)[0] > 10
assert estimate(100, 25, 10)[0] < 10
```

<details>
<summary>Expected output and what to change</summary>

```text
(12.0, 83.3)
(2.5, 400.0)
```

Each pair gives required average occupancy and idealized throughput ceiling. The first row represents unmet demand. Observed occupied connections cannot exceed ten in this pool. Try 400 requests per second at 25 ms. At the theoretical ceiling even small variations can create a queue.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/14-transactional-outbox/README.md).** Locate the write that saves an event alongside the business change. Trace the relay separately and identify which operations must borrow a connection and which can run after release.

## Find the missing time in an invoice service

A pool is a set of connections that can be borrowed, used and returned. Suppose it has two connections. Requests A and B each borrow one at time 0. A finishes its query at 10 ms but keeps its connection while generating a PDF until 110 ms. B returns its connection at 80 ms. Request C arrives at 20 ms and takes the next available connection at 80 ms. C spent 60 ms waiting before executing any SQL.

If A releases its connection just after reading its data at 10 ms, C can borrow one immediately at 20 ms. This change helps only if PDF generation needs no further reads in the same transaction. First decide whether the invoice needs a consistent snapshot and materialize the required data before releasing the connection.

**Make a prediction.** The SQL dashboard reports 5 ms for C and the API trace reports 65 ms. Are the instruments inconsistent?

<details>
<summary>Compare your reasoning</summary>

Both can be correct. Mark the pool-acquisition interval separately from command execution. Measure connection hold time too, since it can exceed SQL time by a wide margin.

</details>

## Practice

At 400 database operations per second, mean checkout-to-return time grows from 50 to 400 ms. Estimate occupied connections.

<details>
<summary>Worked answer</summary>

In stable operation, rate times mean hold time grows from 20 to 160. The second case uses the entire nominal budget on average, leaving little room for bursts. A growing queue invalidates a steady-state estimate.

</details>

## Interview follow-up

How does .NET HTTP client lifetime affect routing after a DNS change?

<details>
<summary>Compare your reasoning</summary>

A reusable handler can continue using an existing connection. Configure an appropriate pooled connection lifetime or managed handler rotation so new connections resolve endpoints again. Measure churn and update delay together.

</details>

## Design review

**Should increasing the pool be the first response to timeouts?**

<details>
<summary>Worked answer</summary>

Inspect checkout-to-return duration, database saturation and the number of independent pools. A bigger pool can amplify lock contention. If most time is spent outside SQL, shorten the borrowing period first.

</details>

**How does this change for an HTTP/2 client?**

<details>
<summary>Worked answer</summary>

One transport connection can carry several concurrent streams. Count active streams and queued requests as well as sockets. The one-connection-per-borrower arithmetic here assumes exclusive database checkout.

</details>

## What to remember

Measure acquisition, execution and total hold time separately. Count every pool during a rollout and reserve capacity for recovery.

[Continue to Networking design review](assessment.md)

[Primary reading](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines)
