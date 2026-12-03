# Core prefabs and sprites
- `Assets/Easy Tooltip/Resources/TooltipManager.prefab`: the global config users edit. Must stay in Resources under this exact name (loaded with `Resources.Load("TooltipManager")`).
- `Prefabs/Tooltip.prefab` (default view, wired to `Tooltip` refs), `TextBlock.prefab` (pooled secondary text), `Separator.prefab` (pooled divider image), `TooltipHint.prefab`.
- `Sprites/`: `pixel-frame.png` (outline frame, since commit 86fcae1), `TooltipTrigger Icon.png` (component icon).
- Edit prefabs in Unity, not by hand-editing YAML, unless it is a trivial value change. Keep `.meta` GUIDs intact.
