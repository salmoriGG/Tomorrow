# Tomorrow interface standard | 0.1.4 Beta

Use this template for every new game screen. It is a native Unity implementation informed by the interaction examples at https://liquidglass.onemorethink.dev/docs. It does not require a browser, network service, React or WebGL at runtime.

## Layout and hierarchy

- Compose in `HideoutHost` logical coordinates. `Display.OnGUI` scales the entire composition from a minimum 1280 by 720 canvas. Use `R` and `pointer` for drawing and input. Anchor to the live `width` and `height`; do not mix in physical pixels.
- Keep the shelter visible. Navigation uses separate floating surfaces for identity, clock, settings, navigation and vitals. Reserve the top 77 and bottom 70 units for the HUD. At minimum height the cargo strip starts at 586. Use the left side for browsing and storage, the right for the selected object. Use a centered modal and `Scrim` only when background actions must be blocked. F3 keeps the scene visible to judge changes.
- Follow `Navigation.DirectoryPanel`, `Management.Inspector`, `Display.GraphicsPanel` and `MarketPanel.MarketPanel` for lists, detail, settings and full workspaces. Use a single `Pane` per independent glass surface, 21–30 radius, 14–26 inset and 6–12 gaps. Add child controls using `Surface` with `Quiet` or `Slate` rather than sampling the full scene again. Use flat `Fill` for rules, precise grids and masks, not window backgrounds.
- Use `Label` and `Center` with Text for titles (19–24), Dim for supporting detail (12–14), Ice for the primary action with Ink text, Amber for attention and Coral for blocked actions. Explain state in words as well as color. Use the line atlas in `Symbols.cs`. Reserve room for English and translated labels. Route copy through `T`, `Assets/Resources/English.txt` and a separate `LanguagePacks/zh-CN/strings.txt` entry.
- All storage uses the workbench `CellSize`. Preserve the fine interior grid, dark item border and true rotated footprint. Never scale item hit boxes to match animated artwork.

## Controls and motion

- Reuse `Button`, `SymbolButton`, `Tabs`, `Field`, `Rail` and `SwitchGlass` in `Liquid.cs`, `Symbols.cs` and `Display.cs`. Use `Touch` on the original hit rect and `Resin` on the animated visual. Do not let hover enlargement steal input. Keep tooltips clear of the cursor.
- Assign distinct stable ids to simultaneous tab groups, sliders and switches. New root views need a distinct `FadePanel` id. Offset the visual and hit rect together by `lift`. `Fold` dismisses over 125 ms; keep it on reversible navigation, not on transactions. Commit a purchase or save once on input, never on repaint. Clear keyboard focus on exit. Animate with unscaled time, including when the clock is paused.
- Keep opacity and glass strength independent. Default values are 59% and 80%. Opacity mixes the pane tint with the underlying shelter. Glass changes frost, edge refraction, highlights and lens response. Neither hides text, selection outlines or essential controls. Keep v6 `hasGlass` migration so explicit zero values survive. Save sliders on release or when leaving dirty settings. Never reset scene quality during UI-only adjustments.

## Rendering and review

`FilmPass` refreshes the frame and quarter-width, quarter-height frost cache only on scene redraw. `Liquid.shader` uses logical coordinates, rounded signed distances and an expanded quad for shadows. In this project's IMGUI path, work in linear light and convert once for display. Do not add a second scene camera, per-control blur, GPU readback or a network-dependent skin. Reuse materials and release owned targets and atlases.

Before shipment, check both languages and both graphics backends, bright and dark backgrounds, panel edges against a visible lamp, hit testing, keyboard focus, dismissal, storage rotation and reload. Check 0%, defaults and 100% for both settings. Test in an isolated `-review` save and compare real save hashes. Report orbit duration, renderer, resolution, quality, tail time and frames over 5 ms; a cached static HUD rate is not the scene frame rate.
