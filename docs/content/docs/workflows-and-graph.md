---
title: Workflows and graph
description: Cyclic StateGraph execution, channel reducers, conditional edges, Checkpointer seams, HITL interrupts, YAML workflows, and badk_action node configs.
group: Core & Runtime
order: 130
---

`pkg/badk_graph` (`caps: []`) implements cyclic multi-step state graphs with typed reducers, checkpointing, human-in-the-loop (HITL) interrupts, and YAML workflow loading. `pkg/badk_action` (`caps: []`) complements it with 14 deterministic action-node configuration structs and variable interpolation.

## State schema and reducers

`StateSchema` defines named state channels (`ChannelDef`) with explicit `ReducerKind` merge semantics (overwrite, append, sum, or custom reducer via `StateSchema.apply_update_with`).

## Building and validating a `StateGraph`

```blood
let g = badk_graph.StateGraph.new("triage")
g.add_node("classify", .Function { key: "classify" })
g.add_node("handle", .Function { key: "handle" })
g.add_edge("classify", "handle")
g.validate()?
```

Nodes implement `badk_graph.GraphNodeService` (returning `NodeOutput { updates, goto }` for dynamic routing), with `NoGraphNodes` as the default layer when running pure LLM/YAML nodes. Checkpoints persist behind the `Checkpointer` service seam (`NoCheckpointer` default).

## Loading YAML workflows and HITL interrupts

`badk_graph.parse_workflow_yaml` parses declarative workflow graphs via `pkg/yaml`. Here is the pattern verified against the upstream `tests/fixtures/adk-graph/tests/workflows/refund_desk.yaml` fixture:

```blood
let raw = provide { std.sys.Host } {
    std.sys.Fs.read_text("tests/fixtures/adk-graph/tests/workflows/refund_desk.yaml")?
}
let g = badk_graph.parse_workflow_yaml(raw)?
let input: Map<str, badk_core.JsonValue> = Map.new()
input.insert("input", badk_core.JsonValue.from_str("Please refund my order"))

let paused = provide { my_llm, badk_graph.NoGraphNodes, badk_graph.NoCheckpointer } {
    g.invoke("t-refund-1", move input)?
}
// paused.phase is InterruptPhase.InterruptedAtNode { node_id, message, .. }

let approval = badk_core.JsonValue.from_entries(
    ["approved"],
    [badk_core.JsonValue.from_bool(true)],
)
let done = provide { my_llm, badk_graph.NoGraphNodes, badk_graph.NoCheckpointer } {
    g.resume(paused.checkpoint, .Some(approval))?
}
```

When a resume payload violates the interrupt's JSON Schema (validated via `badk_core.validate_value_against_schema`), `StateGraph.resume` fails cleanly with `ErrorCategory.InvalidInput` rather than corrupting state.

## Deterministic action nodes (`badk_action`)

`pkg/badk_action` (`caps: []`, deps: `badk_core`, `regex`) defines `StandardProperties`, `ActionError` (with `to_adk_error()`, no catch-all `Other` variant), and 14 typed node configs unified under `ActionNodeConfig`:

`TriggerNodeConfig`, `HttpNodeConfig`, `SetNodeConfig`, `TransformNodeConfig`, `SwitchNodeConfig` (`SwitchCondition`), `LoopNodeConfig`, `MergeNodeConfig`, `WaitNodeConfig`, `CodeNodeConfig`, `DatabaseNodeConfig`, `EmailNodeConfig`, `NotificationNodeConfig`, `RssNodeConfig`, and `FileNodeConfig`.

Use `badk_action.get_nested_value(state, path)` and `badk_action.interpolate_variables(template, state)` to resolve dotted state lookups inside action node parameters.
