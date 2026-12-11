# E-Commerce Platform

[Previous case](11-distributed-payment-system.md) · [Case index](README.md) · [Next case](13-ticket-booking-system.md)

## What we are building

An e-commerce platform helps buyers find items, add them to a cart, place an order and check order status. A cart is tentative; a confirmed order depends on actual inventory and payment evidence.

## Scope and promises

Start with one region, limited inventory and one currency. Assume 1,500 catalog requests/s, 100 checkouts/s and 1 million products. Search and recommendations may briefly lag, but shared inventory must not be oversold by reservation.

## Size the first version

If 100 checkouts/s each reserve a mean of three items, plan for about 300 item reservations/s before retries. Capacity may be limited by a single popular SKU rather than overall write availability. Track event- or SKU-level skew separately.

## API and stored state

`GET /products`, `PUT /cart/items/{id}`, `POST /orders` with an attempt key, and status by order ID. Store cart intent, immutable order price lines, inventory reservations with expiry, and payment and fulfillment references.

## Follow the request

1. Search a catalog index, but show that catalog availability is approximate.
2. At checkout revalidate price and inventory and create a time-bounded reservation with an explicit all-items policy.
3. Authorize payment outside long inventory locks. Record pending outcomes and finalize or compensate through a durable workflow.
4. Start fulfillment only after the confirmed state. Reuse idempotency keys and preserve historical order prices when catalog prices change.

## Failure and recovery

A promotion makes the last unit of an item popular. Multiple users see it in a stale catalog. The authoritative stock update allows only a valid reservation; the others get a clear conflict. Cache fixes improve display freshness but do not replace the invariant. Track hot SKUs, reservation expiry, oversell incidents and pending payment age.

## Tradeoffs and production signals

Begin with a well-structured single app and database if one team owns the workflow. Add independent search and workers for measured bottlenecks. Dividing inventory and orders into separate services adds reconciliation. Decide whether carts reserve stock and explain that policy directly to buyers.

## Practice

An order references a product whose current price changed overnight. Which price belongs on yesterday's receipt?

<details>
<summary>Worked answer</summary>

The confirmed order line price and applicable terms captured for that order, not the current catalog value. Separate historical financial records from live display data.

</details>

[Further reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/compensating-transaction)
