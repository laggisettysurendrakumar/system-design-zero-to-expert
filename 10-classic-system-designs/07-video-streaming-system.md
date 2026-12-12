# YouTube-like Video Streaming System

[Previous case](06-file-storage-system.md) · [Case index](README.md) · [Next case](08-search-engine.md)

**Before you start.** Convert bits to bytes and understand cached media segments.

**Learning objective.** Size playback separately from upload and publish only a playable video version.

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

## High-level design (HLD)

The upload service keeps the source private. A job queue distributes encoding into multiple bitrates. Each worker writes immutable segments under a versioned path. A manifest builder lists only complete variants and publishes the current version after validation. The player obtains authorized access and requests segments through a delivery network. A stalled encoder must not interrupt playback of an already published version.

```mermaid
flowchart TD
  A["Video upload"] --> B["Processing coordinator"]
  B --> C["Source object store"]
  B --> D["Encoding queue"]
  D --> E["Variant workers"]
  E --> F["Validated manifest and media origin"]
```

## Low-level design (LLD) and data model

Use Video(id, owner, visibility, activeVersion), Encoding(videoId, version, profile, state), Segment(profileId, ordinal, duration, checksum) and Manifest(videoId, version, objectKey). Scope profile IDs to a unique rendition. Key a job by video version and profile so retries can verify prior output. Check duration and segment continuity before publication. Keep the previous manifest available while older clients finish playback. Private access must cover segment retrieval as well as the manifest.

## Cinema walkthrough

1. A cinema uploads a two-minute trailer. At six seconds per segment each complete rendition needs twenty segments.
2. The low and medium profiles finish but the high profile has a gap. Publish only validated profiles if policy permits a partial release.
3. After retrying the missing work, publish a new immutable manifest. Existing viewers can finish on the previous version.

**Compare another domain.** A training portal offers private lectures. A cached segment cannot become public merely because a learner once had access. Recheck policy at delivery and limit the lifetime of access grants.

## Cost model and scaling stages

At 60 Gb/s, an hour at peak transfers roughly 27 TB in decimal units. A 95% byte hit rate leaves about 1.35 TB of origin transfer under a simple model. At an illustrative 0.04 units per GB of viewer delivery, the hour costs 1,080 units even when the origin is lightly loaded.

1. **Start.** Begin with a small set of profiles and verify playback on slow connections.
2. **Scale.** Scale encoders by queued media minutes and delivery by measured bitrate and regional cache misses.
3. **Recover.** Retry incomplete profiles by version. If playback errors rise after publication, restore the last verified manifest and check segment availability.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
needed = set(range(20))
profiles = {"low":needed,"mid":needed,"high":needed-{12}}
print([k for k,v in profiles.items() if v==needed], sorted(needed-profiles["high"]))
```

Expected output

```text
['low', 'mid'] [12]
```

Profile completeness is necessary but does not guarantee decodable media. Add playback checks in a real pipeline. Lab 12 demonstrates acknowledging a job after durable completion. Relate that point to verifying encoded output.

## Tradeoffs and production signals

More variants cost compute and storage but can improve playback under different conditions. Start with a modest ladder and compare buffering and delivered quality. Use access controls for every protected segment, not just the manifest; cache rules must not mix public and private responses.

## Practice

A video plays at low bitrate but fails on high bitrate. Why not immediately replace the whole video?

<details>
<summary>Worked answer</summary>

Check whether the high rendition or its segment paths are incomplete. Roll back just the manifest or remove the broken variant while preserving safe playback if the product allows it.

</details>

## Interview scenario

Why can a popular launch overload the origin even with an excellent monthly hit rate?

<details>
<summary>Worked answer</summary>

A new trailer starts cold across many locations. Prefill popular variants where supported, combine requests for identical segments and bound parallel origin loads. Measure startup failures during the actual launch interval.

</details>

## What to remember

Protect the published playback path from incomplete processing. Model viewer transfer and source ingest as separate cost drivers.

## Further reading and practice

[C# lab — rabbitmq processing](../hands-on-labs/csharp/12-rabbitmq-processing/README.md)

[Further reading](https://developer.apple.com/streaming/)
