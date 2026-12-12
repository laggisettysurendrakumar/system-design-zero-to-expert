# API versioning

[Previous lesson](17-session-based-authentication.md) · [Module index](README.md)

**Learning goal** · Design a price migration and prove that old and new clients interpret the same purchase correctly.

**Before you begin** · Review [REST resources](06-rest-apis.md). A contract includes the units and meaning of each field.

## What it means

**API versioning** gives clients a way to select a particular API contract while the service evolves. The contract covers field names and types, the meaning of values, default behavior and errors. A service can expose versions through separate paths or through the representation requested by the client.

## Why it matters

Client applications and servers often ship on different schedules. A breaking change can cause an older client to misread a valid response even when the network works perfectly. Versioning gives consumers time to migrate while the provider maintains a clearly defined old contract.

## Apply the concept

**How do you ship a new price format while old mobile apps still run?**

Changing an amount from rupees to paise in the same numeric field silently changes behavior. A version can live in a path or negotiated media type. Document which clients you support.

Introduce an explicit amount-in-minor-units and currency representation. Keep the old representation on the old contract. Run both through one domain calculation so tax rounding stays consistent. Use contract tests for representative clients and track version usage before deprecation. Store enough precision to satisfy both contracts during migration.

## A cinema ticket costs ₹249.50

The older client expects an exact decimal string in rupees and the new client expects an integer count of paise plus a currency code. For INR, 100 paise make one rupee. The server stores 24,950 paise and renders two representations from the same confirmed quote.

1. Capture an old response and a real client expectation. For version one, the field price must contain the string 249.50, including two decimal places.
2. Add a second representation with amountMinor equal to 24950 and currency equal to INR. Route each request to the contract the client selected.
3. Apply discounts and taxes once before rendering either version. Round according to the agreed pricing policy at that calculation boundary.
4. Compare totals on both paths and keep the old representation available during migration. Include the selected version in any response cache key.

```mermaid
flowchart TD
    Q[Compute final quote once] --> P[24950 paise]
    P --> V{Requested contract}
    V -->|v1| A[Decimal rupee string]
    V -->|v2| B[Integer paise and currency]
    A --> T[Compare normalized totals]
    B --> T
```

If the server quietly writes 24950 into a field interpreted as rupees, the old client could show ₹24,950, a hundredfold error. A successful HTTP response would hide the defect. Test what users see and what the payment service records.

Suppose 2% of 60,000 daily requests still use v1. That is 1,200 requests per day. Count distinct clients and integration owners too. A single partner may account for most calls while an infrequent monthly process never appears in a one-week report. Keep version-specific rollback possible until you know which callers can recover.

## Try it yourself · Round-trip exact INR amounts

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
from decimal import Decimal

def render(paise):
    old = {"price": format(Decimal(paise) / 100, ".2f")}
    new = {"amountMinor": paise, "currency": "INR"}
    return old, new

for amount in (0, 1, 24950):
    old, new = render(amount)
    assert Decimal(old["price"]) * 100 == new["amountMinor"]
    print(old["price"], new["amountMinor"])
```

<details>
<summary>Expected output and what to change</summary>

```text
0.00 0
0.01 1
249.50 24950
```

The one-paisa case catches accidental whole-rupee truncation. Add 19999 and predict the string. The conversion factor here belongs to INR. A multi-currency implementation needs explicit currency rules and supported amount limits.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/01-rest-api/README.md).** List the fields in the original hold response. Sketch a version that changes the expiry representation and write one compatibility assertion for an existing consumer.

## Change a shipping address without breaking old clients

Version one represents an address as a single display string. A new courier integration needs structured lines and a postal code. Replacing the string with an object under the same field name breaks clients that render the string directly. Test the actual behavior of your oldest supported client.

One option is to keep the old response and introduce a version with explicit address fields. Store the authoritative structured representation once, and derive the old display format from it. The reverse conversion can be ambiguous. An apartment number or postal code may be absent in old data, so allow a documented migration path that asks the user for missing information.

**Make a prediction.** Is every old address ready once the database column exists?

<details>
<summary>Compare your reasoning</summary>

Check real rows for missing fields and run contract tests against old and new responses. Schema deployment and data migration are different milestones.

</details>

## Practice

A mobile app rejects unknown enum values. Is adding a new payment status safe?

<details>
<summary>Worked answer</summary>

Only if the client contract permits unknown values and the deployed clients handle them. Test actual parsers. Map new internal states into old public states or release a new contract.

</details>

## Interview follow-up

What evidence supports retiring version one?

<details>
<summary>Compare your reasoning</summary>

Observed traffic by authenticated client version, an announced support window and a tested migration. Rare monthly integrations require a longer observation period than daily clients.

</details>

## Design review

**When is adding a field risky?**

<details>
<summary>Worked answer</summary>

Some deployed readers reject unknown properties or rely on exact serialized content. Run the oldest supported parser against the candidate response before declaring compatibility.

</details>

**How do you recover if a new client displays the wrong price?**

<details>
<summary>Worked answer</summary>

Stop the affected purchase flow, restore the last correct representation for that client and compare stored quote IDs against payment amounts. Avoid silently sending an old format to a parser expecting the new one.

</details>

## What to remember

Version the behavior consumers depend on. Derive representations from one business decision and compare normalized values before retiring a contract.

[Continue to API pagination](19-api-pagination.md)

[Primary reading](https://google.aip.dev/185)
