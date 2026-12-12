# CDN and Edge Computing

[Previous lesson](08-forward-proxy.md) · [Module index](README.md) · [Next lesson](10-rate-limiting.md)

**Before you start.** Know that an origin serves the original file and a URL can include a query string.

**Learning objective.** Choose when two visitors may share a response and estimate the cost of a cold cache.

## What it means

A **content delivery network (CDN)** serves or forwards requests from a network of locations near users. The **edge** is the location that first handles a request on that network. The **origin** is the authoritative service. **Edge computing** means doing some computation at that edge, not just storing copies there.

## Why it matters

A user may be far from the origin. An edge location can deliver commonly requested content quickly and reduce work at the origin. It can also do simple work near the user, like choosing a language redirect. An edge response is not automatically current or authorized for the next visitor.

## Everyday analogy

A library puts popular books in neighborhood branches instead of making every reader travel downtown. A branch copy is fast to reach but can be out of date. Unlike a library book, a CDN cached response may depend on a URL, headers, or parameters, not just a title.

## Follow a booking request

1. A customer requests a versioned poster file. The CDN builds a **cache key**, a lookup label for requests that can share the same response.
2. A valid cached copy is a **hit**. If no usable copy is present, a **miss** usually leads to a request to the origin or another cache tier.
3. Versioned posters can be reused broadly. A personalized booking receipt should not be stored in a shared CDN cache; configure appropriate origin cache directives and verify the CDN honors them.
4. A seat-reservation write still goes to the authoritative booking service. The edge must not confirm it from nearby cached data.

## Worked example

During a sale, 1,000 poster requests arrive per second and 95% hit the CDN. In a simple model with no shield tier or background revalidation, roughly 50 requests/s reach the origin. A purge or new file version can briefly lower the hit rate and make origin traffic spike. Use versioned static URLs and test a cold-cache surge, not just a warm demo.

## Why the first minute of a premiere is different

At 1,000 poster requests per second a drop from 95% hits to 80% sends 200 requests per second to the origin instead of 50. For a 400 kB poster that changes origin transfer from 20 MB/s to 80 MB/s using decimal units. Viewers still receive the same file. The extra transfer occurs between the origin and the delivery network.

An edge function can turn a supported language choice into a small set of variants. If the cinema serves different artwork in English and Telugu, keep language in the cache key. A campaign tag that never affects the response can be excluded after checking the origin behavior. Including every tag wastes space. Excluding a real variant can serve the wrong artwork. Give each release a new versioned URL and keep the previous file available while older pages still reference it.

**Learning platform.** A public course diagram can be shared across a class. A marked assignment contains personal feedback and should bypass shared caching. If the diagram origin fails, a previously stored public copy may be acceptable within an explicit stale-serving policy. If a grade cannot be fetched, report it as unavailable.

```mermaid
flowchart TD
  A[Edge request] --> B{Public reusable file?}
  B -->|No| C[Bypass shared cache]
  B -->|Yes| D[Build version and language key]
  D --> E{Fresh entry?}
  E -->|Yes| F[Return local file]
  E -->|No| G[Fetch from origin]
  G --> H{Reusable response?}
  H -->|Yes| I[Store and return]
  H -->|No| J[Pass through without storage]
```

## Experiment — Which cache key returns the right poster?

Predict the output, then save this as `demo.py` and run `python3 demo.py`.

```python
requests = [("en", "a"), ("en", "b"), ("te", "a"), ("te", "b")]
for fields in [2, 1, 0]:
    cache = {}
    wrong = 0
    for req in requests:
        key = req[:fields]
        language = req[0]
        served = cache.setdefault(key, language)
        wrong += served != language
    print(fields, len(cache), wrong)
```

Expected output

```text
2 4 0
1 2 0
0 1 2
```

Each row shows fields retained, origin fills and incorrect replies for one file version. The full key stores four copies. Language alone gives two correct variants. The empty key gets three hits but returns English twice to Telugu readers. Test correctness before celebrating the hit rate.

**[C# lab](../hands-on-labs/csharp/06-redis-caching/README.md)** — Follow a cold catalog lookup and its warm repeat. Compare where the application builds its Redis key with where the CDN would build a poster key. The lab runs an application cache.

## Design tradeoffs and production signals

Cache durable public assets first. Treat cache keys as part of correctness: share only responses that can genuinely be reused across matching requests. Configure freshness explicitly, make purge scope deliberate, and use edge computation for small tasks with clear limits, not for inconsistent copies of booking logic. Watch cache-hit ratio by route, origin request rate, cache age, and latency by geography. A high overall hit rate can hide an overloaded uncached booking path.

## Practice

The event poster was cached for ten minutes, then the event was canceled one minute later. What should users see, and how would you design it?

<details>
<summary>Worked answer</summary>

A cached poster may remain until it expires or a purge takes effect. Do not use the poster as the authoritative cancellation signal. Keep status on a deliberately fresh route, or publish a new version and update references. Verify freshness at several edge locations before calling the change successful.

</details>

## Interview scenarios

1. An origin can serve 120 poster requests per second. What hit rate does it need at 1,000 requests per second?
2. A new poster has the wrong date. How do you replace it without flushing every file?

<details>
<summary>Worked answers</summary>

1. At most 12% may miss, so 88% hits just reaches the limit. Allow margin for bursts and independent regional caches.
2. Publish a corrected version under a new URL, update pages and invalidate the affected old entry if necessary. Verify each language variant at several locations and watch origin traffic.

</details>

## Key takeaways

A cache hit is useful only when the response is correct for the caller. Size the origin for a plausible drop in hits.

## References

[Primary reading](https://www.rfc-editor.org/rfc/rfc9111.html)
