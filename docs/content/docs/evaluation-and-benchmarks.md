---
title: Evaluation and benchmarks
description: Trajectory matching, text similarity metrics (Exact, Contains, Levenshtein, Jaccard, ROUGE-1/2/L), LLM-judge rubrics, CSV reports, tau2/BFCL scoring, and blood bench workloads.
group: Platform & Operations
order: 520
---

Both `pkg/badk_eval` and `pkg/badk_bench` declare `caps: []`.

## Agent evaluation (`badk_eval`)

- **Tool trajectory matching:** `compare_tool_trajectory` compares expected vs. actual `ToolUse` sequences under `ToolTrajectoryConfig` (strict or unordered, optional strict argument matching).
- **Response similarity:** `score_response(config, expected, actual)` supports `SimilarityAlgorithm` metrics including Exact, Contains, Levenshtein, Jaccard, and ROUGE-1/2/L.
- **LLM-as-a-judge rubrics:** `score_with_llm_judge` grades answers against structured `RubricItem` criteria into `RubricScore`.
- **Experiment suites & export:** `run_experiment` executes `EvalCase` lists (with optional `PersonaProfile`), aggregates `EvalReport` via `build_report`, and exports RFC 4180 CSV via `EvalReport.to_csv` (powered by `pkg/csv`).

## Benchmark scoring (`badk_bench`)

`pkg/badk_bench` provides deterministic scoring across `BenchSuiteKind` (`.Tau2`, `.Bfcl`, `.LongHistory`, `.AgentLoop`):

- `score_tau2_task` verifies expected state keys/values and required tool calls (`Tau2Task`).
- `score_bfcl_call` scores Berkeley Function Calling Leaderboard style invocations (`BfclCase`).
- `summarize_latencies(samples)` computes `LatencySummary` percentiles, and `is_latency_regression(baseline_ns, candidate_ns, tolerance_pct)` flags regressions beyond `BenchConfig.regression_tolerance_pct`.
- `BenchWorkloadReport.to_markdown_row()` formats benchmark output rows.

## Native `blood bench` suite

`pkg/badk_bench/benches/badk_benches.blood` tracks five hot-path benchmarks executed with:

```sh
blood bench -k bench_ --samples 7
```

- `bench_history_log_append_view` — append-only `HistoryLog` throughput
- `bench_json_value_parse_encode` — `badk_core.JsonValue` parse and encode cycle
- `bench_tool_declarations_lookup` — insertion-ordered `ToolDeclarations` lookup
- `bench_agent_arena_dispatch` — generational slab `AgentArena` lookup/dispatch
- `bench_runner_inline_turn` — `Runner.run_with` inline event turn throughput
