# Server-Sent Events

[Previous lesson](10-websockets.md) · [Module index](README.md)

## What it means

**Server-Sent Events (SSE)** let a server deliver a sequence of text events to a client in one HTTP response that stays open. The server sends the response with the media type `text/event-stream`. In a browser, **EventSource** reads the stream, delivers complete events to the application and can reconnect after an interruption.

## Why it matters

When changes originate at the server, a client otherwise has to keep asking whether anything happened. A stream lets the server send each update when it is ready. The client can continue using ordinary HTTP requests for actions in the other direction.

## Apply the concept

**How can a browser follow a payment status change?**

In the event stream, a blank line ends each event. The browser can deliver that event to the page while the response stays open for later updates.

For a payment notification send an id field and a data field containing status, then finish with a blank line and flush. On reconnect the browser can supply Last-Event-ID. The server needs a retained history keyed by that ID to replay missed events. A proxy that buffers responses can make every layer appear healthy while users see updates only in batches.

## Watch an export job complete

A report may take a minute to generate. The user starts it with a POST. The browser then subscribes to a read-only progress stream. A server can send the following text in an HTTP response with media type text/event-stream. A blank line ends the event.

```text
id: 17
event: progress
data: {"rowsWritten":800}

id: 18
event: ready
data: {"reportId":"r41"}

```

A client listening for the named ready event may now enable the download button. If it reconnects after event 17, the server can replay event 18 from its history. Sending an ID labels an event. Retaining a durable mapping from the ID to that event makes replay possible.

**Make a prediction.** The browser opens the stream after the job already finished. What should it show?

<details>
<summary>Compare your reasoning</summary>

Read the durable job state or replay retained completion from a known position. Arrange the handover from snapshot to live events so completion cannot fall between them.

</details>

## Practice

A heartbeat arrives every 15 seconds but business updates appear every minute. What would you measure?

<details>
<summary>Worked answer</summary>

Timestamp the application write, gateway flush and client event callback for the same ID. Check buffering, compression and end-of-event delimiters before changing the heartbeat interval.

</details>

## Interview follow-up

When should the client fetch a snapshot?

<details>
<summary>Compare your reasoning</summary>

When its checkpoint predates retained history. Return a documented reset signal, replace local state with a snapshot and resume after that snapshot’s position.

</details>

[Primary reading](https://html.spec.whatwg.org/multipage/server-sent-events.html)
