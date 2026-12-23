# BAdk — Agent Rules & Architecture

Native Blood (`0.0.19`) port of `zavora-ai/adk-rust` (`v3.1.0`, commit `53dface62a0d04c8177a6c33a11b8b924c085fd5`, 53 crates) organized as a 51-package capability-isolated workspace with zero `unsafe`, Blood-native `service`/`layer` seams, and Astro 7 documentation (`docs/`).

## Mandatory Blood Skill Rule

**ALWAYS load and follow the Blood and BloodPort skills before writing, editing, profiling, or debugging ANY `.blood` or `package.blood` file:**
- Load the installed `blood` skill (`blood/SKILL.md`) and `bloodport` skill (`bloodport/SKILL.md`).
- Consult `blood/references/language.md`, `errors.md`, and `traps.md` when hitting syntax, ownership, or diagnostic questions.
- Use the native `blood` CLI:
  - `blood guide <topic>` (`std`, `language`, `ownership`, `effects`, `packages`, `traps`, `concurrency`, `perf`, `naming`)
  - `blood map --sig pkg/badk_core/src/` / `blood show --docs <sym>`
  - Inner loop: `blood --db .blood/worker-<name> test -k '<pat>' <file>` (always use an isolated `--db` per parallel worker; never pass `--db` to `blood pkg`; delete `.blood/worker-*` before default-store verification)
  - Finish gate: `blood pkg fetch`, `blood check`, `blood lint --json` (**0 findings**), `blood test --all-reaching` (dev), and `blood test --release --all-reaching` (release, incl. `@budget`: **0 failed / 0 skipped / 0 refused**).

## Blood Language Rules (Never Violate)

- **Visibility:** Always write explicit `pub` on exported items/fields and `priv` on internal items/fields. Never leave new definitions bare.
- **Idiomatic Blood:**
  - `let i: u64 = 0; i += 1` (never `let mut`).
  - `@derive(Copy, Eq)` on plain value structs/enums (never `copy struct`; `linear struct` for must-consume handles).
  - `f(mut x)` / `f(move x)` explicit at call sites (dot-call `mut` is automatic).
  - Trailing `needs { ... } fails { ... }` AFTER `-> ReturnType`.
  - `.Some(x)`, `.None`, `.Ok(x)`, `.Err(e)` (never `Option.Some { value: x }`).
  - `//` and `///` comments ONLY (`/* */` is a syntax error).
  - No `as` casts — use `.to_u64()`, `.to_i64()`, `.to_u32()`, `.to_u8()`, `.to_f64()`, etc.
  - Zero `unsafe` anywhere in `.blood`.
  - Zero `std.rt.*` bypasses.
  - No operator overloading on structs — use `.add()`, `.sub()`, `.mul()`, etc.
  - No associated types on traits and no unrefined `type` aliases — use concrete types or `service` seams.
  - Second-class closures only (pass inline as call args; parenthesize in `if`/`while`/`for`/`match` headers; never store capturing closures in locals, structs, or enums).
  - Omit trailing `;` unless separating two statements on one line.
  - Omit `batches:` inside workspace member `package.blood` files.
  - Use `std.mem.take` / `std.mem.replace` / `Vec.replace` / `Vec.take` instead of moving out of index places.
  - Never call `str.clear()` in pure functions/tests (use `""` or `std.bytes.Bytes.clear()`).
  - Use `std.SecureMap` for untrusted HTTP/JSON/header keys.
  - Wrap `std.json.Value` in `badk_core.JsonValue` (since `std.json.Value` does not implement `std.Json` or `std.Show`).
  - **NEVER call `Channel.with_receiver`** (permanent ~7× mutex-queue demotion).
  - Keep `Shared.with_mutex` closures zero-capture (stage payloads via pre-allocated cap-1 `Channel` where needed).
  - Move `Atomic`/`Mutex.with` helpers out of `layer` bodies into named `priv fn`s.
  - In release concurrency tests, use `provide { std.tasks.PoolTasks }` (`Tasks.Deterministic` and `Channel.recv_timeout` are refused under `--release`).
  - Keep pure core packages strictly `caps: []`.
  - On Blood `0.0.19` / Windows: set `ListenOptions.reuse_port: false`, bind loopback tests to IPv4 `127.0.0.1:0`, and drive full-duplex `WsConn` in a single-owner loop via `std.sync.IoSlot` + `std.sync.wait_any`.
  - Never leave `docs/node_modules/` present during Blood runs (symlinks break `blood load`).
  - Security caveat: Blood `0.0.19`'s `pkg/tls`, `pkg/http/tls`, `pkg/jwt`, and `std.crypto` are pre-alpha and unaudited. Keep TLS/Auth/Signer boundaries behind swappable `service` seams and never represent them as production-audited cryptography.
  - Licensing: zero Meta SAM-licensed code (`adk-vision-sam-codec` is excluded and replaced by clean-room Apache-2.0 RLE codecs in `badk_vision`).

