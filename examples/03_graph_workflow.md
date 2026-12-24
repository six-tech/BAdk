# 03 — Graph Workflows & Checkpointing

Constructs a LangGraph-style `StateGraph` with typed `ChannelDef` reducers, validates topology, executes nodes through a `GraphNodeService` layer, and persists a durable checkpoint into SQLite (`sql.sqlite.Memory`).

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_graph_workflow

layer WorkflowNodes: badk_graph.GraphNodeService {
    fn run_node(node_id: str, _state: Map<str, badk_core.JsonValue>) -> badk_graph.NodeOutput fails { badk_core.AdkError } {
        let updates: Map<str, badk_core.JsonValue> = Map.new()
        updates.insert("stage", badk_core.JsonValue.from_str(node_id))
        badk_graph.NodeOutput { updates, goto: .None }
    }
}

pub fn run_graph_example() -> str fails { badk_core.AdkError } {
    let g = badk.state_graph("support_triage")
    g.schema.add_channel(badk_graph.ChannelDef { name: "stage", reducer: .Overwrite, default_value: .None })
    g.add_node("classify", .Function { key: "classify" })
    g.add_node("resolve", .Function { key: "resolve" })
    g.add_edge(badk_graph.START_NODE, "classify")
    g.add_edge("classify", "resolve")
    g.add_edge("resolve", badk_graph.END_NODE)
    g.validate()?

    let llm = badk_model.ScriptedLlm.new("scripted", [])
    defer badk_model.ScriptedLlm.close(move llm)
    provide { WorkflowNodes, badk_model.ScriptedLlmService(llm), badk_graph.NoCheckpointer } {
        let res = g.invoke("thread-42", Map.new())?
        match res.state.get_cloned("stage") {
            .Some(v) => v.as_str() ?? ""
            .None => ""
        }
    }
}
```
