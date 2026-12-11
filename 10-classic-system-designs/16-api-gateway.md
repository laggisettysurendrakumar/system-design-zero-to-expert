# API Gateway

[Previous case](15-distributed-job-scheduler.md) · [Case index](README.md) · [Next case](17-centralized-logging-platform.md)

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

## Tradeoffs and production signals

Reuse gateway capabilities when they remove repeated edge code, not when they hide domain ownership. Place regional or redundant gateways to avoid a single point. Test rate changes and config rollback, and don't automatically retry uncertain side-effect operations.

## Practice

The gateway authenticated an account. Why should the receipt service still check receipt ownership?

<details>
<summary>Worked answer</summary>

Authentication identifies the caller. The receipt service knows which account owns the resource and what access is allowed. Both checks address different risks.

</details>

[Further reading](https://learn.microsoft.com/en-us/azure/architecture/microservices/design/gateway)
