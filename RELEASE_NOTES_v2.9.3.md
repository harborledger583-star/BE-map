# BE Europe v2.9.3 — Community Hotfix & River Slimming (Bannerlord v1.5.7 & v1.4.8 + War Sails)

> **Open-Source & Free Remix**: This European world map is fully open-source — you are free to play, modify, integrate, or remix any part of it! All main archives also bundle **`AI_MAPMAKING_GUIDE.md`** (toolchain, 18 Bannerlord mapmaking pitfalls, and workflows for modders & AI assistants).

## What's Fixed & Improved in v2.9.3
- **Fixed Unclickable Hideouts & Retreat (`296` Hideouts + `1` Retreat)**: Restored vanilla `bo_sphere_collider` (`only_collide_with_raycast`) and `wm_hideout` tags across all `296` hideouts + `retirement_retreat` in `scene.xscene` — completely fixes the unclickable Tutorial hideout, Radagos "Rescue Your Family" storyline hideout, and all wild hideouts map-wide.
- **Global Anti-Floating Ship Sea-Island Carve**: Subdivided coarse sea triangles covering raised sea islets and rocky coasts (including the Channel Islands between Barfleur & Bertheaume, Aegean islands, and rocky headlands), flipped `2,322` raised island faces into impassable `Group 7` rock, and snapped `1,219` dry coastal sea vertices to the wet waterline (`min_nav_portal = 2.010u`, `0` navmesh manifold issues).
- **River Network Slimming & Dardanelles Smoothing**: Cleanly removed `92` non-navigable `Group 22` streams and `22` zero-port short coastal stubs across heightmap, river mask, navmesh, buoyancy planes, and `53` redundant bridges (`268` active double-deck bridges remaining; all major European rivers & all `183` ports 100% preserved), and smoothed the Dardanelles coastline near Atikhisar Castle.

## Which Files Should I Download?

### For Bannerlord `v1.5.7` + War Sails (`v1.3.7`)
- **English Edition**: `BE_Europe_OpenSource_v2.9.3_Vanilla9Kingdoms.zip` (`533.59 MB` · MD5 `BFFB5D1C822883DEB2A9B411116711A4`)
- **Simplified Chinese Edition (简体中文版)**: `BE_Europe_Play_v2.9.3_CN.zip` (`533.63 MB` · MD5 `D332EF5AFBDA92C7B5571A5501346D48`)

### For Bannerlord `v1.4.8` + War Sails (`v1.2.8`)
- **Simplified Chinese Standalone Edition (简体中文独立完整版，解压即玩)**: `BE_Europe_Play_v2.9.3_1.4.8_CN.zip` (`533.63 MB` · MD5 `61D7758D4F034335C2F209650BCB56C7`)
- **English Edition (`v1.4.8` Drop-In Patch)**: Extract `BE_Europe_OpenSource_v2.9.3_Vanilla9Kingdoms.zip` first, then extract `BE_Europe_OpenSource_v2.9.3_1.4.8_CompatPatch_EN.zip` (`8.32 KB` · MD5 `D2E0CE89F4A9F405430900108B3CEEBE`) into `Bannerlord/Modules/` and click **Overwrite**.

> **Upgrade Note**: When upgrading from `v2.9.2`, please delete `C:\ProgramData\Mount and Blade II Bannerlord\Shaders\TerrainShaders\<ModId>\` and start a new campaign.