## Blood-Native Performance Principles

- Single-thread `Copy` state: `std.cell.Cell<T>` (`~0.24 ns`).
- Cross-thread scalar/word state: lock-free `Shared<std.sync.CachePadded<Atomic<T>>>` (`~0.33–3.83 ns`).
- Synchronous callbacks & fan-out: inline closures, defunctionalized enums, or monomorphized functor traits (`~2.2–11.5 ns`).
- Cross-thread ownership transfer: pre-allocated bounded Vyukov `std.sync.Channel<T>(cap)` (`~8–19 ns`).
- Keep `Mutex<T>` structs tiny and zero-capture; use `: view str`, `get_view`, scratch buffer `.clear()` reuse, and `@budget(max_heap_allocs: 0)` proofs on hot paths.

## Relative-Path Hygiene Rule

- Never write drive-letter paths, user-home paths, app-data paths, or shell `pwd` / `Resolve-Path` absolute expansions into repository files, docs, scripts, commit messages, or handoffs. Use only repo-relative or sibling-relative paths.

## 51-Package Workspace Map

| Wave | Group | Packages |
| --- | --- | --- |
| 0 | Core Ontology | `badk_core`, `badk_awp_types`, `badk_action` |
| 1 | Storage & Tools | `badk_session`, `badk_memory`, `badk_artifact`, `badk_storage`, `badk_tool`, `badk_tool_mcp`, `badk_devtools`, `badk_code`, `badk_codeact`, `badk_sandbox`, `badk_rag` |
| 1 | Models & Telemetry | `badk_gemini`, `badk_anthropic`, `badk_model`, `badk_local_llm`, `badk_gcp`, `badk_telemetry` |
| 1 | Runtime & Agents | `badk_plugin`, `badk_retry_reflect`, `badk_guardrail`, `badk_skill`, `badk_auth`, `badk_agent`, `badk_graph`, `badk_runner`, `badk_managed`, `badk_eval` |
| 2 | Protocols & Realtime | `badk_realtime`, `badk_realtime_ws`, `badk_server`, `badk_awp`, `badk_acp`, `badk_payments`, `badk_browser`, `badk_computer_use`, `badk_audio`, `badk_vision`, `badk_enterprise` |
| 2 | Platform, CLI & E2E | `badk_harness`, `badk_kernel`, `badk_drivers`, `badk_surface`, `badk_deploy`, `badk_site`, `badk_website`, `badk_bench`, `badk_cli`, `badk` |

## Releases (BloodyRelease)

`BloodyRelease` is in effect for releases, configured by `bloody-release.toml` (all 51 workspace packages share `version_group = "badk"` and a single `vX.Y.Z` tag owned by `badk`; existing `.github/workflows/release.yml` publishes GitHub Releases, so `git_release_enable = false`).

- **Use Conventional Commits** (`feat:`, `fix:`, `perf:`, `feat!:`). **Do not manually bump `package.blood` versions, edit `CHANGELOG.md` release headers, or push `v*.*.*` tags by hand** — let `bloody-release` drive them.
- **Install CLI:** download `bloody-release-{linux-x86_64,macos-arm64,windows-x86_64.exe}` from https://github.com/six-tech/BloodyRelease/releases/latest (or build from `../BloodyRelease` via `blood build --opt 3 pkg/bloody_cli -o target/bloody-release`).
- **Standard commands (run from repo root):**
  - Preview next bump & tags: `bloody-release update --manifest-path workspace.blood --dry-run -o json`
  - Apply version bumps & `CHANGELOG.md`: `bloody-release update --manifest-path workspace.blood`
  - Open/update Release PR: `bloody-release release-pr --manifest-path workspace.blood --git-token "$GIT_TOKEN"`
  - Preview/create release tag (`verify_check`, `verify_lint`, `verify_test` enabled): `bloody-release release --manifest-path workspace.blood --dry-run` (drop `--dry-run` and pass `--git-token "$GIT_TOKEN"` to tag & push)
  - Explicit version override across all 51 packages: `bloody-release set-version <version> --manifest-path workspace.blood`
  - Note: a tag pushed with default `GITHUB_TOKEN` will not trigger downstream `.github/workflows/release.yml`; use a PAT or GitHub App token when automating CI tag pushes.
