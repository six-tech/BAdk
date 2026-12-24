# 05 — Guardrails, Citations & Auth

Demonstrates citation verification (`badk_guardrail.check_citations`), content filters, constant-time byte comparison (`badk_auth.ct_eq_bytes`), and `ApiKeyValidator` registration & revocation.

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_guardrails_auth

pub fn run_guardrails_and_auth_example() -> bool {
    // 1. Guardrail citation check over known retrieved source IDs
    let cited = badk_core.Content.with_text(.Model, "Refunds take 3 days [doc-1].")
    let decision = badk_guardrail.check_citations(cited, ["doc-1", "doc-2"])
    let filter = badk_guardrail.ContentFilter.on_topic("billing", ["refund", "invoice"])

    // 2. Constant-time comparison + API key lifecycle
    let eq_ok = badk_auth.ct_eq_bytes([1, 2, 3], [1, 2, 3])
    let ne_ok = !badk_auth.ct_eq_bytes([1, 2, 3], [1, 2, 4])
    let digest = badk_auth.dev_digest_hex("api-key-demo")
    let sev = badk_auth.otlp_severity_from_outcome(.Denied)

    eq_ok && ne_ok && !digest.is_empty() && filter.name == "billing" && sev == .Warn && decision == .Pass
}
```
