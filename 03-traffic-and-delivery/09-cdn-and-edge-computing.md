# CDN and Edge Computing

[Previous lesson](08-forward-proxy.md) · [Module index](README.md) · [Next lesson](10-rate-limiting.md)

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

## Design tradeoffs and production signals

Cache durable public assets first. Treat cache keys as part of correctness: share only responses that can genuinely be reused across matching requests. Configure freshness explicitly, make purge scope deliberate, and use edge computation for small tasks with clear limits, not for inconsistent copies of booking logic. Watch cache-hit ratio by route, origin request rate, cache age, and latency by geography. A high overall hit rate can hide an overloaded uncached booking path.

## Practice

The event poster was cached for ten minutes, then the event was canceled one minute later. What should users see, and how would you design it?

<details>
<summary>Worked answer</summary>

A cached poster may remain until it expires or a purge takes effect. Do not use the poster as the authoritative cancellation signal. Keep status on a deliberately fresh route, or publish a new version and update references. Verify freshness at several edge locations before calling the change successful.

</details>

[Primary reading](https://www.rfc-editor.org/rfc/rfc9111.html)
