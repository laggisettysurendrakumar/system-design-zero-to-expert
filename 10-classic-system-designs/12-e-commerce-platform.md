# E-Commerce Platform

[Previous case](11-distributed-payment-system.md) · [Case index](README.md) · [Next case](13-ticket-booking-system.md)

**Before you start.** Know how a shopping cart differs from a committed reservation.

**Learning objective.** Build a checkout that preserves quoted prices and prevents overselling a popular item.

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

## High-level design (HLD)

Catalog and search serve product details from read-optimized copies. A cart stores purchase intent. Checkout obtains a current quote, reserves inventory and creates an order under a stable attempt key. A payment workflow confirms or releases those reservations. Fulfillment starts from a committed paid order. Separate stock authority from the display so that a stale badge cannot sell the last unit twice.

```mermaid
flowchart TD
  A["Cart submission"] --> B["Checkout coordinator"]
  B --> C["Price and inventory authority"]
  B --> D["Order and reservation records"]
  D --> E["Payment workflow"]
  E --> F["Fulfillment requests"]
```

## Low-level design (LLD) and data model

CartLine(cartId, sku, quantity) can change until checkout. OrderLine(orderId, sku, unitPriceMinor, quantity, quoteVersion) preserves the agreed price. Reservation(orderId, sku, quantity, expiresAt, state) identifies temporary ownership. In a single inventory database, process SKUs in a stable order, decrement available units conditionally and roll back if any line fails. Across separate owners, expose pending status and compensate each acquired reservation once. Check the order key before creating another order.

## Cinema walkthrough

1. A cinema sells a family snack bundle alongside tickets. A buyer puts two popcorn tubs and one drink into a cart. No stock has moved yet.
2. At checkout the last drink is already reserved. Undo the temporary popcorn reservation and offer the updated cart for explicit approval.
3. The buyer accepts a popcorn-only order. Save the agreed price and reserve two units before payment. A retry retrieves that order by its attempt key.

**Compare another domain.** A hardware retailer may allow backorders for common screws while refusing them for limited tools. Represent backorder approval explicitly. Avoid showing an immediately available delivery date for an item that still needs procurement.

## Cost model and scaling stages

At 100 checkouts per second and three items per checkout, a ten-minute peak generates 180,000 reservation attempts. At 200 bytes per reservation the raw footprint is about 36 MB if all succeed. At an illustrative 0.15 units per thousand operations, one write per attempted item would cost 27 units before releases, confirmations and indexes.

1. **Start.** Start with transactional inventory and a catalog view in one region.
2. **Scale.** Scale catalog reads separately and isolate contested SKUs. Use per-item contention measurements before splitting inventory ownership.
3. **Recover.** Reconcile expired reservations with payment state. Release stock once, repair derived availability and compare paid orders with fulfillment requests.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
stock = {"popcorn":3,"drink":0}
for cart in [{"popcorn":2,"drink":1},{"popcorn":2}]:
    if all(stock.get(k,0)>=n for k,n in cart.items()):
        for k,n in cart.items():
            stock[k] -= n
    print(stock["popcorn"],end=" ")
```

Expected output

```text
3 1
```

The first cart leaves popcorn unchanged. The second consumes two. The exercise assumes positive quantities and sequential requests. Lab 17 demonstrates separate decision and display models. A production inventory check and decrement must be atomic.

## Tradeoffs and production signals

Begin with a well-structured single app and database if one team owns the workflow. Add independent search and workers for measured bottlenecks. Dividing inventory and orders into separate services adds reconciliation. Decide whether carts reserve stock and explain that policy directly to buyers.

## Practice

An order references a product whose current price changed overnight. Which price belongs on yesterday's receipt?

<details>
<summary>Worked answer</summary>

The confirmed order line price and applicable terms captured for that order, not the current catalog value. Separate historical financial records from live display data.

</details>

## Interview scenario

How should checkout handle a price change after the cart was created?

<details>
<summary>Worked answer</summary>

Apply the documented quote validity rule. If a quote has expired, show the new total before commitment and ask for explicit acceptance. Store the accepted price on the order rather than looking up the current catalog price later.

</details>

## What to remember

Separate browsing, intent, reservation and sale. Each needs a different freshness and recovery rule.

## Further reading and practice

[C# lab — cqrs](../hands-on-labs/csharp/17-cqrs/README.md)

[Further reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/compensating-transaction)
