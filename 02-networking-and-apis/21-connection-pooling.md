# Connection pooling

[Previous lesson](20-api-security.md) · [Module index](README.md)

## What it means

**Connection pooling** means keeping a reusable set of network connections. Instead of opening and closing a physical connection for every operation, a caller borrows one and returns it when finished. A pool can limit concurrent use. If all usable connections are occupied, another caller may wait until one becomes available or a deadline expires.

## Why it matters

Creating connections costs time and consumes resources at both ends. Reuse avoids repeated setup, and a sensible limit helps protect the downstream service. Separating time spent waiting for a connection from time spent using it helps explain why an operation can feel slow even when the work itself is quick.

## Apply the concept

**Why does a fast database query sometimes take half a second?**

Eight workers each allow 30 database connections. The service could open 240 against a database limit of 200 before other services connect. Reserve 40 connections for other work. An initial cap of 20 per worker fits the remaining 160. Measure pool wait and transaction duration before raising limits. Release connections promptly, including on exceptions. Avoid holding one while awaiting a remote payment.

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

[Primary reading](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines)
