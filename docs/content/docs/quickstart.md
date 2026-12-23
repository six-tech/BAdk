---
title: Quickstart
description: Add BAdk to a Blood 0.0.19 package, wire AgentArena and Runner with ScriptedLlm, and run your first multi-agent turn.
group: Start
order: 20
---

Every BAdk package is versioned `0.1.0` in the `six-tech/BAdk` workspace. You can depend on the full umbrella package (`pkg/badk`) or pull only the capability-isolated packages your application needs.

## Add dependencies

Install the umbrella facade with the Blood CLI:

```sh
blood pkg add github:six-tech/BAdk@v0.1.0 --path pkg/badk
```

Or add minimal pure packages directly in `package.blood` (keeping your app free of network/filesystem capabilities until you opt in to a provider or storage companion):

```blood
Dep {
    name: "badk_core"
    source: .Git { url: "https://github.com/six-tech/BAdk", tag: "v0.1.0", path: "pkg/badk_core" }
}
Dep {
    name: "badk_agent"
    source: .Git { url: "https://github.com/six-tech/BAdk", tag: "v0.1.0", path: "pkg/badk_agent" }
}
Dep {
    name: "badk_runner"
    source: .Git { url: "https://github.com/six-tech/BAdk", tag: "v0.1.0", path: "pkg/badk_runner" }
}
Dep {
    name: "badk_session"
    source: .Git { url: "https://github.com/six-tech/BAdk", tag: "v0.1.0", path: "pkg/badk_session" }
}
Dep {
    name: "badk_model"
    source: .Git { url: "https://github.com/six-tech/BAdk", tag: "v0.1.0", path: "pkg/badk_model" }
    caps: [.Clock, .Fs, .Net, .Process, .Random, .Scheduler]
}
```

## Build an agent and run a turn

Create a generational slab `AgentArena`, insert an `LlmAgentConfig`, build an `AdkIdentity`, and invoke `Runner.ask` or `Runner.run_with` inside a `provide { ... }` block supplying the service seams:

```blood
let arena = badk_agent.AgentArena.new()
let config = badk_agent.LlmAgentConfig.new("assistant", "gemini-2.5-flash")
config.instruction = .Some("Answer concisely using Blood idioms.")
let _id = arena.insert(.Llm { config })

let identity = badk_core.AdkIdentity.from_parts("quickstart", "alice", "s-1")?
let runner = badk_runner.Runner.new(
    move identity,
    move arena,
    "assistant",
    badk_runner.RunConfig.default(),
)

let llm = badk_model.ScriptedLlm.new("demo", [
    badk_model.ScriptedResponse.text("Blood wires dependencies with provide and layer."),
])

let reply = provide {
    badk_model.ScriptedLlmService(llm)
    badk_session.InMemorySessionLayer
    badk_agent.NoCustomAgents
    my_tools
    std.tasks.PoolTasks
} {
    runner.ask("How does BAdk inject dependencies?", 1000)?
}
```

To run against a live Gemini or Anthropic endpoint instead of `ScriptedLlm`, swap `badk_model.ScriptedLlmService(llm)` for `badk_gemini.GeminiLlm(client)` or `badk_anthropic.AnthropicLlm(client)`. See [Models](./models.md).

## Stream events inline

Prefer `Runner.run_with` for lowest latency — each committed `badk_core.Event` is delivered straight to an inline closure with zero channel overhead:

```blood
let outcome = provide {
    badk_model.ScriptedLlmService(llm)
    badk_session.InMemorySessionLayer
    badk_agent.NoCustomAgents
    my_tools
    std.tasks.PoolTasks
} {
    runner.run_with(
        badk_core.Content.with_text(.User, "Summarize status."),
        2000,
        false,
    ) { ev =>
        if ev.active_agent is .Some(name) {
            let _ = name
        }
    }?
}
```

For cross-task streaming over a bounded Vyukov queue, use `Runner.run_to_channel`. See [Events and streaming](./events-and-streaming.md).

## Verify your workspace

```sh
blood pkg fetch
blood check
blood lint --json
blood test --all-reaching
blood test --release --all-reaching
```

:::tip Isolated worker databases
When running parallel checks or tests, pass `--db .blood/worker-<name>` to `blood check`, `lint`, and `test` (never to `blood pkg`). Delete `.blood/worker-*` before running default-store verification.
:::
