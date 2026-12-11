# WebSockets

[Previous lesson](09-api-gateway.md) · [Module index](README.md)

## What it means

A **WebSocket** is a protocol for exchanging messages in both directions over a connection that remains open. After the opening handshake, either endpoint can send a message as soon as it has something to say. The connection lasts until it closes or fails.

## Why it matters

Some interactions require both parties to send frequent, unpredictable updates. A persistent channel avoids starting a new request for each update. Applications must still decide what happens to messages sent while a client is offline and how a returning client catches up.

## Apply the concept

**How can buyers exchange live bid updates with the server?**

The server keeps connection state and typically routes events from a shared publisher to the process holding the socket. A new connection needs authentication and authorized subscription checks.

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

## A shared whiteboard after a train enters a tunnel

Alice draws a line. Her browser sends a drawing command over an open WebSocket. The whiteboard service checks membership, records the stroke and sends an event to Bob. Bob adds the event to his canvas. A socket can carry messages both ways without creating a fresh HTTP request for every stroke.

Alice disconnects after sending a stroke but before seeing acknowledgement. Give her command a stable client ID. When she reconnects, the service can recognize a repeated command, return its accepted event position and replay later events. Keep transient pointer movements separate from stored strokes. Missing a pointer sample usually matters less than losing a committed line.

**Make a prediction.** Bob is ten thousand pointer events behind. Which queued work can be reduced safely?

<details>
<summary>Compare your reasoning</summary>

Keep the newest pointer position per user if the product only displays current positions. Preserve durable drawing operations or recover them from a snapshot and log. Queue policy follows event meaning.

</details>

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
