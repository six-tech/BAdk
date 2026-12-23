---
title: Migration from adk-rust
description: Complete 53-crate adk-rust v3.1.0 to 51-package BAdk mapping table, Rust-to-Blood idiom guide, and built-in 4.0 fixes.
group: Platform & Operations
order: 550
---

BAdk is porting `zavora-ai/adk-rust` (`v3.1.0`, commit `53dface62a0d04c8177a6c33a11b8b924c085fd5`) into idiomatic Blood `0.0.19`. See [Parity status & roadmap](./parity.md) for what is implemented in `v0.1.0` versus remaining deep-port epics.

## Idiom translation table

| Rust (`adk-rust`) | Blood (`BAdk`) | Why |
| --- | --- | --- |
| `Arc<dyn Trait>` | `shareable service` + `layer` + `provide { ... }` | Compile-time capability/effect tracking and zero ref-count churn |
| `Box<dyn Fn>` | Inline second-class closures or defunctionalized enums (`PluginRule`) | No heap boxing or escaping closure lifetimes |
| `Pin<Box<dyn Stream>>` | `Runner.run_with` inline callback or bounded Vyukov `Channel<Event>` | Zero vtable polling; explicit linear release |
| `Arc<RwLock<T>>` / `Arc<Mutex<T>>` | `Cell<T>`, `Atomic<T>`, or tiny zero-capture `Shared<Mutex<T>>` | Avoids contention and lock-poison panics |
| `serde_json::Value` | `badk_core.JsonValue` | Wraps `std.json.Value` with `std.Json`, `std.Show`, and canonical sorting |
| Recursive `Arc<Agent>` trees | Generational slab `AgentArena` + `Copy` `AgentId` | Zero cycles, zero `unsafe`, stale-handle detection |
| `#[derive(Clone)]` / `self` | Automatic `Clone`; explicit receiver param names (`me`, `r`, `ctx`) | `self` is a reserved keyword in Blood `0.0.19` |
| `mod::Type::method()` | `pkg.Type.method()` | Blood uses `.` for module/namespace qualification |
| `async fn` + Tokio | Direct-style effects + bare `scope { ... }` + `std.tasks.PoolTasks` | Zero colored-function split |
| `#[cfg(test)]` mocks | `ScriptedLlm`, `InMemory*`, `http.Client.Stub`, `FakeLocalEngine` | Reusable across unit, integration, and `--release` gates |

## 53-crate to 51-package mapping

| Upstream `adk-rust` crate(s) | BAdk package(s) | Notes |
| --- | --- | --- |
| `adk-core` | `badk_core` (`caps: []`) | Pure domain ontology + pure-Blood JSON Schema validator |
| `adk-awp-types` | `badk_awp_types` (`caps: []`) | Zero ADK deps |
| `adk-action` | `badk_action` (`caps: []`) | 14 action node configs + interpolation |
| `adk-session` | `badk_session` (`caps: []`) + `badk_storage` | SQLite/PG/Redis/KV isolated in `badk_storage` |
| `adk-memory` | `badk_memory` (`caps: []`) + `badk_storage` | Porter-stemmed FTS5 isolated in `badk_storage` |
| `adk-artifact` | `badk_artifact` (`caps: []`) + `badk_storage` | `StdArtifactFs` and SQLite artifacts isolated in `badk_storage` |
| `adk-tool` | `badk_tool` (`caps: []`) + `badk_tool_mcp` | MCP `jsonrpc`/`http` isolated in `badk_tool_mcp` |
| `adk-devtools` | `badk_devtools` (`[.Env, .Fs]`) | `ShellExecutor` seam avoids `.Process` |
| `adk-code`, `adk-codeact-monty`, `adk-sandbox`, `adk-rag` | `badk_code`, `badk_codeact`, `badk_sandbox`, `badk_rag` (`caps: []`) | Zero C++/JS/Python/WASM/Docker FFI |
| `adk-gemini`, `adk-anthropic`, `adk-model`, `adk-gcp` | `badk_gemini`, `badk_anthropic`, `badk_model`, `badk_gcp` | `http.Client` + `http.SseParser` + `schedule` |
| `adk-local-llm` / `mistralrs` seam | `badk_local_llm` (`caps: []`) | `pkg/gguf` header inspection + `LocalInferenceEngine` seam |
| `adk-telemetry` | `badk_telemetry` | `std.Log` + `pkg/metrics` + `pkg/otel` |
| `adk-plugin`, `adk-retry-reflect`, `adk-guardrail`, `adk-skill`, `adk-auth` | `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth` (`caps: []`) | All pure; `dev_*` JWT helpers documented non-prod |
| `adk-agent`, `adk-graph`, `adk-runner`, `adk-managed`, `adk-eval` | `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval` (`caps: []`) | Slab `AgentArena`, `PoolTasks` in tests |
| `adk-realtime` | `badk_realtime` (`caps: []`) + `badk_realtime_ws` | `WsConn` `IoSlot`/`wait_any` isolated in `badk_realtime_ws` |
| `adk-server`, `adk-awp`, `adk-acp`, `adk-payments` | `badk_server`, `badk_awp`, `badk_acp`, `badk_payments` | HTTP/SSE/A2A, AWP 1.x/2.0, ACP, decimal wallets |
| `adk-browser`, `adk-computer-use`, `adk-audio`, `adk-vision`, `adk-enterprise` | `badk_browser`, `badk_computer_use`, `badk_audio`, `badk_vision`, `badk_enterprise` | Clean-room RLE mask codec in `badk_vision` |
| `adk-vision-sam-codec` | **Excluded** | Meta SAM License is incompatible with Apache-2.0 |
| `adk-harness`, `adk-kernel`, `adk-drivers`, `adk-surface`, `adk-deploy`, `adk-site`, `adk-website`, `adk-bench` | `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench` (`caps: []`) | Zero React/Vite/Tauri JS bundles |
| `adk-cli` + `cargo-adk` | `badk_cli` | Merged into one CLI binary (`badk`) |
| `adk-rust` | `badk` | Umbrella facade package |
| `adk-rust-macros` | Subsumed | Replaced by typed Blood builders and `ToolDescriptor` |
| `xtask` | Subsumed | Replaced by `.github/workflows/{ci,release,docs}.yml` |
| `adk-durability-gates` | Subsumed | Replaced by workspace cross-package durability tests |

See [Architecture](./architecture.md#upfront-adk-rust-40-fixes) for the 9 upstream bug fixes built into BAdk from day one.
