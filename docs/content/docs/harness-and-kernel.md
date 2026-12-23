---
title: Harness and kernel
description: Coding-agent HarnessMode posture, standing approvals, instruction stacks, and the kernel ProcessTable, WakeSet, EventBus, and ControlCommand supervisor.
group: Platform & Operations
order: 500
---

Both `pkg/badk_harness` and `pkg/badk_kernel` declare `caps: []`, keeping coding-agent governance and process supervision purely deterministic and independently testable.

## Coding-agent harness (`badk_harness`)

### Permission posture (`HarnessMode` & `ModeStore`)

`HarnessMode` defines four ordered autonomy modes (`ReadOnly`, `Plan`, `Ask`, `Auto`), tracked per session inside `ModeStore` under `MODE_STATE_KEY` (`"harness:mode"`):

- `HarnessMode.is_stricter_than(a, b)` compares posture ranks.
- `ModeStore.set(id, mode, set_by, timestamp_ms)` records provenance via `ModeSource` (`.Default`, `.Operator`, `.Policy`, `.Escalation`).
- `ModeStore.effective_mode(id)` and `ModeStore.mirror_json(id)` expose the current mode and wire projection.

### Standing approvals, todos, hooks, and effort

- **`StandingApprovals`:** Stores `StandingRule` entries scoped by `ApprovalScope` (`.Once`, `.Session`, `.Workspace`); `match_and_consume` consumes single-use approvals atomically.
- **`evaluate_tool_permission`:** Combines `HarnessMode`, `ToolDescriptor`, canonical args, and `StandingApprovals` into a `ToolPermissionVerdict`.
- **`HarnessInstructionStack`:** Layers `InstructionLayer` values ordered by `InstructionTier` (`.System`, `.Workspace`, `.Session`, `.DynamicSkill`) and applies them onto `badk_core.LlmRequest`.
- **`HarnessConfig.parse_toml`:** Parses `harness.toml` configuration using a pure-Blood TOML subset parser.
- **`TodoList`:** Tracks `TodoItem` status transitions (`.Pending`, `.InProgress`, `.Completed`, `.Blocked`).
- **`HookRegistry`:** Matches `LifecycleHookEntry` rules across `HookPhase` (`.SessionStart`, `.BeforeTool`, `.AfterTool`, `.ModeChanged`, `.SessionEnd`).
- **`EffortPolicy.for_mode`:** Maps autonomy modes onto `badk_core.Effort` levels.

## Process supervisor kernel (`badk_kernel`)

`pkg/badk_kernel` models long-lived agent processes, wakes, and partitioned queues without OS threads or timers:

- **`PartitionId` & `QueueClass`:** Partitions work across `.Interactive`, `.Foreground`, and `.Background` queues.
- **`ProcessTable`:** Manages `KernelProcess` records (`ProcessKind`: `.Goal`, `.Turn`, `.Workflow`, `.Cron`, `.Subagent`) through checked `ProcessState` transitions (`Queued`, `Running`, `Waiting`, `Completed`, `Failed`, `Cancelled`):
  - `spawn`, `transition`, `claim_next(partition, worker_id, lease_ttl_ms, now_ms)`, `reap_expired_leases`, `ps`, `kill`, `suspend`, `resume`.
- **`WakeSet`:** Registers `WakeTrigger` entries (`.Timer { fire_at_ms }`, `.Signal { name }`, `.Event { topic }`, `.Manual`) polled via `poll_timers(now_ms)` and `fire_signal(name)`.
- **`EventBus`:** Bounded event stream recording `KernelEventKind` (`.Process`, `.Wake`, `.Hold`, `.RuleHit`, `.Spend`, `.Governance`, `.Health`), cursor reads (`events_after`), and drop accounting (`dropped_counts()`).
- **`handle_control_command`:** Dispatches `ControlCommand` into `ControlResponse` against `ProcessTable` and `EventBus`.
