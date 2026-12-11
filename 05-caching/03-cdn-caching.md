# CDN caching

[Previous lesson](02-client-side-caching.md) · [Module index](README.md) · [Next lesson](04-application-caching.md)

## What it means

**CDN caching** keeps response copies in shared locations near users on a content delivery network. A **cache key** identifies which requests may safely reuse a response. A **purge** asks the CDN to invalidate selected cached copies before their normal freshness lifetime ends.

## Why it matters

A shared edge cache serves the same poster to many customers without asking the origin every time. The same sharing that helps performance can serve the wrong language or expose private data if requests that should be distinct share a cache key.

## Everyday analogy

A neighborhood kiosk hands out copies of the same public flyer. The kiosk should separate English and Telugu versions and must never put one customer's receipt on the public shelf. The CDN cannot infer every business distinction from the URL alone.

## Follow a booking request

1. Cache public immutable poster files at versioned URLs. Look at how the CDN builds keys from host, path, query parameters, and headers.
2. Separate responses that vary by language or other negotiated content. Use the right HTTP headers and confirm the CDN's cache key policy actually honors the distinction.
3. Exclude personalized booking pages and reservation writes from shared caching. Do not cache an access-controlled response simply because the route is popular.
4. Test a hit, a cold miss, and a purge from multiple locations. A purge request being accepted does not establish that every edge has stopped serving the old object.

## Worked example

A CDN keys an event page only by path, but the origin uses language preferences to generate the result. The first request fills the cache with English. A Telugu reader then receives English. Use a language-specific path or a supported, bounded language key. Adding every arbitrary header to the key creates many copies and lowers reuse.

## Design tradeoffs and production signals

Choose edge cache lifetimes based on the impact of stale content. Watch cache age, hit/miss by route, origin load after a purge, and errors segmented by key dimensions. Version immutable assets instead of repeatedly purging them. If you allow stale content during origin failure, define which public responses may use it and for how long.

## Practice

A poster URL contains a tracking parameter that never changes the file. Should it always be part of the cache key?

<details>
<summary>Worked answer</summary>

No. If validated that it does not affect origin behavior, you can exclude it to improve reuse. Keep any parameter that actually changes content, authority, or intended version, and test that exclusion cannot mix private and public responses.

</details>

[Primary reading](https://www.rfc-editor.org/rfc/rfc9111.html)
