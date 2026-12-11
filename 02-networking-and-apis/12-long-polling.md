# Long Polling

[Previous lesson](11-server-sent-events.md) · [Module index](README.md)

**Design question** · How can a client wait for updates using ordinary requests?

A client asks for events after a cursor. If none are available, the server holds the response until a change or timeout. The client opens another request after each response. This works with conventional HTTP infrastructure but idle connections still consume memory and edge capacity.

## Follow the request

Set a server wait of 20 seconds below an assumed 30-second proxy timeout. Return an empty page with the same cursor when no event arrives. Bind cursors to the caller’s authorized stream. A server must atomically coordinate subscription and backlog checks, or recheck after subscribing, to avoid missing an event in between.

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
