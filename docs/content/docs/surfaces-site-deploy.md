---
title: Surfaces, site, and deploy
description: Headless multi-surface A2UI/GenUI router, chat adapters, deployment manifest YAML/tar bundling behind DeployTarget, static site launch gates, and website operator playbooks.
group: Platform & Operations
order: 510
---

`badk_surface`, `badk_deploy`, `badk_site`, and `badk_website` all declare `caps: []`. Upstream React/Vite/Tauri frontend bundles are intentionally excluded; BAdk models UI contracts, routing, deployment artifacts, and publishing behind pure Blood types and `shareable service` seams.

## Headless surfaces and A2UI/GenUI (`badk_surface`)

- **`GenUiDrawing` & `validate_drawing`:** A2UI `0.9.1` schema-checked declarative UI trees rejecting approval/secret/script controls (`SurfaceKind`, `Origin`, `Caller`, `GenUiComponentKind`, `GenUiNode`).
- **`SurfaceRouter`:** Translates `SurfaceCommand` (`.Prompt`, `.SubmitDrawn`, `.Approve`, `.Deny`, `.SwitchMode`, `.Status`) into governed `SurfaceEvent` outputs, enforcing fingerprint-bound `PendingHold` approvals for human operators only.
- **`ChatAdapter` seam:** Normalizes `InboundChatMessage` and `OutboundChatMessage` across `ChatPlatform` variants (with `StubChatAdapterLayer` for tests).
- **`render_tui_frame`:** Pure textual status frame helper used by terminal views.

## Deployment manifests and bundles (`badk_deploy`)

`pkg/badk_deploy` parses TOML configs, validates them, renders target manifests via `pkg/yaml`, and packs tar bundles via `pkg/tar` behind the `DeployTarget` seam (`DryRunDeployLayer` default):

- Supported `DeployTargetKind` values: `.Docker`, `.Compose`, `.Kubernetes`, `.CloudRun`, `.EcsExpress`, `.ContainerApps`.
- `parse_deployment_toml(toml_text)` -> `DeploymentManifest` (checked by `.validate()`).
- `render_target_yaml(target, manifest)` -> target deployment YAML.
- `bundle_deployment_tar(target, manifest, raw_toml)` -> `Vec<u8>` archive.

## Static site generator and launch gates (`badk_site`)

- `parse_site_page(slug, raw_md)` parses Markdown pages with `pkg/md` and `pkg/yaml`.
- `run_launch_gate(pages, llms_txt)` returns a `LaunchGateReport { passed, errors }` refusing `<script` payloads and checking page completeness, `llms.txt`, `robots.txt`, and `ReleaseManifestSummary` contracts.
- `build_static_site(site_id, move pages, release_seq, created_at_unix, digest_hex)` produces `SiteBuildOutput`.
- `SitePublisher` service seam (`StubSitePublisherLayer` default) decouples publishing targets.

## Autonomous website playbooks (`badk_website`)

- `WebsiteRole`: `.Concierge`, `.AgentDesk`, `.Inbox`, `.Steward`, `.Growth`, `.Revenue`, `.Guardian`, `.Finance` (`is_public` separates public vs. back-office roles).
- `default_website_team()`, `default_playbooks()`, `default_scheduled_jobs()`, `is_publish_delay_elapsed(...)`, and `build_weekly_review(...)` (`WeeklyReviewReport`, `WebsiteAlarm`).
