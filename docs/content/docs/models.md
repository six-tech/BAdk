---
title: Models
description: Multi-provider LLM wire clients (Gemini, Anthropic, OpenAI/compat, Ollama, Bedrock, Azure, Muse, OpenCode), FallbackLlm/RoutedLlm, ScriptedLlm, GGUF local seam, and GCP LRO.
group: Models & Tools
order: 200
---

Every LLM provider package translates between `badk_core` domain values and provider HTTP/SSE/NDJSON wire JSON behind `badk_core.LlmService`.

## Gemini (`badk_gemini`)

`GeminiClient` and `GeminiLlm` layer over `http.Client`, `http.SseParser`, and `schedule.retry_with`:

- **Endpoints:** `GeminiConfig.studio(api_key, model)` and `GeminiConfig.vertex(endpoint, model, bearer_token)` (using grouped `VertexEndpoint`).
- **3-dialect `SchemaAdapter` + `SchemaCache`:** `GeminiSchemaAdapter.studio()`, `.vertex()`, and `.json_schema()` emit `parameters` or `parametersJsonSchema` accordingly, with `SchemaCache` memoizing normalized schemas.
- **Decisions & Interactions:** `decide` (`parse_gemini_decision_response`), `create_interaction` (`parse_interaction_response`), and explicit context caching (`create_cache`, `CacheCapable` service seam).
- **Cost estimation:** `estimate_gemini_cost_usd(model, usage)` and `GeminiConfig.redacted_summary()`.

## Anthropic (`badk_anthropic`)

`AnthropicClient` and `AnthropicLlm` cover the Messages API:

- **Adaptive thinking & caching:** `ThinkingMode`, `CacheTtl`, `CacheControl.ephemeral()` / `.one_hour()`, and `prune_cache_controls_json` enforcing `MAX_CACHE_BREAKPOINTS = 4`.
- **Streaming accumulator:** `AnthropicStreamAccumulator` reassembles SSE deltas into committed `badk_core.LlmResponse` values.
- **Files API & token counts:** `count_tokens`, `list_files`, `delete_file`, and `AnthropicSchemaAdapter` (`nest_root_composition`, `structured_output_schema`).

## OpenAI, compatible presets, and streaming framing (`badk_model`)

`OpenAICompatibleClient` covers OpenAI Chat Completions plus **16 built-in presets** on `OpenAICompatibleConfig`:

`openai`, `fireworks`, `together`, `mistral`, `perplexity`, `cerebras`, `sambanova`, `xai`, `orcarouter`, `vultr`, `api_route`, `gemini_compat`, `minimax`, `bytedance`, `zhipu`, `baidu`, and `cohere`.

Additional wire clients in `badk_model`:

- **OpenAI Responses & Decisions:** `OpenAIResponsesClient.create_response`, `parse_responses_items`, `parse_openai_decision_response`.
- **DeepSeek, Groq, OpenRouter:** `deepseek_client` (`parse_deepseek_models`), `groq_client`, `openrouter_client`.
- **Ollama NDJSON:** `OllamaClient.generate_stream`, `request_to_ollama_json`, `parse_ollama_ndjson_line`.
- **Azure AI, Bedrock Converse, Muse, OpenCode:** `azure_ai_client`, `request_to_bedrock_converse_json`, `parse_bedrock_converse_response`, `muse_client`, `opencode_chat_client`.

### Streaming and wire-protocol fixes

- **`ByteLineBuffer` & `SseFrameDecoder` (`#1571`):** UTF-8-safe incremental chunk framing accepting `event:message_stop` without requiring a trailing space after `:`.
- **`decode_tool_call_arguments` (`#1573`):** Wraps malformed streamed tool JSON using `invalid_tool_arguments(reason, raw)` rather than silently substituting `{}`.
- **`attach_usage_on_error` (`#1583`):** Preserves billed token usage metadata on failed/partial provider errors via `USAGE_METADATA_KEY`.
- **`#401` turn normalization:** Clears `turn_complete` whenever `FunctionCall` parts are present.

## Fallback, routing, and pricing

- **`run_fallback_chain`:** Retries across ordered provider candidates on `FallbackTrigger` errors (`default_fallback_triggers()`).
- **`select_route` / `annotate_routed_response`:** Deterministic routing using `RouteSpec` and `@derive(Copy) RouteChoice` (`RouteReason`).
- **`PricingCatalog`:** Tracks token pricing metadata alongside `UsageMetadata`.

## Deterministic fakes (`ScriptedLlm` & `MockLlm`)

Use `ScriptedLlm` in tests — it records every incoming `LlmRequest`, enforces `#401` normalization, and **fails fast** with `SCRIPT_EXHAUSTED_CODE` (`"model.scripted.exhausted"`) if called after its script queue drains:

```blood
let llm = badk_model.ScriptedLlm.new("test", [
    badk_model.ScriptedResponse.function_call("get_weather", badk_core.JsonValue.parse("{\"city\":\"Zagreb\"}")?),
    badk_model.ScriptedResponse.text("Sunny, 21C."),
])
```

## Local GGUF seam (`badk_local_llm`)

`pkg/badk_local_llm` (`caps: []`) validates `LocalModelConfig` (`DeviceConfig`, `SamplingConfig`, `VisionInputConfig`, `Quantization`, `ModelArchitecture`), wraps `pkg/gguf` header inspection (`inspect_gguf_bytes`, `inspect_gguf_strict`, `require_valid_gguf`), and abstracts inference behind `LocalInferenceEngine` (with `FakeLocalEngine` / `FakeLocalEngineCtrl` for tests). No C++, CUDA, or Metal FFI is linked.

## GCP client and LRO polling (`badk_gcp`)

- `VertexResourceName.parse` / `.format` / `.parent` and `is_scoped_resource_name` prevent cross-project resource confusion.
- `AuthProvider` seam with `StaticAuthProvider` and `AdcTokenCache`.
- `GcpHttpClient` with `validate_endpoint` and `read_bounded_body`.
- `LroPoller.wait_for_operation` verifies scope and identity invariance across long-running operation polls.
