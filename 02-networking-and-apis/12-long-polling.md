# Long Polling

[Previous lesson](11-server-sent-events.md) · [Module index](README.md)

**Learning goal** · Trace a held request across a timeout, close a missed-update race and estimate waiting capacity.

**Before you begin** · Review the difference between a request and a connection in [HTTP and HTTPS](03-http-and-https.md). A cursor marks work the client has already applied.

## What it means

**Long polling** is a way to wait for updates using ordinary HTTP. The client opens a request. If a change is ready, the server answers immediately. Otherwise it waits for a change or a time limit, then finishes the response. The client starts the next request and can include a **cursor**, a marker for the last update it processed.

## Why it matters

Checking at fixed intervals forces a choice between many empty requests and delayed updates. Holding one request open can reduce both when changes are infrequent. Each waiting client still occupies resources, and the application needs a way to retrieve events between requests.

## Apply the concept

**How can a client wait for updates using ordinary requests?**

Set a server wait of 20 seconds below an assumed 30-second proxy timeout. Return an empty page with the same cursor when no event arrives. Bind cursors to the caller’s authorized stream. A server must atomically coordinate subscription and backlog checks, or recheck after subscribing, to avoid missing an event in between.

## The last seat changes during a timeout

Mira’s phone last displayed seat-map update 80. It asks the cinema for later changes. The gateway closes quiet requests after 30 seconds, so the application waits at most 20 seconds. Assume the seat map has a retained event history.

1. At second 0 the server registers interest in changes for the show, then checks the history after 80. If a change already exists, it returns immediately.
2. At second 20 nothing has changed. The server returns a successful empty page. The phone keeps cursor 80.
3. At second 20.2 Ravi releases A1. The service records event 81 while Mira has no active request.
4. At second 21 the next request asks for events after 80. The service finds 81 immediately. The phone updates the screen and only then advances its cursor.

```mermaid
sequenceDiagram
    participant M as Phone
    participant S as Seat service
    participant H as History
    M->>S: Changes after 80
    S->>H: Check retained changes
    S-->>M: Empty page after 20 seconds
    H->>H: Save release 81
    M->>S: Changes after 80
    S->>H: Read after 80
    H-->>S: Release 81
    S-->>M: Return 81 immediately
```

**Why register first?** If a worker checks an empty history and subscribes a moment later, a release can happen between those steps. The notification is missed and the buyer may wait a full timeout. Registering first and rechecking durable history makes either ordering safe. Remove the listener when the request ends, including disconnects. Duplicate wake-ups should cause another history check.

With 6,000 idle phones renewing every 20 seconds, expect about 300 completed requests per second and roughly 6,000 waiting requests. One popular show changing every two seconds can raise completions to 3,000/s if every phone follows it and renews promptly. A longer timeout helps the idle case. It does little for this busy one. Compare SSE when repeated request overhead dominates.

## Try it yourself · Reproduce a release between two polls

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
def poll(after, start, changes, wait=20):
    for number, at in changes:
        if number > after and at <= start + wait:
            return max(start, at), number
    return start + wait, after

changes = [(81, 20.2), (82, 27)]
first = poll(80, 0, changes)
second = poll(first[1], 21, changes)
third = poll(second[1], 22, changes)
print(first, second, third)
assert poll(80, 23, changes) == (23, 81)
```

<details>
<summary>Expected output and what to change</summary>

```text
(20, 80) (21, 81) (27, 82)
```

The tuples contain the response time and returned cursor. The assertion models losing the second response and retrying with the previous cursor. Move event 81 to second 19 and work out how early the first poll returns. This simplified server returns one event per response in an ordered stream.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/04-reverse-proxy/README.md).** Trace the route to inventory. Identify which upstream and caller deadlines would have to exceed a 20-second hold. Explain how to distinguish an empty successful poll from a proxy failure.

## A package status screen on a quiet afternoon

The app asks for updates after position 52 and permits the server to wait up to 20 seconds. If the parcel moves at second 6, return the new event immediately. If nothing changes, return an empty page after 20 seconds. The app repeats the request with the last applied position. Short polling every 20 seconds would delay a change at second 6 until the next scheduled poll.

Suppose 600 idle phones renew immediately and their waits are evenly spread. About 30 requests finish per second, with roughly 600 outstanding. During a delivery surge a new event can complete every poll early. Estimate bandwidth and request rate separately for that busy case.

**Make a prediction.** A parcel moves at second 21 while a phone is between requests. Does the server need to keep that socket open?

<details>
<summary>Compare your reasoning</summary>

A retained event after cursor 52 is enough. The next request can retrieve it. Without retained state, a change occurring between polls can be missed.

</details>

## Practice

Ten thousand idle clients poll for 20 seconds. Estimate the request rate and in-flight count.

<details>
<summary>Worked answer</summary>

Roughly 500 completed idle polls per second and nearly 10,000 outstanding requests with immediate renewal. Add reconnect jitter after failures to prevent synchronized waves.

</details>

## Interview follow-up

An event arrives after the old response closes. How does the client recover?

<details>
<summary>Compare your reasoning</summary>

Request events after the last applied cursor. The gap between connections is safe only while the server retains that history.

</details>

## Design review

**How can a cinema restart thousands of waiting requests without a sudden wave of new connections?**

<details>
<summary>Worked answer</summary>

On failures, use bounded randomized delays before retrying, preserve the last applied cursor and limit concurrent waiting requests. Monitor reconnects per second alongside useful changes delivered.

</details>

**What happens if the client’s cursor is older than the retained history?**

<details>
<summary>Worked answer</summary>

Signal that a snapshot is required. Supply a consistent seat map and its position together, then resume after it. Advancing directly to the newest cursor would leave the old map on screen.

</details>

## What to remember

A timeout ends one wait. The cursor and retained history preserve continuity between waits. Size both concurrent requests and the rate at which they finish.

[Next lesson · Authentication and authorization](13-authentication-and-authorization.md)

[Primary reading](https://www.rfc-editor.org/rfc/rfc6202)
