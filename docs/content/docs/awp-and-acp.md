---
title: AWP and ACP
description: Zero-dependency AWP 1.x/2.0 wire types, signed capability manifests, held calls, site config, and Agent Client Protocol (ACP) JSON-RPC 2.0 server integration.
group: Protocols & Perception
order: 420
---

BAdk splits the Agent Web Protocol across `pkg/badk_awp_types` (zero ADK dependencies, `caps: []`) and `pkg/badk_awp` (`caps: []`), and implements the Agent Client Protocol in `pkg/badk_acp` (`caps: []`).

## AWP 1.x and 2.0 wire types (`badk_awp_types`)

- **AWP 1.x (`v1.blood`):** `AwpVersion`, `TrustLevel`, `RequesterType`, `AwpError` (with `status_code` and `error_code`), `PaymentIntentState`, `AwpMessageType`, `AwpRequest`, and `AwpResponse`.
- **AWP 2.0 (`v2.blood`, `documents.blood`):** `Profile`, `TrustTier`, `CapabilityEffect` (`.ReadOnly`, `.Idempotent`, `.NonIdempotent`), `ApprovalHint` (`.Never`, `.Always`, `.AboveAmount`), `HeldCallState`, `SiteState`, `AutonomyLevel`, `LegalBasis`, `Digest`, `is_valid_capability_name`, `ReleaseKind`, `ReleaseManifestSummary`, `validate_release_manifest`, `parse_capability_manifest`, and `parse_held_call`.

## AWP protocol layer (`badk_awp`)

- **Signing seams:** `Signer` and `Verifier` (`SignatureProof`) isolate asymmetric or KMS signature verification.
- **Site configuration & envelopes:** `parse_awp_site_toml` (via `pkg/toml`), `validate_log_entry_json`, `validate_error_envelope_json`, and `validate_event_envelope_json` (verified against valid and invalid upstream AWP 2.0 fixtures in `tests/fixtures/`).
- **Routing & conformance:** `dispatch_awp_route` handles `AwpHttpRequest` -> `AwpHttpResponse`, and `run_awp_conformance` validates end-to-end protocol invariants against `ConformanceFixtures`.

:::warning Development-only JWT helper
`badk_awp.dev_sign_hs256_token` uses Blood `0.0.19`'s pre-alpha, unaudited `pkg/jwt` strictly for local development and tests. Always wire an audited signing/verification implementation behind `badk_awp.Signer` and `badk_awp.Verifier` in production. See [Security and capabilities](./security-and-capabilities.md).
:::

## Agent Client Protocol (`badk_acp`)

`pkg/badk_acp` implements ACP (`ACP_PROTOCOL_VERSION = 1`) over `pkg/jsonrpc` with `caps: []`:

- `AcpCapabilities`, `AcpSessionInfo`
- `AcpServer.new(agent_name)` and `AcpServer.handle_jsonrpc(...)`
- `run_acp_runner_turn(...)` bridges ACP requests directly into `badk_runner.Runner`
- `encode_acp_request(id, method, params_json)` formats JSON-RPC 2.0 request frames
