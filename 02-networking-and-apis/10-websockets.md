# WebSockets

[Previous lesson](09-api-gateway.md) · [Module index](README.md)

**Design question** · How can buyers exchange live bid updates with the server?

After a successful handshake a WebSocket permits either peer to send messages over a persistent connection. The server keeps connection state and typically routes events from a shared publisher to the process holding the socket. A new connection needs authentication and authorized subscription checks.

## Follow the request

A client applies event 105 and loses connectivity. While it reconnects, another worker sends events 106–109. Supply a last-applied position during reconnect. Replay retained events, then join live delivery without a gap. If history expired, fetch a consistent snapshot and resume from its position. Bound each subscriber buffer so one slow phone cannot exhaust worker memory.

```mermaid
flowchart TD
    A[Reconnect with last applied position] --> B{History retained?}
    B -->|Yes| C[Replay later events]
    B -->|No| D[Read snapshot and position]
    C --> E[Resume live delivery]
    D --> F[Catch up after snapshot]
    F --> E
```

## Practice

A client reconnects to another worker and receives 105 again. How should it apply the event?

<details>
<summary>Worked answer</summary>

Compare a stable event ID or stream position with its durable checkpoint. Ignore a duplicate in the same stream. A position from a different room cannot establish order here.

</details>

## Interview follow-up

How do you detect a healthy TCP connection with an unusably slow reader?

<details>
<summary>Compare your reasoning</summary>

Monitor send backlog and oldest unsent message age. Disconnect or coalesce replaceable updates when a documented bound is reached.

</details>

[Primary reading](https://www.rfc-editor.org/rfc/rfc6455)
