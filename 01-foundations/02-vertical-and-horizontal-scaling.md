# Vertical and horizontal scaling

[Previous reading](../01-foundations/01-scalability-availability-and-reliability.md) · [Module](README.md)

**Design question** · Which resource should we buy when the queue grows?

Vertical scaling gives a machine more memory or processors. Horizontal scaling adds machines that share the workload. A larger oven can bake a larger single loaf. More ovens can bake independent batches. Software also pays for coordination between ovens.

Suppose one application instance handles 150 requests per second within its latency target. A database permits 360 writes per second. If every request writes once, three instances offer 450 requests per second but sustainable throughput cannot exceed 360. A fourth may increase contention.

### Test before expanding

Measure processor use, queue depth, storage wait and database pool wait under a fixed arrival rate. Double one resource. Repeat with the same data and request mix. If requests spend most time waiting for locks on one seat, extra processors provide little relief.

Scale up for a working set that fits comfortably on a larger machine or when splitting state would complicate recovery. Scale out for independent work and rolling maintenance. Include startup time and cache warmup. An instance that accepts traffic before its dependencies are ready can reduce capacity during an emergency.

```mermaid
flowchart LR
    A["Router"] --> B["Independent workers"]
    B --> C["Shared write limit"]
```

## Check your reasoning

Only one in four requests now writes. Can four workers sustain 550 requests per second after one fails?

<details>
<summary>Worked solution</summary>

The database sees about 137.5 writes per second. Three workers offer only 450 requests per second. Five total workers would leave four serving 600 under these assumptions.

</details>

## Interview follow-up

Why can adding workers slow the database?

<details>
<summary>Compare your answer</summary>

Each worker may open a new pool of connections. More waiting transactions can hold locks longer and trigger retries. Cap total concurrency and measure completed work.

</details>

[Further reading · Load balancing in the datacenter](https://sre.google/sre-book/load-balancing-datacenter/)
