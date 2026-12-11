# API Gateway

[Previous lesson](08-grpc.md) · [Module index](README.md)

## What it means

An **API gateway** is a service that receives client requests at a common entry point and forwards each one to the backend responsible for it. The rule that selects a backend is a *route*. A gateway may also check credentials, limit traffic or combine responses from several services.

## Why it matters

Clients can keep a stable entry point while teams change the internal service layout. Applying common policies in one place can simplify operations. The gateway also becomes a shared dependency, so its own delays or routing mistakes can affect many otherwise healthy services.

## Apply the concept

**Which decisions belong at the booking service entrance?**

The booking service still checks seat ownership and the allowed state transition against its own data.

Suppose the gateway aggregates seat availability and optional recommendations. If it waits two seconds for recommendations, a healthy booking service looks unavailable. Assign independent deadlines and omit suggestions on timeout. Keep the gateway stateless where practical and test route configuration with a canary.

## One mobile screen, three services

A travel app needs an itinerary, a weather forecast and a receipt link. A gateway can give the phone one endpoint, route internally and return a combined response. Suppose the three downstream reads take 80, 120 and 40 ms on a warm connection. Sequential calls take about 240 ms. Independent parallel calls take about 120 ms plus gateway and network overhead.

Now let weather take two seconds. A gateway that waits for all three delays the itinerary. Agree that the itinerary is required, weather is optional and a receipt link is visible only to its owner. Give optional work a bounded wait and preserve separate success measurements for required and optional fields.

**Make a prediction.** The combined endpoint returns quickly but weather is missing on every trip. Has the gateway met the product goal?

<details>
<summary>Compare your reasoning</summary>

It may meet the itinerary latency goal while failing weather freshness or coverage. Measure omitted optional fields and upstream timeout rates so graceful degradation stays observable.

</details>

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
