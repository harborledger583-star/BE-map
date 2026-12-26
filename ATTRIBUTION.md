# Open Data & Asset Attribution (`BE_Europe` v2.9.2)

`BE_Europe` is an open-source European campaign world map for *Mount & Blade II: Bannerlord* (`v1.5.7` & `v1.4.8` + War Sails `NavalDLC`). Below are the public geographic datasets, open-license materials, and open-source tools used to build this map.

## 1. Public Scientific Geographic & Satellite Datasets

1. **Satellite True-Color Orthophoto Imagery (8192 × 8192 BC7 Vista & 4K BC7 Outer Mesh)**
   - **Sentinel-2 cloudless - https://s2maps.eu by EOX IT Services GmbH (Contains modified Copernicus Sentinel data 2023)** — licensed for free non-commercial use under **CC BY-NC-SA 4.0**.
   - Reprojected onto our oblique Web Mercator `1856 × 1856` world map and processed with coastal shoreline padding, Sahara swath equalization, historic lowland naturalization, Bannerlord sRGB/DEM shading, and `BC7` compression.

2. **Elevation / Topography & Bathymetry (DEM)**
   - **Copernicus DEM GLO-30** (`© DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved`).
   - **NOAA NCEI ETOPO 2022** (Global Relief Model, U.S. Government public domain / open scientific data).

3. **Land Cover / Biome Classification**
   - **ESA WorldCover 10m** (Zanaga, D., Van De Kerchove, R., et al., European Space Agency — **CC BY 4.0**).
   - Drives our 13-layer close-up terrain weight distribution (`WGHT`), multi-zone flora distribution (`flora.bin`), continuous 4-season `1024×1024` dynamic weather flowmap, and battle biome classification (`navmesh.bin`).

4. **Hydrology / River Centerlines**
   - **HydroSHEDS / HydroRIVERS** (Lehner, B., & Grill, G. (2013), *Hydrological Processes*, 27(15), 2171–2186; World Wildlife Fund — free for academic and open non-commercial use with citation).

5. **Historical European Road Network**
   - **Itiner-e: The Digital Atlas of Ancient Roads** (`itiner-e.org`, *Nature Scientific Data*, **CC BY 4.0**).
   - **Digital Atlas of the Roman Empire (DARE)** (`klokantech/roman-empire`, University of Gothenburg / Klokan Technologies, **CC BY 4.0**).

## 2. Close-Up Photogrammetry PBR Textures (CC0 Public Domain)

- **Poly Haven** (`polyhaven.com`, **CC0 1.0 Public Domain**) — 11 photogrammetry 2K PBR terrain material sets (`forrest_ground_01`, `rock_face_03`, `leafy_grass`, `sand_01`, `grass_path_2`, `brown_mud_leaves_01`, `river_small_rocks`, `rocky_trail_02`, `grassy_cobblestone`, `farm_soil`, `brown_mud_03`) converted into Bannerlord native `DXT1 / BC5 / BC4 / DXT1 (+ for_terrain)` terrain layers.

## 3. Game Engine & Open-Source Tooling

- **Mount & Blade II: Bannerlord & War Sails (`NavalDLC`)** (`© TaleWorlds Entertainment`): Vanilla prefabs, flora names, and shader names are referenced strictly by runtime ID; no TaleWorlds files are redistributed. Users must own a legitimate copy of Bannerlord + War Sails.
- **Open-Source Tooling**: Python (`NumPy`, `SciPy`, `Pillow`), community Bannerlord offline format helpers (`bannerlord-editor-free-sdk`), and our MIT-licensed C# `BE.Europe.NavalStorylinePatch` cross-version storyline coordinate remapper.
