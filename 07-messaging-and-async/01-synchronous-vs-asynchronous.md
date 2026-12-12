# Synchronous vs Asynchronous Communication

[Module index](README.md) · [Next lesson](02-message-queues.md)

**Before you start.** Distinguish a request from the work it starts.

**Learning objective.** Separate what the buyer needs now from what can finish later.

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

## Decision walkthrough — Submit reservation

The cinema needs 120 ms to reserve A12, 300 ms to render a receipt and 180 ms to deliver email. Doing all three in sequence takes 600 ms. If recording receipt intent adds 10 ms inside the booking transaction, the customer can receive a confirmed booking ID after 130 ms. The receipt still needs processing. Expose its status and let a recovering worker resume by ID after an interruption.

```mermaid
flowchart TD
  A["Submit reservation"] --> B{"Booking and receipt intent committed?"}
  B -->|Yes| C["Return booking ID"]
  B -->|No| D["Look up original attempt"]
  D --> E{"Commit confirmed?"}
  E -->|Yes| C
  E -->|No| F["Show pending or failure"]
```

**A second domain.** A school accepts an assignment before grading it. A timestamped submission receipt is immediate evidence of acceptance. The grade becomes available later. A failed grader must not force students to submit again.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
steps = [120,300,180]
reply = steps[0]+10
print(sum(steps),reply,reply+sum(steps[1:]))
```

Expected output

```text
600 130 610
```

The faster response actually adds ten milliseconds to total sequential work in this example. Lab 14 separates the local commit from later publication. Include queue wait when estimating delivery time.

## Design tradeoffs and production signals

Keep synchronous paths short and give them deadlines. For async paths monitor backlog age, time to completion, failures and stuck work. Async I/O in program code is not automatically an async business interaction: an HTTP handler may use nonblocking I/O while its caller still waits for the result.

## Practice

Can the API send “your seat is booked” immediately after putting the booking command in a queue?

<details>
<summary>Worked answer</summary>

Only if the system actually already committed the seat claim under its booking rules. Otherwise say the request was accepted and provide a reliable way to check the outcome.

</details>

## Interview scenario

Can a queue acknowledgment justify displaying a confirmed booking?

<details>
<summary>Worked answer</summary>

Only if the booking decision itself was already committed. Otherwise return an accepted job identifier, expose progress and distinguish rejection from delayed completion.

</details>

## What to remember

Name the fact the reply confirms. Moving work off the request path changes waiting time and recovery obligations.

## Further reading and practice

[C# lab — transactional outbox](../hands-on-labs/csharp/14-transactional-outbox/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/async-request-reply)
