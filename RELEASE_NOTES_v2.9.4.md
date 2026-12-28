# BE Europe v2.9.4 — Engine-Verified Hideout Selection & Entry Hotfix (v1.5.7 & v1.4.8 + War Sails)

> **Open-Source Notice**: This map is freely open-source — you are welcome to play, modify, or create derivative mods from any part of it (please keep open-data credits in `ATTRIBUTION.md`).

## Downloads
- **English (`v1.5.7` + War Sails `v1.3.7`)**: `BE_Europe_OpenSource_v2.9.4_Vanilla9Kingdoms.zip` (`533.59 MB` · MD5 `7E61B7C33320B6F53E84B564FA79D1FF`)
- **Simplified Chinese (`v1.5.7` + War Sails `v1.3.7`)**: `BE_Europe_Play_v2.9.4_CN.zip` (`533.63 MB` · MD5 `E41E83E71A2E9018B10B317835687748`)
- **Simplified Chinese Standalone (`v1.4.8` + War Sails `v1.2.8`)**: `BE_Europe_Play_v2.9.4_1.4.8_CN.zip` (`533.63 MB` · MD5 `C8156CDD1551D6C97E357DEE44F7BD47`)
- **English Drop-In Patch (`v1.4.8` + War Sails `v1.2.8`)**: `BE_Europe_OpenSource_v2.9.4_1.4.8_CompatPatch_EN.zip` (`8.32 KB` · MD5 `D3D355A5F1C6976CCE4FCD70B9C8DFAC`)

## What's Fixed in v2.9.4
- **Root-Cause Fix for Unclickable / Unenterable Hideouts (Radagos "Rescue Your Family", Tutorial, & Wild Hideouts)**:
  - Binary decoding of `Native/AssetPackages/bodies_shared.tpac` and decompilation of `SettlementVisual.SetSettlementLevelVisibility()` revealed that `bo_sphere_collider` carries baked `bf_disabled` + `bf_dont_transfer_to_physics_engine` flags, while `SetSettlementLevelVisibility()` only calls `SetPhysicsState(entity, true, true)` on **child** entities (never on the root `StrategicEntity`).
  - Upgraded all `296` hideouts + `1` Retreat (`297/297`) to a double-layer collider architecture: **root `bo_hideouts`** (vanilla 60-face 2.2m dome, zero disabled flags, canonical Editor XML order, terrain-snapped Z) **+ child `_bo` (`bo_barrier_sphere`, `1.48m` radius, zero disabled flags, explicitly physics-enabled on every `ValidateIsDirty()` tick)**.
  - Removed offset `gate_posX/gate_posY` on all `296` hideouts in `settlements.xml` so `GatePosition == Position` (100% vanilla parity) and rebuilt all 3 fresh-CRC `DistanceCaches` (`scrc=0xA1A93FAC`, `ncrc=0x47F378F9`, `All unr=0`, `Naval 41,401/41,401`).
- **Includes All v2.9.3 Improvements**:
  - Global sea-island & coastal headland anti-floating ship NavMesh overhaul (`2,322` raised island/rock faces carved to `Group 7`, `1,219` wet shoreline vertices snapped).
  - Slimmed river network (`92` non-navigable `G22` streams + `22` zero-port short `R11` streams & `53` redundant bridges removed -> `268` active double-deck bridges, all `183` ports & major rivers intact) and smoothed Dardanelles strait near Atikhisar Castle.
