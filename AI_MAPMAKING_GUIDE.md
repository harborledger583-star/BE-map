# Mount & Blade II: Bannerlord (v1.5.7 + War Sails) — AI World Mapmaking Guide & Pitfall Reference

> A practical engineering reference for modders and AI coding assistants remixing this open-source map or building custom Bannerlord `v1.5.7 + NavalDLC` campaign maps offline.
> **Open-Source Permission**: This European world map (`BE_Europe`) is fully open-source — **you are free to use, modify, or build derivative mods from any part of it** (please keep the third-party CC attributions listed in `ATTRIBUTION.md` where applicable).

---

## 1. What an AI / Modder Needs to Build Bannerlord World Maps

### 1.1 Core Offline Toolchain
- **Python 3.10+ Scientific Stack**: `numpy`, `scipy`, `Pillow` (plus `pyproj` / `shapely` / `rasterio` when projecting real-world GIS data).
- **Offline Bannerlord Binary SDK**: Use the open-source `bannerlord-editor-free-sdk` to read and write every engine binary cleanly offline without editor fragility:
  - `SceneObj/Main_map/terrain.bin` (`MIDX / HGHT / NRML / WGHT / PHYM`)
  - `SceneEditData/Main_map/terrain_ed.bin` (required by the Modding Kit; always keep in sync with `terrain.bin`)
  - `SceneObj/Main_map/navmesh.bin` (`NMG9` 4-mode land/naval navigation mesh)
  - `SceneObj/Main_map/flora.bin` (instanced trees, grass, and wildflowers)
  - `Assets/**/*.tpac` & `RuntimeDataCache/*.rdc` (textures, materials, and custom outer meshes)
- **C# Decompiler & Offline Cache Builder**:
  - `ilspycmd`: Decompile official `v1.5.7` / `NavalDLC` / `StoryMode` / `SandBox` DLLs whenever verifying engine logic (sandbox scenarios, quest anchors, blockade arcs, shader behavior) — never guess.
  - **Offline .NET `DistanceCaches` Builder**: Rebuilds CRC-matched `Default`, `Naval`, and `All` binary caches in ~3 seconds instead of hours of in-game baking.

### 1.2 Recommended Open-License Data Sources
- **Elevation & Bathymetry**: Copernicus DEM GLO-30 + NOAA ETOPO 2022.
- **Hydrology & Land Cover**: HydroSHEDS + ESA WorldCover 10m (`CC BY 4.0`) for realistic biome/farmland/wetland weightmaps.
- **Far-Zoom Satellite Vista**: Sentinel-2 cloudless by EOX (`CC BY-NC-SA 4.0`).
- **Historical Road Networks**: Itiner-e & DARE Roman road vectors (`CC BY 4.0`).
- **Close-Up 2K PBR Ground Materials**: Poly Haven CC0 photogrammetry textures (public domain).

### 1.3 Standard Bannerlord Map Mod Layout
```text
YourMapMod/
├── SubModule.xml                          # Clean Id, Version, DependedModules, Xmls, SubModules
├── README.md / ATTRIBUTION.md / LICENSE*  # Install steps, open-source license, dataset credits
├── AI_MAPMAKING_GUIDE.md                  # This engineering & pitfall guide
├── bin/Win64_Shipping_Client/             # Optional lightweight Harmony patch (e.g. War Sails sea coords)
├── Assets/ & AssetSources/                # .tpac packages + source PNGs for community remixing
├── RuntimeDataCache/                      # Uncompressed (flag=0) .rdc binary payloads
├── ModuleData/
│   ├── settlements.xml                    # Towns, castles, villages, hideouts, Retreat
│   ├── XSLT/                              # Wipe vanilla settlements & rebind clans/kingdoms/spawns
│   ├── DistanceCaches/                    # Fresh-CRC Default / Naval / All binary caches
│   └── Languages/                         # Optional localization & storyline prompt overrides
├── SceneObj/Main_map/                     # scene.xscene, terrain.bin, navmesh.bin, flora.bin, atmosphere.xml
└── SceneEditData/Main_map/terrain_ed.bin  # Synchronized editor terrain data
```

