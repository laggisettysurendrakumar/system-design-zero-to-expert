# Chaos Engineering

[Previous lesson](25-incident-management.md) · [Module index](README.md) · [Next lesson](27-infrastructure-as-code.md)

**Before you start.** Understand baseline throughput and isolated test environments.

**Learning objective.** Design a bounded resilience experiment with a measurable stop condition.

## What it means

**Chaos engineering** is a controlled experiment that tests what happens when part of a system fails. It starts with a measured normal behavior and a hypothesis, then changes one condition under strict limits.

## Why it matters

Design diagrams often assume a failover or fallback works. A deliberate drill can reveal shared dependencies and recovery defects before an unplanned incident reaches customers.

## Everyday analogy

A theater conducts a supervised evacuation drill with clear boundaries and a stop signal. It learns whether people can get out without randomly blocking doors during an actual show.

## Follow a booking request

1. Establish a measurable steady state, such as successful checkout and no duplicate seat claims.
2. Choose an approved safe environment or bounded authorized scope. Set a stop condition, owner and restoration path.
3. Simulate loss of one test backend or add a bounded delay to a test dependency, then observe real outcome indicators and resource limits.
4. Restore normal operation, compare evidence to the hypothesis, and fix gaps before expanding scope.

## Worked example

A team believes losing one backend leaves enough checkout capacity. A controlled experiment shows success remains stable but pool waits approach the deadline. It did not cause an outage, yet revealed how little headroom is available for the next failure.

## Decision walkthrough — Review isolated trial

In a disposable cinema lab, two workers each sustain 100 synthetic requests per second. Test at 70 total so one survivor should have room. Record baseline latency and correct responses. Predict that the remaining worker will take traffic after B stops. Set a stop condition before testing, such as any duplicate claim or more than two failed probes in the test interval. Restore B and verify both readiness and recovery. Use synthetic requests and no production dependencies.

```mermaid
flowchart TD
  A["Review isolated trial"] --> B{"Within declared limits?"}
  B -->|Yes| C["Continue bounded observation"]
  B -->|No| D["Pause trial and restore baseline"]
  D --> E{"Recovery verified for next trial?"}
  E -->|Yes| C
  E -->|No| F["Stop and investigate"]
```

**A second domain.** A classroom tests a local document preview service with two workers. A missing preview can be regenerated. The original document must remain unchanged. Compare file hashes before and after the test instead of checking only response codes.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
failures = [0,1,0,2,1]
total = 0
for step,n in enumerate(failures,1):
    total += n
    if total>2:
        print(step,total)
        break
```

Expected output

```text
4 3
```

The fourth interval breaches the cumulative limit. This local calculation changes no services. Lab 03 uses disposable backends. Write the expected surviving route and recovery check before running its supplied exercise.

## Design tradeoffs and production signals

Start small, have authorization and avoid experiments whose effects cannot be bounded. Compare baseline and experiment, don't inject unrelated failures at once, and clean up. Track guardrail breaches and remediation completion rather than number of experiments alone.

## Practice

If the dashboard stays green but nobody tried confirming a seat, did the drill verify booking correctness?

<details>
<summary>Worked answer</summary>

No. It verified the observed metrics only. Include representative booking operations and check invariants with safe test data.

</details>

## Interview scenario

Why repeat the baseline after restoration?

<details>
<summary>Worked answer</summary>

A passing failover can leave stale routing, reduced capacity or unprocessed work. Compare the restored state with the initial measurement and record differences before increasing the experiment scope.

</details>

## What to remember

State the hypothesis, isolate the workload, set abort conditions and verify restoration.

## Further reading and practice

[C# lab — nginx load balancing](../hands-on-labs/csharp/03-nginx-load-balancing/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/reliability/testing-strategy)
