# 24 weeks at your own pace

Each study day spend 30 minutes reading, 30 implementing, 15 recalling yesterday’s idea and 15 answering a design question aloud. Each weekend redraw the system from memory. Every fourth week repeat a previous experiment with twice the load and record which assumptions broke. The final weeks are design reviews. Allow extra time to build each project.

Week | Focus | Evidence
---|---|---
1 | Define the booking contract|Write two user actions and three measurable limits
2 | Size the opening minute|Recalculate peak traffic after one failure
3 | Trace a cold page load|Annotate DNS, transport, encryption and first byte
4 | Design a booking API|Specify authorization, duplicate submissions and pagination
5 | Distribute traffic|Simulate skew across three backends
6 | Protect checkout|Compare two burst policies over 60 seconds
7 | Model seat inventory|Prove one reservation per seat with concurrent writers
8 | Plan recovery|Restore a copy and measure lag and lost writes
9 | Cache the catalog|Measure hit ratio and origin traffic
10 | Break the cache|Reproduce a stale refill and bound it
11 | Choose a consistency model|Classify three read histories
12 | Coordinate reservations|Trace rejection, retry and compensation
13 | Process events|Recover a worker after commit and before acknowledgement
14 | Replay an event stream|Rebuild a view and compare row counts
15 | Choose service boundaries|Document one boundary and its operational cost
16 | Contain dependency failures|Measure worker saturation during a slowdown
17 | Define service objectives|Calculate a monthly error budget
18 | Instrument the critical path|Correlate one slow trace with a metric
19 | Release safely|Rehearse a canary rollback
20 | Compare cloud deployments|Price two topologies and time a recovery drill
21 | Cases 1–5 and short links|Defend redirect latency and key uniqueness
22 | Cases 6–10 and notifications|Bound delivery retries and measure queue age
23 | Cases 11–15 and commerce|Prove duplicate events preserve inventory
24 | Cases 16–20 and platform review|Present a recovery drill and two architecture decisions
