---
title: BAdk
description: Capability-isolated, zero-unsafe Agent Development Kit for Blood 0.0.19 — 51 workspace packages covering agents, graphs, tools, MCP, realtime voice, AWP, ACP, RAG, and evaluation.
eyebrow: Six · Agent Development Kit for Blood
headline: Multi-agent systems with zero unsafe and explicit capabilities
lede: An active Blood-native port of adk-rust v3.1.0 organized into 51 capability-isolated workspace packages. v0.1.0 ships the foundational vertical slice (core ontology, InMemory + SQLite FTS5 storage, baseline provider codecs, agent/graph/runner loops, and loopback SSE/WS proofs) — full crate-by-crate parity is tracked in Parity status.
install: blood pkg add github:six-tech/BAdk@v0.1.0 --path pkg/badk
facts:
  - { label: Packages, value: "51 workspace members" }
  - { label: Safety, value: "0 unsafe · 0 std.rt" }
  - { label: Core caps, value: "caps: [] (pure)" }
  - { label: License, value: "Apache-2.0" }
heroTitle: agent.blood
heroLang: blood
heroCode: |
  let arena = badk_agent.AgentArena.new()
  let cfg = badk_agent.LlmAgentConfig.new("assistant", "gemini-2.5-flash")
  let _id = arena.insert(.Llm { config: move cfg })

  let id = badk_core.AdkIdentity.from_parts("demo", "alice", "s-1")?
  let runner = badk_runner.Runner.new(
      move id,
      move arena,
      "assistant",
      badk_runner.RunConfig.default(),
  )
  let reply = runner.ask("Summarize the workspace layout.", 1000)?
features:
  - title: Pure core, explicit capabilities
    text: "Core types, agents, graphs, runners, sessions, memory, artifacts, tools, guardrails, skills, eval, harness, and realtime state machines declare caps: [] — host I/O lives in dedicated companion packages."
    link: ./docs/architecture.md
  - title: Service seams instead of Arc<dyn Trait>
    text: LlmService, ToolRegistry, SessionService, MemoryService, ArtifactService, and AgentHooks are shareable Blood services wired cleanly via provide and layer.
    link: ./docs/core-types.md
  - title: Single-SSOT history and 4.0 fixes
    text: Append-only HistoryLog, transient StreamDelta separation, explicit active_agent routing, insertion-ordered ToolDeclarations, and adjacent-run Auto tool batching are built in upfront.
    link: ./docs/events-and-streaming.md
  - title: Multi-provider LLM stack
    text: Gemini (Studio, Vertex, Decisions, Interactions), Anthropic Messages, OpenAI Chat and Responses, 16 compat presets, Ollama NDJSON, GGUF inspection, FallbackLlm, and ScriptedLlm.
    link: ./docs/models.md
  - title: Storage, MCP, code and RAG
    text: Scoped sessions, Porter-stemmed SQLite FTS5 memory, bi-temporal GraphMemoryService, versioned artifacts, MCP JSON-RPC 2.0, contained devtools, sandbox policies, and hybrid BM25/cosine RAG.
    link: ./docs/memory-and-rag.md
  - title: Realtime, A2A, AWP and ACP
    text: Non-blocking concurrent tool dispatch during audio streaming, single-owner WsConn IoSlot/wait_any loops, HTTP/SSE/A2A server, AWP 1.x/2.0 manifests, and ACP JSON-RPC 2.0.
    link: ./docs/realtime-voice.md
next:
  - { title: Introduction, text: "Explore the 51-package workspace map, design goals, and licensing notes.", link: ./docs/introduction.md }
  - { title: Quickstart, text: "Wire ScriptedLlm or GeminiLlm into AgentArena and run your first turn.", link: ./docs/quickstart.md }
  - { title: Parity status & roadmap, text: "Honest crate-by-crate status of v0.1.0 vs. adk-rust v3.1.0 and the 8-epic deep-port plan.", link: ./docs/parity.md }
  - { title: Migration from adk-rust, text: "53-crate to 51-package map and Rust-to-Blood idiom reference.", link: ./docs/migration-from-adk-rust.md }
  - { title: Security & capabilities, text: "Audit the capability matrix, service seams, and Blood 0.0.19 crypto caveats.", link: ./docs/security-and-capabilities.md }
---

## Architecture at a glance

BAdk replaces dynamic trait-object graphs and nested mutexes with Blood `0.0.19` value types, generational slab arenas, and explicit `shareable service` seams.

```mermaid
flowchart TB
  App["Application / badk_cli"] --> Facade["badk umbrella facade"]
  Facade --> Runner["badk_runner (caps: [])"]
  Runner --> Arena["badk_agent · AgentArena (caps: [])"]
  Runner --> Graph["badk_graph · StateGraph (caps: [])"]
  Runner --> Gov["badk_plugin · badk_guardrail · badk_auth (caps: [])"]
  Runner --> Core["badk_core · HistoryLog · ToolDeclarations (caps: [])"]
  Arena --> LlmSeam["LlmService seam"]
  LlmSeam --> Providers["badk_gemini · badk_anthropic · badk_model · badk_local_llm"]
  Runner --> StoreSeam["Session / Memory / Artifact seams"]
  StoreSeam --> Storage["badk_storage (bsqlite FTS5 · pg · redis · kv)"]
  Runner --> Proto["badk_server · badk_realtime_ws · badk_awp · badk_acp"]
```

## Verify locally with deterministic fakes

Every provider, store, sandbox, browser, audio, vision, deploy, and site boundary sits behind a swappable `shareable service`. You can test full multi-hop agent conversations offline using `badk_model.ScriptedLlm` and `badk_session.InMemorySessionLayer`.

```blood
let llm = badk_model.ScriptedLlm.new("demo", [
    badk_model.ScriptedResponse.text("Hello from BAdk."),
])
let reply = provide {
    badk_model.ScriptedLlmService(llm)
    badk_session.InMemorySessionLayer
    badk_agent.NoCustomAgents
    my_tools
    std.tasks.PoolTasks
} {
    runner.ask("Say hello.", 1000)?
}
```

Read [Testing](./docs/testing.md) for isolated `--db` runs, `--seeds 64` property tests, `--release` `PoolTasks` gates, and `@budget(max_heap_allocs: 0)` hot-path proofs.

:::warning Security caveat
Blood `0.0.19`'s `pkg/tls`, `pkg/http/tls`, `pkg/jwt`, and `std.crypto` are pre-alpha and unaudited. Keep TLS, authentication, token verification, and signing behind swappable `service` seams. See [Security and capabilities](./docs/security-and-capabilities.md).
:::
