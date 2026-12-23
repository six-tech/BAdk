---
title: Runner and compaction
description: Runner lifecycle, explicit active_agent routing (#419), ask/ask_typed, SteeringInbox, OutcomeUnknown cancellation audits, balanced-cut compaction, and durable managed runs.
group: Core & Runtime
order: 140
---

`pkg/badk_runner` (`caps: []`) coordinates `AgentArena`, `HistoryLog`, `SessionService`, `ToolRegistry`, `SteeringInbox`, and multi-hop transfers. `pkg/badk_managed` (`caps: []`) layers durable worker leases and client holds on top.

## `Runner` ergonomics

`Runner.new(move identity, move arena, root_agent_name, config)` initializes a single append-only `HistoryLog` and sets `active_agent` explicitly (`#419`).

- `runner.active_agent_view()` / `runner.set_active_agent(name)` inspect or override sticky routing.
- `runner.run_with(move input, timestamp_ms, cancelled) { ev => ... }` streams committed events inline.
- `runner.run_to_channel(move input, timestamp_ms, cancelled)` pushes events into a bounded Vyukov `Channel<Event>`.
- `runner.ask(user_text, timestamp_ms)` sends a user text turn and returns `final_text`.
- `runner.ask_typed<T: std.Json>(user_text, timestamp_ms)` decodes a structured JSON response directly into `T`.

Transfers loop up to `RunConfig.max_transfer_depth` (default `8`), verifying that each transfer target exists in `AgentArena` before switching `active_agent`.

## Mid-run steering (`SteeringInbox`)

Push guidance messages into `runner.steering` with `SteeringInbox.push`. On the next turn, `Runner.run_with` pops the oldest queued steering message before falling back to the incoming `input` content.

## Cancellation and `OutcomeUnknown` auditing

When a turn is cancelled mid-flight, any `Part.FunctionCall` lacking a matching `Part.FunctionResponse` must never vanish silently. Call `badk_runner.audit_unpaired_calls(mut history, spec, timestamp_ms)` with a `CancelAuditSpec { invocation_id, branch, author, reason }`:

- Appends an explicit `Tool` event containing `{"status": "outcome_unknown", "call_id": ..., "reason": ...}` responses for every unpaired call.
- Marks `ev.event_metadata` with `("audit", "outcome_unknown")` so retry engines never blindly re-run non-idempotent side effects.

## Balanced-cut compaction

`runner.compact_history(preserve_recent)` keeps event `0` (the session anchor) plus at least the last `preserve_recent` events, widening the retained window via `badk_core.balanced_cut` and `badk_core.held_call_limit` so:

- No `Part.FunctionCall` is split from its matching `Part.FunctionResponse`.
- No pending held confirmation call is evicted before resolution.

## Durable managed runtime (`badk_managed`)

`pkg/badk_managed` (`caps: []`) models long-running background executions behind `ManagedRunStore`:

- Lifecycle states (`ManagedRunStatus`) with `enqueue`, `claim` (lease/steal with expiry), `park_waiting` (holding `Vec<PendingAction>`), `submit_answer` (`ClientAnswer`), `sweep_expired`, `record_sequence` (monotonic replay checks), and `complete`.
- `custom_result_key(action_id)` namespaces client-supplied answers distinctly from model tool results.
- `DurableConfig.queue_for(session_id)` derives deterministic per-session work queue names.
