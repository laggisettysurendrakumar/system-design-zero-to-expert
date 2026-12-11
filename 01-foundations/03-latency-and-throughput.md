# Latency and throughput

[Previous reading](../01-foundations/02-vertical-and-horizontal-scaling.md) · [Module](README.md)

## What it means

**Latency** is the time one operation takes, measured between two named events. From a user’s perspective it includes waiting in a queue, doing the work and getting the response back. **Throughput** is the amount of work completed in a period, commonly expressed as requests per second. Measure arrivals separately because requests can arrive faster than they finish.

## Why it matters

Users care about their own wait. Operators also need to know whether the system is keeping up with everyone’s work. A service can finish many requests per second while individual requests wait a long time. Measuring both helps distinguish slow processing from a growing queue and shows who benefits from a change.

## Apply the concept

**How can a system finish more requests while making people wait longer?**

Watching vehicles pass a toll gate tells you very little about time spent in the queue. Unlike drivers, software clients may retry and add traffic.

Sort 100 measured durations. Under the nearest-rank convention the 95th entry is the 95th percentile, or p95. If 95 calls take 40 milliseconds and five take two seconds, p95 is 40 milliseconds while p99 is two seconds. The mean is 138 milliseconds.

### Count work in progress

For a stable system, Little’s law relates average in-flight work to completion rate times average time in the same boundary. At 200 completions per second and 0.138 seconds per completion, expect 27.6 requests in progress on average. Using p99 here gives a misleading answer.

If 250 requests arrive each second and 200 leave, backlog grows by 50 per second until something changes. A test client that waits for each response before sending the next may hide this problem. Record scheduled arrivals, completions, errors and queue time separately.

```mermaid
flowchart LR
    A["Arrival stream"] --> B["Waiting queue"]
    B --> C["Workers"]
```

## Two stopwatches at a takeaway counter

Four cooks each need two minutes to prepare a meal. If four orders arrive together and each cook starts immediately, all four people wait two minutes. The kitchen completes four meals in two minutes, averaging two meals per minute over that interval. **Latency** belongs to an individual customer. **Throughput** counts completions over an interval.

Now eight orders arrive together. The first four finish after two minutes. The next four wait two minutes to start and two more to cook. Mean customer latency is (4 × 2 + 4 × 4) / 8 = 3 minutes. The kitchen still completes eight meals in four minutes, or two per minute. Mark arrival, start and finish in a request trace to separate queuing from actual work.

**Make a prediction.** If a dashboard measures only time from start to finish, what will it say about the second batch?

<details>
<summary>Compare your reasoning</summary>

It reports two minutes for every order and hides the extra two minutes experienced by the second group. Start the customer-facing measurement when the request arrives.

</details>

## Check your reasoning

A batch worker flushes every second instead of every 100 milliseconds. Predict the extra mean wait for uniformly timed arrivals.

<details>
<summary>Worked solution</summary>

Mean batching delay rises from 50 to 500 milliseconds, an increase of 450 milliseconds before processing. Larger batches may reduce per-item overhead. Compare both outcomes.

</details>

## Interview follow-up

Can we average each server’s p99 to get the fleet p99?

<details>
<summary>Compare your answer</summary>

Percentiles lose the distribution and the traffic weights. Merge compatible histograms or combine raw observations before computing the fleet percentile.

</details>

[Further reading · Service level objectives](https://sre.google/sre-book/service-level-objectives/)
