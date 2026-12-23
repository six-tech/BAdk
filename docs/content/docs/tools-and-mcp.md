---
title: Tools and MCP
description: FunctionTool schema validation, toolset combinators, AgentTool budgets, adjacent-run Auto concurrency batching (#1254), approval fingerprints (#1210), and MCP JSON-RPC 2.0.
group: Models & Tools
order: 210
---

`pkg/badk_tool` (`caps: []`) defines tool execution, composition, concurrency planning, and human confirmation binding. `pkg/badk_tool_mcp` (`caps: [.Clock, .Fs, .Net, .Process, .Random, .Scheduler]`) adds MCP JSON-RPC 2.0 and Server Card validation over `pkg/jsonrpc` and `http.Client`.

## `FunctionTool` with pure-Blood schema validation

`FunctionTool.read_only` and `FunctionTool.mutating` validate every incoming argument payload via `badk_core.validate_value_against_schema` before dispatching the inline closure:

```blood
let schema = badk_core.JsonValue.parse(
    "{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"integer\"}},\"required\":[\"x\"]}"
)?
let ft = badk_tool.FunctionTool.read_only("square", "squares x", move schema)
let args = badk_core.JsonValue.parse("{\"x\":4}")?
let out = ft.invoke(ctx, args) { _c, a =>
    let x = match a.inner.get_view("x") { .Some(v) => v.as_i64() ?? 0, .None => 0 }
    .Ok { value: badk_core.JsonValue.from_i64(x * x) }
}?
```

Invalid arguments return `ToolOutcome.Failed` with `ErrorCategory.InvalidInput` without running the tool body.

## Toolset combinators

- **`BasicToolset`:** Insertion-ordered registry exposing `to_declarations()` (preserving `#527` prompt prefix stability).
- **`FilteredToolset`:** Allow-list / deny-list projection.
- **`merge_toolsets(sets, reject_collisions)`:** Fails with `ErrorCategory.Conflict` when `reject_collisions` is `true` and names collide.
- **`PrefixedToolset`:** Namespaces external tool names (e.g., `gh_read_a`) and maps them back via `resolve_name`.
- **`AgentTool`:** `AgentToolConfig`, `StateMergePolicy`, `apply_state_merge`, and `AgentToolBudget.consume`.

## Adjacent-run `Auto` concurrency (`#1254`)

`badk_tool.plan_batches(strategy, calls, registry)` prevents unsafe reordering across write barriers:

- Under `.Sequential`, every call runs alone in order.
- Under `.Auto`, **only maximal contiguous runs** where every call satisfies `effect == .ReadOnly && concurrency_safe && batch_group is .None` are grouped into `.Parallel`. A single mutating or exclusive call splits the batch into a strict barrier.
- `ResourceLanes` coordinates named mutually exclusive lanes, and `execute_batch_with_halt` enforces `BatchGroup` halt-on-error semantics.

## Approval fingerprint binding (`#1210`)

`ApprovalLedger` stores `ToolConfirmationDecision` values keyed by `ToolConfirmationRequest.fingerprint()`, which binds `(agent_id, tool_origin, tool_name, canonical_args)`. `execute_with_governance` checks the ledger strictly after `BeforeTool` callbacks rewrite arguments so an approval granted for one payload can never authorize a mutated call.

## MCP client and Server Cards (`badk_tool_mcp`)

- `parse_server_card(raw_json)` and `is_valid_server_name` validate MCP Server Cards against all 7 upstream schema fixtures (valid and invalid).
- `McpClient.new(endpoint, server_name)` supports `initialize`, `list_tools`, `call_tool`, and `call_raw` over `pkg/jsonrpc` and `http.Client`.
- `mcp_toolset(server_name, defs)` converts `Vec<McpToolDef>` into a `badk_tool.BasicToolset`.
- `handle_mcp_request` serves JSON-RPC 2.0 requests (returning standard `-32700` parse and `-32601` method-not-found errors).
