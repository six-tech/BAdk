# 11 — Audio Framing & Local-First Vision

Shows WAV encoding via `badk_audio.encode_wav_frame`, clean-room Apache-2.0 RLE mask encoding (`badk_vision`), coordinate `TransformChain` back-projection from cropped/resized frames to source pixels, and `EgressConfig` privacy rules.

Verified end-to-end in [examples_e2e_tests.blood](../pkg/badk/tests/examples_e2e_tests.blood).

```blood
namespace example_audio_vision

pub fn run_audio_and_vision_example() -> bool fails { badk_vision.VisionError } {
    // 1. Encode a PCM16 audio frame as a RIFF/WAVE buffer
    let frame = badk_audio.AudioFrame.from_slice([0, 0, 127, 0, 0, 0, 127, 0], 16000, 1)
    let wav = badk_audio.encode_wav_frame(frame)

    // 2. Back-project a model bounding box through Crop + Resize to source pixels
    let chain = badk_vision.TransformChain.new(3024, 1964)
        .then(.Crop { x: 1000, y: 500, width: 800, height: 600 })?
        .then(.Resize { width: 400, height: 300 })?
    let src = chain.bbox_to_source(badk_vision.BBox.new(10.0, 10.0, 110.0, 60.0))

    // 3. Content-addressed SourceImage digest & clean-room RLE mask round-trip
    let img = badk_vision.SourceImage.from_pixels(badk_vision.DecodedImage.filled(32, 32, [255, 255, 255, 255]))?
    let mask = badk_vision.Mask.from_box(32, 32, badk_vision.BBox.new(4.0, 4.0, 12.0, 12.0))
    let rle_bytes = mask.to_brle_bytes()
    let restored = badk_vision.Mask.from_brle_bytes(rle_bytes.view_of())?

    wav.len() > 44 && src.x0 == 1020.0 && img.digest().to_str().starts_with("sha256:") && restored.area() == mask.area()
}
```
