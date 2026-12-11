# Server-Sent Events

[Previous lesson](10-websockets.md) · [Module index](README.md)

**Design question** · How can a browser follow a payment status change?

Server-Sent Events (SSE) use an HTTP response with media type text/event-stream. The server emits text fields followed by a blank line. EventSource dispatches complete events and can reconnect. A client can send ordinary HTTP requests on a separate path.

## Follow the request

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
