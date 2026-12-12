# Leaky Bucket

[Previous lesson](11-token-bucket.md) · [Module index](README.md) · [Next lesson](13-fixed-window.md)

**Before you start.** Convert seconds to milliseconds and read a first-in, first-out queue.

**Learning objective.** Choose a queue size from a waiting deadline and distinguish dispatch from completion.

## What it means

In the **queue-shaped leaky bucket** model, incoming work enters a bounded queue and leaves at a controlled pace. When the queue is full, excess arrivals are rejected or diverted. Some products use the term for a meter that rejects traffic rather than literally queueing it, so read the implementation.

## Why it matters

A downstream service may handle steady traffic much better than bursts. Pacing smooths incoming work, but the work held in line takes longer to complete. It is useful only if callers can tolerate that extra wait.

## Everyday analogy

A bucket catches a splash and drains through a small hole. A bigger bucket absorbs a bigger splash without increasing the drain rate. Real requests can expire, be canceled, or vary in cost; water never has a deadline.

## Follow a booking request

1. Put nonessential seat-map refreshes in a queue that dispatches at most 20/s.
2. Limit the waiting queue to 40 items and reject new refreshes when it is full. Do not keep expired or abandoned requests in line.
3. Pace dispatches rather than releasing the whole queue at the top of each second, if the downstream needs smooth traffic.
4. Keep financial writes or booking holds in a separate lane with their own deadline and business rules.

## Worked example

With 40 queued refreshes and a dispatch rate of 20/s, a refresh near the tail can wait about two seconds before work begins if there is no higher-priority work. That violates a 500 ms waiting budget. Under the same assumptions, a queue of about ten items is closer to the deadline; measure actual queue wait rather than assuming the estimate is exact.

## Which seat maps are still useful?

At 20 starts per second, scheduled slots are 50 ms apart. Imagine a burst just after a slot. The first refresh waits nearly 50 ms, the tenth nearly 500 ms and the eleventh nearly 550 ms. If the customer expects a response within 500 ms and rendering needs 150 ms, only 350 ms remain for waiting. Seven slots fit with no margin. Six leave 50 ms for scheduling variation.

When the cinema worker pauses for a second, replaying every missed slot immediately would send the burst downstream again. Drop expired refreshes, combine duplicate public map reads for the same show and resume at the configured pace. A failed refresh should leave the previous map visibly dated. Verify availability again when a customer actually claims a seat.

**Shipping labels.** A warehouse printer starts one label every two seconds. A batch of twelve arriving just after a slot takes 24 seconds to fully dispatch. Unlike a map refresh, a label job must survive a restart. Persist its job ID and check printer acknowledgments before reissuing an uncertain job.

```mermaid
flowchart TD
A[Refresh arrives] --> B{Space and time left?}
B -->|No| C[Decline refresh]
B -->|Yes| D[Join queue]
D --> E[Wait for next slot]
E --> F{Still needed?}
F -->|Yes| G[Dispatch one]
F -->|No| H[Discard expired refresh]
```

## Experiment — Pause the dispatcher

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
queue = list(range(1, 7))
for ms in [50, 100, 300, 350, 400, 450]:
    if ms > 350:
        print(ms, "expired", queue)
        break
    print(ms, "sent", queue.pop(0))
```

Expected output

```text
50 sent 1
100 sent 2
300 sent 3
350 sent 4
400 expired [5, 6]
```

All six arrive at zero. Slots at 150, 200 and 250 disappear during a pause. The first slot after recovery starts only job three. Replace the times with six consecutive multiples of 50 and all six start by 300 ms. This experiment assumes an inclusive 350 ms dispatch deadline.

**[C# lab](../hands-on-labs/csharp/05-distributed-rate-limiter/README.md)** — Compare its immediate fixed-window admissions with queued dispatch. Sketch the first four start times if a separate worker releases one accepted job every 50 ms starting at 50 ms.

## Design tradeoffs and production signals

Use smoothing when bursts may wait and deadlines are known. A token bucket is better if you want small bursts to pass immediately. A leaky-bucket queue does not fix a sustained arrival rate above the drain rate; it only postpones rejection. Look at queue age, dispatch rate, drops, cancellations, and the ratio of completed to admitted requests. Monitor downstream concurrency as well as pacing.

## Practice

Your queue dispatches 25 requests/s and the oldest queued job has waited 800 ms. Customers abandon after 500 ms. Does increasing queue capacity fix the experience?

<details>
<summary>Worked answer</summary>

No. It would let more requests wait past their useful lifetime. Drop stale work, shorten the queue, reduce demand, or raise the safe dispatch rate only after confirming downstream headroom.

</details>

## Interview scenarios

1. What happens with 30 arrivals per second and 20 dispatches per second?
2. The dispatch rate looks healthy but workers exhaust their connections. Why?

<details>
<summary>Worked answers</summary>

1. The backlog grows by ten per second before drops. An empty 40-place queue fills in roughly four seconds with smooth arrivals. Increasing its size only delays rejection.
2. At 20 starts per second, increasing mean duration from 100 ms to two seconds raises average active work from two to forty in steady state. Add an in-flight cap and recheck deadlines while waiting.

</details>

## Key takeaways

Pacing protects downstream starts. Queue size, pauses and work duration determine whether those starts are still useful.

## References

[Primary reading](https://nginx.org/en/docs/http/ngx_http_limit_req_module.html)
