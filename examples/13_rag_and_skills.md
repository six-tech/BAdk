# 13 — RAG Chunking & Prompt-Prefix Skills

Exercises `badk_rag` text chunking (`split_by_size`, `FixedSizeChunker`, `RagConfig`, `AgentRetrievalConfig`) alongside `badk_core` prompt-prefix cache ordering (`#527`) where static instructions and insertion-ordered tools always precede dynamic skills and conversation contents.

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_rag_skills

pub fn run_rag_and_skills_example() -> bool {
    // 1. Chunk a document with overlap using badk_rag
    let chunks = badk_rag.split_by_size("BAdk is a native Blood agent development kit with zero unsafe code and pure service seams.", 30, 5)
    let rag_cfg = badk.default_rag_config()
    let retrieval = badk_rag.AgentRetrievalConfig.new("demo-proj", "us-central1")
        .with_collection_prefix("kb_")

    // 2. Verify cache-friendly prompt prefix ordering (#527)
    let req = badk_core.LlmRequest.new("gemini-2.5-flash", [badk_core.Content.with_text(.User, "Summarize BAdk")])
    req.global_instruction = .Some("Follow company style guide.")
    req.agent_instruction = .Some("Answer from retrieved chunks.")
    req.tools.insert("search_kb", badk_core.empty_object_schema())
    req.dynamic_skills.push("skill:citation-check")

    chunks.len() >= 3
        && !retrieval.resolved_endpoint().is_empty()
        && retrieval.location == "us-central1"
        && req.prefix_section_order() == ["global_instruction", "agent_instruction", "tools", "dynamic_skills", "contents"]
}
```
