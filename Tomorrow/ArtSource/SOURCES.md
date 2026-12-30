# Shelter surface sources

All photoscanned sets below are Poly Haven assets, CC0 1.0. https://polyhaven.com/license
The 1K JPG diffuse, OpenGL normal, and AO/roughness/metallic maps were obtained from the Poly Haven asset API and verified against its MD5 records. PackSurfaces.py processes them into two tiled atlases with a wrap gutter. Equipment markings were designed for Tomorrow. No content was taken from other installed games.

- https://polyhaven.com/a/rusty_painted_metal
- https://polyhaven.com/a/metal_plate_02
- https://polyhaven.com/a/concrete_floor_worn_02
- https://polyhaven.com/a/concrete_wall_004
- https://polyhaven.com/a/wood_table_worn
- https://polyhaven.com/a/denim_fabric
- https://polyhaven.com/a/rusty_metal_02
- https://polyhaven.com/a/blue_metal_plate

Run `python Tomorrow/ArtSource/PackSurfaces.py` with Pillow and NumPy on Windows to regenerate the atlases. Keep artwork in this directory outside Assets to avoid duplicate imports.

## Fittings and wear

Run `SalvageSource.py` and then `AssembleSalvage.py` with NumPy and Pillow. The source inventory contains 15 glTF models and 16 material sets (Poly Haven, CC0). The foundry atlas reserves an extra material for speaker cones. Packed color includes occlusion; finish maps store normal XY, roughness and metallic. These source links match the order of the packed records.

- https://polyhaven.com/a/portable_generator
- https://polyhaven.com/a/bench_vice_01
- https://polyhaven.com/a/industrial_microscope
- https://polyhaven.com/a/medical_box
- https://polyhaven.com/a/metal_toolbox
- https://polyhaven.com/a/adjustable_wrench
- https://polyhaven.com/a/pliers
- https://polyhaven.com/a/old_gas_mask
- https://polyhaven.com/a/circuit_board
- https://polyhaven.com/a/metal_jerrycan_green
- https://polyhaven.com/a/power_box_01
- https://polyhaven.com/a/old_military_crate
- https://polyhaven.com/a/boombox
- https://polyhaven.com/a/rubber_boots
- https://polyhaven.com/a/bleach_bottle
- https://polyhaven.com/a/green_metal_rust
- https://polyhaven.com/a/weathered_pvc_tank
- https://polyhaven.com/a/brown_leather
- https://polyhaven.com/a/concrete_moss
- https://polyhaven.com/a/dirty_concrete
- https://polyhaven.com/a/cracked_concrete_wall
- https://polyhaven.com/a/stained_pine
- https://polyhaven.com/a/rusty_metal_05
- https://polyhaven.com/a/denim_fabric_04
- https://polyhaven.com/a/concrete_debris
- https://polyhaven.com/a/chipped_concrete
- https://polyhaven.com/a/dirty_tiles
- https://polyhaven.com/a/worn_concrete_floor
- https://polyhaven.com/a/brown_mud_dry
- https://polyhaven.com/a/weathered_brown_planks
- https://polyhaven.com/a/corrugated_iron_02

## World

Natural Earth, public domain, 1:50m physical land, lakes and rivers. https://www.naturalearthdata.com/downloads/50m-physical-vectors/ . Keep archives in Geography and regenerate Earth.bytes with Atlas.py. The 0.1.9 grid uses Geo/cover.png and the IGBP palette (NASA NEO MCD12C1_T1), Geo/Elevation.grd (GMT earth_relief_10m_p, SHA-256 bf61348f617ae6c3d6df4f71192362f6eae6861eccabaa0c0334bf3686de8ec9), Geo/LegacySites.bin (original fictional sites), NumPy, Pillow and h5py. Do not use the incomplete alternate download Geo/Relief.grd. Elevation is a regional sample. Relief, site locations, terrain interpretation and travel paths are game approximations.

