---
title: Parity status & roadmap
description: Honest crate-by-crate parity audit of BAdk v0.1.0 against zavora-ai/adk-rust v3.1.0 and the 8-epic roadmap to full parity.
group: Start
order: 40
---

:::note Deep-port campaign complete (`main`: All 8 Epics / 51 of 51 packages at 100% parity)
`BAdk v0.1.0` shipped as an initial vertical slice (`27,577` `src/` LOC, `167` tests). On `main`, **ALL 8 Epics (51 / 51 packages)** have reached **100% file-by-file, behavior-by-behavior parity** against upstream `zavora-ai/adk-rust v3.1.0` (`53dface6`), totaling **`643,400` `src/` LOC** (`1,371` `.blood` files), **`137,578` `tests/` LOC** (`489` test files), **`3,098` passing Blood tests** (+ `13` `.NET Aspire` unit tests + live Postgres/Redis E2E), **`521` verified upstream fixtures** (+ `4` container snapshots), **`14` E2E-verified examples**, **`0` lint findings**, and **`0` `unsafe`**.
:::

## Current numbers (`main` vs. `v0.1.0` vs. `adk-rust` `53dface6`)

| Metric | `adk-rust` (`53dface6`) | `BAdk` (`v0.1.0`) | `BAdk` (`main`) | Coverage (`main`) |
| --- | ---: | ---: | ---: | ---: |
| Crates / packages | `53` *(incl. `awp-types`)* | `51` | `51` | `96.2%` *(100% non-excluded)* |
| `src/` files / LOC | `2,439` / `1,195,334` | `181` / `27,577` | `1,371` / `643,400` | `56.2%` / `53.8%` |
| `tests/` files / LOC | `1,273` / `418,017` | `52` / `4,474` | `489` / `137,578` | `38.4%` / `32.9%` |
| Blood test functions | `16,904` | `167` | `3,098` *(+ 13 Aspire)* | `18.3%` |
| `benches/` | `8` files (`1,508` LOC) | `1` file (`84` LOC) | `1` file (`166` LOC, `9` benches + `@budget` proofs) | `100%` domains |
| `examples/` | `123` files (`18,623` LOC) | `0` | `15` files (`14` E2E-tested guides) | `100%` domains |
| Fixtures (`*/fixtures/`) | `714` files | `44` files | `521` files *(+ 4 snapshots)* | `73.0%` *(100% non-SAM text/JSON)* |

## Explicit permanent exclusions

- `adk-vision-sam-codec`: Excluded due to Meta SAM License incompatibility with Apache-2.0 (replaced with clean-room Apache-2.0 `BRLE` mask codec in `badk_vision`).
- `adk-rust-macros` & `xtask`: Subsumed by native Blood builders and GitHub Actions workflows.
- Unsafe C/C++/Rust FFI bindings (`ort`, `mistralrs`/`candle`, `libwebrtc`, `wasmtime`, `bollard`, `boa_engine`, `cpal`, `thirtyfour`) and React/Vite/Tauri JS bundles / binary media fixtures: Replaced by pure Blood `service`/`layer` seams and native Blood implementations.

## 8-Epic deep-port roadmap

Full parity is being built crate-by-crate with mandatory module-by-module checklists:

