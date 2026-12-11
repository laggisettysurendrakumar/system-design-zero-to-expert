# YouTube-like Video Streaming System

[Previous case](06-file-storage-system.md) · [Case index](README.md) · [Next case](08-search-engine.md)

## What we are building

A video platform accepts a source upload, prepares versions at several bitrates, and streams short pieces to viewers. This is a hypothetical design, not a claim about a particular company's internals.

## Scope and promises

Support video-on-demand upload, processing and playback; exclude live streaming and recommendation ranking in v1. Assume 1,000 uploads/day averaging 1 GB, and 20,000 peak concurrent viewers averaging 3 Mb/s. Track publish state and enforce access to private videos.

## Size the first version

Source ingest is about 1 TB/day before transcoded renditions. At peak, 20,000 × 3 Mb/s is around 60 Gb/s of media delivery assuming those averages hold. A CDN can absorb much of the edge delivery; misses still consume origin bandwidth.

## API and stored state

Create an upload session; expose `GET /videos/{id}/status` and an authorized playback manifest endpoint. A manifest lists available variants and media segment paths. Store video owner, state, versions, visibility and processing attempt separately from media objects.

## Follow the request

1. Upload original bytes with integrity checks, then queue transcoding jobs for approved output variants.
2. Publish the manifest only after its referenced objects are available and validated; keep prior published versions during an upgrade.
3. Clients choose a suitable bitrate and adjust as bandwidth changes. CDN serves eligible segments under scoped access rules.
4. Track viewing position and analytics separately from the critical playback path.

## Failure and recovery

A worker marks a video ready before one variant's segments finish. Clients receive missing-file errors despite a green status. Verify a versioned manifest and its objects before updating the pointer. Monitor startup delay, buffering, segment error rates by representation, origin hit rates and processing age.

## Tradeoffs and production signals

More variants cost compute and storage but can improve playback under different conditions. Start with a modest ladder and compare buffering and delivered quality. Use access controls for every protected segment, not just the manifest; cache rules must not mix public and private responses.

## Practice

A video plays at low bitrate but fails on high bitrate. Why not immediately replace the whole video?

<details>
<summary>Worked answer</summary>

Check whether the high rendition or its segment paths are incomplete. Roll back just the manifest or remove the broken variant while preserving safe playback if the product allows it.

</details>

[Further reading](https://developer.apple.com/streaming/)