---

## 2. 21 Critical Mistakes to Never Make

1. **Never exceed `2,048` total non-empty terrain weight slices across the 256 terrain nodes.**
   - Direct3D 11 hard-caps `Texture2DArray` `ArraySize` at `2,048`. Exceeding it crashes immediately on map load with `rglGPU_device::create_texture_array failed at d3d_device_->CreateTexture2D! (E_INVALIDARG 0x80070057)`.
2. **Never omit the `for_terrain` flag or encode terrain layer diffuse textures as `BC7`.**
   - The engine enforces `for_terrain` on all terrain layer textures (`is_bumpmap` for normals, `is_specularmap` for speculars), square power-of-two dimensions, and compression strictly within `(DXT1, DXT5, BC4, BC5)`.
3. **Never mix up normal conventions, specular channels, or truncate 16-bit displacement PNGs.**
   - Bannerlord uses **DirectX normals (`nor_dx`, Y-down)** — OpenGL normals invert lighting. Specular `_s` layout is strictly **`R = 0, G = Gloss (1 - Roughness), B = AO`**. Never call PIL `.convert("L")` on 16-bit (`I;16`) height PNGs (it clamps to `255`); divide `np.array(..., dtype=np.float32)` by `65535.0`.
4. **Never assign a port or shipyard to a castle (`is_castle="true"`).**
   - Vanilla `castle_complex` lacks `<Location id="port"/>`; adding `port_posX`, `<Location id="port"/>`, or `building_shipyard` to any castle causes an immediate `NullReferenceException` on campaign start.
5. **Never mark an isolated portless inland lake as `Sea (18/19)`.**
   - `NavalDLC` dereferences `GetClosestEntranceToFace(face, Naval)` without null checks during pirate safe-zone checks. Mark isolated lakes as `NonNavigableRiver (22)` and guarantee **`100.00%`** of all `NAVAL` faces & pirate spawns appear in `settlements_distance_cache_Naval.bin`.
6. **Never modify `scene.xscene` or `navmesh.bin` without rebuilding all 3 `DistanceCaches`.**
   - Any 1-byte CRC32 mismatch forces slow runtime pathfinding or crashes. Pair keys must follow exact C# `NavigationCacheElement.Sort()` order (`StringId` ordinal ascending, `IsPortUsed` true before false).
