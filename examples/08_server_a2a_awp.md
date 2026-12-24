# 08 — HTTP Server, A2A Agent Cards & AWP Verification

Projects an A2A AgentCard from an `LlmAgentConfig` (`badk_server.project_agent_card`), inspects A2A task states, and validates AWP 2.0 path safety and pin stores (`badk_awp`).

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_server_a2a_awp

pub fn run_server_a2a_awp_example() -> bool {
    // 1. Project an A2A AgentCard from an LlmAgentConfig
    let cfg = badk_agent.LlmAgentConfig.new("billing_bot", "gemini-2.5-flash")
    cfg.description = "Handles billing inquiries and refund status"
    let card = badk_server.project_agent_card(cfg, "https://agents.example.test", "1.0.0")
    let card_json = card.to_json()

    // 2. AWP 2.0 executable-path safety check and trust tier assignment
    let safe_llms = !badk_awp.is_executable_path("/llms.txt")
    let blocked_php = badk_awp.is_executable_path("/scripts/shell.php")
    let tier = badk_awp.TierAssignment.public()

    card_json.contains("billing_bot") && safe_llms && blocked_php && tier.tier == .Public
}
```
