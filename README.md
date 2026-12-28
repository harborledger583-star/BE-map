# BE Europe (`v2.9.5`) — Open-Source European World Map for Mount & Blade II: Bannerlord + War Sails

**[English](README.md) | [简体中文](README_ZH.md) | [AI Mapmaking & Pitfall Guide (EN)](AI_MAPMAKING_GUIDE.md) | [AI 作图避坑指南 (中文)](AI_MAPMAKING_GUIDE_ZH.md)**

![BE Europe v2.9.5 Cover](docs/images/cover.png)

An **open-source `1856 × 1856` European campaign world map** for *Mount & Blade II: Bannerlord* (**`v1.5.7` + War Sails `NavalDLC`**, with a lightweight drop-in compatibility patch for **`v1.4.8` + War Sails `v1.2.8`**).

> **Open-Source & Free Remix Notice**: This map is released openly — **you are free to use, modify, integrate, or create derivative mods from any part of it** (for non-commercial use; please retain the open-data credits in [ATTRIBUTION.md](ATTRIBUTION.md)).
> We also included a dedicated **[AI Mapmaking & 20-Pitfalls Engineering Guide](AI_MAPMAKING_GUIDE.md)** ([中文版](AI_MAPMAKING_GUIDE_ZH.md)) for modders and AI coding assistants building or remixing Bannerlord world maps.

---

## Download (GitHub Releases)

> Because compiled Bannerlord terrain/texture binaries exceed GitHub's 100 MB per-file Git limit, the complete playable map packages are hosted under **[Releases (`v2.9.5`)](../../releases/latest)**!

| Package | Target Game Version | Edition | Size | Description |
|---|---|---|---|---|
| `BE_Europe_OpenSource_v2.9.5_Vanilla9Kingdoms.zip` | **v1.5.7** + War Sails (`v1.3.7`) | **English** (`BE_Europe_OpenSource`) | ~534 MB | Complete playable European world map + EN AI Mapmaking Guide |
| `BE_Europe_Play_v2.9.5_CN.zip` | **v1.5.7** + War Sails (`v1.3.7`) | **Simplified Chinese** (`BE_Europe_Play`) | ~534 MB | Complete map + 2,330 CN settlement names + 98 storyline prompts + CN AI Guide |
| `BE_Europe_Play_v2.9.5_1.4.8_CN.zip` | **v1.4.8** + War Sails (`v1.2.8`) | **Simplified Chinese Standalone** (`BE_Europe_Play`) | ~534 MB | Standalone complete package for `v1.4.8` (no base archive required) |
| `BE_Europe_OpenSource_v2.9.5_1.4.8_CompatPatch_EN.zip` | **v1.4.8** + War Sails (`v1.2.8`) | **English Drop-In Patch** | ~9 KB | Extract over `BE_Europe_OpenSource` for `v1.4.8` compatibility |

---

## What's New in `v2.9.5`
- **Full 1,165/1,165 Settlement Click & Entry Overhaul (Towns + Castles + Villages + Hideouts)**: Replaced all legacy off-center/disabled `bo_sphere_collider` depth-1 colliders (`130` towns where `81` major cities had spheres shifted `3.2-4.0u` off the city model, `53` castles missing `only_collide_with_raycast` & `bo_town`, `84` castles & `461` villages on `bo_sphere_collider`, plus `296` hideouts + `1` Retreat) with centered, zero-disabled-flag `bo_barrier_sphere` (`only_collide_with_raycast`, preserving `bo_town` siege behavior on fortifications and double-layer `bo_hideouts` + `_bo` on all 296 hideouts including the StoryMode tutorial & Radagos hideouts).
- **Zero Ship-Through-Island & Zero Coastal Hovering**: Full `4097²` pixel-level rasterization across every sea NavMesh triangle flipped `306` island-covering sea faces (including Guernsey between Barfleur & Bertheaume) + `1,074` tiny uninhabited reef faces (`<=15` faces, `0` settlements, e.g. Jersey) to impassable `Group 7` rock, smoothly carved `29,262` residual shoreline dry pixels strictly inside remaining navigable sea faces below `water_level (0.98m)` (`0` dry sea pixels remaining), and clamped sea NavMesh vertex Z below waterline — all `183` ports & `17` War Sails sea coordinates 100% connected.
- **Includes All v2.9.3–v2.9.4 Improvements**: Slimmed river network (`268` active double-deck bridges), smoothed Dardanelles coastline near Atikhisar Castle, vanilla hideout `GatePosition == Position`, and fresh-CRC `DistanceCaches` (`Default` / `Naval` / `All`).

## Key Features (`v2.9.5`)

