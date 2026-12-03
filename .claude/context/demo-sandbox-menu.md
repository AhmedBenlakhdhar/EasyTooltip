# Sandbox demo and main menu
- `Demos/SandboxDemo/EasyTooltip_SandboxDemo.unity`: one prefab per feature showcase (Hero, Code, CodeLoop, Gizmos, HintInspector, Manager, Preview, TriggerStyling, TextBlock, Tooltip, TooltipHint).
- `Demos/DemoMainMenu/EasyTooltip_MainMenuDemo.unity`: entry scene. `AspectRatioEnforcer.cs` letterboxes with a background camera.
- `Demos/DemoSceneLoader.cs`: fade + scene load. In the editor it uses `EditorSceneManager.LoadSceneInPlayMode(path)` so scenes needn't be in Build Settings; in builds it uses `SceneManager.LoadScene`.
