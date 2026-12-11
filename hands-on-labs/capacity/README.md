# Size a launch for one lost zone

Use Python 3.9+ in this folder. The [capacity lesson](../../01-foundations/08-capacity-planning.md) explains the assumptions.

```mermaid
flowchart TD
    L[1620 requests per second] --> A[Zone A]
    L --> B[Zone B]
    A --> D[Shared database]
    B --> D
```

Zone C has failed. Divide peak requests per second by the capacity of one worker times the number of surviving zones. Round up because a fraction of a worker cannot serve traffic. The factor reserves headroom.

```bash
python3 size.py
python3 size.py --throughput 90
python3 size.py --zones 1
```

Expect 10 per zone and 30 total, then 13 per zone and 39 total. The last command must reject a single zone. If counts look small check that both rates use seconds and the factor is 0.7 for 70%. Try a peak of 1,681. Two surviving zones with ten workers each offer only 1,680, so expect 11 per zone.

The calculator creates no resources. No cleanup is needed. It assumes even load and sufficient database capacity. Validate those assumptions in a separate load test before budgeting infrastructure.
