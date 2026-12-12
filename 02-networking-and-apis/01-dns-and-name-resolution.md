# DNS and name resolution

[Previous reading](../01-foundations/11-stateful-and-stateless-systems.md) · [Module](README.md)

**Learning goal** · Recognize a cached answer, predict when it expires and distinguish a lookup failure from an application failure.

**Before you begin** · You need only the idea of a client asking a server for data. An IP address identifies a network destination.

## What it means

The **Domain Name System (DNS)** is the distributed directory that publishes information about names on the internet. **Name resolution** is the process of looking up that information. When an app needs to connect to a host, its **resolver** looks for a usable address, first checking whether it already has a recent answer.

## Why it matters

People and applications can keep using a familiar name even when the machines behind it move. Saving lookup results also reduces repeated work. The trade-off is that different clients may temporarily use different addresses after a change.

## Apply the concept

**How does a browser find the booking API before sending a request?**

An address book is a useful analogy, although DNS distributes responsibility across many authorities and caches old answers.

### Trace a cold lookup

A browser or operating system may already have an answer. On a miss a recursive resolver does the lookup for the client. With an empty cache it can ask a root server for the relevant top-level domain servers, ask those for the domain’s authoritative servers, then request the address records. An A record supplies an IPv4 address. AAAA supplies IPv6. A CNAME points to another name that must be resolved.

A record’s time to live (TTL) tells caches how long they may normally reuse it. Changing a record at the authority does not immediately notify all clients. An existing connection can also keep using the old address after a new lookup would choose another.

### Inspect a lookup

Run `python3 -c "import socket; print(socket.getaddrinfo('localhost', 443, type=socket.SOCK_STREAM))"`. Expect local loopback addresses depending on the machine. This exercises the system resolver interface. A hosts file can answer locally, so observe network activity separately to determine whether an external lookup occurred.

## Why two buyers reach different ticket counters

Mira’s phone and Ravi’s laptop both request seats.cinema.example. The cinema is moving its ticket service from an old address to a new one. Use seconds since the start of the rehearsal. Assume each resolver keeps positive answers for exactly the advertised lifetime and each buyer opens a fresh connection.

1. At second 0, Mira’s resolver learns the old address with a lifetime of 120 seconds.
2. At second 30, the cinema publishes the new address with a lifetime of 20 seconds. Mira’s resolver still has 90 seconds left on its earlier answer.
3. At second 40, Ravi’s resolver has no saved answer. It asks the authority and learns the new address. Mira still gets the old address.
4. At second 120, Mira’s original entry expires. Her next lookup can discover the new address.

```mermaid
sequenceDiagram
    participant M as Mira resolver
    participant A as Name authority
    participant R as Ravi resolver
    M->>A: Lookup at second 0
    A-->>M: Old address for 120 seconds
    Note over A: Address changes at second 30
    R->>A: Lookup at second 40
    A-->>R: New address for 20 seconds
    Note over M: Old answer valid until second 120
```

**What breaks if the old address stops serving at second 50?** Mira can spend another 70 seconds receiving an address that leads nowhere. A lookup dashboard may report success throughout. Record the answer returned, connection outcome and status of the actual seat request separately.

For a planned move, lower the lifetime far enough ahead for previous entries to expire. Verify the new destination serves the same seat inventory and accepts the intended hostname. Keep the old route available while connections drain. If the new destination fails, restoring a record takes time to reach its existing users too. Shorter lifetimes increase lookup work and do little for a client already using an open connection.

## Try it yourself · Model two independent caches

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline and uses only the standard library.

```python
cache = {}

def lookup(resolver, now):
    if resolver in cache:
        address, expiry = cache[resolver]
        if now < expiry:
            return address
    address, ttl = ("old", 120) if now < 30 else ("new", 20)
    cache[resolver] = address, now + ttl
    return address

assert lookup("Mira", 0) == "old"
print(lookup("Mira", 40), lookup("Ravi", 40))
print(lookup("Mira", 119), lookup("Mira", 120))
```

<details>
<summary>Expected output and what to change</summary>

```text
old new
old new
```

The first line compares users. The second compares instants one second apart. Try changing only the new lifetime to 5. Mira’s original expiry stays at 120. This simulation omits operating-system caching, negative answers and clients that reuse connections.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/20-docker-microservices/README.md).** Identify the service name used between containers and the address used by the browser. Explain which program resolves each name.

## Move a library website to a new address

Type a name such as library.example into a browser. The application needs an address before it can open a connection. The resolver looks up the name. If a recent answer is still reusable, it can skip asking the servers responsible for that name. DNS finishes its part when it supplies the relevant records. Connecting and downloading the page are separate steps.

Imagine the old address is cached at 09:58 with a five-minute lifetime. The librarian changes the authoritative record at 10:00. A visitor using that cached answer at 10:01 can still be sent to the old host. Another resolver starting fresh can direct a visitor to the new host at the same time.

**Make a prediction.** Both answers resolve successfully, yet only one visitor can load the page. What should you compare?

<details>
<summary>Compare your reasoning</summary>

Record each returned address and test whether each host serves the intended site. A successful name lookup proves little about the web server behind that address. Keep the old host serving during the transition.

</details>

## Check your reasoning

At noon a resolver caches an address for 300 seconds. At 12:01 you lower the authoritative TTL to 30 seconds. When might the original answer expire?

<details>
<summary>Worked solution</summary>

Around 12:05 under normal caching. Lower TTL well before a migration and keep the previous target healthy while connections drain.

</details>

## Interview follow-up

Why might one network see an old address while another sees the replacement?

<details>
<summary>Compare your answer</summary>

Resolvers cached the record at different times. Compare the returned address, remaining TTL and authoritative answer before diagnosing an application problem.

</details>

## Design review

**A client still reaches the old host after a fresh lookup returns the new address. What would you inspect?**

<details>
<summary>Worked answer</summary>

Check the remote endpoint of the existing connection. A connection pool can reuse an established connection without another lookup. Compare a fresh connection with a reused one before editing the record again.

</details>

**A name was created after a resolver recorded its absence. Will all users see it immediately?**

<details>
<summary>Worked answer</summary>

A resolver can temporarily cache an earlier negative answer. Compare an authoritative lookup with the affected resolver and its remaining negative lifetime. Check the exact name and record type first.

</details>

## What to remember

Record the name, the resolver’s answer and the endpoint actually contacted. Those three observations explain why a healthy name service can coexist with a failed booking.

[Next lesson · TCP and UDP](02-tcp-and-udp.md)

[Further reading · Domain names](https://www.rfc-editor.org/rfc/rfc1034)
