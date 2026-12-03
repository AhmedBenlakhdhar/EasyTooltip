# Theme transitions and demo shaders
Folder: `Demos/ProductionUIDemo/Shaders/` (+ `Textures/TransitionRenderTexture`, `ShaderVariants.shadervariants`).

- `ThemeTransitionController`: captures the screen (ReadPixels after WaitForEndOfFrame) into a Texture2D, renders the next theme into an RT, and drives `_Progress` (eased, `TransitionEase` enum) plus `_FlipNext` on a per-theme transition material over a RawImage. Also crossfades theme audio (pitch).
- Hand-written transition shaders: `EasyTooltip_Transition_{Shockwave,KineticSlash,ChromaticDataTear}Shader.shader` with matching .mat files.
- Shader Graphs (URP): Additive, AdditiveScanLines, FakePOM, FakePOMWithLightOverlay, Fire, TacticalRadialScan.
- Materials get re-serialized when played (e.g. the Shockwave .mat shows as modified in git). Don't commit those churn changes unless intended.
- The demos need URP. `Demos/URPCheckActivation.cs` toggles objects depending on the active pipeline.
