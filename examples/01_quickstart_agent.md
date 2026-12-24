# 01 — Quickstart Agent & Multi-Agent Workflows

Demonstrates provider detection from environment variables, single-turn `badk.run_once`, and deterministic `Sequential`, `Parallel`, and `Loop` agent orchestration via `AgentArena` and `Runner`.

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_quickstart

pub fn run_quickstart_pipeline() -> str fails { badk_core.AdkError } {
    // 1. Detect provider precedence (Vertex > Anthropic > OpenAI > Gemini Studio)
    let env: Map<str, str> = Map.new()
    env.insert("GOOGLE_API_KEY", "demo-key")
    let selected = badk.detect_provider_from_env_map(env)?
    assert selected.kind == .GeminiStudio

    // 2. Drive a single-turn assistant with a deterministic ScriptedLlm
    let llm = badk_model.ScriptedLlm.new("scripted", [
        badk_model.ScriptedResponse.text("4")
        badk_model.ScriptedResponse.text("draft complete")
        badk_model.ScriptedResponse.text("review approved")
    ])
    defer badk_model.ScriptedLlm.close(move llm)

    provide { badk_model.ScriptedLlmService(llm) } {
        let quick = badk.run_once("Answer concisely.", "What is 2 + 2?", "scripted")?
        assert quick == "4"

        // 3. Build a 2-step Sequential agent pipeline
        let arena = badk.sequential_llm_arena("content_pipe", "scripted", [
            ("writer", "Draft a short summary.")
            ("reviewer", "Approve the draft.")
        ])
        let id = badk_core.AdkIdentity.from_parts("quickstart", "alice", "s1")?
        let runner = badk.runner_with_defaults(id.clone(), move arena, "content_pipe")
        provide { badk_agent.NoCustomAgents, badk_session.InMemorySessionLayer, std.tasks.PoolTasks } {
            let _ = badk_core.SessionService.create(id, Map.new())?
            let out = runner.run_with(badk_core.Content.with_text(.User, "Write release notes"), 10, false) { _ev => () }?
            out.final_text
        }
    }
}
```