- **8K Satellite Far-Zoom × 13-Layer Full-2K PBR Close-Up**: Native distance-based terrain vista fade (`55..185u`) seamlessly transitions from an `8192×8192 BC7` Sentinel-2 European satellite continent down to 13 layers of crisp `2048² DXT1/BC5` CC0 photogrammetry PBR ground textures (safely capped at `1,792 / 2,048` D3D11 weight slices).
- **1,165 European Settlements × Vanilla 9 Kingdoms**: Covers Europe, Britain, Scandinavia, North Africa, Anatolia, and the Levant with `130` towns, `137` castles, `601` villages, `296` hideouts, and `1` Retreat — mapped cleanly onto all 9 vanilla kingdoms and 82 noble clans with zero enclaves.
- **2-Tier Historical European Roads × WorldCover Ecology**: Combines **Itiner-e** & **DARE** Roman road corridors into cobblestone highways linking all 130 towns + dirt trails connecting castles, villages, and bridges, alongside ESA WorldCover-driven farmland, delta wetlands, river pebbles, and `257,312` properly scaled multi-species trees.
- **Watertight Inland Waterways × 268 Double-Deck Bridges × Bosphorus Crossing**:
  - Eliminated dry-sailing riverbanks across Europe (`0.56%` ship dry-touch rate, `6` carved coastal estuaries, `8` unlocked coastal river bays, `5,556` OBB-verified elevated buoyancy strips with `0` sinking ships).
  - All `268` high-clearance wooden bridges support true dual-layer navigation (armies cross above, war fleets sail underneath), including the **Bosphorus double-deck sea bridge** (Constantinople ↔ Nicaea) and the open **Cilician Gates** linking Europe, Anatolia, and North Africa while keeping the Black Sea ↔ Mediterranean open to ships.
- **Continuous 4-Season Weather & Full Mode Compatibility**: `1024×1024` seamless snow/rain climate map (`0%` summer → `58.9%` deep winter with north-south climate zones), `183` wet ports (`62` port towns with blockade arcs + `121` village ports, `0` castle ports), `176` pirate spawns, and cross-version `BE.Europe.NavalStorylinePatch.dll` (zero mandatory third-party dependencies; `Bannerlord.Harmony` is optional).

---

## Screenshots

| 9 Vanilla Kingdoms Across Europe | Close-Up 2K PBR Roads, Farmland & Forests |
|---|---|
| ![9 Kingdoms](docs/images/01_kingdoms.jpg) | ![Venice Close-Up](docs/images/02_venice_pbr.jpg) |

| Iberia, Gibraltar & North Africa | Hamburg River Estuary & Inland Sailing |
|---|---|
| ![Iberia & North Africa](docs/images/03_iberia_africa.jpg) | ![Hamburg Rivers](docs/images/04_hamburg_rivers.jpg) |

| Constantinople & Bosphorus Double-Deck Bridge | Continuous 4-Season Winter Snow (Central Europe) |
|---|---|
| ![Bosphorus Bridge](docs/images/05_bosphorus_bridge.jpg) | ![Winter Seasons](docs/images/06_winter_seasons.jpg) |

---

## Installation

### Bannerlord `v1.5.7` + War Sails (`v1.3.7`)
1. Download either `BE_Europe_OpenSource_v2.9.5_Vanilla9Kingdoms.zip` (EN) or `BE_Europe_Play_v2.9.5_CN.zip` (CN) from **[Releases](../../releases/latest)**.
2. Extract directly into `Mount & Blade II Bannerlord/Modules/` so that `Modules/<ModId>/SubModule.xml` exists.
3. In the launcher, enable the mod **below all official modules** (`Native`, `SandBoxCore`, `Sandbox`, `CustomBattle`, `StoryMode`, `NavalDLC`).
4. Start a **new campaign** (first load compiles terrain shaders; subsequent loads are instant).

### Bannerlord `v1.4.8` + War Sails (`v1.2.8`)
- **Simplified Chinese Players**: Download the standalone **`BE_Europe_Play_v2.9.5_1.4.8_CN.zip`** from **[Releases](../../releases/latest)**, extract directly into `Modules/`, enable below all official modules, and start a new campaign (no base archive needed).
- **English Players**: Extract `BE_Europe_OpenSource_v2.9.5_Vanilla9Kingdoms.zip` into `Modules/`, then extract the `~9 KB` `BE_Europe_OpenSource_v2.9.5_1.4.8_CompatPatch_EN.zip` over it and choose **Overwrite**.
- All map binaries (`terrain.bin`, `navmesh.bin`, `flora.bin`, `scene.xscene`, and all 3 `DistanceCaches`) are verified byte-format-identical between `v1.4.8` and `v1.5.7`; the `v1.4.8` build aligns `SubModule.xml` to `v1.4.8` / `NavalDLC v1.2.8` and ships a reflection-hardened cross-version `BE.Europe.NavalStorylinePatch.dll`.
- Clear any old shader cache under `C:\ProgramData\Mount and Blade II Bannerlord\Shaders\TerrainShaders\<ModId>\` before starting a new campaign.

---

## Repository Contents

- `AI_MAPMAKING_GUIDE.md` / `AI_MAPMAKING_GUIDE_ZH.md` — Complete Bannerlord world mapmaking & 20-pitfall guide for human & AI developers.
- `src/NavalStorylinePatch/` — MIT-licensed cross-version (`v1.4.8` / `v1.5.7`) C# source for remapping War Sails storyline sea coordinates onto European waters.
- `modules/` — Complete `SubModule.xml` (`v1.5.7` & `v1.4.8`), `settlements.xml` (1,165 settlements), `XSLT/` vanilla rebinding transforms, and Simplified Chinese localization XMLs (`2,330` names + `98` storyline prompt overrides).
- `ATTRIBUTION.md`, `LICENSE_CODE_MIT.txt`, `LICENSE_ASSETS_CC_BY_SA_4.0.md` — Open-source licenses and dataset attributions.
