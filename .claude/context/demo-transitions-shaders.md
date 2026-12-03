# Theme transitions and demo shaders
Folder: `Demos/ProductionUIDemo/Shaders/` (+ `Textures/TransitionRenderTexture`, `ShaderVariants.shadervariants`).

- `ThemeTransitionController`: captures the screen (ReadPixels after WaitForEndOfFrame) into a Texture2D, renders the next theme into an RT, and drives `_Progress` (eased, `TransitionEase` enum) plus `_FlipNext` on a per-theme transition material over a RawImage. Also crossfades theme audio (pitch).
- Hand-written transition shaders: `EasyTooltip_Transition_{Shockwave,KineticSlash,ChromaticDataTear}Shader.shader` with matching .mat files.
- Shader Graphs (URP): Additive, AdditiveScanLines, FakePOM, FakePOMWithLightOverlay, Fire, TacticalRadialScan.
- The controller animates runtime copies (`GetTransitionMaterial`), never the .mat assets, and destroys them in `OnDestroy`. Material diffs after play mode should no longer happen.
- The demos need URP. `Demos/URPCheckActivation.cs` toggles objects depending on the active pipeline.
