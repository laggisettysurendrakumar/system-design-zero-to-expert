# Dropbox-like File Storage System

[Previous case](05-notification-system.md) · [Case index](README.md) · [Next case](07-video-streaming-system.md)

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

## Tradeoffs and production signals

Use resumable sessions for costly transfers and checksums to catch errors. A content hash is not access permission, and cross-account deduplication has privacy consequences. Budget object versions and storage lifecycle. Design eventual cleanup separately from visible file state.

## Practice

Two offline devices both edit version 12. Is “last upload wins” always acceptable?

<details>
<summary>Worked answer</summary>

No. It may silently destroy one person's work. Use an expected revision and keep a conflict copy or explicit merge option; capture the difference between latest upload time and authoritative revision.

</details>

[Further reading](https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity-upload.html)
