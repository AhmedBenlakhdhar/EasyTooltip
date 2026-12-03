# TooltipManager: lifecycle and state
File: `Assets/Easy Tooltip/Scripts/TooltipManager.cs` (namespace `PixeLadder.EasyTooltip`).

- Singleton `Instance`, `DontDestroyOnLoad` in play. Auto-created by `TooltipTrigger.EnsureManagerExists()` from `Resources/TooltipManager.prefab`. Statics reset at `SubsystemRegistration` (domain-reload-off safe).
- Holds the global defaults (max width 350, fade 0.2, hover delay 0.5, mouse offset (0,-20), gap 5, clamp, smartFlipping, continuous tracking, style colors, separator sprite/color/height, outline).
- `ShowTooltip(...)`: one long parameter list (content blocks, title, icon, all colors/sprites, delay, fade, trigger, targetOverride, customPrefab, mode, anchor, gap, offset, width?, continuous, clamp, flip). Adding an option means changing this signature, both call sites in `TooltipTrigger`, and the coroutines.
- State machine `TooltipState`: Idle → Delay → FadingIn → Visible → FadingOut. Shown live in the manager inspector timeline.
- Play mode: `ShowRoutine` (WaitForSeconds delay; aborts if state left Delay) → `ResizeTooltipRoutine` → position → `onTooltipShow` → `FadeIn`. Fades use `Time.unscaledTime` (work while paused).
- Edit mode (inspector preview): same build done synchronously, no fade. FollowMouse falls back to Fixed BottomLeft. Hide = `DestroyImmediate` and pool entry removed.
- One active tooltip at a time. Default instance plus `customTooltipPool` (Dictionary prefab → instance). Edit-mode instances use `HideFlags.HideAndDontSave`.
- `EnsureTooltipReady` reparents the instance to the trigger's root canvas (falls back to the first canvas).
- `HideTooltip` fires `onTooltipHide`, then `FadeOut` disables the object (hides instantly if the manager can't run coroutines).
- `HideTooltipFor(trigger)`: hides only if that trigger is pending (Delay, `pendingTrigger`) or shown (`currentTrigger`). Called from `TooltipTrigger.OnDisable`.
- Input: `ENABLE_INPUT_SYSTEM` → `Mouse.current`, else `Input.mousePosition`.

Related: [runtime-positioning](runtime-positioning.md), [runtime-layout-wrapping](runtime-layout-wrapping.md).
