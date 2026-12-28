# BE Europe（`v2.9.4`）— 《骑马与砍杀2：霸主》+ 战帆 DLC 开源欧洲大地图

**[English](README.md) | [简体中文](README_ZH.md) | [AI 作图与避坑指南 (中文)](AI_MAPMAKING_GUIDE_ZH.md) | [AI Mapmaking Guide (EN)](AI_MAPMAKING_GUIDE.md)**

![BE Europe v2.9.4 Cover](docs/images/cover.png)

面向《骑马与砍杀2：霸主》（**`v1.5.7` + 战帆 DLC `NavalDLC`**，并附带轻量级 **`v1.4.8` + 战帆 `v1.2.8` 覆盖适配补丁**）的开源 `1856 × 1856` 欧洲大地图。

> **开源与自由二创声明**：本张大地图全面开源，**地图内的全部内容均可随意使用或自由进行二次创作**（非商业用途，使用外部开源地理数据时请按 [ATTRIBUTION.md](ATTRIBUTION.md) 保留对应署名）。
> 仓库与发行包内均附带写给开发者与 AI 编程助手的 **[《AI 作图与 19 条必避深坑手册》](AI_MAPMAKING_GUIDE_ZH.md)**（[English](AI_MAPMAKING_GUIDE.md)），欢迎直接参考或喂给 AI 辅助二创。

---

## 下载地址（GitHub Releases）

> 由于地图地形与高清贴图包超过 GitHub 单文件 `100 MB` 限制，完整可玩大包与 `v1.4.8` 补丁请前往 **[Releases (`v2.9.4`)](../../releases/latest)** 直接下载：

| 文件名 | 适配版本 | 语言版本 | 大小 | 说明 |
|---|---|---|---|---|
| `BE_Europe_Play_v2.9.4_CN.zip` | **v1.5.7** + 战帆（`v1.3.7`） | **简体中文游玩版**（`BE_Europe_Play`） | ~534 MB | 完整欧洲大地图 + 2,330 条中文地名 + 98 条剧情提示 + 中文 AI 指南 |
| `BE_Europe_OpenSource_v2.9.4_Vanilla9Kingdoms.zip` | **v1.5.7** + 战帆（`v1.3.7`） | **纯英文开源版**（`BE_Europe_OpenSource`） | ~534 MB | 完整纯英文开源地图 + 英文 AI 指南 |
| `BE_Europe_Play_v2.9.4_1.4.8_CN.zip` | **v1.4.8** + 战帆（`v1.2.8`） | **简体中文独立完整版**（`BE_Europe_Play`） | ~534 MB | `v1.4.8` 独立完整包，直接解压即玩（无需另下主包） |
| `BE_Europe_OpenSource_v2.9.4_1.4.8_CompatPatch_EN.zip` | **v1.4.8** + 战帆（`v1.2.8`） | **英文版 `v1.4.8` 覆盖补丁** | ~9 KB | 先装英文主包，再覆盖解压即适配 `v1.4.8` |

---

## `v2.9.4` 重要热修（根治匪窝无法选中与进入）
- **引擎底层双层碰撞体根治全图 296 座匪窝与隐修所无法选中进入**：经实解 `Native/AssetPackages/bodies_shared.tpac` 与 `SettlementVisual.SetSettlementLevelVisibility()` 证实，`bo_sphere_collider` 自带 `bf_disabled` 与 `bf_dont_transfer_to_physics_engine` 标志，且引擎仅对**子实体**调用 `SetPhysicsState(child, true, true)`。`v2.9.4` 已为全图 `296` 座匪窝 + `1` 座隐修所升级为 **根实体 `bo_hideouts`（原版零禁用 2.2m 穹顶 + 规范 XML 顺序 + 精准贴地）+ 子实体 `_bo`（`bo_barrier_sphere`，半径 `1.48m`，每次可见性变更显式激活物理）**，并移除 `settlements.xml` 匪窝偏移 `gate_posX/Y`（与原版一致 `GatePosition == Position`）及重算 3 份新鲜 CRC 距离缓存，彻底解决战帆后拉达哥斯“营救你的家人”任务匪窝、新手任务匪窝与全图野匪窝无法选中进入的问题。
- **全欧海岛与近岸防船悬空重构**：细分并翻转 `2,322` 块压在海岛与凸岸（如巴尔夫莱乌↔贝尔托姆堡之间海岛、爱琴海岛礁等）上的海面三角为不可通行岩礁，对齐 `1,219` 个湿水岸点，让舰队顺畅绕岛航行。
- **河网瘦身 & 达达尼尔海峡柔化**：同步裁除 `92` 条不可通航细支流与 `22` 条零港口短小河湾（保留全部欧洲名河与 183 处港口），填平河槽并清理 `53` 座多余孤桥（现存 `268` 座双层立体通航木桥），同步裁除阿提克希萨尔堡北侧突兀支流并柔化达达尼尔海岸。

