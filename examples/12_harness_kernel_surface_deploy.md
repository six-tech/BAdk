# 12 — Harness, Kernel, Surface & Cloud Deploy

Combines the four autonomy & deployment pillars:
- `badk_harness`: governed `ModeStore`, `CoreRenderedCall`, `CoreCheckResult`
- `badk_kernel`: `ProcessTable`, bounded `EventBus`, `AvatarColor`
- `badk_surface`: `surf_cam_project_mask` and `SurfCamIngest`
- `badk_deploy`: deterministic `sha256_hex` bundle hashing and `ContainerAppsClient`

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_autonomy_deploy

pub fn run_harness_kernel_surface_deploy_example() -> bool {
    // 1. Governed harness mode store & rendered call preview
    let modes = badk.mode_store_with_default(.Plan)
    let rendered = badk_harness.CoreRenderedCall.render("shell", badk_core.empty_object_schema(), 256)

    // 2. Kernel process table & bounded event bus
    let _ptable = badk.empty_process_table()
    let bus = badk.kernel_event_bus(16)
    let seq = bus.publish(.Process, .Some("proc-1"), .None, "started", 1000)
    let evs = bus.events_after(0)

    // 3. Surface camera ingest metadata + deploy SHA-256 bundle digest
    let ingest = badk_surface.SurfCamIngest.rtsp(1280, 720, "rtsp://cam.local/stream")
    let digest = badk_deploy.sha256_hex([1, 2, 3, 4])

    seq == 1 && evs.len() == 1 && rendered.can_approve() && ingest.width == 1280 && digest.len() == 64
}
```
