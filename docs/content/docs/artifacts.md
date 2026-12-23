---
title: Artifacts
description: "Immutable versioned artifact storage with user: cross-session scoping, FileArtifactLayer, SQLite persistence, and cloud backend seams."
group: Storage & Retrieval
order: 320
---

`pkg/badk_artifact` (`caps: []`) implements immutable, monotonically versioned binary and text artifacts behind `badk_core.ArtifactService`.

## Key scoping (`ArtifactScope`)

`parse_artifact_key(filename)` parses optional `user:` prefixes:

- **Session-scoped (`report.pdf`):** Visible only within one `(app_name, user_id, session_id)` triple.
- **User-scoped (`user:cfg.json`):** Shared across all sessions belonging to the same `(app_name, user_id)`.

## Backends and seams

| Implementation | Package | Caps | Use case |
| --- | --- | --- | --- |
| `InMemoryArtifactStore` / `InMemoryArtifactLayer` | `badk_artifact` | `[]` | Unit tests and ephemeral sessions |
| `FileArtifactLayer(root)` | `badk_artifact` + `badk_storage.StdArtifactFs` | `[]` / `[.Fs]` | Local filesystem persistence behind `ArtifactFs` |
| `SqliteMemoryArtifactLayer` | `badk_storage` | `bsqlite` | Embedded transactional artifact store |
| `CloudArtifactBackend` | `badk_artifact` | `[]` | Service seam for GCS / S3 / Azure Blob adapters |

## Versioned save and load

```blood
provide { badk_storage.SqliteMemoryArtifactLayer } {
    let v1 = badk_core.ArtifactService.save(s1, "user:cfg.json", .Text { text: "v1" })?
    let v2 = badk_core.ArtifactService.save(s1, "user:cfg.json", .Text { text: "v2" })?
    // v1 == 1, v2 == 2
    let old = badk_core.ArtifactService.load(s2, "user:cfg.json", .Some(1))?
    let latest = badk_core.ArtifactService.load(s2, "user:cfg.json", .None)?
}
```

Passing `.None` loads the latest immutable version; passing `.Some(n)` retrieves version `n` without overwriting history.
