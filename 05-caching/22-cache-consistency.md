# Cache consistency

[Previous lesson](21-hot-keys.md) · [Module index](README.md) · [Next module](../06-distributed-systems/README.md)

**Before you start.** Know how versions order updates to the same record.

**Learning objective.** Define different freshness guarantees for public schedules and confirmed bookings.

## What it means

**Cache consistency** is the agreement between cached copies and the authoritative data, under an explicit promise about what readers can see. **Read-your-writes** means someone who successfully made a change can see that change on a subsequent read, even if other users temporarily see an older copy.

## Why it matters

“The cache is consistent” is too vague. The same application may tolerate an old poster but cannot tell a customer that a completed purchase did not happen. State the promise separately for each route.

## Everyday analogy

A cinema uses one official ledger and several noticeboards. Visitors can accept a noticeboard being a little old. A cashier who just recorded your booking should verify the ledger before claiming it does not exist.

## Follow a booking request

1. Define the allowed age or version for each response: public schedule, account bookings, and checkout are different.
2. Tag cached values with a source version. On a customer's read after a write, require at least the committed version, or bypass the cache and choose a sufficiently fresh source.
3. Invalidate or update derived data reliably. Reject earlier generations if a slow reader can refill an old copy after an update or deletion.
4. Test restart, lost events, out-of-order updates and fallback conditions. Compare user-visible responses with the promised condition, not just cache uptime.

## Worked example

A buyer completes booking version 12. Their next read finds cached version 11, and a follower also shows 11. The API can require a version of at least 12 and fetch from the writer, or wait with a bounded deadline for a verified follower. Refreshing from the stale follower and resetting TTL does not solve the problem.

## Decision walkthrough — Open confirmed booking

A cinema customer confirms booking B42 at version 18. The browser has version 16 and Redis has 17. Clearing the browser alone still exposes an older result. Carry the minimum required version to the read path, bypass older copies and fetch from a source that can satisfy it. If the source is unreachable, retain the confirmation and show pending status. An empty stale result should never prompt another payment.

```mermaid
flowchart TD
  A["Open confirmed booking"] --> B{"Cache meets required version?"}
  B -->|Yes| C["Show verified result"]
  B -->|No| D["Query authoritative source"]
  D --> E{"Required version available?"}
  E -->|Yes| C
  E -->|No| F["Retain confirmation and show pending"]
```

**A second domain.** A school publishes a timetable that may lag one minute, while a teacher must immediately see a saved correction. Apply a version floor to that teacher’s session and keep the inexpensive shared view for other readers within its freshness budget.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
versions = [16,17,18]
for floor in [16,18,19]:
    print(next((v for v in versions if v>=floor),"pending"),end=" ")
```

Expected output

```text
16 18 pending
```

The list represents browser, shared store and writer in lookup order. At floor 19 even the writer falls short. The model assumes versions from one ordered history. In Lab 06 identify where a cached value would need a version field.

## Design tradeoffs and production signals

Use the least expensive guarantee that satisfies each use case. A short TTL can bound reuse of one insertion but not reliably bound source staleness. Version checks, invalidation and authoritative reads have different costs and limits. Monitor stale versions served, repairs, read-after-write failures, and the proportion of requests that bypass cache.

## Practice

An old event appears minutes after deletion because a delayed cache fill reinserted it. Which mechanism would prevent the late write from being treated as current?

<details>
<summary>Worked answer</summary>

Use a retained deletion marker or version/generation check that rejects the old fill, or require an authoritative read where deletion must be immediate. Expiring an old entry alone leaves the late refill race open.

</details>

## Interview scenario

If 2% of 5,000 reads per second need a writer fallback, what capacity is required?

<details>
<summary>Worked answer</summary>

Allow 100 additional reads per second under that mix. Test an invalidation outage too, because many more requests may suddenly require the writer.

</details>

## What to remember

Specify what the reader must see and what the UI should do when no available copy qualifies.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/cache-aside)
