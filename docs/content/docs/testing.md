---
title: Testing
description: Workspace verification gates, isolated --db stores, seeded property tests, --release PoolTasks concurrency, @budget proofs, 44 upstream wire fixtures, and the 9-bug regression suite.
group: Platform & Operations
order: 540
---

BAdk ships unit tests, reusable backend conformance suites, offline wire-fixture replay tests, seeded property tests, `@budget(max_heap_allocs: 0)` proofs, cross-package E2E durability tests, and a dedicated 9-bug regression suite.

## Workspace verification gates

Run from the repository root (with `docs/node_modules/` absent so symlinks do not interfere with `blood load`):

```sh
blood pkg fetch
blood check
blood lint --json
blood test --all-reaching
blood test --release --all-reaching
blood bench -k bench_ --samples 7
```

When running checks or tests concurrently in parallel sessions, isolate each worker database with `--db .blood/worker-<name>` (never pass `--db` to `blood pkg`), and delete `.blood/worker-*` before running default-store gates.

## Seeded property tests

Blood `0.0.19` executes `test "name" (seed: u64)` tests across `--seeds N` (note: passing `--seeds N` skips unseeded tests, so run both plain and seeded passes):

```sh
blood test pkg/badk_core pkg/badk_awp_types pkg/badk_action --seeds 64
```

## Release concurrency and `@budget` proofs

In `--release` mode, Blood refuses `Tasks.Deterministic` and `Channel.recv_timeout`. Concurrency tests inside pure packages (`badk_agent`, `badk_runner`, `badk_realtime`) declare `test_caps: [.Scheduler]` (leaving library `caps: []` intact) and run under `provide { std.tasks.PoolTasks }`.

Hot-path functions carry `@budget(max_heap_allocs: 0)` annotations verified in `--release` builds:

- `badk_core`: zero-alloc `is_valid_id_view`, `is_valid_state_key_view`, and `can_overlap_auto`
- `pkg/badk/tests/e2e_durability_tests.blood`: zero-alloc hot-path view slicing, tool lookup, identity, and state key validation

## Reusable conformance suites

Identical conformance functions execute against both in-memory and persistent backends:

- `badk_session.run_session_conformance_tests()` — `InMemorySessionLayer` and `badk_storage.SqliteMemorySessionLayer`
- `badk_memory.run_memory_conformance_tests()` — `InMemoryMemoryLayer` and `badk_storage.SqliteMemoryLayer` (FTS5 + Porter)
- `badk_drivers.run_driver_conformance()` — fake DNS, Email, Analytics, and Social driver layers

## Offline wire fixtures (`tests/fixtures/`)

44 upstream `adk-rust` (`53dface62a0d04c8177a6c33a11b8b924c085fd5`) fixtures are checked in byte-for-byte with SHA-256 checksums (`tests/fixtures/SHA256SUMS.txt`):

- DeepSeek parallel tool-call SSE, hosted web tools, and models JSON
- OpenAI Responses 35-item payload, OpenAI/Gemini Decisions (Studio + Cloud)
- Anthropic live harness eval baseline
- Gemini Interactions & Muse Voice realtime JSONL transcripts
- 7 MCP Server Card valid/invalid JSON fixtures
- `refund_desk.yaml` workflow and YAML agent fixtures (`minimal`, `full_example`)
- AWP 2.0 valid/invalid capability manifests, held calls, receipts, site status, consent, and event envelopes
- 3 Model Armor prompt-injection and SDP de-identification fixtures

Zero live network calls are required: HTTP/SSE clients replay fixtures through `http.Client.Stub`.

## Cross-package E2E, durability, and 9-bug regressions

Located in `pkg/badk/tests/`:

- **`e2e_durability_tests.blood`:** End-to-end `Runner` + `Sequential` + `Parallel` + `Loop` + `ScriptedLlm` on `InMemory` and `PoolTasks`; `StateGraph` + `SqliteMemorySessionLayer` + `SqliteMemoryLayer` FTS5 + `sql.sqlite.Memory` checkpoint durability; `@budget(max_heap_allocs: 0)` proofs.
- **`regressions_tests.blood`:** Explicit regression tests proving all 9 documented upstream fixes: `#401`, `#414`, `#419`, `#527`, `#701`, `#1210`, `#1254`, `#1258`, and `#1260`.