7. **Never forget to wipe BOTH shader caches after terrain/layer edits.**
   - Bannerlord bakes terrain layer shaders into both the module `ShaderCache` AND `C:\ProgramData\Mount and Blade II Bannerlord\Shaders\TerrainShaders\<ModId>\`, indexed only by `layer_mask`. Stale `.sacx` files cause mismatched colored tiles.
8. **Never set `vista_blend_start = vista_blend_end = 0` or use `albedo_factor_mode="1"` on ground grass/rock.**
   - Zero blend distances stretch the 8K continental satellite texture ~74x at ground level into blur; additive mode (`1`) crushes PBR texture contrast into flat grey.
9. **Never set `use_dynamic_weather_effects="false"`.**
   - Disabling dynamic weather freezes shader weather uniforms and blankets summer Europe in snow.
10. **Never hard-step `snow_flowmap` `R` or `B` values at coastlines.**
    - Sharp pixel cliffs at coastlines interact with the GPU cubic snow curve to extrude giant blocky 90-degree snow walls.
11. **Never exceed `65,535` vertices on custom outer meshes, compress `.rdc` with LZ4, or drop TPAC `ImportSettings`.**
    - Exceeding `65,535` vertices triggers u16/u32 index mismatch crashes. Pack all custom `.rdc` files uncompressed (`flag=0`), preserve target `package/resource` GUIDs when cloning across modules, and retain both `ImportSettings` entries (`entries=2`).
12. **Never put `<body_flags>` on water buoyancy planes, and never omit `agent_only` on bridge decks.**
    - Water-height raycasts exclude `AgentOnly` and `WaterBody`, so flagged buoyancy planes cause sinking ships. Conversely, bridges need `<body_flag name="agent_only"/>` so land armies walk on the deck while fleets glide cleanly underneath.
13. **Never leave dry-land peninsula-bridging `NAVAL` faces ("dry-sailing") or cut blue river faces into Land ("land walking on rivers").**
    - Land agents (`r ~ 0.30u`) and ships (`r ~ 0.50u`) share shoreline edges while clicks prefer Land faces; sloppy shoreline faces cause ships to cross dry hills or armies to walk on water.
14. **Never delete `UnderBridge (25)` faces, leave 6-triangle center-star vertices inside bridge tunnels, or promote `Group 22` rivers that contain open bridge-slit edges.**
    - Deleting tunnel faces tears open navmesh holes; center stars and `< 2.00u` portals jam fleets; promoting open-edge `Group 22` streams breaks manifold closure.
15. **Never remove any of the 11 hardcoded `v1.5.7` StoryMode / War Sails / Backstory settlement IDs.**
    - Official DLLs hardcode: `tutorial_training_field`, `village_ES3_2`, `town_V6`, `town_V7`, `town_V8`, `town_N1`, `village_N1_2`, `town_A1`, `town_S3`, `town_ES4`, and `retirement_retreat` (keep coastal ones ported and `village_N1_2` bound to `town_N1`).
16. **Never use `water_ground` on riverbanks, apply uniform conifer scaling to broadleaf trees, or route roads on a 4-way grid.**
    - `water_ground` glows chalk-white; vanilla broadleaf trees have much larger bounding radii (uniform `0.8+` scaling spawns castle-sized trees); 4-way routing creates artificial 90-degree circuit-board roads.
17. **Never confuse North-up vs South-up image orientation or drop the trailing channel on `r16` heightmaps.**
    - `world_map_heightmap` is North-up (`row 0 = North`), while `terrain.bin`, `river_mask`, and `flowmap.dds` are South-up (`row 0 = South`). Always pass `(H, W, 1)` to `r16` TPAC texture exports, and sync `terrain_ed.bin`, all 256 `<node>` height bounds, settlements, and flora Z after any height change.
18. **Never click "Save Scene" in the Modding Kit on procedurally generated scenes.**
    - Editor saves can corrupt offline-authored `scene.xscene` and `terrain_ed.bin` layouts; keep edits reproducible in offline Python scripts.
19. **Never rely on root `bo_sphere_collider` with empty `<children />` for hideouts (or offset `gate_posX/Y` on hideouts).**
    - In `Native/AssetPackages/bodies_shared.tpac`, `bo_sphere_collider` carries baked `bf_disabled` and `bf_dont_transfer_to_physics_engine` flags on its sphere shape, while `SettlementVisual.SetSettlementLevelVisibility()` only calls `SetPhysicsState(child, true, true)` on **child** entities (never the root `StrategicEntity`). Use root `bo_hideouts` (zero disabled flags) plus a child `_bo` (`bo_barrier_sphere`, `only_collide_with_raycast`, no `<levels>` tag), and omit `gate_posX/Y` on hideouts in `settlements.xml` so `GatePosition == Position`.
20. **Audit ALL 1,165 settlement colliders for off-center town spheres, missing `only_collide_with_raycast`, and pixel-level sea-over-island triangles.**
    - Legacy town prefabs can place `bo_town` (`bo_sphere_collider`, which carries baked `bf_disabled` flags) `3-4u` off the 3D city mesh center while castle prefabs can omit `only_collide_with_raycast` and `bo_town`. Replace every settlement's depth-1 collider (towns, castles, villages, hideouts) with a centered, properly scaled `bo_barrier_sphere` (`flags=[]`, `only_collide_with_raycast`, preserving `<tag name="bo_town" />` on fortifications for siege-time disable). For small islands, never judge dry overlap from triangle vertices alone (a large sea triangle can have 3 wet corners while enclosing an entire raised island): rasterize every navigable sea face at full terrain resolution (`4097²`), flip safe island-covering faces to impassable `Group 7`, and smoothly carve any remaining coastal sliver pixels inside navigable sea faces below `water_level`.
21. **Never overwrite world-map `navmesh.bin` `face_flags` with `0x10` (must be `0xFFFFFF93`), and never put `Optional="true"` modules in `<DependedModules>`.**
    - Vanilla `SandBox` and `NavalDLC` world-map `navmesh.bin` faces use **`0xFFFFFF93`** (not `0x10`). Clearing bits `0xFFFFFF83` still passes topology checks and hover raycasts, but disables pathfinding across the entire map (`DoesPathExistBetweenFaces` and `CanPlayerNavigateToPosition` return `false` everywhere, immobilizing the player). Always assert `set(nm.face_flags) == {0xFFFFFF93}` and rebuild all 3 `DistanceCaches` after any NavMesh edit. In `SubModule.xml`, keep only hard-required official modules in `<DependedModules>` and place optional load-order dependencies (`Bannerlord.Harmony`, `StoryMode`) exclusively in `<DependedModuleMetadatas order="LoadBeforeThis" optional="true" />` so third-party launchers never auto-disable the map.

---

## 3. How to Do It Right (Proven Production Recipes)

### 3.1 Elevation, Water & Closed-Form Rivers
- **Unified Sea Level**: Set `water_exists="false"`, place the ocean visual plane and an unflagged `bo_editor_plane` (`snapped_water_body`) at **`Z = 1.000 m`**, lift inland terrain cleanly above sea level, and carve smooth coastal mouths.
- **Exact Engine River Formula**: `river_generator` computes vertex height as `max(Mean_9x9(H, R = terrain_size * params[8]) - TerrainHeightOffset, params[4])`. Carve smooth vector-spline U-channels calibrated to this formula so riverbanks never show exposed steps and mid-channels never turn into pale shoals.
- **Verify Coastal Estuaries on Heightmap First**: Check actual narrow sandbar widths (`< 1.8u`) before carving to `H ~ 0.35m` so adjacent real peninsulas next to wide mouths are never accidentally sliced.

### 3.2 Dual-Scale Visuals & D3D11-Safe 13-Layer Full-2K PBR
- **Native Distance-Based Vista Fade**: Set `vista_diffuse_blend_type="2"`, `vista_diffuse_blend_amount="0.880"`, `vista_blend_start="55.000"`, `vista_blend_end="185.000"`, and `albedo_factor_mode="2"` (MULTIPLY) color-matched to the 8K BC7 satellite vista. Close-up (`<= 55u`) renders 100% razor-sharp tiled 2K PBR; zoomed out (`>= 185u`) reveals the 8K satellite continent seamlessly.
- **Native-Spec Full-2K Terrain Textures**: Encode diffuse as `2048x2048 DXT1` (`for_terrain`), normal as `2048x2048 BC5` (`is_bumpmap, for_terrain`, DirectX `nor_dx`), specular as `512x512 DXT1` (`is_specularmap, for_terrain`, `R=0/G=Gloss/B=AO`), and height as `1024x1024 BC4` (`for_terrain`).
- **True Macro Anti-Tiling & Height-Blended Edges**: Because `bigdetailmap_scale` acts as a divisor in the shader, use `bigdetailmap_mode="2"` with `scale = 14.0..18.0`. Enable `use_transparency_of_ground_slope="true"` on cobblestone highways, dirt trails, pebbles, and rock cliffs so stones poke naturally through grass, but keep it `"false"` on plowed farmland to avoid striped grass-in-furrow artifacts.
- **Stay Safely Under the 2,048 D3D11 Slice Cap**: In `pbr_terrain.rs`, layer `L0` automatically receives all remaining weight while consuming **0** array slices. Fold primary meadow grass into `L0`, zero out open-ocean nodes for `L1..L12`, trim invisible micro-noise, and apply exact top-down Porter-Duff inversion `w_k = f_k / sum(f_0..f_k)` on a continuous `4097x4097` grid for zero seams (`seamW = 0.0`) and `< 1,800 / 2,048` slices. Register `<variable layer="k" value="8" />` and exact `layer_is_used_mask_*` across all 256 `<node>` entries.

### 3.3 Continuous 4-Season Weather, Historical Roads & Scaled Flora
- **Smooth `1024x1024` Snow Flowmap**: Keep `R` smooth across coastlines and feather `B = 255` several units offshore; verify summer (`0%`) through deep winter using the exact GPU cubic snow curve.
- **Organic 2-Tier Road Networks**: Route on a `>= 16`-direction land + bridge graph with two-stage trunk sharing (MST backbone discount before secondary branches) plus organic dry-land S-splines so roads stay off water and cross 100% of bridges.
- **Per-Species Flora Scaling**: Match vanilla scale ranges per species (`0.13..0.32` for broadleaf trees vs `0.62..1.14` for pines), clear water/bridges/roads/village prop rings, and add short-range zero-shadow wildflowers for lush close-ups at zero far-zoom FPS cost.

### 3.4 Watertight 4-Mode NavMesh, Bridges & Buoyancy Physics
- **Strict 4-Mode Verification**: Verify exact point-in-polygon (PIP) connectivity for `Default` (bridged landmasses), `NoBridge` (rivers block wading), `Naval` (exact ported sea basins with watersheds locked to `Group 22`), and `All` (single connected world), with all 7 manifold checks at `0` and face count `< 125,000`.
- **Zero Dry-Sailing + Zero Land-on-River**:
  - Subdivide mixed wet/dry quads and shoreline edges while hard-locking new internal `NAVAL` edges `>= 2.05u`;
  - Flip dry peninsula-bridging `NAVAL` faces using strict interior barycentric sampling, global `NAVAL` BFS connectivity checks, and an `O(1)` Union-Find `NoBridge` guard (falling back to impassable `Group 7` cliff if walkable land would merge two gated river-separated pockets);
  - Snap `River (11)` boundary vertices to the dry bank outside visible water (zero land-on-river) and `Sea (18)` boundary vertices to the wet waterline `H < 0.985m` (clean coasts), maintaining `>= 2.00u` on every `NAVAL` portal edge.
- **Double-Deck Bridges & OBB-Verified Buoyancy**: Use high-clearance open wooden bridges with `agent_only` physics; align tight `Bridge (17)` ribbons strictly inside physical decks, de-star `UnderBridge (25)` tunnels with optimal `O(N^3)` DP triangulation (zero shared edges with `Bridge 17`), and run an exact OBB coverage check on the final navmesh to add poke-free `bo_editor_plane` strips under every elevated river face (`0` sinking ships, `0` land/bridge pokes).

### 3.5 Campaign Compatibility & Pre-Release Audit Checklist
- **Vanilla Campaign & War Sails Parity**: Keep all 9 kingdoms landed with both port and inland towns, all 82 noble clans landed, 100% valid XSLT home bindings, valid bandit hideout cultures, balanced ~50:50 port/land towns for caravans, and `BlockadePositionScript` arcs on every port town.
- **Pre-Release Automated Checks**: (1) 7/7 zero navmesh manifold errors & 4-mode connectivity; (2) D3D11 weight slices `<= 1,950` & all terrain textures `for_terrain` + valid DXT/BC format; (3) all 3 `DistanceCaches` pass literal C# `Deserialize()` with `100%` Naval coverage; (4) all `.rdc` uncompressed (`flag=0`) with zero orphan files; (5) both module & `ProgramData` shader caches wiped; (6) standard 2-level ZIP root `<ModId>/SubModule.xml`.

---

## 4. Open-Source Reuse & Remixing
This map is released openly for free play and derivative modding. You may freely use, adapt, or remix any part of the map in your own Bannerlord projects — simply retain the open-data attributions in `ATTRIBUTION.md` for any retained third-party CC datasets.
