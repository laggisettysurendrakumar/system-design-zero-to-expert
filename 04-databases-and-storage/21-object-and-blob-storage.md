# Object and Blob Storage

[Previous lesson](20-optimistic-and-pessimistic-concurrency.md) · [Module index](README.md) · [Next lesson](22-database-connection-pooling.md)

**Before you start.** Distinguish a file from its database metadata.

**Learning objective.** Recover an interrupted receipt upload without exposing a missing file.

## What it means

**Object storage** keeps files or other byte sequences as objects addressed by names called keys, usually within a bucket or container. A **blob** is a large or small block of bytes treated as a unit. An object can also have metadata, such as content type, checksum, or version.

## Why it matters

Booking services need to store posters, PDFs, and other data that do not fit neatly into transactional rows. A database can keep searchable IDs, ownership, and status while object storage holds the bytes. This separation reduces database workload but creates two systems whose states must be reconciled.

## Everyday analogy

A library keeps a catalog card in a drawer and the book on the shelf. A catalog entry can point to the book, but if the book was never shelved or later moved, the reference is not enough. With objects, permissions and versioning also matter.

## Follow a booking request

1. Record the receipt job and ownership inside the booking database.
2. Write the generated PDF using a stable object key; check permissions independently of whether that key is easy to guess. Verify the upload result and checksum when needed.
3. Mark the database record ready after the object is durable under the provider's contract. Handle follow-up if the upload succeeded but the marking write failed.
4. Authorize each download, for example through a short-lived signed URL if appropriate. Treat possession of that URL as permission for its scope and lifetime; keep it out of public logs.

## Worked example

At 500 KB per PDF, 100,000 receipts are about 50 GB in decimal units before versions, replicas, or exports. Adding those files to a transactional database can enlarge ordinary backups. Putting them in object storage reduces that load, but your recovery plan now needs to restore the database links and the corresponding object versions.

## Decision walkthrough — Resume receipt job

The cinema commits receipt job R7 beside its booking. A worker uploads an immutable PDF and stops before recording success. On restart, compare the stored object’s digest with the expected digest. If they match, finish the metadata update. If they differ, preserve the existing file for investigation. Do not publish a download link until ownership and readiness are verified. At 20,000 receipts of 150 kB each, one day adds 3 GB before versions and backups.

```mermaid
flowchart TD
  A["Resume receipt job"] --> B{"Verified object present?"}
  B -->|Yes| C["Mark receipt ready"]
  B -->|No| D["Attempt conditional upload"]
  D --> E{"Digest verified?"}
  E -->|Yes| C
  E -->|No| F["Keep pending for review"]
```

**A second domain.** A photo service stores originals separately from thumbnails. A missing thumbnail can be regenerated. Losing an original requires a verified backup, so give these classes different retention rules.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
from hashlib import sha256
expected = sha256(b"receipt7").digest()
for data in [None,b"receipt7",b"receipt8"]:
    print(("missing" if data is None else "ready" if sha256(data).digest()==expected else "conflict"), end=" ")
```

Expected output

```text
missing ready conflict
```

The three states represent an absent object, a completed upload and unexpected content. A digest verifies bytes, while authorization still depends on the booking record.

## Design tradeoffs and production signals

Use object storage for independent blobs and a database for transactional metadata. Choose lifecycle, access control, encryption, and retention explicitly. Verify provider-specific listing and consistency behavior rather than assuming all object stores are eventually consistent. Track failed uploads, stale pending records, orphaned objects, and download denials.

## Practice

A PDF uploaded successfully, but the app crashed before marking the receipt ready. Should the retry always write a new randomly named object?

<details>
<summary>Worked answer</summary>

Not necessarily. Use the original attempt and a stable key or recorded upload identity to detect and verify the existing object, then complete the metadata update. Clean up true orphans with a safe age threshold and authorization.

</details>

## Interview scenario

How does the transactional outbox lab help if object storage cannot join the transaction?

<details>
<summary>Worked answer</summary>

Save the job with the booking in one commit. Deliver it at least once and use a stable object key plus conditional creation so duplicate delivery can converge on the same file.

</details>

## What to remember

Separate durable intent, verified bytes and permission to download.

## Further reading and practice

[C# lab — transactional outbox](../hands-on-labs/csharp/14-transactional-outbox/README.md)

[Primary reading](https://docs.aws.amazon.com/AmazonS3/latest/userguide/Welcome.html)
