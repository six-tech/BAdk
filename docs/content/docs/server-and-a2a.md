---
title: Server and A2A
description: HTTP/SSE/A2A v1.0 server over http.Reactor, YAML agent loader with env interpolation, webhook and approval routes, and Windows-safe loopback shutdown.
group: Protocols & Perception
order: 410
---

`pkg/badk_server` (`caps: [.Clock, .Env, .Fs, .Net, .Process, .Random, .Scheduler, .Stdio]`) hosts REST, SSE, webhook, approval, MCP, and Agent-to-Agent (A2A) v1.0 endpoints on top of `pkg/http`.

## YAML agent loader

`parse_yaml_agent` loads declarative agent definitions via `pkg/yaml` with `${VAR:-default}` environment interpolation (`interpolate_env_vars`), producing `YamlAgentConfig` (`YamlModelConfig`, `YamlToolRef`). Tested against both `tests/fixtures/adk-server/examples/yaml_agent/minimal.yaml` and `full_example.yaml`.

## A2A v1.0 AgentCard projection

- `project_agent_card` derives an A2A v1.0 `AgentCard` (with `Vec<AgentSkill>`) from agent metadata.
- `A2aTaskState` models task lifecycle transitions alongside `WebhookPayload` and `BackgroundRunRecord`.

## `http.Reactor` loop and routing

- **`dispatch_route(RouteRequest)` -> `RouteReply`:** Pure route dispatch over `ServerConfig` and `ServerState` handling chat/SSE, A2A, approval, webhook, and MCP endpoints. Untrusted request keys use `std.SecureMap`.
- **`bind_server_listener`:** Binds IPv4 loopback (`127.0.0.1:0` in tests) with `ListenOptions.reuse_port: false`.
- **`run_reactor_raw_until_stop`:** Runs `http.Reactor.open` + `dispatch_stream_sockets` paired with `reactor.wait_until(now_ms, .Some(tick_ms))`. On shutdown, calls `begin_drain_sockets` and waits for `is_drained()` before closing via `reactor.close_sockets(transport)`.
