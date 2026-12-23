---
title: Audio, vision, browser, and computer use
description: WAV/FLAC audio pipelines, clean-room Apache-2.0 BRLE vision masks (Meta SAM excluded), W3C WebDriver browser automation, and governed screen actions.
group: Protocols & Perception
order: 430
---

Perception and actuation packages keep external hardware, browsers, and ML runtimes behind `shareable service` seams so orchestration stays pure and testable.

## Audio codec and voice pipeline (`badk_audio`)

Declares `caps: [.Fs]` with `pkg/audio` and `pkg/flac`:

- **Sample conversion & resampling:** `pcm16_le_to_f32`, `f32_to_pcm16_le`, `pcm16_le_to_i16`, `resample_mono_f32`, `peak_amplitude`.
- **Container round-trips:** `encode_wav_pcm16`, `decode_wav_mono`, `encode_flac_pcm16`, and `decode_flac_pcm16`.
- **Segmentation:** `segment_speech_frames` pairs with `badk_realtime.EnergyVad`.
- **Service seams:** `TtsService`, `SttService`, and `AudioDevice`.

## Vision and clean-room RLE masks (`badk_vision`)

Declares `caps: []` with `pkg/image` and `badk_tool`:

- **Clean-room Apache-2.0 `BRLE` mask codec (`mask.blood`):** `PixelBox`, `BinaryMask` (`zeros`, `set`, `get`, `area`, `bbox`), `mask_iou`, `mask_union`, `RleMask`, `encode_rle`, `decode_rle`, `encode_rle_bytes`, and `decode_rle_bytes` (LEB128 encoding).
- **Detection & OCR types:** `NormalizedBox` (`to_pixel_box`), `Detection`, `OcrBlock`, `ObjectTrack`.
- **PNG encoding & safety:** `encode_rgba_png`, `PinnedManifest.validate`, and `EgressPolicy.check`.
- **Service seams:** `VisionModel`, `OcrEngine`, and `vision_toolset()`.

:::important Meta SAM exclusion
The upstream `adk-vision-sam-codec` crate carries the Meta SAM License (incompatible with Apache-2.0) and is intentionally excluded. `badk_vision` provides a clean-room Apache-2.0 `BRLE` mask codec and enforces banned-license checks rejecting Meta SAM.
:::

## Browser automation (`badk_browser`)

Declares `caps: []` — W3C WebDriver protocol builders sit behind `BrowserHttpTransport` and `BrowserDriver`:

- **Safe selectors & URLs:** `SelectorKind`, `Selector`, `escape_css_ident`, `escape_js_string`, `Viewport.desktop()`, `BrowserCookie`, and `BrowserConfig.allows_url`.
- **Session pooling:** `BrowserSession`, `SessionPool` (`new`, `add`, `acquire`, `release`, `len`).
- **WebDriver builders:** `build_new_session_req`, `build_navigate_req`, `build_find_element_req`, `build_click_req`, `build_type_req`, `build_eval_req`, `build_screenshot_req`, `build_delete_session_req`, `parse_webdriver_value`, `wd_create_session`, `wd_navigate`, and `browser_toolset()` (11 tools).

## Governed computer use (`badk_computer_use`)

Declares `caps: []` with `ScreenActuator` service seam:

- **Bounds & leases:** `ScreenBounds.check_point(x, y)` and `SurfaceLease.is_active(now_ms)`.
- **Risk-tiered actions:** `ScreenAction` (`risk()`, `kind_view()`) classified into `ActionRisk`.
- **Governance & audit:** `govern_action` evaluates `ComputerUsePolicy` (bounds, active lease, origin, hotkey, and confirmation gates), returning `ActionDisposition` and appending `ActionReceipt` entries into `ActionAuditTrace`. Exposes `computer_use_toolset()`.
