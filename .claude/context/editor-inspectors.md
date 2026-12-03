# Custom inspectors
Files: `Assets/Easy Tooltip/Scripts/Editor/` — `TooltipTriggerEditor.cs` (largest), `TooltipManagerEditor.cs`, `TooltipHintTriggerEditor.cs`. No asmdef (Editor folder convention).

- Shared look, duplicated in each editor: full-width banner, section headers, custom on/off switch (`DrawCustomSwitch` with SwitchOn/Off png), help boxes, "Support" foldout (Docs/Rate/Support links; hidden forever via `EditorPrefs` "EasyTooltip_HideSupport").
- Graphics in `Assets/Easy Tooltip/Editor/Graphics/` (banners, icons, `EasyTooltipFont.ttf`), loaded by name through `AssetDatabase.FindAssets`. Renaming a png breaks the lookup.
- Foldout/preview state lives in `SessionState` keyed by `target.GetHashCode()`.
- Live preview button: calls `EditorPreviewTooltip`/`EditorPreviewHint`, refreshes on `EditorApplication.update` and undo/redo. The editor's `OnDisable` always destroys the preview instance (the domain reload would otherwise leave a ghost); `OnEnable` restores it via `delayCall` while `isPreviewing` is set.
- The custom switch must set `GUI.changed = true` (drives the preview refresh). Multi-edit text fields use `showMixedValue` + `ChangeCheck` (never assign `stringValue` unconditionally).
- Texture names must match the files exactly (the Add button uses `EasyTooltip_IconAdd`).
- Never change control counts mid-event (no `break` after deleting an array element): record the index and delete after the loop.
- Manager editor draws the lifecycle timeline from `TooltipManager.CurrentState`, plus pool count, rendered anchor and clamp state.
- Trigger editor sections: Prefab, Content (+ advanced auto-separated blocks), Layout, Style, Separators, Events.
