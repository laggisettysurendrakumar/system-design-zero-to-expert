# TCP and UDP

[Previous reading](../02-networking-and-apis/01-dns-and-name-resolution.md) · [Module](README.md)

## What it means

**TCP** (Transmission Control Protocol) and **UDP** (User Datagram Protocol) are two ways to carry data between programs. TCP delivers an ordered stream of bytes over a connection or reports that the connection failed. UDP sends individual messages, called *datagrams*. It preserves their boundaries but leaves handling loss, duplication and reordering to the application or a protocol above it.

## Why it matters

Networks sometimes drop or delay pieces of a transmission. Choosing a transport decides who handles that disruption and whether later data must wait for missing data. Even a successfully delivered message still needs an application response if the sender wants to know whether the requested work finished.

## Apply the concept

**Which delivery behavior does a booking request need?**

Compare numbered pages in a book with independent postcards. A network can lose, duplicate or reorder packets.

### Follow a missing packet

TCP normally establishes a connection with SYN, SYN-ACK and ACK messages. Sequence numbers identify byte positions. A receiver can buffer later bytes while waiting for missing data. A sender retransmits after detecting loss. Flow control limits pressure on a receiver, while congestion control responds to network conditions.

If a client writes two messages on TCP, a single read can return part of one or both together. Add framing, for example a length prefix with a maximum permitted size. UDP retains datagram boundaries, but an application may need sequence numbers and loss handling. QUIC builds reliable streams over UDP.

A transport acknowledgement tells you about receipt at the transport layer. A crash can still occur before a database commit. Reconcile uncertain booking outcomes using a stable request identifier.

```mermaid
flowchart LR
    A["Client bytes"] --> B["Transport delivery"]
    B --> C["Application parser"]
```

## Send a voice sample and a bank statement

A live call captures a short slice of audio every 20 ms. Suppose slice 12 disappears while slices 13 and 14 arrive on time. After its playback deadline, slice 12 has little value. A voice application can use a jitter buffer, tolerate a short gap and play the later slices. It still needs congestion control so it shares the network responsibly.

A statement download has a different contract. Losing the bytes containing a decimal point changes the amount. An ordered reliable stream lets the application wait for missing bytes. It still needs to know where one statement ends. For example, a length field of five followed by HELLO describes one complete message even if the receiver reads HE and LLO separately.

**Make a prediction.** If a TCP read returns the bytes for two complete statements, how should a parser react?

<details>
<summary>Compare your reasoning</summary>

Consume one length-delimited statement at a time and keep any remainder for the next parse. Test splitting the length field itself across reads as well as combining messages in one read.

</details>

## Check your reasoning

A live position feed receives updates 41, 43, 42. A ledger receives entries with the same sequence. Should both discard 42?

<details>
<summary>Worked solution</summary>

A complete newer position can supersede an old sample. A ledger needs every delta, so detect the gap and recover missing entries before advancing the checkpoint.

</details>

## Interview follow-up

Why can two requests on one TCP connection stall together?

<details>
<summary>Compare your answer</summary>

A missing byte range delays delivery of later bytes in the same stream even when they belong to a different application request.

</details>

[Further reading · TCP](https://www.rfc-editor.org/rfc/rfc9293)
