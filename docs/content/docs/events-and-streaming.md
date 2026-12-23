---
title: Events and streaming
description: Separate transient StreamDelta tokens from committed Event records backed by the single-SSOT HistoryLog and bounded Vyukov Channel<Event>.
group: Core & Runtime
order: 110
---

BAdk eliminates three recurring upstream bugs in event streaming — duplicate `partial: true` output (`#701`), flattened metadata field collisions (`#414`), and drifting mutable event copies (`#1260`) — directly in `badk_core`.

## `StreamDelta` vs. committed `Event`

Transient incremental updates travel on `std.sync.Sink<badk_core.StreamDelta>`:

- `.TextDelta { text }` — incremental text chunk
- `.ThinkingDelta { text }` — incremental reasoning/thinking chunk
- `.ToolProgress { call_id, stream, chunk }` — tool output stream chunk
- `.UsageDelta { usage }` — incremental token usage update

Committed conversation turns are stored as `badk_core.Event` with explicit fields:

- `Event.active_agent: Option<str>` tracks the exact agent that produced the turn (`#419`).
- `Event.event_metadata` keeps metadata separate from core fields instead of flattening (`#414`).
- `Event.has_function_call()` inspects whether the event contains tool calls.
- `Event.to_json_value()` encodes explicitly without hidden reflection.

Meanwhile, `LlmResponse.normalized_turn_complete()` clears `turn_complete` whenever `FunctionCall` parts are present (`#401`).

## Single-SSOT `HistoryLog` (`#1260`)

Both `Runner` and `LlmAgent` operate on one append-only `badk_core.HistoryLog` rather than cloning shadow mutable `Vec<Event>` lists:

```blood
let log = badk_core.HistoryLog.new()
log.append(move ev)
let total = log.len()
let current = log.active_agent()
let branch_ix = log.indices_for_branch("worker-a")
let agent_ix = log.indices_for_agent("specialist")
```

Use `badk_core.other_agent_context(author, content)` when passing another agent's transcript to a model so it is quoted between `<<<BEGIN_QUOTED_AGENT_CONTENT>>>` and `<<<END_QUOTED_AGENT_CONTENT>>>` as untrusted data rather than instructions.

## Dual streaming paths

`Runner` avoids boxing `Pin<Box<dyn Stream>>`:

1. **`Runner.run_with` (inline callback):** Fastest path. Passes each committed `Event` directly to your inline closure during turn completion.
2. **`Runner.run_to_channel` (bounded Vyukov channel):** Allocates `std.sync.Channel<badk_core.Event>` sized to `RunConfig.event_channel_cap` (default `64`), captures `Result<RunOutcome, badk_core.AdkError>` across the run, calls `std.sync.Sink.release(move sink)`, drains via `ch.try_recv()`, calls `std.sync.Channel.release(move ch)`, and then propagates any error.

:::danger Linear handle cleanup and `Channel.with_receiver`
- **Never** call `Channel.with_receiver` (permanent ~7× mutex-queue demotion in Blood `0.0.19`).
- Always release `Sink<T>` and `Channel<T>` handles on both `.Ok` and `.Err` paths — wrap fallible streaming calls in `let res: Result<T, E> = try { ... }` before releasing handles and re-failing.
:::

## Compaction safety helpers

`badk_core.balanced_cut` and `badk_core.held_call_limit` guarantee history compaction never splits a `Part.FunctionCall` from its matching `Part.FunctionResponse` or evicts an unresolved held confirmation call. See [Runner and compaction](./runner-and-compaction.md).
