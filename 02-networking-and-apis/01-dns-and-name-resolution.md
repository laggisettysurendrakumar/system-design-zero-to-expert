# DNS and name resolution

[Previous reading](../01-foundations/11-stateful-and-stateless-systems.md) · [Module](README.md)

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

```mermaid
flowchart LR
    A["Browser"] --> B["Recursive resolver"]
    B --> C["Authoritative server"]
```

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

[Further reading · Domain names](https://www.rfc-editor.org/rfc/rfc1034)
