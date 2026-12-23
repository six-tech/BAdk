---
title: Sessions and state
description: Scoped session state (app:, user:, session, temp:), fork/rewind/archive, shared conformance suites, and SQLite/PG/Redis/KV storage adapters.
group: Storage & Retrieval
order: 300
---

`pkg/badk_session` (`caps: []`) owns session state semantics and the reusable conformance suite. `pkg/badk_storage` (`caps: [.Clock, .Env, .Fs, .Net, .Random, .Stdio]`) provides SQLite (`pkg/bsqlite` + `sql.sqlite.Memory`), Postgres, Redis, KV, and `Cipher` adapters.

## Pure in-memory session store (`badk_session`)

`InMemorySessionStore` implements `badk_core.SessionService` via `InMemorySessionLayer`:

- **Scope isolation:** `app:`, `user:`, and session keys persist across turns via `apply_state_delta` and `resolve_scoped_state`; `temp:` keys never persist across forks or storage boundaries.
- **Branching & lifecycle:** `fork(source, target, limit)` copies state (dropping `temp:`) and truncates history to `limit`; `rewind(id, keep_len)` rolls back events cleanly (rejecting out-of-range counts with `.InvalidInput`); `archive`, `restore`, and `list_archived` manage lifecycle retention.
- **Shared conformance suite:** Call `badk_session.run_session_conformance_tests()` under any `SessionService` layer to verify identical contract behavior.

```blood
test "in-memory session service passes shared conformance suite" {
    provide { badk_session.InMemorySessionLayer } {
        badk_session.run_session_conformance_tests()?
    }
}
```

## SQLite, Postgres, Redis, and KV (`badk_storage`)

`SqliteMemorySessionLayer` passes the **exact same** `badk_session.run_session_conformance_tests()` suite over `pkg/bsqlite`:

```blood
test "bsqlite in-memory session layer passes identical badk_session conformance suite" {
    provide { badk_storage.SqliteMemorySessionLayer } {
        badk_session.run_session_conformance_tests()?
    }
}
```

:::note Why `bsqlite` wraps the handle in a cap-1 `Channel`
In Blood `0.0.19`, `sql.Db` is non-`shareable`, so a `layer` implementing a `shareable service` cannot declare `needs { sql.Db }`. `badk_storage` stores `bsqlite.Database.open_memory_rw()` inside a cap-1 `std.sync.Channel<bsqlite.Database>` and drains/closes it cleanly via `defer` — keeping zero `unsafe` and zero mutex contention bugs.
:::

Additional adapters in `badk_storage`:

- **Graph checkpoints (`sql.sqlite.Memory`):** `init_sqlite_schema`, `save_graph_checkpoint`, and `load_graph_checkpoint`.
- **PostgreSQL:** `PgStorageConfig`, `pg_session_ddl`, and `validate_pg_url`.
- **Redis:** `RedisKeyLayout.session_key(id)` and `validate_redis_url`.
- **KV directory store:** `kv_put_text` and `kv_get_text` over `pkg/kv`.
- **Encryption seam:** `Cipher` (`encrypt_json`, `decrypt_json`, `EncryptedEnvelope`) ships with `TestNoopCipherLayer` for tests only. Plug in an audited KMS/AEAD implementation in production — Blood `0.0.19`'s `std.crypto` is pre-alpha and unaudited.
