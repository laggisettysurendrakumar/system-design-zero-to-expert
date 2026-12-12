# API Gateway

[Previous case](15-distributed-job-scheduler.md) · [Case index](README.md) · [Next case](17-centralized-logging-platform.md)

**Before you start.** Understand an HTTP route, a deadline and caller identity.

**Learning objective.** Build a gateway that protects checkout while leaving the seat decision with Booking.

## What we are building

An API gateway is a common entry point that checks and routes client requests to the right service. It can implement shared edge policies, but it should not know every business rule of each service.

## Scope and promises

Serve booking, public catalog and account APIs for two device types. Assume 10,000 requests/s peak and a 500 ms checkout request deadline. Support authentication, routing, limits, versioning and correlation. A correct booking still requires a decision by the booking service.

## Size the first version

With 10,000 requests/s and a measured mean gateway lifetime of 50 ms, the steady average is roughly 500 in-flight requests at that measured load. If a dependency slows and the mean rises, concurrency grows even before arrival traffic increases. Cap it and measure tails.

## API and stored state

The public contract maps route, version, caller policy and timeout to an upstream service. Keep gateway configuration versioned and validated. Use stable errors and tracing; pass only trustworthy identity/context to backends. Backends enforce resource-level access.

## Follow the request

1. Accept TLS and authenticate when required. Validate route shape and demand limits.
2. Select an upstream based on host, path and version. Use a bounded deadline and separate optional aggregation from required work.
3. Forward a trace identity and supported metadata. Do not accept caller-supplied internal authority headers as proof.
4. Return a truthful success or error and track upstream versus gateway time separately.

## Failure and recovery

A new routing rule directs mobile requests to an incompatible version. Roll back configuration or shift affected traffic safely, verify a real call, and monitor only the affected route/device cohort instead of trusting global averages. Watch config propagation, denies, upstream timeouts and hot paths.

## High-level design (HLD)

The gateway is the public entry point for web and mobile apps. It resolves a versioned route, checks caller context, applies a traffic policy and forwards the request with the remaining deadline. A configuration publisher validates route changes separately from the live request path. Store the last verified configuration locally so a temporary control outage does not interrupt established routes. Unknown private routes should remain unavailable. Booking still verifies the buyer’s right to the requested resource.

```mermaid
flowchart TD
  A["Web and mobile clients"] --> B["Gateway request handler"]
  B --> C["Verified route and policy snapshot"]
  B --> D["Per-service connection pools"]
  D --> E["Booking service"]
  E --> F["Authoritative inventory"]
  F -->|Hold result| B
```

## Low-level design (LLD) and data model

Represent Route(method, pathTemplate, version, upstream, policyId, deadlineMs) and Snapshot(revision, routes, activatedAt). Reject conflicting templates and missing policies before atomic activation. For each call generate a request correlation ID and preserve the business attempt key across retries. Separate catalog and booking concurrency limits. Map an invalid request, exhausted caller allowance, unavailable backend and uncertain booking outcome to distinct documented responses. Treat a client timeout as a reason to check operation status before repeating a write.

## Cinema walkthrough

1. The mobile app requests a hold on A12. The gateway resolves the booking route, establishes identity and passes the original attempt key.
2. After 70 ms of admission and routing, reserve 30 ms for the response. Booking receives at most 400 ms of the original 500 ms deadline.
3. A timeout occurs after the booking commits. The app queries the original attempt. The gateway must not turn the missing answer into a fresh purchase.

**Compare another domain.** A university gateway handles public course search and private registration. A search surge may consume its own pool without preventing enrollment. Registration still verifies the student’s eligibility inside the owning service.

## Cost model and scaling stages

At 10,000 requests per second, increasing mean lifetime from 50 to 200 ms raises average concurrency from 500 to 2,000. With 32 KiB of illustrative buffers per live request, that is about 62.5 MiB at the slower rate before socket and process overhead. At 0.50 cost units per million requests, one sustained peak hour costs 18 units for request handling alone.

1. **Start.** Begin with two gateway instances, explicit routes and synthetic end-to-end checks.
2. **Scale.** Scale by active requests and queue delay. Separate slow upstream pools and keep expensive aggregation off basic routing paths.
3. **Recover.** Withdraw a bad snapshot, restore the last compatible revision and trace a known request through each critical route before restoring traffic.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
deadline = 500
for spent in [70,320,475]:
    remaining = max(0,deadline-spent-30)
    print(remaining,end=" ")
```

Expected output

```text
400 150 0
```

A final call with no remaining budget should not be started. Lab 04 provides real route matching and upstream forwarding. Identify where an unmatched route ends and where a matched route might still time out.

## Tradeoffs and production signals

Reuse gateway capabilities when they remove repeated edge code, not when they hide domain ownership. Place regional or redundant gateways to avoid a single point. Test rate changes and config rollback, and don't automatically retry uncertain side-effect operations.

## Practice

The gateway authenticated an account. Why should the receipt service still check receipt ownership?

<details>
<summary>Worked answer</summary>

Authentication identifies the caller. The receipt service knows which account owns the resource and what access is allowed. Both checks address different risks.

</details>

## Interview scenario

Should the gateway cache a successful booking response for every caller using the same seat path?

<details>
<summary>Worked answer</summary>

No. The outcome belongs to a specific authorized buyer and attempt. A shared path cache can expose another buyer’s result. Keep repeat-safe status lookup in the booking service and restrict shared caching to eligible public responses.

</details>

## What to remember

Centralize transport policy and time accounting. Keep ownership and business decisions in the service that can enforce them.

## Further reading and practice

[C# lab — reverse proxy](../hands-on-labs/csharp/04-reverse-proxy/README.md)

[Further reading](https://learn.microsoft.com/en-us/azure/architecture/microservices/design/gateway)
