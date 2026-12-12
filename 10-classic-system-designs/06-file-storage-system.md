# Dropbox-like File Storage System

[Previous case](05-notification-system.md) · [Case index](README.md) · [Next case](07-video-streaming-system.md)

**Before you start.** Know the difference between metadata and file bytes.

**Learning objective.** Publish a complete file version despite interrupted uploads and concurrent edits.

## What we are building

A sync service keeps files available across devices and must decide what happens when two devices edit offline. This is a hypothetical file sync design, not an account of a real provider's implementation.

## Scope and promises

Support upload, download, version history and safe sync, with private files by default. Assume 100,000 daily active users upload an average of 20 MB/day each. Keep collaborative real-time editing outside the first version.

## Size the first version

Uploads total around 2 TB/day before retries, versions and replication. Files vary greatly in size; support resumed multipart uploads for large files without making every small file pay complex coordination costs. Measure stored bytes and transfer separately.

## API and stored state

`POST /uploads` creates an upload session. A finalize request submits a supported checksum, object/version reference and expected prior version. `GET /changes?after=...` exposes authorized changes by cursor. Store metadata and permissions in a transactional store, bytes in object storage.

## Follow the request

1. Check write permission and issue narrowly scoped upload instructions under a stable session ID.
2. Upload parts, verify integrity, then finalize a complete object.
3. Conditionally advance file metadata to a new revision; if another edit won first, return a conflict or preserve a separate conflicting copy.
4. Notify other devices to fetch durable changes. Treat deletions as versioned changes and keep download authorization independent of IDs.

## Failure and recovery

The device uploads all bytes, then loses the finalize reply. It retries the same session and checks whether the revision was committed. A cleanup task must not remove objects still referenced by current or historical versions; delay cleanup and verify ownership first. Track unfinished uploads, metadata/object mismatches and cross-device sync lag.

## High-level design (HLD)

The metadata API owns authorization and version history. A client uploads parts to private staging storage. A finalizer verifies part identity, length and checksum before publishing a metadata pointer. A change log lets other devices discover committed versions. Staged bytes have no public meaning without an authorized committed pointer. Limit unfinished upload lifetime and clean up only objects no live version references.

```mermaid
flowchart TD
  A["Sync client"] --> B["Upload coordinator"]
  B --> C["Private object storage"]
  B --> D["Version transaction"]
  D --> E["Change log"]
  E --> F["Authorized device sync"]
```

## Low-level design (LLD) and data model

Use File(fileId, owner, currentVersion), Upload(id, fileId, baseVersion, state), Part(uploadId, partNo, digest, length) and Version(fileId, version, objectKey, checksum). Enforce uniqueness for each part position. Retrying identical bytes is safe. Conflicting bytes require a new upload or explicit replacement policy. At finalization compare the base version and advance the current pointer with the change record in one transaction. A stale editor receives a conflict copy rather than silently overwriting work.

## Cinema walkthrough

1. A cinema designer starts uploading a new poster based on version 7. The connection fails after two of four parts.
2. The client requests the verified part list and resumes only missing parts. Meanwhile another designer publishes version 8.
3. Finalization detects the stale base. Keep the new upload as an authorized draft for review while the cinema continues serving version 8.

**Compare another domain.** An architecture firm synchronizes drawings between offices. Two engineers editing the same floor plan need preserved versions and an explicit merge. Picking the last upload by wall time can discard hours of work.

## Cost model and scaling stages

At 2 TB of new bytes daily, 30 days add 60 TB if nothing expires. Keeping a second full copy doubles that to 120 TB. At a hypothetical 0.02 units per GB-month that steady 120 TB footprint costs 2,400 units monthly before transfer, requests and older versions.

1. **Start.** Start with single-object upload for small files and a transactional current pointer.
2. **Scale.** Introduce parallel parts for large objects and partition change feeds by workspace when sync scans become costly.
3. **Recover.** Resume verified parts, reconcile orphan objects against committed versions and restore a prior pointer only after checking access and file integrity.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
required = {1,2,3,4}
received = {1,2}
print(sorted(required-received),end=" ")
received.update([3,4])
base,current = 7,8
print(received==required,base==current)
```

Expected output

```text
[3, 4] True False
```

All parts can be present while the upload still cannot replace the current file. Checksums are a separate prerequisite. In Lab 14 map the version update and change notice to the paired database writes.

## Tradeoffs and production signals

Use resumable sessions for costly transfers and checksums to catch errors. A content hash is not access permission, and cross-account deduplication has privacy consequences. Budget object versions and storage lifecycle. Design eventual cleanup separately from visible file state.

## Practice

Two offline devices both edit version 12. Is “last upload wins” always acceptable?

<details>
<summary>Worked answer</summary>

No. It may silently destroy one person's work. Use an expected revision and keep a conflict copy or explicit merge option; capture the difference between latest upload time and authoritative revision.

</details>

## Interview scenario

Can garbage collection delete every object outside the latest version?

<details>
<summary>Worked answer</summary>

No. Older versions, pending uploads and retained recovery points may still reference them. Mark candidates, wait through a safety period and recheck references before removal.

</details>

## What to remember

Treat uploading bytes and publishing a version as different operations. Verify both completeness and ownership of the expected base version.

## Further reading and practice

[C# lab — transactional outbox](../hands-on-labs/csharp/14-transactional-outbox/README.md)

[Further reading](https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity-upload.html)