Geology.py reduces USGS OFR 2005-1294 via ArcGIS item c5c5624f3e124bd89fd512517b32b24e (Ore/ore0.json through ore3.json, OBJECTID sorted pages of 900), Global Energy Monitor GOGET March 2026 and GCMT August 2026 into a sparse tile table. GEM map inputs: https://publicgemdata.nyc3.cdn.digitaloceanspaces.com/interim_maps/goget_map_2026-03.geojson and https://publicgemdata.nyc3.cdn.digitaloceanspaces.com/Current_maps/gcmt-smp/gcmt-smp_map_2026-08.geojson (Ore/oil and Ore/coal). Estimated associations are separate from reported commodities. See Distribution/WorldData.txt for player-facing attribution and data limitations. Weather uses the optional NOAA METAR cache, never player coordinates.

## Market

The 0.1.13 selection is the project-supplied Tomorrow-2400.csv, not the entire item or brand directory. Exchange.py reads its source-line references in the supplied bilingual list and requires exact names and IDs. The first listed manufacturer is the example maker. Only the historical footprint columns in RetiredMarket/English.tsv are used to preserve saved inventory dimensions. Do not run the retired scripts. House.tsv and the corresponding zh-CN data supply seven existing non-selection utility goods. The bilingual tables have identical identities.

Rebuild from the project root with `python Tomorrow/ArtSource/Exchange.py`, then `node Tomorrow/ArtSource/ExchangeModels.cjs 001*/*.html`. The latter checks the supplied geometry file's digest before processing local geometry with the Three.js installation in Tools/Catalog. In addition to the revised source forms, FormKit, LargeForms, Specials and FinishForms supply new modeled components and silhouettes. No source labels, display stands or original web UI are imported. StockMesh applies deterministic geometry, surface and finish changes at runtime. Check Coverage.tsv and compare the complete Props key set with the generated catalog before packaging. Keep the functional Handmade assets alongside the external geometry.

Departments.tsv, Profiles.txt and SelectedFits.txt contain game estimates and classification rules, not vendor feeds. Anchors are approximate US-dollar-scale GP values per representative purchase unit, not financial guidance. Rare collectibles, industrial programs and unique objects use illustrative values. Exchange adds bounded sector, group, product and individual noise every five seconds. The quoted GP value is recorded on delivery; sandbox checkout is free.

## Model corrections within 0.1.13

Silhouettes.txt is an explicit, unique list of source IDs per geometry key. Exchange.py applies it after the existing price calculation, so an art-only revision does not reprice the catalog. Compare selection IDs, utility aliases, footprints and cents with the previous table. Preserve case: monitor and Monitor are distinct. No new external assets were used.

ExchangeModels.cjs asks FormKit for a revision before using the old source form. Refit.cjs supplies turned profiles, lofts, cut plates and local group transforms. WorkshopForms, HomeForms, Produce, Transit, Wardrobe and Everyday supply the replacements. The old FinishForms child indices apply only to unreplaced roots. Compare keys and lengths after baking. Inspect two angles, check mechanical axes for squashing, and check the applied SKU rather than the department mapping. Reviews/Refit113.png shows fixed-angle mesh samples.

## Curated 365 catalog (local development)

Edition.txt is the complete inclusion list, not a supplement. Its two blank-line-separated blocks hold 336 core and 29 special SKUs, respectively. Leading zeroes and H prefixes matter. An optional :form replaces only the geometry after reference pricing. The 14 functional items belong to the first block. The choices reflect familiarity, usefulness in the shelter, visual distinction and coverage, not measured popularity. Edition.tsv is the bilingual review export, not a runtime resource. The 2,400-row source archive and House tables remain inputs only.

Run the two rebuild commands above. For a staged bake pass a directory after the HTML argument. Bench, Curios and Essentials run ahead of the previous library. ContactBake shades recesses from 16 directions before packing. Avoid random anisotropic distortion of rigid models. Validate the exact union of lower-case catalog forms and StationKit.Loose dependencies (including conditional branches); firstAid is station-only. Remove obsolete pairs of .bytes and .bytes.meta only after validating that union. Keep the original GUIDs of surviving models. The 15 capitalized forms are built in Unity. Reviews/Edition365.png and Reviews/Special29.png are mesh previews without the gameplay shader; captions are external to the models.

