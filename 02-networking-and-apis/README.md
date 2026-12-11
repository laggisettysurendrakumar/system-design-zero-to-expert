# Networking & APIs

Start with a question a customer might ask: “I pressed Reserve and nothing happened. Is my seat booked?” The browser can know that it sent a request while the database already knows that a seat was reserved. These lessons explain what each participant can observe and how to close the gap.

A **client** asks for an operation. A **server** handles it. A **protocol** defines how the participants exchange messages. An **API contract** defines what a particular service promises, including the meaning of success and failure.

| Read | Follow one part of the journey | Show that you understand it |
| --- | --- | --- |
| 01–05 | Find an address, connect, negotiate protection and exchange HTTP messages. | Mark the earliest step that can prove a booking committed. |
| 06–09 | Give the operation a contract and route it to its owner. | Sketch one request and one conflict response. |
| 10–12 | Deliver changes after the first response. | Draw a disconnect and explain how one missed event is recovered. |
| 13–17 | Establish identity, delegate access and enforce permissions. | Label who issued each credential and who may accept it. |
| 18–21 | Evolve the API, list results and operate under load. | Diagnose a duplicate page item and a slow request using different evidence. |

Start each lesson with **What it means** and **Why it matters**. Then follow the booking walkthrough under **Apply the concept** and use the second scenario to make a prediction before opening the answer.

- [x] [DNS and DNS resolution](01-dns-and-name-resolution.md)
- [x] [TCP vs UDP](02-tcp-and-udp.md)
- [x] [HTTP and HTTPS](03-http-and-https.md)
- [x] [TLS and certificate fundamentals](04-tls-and-certificate-fundamentals.md)
- [x] [HTTP/1.1, HTTP/2 and HTTP/3](05-http-1-1-http-2-and-http-3.md)
- [x] [REST APIs](06-rest-apis.md)
- [x] [GraphQL](07-graphql.md)
- [x] [gRPC](08-grpc.md)
- [x] [API Gateway](09-api-gateway.md)
- [x] [WebSockets](10-websockets.md)
- [x] [Server-Sent Events](11-server-sent-events.md)
- [x] [Long Polling](12-long-polling.md)
- [x] [Authentication vs Authorization](13-authentication-and-authorization.md)
- [x] [JWT](14-json-web-tokens.md)
- [x] [OAuth 2.0](15-oauth-2-0.md)
- [x] [OpenID Connect](16-openid-connect.md)
- [x] [Session-based authentication](17-session-based-authentication.md)
- [x] [API versioning](18-api-versioning.md)
- [x] [API pagination](19-api-pagination.md)
- [x] [API security](20-api-security.md)
- [x] [Connection pooling](21-connection-pooling.md)

## Exit exercise

Try the [module assessment](assessment.md) and [pagination experiment](../hands-on-labs/pagination/README.md).

The browser stalls but server timing is low. Separate lookup, handshake, waiting and download time. Explain your assumptions, draw a failure timeline and name an observation that would change your decision.

[Course](../README.md) · [Study plan](../STUDY-PLAN.md)
