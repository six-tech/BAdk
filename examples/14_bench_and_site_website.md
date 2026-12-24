# 14 — Benchmarking & AWP 2.0 Sites/Websites

Demonstrates running the `badk_bench` domain benchmark suite + Markdown/CSV reporting, alongside AWP 2.0 static site launch-gate checks (`badk_site`) and weekly website operations review (`badk_website`) through the `badk` umbrella facade.

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_bench_site

pub fn run_bench_and_site_example() -> bool fails { badk_core.AdkError } {
    // 1. Inspect the 50-package workspace catalog via badk
    let all_pkgs = badk.workspace_packages()
    let md_catalog = badk.workspace_summary_markdown()

    // 2. Parse a static site page and run the AWP 2.0 launch gate
    let page = badk_site.parse_site_page("index", "---\ntitle: BAdk Docs\n---\n# Welcome to BAdk\n")?
    let gate = badk.site_launch_gate([page], "# BAdk\n> Native Blood ADK\n")

    // 3. Inspect default website agent team & generate weekly review
    let team = badk_website.default_website_team()
    let review = badk.website_weekly_review("badk.dev", "2026-W52", 3, [], 0)

    all_pkgs.len() == 50 && md_catalog.contains("badk_bench") && gate.passed && team.len() == 8 && review.releases_published == 3
}
```
