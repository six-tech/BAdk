---
title: Architecture
description: Capability isolation across 51 Blood packages, service/layer dependency injection, generational slab AgentArena, streaming design, and upfront 4.0 fixes.
group: Start
order: 30
---

BAdk is structured as a single Blood workspace (`workspace.blood`) containing 51 packages with strict dependency direction and minimal capability grants.

## Layering and dependency flow

```mermaid
flowchart TB
  L0["Core Ontology (caps: [])<br/>badk_core · badk_awp_types · badk_action"]
  L1["Pure Domain Services (caps: [])<br/>session · memory · artifact · tool · rag · code · sandbox<br/>plugin · retry_reflect · guardrail · skill · auth"]
  L2["Orchestration (caps: [])<br/>agent · graph · runner · managed · eval · realtime · harness · kernel"]
  L3["I/O & Protocol Companions<br/>storage · tool_mcp · devtools · gemini · anthropic · model<br/>gcp · telemetry · realtime_ws · server · audio · cli"]
  L4["Umbrella Facade<br/>badk"]

  L0 --> L1
  L1 --> L2
  L2 --> L3
  L3 --> L4
```

Only three transitive-only dependencies appear in `workspace.blood` `grants:` (`http->tls`, `http->tls.io`, `tui->terminal`). In Blood `0.0.19`, direct dependencies carry their authority on their `Dep` edge rather than in workspace `grants:`.

## Capability isolation

More than two-thirds of the workspace runs with `caps: []`, making it structurally impossible for core agent, graph, tool-governance, session, memory, guardrail, or eval code to touch the filesystem, clock, network, or environment.

| Capability profile | Packages |
| --- | --- |
| Pure (`caps: []`, 38 packages) | `badk_core`, `badk_awp_types`, `badk_action`, `badk_session`, `badk_memory`, `badk_artifact`, `badk_tool`, `badk_code`, `badk_codeact`, `badk_sandbox`, `badk_rag`, `badk_local_llm`, `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval`, `badk_realtime`, `badk_acp`, `badk_awp`, `badk_payments`, `badk_browser`, `badk_computer_use`, `badk_vision`, `badk_enterprise`, `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench` |
| Filesystem only (`[.Fs]`) | `badk_audio` (`audio`, `flac` codec/file seams) |
| Env + FS (`[.Env, .Fs]`) | `badk_devtools` (`read_file`, `write_file`, `edit_file`, `glob_workspace`, `grep_workspace`; `shell_exec` stays behind `ShellExecutor`) |
| Storage (`[.Clock, .Env, .Fs, .Net, .Random, .Stdio]`) | `badk_storage` (`bsqlite` FTS5, `sql`, `sql.sqlite`, `sql.pg`, `pg`, `redis`, `kv`) |
| Network / HTTP (`[.Clock, .Fs, .Net, .Process, .Random, .Scheduler]`) | `badk_gemini`, `badk_anthropic`, `badk_model`, `badk_gcp`, `badk_tool_mcp`, `badk_realtime_ws` |
| Full host (`[.Clock, .Env, .Fs, .Net, .Process, .Random, .Scheduler, .Stdio]`) | `badk_telemetry`, `badk_server`, `badk_cli`, `badk` |

Tests inside pure packages (for example `badk_agent` and `badk_runner`) may declare `test_caps: [.Scheduler]` so release-mode concurrency tests can run under `provide { std.tasks.PoolTasks }` without widening library `caps: []`.

## Service and layer dependency injection

Instead of passing `Arc<dyn Llm>` or `Arc<dyn SessionService>` through nested builder structs, BAdk declares `shareable service` interfaces in `badk_core` and domain packages:

- `badk_core.LlmService` (`GeminiLlm`, `AnthropicLlm`, `ScriptedLlmService`, `MockLlmService`)
- `badk_core.ToolRegistry`
- `badk_core.SessionService` (`InMemorySessionLayer`, `SqliteMemorySessionLayer`)
- `badk_core.MemoryService` (`InMemoryMemoryLayer`, `SqliteMemoryLayer`)
- `badk_core.ArtifactService` (`InMemoryArtifactLayer`, `FileArtifactLayer`, `SqliteMemoryArtifactLayer`)
- `badk_core.AgentHooks`
- Domain seams: `badk_local_llm.LocalInferenceEngine`, `badk_code.CodeRuntime`, `badk_sandbox.SandboxBackend`, `badk_devtools.ShellExecutor`, `badk_rag.{Embedder, VectorStore}`, `badk_auth.{TokenVerifier, SecretStore}`, `badk_storage.Cipher`, `badk_artifact.{ArtifactFs, CloudArtifactBackend}`, `badk_plugin.{PluginHook, ReceiptSink}`, `badk_agent.CustomAgentService`, `badk_graph.{GraphNodeService, Checkpointer}`, `badk_managed.ManagedRunStore`, and Wave 2 perception/platform seams.

