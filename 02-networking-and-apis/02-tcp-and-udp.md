# TCP and UDP

[Previous reading](../02-networking-and-apis/01-dns-and-name-resolution.md) · [Module](README.md)

**Design question** · Which delivery behavior does a booking request need?

Transmission Control Protocol (TCP) provides an ordered byte stream. User Datagram Protocol (UDP) carries individual datagrams without built-in delivery or ordering guarantees. Compare numbered pages in a book with independent postcards. A network can lose, duplicate or reorder packets.

### Follow a missing packet

TCP normally establishes a connection with SYN, SYN-ACK and ACK messages. Sequence numbers identify byte positions. A receiver can buffer later bytes while waiting for missing data. A sender retransmits after detecting loss. Flow control limits pressure on a receiver, while congestion control responds to network conditions.

If a client writes two messages on TCP, a single read can return part of one or both together. Add framing, for example a length prefix with a maximum permitted size. UDP retains datagram boundaries, but an application may need sequence numbers and loss handling. QUIC builds reliable streams over UDP.

A transport acknowledgement tells you about receipt at the transport layer. A crash can still occur before a database commit. Reconcile uncertain booking outcomes using a stable request identifier.

```mermaid
flowchart LR
    A["Client bytes"] --> B["Transport delivery"]
    B --> C["Application parser"]
```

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
