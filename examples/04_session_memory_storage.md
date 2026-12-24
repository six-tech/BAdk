# 04 — Sessions, Memory, Artifacts & SQLite Durability

Exercises session creation, event appending, forking, rewinding, archival, SQLite/FTS5 semantic memory search, and artifact path encoding.

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_session_memory

pub fn run_session_memory_example() -> bool fails { badk_core.AdkError } {
    // 1. InMemorySessionStore lifecycle: create -> append -> fork -> rewind
    let store = badk.in_memory_session_store()
    let id = badk_core.AdkIdentity.from_parts("app", "u1", "main")?
    let fork_id = badk_core.AdkIdentity.from_parts("app", "u1", "branch-1")?
    let _ = store.create(id.clone(), Map.new())?
    store.append_event(id.clone(), badk_core.Event.new("e1", 10, "inv-1", "", "bot", badk_core.LlmResponse.empty()))?
    store.append_event(id.clone(), badk_core.Event.new("e2", 20, "inv-1", "", "bot", badk_core.LlmResponse.empty()))?
    let forked = store.fork(id.clone(), fork_id.clone(), .Some(1))?
    let rewound = store.rewind(id.clone(), 1)?

    // 2. Artifact filename encoding
    let enc_name = badk_artifact.file_encode_name("reports/q4 summary.pdf")
    let dec_name = badk_artifact.file_decode_name(enc_name)

    // 3. SQLite FTS5 MemoryService
    provide { badk_storage.SqliteMemoryLayer } {
        let entry = badk_core.MemoryEntry {
            id: "mem-1"
            content: badk_core.Content.with_text(.Model, "Quarterly budget approval requires finance sign-off")
            author: "policy"
            timestamp_ms: 100
            metadata: Map.new()
        }
        badk_core.MemoryService.add_entries(id.app_name, id.user_id, [entry])?
        let hits = badk_core.MemoryService.search(badk_core.MemorySearchRequest {
            app_name: id.app_name.clone(), user_id: id.user_id.clone(), query: "finance budget", limit: 5
        })?
        forked.events.len() == 1 && rewound.events.len() == 1 && dec_name == "reports/q4 summary.pdf" && hits.entries.len() == 1
    }
}
```
