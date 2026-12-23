---
title: Agents
description: Compose LlmAgent, Sequential, Parallel, Loop, Conditional, Decision, Custom, and Ambient topologies in a generational slab AgentArena.
group: Core & Runtime
order: 120
---

`pkg/badk_agent` (`caps: []`) models every agent topology as a closed `AgentNode` union stored inside a generational slab `AgentArena`.

## Generational slab `AgentArena`

`AgentId` is a packed `@derive(Copy, Eq, Hash, Ord)` 64-bit handle (`generation << 32 | index`). Because parent nodes reference child `AgentId` values instead of `Rc`/`Arc` pointers, trees and teams have zero reference cycles and zero `unsafe`:

```blood
let arena = badk_agent.AgentArena.new()
let router_cfg = badk_agent.LlmAgentConfig.new("router", "gemini-2.5-flash")
router_cfg.instruction = .Some("Delegate billing questions to billing_agent.")

let billing_cfg = badk_agent.LlmAgentConfig.new("billing_agent", "gemini-2.5-flash")
let billing_id = arena.insert(.Llm { config: billing_cfg })
router_cfg.sub_agents.push(billing_id)
let router_id = arena.insert(.Llm { config: router_cfg })
```

Removing an agent via `arena.remove(id)` bumps the slot generation so stale `AgentId` handles fail `arena.is_live(id)`.

## Supported `AgentNode` variants

| Variant | Behavior |
| --- | --- |
| `.Llm { config }` | ReAct loop with `output_key`, `output_schema`, `history_transforms`, dynamic skills, retry config, and transfer governance |
| `.Sequential { name, description, children }` | Runs child `AgentId`s in order against the shared `HistoryLog` |
| `.Parallel { name, description, children }` | Fans out children concurrently using bare `scope { ... }` + `std.tasks.par_map` on `std.tasks.Tasks` (`PoolTasks` in `--release`) |
| `.Loop { name, description, body, max_iterations, stop_on_escalate }` | Repeats `body` until `escalate` or `max_iterations` |
| `.Conditional { name, description, rules, default_target }` | Matches `ConditionalRule` against session state values |
| `.Decision { name, description, model, instruction, branches, default_target }` | Routes to a `DecisionBranch` by classification label |
| `.Custom { name, description, service_key }` | Delegates to `badk_agent.CustomAgentService` (default layer `NoCustomAgents`) |
| `.Ambient { name, description, trigger, target, watermark }` | Trigger metadata (`.Cron`, `.Webhook`, `.FileWatch`, `.Event`) targeting an agent with watermark tracking |

## Retained history transforms (`#1258`)

Configure `LlmAgentConfig.history_transforms` to apply transforms deterministically before **every** model call (not just once at startup):

- `.DropThinking` — strips `.Thinking` parts from prior turns
- `.StripServerTools` — removes `.ServerToolCall` and `.ServerToolResponse` parts
- `.QuoteOtherAgents` — wraps peer-agent messages with `badk_core.other_agent_context`
- `.KeepRecentBalanced { keep_last }` — retains a balanced tail preserving tool call/response pairs

## Prompt prefix order (`#527`) and transfer governance

`badk_agent.build_llm_request` orders prompt sections as global instruction → static agent instruction → insertion-ordered `ToolDeclarations` → dynamic skills → conversation history so provider prefix caches stay warm.

Transfer rules (`disallow_transfer_to_parent`, `disallow_transfer_to_peers`, and `sub_agents`) prevent unintended delegation hops, while `Runner.active_agent` (`#419`) routes subsequent turns straight to the active sub-agent.

## Multi-agent team specs

`badk_agent.TeamSpec.validate(spec, arena)` validates `TeamMemberSpec`, `TeamRelationship` (`RelationshipKind`), and `TeamPolicy` entries against live `AgentArena` handles before execution.