## Interaction audio

Foley.cs synthesizes original non-musical interaction sounds from short noise bursts, damped resonances, mechanical transients and sweeps at 44.1 kHz. SoundDesk creates mono Unity clips on demand and varies their playback pitch. No external samples, recordings, background music or online services are used.

## New Star opening

Original monochrome line art, screentones and environmental effects for the supplied Tomorrow setting. The ledger, three bowls, cooking lesson and lost transmission are dramatizations. There is no imported illustration, recorded dialogue, music or generated likeness. Rebuild under Tomorrow/ArtSource/Opening with Python, Pillow and NumPy: run Ink.py (the family portrait), Pages.py (the other pages and contact sheet), then Track.py (24 kHz mono foley). Preserve the Unity texture metadata. The game reads the pages and Ash.wav directly; it does not decode the review movie.

Reel.txt columns: page, seconds, chapter, speaker, initial and final zoom percentages, horizontal and vertical focus percentages from the top left. Keep story01 through story38 in English.txt and the external zh-CN strings in sync. Print.py verifies the cue sheet and font widths with the installed Windows fonts. Supply the local FFmpeg executable as the first argument to render Reviews/Tomorrow-Prologue-zh-CN.mp4 with NVENC. The review export uses the same cuts, caption timings and sound bed, not the interactive controls. Recheck the separate reveal timings in Opening.cs and Print.py when editing cuts.

### New Star: detailed stable cut

The original long cut remains the default for the three Beta drawing and sound scripts. For the short cut run `python -B Tomorrow/ArtSource/Opening/Pages.py --fine` from the workspace root, not Ink.py. This produces the complete set of 32 high-resolution illustrations in ArtSource/Opening/Plates, including the group portrait, and the contact sheet Reviews/NewStar.jpg. Etching.py draws the expressions, scars, material folds, seams, light and hair. Weathering.py details the shelter hardware, everyday objects, ash damage, settlements and orbital machinery. These drawings are original.

Create the pitch-preserving track with `ffmpeg -i Tomorrow/Assets/Resources/Opening/Ash.wav -af atempo=1.5,apad,atrim=duration=174 -c:a pcm_s16le Tomorrow/ArtSource/Opening/Plates/Ash.wav`. Use the full path to the local encoder and choose a new output or explicitly regenerate the existing derivative. Do not alter the 261-second Beta track. Run `python -B Tomorrow/ArtSource/Opening/Print.py --fine <ffmpeg.exe>` for Reviews/Tomorrow-NewStar-zh-CN.mp4. The 5,000,000-byte limit applies to this review movie, not the editable plates.

Use Build.cmd (also called by Release.cmd) for Windows players. A stable x.y.z build needs Python 3 and the finished Plates folder, not Pillow, NumPy or FFmpeg. StageOpening.py builds an isolated project with the same metadata and cue sheet but different image and audio data, and removes its temporary copy on exit. Direct Editor Play uses the checked-in Beta art, so do not use it for stable visual approval. Playback advances the original cue clock at 1.5x while audio, seeking and the visible counter use real elapsed seconds. The stable seen marker is opening.newstar.seen, separate from opening.seen.

## Packed sizes (0.1.15 Beta)

Footprints.txt is authoritative for the 365 active SKUs, including H-prefixed house goods. Each row lists width x height followed by the exact catalog keys. Exchange.py checks complete coverage, uniqueness, range and the Leica M3 anchor before writing Market.txt and the bilingual Edition.tsv. Regenerate with python -B Tomorrow/ArtSource/Exchange.py from the workspace root. The previous dimensions above are archival, not the current size rule.

These are gameplay bands for typical packed extents, not measured dimensions or a universal centimeters-per-cell scale. A pocket object starts at 1x1; the Leica with its lens is 2x2. Tools keep long profiles, soft goods can fold or roll, and large freight is compressed to at most eight cells per axis. Rotation exchanges the axes. The case exterior is 7x6 and its usable space is still 6x6. The 32x40 shared warehouse, tank footprints, mounted attachments, facility placement and world scale are independent.
