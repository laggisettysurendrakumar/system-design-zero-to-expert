# WhatsApp-like Chat and Messaging System

[Previous case](02-distributed-rate-limiter.md) · [Case index](README.md) · [Next case](04-social-media-news-feed.md)

## What we are building

Design a chat app in which people send messages, see delivery state, and catch up after going offline. This is a hypothetical design, not a description of any company's system.

## Scope and promises

Support direct chats and small groups, persistent messages, reconnect history and approximate presence. Consider 100,000 connected devices and 10,000 messages/s at peak. Define “sent” as server acceptance, “delivered” as a device acknowledgement, and “read” as a separate user action. In this design encrypted message contents are not available to the server.

## Size the first version

At 10,000 messages/s and 1 KB of logical stored data per message, peak writes are about 10 MB/s before replication. If an average message targets three devices, budget roughly 30,000 delivery attempts/s before retries; large groups change this significantly.

## API and stored state

`Send(conversation_id, client_message_id, ciphertext)` returns a stable message ID. `GET /conversations/{id}/messages?after=...` catches up by an opaque cursor. Store members and permissions separately from ordered messages; map a device's latest acknowledged position per conversation or track gaps explicitly.

## Follow the request

1. Authenticate and enforce current membership before accepting a message or reading history.
2. Deduplicate the client message ID in its sender context and atomically assign a conversation-local ordering position.
3. Publish arrival hints to online connection gateways; offline recipients use durable history when they reconnect.
4. Use reviewed end-to-end encryption and device key management rather than inventing cryptography. Keep plaintext out of push previews when privacy requires it.

## Failure and recovery

A gateway accepted a client send, then disconnected before acknowledgement. The client resends the same ID and receives the existing result. A recipient may get repeated arrival notifications and should fetch by cursor and deduplicate. Measure accepted-to-delivered age, reconnect backlog, membership consistency and message loss reports.

## Tradeoffs and production signals

Partition by conversation for local order. Large channels may need different fan-out from small groups, and presence can be approximate. Store only necessary metadata and protect membership, retention and device transitions. HTTP history and live signals must share the same authorization rules.

## Practice

A recipient switches networks and reconnects. How can it know what it missed without fetching every message?

<details>
<summary>Worked answer</summary>

Send the last safely recorded cursor and fetch newer authorized history. Deduplicate already displayed messages and don't advance past gaps that the history API has not actually covered.

</details>

[Further reading](https://www.rfc-editor.org/rfc/rfc6455.html)
