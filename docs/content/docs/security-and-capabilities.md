---
title: Security and capabilities
description: Capability matrix across all 51 BAdk packages, mandatory Blood 0.0.19 unaudited crypto/TLS/JWT caveats, service seam boundaries, SecureMap, and license exclusions.
group: Platform & Operations
order: 560
---

Security in BAdk relies on compile-time capability isolation, explicit `shareable service` boundaries, strict input/path validation, and honest disclosure of Blood `0.0.19` platform limitations.

:::danger Blood `0.0.19` unaudited cryptography & TLS caveat
Blood `0.0.19`'s `pkg/tls`, `pkg/http/tls`, `pkg/jwt`, and `std.crypto` are **pre-alpha and unaudited**. Do **not** rely on them as production-audited cryptography or terminate untrusted public TLS directly without an audited reverse proxy or external implementation.

BAdk isolates every cryptographic, signing, and token boundary behind swappable `service` seams:
- `badk_auth.TokenVerifier` and `badk_auth.SecretStore` (replace `dev_sign_hs256_jwt`, `dev_verify_hs256_jwt`, and `dev_digest_hex`)
- `badk_storage.Cipher` (replace `TestNoopCipherLayer` with an audited AEAD/KMS adapter)
- `badk_awp` token helpers (development/non-production only)
- `http.Client` / `http.tls` (place behind an audited TLS terminator or custom proxy in production deployments)
:::

## Static safety invariants

Every `.blood` file in the workspace satisfies:

- **Zero `unsafe`** blocks or pointers
- **Zero `std.rt.*`** runtime bypasses
- **Zero `Channel.with_receiver`** calls (preventing mutex-queue demotion)
- **Zero `/* */` block comments** (`//` and `///` only)
- **Explicit `pub` / `priv`** visibility on every item and field
- **Zero findings** from `blood lint --json`

## Capability isolation matrix

| Class | Count | Packages |
| --- | --- | --- |
| `caps: []` | 38 | `badk_core`, `badk_awp_types`, `badk_action`, `badk_session`, `badk_memory`, `badk_artifact`, `badk_tool`, `badk_code`, `badk_codeact`, `badk_sandbox`, `badk_rag`, `badk_local_llm`, `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval`, `badk_realtime`, `badk_acp`, `badk_awp`, `badk_payments`, `badk_browser`, `badk_computer_use`, `badk_vision`, `badk_enterprise`, `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench` |
| `[.Fs]` | 1 | `badk_audio` |
| `[.Env, .Fs]` | 1 | `badk_devtools` |
| `[.Clock, .Env, .Fs, .Net, .Random, .Stdio]` | 1 | `badk_storage` |
| `[.Clock, .Fs, .Net, .Process, .Random, .Scheduler]` | 6 | `badk_gemini`, `badk_anthropic`, `badk_model`, `badk_gcp`, `badk_tool_mcp`, `badk_realtime_ws` |
| `[.Clock, .Env, .Fs, .Net, .Process, .Random, .Scheduler, .Stdio]` | 4 | `badk_telemetry`, `badk_server`, `badk_cli`, `badk` |

*(Total: 38 + 1 + 1 + 1 + 6 + 4 = 51 workspace packages.)*

## Defense-in-depth controls

- **Untrusted keys:** Protocol and HTTP surfaces (`badk_server`, `badk_awp`, etc.) use `std.SecureMap` for untrusted JSON/header keys to mitigate hash-flooding DoS.
- **Path containment:** `badk_devtools.WorkspaceRoot.resolve_contained` rejects `..`, null bytes, UNC prefixes, and absolute paths escaping the workspace root.
- **Sandbox gates:** `badk_sandbox.SandboxPolicy` validates filesystem paths, egress hostnames, and shell commands prior to invoking `SandboxBackend`.
- **State and identity validation:** `badk_core` bounds identities (`<= 512` bytes, no `\0`) and state keys (`<= 256` bytes, no `/`, `\`, `..`, `\0`).
- **Quoted peer transcripts:** `badk_core.other_agent_context` delimits cross-agent text as untrusted data, reducing prompt-injection confusion.
- **Governance & approval binding (`#1210`):** `BeforeTool` runs before policy/guardrails/human confirmation; fingerprints bind `(agent_id, tool_origin, tool_name, canonical_args)`.
- **No blind non-idempotent retries:** `OutcomeUnknown` stops automatic retries in `badk_retry_reflect`.
- **Loopback test defaults:** Local server tests bind to IPv4 `127.0.0.1:0` with `ListenOptions.reuse_port: false`.

## License compliance

BAdk is licensed under **Apache-2.0**. The upstream `adk-vision-sam-codec` crate (Meta SAM License) is intentionally excluded and replaced by a clean-room Apache-2.0 RLE mask codec in `badk_vision`.
