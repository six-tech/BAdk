---
title: Introduction
description: Overview of BAdk — a capability-isolated, zero-unsafe Blood 0.0.19 port of adk-rust v3.1.0 organized into 51 workspace packages.
group: Start
order: 10
---

BAdk is a Blood `0.0.19` Agent Development Kit being ported from [`zavora-ai/adk-rust`](https://github.com/zavora-ai/adk-rust) (`v3.1.0`, commit `53dface62a0d04c8177a6c33a11b8b924c085fd5`). Rather than translating Rust `Arc<dyn Trait>`, `Box<dyn Fn>`, and `Pin<Box<dyn Stream>>` line for line, BAdk structures the 53 upstream crates into 51 Blood-native packages built on `shareable service` seams, generational slab arenas, and explicit capability isolation.

:::warning Current scope (`v0.1.0`)
`v0.1.0` is an **initial foundational vertical slice**, not yet full parity with `adk-rust v3.1.0`. Check [Parity status & roadmap](./parity.md) before adopting individual packages.
:::

## Why Blood-native instead of a 1:1 Rust port

- **Zero `unsafe` and zero `std.rt.*` bypasses:** Every `.blood` source and test file passes static safety checks and `blood lint --json` with zero findings.
- **Explicit capability boundaries:** Core packages (`badk_core`, `badk_awp_types`, `badk_action`, `badk_session`, `badk_memory`, `badk_artifact`, `badk_tool`, `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval`, `badk_realtime`, `badk_harness`, `badk_kernel`, `badk_surface`, and more) declare `caps: []`. Network, filesystem, SQLite, HTTP, WebSocket, audio, and CLI I/O live strictly in companion packages.
- **Deterministic testability:** External runtimes (LLMs, SQL/KV databases, MCP servers, sandboxes, local GGUF engines, browsers, vision models, audio devices, deploy targets, and site publishers) are modeled behind `shareable service` interfaces with offline test fakes.
- **Upfront 4.0 design fixes:** Single-SSOT `HistoryLog` (`#1260`), transient `StreamDelta` vs. committed `Event` separation (`#701`), explicit `active_agent` routing (`#419`), retained per-turn history transforms (`#1258`), post-callback approval fingerprints (`#1210`), adjacent-run `Auto` tool concurrency batching (`#1254`), and `OutcomeUnknown` safety for non-idempotent tools are built into the core types.

## Workspace overview (51 packages)

| Domain | Packages | Notes |
| --- | --- | --- |
| Core ontology | `badk_core`, `badk_awp_types`, `badk_action` | Pure `caps: []` foundations; zero ADK deps in `badk_core` and `badk_awp_types` |
| Storage & retrieval | `badk_session`, `badk_memory`, `badk_artifact`, `badk_storage`, `badk_rag` | Pure stores + `badk_storage` SQLite/FTS5/PG/Redis/KV I/O companion |
| Tools, MCP & sandboxes | `badk_tool`, `badk_tool_mcp`, `badk_devtools`, `badk_code`, `badk_codeact`, `badk_sandbox` | Pure governance + `badk_tool_mcp` (`jsonrpc`/`http`) and `badk_devtools` (`Fs`/`walk`) |
| Models & telemetry | `badk_gemini`, `badk_anthropic`, `badk_model`, `badk_local_llm`, `badk_gcp`, `badk_telemetry` | Provider HTTP/SSE/NDJSON clients, GGUF header inspection, GCP LRO, GenAI OTel/metrics |
| Runtime & governance | `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval` | All `caps: []`; `badk_agent` and `badk_runner` run parallel tests on `PoolTasks` |
| Protocols & perception | `badk_realtime`, `badk_realtime_ws`, `badk_server`, `badk_awp`, `badk_acp`, `badk_payments`, `badk_browser`, `badk_computer_use`, `badk_audio`, `badk_vision`, `badk_enterprise` | Realtime WS, HTTP/SSE/A2A server, AWP 1.x/2.0, ACP, decimal wallets, clean-room RLE vision |
| Platform, CLI & facade | `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench`, `badk_cli`, `badk` | Headless surface routers, deploy/site seams, benchmarks, `badk` CLI, umbrella facade |

See [Migration from adk-rust](./migration-from-adk-rust.md) for the exact 53-crate to 51-package mapping, including why `adk-rust-macros`, `xtask`, `cargo-adk`, `adk-durability-gates`, and `adk-vision-sam-codec` do not have separate packages.

## Licensing and exclusions

BAdk is licensed under **Apache-2.0**, matching the upstream `adk-rust` license.

- **Meta SAM exclusion:** The upstream `adk-vision-sam-codec` crate carries the Meta SAM License (incompatible with Apache-2.0) and is intentionally **excluded**. `badk_vision` provides a clean-room Apache-2.0 RLE/binary mask codec instead.
- **No JS/Tauri bundles or media:** React/Vite/Tauri frontend bundles from `adk-surface` and podcast `.wav`/`.mp4` files from upstream docs are excluded.
- **Security caveat:** Blood `0.0.19`'s `pkg/tls`, `pkg/http/tls`, `pkg/jwt`, and `std.crypto` are pre-alpha and unaudited. Keep cryptographic and transport boundaries behind swappable `service` seams.

## Next steps

- Follow [Quickstart](./quickstart.md) to install BAdk and execute an agent turn.
- Read [Architecture](./architecture.md) to understand capability isolation and `service`/`layer` composition.
- Browse [Core types](./core-types.md) for the frozen `badk_core` contracts shared across all packages.
