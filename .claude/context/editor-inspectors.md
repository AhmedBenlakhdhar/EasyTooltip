# Custom inspectors
Files: `Assets/Easy Tooltip/Scripts/Editor/` — `TooltipTriggerEditor.cs` (largest), `TooltipManagerEditor.cs`, `TooltipHintTriggerEditor.cs`. No asmdef (Editor folder convention).

- Shared look, duplicated in each editor: full-width banner, section headers, custom on/off switch (`DrawCustomSwitch` with SwitchOn/Off png), help boxes, "Support" foldout (Docs/Rate/Support links; hidden forever via `EditorPrefs` "EasyTooltip_HideSupport").
- Graphics in `Assets/Easy Tooltip/Editor/Graphics/` (banners, icons, `EasyTooltipFont.ttf`), loaded by name through `AssetDatabase.FindAssets`. Renaming a png breaks the lookup.
- Foldout/preview state lives in `SessionState` keyed by `target.GetHashCode()`.
- Live preview button: calls `EditorPreviewTooltip`/`EditorPreviewHint`, refreshes on `EditorApplication.update`, undo/redo, and hides on play-mode change/disable.
- Manager editor draws the lifecycle timeline from `TooltipManager.CurrentState`, plus pool count, rendered anchor and clamp state.
- Trigger editor sections: Prefab, Content (+ advanced auto-separated blocks), Layout, Style, Separators, Events.
