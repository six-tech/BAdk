# 06 — Evaluation, A/B Experiments & Drift Ledger

Covers response similarity scoring, tool trajectory comparison, `CostTracker`, sequential A/B experiment analysis (`ExperimentAnalyzer`), and daily drift ledger checks (`badk_eval.check_series`).

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_eval_drift

pub fn run_eval_and_drift_example() -> bool {
    // 1. Response similarity & tool trajectory scoring
    let score = badk_eval.score_response(
        badk_eval.ResponseMatchConfig.default()
        "The weather in Zagreb is 22C and sunny."
        "The weather in Zagreb is 22C and sunny."
    )
    let expected_tools = [badk_eval.ToolUse { name: "get_weather", args: badk_core.empty_object_schema() }]
    let actual_tools = [badk_eval.ToolUse { name: "get_weather", args: badk_core.empty_object_schema() }]
    let traj = badk_eval.compare_tool_trajectory(
        badk_eval.ToolTrajectoryConfig.default()
        expected_tools
        actual_tools
    )

    // 2. Cost estimation and pass@k statistics
    let tracker = badk_eval.CostTracker.new()
    let cost = tracker.compute_cost("gemini-2.5-flash", 10000, 2000)
    let p_at_1 = badk_eval.pass_at_k(5, 4, 1)

    score == 1.0 && traj.score == 1.0 && cost.is_some() && p_at_1 > 0.7
}
```
