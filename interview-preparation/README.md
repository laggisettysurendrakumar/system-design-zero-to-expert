# A 45-minute design review

Spend five minutes on the user promise and exclusions, five on workload units, ten on the API and data model, ten on the request path, ten on failure and recovery and five on alternatives. Draw one write all the way to durable acknowledgement. When the interviewer changes a constraint, identify the first assumption that breaks before adding components.

**Senior exercise** · A checkout times out after commit. Show the unique operation key, retry result and verification query. **Architect exercise** · A region disappears. Identify the writer, acceptable data loss, promotion authority and evidence needed before reopening.

Avoid equating users with requests, averaging percentiles or presenting a diagram without a failure path.

## Practice questions

Follow each answer link after attempting the question.

- Would two healthy servers guarantee reliable bookings? [Answer](../01-foundations/01.md)

- Why can adding workers slow the database? [Answer](../01-foundations/02.md)

- Can we average each server’s p99 to get the fleet p99? [Answer](../01-foundations/03.md)

- Can preallocating 50 tickets to each region avoid coordination? [Answer](../01-foundations/04.md)

- Does a one-second average replication lag guarantee prices are at most one second old? [Answer](../01-foundations/05.md)

- Which estimate deserves measurement first? [Answer](../01-foundations/06.md)

- Which requirement can we relax under load? [Answer](../01-foundations/07.md)

- When is a higher utilization target justified? [Answer](../01-foundations/08.md)

- Can two replicas meet five nines if their only gateway is available 99.9% of the time? [Answer](../01-foundations/09.md)

- Why can automatic failover increase risk? [Answer](../01-foundations/10.md)

- When should we deliberately keep state on a worker? [Answer](../01-foundations/11.md)

- Why might one network see an old address while another sees the replacement? [Answer](../02-networking-and-apis/01.md)

- Why can two requests on one TCP connection stall together? [Answer](../02-networking-and-apis/02.md)

- Can a 504 gateway timeout prove that a hold failed? [Answer](../02-networking-and-apis/03.md)

- Why can early data be risky for a booking? [Answer](../02-networking-and-apis/04.md)
