# TooltipTrigger (public API)
File: `Assets/Easy Tooltip/Scripts/TooltipTrigger.cs`. `[ExecuteAlways]`, implements IPointerEnter/Exit.

- Content: customPrefab, title, content, secondaryContent (List<string>, auto-separated), icon.
- Override groups, each with a bool flag: overrideStyle, overrideSeparators, overrideLayout (mode, continuous, anchor, targetOverride, offset), overrideGap, overrideConstraints (clamp, flip), overrideSize (maxWidth), overrideTiming (hoverDelay, fadeDuration).
- Pattern: a property getter returns the local value if its flag is set (or there is no manager), else the manager default. Setters set the value AND turn the flag on. Follow this for new options.
- Without overrideLayout: FollowMouse / TopCenter. Edit-mode `ShowTooltip` maps FollowMouse to Fixed BottomCenter.
- Events: `onTooltipShow`, `onTooltipHide` (UnityEvent).
- Static `AddTooltip(GameObject, string content, title, icon)` and `AddTooltip(GameObject, List<string> blocks, ...)`. Uses `TryGetComponent`: never `??` on Unity objects.
- `OnDisable` (play mode) → `TooltipManager.HideTooltipFor(this)`, so a disabled or destroyed hovered element can't leave its tooltip up.
- `ShowTooltip()`/`HideTooltip()` are public for UnityEvents. `EditorPreviewTooltip`/`EditorHideTooltip` are `#if UNITY_EDITOR`.
- Two near-identical arg-building blocks (preview and runtime): keep them in sync.
