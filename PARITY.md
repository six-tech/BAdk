# BAdk Parity Status vs. `zavora-ai/adk-rust` (`v3.1.0`)

- **Upstream baseline:** [`zavora-ai/adk-rust`](https://github.com/zavora-ai/adk-rust) `v3.1.0` (`53dface62a0d04c8177a6c33a11b8b924c085fd5`)
- **Current `main` progress:** **Epics 1–4 complete (100% file-by-file parity)** (20 packages at full parity: core ontology, full storage + `.NET Aspire` live Postgres/Redis E2E, full tools/MCP/devtools/code/sandbox/RAG, and full Gemini/Anthropic/multi-provider models/local LLM/GCP/telemetry); Epics 5–8 in progress.
- **Last tagged release (`v0.1.0`):** Initial foundational / vertical-slice release.

## Honest Snapshot (`main` vs. `v0.1.0` vs. `adk-rust`)

| Metric | `adk-rust` (`53dface6`) | `BAdk` (`v0.1.0`) | `BAdk` (`main`) | Coverage (`main`) |
| --- | ---: | ---: | ---: | ---: |
| Workspace crates / packages | `53` *(incl. `awp-types`)* | `51` | `51` | `96.2%` |
| `src/` files | `2,439` `.rs` | `181` `.blood` | `658` `.blood` | `27.0%` |
| `src/` LOC | `1,195,334` | `27,577` | `318,204` | `26.6%` |
| `tests/` files | `1,273` `.rs` | `52` `.blood` | `244` `.blood` | `19.2%` |
| `tests/` LOC | `418,017` | `4,474` | `66,396` | `15.9%` |
| Blood test functions | `16,904` | `167` | `1,561` | `9.2%` |
| `benches/` | `8` files (`1,508` LOC) | `1` file (`84` LOC) | `1` file (`84` LOC) | `5.6%` |
| `examples/` | `123` files (`18,623` LOC) | `0` | `0` | `0.0%` |
| Fixtures (`*/fixtures/`) | `714` files | `44` files | `72` files | `10.1%` |

## Completed Epics vs. What Remains

**Completed at 100% file-by-file parity on `main`:**
- **Epic 1 (`badk_core`, `badk_awp_types`, `badk_action`):** `134` `src/` files (`80,487` LOC), `16` `tests/` files (`12,910` LOC), `290` tests (`59` seeded property tests), including all `19` upstream conformance suites.
- **Epic 2 (`badk_session`, `badk_memory`, `badk_artifact`, `badk_storage` + `.NET Aspire` E2E):** `81` `src/` files (`43,377` LOC), `28` `tests/` files (`8,185` LOC), `204` Blood tests + `13` `.NET Aspire` harness unit tests + verified green live Postgres/Redis Aspire E2E suite.
- **Epic 3 (`badk_tool`, `badk_tool_mcp`, `badk_devtools`, `badk_code`, `badk_codeact`, `badk_sandbox`, `badk_rag`):** `179` `src/` files (`74,751` LOC), `97` `tests/` files (`20,995` LOC), `541` package tests, `9` SEP-2127 server card fixtures.
- **Epic 4 (`badk_gemini`, `badk_anthropic`, `badk_model`, `badk_local_llm`, `badk_gcp`, `badk_telemetry`):** `178` `src/` files (`107,538` LOC), `71` `tests/` files (`21,940` LOC), `436` package tests, `18` fixtures. Ships full `adk-gemini` (Studio/Vertex/Batch/Cache/Files/Decisions/Interactions), full `adk-anthropic` (all 97 types, streaming, files, managed agents, webhooks), full 133-file `adk-model` (catalog, capability table, pricing, SystemOne, Gemini, Anthropic, OpenAI Chat/Responses/Decisions, OpenRouter, DeepSeek, Azure AI, AWS Bedrock + SigV4 + EventStream, Groq, Ollama, Meta Muse + realtime ASR WS, OpenCode), full `adk-mistralrs` + `pkg/gguf`, `adk-gcp`, and `adk-telemetry` (GenAI v1.42 semconv, SQLite/GCP/OTLP exporters).

Major gaps remaining in Epics 5–8:
- **`badk_plugin` / `badk_retry_reflect` / `badk_guardrail` / `badk_skill` / `badk_auth` / `badk_agent` / `badk_graph` / `badk_runner` / `badk_managed` / `badk_eval` (Epic 5 — In Progress):** Core execution loops exist; missing full `codeact`, `team`, `workflow`, `ambient`, full `StateGraph` time-travel/subgraphs, full `adk-auth` OIDC/SCIM/ABAC/RFC-9421, full `adk-guardrail` Model Armor, full `adk-eval`, and `adk-durability-gates`.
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
| **Epic 3** | `badk_tool`, `badk_tool_mcp`, `badk_devtools`, `badk_code`, `badk_codeact`, `badk_sandbox`, `badk_rag` | Full non-MCP `adk-tool`, full MCP client/manager/server/OAuth/card fixtures, contained `adk-devtools`, `adk-code`/`adk-codeact`, cross-platform `adk-sandbox`, full `adk-rag` + 5-store conformance (`179` src files / `74,751` LOC, `97` test files / `20,995` LOC, `541` tests) | **Done (100%)** |
| **Epic 4** | `badk_gemini`, `badk_anthropic`, `badk_model`, `badk_local_llm`, `badk_gcp`, `badk_telemetry` | Full Gemini, Anthropic, 133-file multi-provider `adk-model`, `adk-mistralrs`/GGUF, `adk-gcp`, `adk-telemetry` + 18 fixtures (`178` src files / `107,538` LOC, `71` test files / `21,940` LOC, `436` tests) | **Done (100%)** |
| **Epic 5** | `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval` | Full agents (`codeact`/`team`/`ambient`), full `StateGraph`, `Runner`, `auth`, `eval`, durability gates | In Progress |
| **Epic 6** | `badk_realtime`, `badk_realtime_ws`, `badk_server`, `badk_awp`, `badk_acp`, `badk_payments` | Full A2A/AWP/REST/background/MCP HTTP server, Realtime WS transports, ACP, payments | Planned |
| **Epic 7** | `badk_browser`, `badk_computer_use`, `badk_audio`, `badk_vision`, `badk_enterprise` | Full WebDriver, computer-use, audio pipelines, vision streaming/analyst/clean-room RLE, enterprise | Planned |
| **Epic 8** | `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench`, `badk_cli`, `badk`, `examples/` | Full harness/kernel/surface/site/website/deploy/bench, real `badk_cli`, runnable examples | Planned |

## Explicit Permanent Exclusions
- `adk-vision-sam-codec`: Excluded due to Meta SAM License incompatibility with Apache-2.0 (replaced with clean-room Apache-2.0 `BRLE` mask codec in `badk_vision`).
- `adk-rust-macros` & `xtask`: Rust proc-macros and Cargo xtask replaced by native Blood builders and GitHub Actions workflows.
- Unsafe C/C++/Rust FFI bindings (`ort`, `mistralrs`/`candle`, `libwebrtc`, `wasmtime`, `bollard`, `boa_engine`, `cpal`, `thirtyfour`) and React/Vite/Tauri JS bundles: Replaced by pure Blood `service`/`layer` seams and native Blood implementations.
