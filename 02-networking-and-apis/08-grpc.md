# gRPC

[Previous lesson](07-graphql.md) · [Module index](README.md)

**Learning goal** · Budget a remote call, decide whether a retry can finish and recover an uncertain seat claim.

**Before you begin** · Review [HTTP versions](05-http-1-1-http-2-and-http-3.md). A deadline is the latest time a caller is willing to wait.

## What it means

**gRPC** is a framework for making remote procedure calls. A program calls a named method implemented by a service across the network. Both sides share a formal description of the methods and message types, commonly written using Protocol Buffers. A **unary** method has one request and one reply. A **streaming** method can exchange a sequence of messages in either or both directions.

## Why it matters

Services written in different languages need to agree on what they can send and receive. A shared contract can generate matching client and server code. Because a remote call crosses a network, its contract also needs rules for how long to wait, how to cancel and what a caller can infer from a missing reply.

## Apply the concept

**How should the hold service call inventory?**

A gRPC channel can carry many calls. Reusing a channel lets the booking service issue repeated inventory requests through the same client setup.

The checkout request has 300 ms left. Reserve 50 ms to finish its own response and give inventory at most 250 ms, accounting for elapsed time before dispatch. Propagate cancellation. A deadline can expire after inventory commits. Record a durable operation identifier so retries can reconcile that outcome.

## Spend one deadline across the entire checkout

A **stub** is a local object generated from the service contract. Calling its method serializes the request into bytes and sends it to another process. That familiar method-call syntax can hide two separate outcomes. The caller can stop waiting while the service continues working.

1. Mira submits a hold with operation key K. Checkout receives a 300 ms budget and reserves 50 ms for its response.
2. Checkout spends 40 ms checking the request. Inventory can now use at most 210 ms. Forward the remaining time so a downstream worker can stop unnecessary work.
3. Inventory takes 125 ms to return a temporary unavailable status. A retry policy proposes a 20 ms pause followed by an attempt needing at least 80 ms.
4. The remaining inventory budget is 300 − 50 − 40 − 125 = 85 ms. After the pause only 65 ms remains. Skip that retry and use the response budget to tell the client how to reconcile K.

```mermaid
sequenceDiagram
    participant M as Mira
    participant C as Checkout
    participant I as Inventory
    M->>C: Hold A1 with key K
    Note over C: 40 ms validation and 50 ms reserved
    C->>I: Claim with up to 210 ms left
    I-->>C: Unavailable after 125 ms
    Note over C: 85 ms left but retry needs 100 ms
    C-->>M: Return pending result for K
```

A **deadline exceeded** result can follow a committed write whose reply arrived late. A temporary **unavailable** result can also leave uncertainty. Before retrying a state change, establish that repeating it with the same key is safe. If the caller cancels, stop optional reads and release resources. Once a claim commits, cancellation alone cannot release it.

A read-only lookup with enough time left may justify another attempt. Bound attempts across the call chain. If checkout makes three attempts and each inventory call makes three downstream attempts, one user action can reach the database nine times. Assign retry ownership deliberately and observe both attempts and logical operations.

## Try it yourself · Decide whether another call fits

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
def retry_budget(elapsed, pause, minimum, safe):
    available = 300 - 50 - elapsed - pause
    if safe and available >= minimum:
        return available
    return 0

assert retry_budget(165, 20, 80, True) == 0
assert retry_budget(150, 20, 80, False) == 0
print([retry_budget(t, 20, 80, True) for t in (149, 150, 151)])
```

<details>
<summary>Expected output and what to change</summary>

```text
[81, 80, 0]
```

At elapsed time 150 ms the second call barely fits. At 151 ms the function declines it. Try reserving another 10 ms for scheduling and adjust the boundary. This arithmetic models a decision before dispatch. A real RPC also needs an enforced deadline and cancellation handling.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/19-opentelemetry-tracing/README.md).** Use the HTTP tracing lab to identify a parent request and downstream span. Apply the same budget calculation to the span timings. A nested span is already part of its parent’s elapsed time.

## Read a service contract before writing a client

A parcel tracker needs an internal address lookup. Here is the smallest useful shape of that contract. In a protocol buffer message, the numbers are stable identifiers for fields on the wire. Generated client and server code agree on those numbers.

```proto
syntax = "proto3";
service Directory {
  rpc Lookup (LookupRequest) returns (LookupReply);
}
message LookupRequest { string parcel_id = 1; }
message LookupReply { string depot_name = 1; }
```

Calling Lookup once and receiving one reply is a unary call. A dashboard that follows updates over time might use server streaming. In either case, decide how long the caller will wait and what happens when the deadline expires. A lookup is easier to retry than creating a parcel because it has no intended write effect.

**Make a prediction.** A new server adds a depot code. How do you let older clients keep reading the name?

<details>
<summary>Compare your reasoning</summary>

Add a new field with a fresh number. Preserve the original field’s number, type and meaning. Test an old client against a reply from the new server before rolling it out.

</details>

## Practice

A reply arrives after the caller deadline. Did the inventory transaction roll back?

<details>
<summary>Worked answer</summary>

Its outcome is unknown to the caller. Read by operation identifier or retry under the same key. Cancellation requires application cooperation and cannot reverse a completed transaction.

</details>

## Interview follow-up

How do you evolve a message safely?

<details>
<summary>Compare your reasoning</summary>

Add compatible fields and reserve numbers of removed fields. Reusing an old field number changes how old bytes are interpreted. Exercise both old-client/new-server and new-client/old-server combinations.

</details>

## Design review

**Would a streaming RPC make a single seat claim safer?**

<details>
<summary>Worked answer</summary>

Streaming helps when multiple messages belong to one ongoing exchange. A single claim still needs one clear decision and a durable operation identifier. A unary call is easier to reconcile here.

</details>

**What should the client do if inventory says K already exists?**

<details>
<summary>Worked answer</summary>

Read the original outcome using the same authorized identity and verify the request details match. A reused key for another seat is a conflict. A genuine replay should recover the previous claim and expiry.

</details>

## What to remember

A remote method consumes time from its caller’s budget. Check both time and repeatability before a retry, and preserve evidence of committed changes.

[Next lesson · API Gateway](09-api-gateway.md)

[Primary reading](https://grpc.io/docs/what-is-grpc/core-concepts/)
