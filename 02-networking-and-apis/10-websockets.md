# WebSockets

[Previous lesson](09-api-gateway.md) · [Module index](README.md)

**Learning goal** · Recover a live seat map after a disconnect, suppress repeated events and identify missing updates.

**Before you begin** · A snapshot is a complete view at a known position. An event records one change after that position. Review TCP delivery before considering reconnects.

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

## Mira’s train loses coverage during ticket sales

The browser displays a snapshot of show S at position 105. The service gives each event a consecutive number within that show’s public seat stream. Other shows have separate sequences. For this exercise every subscriber sees all events in the selected stream.

1. Mira’s browser applies event 106, which marks A1 held, and saves the updated map together with position 106.
2. The connection drops. The service records 107 and 108. A new worker accepts the reconnect, checks Mira’s access to S and resumes after 106.
3. The worker first establishes a live subscription and buffers incoming events. It reads a consistent high-water mark of 108, the latest recorded position at that instant, and replays through 108.
4. Event 109 arrives while replay is running. The worker drains buffered entries in order, skipping anything already replayed. If history is missing, the client must replace its view with a fresh snapshot and a matching position.

```mermaid
sequenceDiagram
    participant M as Mira
    participant W as New worker
    participant L as Show event log
    M->>W: Resume S after 106
    W->>L: Subscribe and buffer new events
    W->>L: Read through current position 108
    L-->>W: History 107 and 108
    L-->>W: Live event 109 arrives
    W-->>M: Replay 107 and 108
    W-->>M: Deliver buffered 109
    M->>M: Save view and position 109
```

At 20 changes per second a 90-second interruption creates 1,800 missed events. At 200 bytes per event, replay carries 360,000 bytes before framing. If a full snapshot is 80,000 bytes, it may be cheaper after 400 events. A snapshot works for reconstructing current seat colors. An audit reader that needs each transition still requires the history.

A slow phone receiving 20 events per second but processing only 12 accumulates eight per second. A buffer of 240 events fills in 30 seconds. Bound memory and reconnect using a snapshot when needed. The final claim still belongs to the booking service, since another buyer can win before the browser redraws.

## Try it yourself · Find a gap before applying a later event

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
def consume(position, events):
    applied = []
    for number in events:
        if number <= position:
            continue
        if number != position + 1:
            return position, applied, "recover"
        applied.append(number)
        position = number
    return position, applied, "live"

first = consume(106, [106, 107, 109])
print(first)
second = consume(first[0], [107, 108, 109])
print(second)
assert first[1] + second[1] == [107, 108, 109]
```

<details>
<summary>Expected output and what to change</summary>

```text
(107, [107], 'recover')
(109, [108, 109], 'live')
```

The client stops at 107 because 108 is missing. Replaying from 107 supplies the missing event and safely repeats an old one. If a subscription filters out events, global sequence gaps can be legitimate. Use a stream-specific position or server-issued continuation token instead of assuming consecutive numbers.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/13-idempotent-consumer/README.md).** Inspect the consumer’s durable duplicate check. Compare it with the in-memory position above. Explain what would happen if a client saved position 109 but crashed before saving the corresponding seat map.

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

## Design review

**Can a heartbeat tell the buyer their seat is reserved?**

<details>
<summary>Worked answer</summary>

A heartbeat can indicate a responsive connection. Confirmation requires a committed claim from the booking authority. Reconcile an uncertain claim using its operation ID.

</details>

**Thousands of phones reconnect after a gateway restart. What keeps recovery manageable?**

<details>
<summary>Worked answer</summary>

Spread reconnections with randomized backoff, cap concurrent replays and compare snapshot cost with retained history. Track the age of the oldest undelivered event and the number of clients forced to resynchronize.

</details>

## What to remember

A connection carries messages while it lasts. A recoverable live view also needs a position, retained history or a snapshot, and an explicit handover to new events.

[Next lesson · Server-Sent Events](11-server-sent-events.md)

[Primary reading](https://www.rfc-editor.org/rfc/rfc6455)
