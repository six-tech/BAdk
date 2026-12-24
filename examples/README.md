# BAdk Examples

Curated, idiomatic Blood (`0.0.19`) examples covering every domain of the 51-package BAdk workspace — with zero `unsafe`, capability-isolated `service`/`layer` seams, and end-to-end verification in [pkg/badk/tests/examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

## Running Verification

Every workflow shown across these 14 guides is compiled and executed end-to-end in both dev and `--release` modes via the umbrella package test suite:

```sh
blood check pkg/badk_bench pkg/badk
blood test pkg/badk -k "example"
blood test --release pkg/badk
```

## Domain Index

| # | Guide | Packages Exercised |
|---|---|---|
| 01 | [Quickstart & Multi-Agent Workflows](01_quickstart_agent.md) | `badk`, `badk_core`, `badk_agent`, `badk_runner`, `badk_model`, `badk_session` |
| 02 | [Tools, Approvals, Auto-Batching & MCP](02_tools_and_mcp.md) | `badk_core`, `badk_tool`, `badk_tool_mcp` |
| 03 | [Graph Workflows & Checkpointing](03_graph_workflow.md) | `badk_graph`, `badk_core`, `badk_model`, `badk_storage` |
| 04 | [Sessions, Memory, Artifacts & SQLite Durability](04_session_memory_storage.md) | `badk_session`, `badk_memory`, `badk_artifact`, `badk_storage` |
| 05 | [Guardrails, Citations & Auth](05_guardrails_and_auth.md) | `badk_guardrail`, `badk_auth`, `badk_core` |
| 06 | [Evaluation, A/B Experiments & Drift Ledger](06_eval_and_drift.md) | `badk_eval`, `badk_core` |
| 07 | [Realtime Voice & Admission Control](07_realtime_voice.md) | `badk_realtime`, `badk_audio` |
| 08 | [HTTP Server, A2A Cards & AWP Verification](08_server_a2a_awp.md) | `badk_server`, `badk_awp`, `badk_agent` |
| 09 | [ACP External Agents & Agentic Payments](09_acp_and_payments.md) | `badk_acp`, `badk_payments`, `badk_core` |
| 10 | [Browser Automation & Governed Computer Use](10_browser_and_computer_use.md) | `badk_browser`, `badk_computer_use`, `badk_core` |
| 11 | [Audio Framing & Local-First Vision](11_audio_and_vision.md) | `badk_audio`, `badk_vision`, `badk_eval` |
| 12 | [Harness, Kernel, Surface & Cloud Deploy](12_harness_kernel_surface_deploy.md) | `badk_harness`, `badk_kernel`, `badk_surface`, `badk_deploy` |
| 13 | [RAG Chunking & Prompt-Prefix Skills](13_rag_and_skills.md) | `badk_rag`, `badk_skill`, `badk_core` |
| 14 | [Benchmarking & AWP 2.0 Sites/Websites](14_bench_and_site_website.md) | `badk_bench`, `badk_site`, `badk_website`, `badk` |
