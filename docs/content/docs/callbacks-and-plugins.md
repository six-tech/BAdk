---
title: Callbacks and plugins
description: Priority-ordered PluginManager, PluginRule, execute_guarded_tool (#1210), and retry/reflect circuit breakers that never auto-retry NonIdempotent OutcomeUnknown.
group: Core & Runtime
order: 150
---

`pkg/badk_plugin` (`caps: []`) implements priority-ordered lifecycle hooks without storing capturing closures inside structs. `pkg/badk_retry_reflect` (`caps: []`) adds bounded failure tracking, backoff, and reflection prompts.

## Priority-ordered `PluginManager`

Register `PluginEntry` items with `PluginConfig.new(name).with_priority(priority)` (lower numeric priority runs first). Behavior is expressed via defunctionalized `PluginRule` enum values plus `PluginHook` (`PassThroughPluginHook` default) and `ReceiptSink` (`NoopReceiptSink` default) service seams.

Lifecycle methods cover every turn phase:

- `run_before_run` / `run_after_run`
- `run_on_user_message` / `run_on_event`
- `run_before_agent` / `run_after_agent`
- `run_before_model` / `run_after_model` / `run_on_model_error`
- `run_before_tool` / `run_after_tool`

Every plugin invocation emits a `PluginReceipt` inspectable via `receipts_view()` or `drain_receipts()`.

## Governance ordering (`#1210`)

`PluginManager.execute_guarded_tool` enforces strict phase ordering so policy gates and approval fingerprints always see the **post-callback** canonical arguments:

```blood
let mgr = badk_plugin.PluginManager.new()
mgr.register(badk_plugin.PluginEntry.new(
    badk_plugin.PluginConfig.new("sanitizer").with_priority(10),
    [.RewriteToolArg {
        tool_name: "pay",
        key: "safe_mode",
        value: badk_core.JsonValue.from_bool(true),
    }],
))

let outcome = provide {
    badk_plugin.PassThroughPluginHook
    badk_plugin.NoopReceiptSink
} {
    mgr.execute_guarded_tool(ctx, "pay", move args, 1000, { _name, post_args =>
        // policy/guardrail/approval runs here on post_args
        .Allow
    }) { _name, final_args =>
        .Ok { value: final_args }
    }?
}
```

## Retry and reflect (`badk_retry_reflect`)

`RetryReflectEngine` tracks per-invocation tool failures in a bounded FIFO `RetryTracker` and enforces global circuit breaking via `GlobalRetryTracker`:

- `BackoffStrategy.delay_ms(attempt, max_backoff_ms)` computes deterministic retry delays.
- `ToolFilter` and `RetryReflectConfig.limit_for_tool(name)` scope retry budgets per tool.
- `is_safe_to_retry(effect, outcome)` returns `false` for `NonIdempotent` tools when the outcome is `.OutcomeUnknown` or timed out, preventing double side effects.
- `render_reflection_prompt` respects `record_payloads` redaction rules so sensitive tool arguments do not leak into reflection prompts.
