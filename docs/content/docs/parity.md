---
title: Parity status & roadmap
description: Honest crate-by-crate parity audit of BAdk v0.1.0 against zavora-ai/adk-rust v3.1.0 and the 8-epic roadmap to full parity.
group: Start
order: 40
---

:::warning Initial vertical-slice release (`v0.1.0`)
`BAdk v0.1.0` is an **initial foundational vertical slice** — **not** yet a full file-by-file or feature-by-feature port of `adk-rust v3.1.0` (`53dface6`). All 51 workspace package boundaries, core types, InMemory + SQLite FTS5 storage, baseline provider codecs, core agent/graph/runner flows, loopback SSE/WS tests, and 9 upstream regression fixes compile and pass CI (`167/167`), representing roughly **2.3% of upstream `src/` LOC** (`27,577` vs `1,195,334` LOC) and **1.0% of upstream tests** (`167` vs `16,904`).
:::

## Current numbers (`v0.1.0` vs. `adk-rust` `53dface6`)

| Metric | `adk-rust` (`53dface6`) | `BAdk` (`v0.1.0`) | Coverage |
| --- | ---: | ---: | ---: |
| Crates / packages | `53` *(incl. `awp-types`)* | `51` | `96.2%` |
| `src/` files / LOC | `2,439` / `1,195,334` | `181` / `27,577` | `7.4%` / `2.3%` |
| `tests/` files / LOC | `1,273` / `418,017` | `52` / `4,474` | `4.1%` / `1.1%` |
| Test functions | `16,904` | `167` | `1.0%` |
| `benches/` | `8` files (`1,508` LOC) | `1` file (`84` LOC) | `5.6%` |
| `examples/` | `123` files (`18,623` LOC) | `0` | `0.0%` |
| Fixtures (`*/fixtures/`) | `714` files | `44` files | `6.2%` |

## Known stubbed or partial areas in `v0.1.0`

- **`badk_storage`:** SQLite (`bsqlite` + FTS5) and `InMemory*` implement `SessionService`/`MemoryService`/`ArtifactService`; Postgres (`pkg/pg`), Redis (`pkg/redis`), and KV (`pkg/kv`) currently provide URL/DDL/key helpers only (not full service implementations yet). Firestore, MongoDB, Neo4j, and Vertex AI backends are not yet ported.
- **`badk_cli`:** Subcommand parsing and offline smoke handlers only — `serve`, `new`, `tui`, `bench`, and `run` do not yet bind a live server, write scaffold files to disk, launch an interactive TUI, or execute configured LLM providers.
- **Core, providers, server, protocols & platform crates:** Packages currently implement core domain types, state machines, and vertical-slice happy paths rather than full module-by-module parity with upstream `adk-core`, `adk-model`, `adk-server`, `adk-agent`, `adk-graph`, `adk-tool`, `adk-harness`, `adk-kernel`, `adk-surface`, `adk-site`, `adk-website`, `adk-vision`, `adk-audio`, `adk-payments`, `adk-awp`, and `adk-acp`.

## 8-Epic deep-port roadmap

Full parity is being built crate-by-crate with mandatory module-by-module checklists:

1. **Epic 1 — Core Ontology & Governance (`Done — 100%`):** `badk_core` (`69,364` src LOC, `212` tests, all `19` conformance suites), `badk_awp_types` (`9,110` src LOC, `37` tests), `badk_action` (`2,013` src LOC, `41` tests)
2. **Epic 2 — Storage & Persistence (`In Progress`):** `badk_session`, `badk_memory`, `badk_artifact`, `badk_storage` (real PG/Redis/KV/SQLite/file backends + Aspire Postgres/Redis E2E)
3. **Epic 3 — Tools, MCP, Devtools, Code, Sandbox & RAG:** `badk_tool`, `badk_tool_mcp`, `badk_devtools`, `badk_code`, `badk_codeact`, `badk_sandbox`, `badk_rag`
4. **Epic 4 — LLM Providers, Local LLM, GCP & Telemetry:** `badk_gemini`, `badk_anthropic`, `badk_model`, `badk_local_llm`, `badk_gcp`, `badk_telemetry`
5. **Epic 5 — Agents, Graph, Runner, Governance & Eval:** `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval`
6. **Epic 6 — Realtime, Server, AWP, ACP & Payments:** `badk_realtime`, `badk_realtime_ws`, `badk_server`, `badk_awp`, `badk_acp`, `badk_payments`
7. **Epic 7 — Perception, Browser, Computer-Use & Enterprise:** `badk_browser`, `badk_computer_use`, `badk_audio`, `badk_vision`, `badk_enterprise`
8. **Epic 8 — Platform, Real CLI, Surface, Site, Website, Bench & Examples:** `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench`, `badk_cli`, `badk`, `examples/`

See also `PARITY.md` at the repository root and [Migration from adk-rust](./migration-from-adk-rust.md).
