# Distributed Systems Fundamentals

[Module index](README.md) · [Next lesson](02-strong-consistency.md)

## What it means

A **distributed system** uses several computers that exchange messages to provide one service. Each computer has its own state and view of events. A **partial failure** means one component or connection can fail while the rest remains alive.

## Why it matters

Spreading work across computers can improve capacity and reliability, but creates uncertainty. A client timeout tells you that a reply did not arrive, not whether a remote side effect happened.

## Everyday analogy

Two box offices share ticket information by phone. If a call drops, the caller cannot tell whether the other office never heard, finished the task, or is still working. Unlike people on a call, computers can use stable operation identifiers and durable records to resolve the uncertainty.

## Follow a booking request

1. The app sends a seat-hold request and a unique attempt ID to the booking service.
2. The service commits the hold, but a network interruption blocks the reply.
3. The app receives a timeout and asks for the outcome of the same attempt. It does not begin a new purchase.
4. The booking service reads the durable outcome and returns the already recorded hold or a truthful pending response.

## Worked example

If the visible request deadline is 500 ms and the database commits at 450 ms, a reply delayed by 100 ms misses the deadline. The server's result and the buyer's observation disagree temporarily, even though both components followed their rules. Use a consistent operation identity and outcome lookup to close that gap.

## Design tradeoffs and production signals

Keep distribution where it earns its complexity through scale, ownership, or fault isolation. Design deadlines, ownership and error semantics before adding machines. Measure full request traces, dependency deadlines, retries and availability by region. Test with delayed and lost messages rather than only clean crashes.

## Practice

A client times out after asking another service to charge a card. What outcome can the client safely infer?

<details>
<summary>Worked answer</summary>

Only that it did not receive a usable response in time. It cannot infer success or failure. Check by the original idempotency key or transaction reference before initiating another charge.

</details>

[Primary reading](https://www.allthingsdistributed.com/files/amazon-dynamo-sosp2007.pdf)
