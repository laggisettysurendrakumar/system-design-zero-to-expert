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

## Networking and API decisions

- Would upgrading the gateway change its upstream database latency? [Answer](../02-networking-and-apis/05.md)
- When is PUT a sensible alternative? [Answer](../02-networking-and-apis/06.md)
- How would you budget query cost? [Answer](../02-networking-and-apis/07.md)
- How do you evolve a message safely? [Answer](../02-networking-and-apis/08.md)
- Why is gateway-only authorization insufficient? [Answer](../02-networking-and-apis/09.md)
- How do you detect a healthy TCP connection with an unusably slow reader? [Answer](../02-networking-and-apis/10.md)
- When should the client fetch a snapshot? [Answer](../02-networking-and-apis/11.md)
- An event arrives after the old response closes. How does the client recover? [Answer](../02-networking-and-apis/12.md)
- What does a valid login establish after a support role was removed? [Answer](../02-networking-and-apis/13.md)
- How can key rotation avoid a burst of failures? [Answer](../02-networking-and-apis/14.md)
- Why request a narrower scope than the user’s full permissions? [Answer](../02-networking-and-apis/15.md)
- Can the frontend send its ID token to authorize a booking API call? [Answer](../02-networking-and-apis/16.md)
- What if the session store is unavailable during checkout? [Answer](../02-networking-and-apis/17.md)
- What evidence supports retiring version one? [Answer](../02-networking-and-apis/18.md)
- Does this guarantee a stable snapshot? [Answer](../02-networking-and-apis/19.md)
- What is the difference between a quota and an authorization decision? [Answer](../02-networking-and-apis/20.md)
- How does .NET HTTP client lifetime affect routing after a DNS change? [Answer](../02-networking-and-apis/21.md)
