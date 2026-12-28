# BAdk by Six

[![BloodPkg](https://bloodpkg.org/badge/six-tech/badk.svg)](https://bloodpkg.org/pkg/six-tech/badk/)

[![CI](https://github.com/six-tech/BAdk/actions/workflows/ci.yml/badge.svg)](https://github.com/six-tech/BAdk/actions/workflows/ci.yml)
[![Docs](https://img.shields.io/badge/docs-six--tech.github.io%2FBAdk-141414)](https://six-tech.github.io/BAdk/)

A capability-isolated, zero-`unsafe` Blood (`0.0.19`) full port of [zavora-ai/adk-rust](https://github.com/zavora-ai/adk-rust) (`v3.1.0`, commit `53dface62a0d04c8177a6c33a11b8b924c085fd5`) — structured into 51 Blood workspace packages with `service`/`layer` seams, single-SSOT `HistoryLog`, insertion-ordered `ToolDeclarations`, adjacent-run concurrency batching, `.NET Aspire` live Postgres/Redis E2E, and [documentation](https://six-tech.github.io/BAdk/).

> **Parity status (`main` — All 8 Epics Complete):** All **51 / 51 packages** have completed full file-by-file, behavior-by-behavior parity across Epics 1–8 (**`1,371`** `src/` files / **`643,400`** `src/` LOC, **`489`** `tests/` files / **`137,578`** `tests/` LOC, **`3,098`** passing Blood tests + **`13`** `.NET Aspire` tests, **`521`** verified upstream fixtures + `4` container snapshots, **`14`** end-to-end verified examples, **`0`** `unsafe`, **`0`** lint findings). See [PARITY.md](./PARITY.md) for the exact crate-by-crate breakdown and explicit permanent exclusions (`adk-vision-sam-codec` Meta SAM exclusion, C/C++ FFI replaced by Blood `service` seams).

## Workspace Architecture (51 Packages)

| Wave | Domain | Packages |
| --- | --- | --- |
| **Core Ontology** | Pure core contracts, AWP 1.x/2.0 wire types, deterministic action nodes (`caps: []`) | `badk_core`, `badk_awp_types`, `badk_action` |
| **Storage & Tools** | Sessions, memory, artifacts, SQLite/PG/Redis/KV backends, tools, MCP, devtools, code/sandbox, RAG | `badk_session`, `badk_memory`, `badk_artifact`, `badk_storage`, `badk_tool`, `badk_tool_mcp`, `badk_devtools`, `badk_code`, `badk_codeact`, `badk_sandbox`, `badk_rag` |
| **Models & Telemetry** | Gemini, Anthropic, OpenAI/compat providers, local GGUF seam, GCP LRO, GenAI telemetry | `badk_gemini`, `badk_anthropic`, `badk_model`, `badk_local_llm`, `badk_gcp`, `badk_telemetry` |
| **Runtime & Agents** | Plugins, retry/reflect, guardrails, skills, auth seams, slab `AgentArena`, `StateGraph`, `Runner`, durable managed runs, eval | `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval` |
| **Protocols & Realtime** | Realtime core + WS transports, HTTP/A2A server, AWP, ACP, payments, browser/computer-use, audio, vision (clean-room RLE), enterprise | `badk_realtime`, `badk_realtime_ws`, `badk_server`, `badk_awp`, `badk_acp`, `badk_payments`, `badk_browser`, `badk_computer_use`, `badk_audio`, `badk_vision`, `badk_enterprise` |
| **Platform, CLI & Facade** | Harness, kernel, drivers, surface, deploy, site, website, benchmarks, CLI, umbrella facade | `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench`, `badk_cli`, `badk` |

> **Security caveat:** Blood `0.0.19`'s `pkg/tls`, `pkg/http/tls`, `pkg/jwt`, and `std.crypto` are pre-alpha and unaudited. Keep TLS, auth, and signing behind swappable `service` seams.

## Quickstart

```sh
blood pkg add github:six-tech/BAdk@v0.1.0 --path pkg/badk
```

Or add an individual capability-isolated package such as `pkg/badk_core` (`caps: []`):

```rust
Dep {
    name: "badk_core"
    source: .Git { url: "https://github.com/six-tech/BAdk", tag: "v0.1.0", path: "pkg/badk_core" }
}
```

## Verification Commands

```sh
blood pkg fetch
blood check
blood lint --json
blood test --all-reaching
blood test --release --all-reaching
blood bench -k bench_ --samples 7
```

## License

Licensed under the [Apache License, Version 2.0](./LICENSE). Original Rust architecture by Zavora Technologies Ltd (`adk-rust`, Apache-2.0); Meta SAM-licensed code (`adk-vision-sam-codec`) is intentionally excluded.
