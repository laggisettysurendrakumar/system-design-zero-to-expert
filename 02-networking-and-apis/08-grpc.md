# gRPC

[Previous lesson](07-graphql.md) · [Module index](README.md)

## What it means

**gRPC** is a framework for making remote procedure calls. A program calls a named method implemented by a service across the network. Both sides share a formal description of the methods and message types, commonly written using Protocol Buffers. A **unary** method has one request and one reply. A **streaming** method can exchange a sequence of messages in either or both directions.

## Why it matters

Services written in different languages need to agree on what they can send and receive. A shared contract can generate matching client and server code. Because a remote call crosses a network, its contract also needs rules for how long to wait, how to cancel and what a caller can infer from a missing reply.

## Apply the concept

**How should the hold service call inventory?**

A gRPC channel can carry many calls. Reusing a channel lets the booking service issue repeated inventory requests through the same client setup.

The checkout request has 300 ms left. Reserve 50 ms to finish its own response and give inventory at most 250 ms, accounting for elapsed time before dispatch. Propagate cancellation. A deadline can expire after inventory commits. Record a durable operation identifier so retries can reconcile that outcome.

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

[Primary reading](https://grpc.io/docs/what-is-grpc/core-concepts/)
