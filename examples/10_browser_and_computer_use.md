# 10 — Browser Automation & Governed Computer Use

Demonstrates `badk_browser` tool catalog inspection (`BrowserUseMember`, `SessionConfig`) and `badk_computer_use` coordinate screen mapping + scope authorization.

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_browser_computer_use

pub fn run_browser_and_computer_use_example() -> bool {
    // 1. Inspect browser automation members and default session config
    let members = badk_browser.BrowserUseMember.all()
    let sess_cfg = badk_browser.SessionConfig.default()

    // 2. Identity screen coordinate mapping & scope authorizer
    let mapping = badk_computer_use.ScreenMapping.identity(1920, 1080)
    let pt = badk_core.ScreenPoint { x: 640, y: 360 }
    let mapped = mapping.to_screen(pt)
    let authz = badk_computer_use.ScopeAuthorizer.new(["computer:click", "computer:screenshot"])

    !members.is_empty() && sess_cfg.headless && mapped == pt && authz.verified_tenant_id().is_none()
}
```
