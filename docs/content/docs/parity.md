---
title: Parity status & roadmap
description: Honest crate-by-crate parity audit of BAdk v0.1.0 against zavora-ai/adk-rust v3.1.0 and the 8-epic roadmap to full parity.
group: Start
order: 40
---

:::note Deep-port campaign in progress (`main`: Epics 1–4 complete)
`BAdk v0.1.0` shipped as an initial vertical slice (`27,577` `src/` LOC, `167` tests). On `main`, **Epics 1–4** (20 packages: core ontology & governance, full storage + `.NET Aspire` live Postgres/Redis E2E, full tools/MCP/devtools/code/sandbox/RAG, and full Gemini/Anthropic/multi-provider models/local LLM/GCP/telemetry) are now at **100% file-by-file parity**, bringing `main` to **`318,204` `src/` LOC** (`26.6%` of upstream `adk-rust v3.1.0` `53dface6`) and **`1,561` passing Blood tests** (`0` lint findings, `0` `unsafe`) while Epics 5–8 proceed.
:::

## Current numbers (`main` vs. `v0.1.0` vs. `adk-rust` `53dface6`)

| Metric | `adk-rust` (`53dface6`) | `BAdk` (`v0.1.0`) | `BAdk` (`main`) | Coverage (`main`) |
| --- | ---: | ---: | ---: | ---: |
| Crates / packages | `53` *(incl. `awp-types`)* | `51` | `51` | `96.2%` |
| `src/` files / LOC | `2,439` / `1,195,334` | `181` / `27,577` | `658` / `318,204` | `27.0%` / `26.6%` |
| `tests/` files / LOC | `1,273` / `418,017` | `52` / `4,474` | `244` / `66,396` | `19.2%` / `15.9%` |
| Blood test functions | `16,904` | `167` | `1,561` | `9.2%` |
| `benches/` | `8` files (`1,508` LOC) | `1` file (`84` LOC) | `1` file (`84` LOC) | `5.6%` |
| `examples/` | `123` files (`18,623` LOC) | `0` | `0` | `0.0%` |
| Fixtures (`*/fixtures/`) | `714` files | `44` files | `72` files | `10.1%` |

## Remaining partial areas (Epics 5–8)

- **`badk_cli`:** Subcommand parsing and offline smoke handlers only — `serve`, `new`, `tui`, `bench`, and `run` will be wired end-to-end in Epic 8.
- **Agents, graph, runner, server, protocols & platform crates (Epics 5–8):** Packages outside Epics 1–4 currently implement core domain types, state machines, and vertical-slice happy paths and are being deepened crate-by-crate across Epics 5–8.

## 8-Epic deep-port roadmap

Full parity is being built crate-by-crate with mandatory module-by-module checklists:

1. **Epic 1 — Core Ontology & Governance (`Done — 100%`):** `badk_core` (`69,364` src LOC, `212` tests, all `19` conformance suites), `badk_awp_types` (`9,110` src LOC, `37` tests), `badk_action` (`2,013` src LOC, `41` tests)
2. **Epic 2 — Storage & Persistence (`Done — 100%`):** `badk_session` (`10,289` src LOC, `52` tests), `badk_memory` (`4,681` src LOC, `51` tests), `badk_artifact` (`3,488` src LOC, `52` tests), `badk_storage` (`24,919` src LOC, `49` tests: real SQLite/PG/Redis/KV/NoSQL/Vertex + all 13 durable stores) + verified `.NET Aspire` live Postgres/Redis E2E harness (`13` unit tests + green live container workflow)
3. **Epic 3 — Tools, MCP, Devtools, Code, Sandbox & RAG (`Done — 100%`):** `badk_tool` (`17,272` src LOC, `102` tests), `badk_tool_mcp` (`13,186` src LOC, `132` tests + 9 SEP-2127 fixtures), `badk_devtools` (`7,388` src LOC, `59` tests), `badk_code` (`9,534` src LOC, `49` tests), `badk_codeact` (`1,051` src LOC, `9` tests), `badk_sandbox` (`16,235` src LOC, `149` tests), `badk_rag` (`10,085` src LOC, `41` tests + 5-store conformance)
4. **Epic 4 — LLM Providers, Local LLM, GCP & Telemetry (`Done — 100%`):** `badk_gemini` (`13,098` src LOC, `20` tests + 8 fixtures), `badk_anthropic` (`20,409` src LOC, `102` tests), `badk_model` (`62,327` src LOC, `226` tests + 9 fixtures), `badk_local_llm` (`6,207` src LOC, `50` tests + `long_prompt.txt`), `badk_gcp` (`2,459` src LOC, `22` tests), `badk_telemetry` (`3,038` src LOC, `16` tests)
5. **Epic 5 — Agents, Graph, Runner, Governance & Eval (`In Progress`):** `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval`
6. **Epic 6 — Realtime, Server, AWP, ACP & Payments:** `badk_realtime`, `badk_realtime_ws`, `badk_server`, `badk_awp`, `badk_acp`, `badk_payments`
7. **Epic 7 — Perception, Browser, Computer-Use & Enterprise:** `badk_browser`, `badk_computer_use`, `badk_audio`, `badk_vision`, `badk_enterprise`
8. **Epic 8 — Platform, Real CLI, Surface, Site, Website, Bench & Examples:** `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench`, `badk_cli`, `badk`, `examples/`

See also `PARITY.md` at the repository root and [Migration from adk-rust](./migration-from-adk-rust.md).
