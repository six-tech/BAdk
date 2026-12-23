# BAdk Parity Status vs. `zavora-ai/adk-rust` (`v3.1.0`)

- **Upstream baseline:** [`zavora-ai/adk-rust`](https://github.com/zavora-ai/adk-rust) `v3.1.0` (`53dface62a0d04c8177a6c33a11b8b924c085fd5`)
- **Current `main` progress:** **Epics 1 & 2 complete (100% file-by-file parity)** (`badk_core`, `badk_awp_types`, `badk_action`, `badk_session`, `badk_memory`, `badk_artifact`, `badk_storage` + `.NET Aspire` live Postgres/Redis E2E harness); Epics 3–8 in progress.
- **Last tagged release (`v0.1.0`):** Initial foundational / vertical-slice release.

## Honest Snapshot (`main` vs. `v0.1.0` vs. `adk-rust`)

| Metric | `adk-rust` (`53dface6`) | `BAdk` (`v0.1.0`) | `BAdk` (`main`) | Coverage (`main`) |
| --- | ---: | ---: | ---: | ---: |
| Workspace crates / packages | `53` *(incl. `awp-types`)* | `51` | `51` | `96.2%` |
| `src/` files | `2,439` `.rs` | `181` `.blood` | `360` `.blood` | `14.8%` |
| `src/` LOC | `1,195,334` | `27,577` | `145,056` | `12.1%` |
| `tests/` files | `1,273` `.rs` | `52` `.blood` | `89` `.blood` | `7.0%` |
| `tests/` LOC | `418,017` | `4,474` | `24,887` | `6.0%` |
| Blood test functions | `16,904` | `167` | `627` | `3.7%` |
| `benches/` | `8` files (`1,508` LOC) | `1` file (`84` LOC) | `1` file (`84` LOC) | `5.6%` |
| `examples/` | `123` files (`18,623` LOC) | `0` | `0` | `0.0%` |
| Fixtures (`*/fixtures/`) | `714` files | `44` files | `44` files | `6.2%` |

## Completed Epics vs. What Remains

**Completed at 100% file-by-file parity on `main`:**
- **Epic 1 (`badk_core`, `badk_awp_types`, `badk_action`):** `134` `src/` files (`80,487` LOC), `16` `tests/` files (`12,910` LOC), `290` tests (`59` seeded property tests), including all `19` upstream conformance suites and full `governance`, `approval`, `egress`, `metering`, `budget`, `subject`, and callback/context/model parity.
- **Epic 2 (`badk_session`, `badk_memory`, `badk_artifact`, `badk_storage` + `.NET Aspire` E2E):** `81` `src/` files (`43,377` LOC), `28` `tests/` files (`8,185` LOC), `204` Blood tests + `13` `.NET Aspire` harness unit tests + live Postgres/Redis Aspire E2E suite (`.github/workflows/e2e.yml`). Ships full pure `badk_session`/`badk_memory`/`badk_artifact`, real SQLite (`pkg/bsqlite` + FTS5 + all 13 durable stores), real PostgreSQL (`pkg/pg` + all 13 durable stores), real Redis (`pkg/redis` + Lua + all 13 durable stores), real `pkg/kv` stores, encrypted session rewrap, and Firestore/MongoDB/Neo4j/Vertex AI codecs + `InMemory*Transport` layers.

Major gaps remaining in Epics 3–8:
- **`badk_tool` / `badk_tool_mcp` / `badk_devtools` / `badk_code` / `badk_codeact` / `badk_sandbox` / `badk_rag` (Epic 3 — In Progress):** Missing full MCP server/client/sampling/elicitation/OAuth suite, built-in/advisor/vertex/bigquery/spanner/slack/example-store tools, contained devtools, sandbox/code executors, and RAG vector stores.
- **`badk_gemini` / `badk_anthropic` / `badk_model` (3.3–8.6% LOC):** Wire foundations only; missing full provider endpoints, streaming edge cases, batch/files/admin APIs, full pricing catalog, and ~94+ upstream provider test suites.
- **`badk_agent` / `badk_graph` / `badk_runner` / `badk_auth` / `badk_eval` / `badk_managed` (2.3–3.9% LOC):** Core execution loops exist; missing full `codeact`, `team`, `workflow`, `ambient`, full `StateGraph` time-travel/subgraphs, full `adk-auth` OIDC/SCIM/ABAC, and full `adk-eval` / `adk-durability-gates`.
- **`badk_server` / `badk_realtime*` / `badk_awp` / `badk_acp` / `badk_payments` (0.9–3.6% LOC):** Minimal vertical slices; missing full A2A v1.0, AWP 2.0, REST/background/agent_engine/MCP routes, full ACP, full Realtime WS protocols, and full payments rails.
- **`badk_browser` / `badk_computer_use` / `badk_audio` / `badk_vision` / `badk_enterprise` (0.9–4.6% LOC):** Core types and basic codecs only; missing full WebDriver, streaming vision/analyst/team, audio providers, and enterprise tenancy/SDK.
- **`badk_harness` / `badk_kernel` / `badk_drivers` / `badk_surface` / `badk_deploy` / `badk_site` / `badk_website` / `badk_bench` (0.3–1.9% LOC):** Core data models and happy-path helpers only.
- **`badk_cli` (0.3% LOC):** Subcommand parser and smoke handlers only — `serve`, `new`, `tui`, `bench`, and `run` do not yet run a real server, write scaffold files to disk, launch an interactive TUI, or execute configured LLM providers.

## Full-Port Deep-Port Roadmap (Epics 1–8)

Full parity is executed crate-by-crate with mandatory file-by-file module checklists (`src/**/*.rs` + `tests/**/*.rs` + `fixtures/*`) per epic:

| Epic | Target Packages | Scope | Status |
| --- | --- | --- | --- |
| **Epic 1** | `badk_core`, `badk_awp_types`, `badk_action` | Full 97-file `adk-core`, 27-file `awp-types`, 4-file `adk-action` module & test parity (`134` src files / `80,487` LOC, `16` test files / `12,910` LOC, `290` tests, `59` seeded properties, all `19` conformance suites) | **Done (100%)** |
| **Epic 2** | `badk_session`, `badk_memory`, `badk_artifact`, `badk_storage` | Full pure session/memory/artifact + real SQLite/PG/Redis/KV/NoSQL/Vertex backends, all 13 durable stores, encrypted rewrap, `.NET Aspire` live Postgres/Redis E2E (`81` src files / `43,377` LOC, `28` test files / `8,185` LOC, `204` Blood tests + `13` Aspire unit tests) | **Done (100%)** |
| **Epic 3** | `badk_tool`, `badk_tool_mcp`, `badk_devtools`, `badk_code`, `badk_codeact`, `badk_sandbox`, `badk_rag` | Full MCP suite, builtin/advisor/vertex tools, real devtools, sandbox/code/RAG | In Progress |
| **Epic 4** | `badk_gemini`, `badk_anthropic`, `badk_model`, `badk_local_llm`, `badk_gcp`, `badk_telemetry` | Full multi-provider wire/API parity, pricing, GGUF, GCP, OTel, all provider fixtures | Planned |
| **Epic 5** | `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval` | Full agents (`codeact`/`team`/`ambient`), full `StateGraph`, `Runner`, `auth`, `eval`, durability gates | Planned |
| **Epic 6** | `badk_realtime`, `badk_realtime_ws`, `badk_server`, `badk_awp`, `badk_acp`, `badk_payments` | Full A2A/AWP/REST/background/MCP HTTP server, Realtime WS transports, ACP, payments | Planned |
| **Epic 7** | `badk_browser`, `badk_computer_use`, `badk_audio`, `badk_vision`, `badk_enterprise` | Full WebDriver, computer-use, audio pipelines, vision streaming/analyst/clean-room RLE, enterprise | Planned |
| **Epic 8** | `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench`, `badk_cli`, `badk`, `examples/` | Full harness/kernel/surface/site/website/deploy/bench, real `badk_cli`, runnable examples | Planned |

## Explicit Permanent Exclusions
- `adk-vision-sam-codec`: Excluded due to Meta SAM License incompatibility with Apache-2.0 (replaced with clean-room Apache-2.0 `BRLE` mask codec in `badk_vision`).
- `adk-rust-macros` & `xtask`: Rust proc-macros and Cargo xtask replaced by native Blood builders and GitHub Actions workflows.
- Unsafe C/C++/Rust FFI bindings (`ort`, `mistralrs`/`candle`, `libwebrtc`, `wasmtime`, `bollard`, `boa_engine`, `cpal`, `thirtyfour`) and React/Vite/Tauri JS bundles: Replaced by pure Blood `service`/`layer` seams and native Blood implementations.