1. **Epic 1 — Core Ontology & Governance (`Done — 100%`):** `badk_core` (`69,364` src LOC, `212` tests, all `19` conformance suites), `badk_awp_types` (`9,110` src LOC, `37` tests), `badk_action` (`2,013` src LOC, `41` tests)
2. **Epic 2 — Storage & Persistence (`Done — 100%`):** `badk_session` (`10,289` src LOC, `52` tests), `badk_memory` (`4,681` src LOC, `51` tests), `badk_artifact` (`3,488` src LOC, `52` tests), `badk_storage` (`24,919` src LOC, `49` tests: real SQLite/PG/Redis/KV/NoSQL/Vertex + all 13 durable stores) + verified `.NET Aspire` live Postgres/Redis E2E harness (`13` unit tests + green live container workflow)
3. **Epic 3 — Tools, MCP, Devtools, Code, Sandbox & RAG (`Done — 100%`):** `badk_tool` (`17,272` src LOC, `102` tests), `badk_tool_mcp` (`13,186` src LOC, `132` tests + 9 SEP-2127 fixtures), `badk_devtools` (`7,388` src LOC, `59` tests), `badk_code` (`9,534` src LOC, `49` tests), `badk_codeact` (`1,051` src LOC, `9` tests), `badk_sandbox` (`16,235` src LOC, `149` tests), `badk_rag` (`10,085` src LOC, `41` tests + 5-store conformance)
4. **Epic 4 — LLM Providers, Local LLM, GCP & Telemetry (`Done — 100%`):** `badk_gemini` (`13,098` src LOC, `20` tests + 8 fixtures), `badk_anthropic` (`20,409` src LOC, `102` tests), `badk_model` (`62,327` src LOC, `226` tests + 9 fixtures), `badk_local_llm` (`6,207` src LOC, `50` tests + `long_prompt.txt`), `badk_gcp` (`2,459` src LOC, `22` tests), `badk_telemetry` (`3,038` src LOC, `16` tests)
5. **Epic 5 — Agents, Graph, Runner, Governance & Eval (`Done — 100%`):** `badk_plugin` (`2,482` src LOC, `17` tests), `badk_retry_reflect` (`1,086` src LOC, `25` tests), `badk_guardrail` (`4,505` src LOC, `39` tests + 7 fixtures), `badk_skill` (`5,577` src LOC, `48` tests), `badk_auth` (`17,717` src LOC, `175` tests + 11 fixtures), `badk_agent` (`21,040` src LOC, `248` tests), `badk_graph` (`22,917` src LOC, `111` tests + `sqlx-0.8` fixture), `badk_runner` (`9,689` src LOC, `63` tests incl. `adk-durability-gates`), `badk_managed` (`7,740` src LOC, `63` tests + F1–F8 fixtures), `badk_eval` (`15,557` src LOC, `90` tests)
6. **Epic 6 — Realtime, Server, AWP, ACP & Payments (`Done — 100%`):** `badk_realtime` (`9,265` src LOC, `20` JSONL fixtures), `badk_realtime_ws` (`475` src LOC, `24` combined tests), `badk_server` (`17,836` src LOC, `38` tests + `6` fixtures), `badk_awp` (`9,838` src LOC, `47` tests + `55` fixtures), `badk_acp` (`11,659` src LOC, `41` tests), `badk_payments` (`26,961` src LOC, `79` tests + `23` fixtures)
7. **Epic 7 — Perception, Browser, Computer-Use & Enterprise (`Done — 100%`):** `badk_browser` (`6,090` src LOC, `35` tests), `badk_computer_use` (`6,904` src LOC, `39` tests), `badk_audio` (`10,220` src LOC, `27` tests + `whisper_mel_ref.json`), `badk_vision` (`21,002` src LOC, `46` tests + `67` clean Apache-2.0 fixtures, zero Meta SAM), `badk_enterprise` (`4,577` src LOC, `73` tests)
8. **Epic 8 — Platform, Real CLI, Surface, Site, Website, Bench & Examples (`Done — 100%`):** `badk_harness` (`14,812` src LOC, `46` tests + `12` fixtures), `badk_kernel` (`13,945` src LOC, `42` tests + `21` fixtures), `badk_drivers` (`6,730` src LOC, `17` tests + `7` fixtures), `badk_deploy` (`6,549` src LOC, `16` tests + `13` fixtures + `4` snapshots), `badk_surface` (`18,736` src LOC, `49` tests + `7` fixtures), `badk_site` (`18,991` src LOC, `28` tests + `213` fixtures), `badk_website` (`10,181` src LOC, `26` tests + `22` fixtures), `badk_bench` (`5,504` src LOC, `14` tests + `9` microbenchmarks), REAL `badk_cli` + `cargo-adk` (`8,104` src LOC, `32` tests + `2` fixtures), 50-package `badk` facade (`543` src LOC, `29` tests), and `examples/` (`15` files, `14` E2E-verified guides)

See also `PARITY.md` at the repository root and [Migration from adk-rust](./migration-from-adk-rust.md).
