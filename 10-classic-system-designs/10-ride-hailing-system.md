# Uber-like Ride-Hailing System

[Previous case](09-distributed-web-crawler.md) · [Case index](README.md) · [Next case](11-distributed-payment-system.md)

## What we are building

A ride-hailing service matches a rider and a nearby driver. Location is approximate and constantly moving; confirming that one driver accepted one trip is a stronger promise. This is a hypothetical design, not a description of a specific company.

## Scope and promises

Support requesting, offering, accepting and tracking a ride in one metro first. Assume 50,000 online drivers update location every five seconds and 200 new trip requests/s at peak. Hide precise location from unauthorized parties and retain only what is needed.

## Size the first version

50,000 divided by five is 10,000 location updates/s. At 150 bytes each, raw update payloads average 1.5 MB/s before overhead. Location ingest and matching compute generate different loads; most updates should not rebuild durable trip state.

## API and stored state

`POST /trips` uses an attempt ID. Drivers submit location with a freshness boundary and accept offers by ID. Store nearby coordinates in a short-lived geospatial index; maintain durable trip and driver assignment state in a separate correctness path.

## Follow the request

1. Filter candidate driver locations by freshness and service area, then rank a small nearby set using feasible travel estimates.
2. Give offers deadlines and record which trip or driver they cover.
3. Atomically accept assignment so two riders cannot get the same driver's committed availability. Retry or expire losing offers deliberately.
4. Keep rider app state recoverable by querying the trip ID after reconnect. Use explicit consent and access controls on location.

## Failure and recovery

A driver receives two offers while one accepted response is delayed. The matching coordinator might retry, but the durable assignment invariant prevents a second active trip. Reconcile the uncertain offer before showing either user an invented success. Track acceptance latency, stale locations, reassignment and conflicting-state attempts.

## Tradeoffs and production signals

A broad search raises match rate in sparse areas but costs more and may worsen pickup time. Partition by geography without ignoring edge crossings and busy cells. Separate approximate discovery from authoritative assignment and test actual travel assumptions.

## Practice

Does location accuracy of 20 meters guarantee nearby matches are quick to reach?

<details>
<summary>Worked answer</summary>

No. Roads, bridges, stale updates and pickup constraints matter. Use an appropriate travel estimate for a bounded candidate set and reveal uncertainty instead of equating geometric distance with arrival time.

</details>

[Further reading](https://postgis.net/docs/ST_DWithin.html)
