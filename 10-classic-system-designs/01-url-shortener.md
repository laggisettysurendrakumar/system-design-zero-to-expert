# URL Shortener

[Case index](README.md) · [Next case](02-distributed-rate-limiter.md)

**Before you start.** Understand a redirect, a cache miss and a unique key.

**Learning objective.** Design editable redirects that remain safe to disable during a traffic burst.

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

## High-level design (HLD)

Separate the control path that edits a link from the serving path that answers scans. The redirect handler checks a versioned cache before reading the authoritative mapping. Emit a coarse click event after deciding the response. A full analytics buffer may drop approximate counts under the stated contract. A missing mapping decision must never be replaced with an arbitrary destination.

```mermaid
flowchart TD
  A["Poster scan"] --> B["Redirect handler"]
  B --> C["Versioned cache and mapping store"]
  B --> D["Click buffer"]
  D --> E["Aggregation worker"]
  E --> F["Daily counts"]
```

## Low-level design (LLD) and data model

Use Link(code, owner, target, version, state, expiresAt) and Creation(owner, requestId, code, inputDigest). Insert both rows in one transaction. Retrying a creation with a different digest returns a conflict. For edits, compare the expected version and increment it on success. Keep a disabled generation long enough to reject a stale fill. If immediate disablement is required, verify current authority on every redirect or explicitly bound the caching delay.

## Cinema walkthrough

1. A cinema prints one code for advance bookings and creates mapping version 1. A scan opens the current public show page.
2. When the room changes, the manager updates the destination with expected version 1. A second manager editing that same version must reload.
3. When sales close, publish disabled version 3. Reject a version 2 cache fill even if the slow read started before closing.

**Compare another domain.** A university prints an admissions link on prospectuses. Reusing the code for a different department years later could mislead former applicants. Reserve retired codes or document an expiry page.

## Cost model and scaling stages

At 2 million redirects per day, recording 100 bytes per event produces about 200 MB daily, over 30 times the 6 MB of new mappings. At a hypothetical 0.02 cost units per GB-month, keeping 30 days of raw clicks at steady state costs about 0.12 units per month before indexes, replication and queries.

1. **Start.** Serve indexed lookups and measure the busiest codes.
2. **Scale.** Add bounded caching for hot public codes and aggregate analytics outside the response path.
3. **Recover.** If cache generations disagree, bypass the cache under a source budget and verify disabled codes before restoring normal traffic.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
minimum = 3
for candidate in [1,2,3]:
    print("reject" if candidate<minimum else "check state",end=" ")
```

Expected output

```text
reject reject check state
```

Version 3 still requires a state check. A recent disabled mapping must not redirect. In Lab 06 identify the additional generation guard needed between a cache miss and its fill.

## Tradeoffs and production signals

Use unpredictable codes with database uniqueness rather than relying on truncated identifiers alone. Cache hot public reads when their freshness contract permits. Longer-lived redirects can reduce traffic but make corrections harder. Scale only after observing redirect tail latency and mapping/store saturation.

## Practice

At launch a single code receives 300 reads/s. Should you first shard the mapping table?

<details>
<summary>Worked answer</summary>

Not necessarily. The key stays on one shard. A scoped cache, local copies, or CDN handling can spread the hot reads. Check how quickly changes or disables must propagate before caching it widely.

</details>

## Interview scenario

Would a permanent redirect reduce origin traffic safely for the cinema poster?

<details>
<summary>Worked answer</summary>

A client can keep using an earlier destination after the manager edits it. Use a temporary redirect and explicit cache rules that match the correction deadline. Consider permanent redirects only for immutable mappings.

</details>

## What to remember

Separate link authority from analytics and test a delayed cache fill during disablement.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Further reading](https://www.rfc-editor.org/rfc/rfc9110.html)
