---
title: Parity status & roadmap
description: Honest crate-by-crate parity audit of BAdk v0.1.0 against zavora-ai/adk-rust v3.1.0 and the 8-epic roadmap to full parity.
group: Start
order: 40
---

:::note Deep-port campaign in progress (`main`: Epics 1 & 2 complete)
`BAdk v0.1.0` shipped as an initial vertical slice (`27,577` `src/` LOC, `167` tests). On `main`, **Epic 1** (core ontology & governance) and **Epic 2** (full storage backends + `.NET Aspire` Postgres/Redis E2E) are now at **100% file-by-file parity**, bringing `main` to **`145,056` `src/` LOC** (`12.1%` of upstream `adk-rust v3.1.0` `53dface6`) and **`627` passing Blood tests** (`0` lint findings, `0` `unsafe`) while Epics 3–8 proceed.
:::

## Current numbers (`main` vs. `v0.1.0` vs. `adk-rust` `53dface6`)

| Metric | `adk-rust` (`53dface6`) | `BAdk` (`v0.1.0`) | `BAdk` (`main`) | Coverage (`main`) |
| --- | ---: | ---: | ---: | ---: |
| Crates / packages | `53` *(incl. `awp-types`)* | `51` | `51` | `96.2%` |
| `src/` files / LOC | `2,439` / `1,195,334` | `181` / `27,577` | `360` / `145,056` | `14.8%` / `12.1%` |
| `tests/` files / LOC | `1,273` / `418,017` | `52` / `4,474` | `89` / `24,887` | `7.0%` / `6.0%` |
| Blood test functions | `16,904` | `167` | `627` | `3.7%` |
| `benches/` | `8` files (`1,508` LOC) | `1` file (`84` LOC) | `1` file (`84` LOC) | `5.6%` |
| `examples/` | `123` files (`18,623` LOC) | `0` | `0` | `0.0%` |
| Fixtures (`*/fixtures/`) | `714` files | `44` files | `44` files | `6.2%` |

## Remaining partial areas (Epics 3–8)

- **`badk_cli`:** Subcommand parsing and offline smoke handlers only — `serve`, `new`, `tui`, `bench`, and `run` will be wired end-to-end in Epic 8.
- **Tools, providers, agents, server, protocols & platform crates (Epics 3–8):** Packages outside Epics 1–2 currently implement core domain types, state machines, and vertical-slice happy paths and are being deepened crate-by-crate across Epics 3–8.

## 8-Epic deep-port roadmap

Full parity is being built crate-by-crate with mandatory module-by-module checklists:

1. **Epic 1 — Core Ontology & Governance (`Done — 100%`):** `badk_core` (`69,364` src LOC, `212` tests, all `19` conformance suites), `badk_awp_types` (`9,110` src LOC, `37` tests), `badk_action` (`2,013` src LOC, `41` tests)
2. **Epic 2 — Storage & Persistence (`Done — 100%`):** `badk_session` (`10,289` src LOC, `52` tests), `badk_memory` (`4,681` src LOC, `51` tests), `badk_artifact` (`3,488` src LOC, `52` tests), `badk_storage` (`24,919` src LOC, `49` tests: real SQLite/PG/Redis/KV/NoSQL/Vertex + all 13 durable stores) + `.NET Aspire` live Postgres/Redis E2E harness (`13` unit tests + live container E2E workflow)
3. **Epic 3 — Tools, MCP, Devtools, Code, Sandbox & RAG (`In Progress`):** `badk_tool`, `badk_tool_mcp`, `badk_devtools`, `badk_code`, `badk_codeact`, `badk_sandbox`, `badk_rag`
4. **Epic 4 — LLM Providers, Local LLM, GCP & Telemetry:** `badk_gemini`, `badk_anthropic`, `badk_model`, `badk_local_llm`, `badk_gcp`, `badk_telemetry`
5. **Epic 5 — Agents, Graph, Runner, Governance & Eval:** `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval`
6. **Epic 6 — Realtime, Server, AWP, ACP & Payments:** `badk_realtime`, `badk_realtime_ws`, `badk_server`, `badk_awp`, `badk_acp`, `badk_payments`
7. **Epic 7 — Perception, Browser, Computer-Use & Enterprise:** `badk_browser`, `badk_computer_use`, `badk_audio`, `badk_vision`, `badk_enterprise`
8. **Epic 8 — Platform, Real CLI, Surface, Site, Website, Bench & Examples:** `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench`, `badk_cli`, `badk`, `examples/`

See also `PARITY.md` at the repository root and [Migration from adk-rust](./migration-from-adk-rust.md).
