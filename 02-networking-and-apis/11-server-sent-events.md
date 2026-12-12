# Server-Sent Events

[Previous lesson](10-websockets.md) · [Module index](README.md)

**Learning goal** · Recover a payment screen after a dropped stream and decide when a fresh snapshot is safer than replay.

**Before you begin** · Review HTTP responses and the [WebSocket reconnect example](10-websockets.md). A snapshot is the complete state at a known revision.

## What it means

**Server-Sent Events (SSE)** let a server deliver a sequence of text events to a client in one HTTP response that stays open. The server sends the response with the media type `text/event-stream`. In a browser, **EventSource** reads the stream, delivers complete events to the application and can reconnect after an interruption.

## Why it matters

When changes originate at the server, a client otherwise has to keep asking whether anything happened. A stream lets the server send each update when it is ready. The client can continue using ordinary HTTP requests for actions in the other direction.

## Apply the concept

**How can a browser follow a payment status change?**

In the event stream, a blank line ends each event. The browser can deliver that event to the page while the response stays open for later updates.

For a payment notification send an id field and a data field containing status, then finish with a blank line and flush. On reconnect the browser can supply Last-Event-ID. The server needs a retained history keyed by that ID to replay missed events. A proxy that buffers responses can make every layer appear healthy while users see updates only in batches.

## Mira sees “pending” after her payment clears

Imagine a cinema whose payment service has already saved the result. The browser may still be displaying an earlier version. Separate the durable booking record from the stream that carries news of a change.

1. Mira opens her authenticated booking page. The server checks that she owns booking H7 and returns its current state, pending at revision 41.
2. Her browser subscribes to changes after 41. The server can read retained changes and follow new ones from the same ordered history. This closes the gap between fetching the page and opening the stream.
3. The service commits the paid state at 42. The connection breaks before Mira receives the complete event. On automatic reconnect the same EventSource can send the last event ID it processed. For an initial connection with no such ID, the application supplies the starting revision from the snapshot.
4. The server checks access again. If 42 is retained it replays the update. If history has expired, it sends a reset instruction defined by the application. The page then reloads the current booking and resumes from its revision.

```mermaid
sequenceDiagram
    participant M as Booking page
    participant S as Stream service
    participant L as Booking history
    M->>S: Follow H7 after 41
    L-->>S: Paid at revision 42
    S--xM: Connection interrupted
    M->>S: Resume after 41
    S->>L: Read later revisions
    L-->>S: Paid at 42
    S-->>M: Deliver event 42
    M->>M: Replace pending status
```

The browser’s last event ID records stream progress. It cannot certify that the page finished saving or displaying the update. On a full reload, fetch the current booking again. A repeated paid event should update the same screen. Only the payment workflow may initiate a charge.

**Size the stream.** With 3,000 open pages and one 20-byte heartbeat comment per page every 15 seconds, the mean heartbeat payload is 3,000 × 20 / 15 = 4,000 bytes/s. That excludes headers, encryption and actual updates. A shorter heartbeat may keep an idle intermediary from closing a connection, but increases write volume. Compare time of commit, server flush and browser receipt before blaming the payment service for a stale screen.

## Try it yourself · Choose replay or snapshot

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
def resume(last, current, history):
    if last > current:
        return "snapshot"
    needed = list(range(last + 1, current + 1))
    if any(revision not in history for revision in needed):
        return "snapshot"
    return [history[revision] for revision in needed]

events = {42: "paid", 43: "ticket ready"}
print(resume(41, 43, events))
print(resume(40, 43, events))
assert resume(43, 43, events) == []
```

<details>
<summary>Expected output and what to change</summary>

```text
['paid', 'ticket ready']
snapshot
```

The second client needs revision 41, which has expired. Remove revision 42 and predict the first client’s result. This exercise assumes consecutive numbers for a single booking. Real SSE identifiers can be opaque strings. A production service can check a retention boundary and page through history instead of building an unbounded list.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/14-transactional-outbox/README.md).** Find where a business change and its outgoing message are saved together. Explain how a relay could supply a booking feed, and why a separate retention policy is needed once published messages are removed.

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

## Design review

**The browser receives an event twice. How should the page respond?**

<details>
<summary>Worked answer</summary>

Use the booking identity and its revision to apply only newer state. If a stream carries several bookings, track revisions within their own histories. Avoid triggering a second business action from a display update.

</details>

**When would you choose a simple status read instead?**

<details>
<summary>Worked answer</summary>

A user who opens a receipt once after completion needs one fresh answer. A persistent connection makes more sense while the user waits for an unpredictable change and timely delivery matters.

</details>

## What to remember

A stream makes an update visible. Durable state, a clearly defined resume position and a snapshot fallback let the page recover after interruption.

[Next lesson · Long Polling](12-long-polling.md)

[Primary reading](https://html.spec.whatwg.org/multipage/server-sent-events.html)
