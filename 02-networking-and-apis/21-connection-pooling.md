# Connection pooling

[Previous lesson](20-api-security.md) · [Module index](README.md)

**Design question** · Why does a fast database query sometimes take half a second?

Opening a connection costs time and resources. A pool reuses established connections and queues borrowers when all are occupied. HTTP connection pools and database pools have separate limits and lifetimes. A queue waiting for a connection can be invisible in query execution timings.

## Follow the request

Eight workers each allow 30 database connections. The service could open 240 against a database limit of 200 before other services connect. Reserve 40 connections for other work. An initial cap of 20 per worker fits the remaining 160. Measure pool wait and transaction duration before raising limits. Release connections promptly, including on exceptions. Avoid holding one while awaiting a remote payment.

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
