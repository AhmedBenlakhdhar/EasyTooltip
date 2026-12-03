# TooltipHintTrigger (secondary hints)
File: `Assets/Easy Tooltip/Scripts/TooltipHintTrigger.cs`. Default prefab: `Prefabs/TooltipHint.prefab`.

- Independent of TooltipManager, so it can show at the same time as a main tooltip (e.g. "[RMB] Equip").
- Fields: hintPrefab (needs TMP text; CanvasGroup is added if missing), hintText, mouseOffset (0,-30), fadeDuration 0.15.
- Static pool `Dictionary<prefab, List<GameObject>>`, cleared at SubsystemRegistration.
- Follows the mouse every frame while hovered (pivot 0,1), clamps, `SetAsLastSibling`. No delay, no flip.
- Each trigger holds `activeHint` only while showing or fading out; `ReleaseHint()` deactivates it and clears the reference, so pooled hints are never driven by two triggers. Pool null entries are pruned.
- OnDisable releases instantly (no coroutines). Edit preview places it at the trigger's bottom-left corner plus offset.
- Inspector: `Scripts/Editor/TooltipHintTriggerEditor.cs` (see [editor-inspectors](editor-inspectors.md)).
