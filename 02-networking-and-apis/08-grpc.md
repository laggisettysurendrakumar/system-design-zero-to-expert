# gRPC

[Previous lesson](07-graphql.md) · [Module index](README.md)

**Design question** · How should the hold service call inventory?

Define a service and message types in a protocol buffer schema. Generated clients encode messages and invoke named methods. A unary call returns one response. Streaming methods permit sequences in one or both directions. A channel can carry many calls, making reuse valuable for repeated internal traffic.

## Follow the request

The checkout request has 300 ms left. Reserve 50 ms to finish its own response and give inventory at most 250 ms, accounting for elapsed time before dispatch. Propagate cancellation. A deadline can expire after inventory commits. Record a durable operation identifier so retries can reconcile that outcome.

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
