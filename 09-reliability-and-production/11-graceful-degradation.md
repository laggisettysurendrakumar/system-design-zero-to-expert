# Graceful Degradation

[Previous lesson](10-failure-modes.md) · [Module index](README.md) · [Next lesson](12-fault-tolerance.md)

## What it means

**Graceful degradation** is intentionally reducing a service's features or quality during stress while preserving its most important promises. It should be visible where it changes what users can rely on.

## Why it matters

Optional work must not take down checkout when a dependency is failing. A smaller truthful experience is often better than a full-looking experience that silently confirms actions it cannot guarantee.

## Everyday analogy

A cinema may stop selling snacks so staff can seat the audience. It still has to tell people if a show is canceled. Removing conveniences isn't permission to misstate critical results.

## Follow a booking request

1. Classify checkout, seat availability, recommendations and analytics by priority.
2. Give optional calls independent deadlines; omit recommendations when they fail.
3. If seat ownership is uncertain, keep public browsing if safe but state that booking is unavailable or pending rather than showing false success.
4. Monitor when fallback activates and how long customers see it, and restore features gradually.

## Worked example

Search has an 800 ms deadline and optional recommendations can take 2 seconds. Waiting for them loses an otherwise useful page. A 100 ms optional budget plus a visible simplified screen can preserve the search path. That does not justify using a stale quote to charge the user.

## Design tradeoffs and production signals

Design fallbacks with explicit user impact, freshness limits and capacity. Test that the optional path cannot starve the core. Track fallback frequency, required feature success and failure recovery. Do not let fallback become a permanent invisible outage.

## Practice

Can a degraded checkout return a successful reservation from a cached seat map?

<details>
<summary>Worked answer</summary>

No. The map is read information, not authority to grant ownership. Degrade to browsing or a truthful pending/unavailable response.

</details>

[Primary reading](https://sre.google/sre-book/handling-overload/)
