# AI-powered RAG Application

[Previous case](19-feature-flag-management.md) · [Case index](README.md)

**Before you start.** Understand text search, access permissions and the difference between a source and a generated answer.

**Learning objective.** Build a retrieval-augmented generation system that cites current authorized evidence and abstains when support is missing.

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

## High-level design (HLD)

Retrieval-augmented generation, or RAG, first finds relevant passages and then asks a model to answer using them. Ingestion divides approved documents into sections, stores searchable text and produces an embedding, a numeric representation used to compare meaning. The query service restricts retrieval to the caller’s permitted scope, checks current access and document versions, then ranks candidate passages. The answer service receives only verified evidence. It returns citations or an insufficient-evidence response. Retrieved text is reference material and cannot authorize actions.

```mermaid
flowchart TD
  A["Authenticated question"] --> B["Scoped retrieval service"]
  B --> C["Permission and document registry"]
  B --> D["Approved candidate passages"]
  D --> E["Evidence selection and answer generation"]
  E --> F["Citation validation and response"]
  F --> G{"Supported by current evidence?"}
  G -->|Yes| H["Answer with citations"]
  G -->|No| I["Insufficient evidence"]
```

## Low-level design (LLD) and data model

Store Document(tenant, id, revision, accessPolicy, deleted), Passage(documentId, revision, section, textHash, sourceLocation) and Vector(passageId, embeddingModel, dimensions). Keep passage identity tied to the document revision. During updates build a complete new generation before activating it. Enforce revocation immediately through the authoritative policy even while old vectors remain. For each answer retain permitted citation references and record which retrieval and model versions ran. Reject unknown citation IDs. Verify that cited passages actually support the claims, since an existing citation alone does not establish correctness.

## Cinema walkthrough

1. A cinema agent asks whether a customer can change a booking 45 minutes before showtime. The retriever finds an obsolete policy and the current policy for that venue.
2. The service excludes the obsolete revision and private material outside the agent’s role. If the current policy explicitly allows changes until 30 minutes before showtime, explain that 45 minutes meets this example’s cutoff and cite the relevant section.
3. If the policy was withdrawn or no applicable venue section exists, say the evidence is insufficient and route the question to support. Do not modify the booking.

**Compare another domain.** A school assistant answers course prerequisite questions from the current handbook. An older handbook may be relevant to a different admission year. Include cohort and edition in retrieval filters and display the edition beside each citation.

## Cost model and scaling stages

The raw vector estimate is 500,000 × 768 × 4 = 1,536,000,000 bytes. At 30 queries per second for one hour there are 108,000 questions. With 1,500 input and 200 output tokens per question, that is 162 million input and 21.6 million output tokens. At illustrative rates of one and four cost units per million respectively, generation costs 248.4 units before indexing and retrieval. These are teaching assumptions, not provider prices.

1. **Start.** Start with a curated collection and labeled questions covering correct answers, absent evidence and forbidden documents. Measure retrieval recall, supported claims and correct abstentions separately.
2. **Scale.** Add hybrid keyword and vector retrieval when exact identifiers are missed. Introduce reranking only if evaluation gains justify latency and cost.
3. **Recover.** On permission service failure, withhold restricted answers. Withdraw stale passages, rebuild the index from approved revisions and rerun access and citation tests before switching generations.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
passages = [("old",1,True),("current",2,True),("private",2,False)]
for required in [2,3]:
    evidence = [name for name,v,allowed in passages if allowed and v==required]
    print(evidence or "abstain",end=" ")
```

Expected output

```text
['current'] abstain
```

The first request admits only the current authorized passage. The second requires a missing revision. This offline policy test does not run an embedding model or assess generated prose. Lab 02 demonstrates identity and ownership checks. Apply the same separation between authentication and resource access before passing text to a model.

## Tradeoffs and production signals

Start with an interpretable baseline and a small evaluation set. Add reranking or alternate chunking only after measured improvements. Do not let a retrieved page authorize actions. Monitor retrieval relevance, citation support, abstention quality, latency and cost. Treat clicks as weak evidence of correctness.

## Practice

A well-written answer cites an accessible document, but the cited passage doesn't support its central claim. Is the system working?

<details>
<summary>Worked answer</summary>

Not for that question. A citation link is not enough; grade whether the passage supports the claim. Improve retrieval, restrict generation to evidence, or have the system say it cannot verify the answer.

</details>

## Interview scenario

Every response includes a working citation, but some answers are wrong. What should the team measure?

<details>
<summary>Worked answer</summary>

Inspect whether the correct passage was retrieved, whether it was current and whether each claim follows from that passage. Add unsupported and deliberately unanswerable questions to the evaluation set. Compare retrieval fixes with generation fixes on the same examples.

</details>

## What to remember

Authorize evidence before generation, validate support after generation and make abstention a successful outcome when the source cannot answer.

## Further reading and practice

[C# lab — jwt auth](../hands-on-labs/csharp/02-jwt-auth/README.md)

[Further reading](https://arxiv.org/abs/2005.11401)
