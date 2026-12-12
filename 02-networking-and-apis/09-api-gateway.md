# API Gateway

[Previous lesson](08-grpc.md) · [Module index](README.md)

**Learning goal** · Decide which policies belong at the gateway, calculate an aggregation budget and keep optional work from delaying checkout.

**Before you begin** · Recall the distinction between a client and a backend. An upstream service is a destination the gateway calls on the client’s behalf.

## What it means

An **API gateway** is a service that receives client requests at a common entry point and forwards each one to the backend responsible for it. The rule that selects a backend is a *route*. A gateway may also check credentials, limit traffic or combine responses from several services.

## Why it matters

Clients can keep a stable entry point while teams change the internal service layout. Applying common policies in one place can simplify operations. The gateway also becomes a shared dependency, so its own delays or routing mistakes can affect many otherwise healthy services.

## Apply the concept

**Which decisions belong at the booking service entrance?**

The booking service still checks seat ownership and the allowed state transition against its own data.

Suppose the gateway aggregates seat availability and optional recommendations. If it waits two seconds for recommendations, a healthy booking service looks unavailable. Assign independent deadlines and omit suggestions on timeout. Keep the gateway stateless where practical and test route configuration with a canary.

## Build the cinema home screen with a fallback

The phone requests a show page. Availability is required, while recommendations can be missing. The product allows 250 ms at the gateway. The gateway needs 15 ms for initial checks and 25 ms to assemble and send the response.

1. Match the show route and check the caller’s credentials where required. Assign a request identifier so the two downstream calls can be connected in a trace.
2. Start both calls together. Give availability the remaining 210 ms and cap recommendations at 60 ms. Limit the number of simultaneous recommendation calls separately.
3. If recommendations time out, stop waiting for them and return an explicit unavailable field. The screen can hide suggestions while continuing to show seats.
4. If availability misses its deadline, communicate that availability is unknown. Displaying “sold out” would turn an infrastructure failure into a false business decision.

```mermaid
flowchart TD
    G[Gateway checks request] --> A[Availability]
    G --> R[Recommendations]
    R --> T{Ready within 60 ms?}
    T -->|Yes| S[Show suggestions]
    T -->|No| O[Omit suggestions]
    A --> H{Availability ready?}
    H -->|No| F[Report unknown availability]
    H -->|Yes| P[Build show page]
    S --> P
    O --> P
```

For independent calls started together, use the longer wait once. With 90 ms for seats and 180 ms for recommendations, the bounded response takes 15 + max(90, 60) + 25 = 130 ms. Waiting for both takes 220 ms. Running them sequentially without limits would take 310 ms. These figures assume cancellation and assembly overhead fit the stated allowances.

**Watch the fallback itself.** If 2,000 pages load and 400 omit recommendations, the omission rate is 20%. A healthy page-latency chart can hide that loss. Measure upstream saturation and fallback frequency together. Enforcing a timeout only at the gateway can leave the backend doing abandoned work, so propagate cancellation where possible.

## Try it yourself · Compare three upstream outcomes

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
def show_page(seats_ms, suggestions_ms):
    if seats_ms > 210:
        return "unknown", 250
    wait = max(seats_ms, min(suggestions_ms, 60))
    state = "full" if suggestions_ms <= 60 else "seats only"
    return state, 15 + wait + 25

for times in [(90, 45), (90, 180), (230, 20)]:
    print(show_page(*times))
assert show_page(210, 60) == ("full", 250)
```

<details>
<summary>Expected output and what to change</summary>

```text
('full', 130)
('seats only', 130)
('unknown', 250)
```

The first two calls take the same time yet deliver different content. Change seat latency to 30 ms and observe the extra wait for suggestions. This deterministic model assumes a gateway that enforces both deadlines and always reserves its response time.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/04-reverse-proxy/README.md).** Follow the route from the YARP proxy to inventory. Stop inventory as described and check the catalog route. Identify what extra logic would be required to return a combined page with a documented fallback.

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

## Design review

**What is the cost of moving seat ownership rules into the gateway?**

<details>
<summary>Worked answer</summary>

The gateway would need current ownership and expiry data, and every alternate write path would need equivalent enforcement. Keep the decisive check in the transaction that changes the seat.

</details>

**A route deployment sends all inventory requests to the wrong backend. How do you recover?**

<details>
<summary>Worked answer</summary>

Stop the rollout, restore the last working mapping and verify a synthetic request through the public entry point. Compare the selected route and downstream service identity in traces before resuming.

</details>

## What to remember

Define required and optional data before adding parallel calls. Give each a deadline, a failure response and an observable outcome.

[Next lesson · WebSockets](10-websockets.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/microservices/design/gateway)
