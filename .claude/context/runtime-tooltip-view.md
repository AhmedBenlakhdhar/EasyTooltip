# Tooltip view component
File: `Assets/Easy Tooltip/Scripts/Tooltip.cs` (requires `CanvasGroup`). Sits on the tooltip prefabs.

- Serialized refs: headerContainer, titleField, iconField, bodyContainer, mainContentField, textBlockPrefab, separatorPrefab, panelBackground, headerBackground, bodyBackground, outlineImage. `titleField`/`iconField`/`mainContentField` are public (the manager reads them).
- `SetContent`: hides title/icon/header if empty. Block 0 goes to mainContentField. Blocks 1..n come from an in-place pool of text blocks, with a separator before each (`SetAsLastSibling` keeps order in the VerticalLayoutGroup). Separator height is forced through `LayoutElement` min/preferred height plus sizeDelta.
- `SetStyle`: header/body backgrounds active only if sprite != null or alpha > 0. Outline toggled and tinted.
- `GetActiveTextElements()`: main + active pooled texts (used for wrapping).
- Custom prefabs must keep this component and its refs. Missing refs are null-guarded.