## 核心亮点（`v2.9.4`）

- **远景 8K 卫星 × 近景 13 层全 2K PBR 无缝过渡**：基于原生镜头距离衰减（`55..185u`），远看是 `8192×8192 BC7` Sentinel-2 欧陆卫星全景，贴地平滑过渡至 13 层全 2K CC0 摄影测量 PBR 地表（权重数组安全控在 `1,792 / 2,048` D3D11 硬件上限内）。
- **1,165 座欧洲据点 × 原版 9 大王国即开即玩**：覆盖全欧、不列颠、北欧、北非、安纳托利亚与两河流域（`130` 城镇、`137` 城堡、`601` 村庄、`296` 藏身处、`1` 隐修所），原生适配原版 9 大王国与 82 支贵族家族，连片无飞地。
- **双级开源历史欧洲路网 × ESA WorldCover 10m 生态**：融合 Itiner-e 与 DARE 古罗马道路数据打造青石板主干道 + 乡间碎石土路，搭配中世纪农田、三角洲湿地、湿润卵石河岸与 `257,312` 株分树种密林。
- **零旱地行舟内河航运 × 268 座双层通航木桥 × 博斯普鲁斯跨海大桥**：优化全欧河道与 6 处出海口，打通 8 条沿海河湾并配齐 `5,556` 条零戳岸浮力带；268 座木桥支持“桥上走陆军、桥下穿战船”，特设君士坦丁堡↔尼西亚跨海双层大桥并打通奇里乞亚关隘，欧亚非陆路贯通的同时保持黑海↔地中海自由通航。
- **连续真四季雪雨 × 全模式原生兼容**：`1024×1024` 跨岸连续气候雪雨图（盛夏 `0%` → 深冬 `58.9%`），`183` 处湿润港口（`62` 港城全配封锁弧线 + `121` 村港、`0` 城堡港），`176` 处活跃海盗，零强制第三方前置（`Bannerlord.Harmony` 为可选，开战帆主线建议一并开启以完整重映射全部 5 个海上剧情点）。

---

## 实机与全景预览

| 原版 9 大王国势力版图 | 威尼斯近景 2K PBR 古道、农田与密林 |
|---|---|
| ![9 Kingdoms](docs/images/01_kingdoms.jpg) | ![Venice Close-Up](docs/images/02_venice_pbr.jpg) |

| 伊比利亚、直布罗陀与北非沙漠 | 汉堡河口密林与内河通航 |
|---|---|
| ![Iberia & North Africa](docs/images/03_iberia_africa.jpg) | ![Hamburg Rivers](docs/images/04_hamburg_rivers.jpg) |

| 君士坦丁堡与博斯普鲁斯跨海双层大桥 | 中北欧深冬实机真四季雪景 |
|---|---|
| ![Bosphorus Bridge](docs/images/05_bosphorus_bridge.jpg) | ![Winter Seasons](docs/images/06_winter_seasons.jpg) |

---

## 安装指南

### 骑砍 2 `v1.5.7` + 战帆 DLC（`v1.3.7`）
1. 在 **[Releases](../../releases/latest)** 下载 `BE_Europe_Play_v2.9.4_CN.zip`（中文版）或 `BE_Europe_OpenSource_v2.9.4_Vanilla9Kingdoms.zip`（英文版）。
2. 直接解压到游戏根目录的 `Modules/` 内，确保路径为 `Modules/<ModId>/SubModule.xml`。
3. 在启动器中勾选本 Mod 并排在**全部官方模块之后**（`Native`、`SandBoxCore`、`Sandbox`、`CustomBattle`、`StoryMode`、`NavalDLC`）。
4. **请开启新档游玩**（首次进图会编译地形着色器，之后即可秒进）。

### 骑砍 2 `v1.4.8` + 战帆 DLC（`v1.2.8`）
- **简体中文玩家**：直接从 **[Releases](../../releases/latest)** 下载独立完整包 **`BE_Europe_Play_v2.9.4_1.4.8_CN.zip`**，解压到 `Modules/` 目录、勾选并排在全部官方模块之后、开新档即可游玩（无需另下主包）。
- **英文版玩家**：先解压英文主包 `BE_Europe_OpenSource_v2.9.4_Vanilla9Kingdoms.zip`，再将 `~9 KB` 补丁 `BE_Europe_OpenSource_v2.9.4_1.4.8_CompatPatch_EN.zip` 解压覆盖到 `Modules/`。
- 如曾安装旧版，请清理着色器缓存 `C:\ProgramData\Mount and Blade II Bannerlord\Shaders\TerrainShaders\<ModId>\`。
