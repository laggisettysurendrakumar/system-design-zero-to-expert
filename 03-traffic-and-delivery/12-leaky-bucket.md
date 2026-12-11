# Leaky Bucket

[Previous lesson](11-token-bucket.md) · [Module index](README.md) · [Next lesson](13-fixed-window.md)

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

## Design tradeoffs and production signals

Use smoothing when bursts may wait and deadlines are known. A token bucket is better if you want small bursts to pass immediately. A leaky-bucket queue does not fix a sustained arrival rate above the drain rate; it only postpones rejection. Look at queue age, dispatch rate, drops, cancellations, and the ratio of completed to admitted requests. Monitor downstream concurrency as well as pacing.

## Practice

Your queue dispatches 25 requests/s and the oldest queued job has waited 800 ms. Customers abandon after 500 ms. Does increasing queue capacity fix the experience?

<details>
<summary>Worked answer</summary>

No. It would let more requests wait past their useful lifetime. Drop stale work, shorten the queue, reduce demand, or raise the safe dispatch rate only after confirming downstream headroom.

</details>

[Primary reading](https://nginx.org/en/docs/http/ngx_http_limit_req_module.html)
