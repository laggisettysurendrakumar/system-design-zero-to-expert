# TCP and UDP

[Previous reading](../02-networking-and-apis/01-dns-and-name-resolution.md) · [Module](README.md)

**Learning goal** · Predict what happens when data is lost or split and explain which evidence proves a booking completed.

**Before you begin** · Recall how a name becomes an address. A packet is a unit of data carried by the network.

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

## Where did the end of the message go?

Mira’s booking client sends two small messages over an established TCP connection. For this exercise each message starts with one byte containing the payload length. HOLD has four bytes and A1 has two. Together they occupy 1 + 4 + 1 + 2 = 8 bytes. The receiver can read them in many groupings.

| Read | Bytes received, shown symbolically | What the application can deliver |
| --- | --- | --- |
| 1 | Length 4, H, O | Nothing yet. Two payload bytes are missing. |
| 2 | L, D, length 2, A | HOLD. Save the start of the next message. |
| 3 | 1 | A1. Both messages are complete. |

The sender may have written each message once. The receiver still has to reconstruct their boundaries. A *frame* is one such application-defined unit. HTTP libraries normally do this framing for you.

```mermaid
sequenceDiagram
    participant C as Client
    participant T as Receiving TCP
    participant B as Booking process
    C->>T: Bytes 1 to 3
    C--xT: Bytes 4 to 5 lost
    C->>T: Bytes 6 to 8
    Note over T: Later bytes wait behind the gap
    C->>T: Retransmit bytes 4 to 5
    T->>B: Remaining ordered bytes
    Note over B: Database write still pending
```

Imagine the missing bytes arrive 80 ms after the later ones. The later bytes wait even though they already reached the machine. This is called *head-of-line blocking*. For a complete booking command, waiting is essential. A seat-map cursor position that a newer sample completely replaces can tolerate a different policy.

**Failure after delivery.** The receiving machine can acknowledge bytes and then lose the application process before a database write. Conversely, a committed hold can outlive a broken connection. Give the operation a stable identifier and recover its stored outcome before submitting a new claim. Retrying a payment solely because a socket closed can cause a second charge.

## Try it yourself · Parse a stream in different-sized reads

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline and uses only the standard library.

```python
def decode(chunks):
    pending = bytearray()
    messages = []
    for chunk in chunks:
        pending.extend(chunk)
        while pending and len(pending) >= 1 + pending[0]:
            end = 1 + pending[0]
            messages.append(bytes(pending[1:end]))
            del pending[:end]
    if pending:
        raise ValueError("incomplete frame")
    return messages

wire = bytes([4]) + b"HOLD" + bytes([2]) + b"A1"
for cut in range(len(wire) + 1):
    assert decode([wire[:cut], wire[cut:]]) == [b"HOLD", b"A1"]
print(decode([wire[:3], wire[3:7], wire[7:]]))
```

<details>
<summary>Expected output and what to change</summary>

```text
[b'HOLD', b'A1']
```

The loop tests every two-chunk split, including an empty first or last chunk. Run decode on a list containing only wire[:-1]. The missing final byte produces an incomplete-frame error. This parser models application reads after ordered delivery. It never sends network traffic.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/01-rest-api/README.md).** Identify the HTTP response for a replay of the same hold. Explain why the application needs that behavior even with reliable transport.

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

## Design review

**A teammate proposes counting received TCP acknowledgements as confirmed orders. Which event is missing?**

<details>
<summary>Worked answer</summary>

A durable application decision. Trace the order identifier from the incoming request to the committed record and the response. Transport acknowledgement alone cannot establish the result.

</details>

**Would moving a bank statement download onto UDP remove the need to wait for lost data?**

<details>
<summary>Worked answer</summary>

Every byte still matters. The protocol above UDP would need to handle loss, ordering and congestion. QUIC is one example of a transport that provides reliable streams over UDP.

</details>

## What to remember

Define what a complete message looks like, whether later data can replace earlier data and how the caller discovers the business outcome after a disconnect.

[Next lesson · HTTP and HTTPS](03-http-and-https.md)

[Further reading · TCP](https://www.rfc-editor.org/rfc/rfc9293)
