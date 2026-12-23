---
title: Code and sandbox
description: Pure-Blood code execution policies, bounded CodeAct loops, and sandbox path/egress/command gates behind service seams with zero FFI.
group: Models & Tools
order: 230
---

`pkg/badk_code`, `pkg/badk_codeact`, and `pkg/badk_sandbox` are all strictly `caps: []` with **zero** embedded C++, JavaScript, Python, Docker, or Wasmtime FFI. Actual execution backends plug in behind `shareable service` seams.

## Guarded code execution (`badk_code`)

- `CodeLanguage`, `ResourceLimits.default()`, `CodeRequest`, `CodeResult`
- `truncate_utf8(text, max_bytes)` truncates output on valid UTF-8 character boundaries, returning `(truncated, was_truncated)`.
- `CodePolicy.strict()` and `validate_code_request(policy, req)` enforce language, timeout, and output bounds before dispatch.
- `execute_guarded(policy, req)` delegates to `CodeRuntime` (with `StaticCodeRuntime` provided for deterministic tests).
- `code_execute_tool_descriptor()` emits a ready-to-register `badk_core.ToolDescriptor`.

## CodeAct loops (`badk_codeact`)

- `build_codeact_prompt(task, tools)` builds the tool-augmented coding prompt.
- `extract_code_blocks(text)` extracts fenced code blocks from model output.
- `extract_final_answer(text)` detects `FINAL(...)` termination markers.
- `run_codeact_loop` executes a bounded multi-step plan/execute/observe loop returning `CodeActResult` (`Vec<CodeActStep>`).

## Sandbox policies (`badk_sandbox`)

`SandboxPolicy.from_profile(profile, workspace_root)` enforces three independent gates before invoking `SandboxBackend` (`InMemorySandboxLayer` for tests):

- `check_path_access(path, write)` — `FsAccessMode` read/write boundaries
- `check_egress_host(host)` — `NetworkPolicy` allow/deny host checks
- `check_command(cmd)` — blocked command patterns
- `run_sandbox_command` orchestrates policy checks and returns `SandboxOutput` (`SandboxHandle`, `SandboxStatus`).
