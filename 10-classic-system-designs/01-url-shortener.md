# URL Shortener

[Case index](README.md) · [Next case](02-distributed-rate-limiter.md)

## What we are building

A link service creates a short code that sends readers to a longer public URL. A theater can print one small link on a poster and update its landing page without reprinting, if editable links are part of the contract.

## Scope and promises

Create links, redirect valid links, allow authorized disablement, and collect approximate click counts. Assume 2 million redirects/day and 20,000 creates/day. Redirect p95 target is 100 ms in the serving region, excluding the destination. We don't fetch destinations as part of redirecting.

## Size the first version

Two million daily redirects average about 23/s. A launch burst at 20 times that is about 460/s. At 20,000 new links daily and 300 bytes of logical metadata each, new metadata is about 6 MB/day before indexes and replicas. One database plus a cache can be enough for the first version.

## API and stored state

`POST /links` takes a validated HTTP(S) destination and a request ID. `GET /r/{code}` returns a temporary redirect while links are editable. `DELETE /links/{code}` requires ownership and marks the mapping disabled. Store code, destination, owner, state, version and optional expiry under a unique code index.

## Follow the request

1. Generate a random code; atomically insert it and retry on uniqueness conflict. Reserve any user-selected alias through the same check.
2. Read mappings through a versioned cache. Keep positive and absent entry lifetimes distinct.
3. Return a redirect only for active, public mappings. Send coarse analytics asynchronously; a counter failure should not stop useful redirects.
4. Use an abuse-reporting and disablement path. Do not imply a short code is an authentication secret.

## Failure and recovery

A link is disabled just as an earlier cache miss loads the old mapping. A delayed fill can resurrect it. Record a version or disabled marker and refuse older fills when immediate removal matters; otherwise state the bounded lag accurately. Check cache version, disabled-link responses and origin load during a hot-key incident.

## Tradeoffs and production signals

Use unpredictable codes with database uniqueness rather than relying on truncated identifiers alone. Cache hot public reads when their freshness contract permits. Longer-lived redirects can reduce traffic but make corrections harder. Scale only after observing redirect tail latency and mapping/store saturation.

## Practice

At launch a single code receives 300 reads/s. Should you first shard the mapping table?

<details>
<summary>Worked answer</summary>

Not necessarily. The key stays on one shard. A scoped cache, local copies, or CDN handling can spread the hot reads. Check how quickly changes or disables must propagate before caching it widely.

</details>

[Further reading](https://www.rfc-editor.org/rfc/rfc9110.html)
