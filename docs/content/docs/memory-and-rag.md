---
title: Memory and RAG
description: Keyword/recency memory, bi-temporal GraphMemoryService, SQLite FTS5 with pure-Blood Porter stemming, and hybrid BM25 + cosine + RRF retrieval.
group: Storage & Retrieval
order: 310
---

BAdk separates memory indexing (`pkg/badk_memory`, `caps: []`), SQLite FTS5 persistence (`pkg/badk_storage`), and document chunking/hybrid RAG (`pkg/badk_rag`, `caps: []`).

## Scoped memory and Porter stemmer (`badk_memory`)

- **`InMemoryMemoryStore` / `InMemoryMemoryLayer`:** Stores `MemoryEntry` records with project/user/app scoping, TTL expiration (`prune_expired`), recency weighting, and `search_scoped`.
- **Pure-Blood Porter stemmer:** `stem_word`, `tokenize_and_stem`, `stemmed_text`, and `content_to_plain_text` normalize both indexed entries and queries identically in pure Blood.
- **Bi-temporal `GraphMemoryService`:** `GraphNode` and `GraphEdge` carry valid-time (`valid_from_ms`/`valid_to_ms`) and transaction-time intervals queried via `active_at`, `nodes_at`, `outgoing_at`, `invalidate_node`, and `invalidate_edge`.
- **Conformance suite:** `badk_memory.run_memory_conformance_tests()` runs identically against `InMemoryMemoryLayer` and `badk_storage.SqliteMemoryLayer`.

## SQLite FTS5 with Porter stemming (`badk_storage`)

`SqliteMemoryLayer` pre-stems indexed text and query tokens with `badk_memory.stemmed_text` / `tokenize_and_stem` into the external-content FTS5 `stemmed` column and avoids correlated subqueries via `GROUP BY`. Because `pkg/bsqlite` FTS5 rejects `OR`, `NOT`, and `NEAR` operators inside `MATCH` strings (`Error.Unsupported`), multi-word search runs one phrase-quoted single-term `MATCH` per unique stem, merges results by `(unique_overlap DESC, timestamp_ms DESC)`, and truncates to `req.limit`.

## Hybrid RAG pipeline (`badk_rag`)

- **Chunking:** `chunk_document(doc, strategy)` supports fixed-size, sentence, and Markdown strategies (`ChunkStrategy`).
- **Lexical & vector scoring:** `bm25_search(chunks, query, filter, limit)` (with `MetadataFilter`), `cosine_similarity(a, b)`, and `reciprocal_rank_fusion` (RRF) combine keyword precision with semantic recall.
- **Service seams:** `Embedder` (test double `HashEmbedderLayer(dim)`) and `VectorStore` (`InMemoryVectorStoreLayer`) isolate real embedding APIs and vector databases.
- **High-level helpers:** `ingest_document(doc, strategy)` and `hybrid_retrieve(...)`.
