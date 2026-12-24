# 09 — ACP External Agents & Agentic Payments

Covers Agent Client Protocol (ACP) shell command parsing, base64 content framing, and `badk_payments` ACP discovery transport/service metadata.

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_acp_payments

pub fn run_acp_and_payments_example() -> bool fails { badk_acp.AcpError } {
    // 1. Parse an external ACP agent command and round-trip bounded base64
    let argv = badk_acp.parse_shell_command("claude-code --acp --cwd /workspace")?
    let cfg = badk_acp.AcpAgentConfig.new("claude-code --acp").with_working_dir("/workspace")
    let b64 = badk_acp.encode_base64_standard([72, 101, 108, 108, 111])
    let raw = badk_acp.decode_base64_bounded(b64)?

    // 2. Agentic commerce discovery transport and service enums
    let transport = badk_payments.AcpDiscoveryTransport.from_str("rest")
    let svc = badk_payments.AcpDiscoveryService.from_str("checkout")

    argv.len() == 4 && cfg.working_dir == "/workspace" && raw.len() == 5 && transport.is_some() && svc.is_some()
}
```
