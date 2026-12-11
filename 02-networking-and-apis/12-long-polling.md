# Long Polling

[Previous lesson](11-server-sent-events.md) · [Module index](README.md)

## What it means

**Long polling** is a way to wait for updates using ordinary HTTP. The client opens a request. If a change is ready, the server answers immediately. Otherwise it waits for a change or a time limit, then finishes the response. The client starts the next request and can include a **cursor**, a marker for the last update it processed.

## Why it matters

Checking at fixed intervals forces a choice between many empty requests and delayed updates. Holding one request open can reduce both when changes are infrequent. Each waiting client still occupies resources, and the application needs a way to retrieve events between requests.

## Apply the concept

**How can a client wait for updates using ordinary requests?**

Set a server wait of 20 seconds below an assumed 30-second proxy timeout. Return an empty page with the same cursor when no event arrives. Bind cursors to the caller’s authorized stream. A server must atomically coordinate subscription and backlog checks, or recheck after subscribing, to avoid missing an event in between.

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

[Primary reading](https://www.rfc-editor.org/rfc/rfc6202)
