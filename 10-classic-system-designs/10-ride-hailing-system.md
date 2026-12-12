# Uber-like Ride-Hailing System

[Previous case](09-distributed-web-crawler.md) · [Case index](README.md) · [Next case](11-distributed-payment-system.md)

**Before you start.** Understand a location update, an expiring offer and a conditional write.

**Learning objective.** Separate approximate nearby-driver discovery from an exclusive trip assignment.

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

## High-level design (HLD)

The location service maintains short-lived positions for available drivers. A matcher finds nearby candidates and issues offers with deadlines. The trip service is the only authority that can commit an assignment. A map update can be late without creating a second booking because presence does not establish ownership. A delivery channel informs both parties after the assignment commits and supports reconnect by trip ID.

```mermaid
flowchart TD
  A["Passenger request"] --> B["Matching service"]
  B --> C["Recent driver location index"]
  B --> D["Offer service"]
  D --> E["Atomic assignment store"]
  E --> F["Trip status updates"]
```

## Low-level design (LLD) and data model

Trip(id, rider, state, attemptId) identifies a request. Offer(id, tripId, driverId, expiresAt, state) represents an invitation. ActiveAssignment(tripId, driverId) has a unique constraint on each column. In a transaction verify that the offer is current, the trip is open and the driver remains free. Insert the assignment and move the trip to assigned together. If a reply is lost, an identical acceptance returns the existing trip. A competing offer receives a conflict.

## Cinema walkthrough

1. After a late film, two cinema customers request rides. The matcher offers driver D7 to one buyer while an older invitation remains in transit.
2. D7 accepts a current offer. The trip service commits the driver and trip pair before sending confirmation.
3. The older acceptance arrives. The uniqueness rule rejects a second active assignment. The unmatched rider receives another search without creating a duplicate trip.

**Compare another domain.** A field repair company assigns technicians to urgent calls. A technician may be nearby but already booked. Use the location index for candidate discovery and the dispatch ledger for the final commitment.

## Cost model and scaling stages

At 10,000 position updates per second and 150 bytes each, one peak hour produces 5.4 GB of raw position data. Keeping only a current 150-byte value for 50,000 drivers is about 7.5 MB before index overhead. If each of 200 trips per second sends three offers, a peak hour creates 2.16 million offers. At 0.10 units per million operations that is 0.216 units for offer creation alone.

1. **Start.** Start with one metro and one transaction boundary for trip assignment.
2. **Scale.** Partition candidate discovery by geographic cell. Search neighboring cells at boundaries and isolate dense venues without splitting the driver ownership rule.
3. **Recover.** Expire stale offers and recheck the durable assignment before redispatch. Rebuild the location view from fresh updates and restrict access to precise coordinates.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
assigned = {}
for trip,driver in [("T1","D7"),("T2","D7"),("T1","D8"),("T2","D8")]:
    if trip not in assigned and driver not in assigned.values():
        assigned[trip] = driver
print(assigned)
```

Expected output

```text
{'T1': 'D7', 'T2': 'D8'}
```

The serial model checks both uniqueness rules. A real implementation needs coordinated writes under concurrency. Lab 15 shows a workflow recovering between durable steps. Apply that idea to assignment and notification.

## Tradeoffs and production signals

A broad search raises match rate in sparse areas but costs more and may worsen pickup time. Partition by geography without ignoring edge crossings and busy cells. Separate approximate discovery from authoritative assignment and test actual travel assumptions.

## Practice

Does location accuracy of 20 meters guarantee nearby matches are quick to reach?

<details>
<summary>Worked answer</summary>

No. Roads, bridges, stale updates and pickup constraints matter. Use an appropriate travel estimate for a bounded candidate set and reveal uncertainty instead of equating geometric distance with arrival time.

</details>

## Interview scenario

A driver moves into a neighboring cell while an offer is outstanding. Should the cell change release the assignment?

<details>
<summary>Worked answer</summary>

No. Location is a discovery hint. Resolve the existing offer by ID and let the trip authority decide acceptance or expiry. Deduplicate driver candidates returned by multiple cells.

</details>

## What to remember

Keep fast-changing presence out of the ownership decision. Test both two drivers for one trip and two trips for one driver.

## Further reading and practice

[C# lab — saga pattern](../hands-on-labs/csharp/15-saga-pattern/README.md)

[Further reading](https://postgis.net/docs/ST_DWithin.html)