:::tip Why shareable service beats Arc<dyn Trait>
Wiring dependencies with `provide { layer } { ... }` lets the Blood compiler track capabilities and effects statically, swap production backends for deterministic test doubles with zero struct surgery, and keep pure orchestration packages strictly `caps: []`.
:::

## Generational slab `AgentArena`

Recursive agent trees (`Sequential`, `Parallel`, `Loop`, `Conditional`, `Decision`, sub-agents) avoid `Rc`, `Arc`, and pointer cycles by storing every `AgentNode` in a flat generational slab (`badk_agent.AgentArena`) indexed by a `Copy`, `Eq`, `Hash`, `Ord` 64-bit `AgentId` (`generation << 32 | index`).

- Inserting returns a live `AgentId`.
- Removing increments the slot generation so stale `AgentId` handles cannot alias a newly inserted agent.
- `AgentArena.find_by_name` resolves named transfer targets deterministically.

## Dual streaming architecture

`Runner` exposes two streaming surfaces without boxing a `Pin<Box<dyn Stream>>`:

1. **Inline callback (`Runner.run_with`):** Zero-channel hot path delivering events directly to an inline second-class closure.
2. **Bounded Vyukov channel (`Runner.run_to_channel`):** Cross-task streaming over a pre-allocated bounded `std.sync.Channel<badk_core.Event>`.

:::danger Never call Channel.with_receiver
In Blood `0.0.19`, calling `Channel.with_receiver` permanently demotes a channel onto a mutex queue (~7× slower). Always consume bounded Vyukov channels directly via their linear handles, and release `Sink`/`Channel` handles on every exit path.
:::

## Pure-Blood JSON Schema validator

In Blood `0.0.19`, `pkg/grammar` `0.1.0` exports only C11 ABI `@export fn bg_*` symbols and zero plain Blood `pub fn` exports (cross-package calls to `@export` roots are refused by `service_wiring`). To preserve `caps: []` and zero `allow_ffi`, `badk_core.validate_json_schema` implements JSON Schema validation directly in pure Blood (`type`, `properties`, `required`, `additionalProperties`, `items`, `enum`, `const`, length/item/property/numeric bounds, `allOf`/`anyOf`/`oneOf`/`not`, and local `$ref`).

## Upfront `adk-rust` 4.0 fixes

| Upstream ID | Problem in earlier `adk-rust` | How BAdk prevents it structurally |
| --- | --- | --- |
| `#401` | `turn_complete: true` combined with `FunctionCall` parts | `LlmResponse.normalized_turn_complete` clears `turn_complete` when calls are present |
| `#414` | Flattened metadata colliding with `Event` fields | Explicit `event_metadata` field and explicit `Content`/`Part` JSON codecs |
| `#419` | Implicit routing losing track of the active sub-agent | Explicit `Runner.active_agent` state and `Event.active_agent` field |
| `#527` | Dynamic skills breaking LLM prompt prefix caches | `LlmRequest.prefix_section_order` emits global → static → tools → dynamic skills → history |
| `#701` | `partial: true` events causing duplicate prints | Separate `StreamDelta` union for transient tokens vs. committed `Event` |
| `#1210` | Approval fingerprint bound to pre-callback arguments | `BeforeTool` runs strictly before policy/guardrail/confirmation; canonical fingerprint binds final args |
| `#1254` | Non-adjacent read calls reordered across write barriers | `can_overlap_auto` + `plan_batches` overlap only maximal contiguous read-only runs |
| `#1258` | History transforms dropped between turns | `LlmAgentConfig.history_transforms` re-applied before every model call |
| `#1260` | Parallel mutable `Vec<Event>` mirrors drifting apart | Single append-only `badk_core.HistoryLog` backing both `Runner` and `LlmAgent` |
