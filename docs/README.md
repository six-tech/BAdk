# BAdk documentation site

The source of https://six-tech.github.io/BAdk/. An [Astro](https://astro.build) static site: a landing
page plus 29 curated documentation guides with sidebar, table of contents, Pagefind search,
Mermaid diagrams, Shiki syntax highlighting (`blood` aliased to `rust`), and prev/next links.

```sh
pnpm install
pnpm dev            # http://localhost:4321/BAdk/
pnpm build          # static site in dist/ plus the search index
pnpm check:links    # verify every internal link and anchor in dist/
```

## Workspace hygiene

Never leave `docs/node_modules/`, `docs/dist/`, or `docs/.astro/` on disk when running Blood CLI
commands in the repository root — workspace symlinks inside `node_modules/` interfere with
`blood load`. Keep `docs/pnpm-lock.yaml` tracked so `.github/workflows/docs.yml` runs
`pnpm install --frozen-lockfile` deterministically in CI.

## Writing pages

Each page under `content/docs/*.md` uses frontmatter (`title`, `description`, `group`, `order`)
with no duplicate `# H1`. Link between pages with relative `.md` paths (e.g.
`[Architecture](./architecture.md#capability-isolation)`).
