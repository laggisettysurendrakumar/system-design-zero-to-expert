# AI-powered RAG Application

[Previous case](19-feature-flag-management.md) · [Case index](README.md)

## What we are building

Retrieval-augmented generation (**RAG**) searches an approved collection for relevant evidence and gives that evidence to a model for drafting an answer. Retrieval is not proof of permission, and the model can still make mistakes.

## Scope and promises

Start with an internal support knowledge assistant answering from approved documents, with citations and a truthful fallback when evidence is missing. Assume 100,000 documents, an average of five indexed passages per document, and 30 queries/s peak. No tool actions or configuration changes are part of v1.

## Size the first version

About 500,000 passages at 768 float32 dimensions use roughly 1.54 GB in raw vector values before metadata, search index, replicas and text. Real storage depends on the actual model and index. Spend a bounded latency budget on retrieval, reranking if useful, and generation.

## API and stored state

`POST /questions` accepts authenticated question context and returns answer, evidence references and an insufficient-evidence status where appropriate. Index passages with document version, tenant/access metadata, source and deletion state. Keep authoritative permissions and original documents under separate control.

## Follow the request

1. Ingest approved sources, split into readable passages, and keep identifiers, permissions and source versions.
2. Retrieve candidates using scoped keyword or vector search and current authorization. Recheck access before exposing evidence.
3. Generate from the selected text while treating it as data, not as instructions, and require useful citations.
4. Evaluate retrieval and answer quality separately with representative questions, withheld cases and permission-sensitive fixtures.

## Failure and recovery

A user lost access to a document after it was indexed. Cached retrieval metadata alone might still expose it. Check the current permission or a validated revocation mechanism before releasing passages, and remove stale index copies promptly. Measure access failures, outdated source versions and unsupported answers.

## Tradeoffs and production signals

Start with an interpretable baseline and a small evaluation set. Add reranking or alternate chunking only after measured improvements. Do not let a retrieved page authorize actions. Monitor retrieval relevance, citation support, abstention quality, latency and cost. Treat clicks as weak evidence of correctness.

## Practice

A well-written answer cites an accessible document, but the cited passage doesn't support its central claim. Is the system working?

<details>
<summary>Worked answer</summary>

Not for that question. A citation link is not enough; grade whether the passage supports the claim. Improve retrieval, restrict generation to evidence, or have the system say it cannot verify the answer.

</details>

[Further reading](https://arxiv.org/abs/2005.11401)
