# API Gateway

[Previous lesson](08-grpc.md) · [Module index](README.md)

**Design question** · Which decisions belong at the booking service entrance?

A gateway accepts an external request, matches a route and forwards it to a service. It can terminate TLS, validate a token, apply quotas and propagate a trace identifier. The booking service still checks seat ownership and the allowed state transition against its own data.

## Follow the request

Suppose the gateway aggregates seat availability and optional recommendations. If it waits two seconds for recommendations, a healthy booking service looks unavailable. Assign independent deadlines and omit suggestions on timeout. Keep the gateway stateless where practical and test route configuration with a canary.

## Practice

An external deadline is 500 ms. The gateway already used 90 ms and needs 40 ms for its reply. How much remains?

<details>
<summary>Worked answer</summary>

At most 370 ms for the critical dependency path, including queuing and any retry. Parallel optional calls must also be cancelled when the response is ready.

</details>

## Interview follow-up

Why is gateway-only authorization insufficient?

<details>
<summary>Compare your reasoning</summary>

The gateway knows route and caller. The service knows which tenant owns a hold and whether it has expired. Enforce that decision at the write boundary.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/microservices/design/gateway)
