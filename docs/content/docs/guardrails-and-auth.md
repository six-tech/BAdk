---
title: Guardrails and auth
description: Regex PII redaction with Luhn checks, Model Armor parsing, schema validation, deny-precedence RBAC, constant-time API keys, AuditLog, and dev-only pkg/jwt caveats.
group: Core & Runtime
order: 160
---

Both `pkg/badk_guardrail` and `pkg/badk_auth` declare `caps: []` and keep external identity and secret storage behind `shareable service` seams.

## Content and tool guardrails (`badk_guardrail`)

- **`PiiRedactor`:** Regex-backed detection and redaction (`PiiType`) with `passes_luhn_digits` credit-card verification so random digit strings do not trigger false positives.
- **`ContentFilter`:** Named allow/deny content checks returning `GuardrailDecision`.
- **Schema gates:** `validate_content_schema` and `validate_tool_args_schema` reuse pure-Blood `badk_core.validate_json_schema`.
- **Citation check:** `check_citations(content, known_ids)` flags fabricated source citations.
- **Model Armor parser:** `parse_model_armor_response(json_text)` parses prompt-injection and SDP de-identification responses into `SanitizationResult` (`FilterMatchState`, `InvocationResult`), verified against all 3 upstream Model Armor fixtures.

## RBAC, API keys, and audit logs (`badk_auth`)

- **`AccessControl`:** Deny-precedence role-based access control evaluated across roles and scopes (`is_allowed`).
- **Constant-time comparison:** `ct_eq_bytes(a, b)` compares secret byte slices without early-exit branches.
- **OIDC/SSO seams:** `SsoProviderKind`, `Principal`, `OidcConfig`, `TokenVerifier`, and `SecretStore` isolate real identity providers and KMS/vault backends.
- **Hash-chained `AuditLog`:** `AuditLog.append` and `AuditLog.verify_chain` link audit entries sequentially for tamper detection during development and testing.

:::warning Pre-alpha Blood `0.0.19` cryptography caveat
`badk_auth` includes `dev_sign_hs256_jwt`, `dev_verify_hs256_jwt` (over `pkg/jwt`), and `dev_digest_hex` explicitly prefixed `dev_*` for local development and testing only. Blood `0.0.19`'s `pkg/jwt`, `pkg/tls`, `pkg/http/tls`, and `std.crypto` are pre-alpha and **unaudited** — replace them with an audited backend behind `TokenVerifier`, `SecretStore`, and `Cipher` before handling production secrets. See [Security and capabilities](./security-and-capabilities.md).
:::
