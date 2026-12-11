# Synchronous vs Asynchronous Communication

[Module index](README.md) · [Next lesson](02-message-queues.md)

## What it means

In **synchronous communication**, the caller waits for an answer before continuing that operation. In **asynchronous communication**, the caller submits work or an event and continues without waiting for the final outcome. It may still wait briefly for an acknowledgement that the work was accepted.

## Why it matters

Waiting is appropriate when the result determines what the customer can do next. Work such as email delivery can happen later. Async can remove a dependency from the immediate response, but it adds a gap between “accepted” and “done.”

## Everyday analogy

Buying a ticket at a window requires an answer before you leave with a seat. Dropping off a form for later processing gets you a receipt, not an approval. The receipt must say what was accepted and how to check the result.

## Follow a booking request

1. The app sends a seat hold and waits for a definitive hold result or a truthful timeout.
2. After committing, the service records a durable event for emailing the confirmation.
3. A worker sends the email later, with retries and duplicate handling. The API can return the booking without waiting for email.
4. For an intentionally asynchronous booking operation, return an operation ID and a status page rather than representing acceptance as full booking success.

## Worked example

A booking database takes 70 ms, and an email vendor sometimes takes 2 seconds. If email is synchronous, the slow vendor adds its wait to confirmation. Moving email to a durable background workflow removes that wait from the critical response, but the delay before delivery still needs a customer-facing expectation and monitoring.

## Design tradeoffs and production signals

Keep synchronous paths short and give them deadlines. For async paths monitor backlog age, time to completion, failures and stuck work. Async I/O in program code is not automatically an async business interaction: an HTTP handler may use nonblocking I/O while its caller still waits for the result.

## Practice

Can the API send “your seat is booked” immediately after putting the booking command in a queue?

<details>
<summary>Worked answer</summary>

Only if the system actually already committed the seat claim under its booking rules. Otherwise say the request was accepted and provide a reliable way to check the outcome.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/async-request-reply)
