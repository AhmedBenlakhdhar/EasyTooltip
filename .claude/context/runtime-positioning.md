# Positioning, flipping, clamping
File: `TooltipManager.cs`, region "Positioning Logic". Enums in `Scripts/TooltipEnums.cs`.

- `TooltipPositionMode`: FollowMouse | Fixed. `TooltipAnchor`: 12 anchors (Top/Bottom × Left/Center/Right, Left/Right × Top/Center/Bottom).
- `UpdatePosition()` forces anchorMin/Max to (0.5,0.5). FollowMouse uses pivot (0,1) and `PositionAtMouse` (mouse + manager `defaultMouseOffset` + trigger offset). Fixed uses pivot (0.5,0.5) and `CalculateFixedPosition`.
- Fixed: takes the target's (targetOverride or trigger) world corners, converts them into the tooltip parent's local space, adds half the tooltip size + gap in the anchor's direction, then adds the offset.
- Smart flip: `IsOutOfBounds` checks the corners against the parent rect, then `FlipHorizontal`/`FlipVertical` and recomputes. `CurrentRenderedAnchor` exposes the result.
- Clamp: `ClampToScreen` shifts it inside the parent (canvas) rect, accounting for pivot and scale. Sets `IsClamped`.
- Continuous tracking: `Update()` repositions each frame in FollowMouse mode.
- Gizmo: `TooltipTrigger.OnDrawGizmosSelected` draws a cyan sphere at the Fixed anchor. Keep it in sync with the anchor switch.
- `TooltipHintTrigger` has its own copy of the mouse/clamp code (no flip).
