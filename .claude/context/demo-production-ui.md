# Production UI demo (3 themes)
Folder: `Assets/Easy Tooltip/Demos/ProductionUIDemo/`. Scene `EasyTooltip_ProductionUIDemoScene.unity`.

- Themes: Fantasy, Sci-fi, Tactical. Each has a tooltip, hint and text-block prefab in `Prefabs/` and bg/hover/quest/start/unequip sounds in `Sounds/`.
- Demo scripts must support both input systems (`#if ENABLE_INPUT_SYSTEM`, like the core) and compile warning-free.
- Scripts (`Scripts/`): `InventoryTooltipPopulator` (adds tooltips to 6 slots from code with full overrides — the reference API usage), `LeftClickTrigger.onLeftClick` / `RightClickTrigger.onRightClick` (click → UnityEvent), `MouseParallax` (material `_PivotDepth`/`_LightIntensity`), `TransformMouseParallax`, `DrawLineBetweenTransforms`, `SciFiTerminal` (typewriter/cipher terminal text), `ThemeTransitionController` (see [demo-transitions-shaders](demo-transitions-shaders.md)).
- `TooltipScreenshot.prefab` is used for store screenshots.
