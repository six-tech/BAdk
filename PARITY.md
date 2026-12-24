# BAdk Parity Status vs. `zavora-ai/adk-rust` (`v3.1.0`)

- **Upstream baseline:** [`zavora-ai/adk-rust`](https://github.com/zavora-ai/adk-rust) `v3.1.0` (`53dface62a0d04c8177a6c33a11b8b924c085fd5`)
- **Current `main` progress:** **Epics 1–5 complete (100% file-by-file parity)** (30 packages at full parity: core ontology, full storage + `.NET Aspire` live Postgres/Redis E2E, full tools/MCP/devtools/code/sandbox/RAG, full Gemini/Anthropic/multi-provider models/local LLM/GCP/telemetry, and full plugins/retry/guardrails/skills/auth/agents/graph/runner/durability/managed/eval); Epics 6–8 in progress.
- **Last tagged release (`v0.1.0`):** Initial foundational / vertical-slice release.

## Honest Snapshot (`main` vs. `v0.1.0` vs. `adk-rust`)

| Metric | `adk-rust` (`53dface6`) | `BAdk` (`v0.1.0`) | `BAdk` (`main`) | Coverage (`main`) |
| --- | ---: | ---: | ---: | ---: |
| Workspace crates / packages | `53` *(incl. `awp-types`)* | `51` | `51` | `96.2%` |
| `src/` files | `2,439` `.rs` | `181` `.blood` | `873` `.blood` | `35.8%` |
| `src/` LOC | `1,195,334` | `27,577` | `420,798` | `35.2%` |
| `tests/` files | `1,273` `.rs` | `52` `.blood` | `340` `.blood` | `26.7%` |
| `tests/` LOC | `418,017` | `4,474` | `104,450` | `25.0%` |
| Blood test functions | `16,904` | `167` | `2,403` | `14.2%` |
| `benches/` | `8` files (`1,508` LOC) | `1` file (`84` LOC) | `1` file (`84` LOC) | `5.6%` |
| `examples/` | `123` files (`18,623` LOC) | `0` | `0` | `0.0%` |
| Fixtures (`*/fixtures/`) | `714` files | `44` files | `101` files | `14.1%` |

## Completed Epics vs. What Remains

**Completed at 100% file-by-file parity on `main`:**
- **Epic 1 (`badk_core`, `badk_awp_types`, `badk_action`):** `134` `src/` files (`80,487` LOC), `16` `tests/` files (`12,910` LOC), `290` tests (`59` seeded property tests), including all `19` upstream conformance suites.
- **Epic 2 (`badk_session`, `badk_memory`, `badk_artifact`, `badk_storage` + `.NET Aspire` E2E):** `81` `src/` files (`43,377` LOC), `28` `tests/` files (`8,185` LOC), `204` Blood tests + `13` `.NET Aspire` harness unit tests + verified green live Postgres/Redis Aspire E2E suite.
- **Epic 3 (`badk_tool`, `badk_tool_mcp`, `badk_devtools`, `badk_code`, `badk_codeact`, `badk_sandbox`, `badk_rag`):** `179` `src/` files (`74,751` LOC), `97` `tests/` files (`20,995` LOC), `541` package tests, `9` SEP-2127 server card fixtures.
- **Epic 4 (`badk_gemini`, `badk_anthropic`, `badk_model`, `badk_local_llm`, `badk_gcp`, `badk_telemetry`):** `178` `src/` files (`107,538` LOC), `71` `tests/` files (`21,940` LOC), `436` package tests, `18` fixtures.
- **Epic 5 (`badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval`):** `248` `src/` files (`108,310` LOC), `106` `tests/` files (`39,081` LOC), `879` package tests, `29` fixtures. Ships full plugins, retry/reflect, Model Armor guardrails (`7` fixtures), AgentSkills + registry ZIP extraction, RBAC/SSO/OIDC/Federation/RFC-9162 signed audit/RFC-9421 Web Bot Auth (`11` fixtures), full `adk-agent` (`LlmAgent`/workflows/CodeAct/Team/Blackboard/Ambient/Coding), full `adk-graph` (Pregel/subgraphs/time-travel/HITL/Functional API/checkpointers/`sqlx-0.8` migration/YAML), full `adk-runner` + `adk-durability-gates` + `adk-managed` (`f1..f8` fixtures), and full `adk-eval` (judges, calibration, drift ledger, sequential/Bayesian experiments, online eval, vision AP/mAP).

Major gaps remaining in Epics 6–8:
- **`badk_realtime*` / `badk_server` / `badk_awp` / `badk_acp` / `badk_payments` (Epic 6 — In Progress):** Minimal vertical slices; missing full A2A v1.0, AWP 2.0 (`55` fixtures), REST/background/agent_engine/MCP routes, full ACP, full Realtime WS protocols (`20` JSONL fixtures), and full payments rails (`23` ACP/AP2 fixtures).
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
| **Epic 5** | `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval` | Full plugins, retry/reflect, Model Armor, AgentSkills, RBAC/SSO/Federation/RFC-9421 auth, full `adk-agent`, full `adk-graph` Pregel/checkpoints/Functional/YAML, `adk-runner` + `adk-durability-gates` + `adk-managed`, full `adk-eval` + 29 fixtures (`248` src files / `108,310` LOC, `106` test files / `39,081` LOC, `879` tests) | **Done (100%)** |
| **Epic 6** | `badk_realtime`, `badk_realtime_ws`, `badk_server`, `badk_awp`, `badk_acp`, `badk_payments` | Full A2A/AWP/REST/background/MCP HTTP server, Realtime WS transports, ACP, payments | In Progress |
| **Epic 7** | `badk_browser`, `badk_computer_use`, `badk_audio`, `badk_vision`, `badk_enterprise` | Full WebDriver, computer-use, audio pipelines, vision streaming/analyst/clean-room RLE, enterprise | Planned |
| **Epic 8** | `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench`, `badk_cli`, `badk`, `examples/` | Full harness/kernel/surface/site/website/deploy/bench, real `badk_cli`, runnable examples | Planned |

## Explicit Permanent Exclusions
- `adk-vision-sam-codec`: Excluded due to Meta SAM License incompatibility with Apache-2.0 (replaced with clean-room Apache-2.0 `BRLE` mask codec in `badk_vision`).
- `adk-rust-macros` & `xtask`: Rust proc-macros and Cargo xtask replaced by native Blood builders and GitHub Actions workflows.
- Unsafe C/C++/Rust FFI bindings (`ort`, `mistralrs`/`candle`, `libwebrtc`, `wasmtime`, `bollard`, `boa_engine`, `cpal`, `thirtyfour`) and React/Vite/Tauri JS bundles: Replaced by pure Blood `service`/`layer` seams and native Blood implementations.
