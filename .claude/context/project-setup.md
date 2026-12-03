# Project setup
- Unity 6000.5.0f1 (Unity 6.5). URP 17.5, uGUI 2.5, TextMeshPro, Input System 1.19 (code also supports the legacy input via `ENABLE_INPUT_SYSTEM`).
- No asmdefs, no tests. Runtime scripts compile into Assembly-CSharp, editor scripts into Assembly-CSharp-Editor.
- Root `Assets/` also has non-package files (Settings/, TextMesh Pro/, GoogleSansCode font, `New Scene.unity`, InputSystem_Actions). These are not shipped.
- The package must compile with 0 warnings. Use `FindAnyObjectByType` (FindFirstObjectByType is deprecated in 6000.5); guard newer TMP APIs with `#if UNITY_2023_2_OR_NEWER`.
- Core code uses only uGUI/TMP (pipeline-agnostic); demos need URP. Keep the core working with both input systems.
- Unity editor MCP / `unity` CLI may be available for compiling and checking.
- Compile check without an open editor: `unity run --no-tail --log-file <log> "C:/Job/Easy Tooltip"` (no `-quit`), then grep the log for `error CS`.
