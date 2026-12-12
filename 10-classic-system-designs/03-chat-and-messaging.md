# WhatsApp-like Chat and Messaging System

[Previous case](02-distributed-rate-limiter.md) · [Case index](README.md) · [Next case](04-social-media-news-feed.md)

**Before you start.** Know what a persistent connection and an acknowledgment mean.

**Learning objective.** Keep message identity and reconnect progress correct across duplicate and missing deliveries.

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

## High-level design (HLD)

A connection gateway maintains device sessions. The conversation service checks membership and writes encrypted message envelopes to a durable log before acknowledging acceptance. A delivery worker routes new entries to online devices. The gateway’s memory may disappear during restart, so a reconnecting device supplies its durable cursor. Presence can expire without losing history. Keep server-side processing limited to authorized metadata and encrypted envelopes.

```mermaid
flowchart TD
  A["Connected device"] --> B["Conversation service"]
  B --> C["Membership and ordered messages"]
  B --> D["Delivery stream"]
  D --> E["Device gateway"]
  E --> F["Recipient devices"]
```

## Low-level design (LLD) and data model

Use Message(conversationId, sequence, senderId, clientId, ciphertext) with a uniqueness rule on conversation, sender and client ID. Serialize sequence allocation with append for a conversation. Store DeviceProgress(deviceId, conversationId, contiguousThrough). An acknowledgment for sequence 12 cannot move the contiguous cursor beyond 10 while 11 is missing. Validate membership again during history fetch and apply the product’s history visibility rule.

## Cinema walkthrough

1. Three friends plan a cinema visit. Mira sends the screening time with local message ID M7 and loses the acceptance response.
2. She retries M7. The service returns the original sequence. A friend’s phone sees sequence 12 while 11 is missing and requests the gap.
3. The phone persists both messages before advancing the cursor. Its delivery acknowledgment changes delivery state. Only an explicit read action changes read state.

**Compare another domain.** A dispatch team can tolerate an outdated online indicator but needs a reliable record of job acceptance. Keep that business acknowledgment separate from device delivery.

## Cost model and scaling stages

Ten minutes at peak produce six million messages or about 6 GB before indexes. Three durable copies occupy about 18 GB. At 30,000 one-kilobyte deliveries per second, ten minutes move about 18 GB. At an illustrative 0.05 units per GB this is 0.9 units for delivery alone.

1. **Start.** Use one ordered writer per conversation and a small gateway pool.
2. **Scale.** Distribute conversations by stable ID and isolate unusually active groups. Scale gateway connections separately from durable writes.
3. **Recover.** On a gateway failure, stagger reconnects and fetch missing sequences from retained history before declaring the device current.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
cursor = 10
waiting = set()
for seq in [12,12,11,13]:
    if seq>cursor: waiting.add(seq)
    while cursor+1 in waiting:
        cursor += 1
        waiting.remove(cursor)
    print(cursor,end=" ")
```

Expected output

```text
10 10 12 13
```

The duplicate 12 does not fill the gap. When 11 arrives, the cursor advances through both. Lab 11 shows retained records and progress. A device cursor belongs to the conversation protocol, independent of the transport offset.

## Tradeoffs and production signals

Partition by conversation for local order. Large channels may need different fan-out from small groups, and presence can be approximate. Store only necessary metadata and protect membership, retention and device transitions. HTTP history and live signals must share the same authorization rules.

## Practice

A recipient switches networks and reconnects. How can it know what it missed without fetching every message?

<details>
<summary>Worked answer</summary>

Send the last safely recorded cursor and fetch newer authorized history. Deduplicate already displayed messages and don't advance past gaps that the history API has not actually covered.

</details>

## Interview scenario

Why not make the latest delivered timestamp the reconnect cursor?

<details>
<summary>Worked answer</summary>

Several messages can share a timestamp and devices can receive them out of order. Use an ordered conversation position with a gap policy. Fetch a fresh history baseline if the cursor predates retention.

</details>

## What to remember

Acceptance, delivery and reading are different events. Advance progress only over data the device can recover.

## Further reading and practice

[C# lab — kafka producer consumer](../hands-on-labs/csharp/11-kafka-producer-consumer/README.md)

[Further reading](https://www.rfc-editor.org/rfc/rfc6455.html)
