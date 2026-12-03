# Easy Tooltip (Unity Asset Store package)

A tooltip system for Unity uGUI + TextMeshPro by PixeLadder (namespace `PixeLadder.EasyTooltip`). Unity 6000.5, URP (demos only), Input System + legacy input.
Flow: `TooltipTrigger` (on a UI element) → `TooltipManager` singleton (auto-created from Resources; delay, fade, pooling, sizing, positioning) → `Tooltip` view prefab. `TooltipHintTrigger` is a separate, lightweight cursor hint.

## Hard rules
- NEVER add agent/notes/context files under `Assets/Easy Tooltip/`. It is the published store package.
- Context files live in `.claude/context/`. Read only the ones your task needs (index below).
- When you change a part, update its context file in the same session (keep each under ~30 lines, facts only). Add a new small file plus an index line for a new area. Keep this master short.
- Keep `.meta` files and GUIDs intact. Don't commit material re-serialization churn unless intended.
- Also record durable decisions and lessons in claude-mem (`save_memory`, project "Easy Tooltip").

## Context index (`.claude/context/`)
| File | Covers |
|---|---|
| runtime-manager.md | TooltipManager singleton, defaults, show/hide flow, states, fades, pooling, edit-mode preview path |
| runtime-positioning.md | FollowMouse/Fixed, 12 anchors, flip, clamp, gap/offset, gizmo |
| runtime-layout-wrapping.md | Max width, manual word wrap, LayoutElement, rebuild passes |
| runtime-tooltip-view.md | `Tooltip.cs`: prefab refs, SetContent/SetStyle, text/separator pool |
| runtime-trigger-api.md | `TooltipTrigger`: fields, override-flag pattern, AddTooltip, events |
| runtime-hint-trigger.md | `TooltipHintTrigger`: decoupled hints, static pool |
| editor-inspectors.md | The 3 custom inspectors, preview button, editor graphics |
| prefabs-resources.md | Core prefabs, Resources/TooltipManager, sprites |
| demo-production-ui.md | 3-theme production demo scene and scripts |
| demo-transitions-shaders.md | Theme transition controller, shaders, materials |
| demo-sandbox-menu.md | Sandbox demo, main menu, scene loader |
| release-store.md | Readmes, docs, versions, notices, WebGL build |
| project-setup.md | Unity/packages, assemblies, root Assets extras |
