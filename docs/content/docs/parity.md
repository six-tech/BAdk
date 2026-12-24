---
title: Parity status & roadmap
description: Honest crate-by-crate parity audit of BAdk v0.1.0 against zavora-ai/adk-rust v3.1.0 and the 8-epic roadmap to full parity.
group: Start
order: 40
---

:::note Deep-port campaign in progress (`main`: Epics 1–7 complete)
`BAdk v0.1.0` shipped as an initial vertical slice (`27,577` `src/` LOC, `167` tests). On `main`, **Epics 1–7** (41 of 51 packages: core ontology & governance, full storage + `.NET Aspire` live Postgres/Redis E2E, full tools/MCP/devtools/code/sandbox/RAG, full Gemini/Anthropic/multi-provider models/local LLM/GCP/telemetry, full plugins/guardrails/skills/auth/agents/graph/runner/durability/managed/eval, full realtime/WS/server/A2A/AWP 2.0/ACP/payments, and full browser/computer-use/audio/clean-room vision/enterprise) are now at **100% file-by-file parity**, bringing `main` to **`541,212` `src/` LOC** (`45.3%` of upstream `adk-rust v3.1.0` `53dface6`) and **`2,832` passing Blood tests** (`0` lint findings, `0` `unsafe`) while final Epic 8 proceeds.
:::

## Current numbers (`main` vs. `v0.1.0` vs. `adk-rust` `53dface6`)

| Metric | `adk-rust` (`53dface6`) | `BAdk` (`v0.1.0`) | `BAdk` (`main`) | Coverage (`main`) |
| --- | ---: | ---: | ---: | ---: |
| Crates / packages | `53` *(incl. `awp-types`)* | `51` | `51` | `96.2%` |
| `src/` files / LOC | `2,439` / `1,195,334` | `181` / `27,577` | `1,175` / `541,212` | `48.2%` / `45.3%` |
| `tests/` files / LOC | `1,273` / `418,017` | `52` / `4,474` | `422` / `126,168` | `33.1%` / `30.2%` |
| Blood test functions | `16,904` | `167` | `2,832` | `16.8%` |
| `benches/` | `8` files (`1,508` LOC) | `1` file (`84` LOC) | `1` file (`84` LOC) | `5.6%` |
| `examples/` | `123` files (`18,623` LOC) | `0` | `0` | `0.0%` |
| Fixtures (`*/fixtures/`) | `714` files | `44` files | `226` files | `31.7%` |

## Remaining partial areas (Epic 8 — Final Epic)

- **`badk_cli`:** Subcommand parsing and offline smoke handlers only — `serve`, `new`, `tui`, `bench`, and `run` are being wired end-to-end in Epic 8.
- **Platform crates (Epic 8):** `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench`, `badk`, and runnable `examples/` are being deepened to full parity in Epic 8.

## 8-Epic deep-port roadmap

Full parity is being built crate-by-crate with mandatory module-by-module checklists:

1. **Epic 1 — Core Ontology & Governance (`Done — 100%`):** `badk_core` (`69,364` src LOC, `212` tests, all `19` conformance suites), `badk_awp_types` (`9,110` src LOC, `37` tests), `badk_action` (`2,013` src LOC, `41` tests)
2. **Epic 2 — Storage & Persistence (`Done — 100%`):** `badk_session` (`10,289` src LOC, `52` tests), `badk_memory` (`4,681` src LOC, `51` tests), `badk_artifact` (`3,488` src LOC, `52` tests), `badk_storage` (`24,919` src LOC, `49` tests: real SQLite/PG/Redis/KV/NoSQL/Vertex + all 13 durable stores) + verified `.NET Aspire` live Postgres/Redis E2E harness (`13` unit tests + green live container workflow)
3. **Epic 3 — Tools, MCP, Devtools, Code, Sandbox & RAG (`Done — 100%`):** `badk_tool` (`17,272` src LOC, `102` tests), `badk_tool_mcp` (`13,186` src LOC, `132` tests + 9 SEP-2127 fixtures), `badk_devtools` (`7,388` src LOC, `59` tests), `badk_code` (`9,534` src LOC, `49` tests), `badk_codeact` (`1,051` src LOC, `9` tests), `badk_sandbox` (`16,235` src LOC, `149` tests), `badk_rag` (`10,085` src LOC, `41` tests + 5-store conformance)
4. **Epic 4 — LLM Providers, Local LLM, GCP & Telemetry (`Done — 100%`):** `badk_gemini` (`13,098` src LOC, `20` tests + 8 fixtures), `badk_anthropic` (`20,409` src LOC, `102` tests), `badk_model` (`62,327` src LOC, `226` tests + 9 fixtures), `badk_local_llm` (`6,207` src LOC, `50` tests + `long_prompt.txt`), `badk_gcp` (`2,459` src LOC, `22` tests), `badk_telemetry` (`3,038` src LOC, `16` tests)
5. **Epic 5 — Agents, Graph, Runner, Governance & Eval (`Done — 100%`):** `badk_plugin` (`2,482` src LOC, `17` tests), `badk_retry_reflect` (`1,086` src LOC, `25` tests), `badk_guardrail` (`4,505` src LOC, `39` tests + 7 fixtures), `badk_skill` (`5,577` src LOC, `48` tests), `badk_auth` (`17,717` src LOC, `175` tests + 11 fixtures), `badk_agent` (`21,040` src LOC, `248` tests), `badk_graph` (`22,917` src LOC, `111` tests + `sqlx-0.8` fixture), `badk_runner` (`9,689` src LOC, `63` tests incl. `adk-durability-gates`), `badk_managed` (`7,740` src LOC, `63` tests + F1–F8 fixtures), `badk_eval` (`15,557` src LOC, `90` tests)
6. **Epic 6 — Realtime, Server, AWP, ACP & Payments (`Done — 100%`):** `badk_realtime` (`9,265` src LOC, `20` JSONL fixtures), `badk_realtime_ws` (`475` src LOC, `24` combined tests), `badk_server` (`17,836` src LOC, `38` tests + `6` fixtures), `badk_awp` (`9,838` src LOC, `47` tests + `55` fixtures), `badk_acp` (`11,659` src LOC, `41` tests), `badk_payments` (`26,961` src LOC, `79` tests + `23` fixtures)
7. **Epic 7 — Perception, Browser, Computer-Use & Enterprise (`Done — 100%`):** `badk_browser` (`6,090` src LOC, `35` tests), `badk_computer_use` (`6,904` src LOC, `39` tests), `badk_audio` (`10,220` src LOC, `27` tests + `whisper_mel_ref.json`), `badk_vision` (`21,002` src LOC, `46` tests + `67` clean Apache-2.0 fixtures, zero Meta SAM), `badk_enterprise` (`4,577` src LOC, `73` tests)
8. **Epic 8 — Platform, Real CLI, Surface, Site, Website, Bench & Examples (`In Progress`):** `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench`, `badk_cli`, `badk`, `examples/`

See also `PARITY.md` at the repository root and [Migration from adk-rust](./migration-from-adk-rust.md).
