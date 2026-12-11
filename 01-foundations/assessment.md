# Launch review for a small cinema

You are reviewing a design with a product manager who expects 12,000 booking attempts in the busiest five minutes. One worker sustained 25 attempts per second in a test with the same mix of requests. The team plans for 80% of that tested rate and wants to survive the loss of one worker. Each successful booking creates a 2 KB record. Assume 75% succeed, one record per success, decimal units and three full copies. These are exercise inputs.

## Work on paper first

1. Calculate the mean arrival rate during the five-minute window. Find the smallest worker count that can carry that rate after one failure. Identify one reason queues might grow anyway.
2. Calculate the new logical data and total replicated payload for the window. Explain why multiplying by the transaction count alone cannot give a disk budget.
3. Two workers can claim the last seat. Write the invariant in one sentence and name the component that decides the winner. What happens if the winner loses its response?
4. The booking database becomes unreachable from one region for three minutes. Decide what users there can see when browsing, what happens when they press Confirm and what evidence is needed to show success after the link recovers.
5. Of the 12,000 attempts, 11,970 produced a correct, timely response, including valid sold-out decisions. Calculate request availability for the window. Explain how it differs from the 75% purchase success assumption.

<details>
<summary>Worked design and review criteria</summary>

1. Five minutes is 300 seconds. The arrival rate is 12,000 / 300 = 40 attempts/s. Each worker contributes 25 × 0.80 = 20 planned attempts/s. Two surviving workers suffice for the assumed rate, so deploy at least three to survive one worker loss. A two-second burst, uneven routing or a shared database limit can still cause waits. Ask for per-second arrival counts and tail latency.
2. Expect 9,000 bookings × 2 KB = 18 MB of logical payload. Three copies hold 54 MB. Measure indexes, transaction logs, backups, space for growth and retention separately. A claim that the whole database needs only 54 MB overlooks those costs.
3. At most one confirmed booking owns each seat for a given show. One design uses a unique seat-and-show claim and records the operation ID and result in the same transaction. On a retry, read the outcome associated with that buyer and operation. Inspect committed records to distinguish a duplicate request from a second booking.
4. A region may show a dated cached seat map. If it cannot reach the authority and has no preallocated rights, it cannot safely confirm a new claim. Make that outcome visible. For a previously submitted request with an uncertain result, reconcile the operation ID before trying again.
5. The fraction is 11,970 / 12,000 = 99.75%. A correct sold-out response serves the API contract even though it creates no purchase. A service could sell very few seats and still be operating correctly.

</details>

**Change one assumption.** Sales actually arrive in 60 seconds. Recalculate the worker count without changing total payload. The rate becomes 200/s, requiring ten surviving workers and eleven total for the stated single-worker failure. If the database cannot handle 200 attempts/s, this worker calculation alone cannot meet the goal.

[Foundations lessons](README.md)
