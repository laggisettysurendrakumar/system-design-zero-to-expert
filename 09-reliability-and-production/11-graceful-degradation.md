# Graceful Degradation

[Previous lesson](10-failure-modes.md) · [Module index](README.md) · [Next lesson](12-fault-tolerance.md)

**Before you start.** Recognize dependencies that are optional for a request.

**Learning objective.** Decide which parts of a checkout can be omitted safely.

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

## Decision walkthrough — Build show page

Search has an 800 ms deadline. The cinema can produce show details in 250 ms but personalized suggestions take two seconds. Start independent work together, reserve 100 ms for serialization and stop waiting for optional results by 700 ms. Return usable show details and an explicit unavailable state for recommendations. A failed seat authority is different. Offer browsing without claiming a booking. Restore optional traffic gradually so recovery does not exhaust the same dependency again.

```mermaid
flowchart TD
  A["Build show page"] --> B{"Optional data ready?"}
  B -->|Yes| C["Include recommendations"]
  B -->|No| D["Wait within optional budget"]
  D --> E{"Suggestions arrive in time?"}
  E -->|Yes| C
  E -->|No| F["Serve core details only"]
```

**A second domain.** A grocery service may omit recipe suggestions during a surge. It cannot substitute yesterday’s stock count for a confirmed purchase. If live stock cannot be checked, preserve the basket and invite a later retry.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for delay in [100,600,2000]:
    include = delay<=700
    print((max(250,delay if include else 700)+100,include),end=" ")
```

Expected output

```text
(350, True) (700, True) (800, False)
```

The model waits until the optional cutoff. Returning as soon as core details are ready can reduce delay further. In Lab 04 distinguish a failed optional route from the route needed to reserve a seat.

## Design tradeoffs and production signals

Design fallbacks with explicit user impact, freshness limits and capacity. Test that the optional path cannot starve the core. Track fallback frequency, required feature success and failure recovery. Do not let fallback become a permanent invisible outage.

## Practice

Can a degraded checkout return a successful reservation from a cached seat map?

<details>
<summary>Worked answer</summary>

No. The map is read information, not authority to grant ownership. Degrade to browsing or a truthful pending/unavailable response.

</details>

## Interview scenario

What prevents a fallback page from hiding a permanent failure?

<details>
<summary>Worked answer</summary>

Measure fallback frequency, duration and recovery separately from HTTP success. Alert on sustained degraded operation and periodically probe the dependency under limits.

</details>

## What to remember

Keep the core promise truthful. Expose degraded modes to both customers and operators.

## Further reading and practice

[C# lab — reverse proxy](../hands-on-labs/csharp/04-reverse-proxy/README.md)

[Primary reading](https://sre.google/sre-book/handling-overload/)
