# Server-Sent Events

[Previous lesson](10-websockets.md) · [Module index](README.md)

**Design question** · How can a browser follow a payment status change?

Server-Sent Events (SSE) use an HTTP response with media type text/event-stream. The server emits text fields followed by a blank line. EventSource dispatches complete events and can reconnect. A client can send ordinary HTTP requests on a separate path.

## Follow the request

For a payment notification send an id field and a data field containing status, then finish with a blank line and flush. On reconnect the browser can supply Last-Event-ID. The server needs a retained history keyed by that ID to replay missed events. A proxy that buffers responses can make every layer appear healthy while users see updates only in batches.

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
