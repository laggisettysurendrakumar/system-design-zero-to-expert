# Latency and throughput

[Previous reading](../01-foundations/02-vertical-and-horizontal-scaling.md) · [Module](README.md)

**Design question** · How can a system finish more requests while making people wait longer?

Latency is elapsed time for one operation. Throughput is completed work per unit time. Watching vehicles pass a toll gate tells you very little about time spent in the queue. Unlike drivers, software clients may retry and add traffic.

Sort 100 measured durations. Under the nearest-rank convention the 95th entry is the 95th percentile, or p95. If 95 calls take 40 milliseconds and five take two seconds, p95 is 40 milliseconds while p99 is two seconds. The mean is 138 milliseconds.

### Count work in progress

For a stable system, Little’s law relates average in-flight work to completion rate times average time in the same boundary. At 200 completions per second and 0.138 seconds per completion, expect 27.6 requests in progress on average. Using p99 here gives a misleading answer.

If 250 requests arrive each second and 200 leave, backlog grows by 50 per second until something changes. A test client that waits for each response before sending the next may hide this problem. Record scheduled arrivals, completions, errors and queue time separately.

```mermaid
flowchart LR
    A["Arrival stream"] --> B["Waiting queue"]
    B --> C["Workers"]
```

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
