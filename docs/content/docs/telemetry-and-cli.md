---
title: Telemetry and CLI
description: OpenTelemetry GenAI semantic conventions, Prometheus metrics, structured std.Log emitters, the badk CLI binary, and the badk umbrella facade.
group: Platform & Operations
order: 530
---

`pkg/badk_telemetry` integrates `std.Log`, `pkg/metrics`, and `pkg/otel`/`pkg/log.otlp`. `pkg/badk_cli` provides the unified `badk` binary (merging upstream `adk-cli` and `cargo-adk`). `pkg/badk` is the umbrella facade re-exporting common workspace entry points.

## GenAI telemetry (`badk_telemetry`)

- **Semantic conventions (`semconv.blood`):** `genai_provider_name` maps providers to standard `gen_ai.*` names (`"gemini"` -> `"gcp.gemini"`, `"vertex-ai"` -> `"gcp.vertex_ai"`, `"bedrock"` -> `"aws.bedrock"`, `"azure-ai"` -> `"azure.ai.inference"`, `"azure-openai"` -> `"azure.ai.openai"`, `"xai"` -> `"x_ai"`, `"moonshot"` -> `"moonshot_ai"`, `"ollama"` -> `"ollama"`), and `genai_inference_operation` maps `"gemini"`/`"vertex"` -> `"generate_content"` and `"openai"`/`"anthropic"` -> `"chat"`.
- **Tracing:** `start_llm_span`, `start_agent_span`, `start_tool_span`, `record_llm_usage`, `record_llm_response`, and `record_llm_error`.
- **Logging:** `log_inference_event` and `log_model_error` emit structured `std.Log` fields.
- **Metrics:** `GenAiMetrics.new()`, `.record_inference(...)`, `.record_error(...)`, and `.export_prometheus()` over `pkg/metrics`.
- **OTLP HTTP export:** `create_otlp_exporter(config)` configures `otel.OtlpHttpExporter` from `TelemetryConfig.default(service_name)`.

## `badk` CLI (`badk_cli`)

`badk_cli` uses `std.os.args()` (index `0` is the first user argument), `pkg/tui`, `pkg/walk`, `pkg/tar`, `pkg/toml`, `pkg/yaml`, and `pkg/log`.

| Subcommand | Description |
| --- | --- |
| `badk run [PROMPT]` | Execute one agent turn via `badk_runner.Runner.run_with` |
| `badk serve [ADDR]` | Print or validate HTTP/SSE/A2A server binding (default `127.0.0.1:8080`) |
| `badk eval [SUITE]` | Score an evaluation suite via `badk_eval.run_experiment` |
| `badk bench [SUITE]` | Print benchmark harness info (pair with `blood bench -k bench_`) |
| `badk new <NAME>` | Scaffold starter `package.blood`, `src/lib.blood`, `src/main.blood`, and `tests/app_tests.blood` |
| `badk deploy [TARGET]` | Validate and render deployment YAML |
| `badk harness [MODE]` | Inspect harness permission posture |
| `badk kernel [ACTION]` | Inspect kernel process supervisor status |
| `badk site [SITE_ID]` | Validate and summarize static site output |
| `badk tui` | Render interactive surface status view |
| `--help`, `-h` / `--version`, `-V` | Print help or `badk 0.1.0` |

Build and run the CLI directly from the workspace:

```sh
blood build pkg/badk_cli
```

## Umbrella facade (`badk`)

`pkg/badk` depends on the core, storage, tool, model, telemetry, runtime, server, realtime, harness, and kernel packages and offers concise factory helpers:

- `badk.identity_from_parts(app_name, user_id, session_id)`
- `badk.runner_with_defaults(move identity, move arena, root_agent_name)`
- `badk.mode_store_with_default(default_mode)`
- `badk.empty_process_table()`
