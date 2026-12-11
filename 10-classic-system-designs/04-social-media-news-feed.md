# Social Media News Feed

[Previous case](03-chat-and-messaging.md) · [Case index](README.md) · [Next case](05-notification-system.md)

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

## Tradeoffs and production signals

Fan-out on write speeds frequent reads but multiplies work on popular posts. Fan-out on read saves writes but can require many queries. Choose thresholds from actual follow distribution and freshness goals. Ranked pagination needs a stable snapshot/ranking policy to avoid repeats when posts move.

## Practice

An author followed by 2 million people posts once. Why not enqueue two million synchronous feed writes before returning success?

<details>
<summary>Worked answer</summary>

It makes the author's operation depend on huge derived work. Commit the post first, then use a pull-at-read path for very large publishers or a bounded asynchronous projection.

</details>

[Further reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/materialized-view)
