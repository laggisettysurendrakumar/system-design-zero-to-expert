# Foundations

Imagine opening a ticket counter with one clerk and one seat chart. Two buyers want the last seat. Then a hundred buyers arrive together. A second clerk can shorten the line, but both clerks must agree on who bought that seat. The eleven lessons ask what changes when the clerks are processes and their seat charts live on different machines.

**Start here.** A request is one attempt to ask a service to do something. A worker handles a request. A database remembers information after the worker finishes. A replica is another copy. Keep those four things separate when drawing your first system.

| Read | Question to carry into the lessons | What to produce |
| --- | --- | --- |
| 01–03 | How much work gets done, how long does it take and is it correct? | A timeline separating wait time from service time. |
| 04–05 | What can two copies promise when one cannot hear the other? | Two possible histories that look identical to an isolated reader. |
| 06–09 | What should we promise, and can we afford to keep it during a peak? | A capacity estimate with units, assumptions and a failure allowance. |
| 10–11 | Which failure stops the user, and what has to survive a restart? | A dependency sketch that marks the owner of durable state. |

Start each lesson with the definition and the reason the concept matters. Follow the first worked example, then try the second scenario with the worked answer closed. When you can predict how one changed assumption affects the outcome, move on.

- [x] [Scalability, Availability and Reliability](01-scalability-availability-and-reliability.md)
- [x] [Vertical vs Horizontal Scaling](02-vertical-and-horizontal-scaling.md)
- [x] [Latency vs Throughput](03-latency-and-throughput.md)
- [x] [CAP Theorem](04-cap-theorem.md)
- [x] [PACELC Theorem and architectural trade-offs](05-pacelc-and-architectural-trade-offs.md)
- [x] [Back-of-the-Envelope Estimation](06-back-of-the-envelope-estimation.md)
- [x] [Functional vs Non-Functional Requirements](07-functional-and-non-functional-requirements.md)
- [x] [Capacity Planning](08-capacity-planning.md)
- [x] [Availability calculations](09-availability-calculations.md)
- [x] [Single Points of Failure](10-single-points-of-failure.md)
- [x] [Stateful vs Stateless Systems](11-stateful-and-stateless-systems.md)

## Exit exercise

Complete the [launch review](assessment.md) before looking at its calculations. Then run the [capacity experiment](../hands-on-labs/capacity/README.md) and explain why a per-worker throughput measurement alone cannot predict the effect of losing a database.

[Course](../README.md) · [Study plan](../STUDY-PLAN.md)
