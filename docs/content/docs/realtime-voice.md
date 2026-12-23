---
title: Realtime voice
description: Sans-I/O badk_realtime audio buffers, VAD, concurrent tool dispatch during audio streaming, JSONL fixture replay, and single-owner WsConn IoSlot/wait_any loops in badk_realtime_ws.
group: Protocols & Perception
order: 400
---

BAdk isolates pure realtime protocol logic (`pkg/badk_realtime`, `caps: []`) from WebSocket socket I/O (`pkg/badk_realtime_ws`, `caps: [.Clock, .Fs, .Net, .Process, .Random, .Scheduler]`).

## Audio buffers, VAD, and codecs (`badk_realtime`)

- **`AudioEncoding` & `AudioFormat`:** Supports `Pcm16`, `Pcm24`, `Pcm32Float`, `MuLaw`, `ALaw`, and `Opus` with presets `pcm16_16k_mono()`, `pcm16_24k_mono()`, and `g711_ulaw_8k()`, duration/byte conversion helpers, and `mime_type()` / `from_mime()`.
- **`AudioChunk` & RFC 4648 base64:** `encode_base64`, `decode_base64`, `to_base64`, and `from_base64`.
- **`SmartAudioBuffer`:** Bounded ring-style buffer parameterized by `BufferOverflowPolicy` with `push`, `pop_bytes`, `pop_frame_ms`, `drain`, `buffered_ms`, and `dropped_bytes`.
- **`EnergyVad`:** RMS energy voice-activity detector (`pcm16_rms`, `VadMode`, `VadConfig.default_server()`, `VadDecision`).

## Provider-neutral events and JSONL replay

- **14 `ClientEvent` variants** with `to_openai_json()` and `to_gemini_json()` encoders.
- **31 `ServerEvent` variants** decoded via `parse_openai_server_events`, `parse_gemini_server_events`, and `parse_server_events_auto`.
- **`ScriptedRealtimeModel`:** Replays upstream JSONL transcripts (`parse_jsonl_transcript`, `extract_server_events`, `from_jsonl`) across Gemini Interactions and Muse Voice fixtures with zero network calls.
- **`RealtimeTransport` & `RealtimeToolExecutor`:** `shareable service` seams decouple socket I/O and tool execution from session orchestration.

## Non-blocking concurrent tool dispatch

`run_realtime_session` never stalls incoming audio frames while tool calls run:

- Tool calls execute concurrently alongside the audio loop via `scope`/`fork` with `Shared.new_mutex` / `Atomic` coordination.
- Once all parallel tools settle, the runner emits a single `ResponseCreate` event so the model produces one cohesive turn instead of overlapping replies.
- Returns `SessionReport` summarizing turn events, tool responses, and `RealtimeUsage`.

## Single-owner WebSocket loop (`badk_realtime_ws`)

Blood `0.0.19` never shares a `mut WsConn` across concurrent tasks. `run_single_owner_ws_server` drives full-duplex RFC 6455 WebSocket sessions inside a single-owner loop:

- Uses `std.sync.IoSlot.inbox()` + `IoSlot.inbox_signal()` to multiplex `io_src` ahead of an outbound `WsCommand` signal over a normal Vyukov `Channel<WsCommand>` (zero `Channel.with_receiver` calls).
- Helper builders: `openai_realtime_ws_url`, `gemini_live_ws_url`, `encode_gemini_setup_frame`, `encode_openai_session_update`, `build_ws_upgrade_response`, `encode_server_text_frame`, `encode_client_text_frame`, and `bind_loopback_ws_listener` (IPv4 `127.0.0.1:0`, `ListenOptions.reuse_port: false`).

:::warning Pre-alpha TLS caveat
`badk_realtime_ws` declares `http.tls` for WSS URLs. Blood `0.0.19`'s `pkg/tls` and `pkg/http/tls` are pre-alpha and unaudited — terminate public TLS behind an audited reverse proxy in production. See [Security and capabilities](./security-and-capabilities.md).
:::
