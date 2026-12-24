# 02 — Tools, Approvals, Auto-Batching & MCP

Shows governed tool execution (`before_tool` rewriting before approval fingerprint checks, regression `#1210`), safe read-only auto-batching (`plan_batches(.Auto)`, regression `#1254`), and MCP toolset + OAuth2 token lifecycle helpers from `badk_tool_mcp`.

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_tools_mcp

pub fn run_tools_and_mcp_example() -> bool fails { badk_core.AdkError } {
    // 1. Auto-batch adjacent safe reads without crossing a mutating write
    let ts = badk.basic_toolset()
    ts.register(badk_core.ToolDescriptor {
        name: "fetch_price", description: "Read price", parameters_schema: badk_core.empty_object_schema(),
        effect: .ReadOnly, effect_class: .Read, concurrency_safe: true, batch_group: .None, origin: .None
    })
    ts.register(badk_core.ToolDescriptor {
        name: "place_order", description: "Mutate order", parameters_schema: badk_core.empty_object_schema(),
        effect: .NonIdempotent, effect_class: .WriteLocal, concurrency_safe: false, batch_group: .None, origin: .None
    })
    let calls: Vec<badk_tool.ToolCallRequest> = [
        badk_tool.ToolCallRequest { call_id: "c1", tool_name: "fetch_price", args: badk_core.empty_object_schema() }
        badk_tool.ToolCallRequest { call_id: "c2", tool_name: "fetch_price", args: badk_core.empty_object_schema() }
        badk_tool.ToolCallRequest { call_id: "c3", tool_name: "place_order", args: badk_core.empty_object_schema() }
    ]
    let batches = badk_tool.plan_batches(.Auto, calls, ts)

    // 2. Configure MCP OAuth2 metadata and cached token expiry
    let oauth = badk_tool_mcp.OAuth2Config.new("client-1", "https://auth.example.test/token")
        .with_secret("secret-demo")
    let tok = badk_tool_mcp.CachedToken.from_expires_in("tok-abc", .Some(3600), .None, 1000)
    batches.len() == 2 && !tok.is_expired(2000) && oauth.client_id == "client-1"
}
```
