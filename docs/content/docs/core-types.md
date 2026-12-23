---
title: Core types
description: Frozen badk_core value types, JsonValue, identities, state scopes, AdkError, multimodal Content/Part, ToolDeclarations, ToolOutcome, schema validation, and shareable service seams.
group: Core & Runtime
order: 100
---

`pkg/badk_core` is the zero-dependency, `caps: []` ontology shared by every other package in BAdk.

## `JsonValue` and canonical serialization

Blood `0.0.19`'s `std.json.Value` does not implement `std.Json` or `std.Show`. `badk_core.JsonValue` wraps it as a newtype with `impl std.Json`, `impl std.Show`, and `@derive(Eq)`, plus deterministic canonical serialization for tool-call fingerprinting.

```blood
let empty = badk_core.JsonValue.empty_object()
let num = badk_core.JsonValue.from_i64(42)
let flag = badk_core.JsonValue.from_bool(true)
let raw = badk_core.JsonValue.from_raw(.Null)
```

Use `badk_core.write_canonical_json` and `badk_core.tool_call_fingerprint` whenever comparing or signing tool arguments across key orderings.

## Pure-Blood JSON Schema validation

`badk_core.validate_json_schema(schema_json, value_json)` and `badk_core.validate_value_against_schema(schema, value)` validate tool arguments and structured model outputs without FFI:

- Supports `type`, `properties`, `required`, `additionalProperties`, `items`, `enum`, `const`, `minLength`/`maxLength`, `minItems`/`maxItems`, `minProperties`/`maxProperties`, `minimum`/`maximum`/`exclusiveMinimum`/`exclusiveMaximum`, `allOf`/`anyOf`/`oneOf`/`not`, and local `$ref`.
- Includes helpers `empty_object_schema`, `normalize_tool_name`, `normalize_schema_generic`, `strip_schema_keyword`, and `strip_conditional_keywords`.

:::note Why not `pkg/grammar`?
In Blood `0.0.19`, `pkg/grammar` `0.1.0` exports only `@export fn bg_*` C11 ABI roots and zero plain Blood `pub fn`s, and cross-package calls to `@export` roots are refused (`service_wiring`). Keeping the validator in pure Blood preserves `caps: []` and zero `allow_ffi` in `badk_core`.
:::

## Typed identities

`AppName`, `UserId`, `SessionId`, and `InvocationId` are distinct validated newtypes (`1..=512` bytes, no `\0`) preventing accidental argument swaps between user, session, and app identifiers:

```blood
let id = badk_core.AdkIdentity {
    app_name: badk_core.AppName.from_str("support")?
    user_id: badk_core.UserId.from_str("user-42")?
    session_id: badk_core.SessionId.from_str("sess-1")?
}
let ok = badk_core.is_valid_id_view(id.user_id.as_str_view())
```

Invalid values fail with `badk_core.IdentityError { kind: .Empty | .TooLong | .ContainsNull, label, max_len }`.

## State scopes and keys

`StateScope` partitions session state into four closed scopes:

| Prefix | Variant | Persistent | Purpose |
| --- | --- | --- | --- |
| `app:` | `.App` | Yes | Shared across all users and sessions of an app |
| `user:` | `.User` | Yes | Shared across a user's sessions |
| *(none)* | `.Session` | Yes | Scoped to a single session |
| `temp:` | `.Temp` | No | Turn-local scratchpad; never persisted |

`validate_state_key` enforces `MAX_STATE_KEY_LEN = 256` bytes and rejects empty keys, `/`, `\`, `..`, and `\0`.

## Structured errors and retry hints

`AdkError` carries an `ErrorComponent`, `ErrorCategory`, `code`, `message`, optional `RetryHint`, and `ErrorDetails` (upstream status, request ID, provider, and metadata such as `USAGE_METADATA_KEY`). Standard constructors include `AdkError.agent`, `AdkError.model`, `AdkError.tool`, `AdkError.session`, `AdkError.artifact`, `AdkError.memory`, `AdkError.graph`, `AdkError.policy_stop`, and `AdkError.invalid_input`.

Key constants: `POLICY_STOP_CODE` (`"model.policy_stop"`), `USAGE_METADATA_KEY` (`"usage_metadata"`), `TOOL_PERMISSION_DENIED_CODE` (`"tool.permission_denied"`), and `CALLBACK_PANICKED_CODE` (`"callback.panicked"`).

## Multimodal `Content` and `Part`

`Content` holds a closed `Role` (`.User`, `.Model`, `.Tool`, `.System`) and `parts: Vec<Part>` with explicit `to_json_value` / `from_json_value` codecs (`MAX_INLINE_DATA_SIZE = 10485760` bytes, 10 MiB).

```blood
let msg = badk_core.Content.with_text(.User, "Explain ToolEffect.")
let encoded = msg.to_json_value()
let round_tripped = badk_core.Content.from_json_value(encoded)?
```

`Part` covers 9 variants: text, thinking, inline binary data, file URI data, embedded resource, function call, function response, server tool call, and server tool response.

## `ToolDeclarations`, `ToolEffect`, and `ToolOutcome`

- `ToolDeclarations` preserves insertion order so LLM prompt prefix caches remain stable across turns.
- `ToolEffect` is a closed 3-variant enum: `.ReadOnly`, `.Idempotent`, `.NonIdempotent`. `EffectClass` provides finer-grained gravity/strictness ordering for policy checks.
- `ToolOutcome` forces callers to handle uncertain side effects explicitly:
  - `.Ok { value }`
  - `.Failed { error }`
  - `.OutcomeUnknown { call_id, reason }` (never retried automatically)
  - `.Held { request: ToolConfirmationRequest }`
- `can_overlap_auto(effect, safety, batch)` gates `#1254` read-only concurrency.

## `InstructionTemplate`

`InstructionTemplate` and `render_instruction_template` interpolate state keys safely into agent instructions with explicit missing-key handling.

## Core `shareable service` seams

| Service | Operations |
| --- | --- |
| `LlmService` | `model_name`, `generate`, `generate_stream` |
| `ToolRegistry` | `list_descriptors`, `execute_tool` |
| `SessionService` | `create`, `get`, `list`, `delete`, `append_event` |
| `MemoryService` | `add_entries`, `search` |
| `ArtifactService` | `save`, `load`, `list`, `delete` |
| `AgentHooks` | `before_agent`, `after_agent`, `before_model`, `after_model`, `before_tool`, `after_tool` |

`BeforeModelDecision` (`.Continue { req }` / `.Skip { resp }`) and `BeforeToolDecision` (`.Continue { args }` / `.Skip { outcome }`) let plugins and callbacks short-circuit or rewrite payloads deterministically.
