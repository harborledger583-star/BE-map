# BE Europe v2.9.5 — Full 1,165 Settlement Click/Entry Overhaul & Zero Sea-Over-Island Fix (v1.5.7 + War Sails)

> **Open-Source Notice**: This map is freely open-source — you are welcome to play, modify, or create derivative mods from any part of it (please keep open-data credits in `ATTRIBUTION.md`).

## Downloads
- **English (`BE_Europe_OpenSource`)**: `BE_Europe_OpenSource_v2.9.5_Vanilla9Kingdoms.zip` (`530.93 MB` · MD5 `95FA34057959FAAF5C60363F9F917CDA`)
- **Simplified Chinese (`BE_Europe_Play`, v1.5.7)**: `BE_Europe_Play_v2.9.5_CN.zip` (`530.96 MB` · MD5 `9CAB55B7826B4964AE3EFDCCAAF7D257`)
- **Simplified Chinese (`BE_Europe_Play`, v1.4.8)**: `BE_Europe_Play_v2.9.5_1.4.8_CN.zip` (`530.96 MB` · MD5 `F89CDB25184303653FF02BE9C438601C`)

## What's Fixed in v2.9.5
- **World Map NavMesh `face_flags` (`0xFFFFFF93`) + StoryMode & Sandbox Spawn Overhaul**:
  - Restored all `124,396` NavMesh faces to standard world-map `face_flags = 0xFFFFFF93` (fixing a regression where `0x10` disabled pathfinding on `DoesPathExistBetweenFaces` / `CanPlayerNavigateToPosition`) and rebuilt all 3 fresh-CRC `DistanceCaches` (`Default`, `Naval`, `All`).
  - Relocated StoryMode `tutorial_training_field` to dead-flat meadow `(948.270, 712.750)` (`0.3°` slope, just north of `village_ES3_2`) and fixed Sandbox `nord` (`(576.84, 1133.64)`) and `khuzait` (`(1457.53, 509.31)`) culture spawns.
  - Updated `SubModule.xml` (`NavalDLC v1.3.7` for v1.5.7; `v1.2.8` for v1.4.8) and moved optional `Bannerlord.Harmony` / `StoryMode` ordering exclusively to `<DependedModuleMetadatas>` for clean third-party launcher compatibility.
- **All 1,165/1,165 Settlements Guaranteed Clickable & Enterable (Towns, Castles, Villages, Tutorial & Quest Hideouts)**:
  - Fixed `130/130` towns whose `bo_town` colliders were offset `1.69u–3.44u` from the 3D city center (`81` major cities missed their own center by `3.2u–4.0u`), `53/137` castles missing `only_collide_with_raycast` & `bo_town`, and `84` castles + `461` villages relying on `bo_sphere_collider` (`bf_disabled` baked in `bodies_shared.tpac`).
  - Every town (`3.40m` radius), castle (`2.40m` radius), and village (`1.80m` radius) now uses a cleanly centered, zero-disabled-flag `bo_barrier_sphere` (`only_collide_with_raycast`, preserving `<tag name="bo_town" />` on fortifications for siege-time disabling).
  - All `296` hideouts (including the StoryMode Tutorial hideout `hideout_balk_11` and Radagos "Rescue Your Family" hideouts) + `1` Retreat retain double-layer `bo_hideouts` root + `_bo` (`bo_barrier_sphere`, `1.74m` radius) and vanilla `GatePosition == Position`.
- **Zero Ship-Through-Island & Zero Coastal Hovering**:
  - Full `4097²` pixel-level rasterization across every sea NavMesh face flipped `306` island-covering sea faces (including Guernsey between Barfleur & Bertheaume) + `1,074` tiny uninhabited reef faces (`<=15` faces, `0` settlements, e.g. Jersey) to impassable `Group 7` rock.
  - Smoothly lowered `29,262` residual coastal dry pixels strictly inside remaining navigable sea triangles below `water_level = 0.980m` (`0` dry pixels left inside navigable sea) and clamped sea NavMesh vertex Z below waterline, keeping all `183` ports and `17` War Sails storyline coordinates 100% connected.
- **Fresh-CRC DistanceCaches & Full Regression Audits**: Rebuilt `Default`, `Naval`, and `All` caches with matching CRCs and verified 0 critical issues across crash, red-team, and ZIP integrity audits.
