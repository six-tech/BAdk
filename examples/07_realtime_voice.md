# 07 — Realtime Voice & Admission Control

Demonstrates realtime session concurrency admission (`badk_realtime.AdmissionLine`), PCM16 audio format metadata, and base64 audio frame bridging (`badk_audio.RealtimeBridge`).

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_realtime_voice

pub fn run_realtime_voice_example() -> bool {
    // 1. Bounded realtime admission line
    let line = badk_realtime.AdmissionLine.new(2)
    let t1 = line.enter("call-1", false)
    let c1 = line.try_admit(t1)
    line.complete(t1)

    // 2. Audio format metadata and realtime frame encoding bridge
    let fmt = badk_realtime.AudioFormat.pcm16_16k_mono()
    let bridge = badk_audio.RealtimeBridge.new(16000, 1)
    let frame = badk_audio.AudioFrame.from_slice([0, 1, 2, 3, 4, 5, 6, 7], 16000, 1)
    let b64 = bridge.encode_frame(frame)

    c1 == .Admitted && fmt.sample_rate == 16000 && !b64.is_empty()
}
```
