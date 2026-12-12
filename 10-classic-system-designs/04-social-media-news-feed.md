# Social Media News Feed

[Previous case](03-chat-and-messaging.md) · [Case index](README.md) · [Next case](05-notification-system.md)

**Before you start.** Know how a sorted list and a pagination cursor work.

**Learning objective.** Choose when to prepare feed entries and protect readers after access changes.

## What we are building

A news feed shows recent or ranked posts from accounts a person follows. The main decision is whether to prepare parts of a feed when a post is written, build it when a user reads, or combine both.

## Scope and promises

Support publishing, a paginated home feed, follow changes, and prompt protection of private or deleted posts. Assume 5,000 posts/s peak and home feed reads of 50,000/s; some writers have millions of followers. The first design ranks by recency with a stable tie-breaker.

## Size the first version

At 200 typical followers per post, preparing 5,000 feeds' worth of writes each second would mean roughly 1 million insertions/s before skipping inactive users. A single popular account can be much more expensive. Budget queue and storage for normal and exceptional publishers separately.

## API and stored state

`POST /posts`, `GET /feed?after=...`, and follow/unfollow operations. Keep authoritative posts and relationships separate from derived feed entries storing post ID, rank inputs and order keys. A private post's access policy must be independently verified.

## Follow the request

1. Publish a post durably and emit a versioned event.
2. Fan out to active followers for ordinary accounts. For large publishers, keep a source list and merge it at read time.
3. Merge candidate IDs, filter by current visibility and deletion, then present ordered results with a stable cursor.
4. Cap per-feed retention and track stale projections. An unfriend or privacy change can require immediate authorization enforcement independent of feed storage.

## Failure and recovery

Fan-out falls behind in one region and a creator deletes a post. Old derived feed entries can still point to it. Enforce deletion and access on the hydration path, then repair projected IDs asynchronously. Monitor feed freshness, missing content, read fan-out and logged decisions about privacy.

## High-level design (HLD)

The post service stores authoritative content. A worker expands ordinary posts into follower inboxes. The home feed reader combines these references with recent posts from high-fan-out authors and checks current visibility before responding. A delayed queue can make the home feed incomplete temporarily. A publisher’s own page can read the authoritative post directly. Avoid copying private post bodies into every follower inbox.

```mermaid
flowchart TD
  A["Publisher"] --> B["Post service"]
  B --> C["Post and visibility store"]
  B --> D["Publication outbox"]
  D --> E["Fan-out worker"]
  E --> F["Follower inbox references"]
```

## Low-level design (LLD) and data model

Store Post(id, author, createdAt, audience, version, deleted), Follow(reader, author, state) and Inbox(reader, postId, orderKey). Enforce uniqueness on reader and post ID. Sort by created time and post ID descending. Use the last examined pair as a cursor when filtering inaccessible posts. Cap the number examined per request so a feed with many deleted entries cannot force an unlimited scan. Check authorization again when expanding references.

## Cinema walkthrough

1. A cinema posts a trailer to followers. The worker inserts a reference per active follower and ignores duplicate deliveries.
2. A celebrity shares the trailer. Read the celebrity’s recent posts during feed assembly instead of creating millions of immediate writes.
3. The cinema withdraws the trailer. Mark it unavailable at the source immediately and clean up delayed inbox entries separately.

**Compare another domain.** A university publishes notices to course rosters. A withdrawn student must lose access even while old feed entries remain. Recheck the current roster before returning a restricted notice.

## Cost model and scaling stages

At one million insertions per second, a ten-minute burst produces 600 million references. At an illustrative 40 bytes each that is 24 GB before indexes. At 0.10 units per million operations, the burst costs 60 units for writes alone. Pulling popular authors on read shifts part of that cost to 50,000 reads per second.

1. **Start.** Begin with recency queries and a deterministic tie-breaker.
2. **Scale.** Precompute active readers’ inboxes when read latency rises. Switch exceptional authors to read-time merging when fan-out delay exceeds the target.
3. **Recover.** Rebuild missing references from durable posts and recheck permissions before serving the repaired view.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
inbox = [(10,3),(10,2),(9,1)]
popular = [(10,3),(11,4)]
removed = {2}
feed = sorted(set(inbox+popular),reverse=True)
print([p for t,p in feed if p not in removed])
```

Expected output

```text
[4, 3, 1]
```

Post 3 appears through both paths but is returned once. Post 2 is excluded despite a stored reference. Lab 17 demonstrates why a read model can lag the source. Repeat the example after changing the audience instead of deleting a post.

## Tradeoffs and production signals

Fan-out on write speeds frequent reads but multiplies work on popular posts. Fan-out on read saves writes but can require many queries. Choose thresholds from actual follow distribution and freshness goals. Ranked pagination needs a stable snapshot/ranking policy to avoid repeats when posts move.

## Practice

An author followed by 2 million people posts once. Why not enqueue two million synchronous feed writes before returning success?

<details>
<summary>Worked answer</summary>

It makes the author's operation depend on huge derived work. Commit the post first, then use a pull-at-read path for very large publishers or a bounded asynchronous projection.

</details>

## Interview scenario

How do you avoid an empty page when the first ten entries are no longer visible?

<details>
<summary>Worked answer</summary>

Fetch references in bounded batches and advance over examined entries. Stop at the work budget or target page size and return a continuation cursor if necessary. Do not expose inaccessible content or counts.

</details>

## What to remember

Optimize the cost of preparing references while keeping permission decisions current at read time.

## Further reading and practice

[C# lab — cqrs](../hands-on-labs/csharp/17-cqrs/README.md)

[Further reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/materialized-view)
