# Sizing and text wrapping
File: `TooltipManager.cs` (`ResizeTooltipRoutine`, edit-mode block in `ShowTooltip`, `CalculateAvailableWidthForText`, `WrapText`).

- Target max width = trigger override ?? `defaultMaxWidth`.
- `CalculateAvailableWidthForText` subtracts the horizontal padding of every `LayoutGroup` between the text and the tooltip root.
- `WrapText` manually inserts newlines word by word using `TMP_Text.GetPreferredValues` (it is not TMP auto-wrap). Splits on spaces only.
- Width = max(title preferred width + header HLG padding + icon width + spacing, each body text's preferred width), capped at max. Written to `LayoutElement.minWidth` on the root (added if missing).
- Layout rebuilt 3× (`LayoutRebuilder.ForceRebuildLayoutImmediate`; the play-mode version waits `WaitForEndOfFrame` between passes) to settle nested ContentSizeFitters. Edit mode also calls `Canvas.ForceUpdateCanvases`.
- The sizing code is duplicated in play and edit paths: change both.
