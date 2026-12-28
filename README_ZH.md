# BE Europe（`v2.9.5`）— 《骑马与砍杀2：霸主》+ 战帆 DLC 开源欧洲大地图

**[English](README.md) | [简体中文](README_ZH.md) | [AI 作图与避坑指南 (中文)](AI_MAPMAKING_GUIDE_ZH.md) | [AI Mapmaking Guide (EN)](AI_MAPMAKING_GUIDE.md)**

![BE Europe v2.9.5 Cover](docs/images/cover.png)

面向《骑马与砍杀2：霸主》（**`v1.5.7` + 战帆 DLC `NavalDLC`**，并附带轻量级 **`v1.4.8` + 战帆 `v1.2.8` 覆盖适配补丁**）的开源 `1856 × 1856` 欧洲大地图。

> **开源与自由二创声明**：本张大地图全面开源，**地图内的全部内容均可随意使用或自由进行二次创作**（非商业用途，使用外部开源地理数据时请按 [ATTRIBUTION.md](ATTRIBUTION.md) 保留对应署名）。
> 仓库与发行包内均附带写给开发者与 AI 编程助手的 **[《AI 作图与 20 条必避深坑手册》](AI_MAPMAKING_GUIDE_ZH.md)**（[English](AI_MAPMAKING_GUIDE.md)），欢迎直接参考或喂给 AI 辅助二创。

---

## 下载地址（GitHub Releases）

> 由于地图地形与高清贴图包超过 GitHub 单文件 `100 MB` 限制，完整可玩大包与 `v1.4.8` 补丁请前往 **[Releases (`v2.9.5`)](../../releases/latest)** 直接下载：

| 文件名 | 适配版本 | 语言版本 | 大小 | 说明 |
|---|---|---|---|---|
| `BE_Europe_Play_v2.9.5_CN.zip` | **v1.5.7** + 战帆（`v1.3.7`） | **简体中文游玩版**（`BE_Europe_Play`） | ~534 MB | 完整欧洲大地图 + 2,330 条中文地名 + 98 条剧情提示 + 中文 AI 指南 |
| `BE_Europe_OpenSource_v2.9.5_Vanilla9Kingdoms.zip` | **v1.5.7** + 战帆（`v1.3.7`） | **纯英文开源版**（`BE_Europe_OpenSource`） | ~534 MB | 完整纯英文开源地图 + 英文 AI 指南 |
| `BE_Europe_Play_v2.9.5_1.4.8_CN.zip` | **v1.4.8** + 战帆（`v1.2.8`） | **简体中文独立完整版**（`BE_Europe_Play`） | ~534 MB | `v1.4.8` 独立完整包，直接解压即玩（无需另下主包） |
| `BE_Europe_OpenSource_v2.9.5_1.4.8_CompatPatch_EN.zip` | **v1.4.8** + 战帆（`v1.2.8`） | **英文版 `v1.4.8` 覆盖补丁** | ~9 KB | 先装英文主包，再覆盖解压即适配 `v1.4.8` |

---

## `v2.9.5` 重要全面修复（全图 1,165 据点可点击进入 × 零海岛穿模/船体悬空）
- **全图 1,165/1,165 据点碰撞体彻底重构（城镇 + 城堡 + 村庄 + 新手/主线/野匪窝）**：排查发现原 `130/130` 座城镇的 `bo_town` 碰撞球全部偏心（其中 81 座欧洲大城偏离 3D 城心 `3.2–4.0u` 导致点城心漏检）、`53/137` 座城堡缺少 `only_collide_with_raycast` 与 `bo_town` 标签，且全部城堡与 `461` 座村庄仍使用自带 `bf_disabled` 的 `bo_sphere_collider`。`v2.9.5` 已将全部 130 城镇、137 城堡、601 村庄升级为严格对准 3D 模型中心的零禁用 `bo_barrier_sphere`（城镇/城堡保留 `bo_town` 兼容攻城隐藏），全图 296 座匪窝（含新手任务 `hideout_balk_11` 与战帆后拉达哥斯“营救你的家人”匪窝）+ 1 隐修所保持双层零禁用 `bo_hideouts` + 子 `_bo`（半径 `1.74m`）与原版 `GatePosition == Position`。
- **彻底消除船穿海岛与海岸船体悬空**：基于 `4097²` 逐像素栅格化检查全部可航行海面三角，翻转 `306` 块罩住海岛（含巴尔夫莱乌↔贝尔托姆堡之间的根西岛）的海面三角及 `1,074` 块无人碎礁面（如泽西岛等 `≤15` 面无人礁石）为不可通行 `Group 7` 岩礁；同时将剩余航道内切岸的 `29,262` 个干地像素平滑压至海平面（`0.98m`）以下（剩余可航行海面干地像素 `= 0`）并钳制海面导航顶点高度，全图 `183` 港口与 17 处战帆剧情海点 `100%` 畅通。
- **整合 v2.9.3–v2.9.4 全部优化**：精简碎支流（保留 268 座双层木桥与全部欧洲名河）、柔化阿提克希萨尔堡达达尼尔海峡海岸、刷新 3 份新鲜 CRC 距离缓存。

## 核心亮点（`v2.9.5`）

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
1. 在 **[Releases](../../releases/latest)** 下载 `BE_Europe_Play_v2.9.5_CN.zip`（中文版）或 `BE_Europe_OpenSource_v2.9.5_Vanilla9Kingdoms.zip`（英文版）。
2. 直接解压到游戏根目录的 `Modules/` 内，确保路径为 `Modules/<ModId>/SubModule.xml`。
3. 在启动器中勾选本 Mod 并排在**全部官方模块之后**（`Native`、`SandBoxCore`、`Sandbox`、`CustomBattle`、`StoryMode`、`NavalDLC`）。
4. **请开启新档游玩**（首次进图会编译地形着色器，之后即可秒进）。

### 骑砍 2 `v1.4.8` + 战帆 DLC（`v1.2.8`）
- **简体中文玩家**：直接从 **[Releases](../../releases/latest)** 下载独立完整包 **`BE_Europe_Play_v2.9.5_1.4.8_CN.zip`**，解压到 `Modules/` 目录、勾选并排在全部官方模块之后、开新档即可游玩（无需另下主包）。
- **英文版玩家**：先解压英文主包 `BE_Europe_OpenSource_v2.9.5_Vanilla9Kingdoms.zip`，再将 `~9 KB` 补丁 `BE_Europe_OpenSource_v2.9.5_1.4.8_CompatPatch_EN.zip` 解压覆盖到 `Modules/`。
- 如曾安装旧版，请清理着色器缓存 `C:\ProgramData\Mount and Blade II Bannerlord\Shaders\TerrainShaders\<ModId>\`。
