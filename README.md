# Tomorrow · 0.2.1 Beta

Tomorrow is a Unity survival RPG set on the first morning of Earth's reconstruction. Manage an underground shelter, trace a missing transmission through eight assignments and risk a trip across a hex map to bring supplies home.

[Windows releases](https://github.com/salmoriGG/Tomorrow-Releases/releases) · [License](LICENSE) · [Asset provenance](Tomorrow/ArtSource/SOURCES.md)

## Personal, non-commercial use only

This is a **source-available** project, not an OSI-approved open-source license. Individuals may study, run and modify the code for personal non-commercial use. Commercial use and closed-source redistribution are prohibited. If you redistribute, do so free of charge, include complete corresponding source, credit the original authors, mark changes and keep the same license. Read [LICENSE](LICENSE) for the full terms. The code license does not grant rights to the game's name, art, narrative, audio or third-party materials.

## Source map

- `Tomorrow/Assets/Game` — C# simulation, inventory, v1–v9 migration, utility graph, weather, expeditions and updates.
- `Tomorrow/Assets/Unity` — shelter rendering, model builders, interactive map, glass UI, controls, sound and comic player.
- `Tomorrow/Assets/Resources` — shaders, shared HLSL and text tables. `Tomorrow/LanguagePacks` contains the Chinese localization.
- `Tomorrow/ArtSource` — Python and Node.js generation tools, packed sizes and catalog tables. The original HTML geometry source is in `001总物品`. The root Python scripts document historical catalog processing; some require intermediate data that is not part of this snapshot.
- `Tomorrow/Distribution` — Windows installer, update packaging, stable-cut staging and world-data notices.
- `Tests` — regression scripts. Run from the workspace root, not from the Unity project directory. The integration checks also expect local assets, scratch directories or historical save fixtures; personal saves are not distributed.

## Working with the code

Use Unity 6000.7.1f1 LTS with Windows x64 support. The Unity project is under `Tomorrow/`, with `Assets/Scenes/Hideout.unity` as the entry scene. To compile the engine-independent gameplay scripts without the editor, run this from the repository root in PowerShell 7:

```powershell
Add-Type -Path (Get-ChildItem Tomorrow/Assets/Game/*.cs).FullName
[Tomorrow.Catalog]::Load([IO.File]::ReadAllText('Tomorrow/Assets/Resources/Market.txt'), '')
if ([Tomorrow.Catalog]::All.Count -ne 365) { throw 'Catalog mismatch' }
```

This is a **code snapshot**, not a standalone asset bundle. Binary textures, meshes, world rasters, illustrated plates, recordings, review renders, third-party tools and caches are not included. A fully playable editor session or player build requires matching resources. See `Tomorrow/ArtSource/SOURCES.md` and `Tomorrow/Distribution/WorldData.txt` for inputs, licensing and generation steps. Geometry generation uses `npm ci --prefix Tools/Catalog` with Node.js and Three.js. Python generators use Pillow, NumPy and, for terrain, h5py. `Tomorrow/Build.cmd` builds a provisioned Windows project; `Tomorrow/Release.cmd` additionally requires NSIS 3.13 at `Tools/nsis-3.13`. The linked Windows installer is the ready-to-play distribution.

## Playing

Press **T** or select the shelter door. Locate an objective, check energy and hydration, and extract before your turns run out. Returning players should back up saves before upgrading. The game writes v9 separately from older formats; older builds cannot load v9 progress.
