# VURST Plugin SDK

<img src="brand/icon.png" width="96" alt="VURST logo">
Experimental Unity UPM package. Each service owns an independently scheduled typed pipeline of ordered stages, each with PreHook, Action and PostHook. Host configuration can build, omit, disable and reorder stages before execution. A hook/stage failure stops this invocation and identifies the stage and phase; it does not promise rollback of driver effects. Capture devices require explicit start. In-process providers are trusted code.
Run contract checks: dotnet run --project Tests~/ContractTests/ContractTests.csproj

## License
MIT. See [LICENSE.md](LICENSE.md).

The camera capability defines reusable device selection and immutable CPU RGBA8 frames, including orientation, sequence and monotonic timestamp.

The sensing capability consumes explicit camera frames and emits immutable face landmarks, provider-named expression scores and 21-point hands. Empty detections are valid; sensing neither opens capture devices nor stores pixels.

## Optional face orientation and gaze

`SensingFrame.HeadRotation` is a normalized quaternion from the neutral face basis to upright camera space (+X image right, +Y image up, +Z toward the camera), with no world calibration applied. `LeftEyeGaze` and `RightEyeGaze` are independent optional relative gaze cues (anatomical eyes; X right and Y up for a frontal neutral head; values in [-1, 1]). They are not absolute gaze angles or confidence values. A missing channel is null, not zero. No-face frames contain none of these channels. Legacy frame construction is unchanged.

## Optional body landmarks

`SensingFrame.Body` is null when a body is not detected or that channel is unsupported/disabled. `HasBody` indicates a body result independent of face and hands. `SensedBody.ImageLandmarks` and `WorldLandmarks` are immutable 33-point collections in anatomical `BodyLandmark` order. The image positions use normalized upright coordinates; world positions are estimated metres relative to the hip centre, with +X right, +Y down and +Z away from the camera. They are not calibrated world positions or guaranteed measurements. Each `SensingBodyPoint` includes its `Point` plus optional visibility/presence probabilities. Unknown confidence remains null. Existing frame construction leaves body absent.
