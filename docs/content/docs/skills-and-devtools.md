---
title: Skills and devtools
description: Progressive-disclosure AgentSkills YAML/Markdown indexing (#527 prompt prefix order) and root-contained workspace coding tools in badk_devtools.
group: Models & Tools
order: 220
---

`pkg/badk_skill` (`caps: []`) manages AgentSkills Markdown documents with YAML frontmatter, while `pkg/badk_devtools` (`caps: [.Env, .Fs]`) provides root-contained coding-agent workspace tools.

## AgentSkills (`badk_skill`)

Parse skill or instruction Markdown files using `pkg/yaml` frontmatter (including space-delimited `allowed-tools`) and render bodies with `pkg/md`:

- `parse_skill_markdown(path, content)` / `parse_instruction_markdown(path, content)` -> `ParsedSkill`
- `build_skill_document(path, move parsed)` -> `SkillDocument`
- `render_skill_body_html(doc)` -> rendered HTML
- `SkillIndex` stores documents indexed by ID and name, listing compact `SkillSummary` metadata for progressive disclosure.
- `SkillIndex.select(query, policy)` ranks matches under `SelectionPolicy`.
- `SkillStore` is the `shareable service` seam for loading skill packs from disk or remote registries.

### Preserving prompt prefix caches (`#527`)

`inject_dynamic_skills` appends selected dynamic skill blocks **after** static global instructions, static agent instructions, and insertion-ordered `ToolDeclarations`. Verify the invariant directly in tests with `badk_skill.verify_prefix_ordering(req)`.

## Root-contained devtools (`badk_devtools`)

`WorkspaceRoot.new(root)` and `WorkspaceRoot.resolve_contained(rel_path)` reject path traversal (`..`), null bytes, UNC paths, and absolute paths escaping the workspace root before any filesystem operation runs:

- `read_file(root, rel_path)` — reads UTF-8 file text
- `write_file(root, rel_path, content)` — writes UTF-8 file text
- `edit_file(root, rel_path, target, replacement)` — targeted exact replacement
- `glob_workspace(root, pattern)` — glob matching powered by `pkg/walk`
- `grep_workspace(root, needle, case_insensitive, max_hits)` — bounded search returning `Vec<GrepHit>`
- `shell_exec(root, command, cwd_rel)` — runs behind the `ShellExecutor` `shareable service` seam so `badk_devtools` does not require the `.Process` capability
- `devtools_toolset()` — exposes descriptors as a `badk_tool.BasicToolset`
