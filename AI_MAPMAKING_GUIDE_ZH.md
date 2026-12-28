# 《骑马与砍杀2》v1.5.7 + 战帆 DLC · AI 辅助制作开源大地图指南与避坑手册

> 面向所有希望使用本开源地图进行二次创作，或借助 AI 编程助手从零构建/修改《骑马与砍杀2：霸主》（`v1.5.7 + NavalDLC`）大地图的开发者与 AI 代理。
> **开源授权声明**：本张欧洲大地图（`BE_Europe`）全面开源，**地图内全部内容均可随意使用或自由二次创作**（引用外部开源地理/卫星/PBR 数据时请按 `ATTRIBUTION.md` 保留对应 CC 署名）。

---

## 一、AI 做《骑砍 2》大地图需要什么

### 1. 基础软件与离线工具链
- **Python 科学计算环境（推荐 Python 3.10+）**：必备 `numpy`、`scipy`、`Pillow`；处理地理矢量与投影时配 `pyproj` / `shapely` / `rasterio`。
- **Bannerlord 离线二进制读写 SDK**：推荐使用开源的 `bannerlord-editor-free-sdk`，支持离线无编辑器直接读写以下全部引擎二进制文件：
  - `SceneObj/Main_map/terrain.bin`（`MIDX / HGHT / NRML / WGHT / PHYM` 五段）
  - `SceneEditData/Main_map/terrain_ed.bin`（供 Modding Kit 读取的高精度编辑数据，必须与 `terrain.bin` 同步）
  - `SceneObj/Main_map/navmesh.bin`（`NMG9` 四模式水陆导航网格）
  - `SceneObj/Main_map/flora.bin`（树木、草丛与野花实例矩阵）
  - `Assets/**/*.tpac` 与 `RuntimeDataCache/*.rdc`（贴图、材质与外圈 3D 网格封装）
- **C# 反编译与缓存构建工具**：
  - `ilspycmd`（.NET 全局工具）：遇到不确定的引擎规则（如沙盒剧本、故事模式、战帆封锁线、导航权重、着色器参数）时，直接反编译游戏 `bin/Win64_Shipping_Client/` 与各官方模块 `DLL` 取证，**不要靠猜**。
  - **离线 C# `DistanceCaches` 构建器（.NET 8）**：修改 `scene.xscene` 或 `navmesh.bin` 后，可在 3 秒内离线生成完全符合引擎 CRC32 与二进制排序规范的 `Default / Naval / All` 三份距离缓存，免去游戏内耗时数小时烘焙。

### 2. 推荐的公开合法数据源（可自由组合与二创）
- **高程与海底地形**：Copernicus DEM GLO-30（陆地 30m 高程）+ NOAA ETOPO 2022（海床与补盲）。
- **水系与土地覆被**：HydroSHEDS（矢量河网）+ ESA WorldCover 10m（`CC BY 4.0`，驱动森林、草地、耕地、湿地、荒漠等近景地表权重）。
- **远景卫星底图**：Sentinel-2 cloudless by EOX（`CC BY-NC-SA 4.0`，制作 8K 远景 `vista_diffuse` 与外圈贴图）。
- **历史路网**：Itiner-e + DARE 古罗马道路矢量（`CC BY 4.0`，用于生成石板大道与乡间土路）。
- **近景 PBR 材质**：Poly Haven CC0 摄影测量 2K 地表素材（完全 CC0 公有领域，含漫反射、法线、粗糙度/AO、位移高度图）。

### 3. 一个规范大地图 Mod 应具备的目录结构
```text
YourMapMod/
├── SubModule.xml                          # 规范声明 Id / Version / DependedModules / Xmls / SubModules
├── README.md / ATTRIBUTION.md / LICENSE*  # 安装说明、开源协议与数据源署名
├── bin/Win64_Shipping_Client/             # 可选：如重映射战帆主线海上坐标的轻量 Harmony 补丁 DLL
├── Assets/                                # 自产 .tpac 贴图/材质/外圈网格索引
├── AssetSources/                          # 源 PNG 贴图（便于开源社区与编辑器二次修改）
├── RuntimeDataCache/                      # 与 Assets/*.tpac 对应的未压缩（flag=0）.rdc 数据包
├── ModuleData/
│   ├── settlements.xml                    # 全部城镇、城堡、村庄、藏身处与隐居所定义
│   ├── XSLT/                              # 清空原版据点并重绑定原版家族/王国/文化出生点
│   ├── DistanceCaches/                    # Default / Naval / All 三份匹配最新 CRC 的距离缓存
│   └── Languages/CNs/                     # 简体中文地名表 + 主线剧情城名覆盖表（XML 内一律保留英文回退）
├── SceneObj/Main_map/
│   ├── scene.xscene                       # 实体、256 地形节点掩膜与包围盒、13 层材质参数、水/桥/浮力物理
│   ├── terrain.bin / navmesh.bin / flora.bin / atmosphere.xml
└── SceneEditData/Main_map/
    └── terrain_ed.bin                     # 供 Modding Kit 安全打开的同步编辑地形
```

---

## 二、绝对不要犯的 21 条致命错误

1. **不要让全图 256 个地形节点的非空权重切片总数超过 `2,048`**
   - Direct3D 11 硬件对 `Texture2DArray` 的 `ArraySize` 硬上限为 `2,048`。超过该值会在进大地图瞬间触发 `rglGPU_device::create_texture_array failed at d3d_device_->CreateTexture2D! (E_INVALIDARG 0x80070057)` 直接闪退。
2. **不要给地形层贴图漏标 `for_terrain`，也不要把地形层漫反射压成 `BC7`**
   - 引擎底层硬性要求所有地形层贴图必须带 `for_terrain` 标志（法线另加 `is_bumpmap`，高光另加 `is_specularmap`），方正 2 次幂分辨率，且压缩格式必须限定在 `DXT1 / DXT5 / BC4 / BC5`。
3. **不要搞错 PBR 法线约定、高光通道布局或截断 16 位位移图**
   - 骑砍 2 地形法线为 **DirectX 约定（`nor_dx`，Y 向下）**，误用 OpenGL 法线（`nor_gl`）会导致光照凹凸完全反向；高光贴图 `_s` 精确布局为 **`R=0, G=Gloss(1-Roughness), B=AO`**；读取 16 位位移 PNG 时不要调用 PIL `.convert("L")`（会把数值截断为全白 `255`）。
4. **不要给城堡（`is_castle="true"`）添加港口或造船厂**
   - 原版 `castle_complex` 场景没有 `<Location id="port"/>`，给城堡挂 `port_posX`、`<Location id="port"/>` 或 `building_shipyard` 必在建图首帧抛出 `NullReferenceException` 崩溃。
5. **不要把无法通向任何港口的孤立内陆湖标为 `Sea (18/19)`**
   - 战帆 DLC 在检测海盗安全区时会对 `GetClosestEntranceToFace(face, Naval)` 直接解引用且不做判空。任何孤立无港水域必须标为 `NonNavigableRiver (22)`，确保 `Naval` 距离缓存覆盖 **`100.00%`** 所有通航海河面与海盗刷点。
6. **不要修改 `scene.xscene` 或 `navmesh.bin` 后忘记重算 3 份 `DistanceCaches`**
   - 三份缓存头部硬校验 `scene.xscene` 与 `navmesh.bin` 的 CRC32；只要改动 1 字节不刷新缓存，就会回退到运行时全图寻路导致卡死或闪退。缓存内据点对必须严格按 C# `NavigationCacheElement.Sort()` 序排列。
7. **不要在改完地形层、地皮配色或节点掩膜后只清模块内的 `ShaderCache`**
   - 引擎会把编译好的地形层着色器硬缓存到系统盘 `C:\ProgramData\Mount and Blade II Bannerlord\Shaders\TerrainShaders\<ModId>\`，且仅按 `layer_mask` 查表不因调色失效。不清两处缓存会出现跨版本区块色差。
8. **不要把 `vista_blend_start / vista_blend_end` 设为 `0`，也不要对草地/岩石用 `albedo_factor_mode="1"`**
   - 距离设为 `0` 会让 8K 整洲卫星图在贴地近景强行放大数十倍变成糊块；`albedo_factor_mode="1"`（线性加法）则会把草叶与岩石的明暗对比度压扁成发灰平板。
9. **不要把 `use_dynamic_weather_effects` 设为 `"false"`**
   - 设为 `"false"` 会让引擎停止刷新动态天气参数（卡死在初始值），反而导致夏季大地图大面积出现异常白雪。
10. **不要在 `snow_flowmap` 的海岸线像素做硬跳变（`R→0` 或 `B→255`）**
    - 低分辨率海岸硬跳变经 GPU 三次方雪线与湿边暗化计算后，会在海岸挤出巨型 90° 乐高阶梯雪块。
11. **不要让自定义外圈网格顶点数超过 `65,535`，也不要用 LZ4 压缩 `.rdc` 或丢失 TPAC `ImportSettings`**
    - 单子网格超过 `65,535` 顶点会触发 16/32 位索引错位闪退；所有自定义 `.rdc` 应以 `flag=0` 未压缩直读封装，且跨模块复制纹理时必须保留目标模块原 `package/resource` GUID 与完整 2 条 `ImportSettings` 元数据。
12. **不要给水面浮力平面挂 `<body_flags>`，也不要漏掉桥梁木板的 `agent_only` 物理标志**
    - 引擎水面高度探测掩码排除了 `AgentOnly` 与 `WaterBody`，给大洋或高海拔内河浮力面误挂标志会导致船只沉底；反之，桥梁木板若不挂 `<body_flag name="agent_only"/>` 会导致船只钻桥洞时撞墙或爬上桥面。
13. **不要放任 `NAVAL` 导航面跨干地半岛（旱地行舟），也不要把带蓝水的河面剪成陆地（陆军踩河）**
    - 引擎中陆军半径约 `0.30u`、舰船半径约 `0.50u` 且鼠标点击优先命中陆地：河面漫上干地半岛会让舰船抄陆路航行，陆面侵占蓝水则会让陆军直接踩上河面行走。
14. **不要删除 `UnderBridge (25)` 桥洞面、留 6-星中心点，或把含开放桥缝边的 `Group 22` 溪流提升为可通航河**
    - 删桥洞面会撕出导航开放空洞，单格中心星点与 `< 2.00u` 窄门边会卡死船队；开放含内部开放边（`len(faces)==1`）的 `Group 22` 溪流也会破坏河道流形闭合性。
15. **不要删改 `v1.5.7` 故事模式与战帆主线硬编码的 11 个据点 ID**
    - 引擎与官方 DLL 直接硬编码了以下 11 个 ID，缺一必在开档或剧情触发时崩溃：`tutorial_training_field`、`village_ES3_2`、`town_V6`、`town_V7`、`town_V8`、`town_N1`、`village_N1_2`、`town_A1`、`town_S3`、`town_ES4`、`retirement_retreat`（其中港城须保持带港，`village_N1_2` 须绑定 `town_N1`）。
16. **不要用 `water_ground` 当河岸材质、不要对阔叶树套用松树缩放比例、不要在四叉树网格上直接做 4 方向道路寻路**
    - `water_ground` 缺少法线/漫反射会惨白发光；原版阔叶树模型半径远大于松树，统一缩放 `0.7–1.1` 会长出堪比城堡的巨树；4 方向寻路会画出 90° 电路板折角道路。
17. **不要混淆不同文件的南北行序，也不要在导出 `r16` 高度图时漏掉末维 `(H, W, 1)`**
    - `world_map_heightmap` 为 `row 0 = 北`，而 `terrain.bin` 块内、`river_mask`、`flowmap.dds` 均为 `row 0 = 南`；修改高程后必须同步更新 `terrain_ed.bin`、`scene.xscene` 全部 256 个 `<node>` 包围盒与所有据点/植被 Z 值。
18. **不要在 Modding Kit 中对离线程序化生成的场景直接点「保存场景」**
    - 编辑器保存会改写手编的 `scene.xscene` 与 `terrain_ed.bin` 结构；建议全程用可复现的离线脚本修改并配合自动化校验脚本验证。
19. **不要只在匪窝根实体挂 `bo_sphere_collider` 且留空 `<children />`，也不要给匪窝写偏移 `gate_posX/Y`**
    - 原生 `Native/AssetPackages/bodies_shared.tpac` 中的 `bo_sphere_collider` 静态/动态球体自带 `bf_disabled` 与 `bf_dont_transfer_to_physics_engine` 标志，而 `SettlementVisual.SetSettlementLevelVisibility()` 仅对**子实体**调用 `SetPhysicsState(child, true, true)`（从不对根 `StrategicEntity` 调用），导致匪窝虽有 3D 模型却无法选中/进入。正确做法是在根实体使用原版零禁用穹顶 `bo_hideouts` 并加挂无 `<levels>` 的子实体 `_bo`（`bo_barrier_sphere` + `only_collide_with_raycast`），同时在 `settlements.xml` 省略匪窝 `gate_posX/Y` 使交互点与模型重合。
20. **全图所有城镇/城堡/村庄都应排查碰撞球偏移与漏配 `only_collide_with_raycast`，且防穿海岛必须做全分辨率逐像素检查**
    - 许多城镇预设自带的 `bo_town`（`bo_sphere_collider`）会相对 3D 城池模型偏移 `3–4u` 导致点城心漏检，部分城堡甚至缺少 `only_collide_with_raycast` 与 `bo_town` 标签；建议为全图所有城镇、城堡、村庄与匪窝统一替换为对准 3D 模型中心的零禁用 `bo_barrier_sphere`（城镇/城堡保留 `bo_town` 标签以兼容攻城隐藏）。排查海岛防穿模时绝不能只看海面三角形的三个顶点高程（大三角的三个顶点都在水下但中间可能罩住整座海岛），必须在全分辨率高度图上逐像素栅格化检查每个可航行海面三角，把罩住海岛的安全面翻为不可通行 `Group 7` 岩礁，并将剩余航道内切岸的极窄干地像素压低到海平面以下。
21. **不要把大地图 `navmesh.bin` 的 `face_flags` 误写成 `0x10`（必须保持 `0xFFFFFF93`），也不要把 `Optional="true"` 模块写进 `<DependedModules>`**
    - 原版 `SandBox` 与 `NavalDLC` 大地图导航网格面的 `face_flags` 为 **`0xFFFFFF93`**；若误写为 `0x10`（抹除低位 `0x01/0x02/0x80` 与高位 `0xFFFFFF00`），虽然离线拓扑检查与据点悬停信息框均显示正常，但引擎原生寻路（`DoesPathExistBetweenFaces` / `CanPlayerNavigateToPosition`）会在全图恒返回 `false`，导致玩家彻底无法移动或进入任何村镇。每次导出 `navmesh.bin` 必硬验 `face_flags == 0xFFFFFF93` 并重建 3 份新鲜 CRC `DistanceCaches`。此外，部分第三方启动器会忽略 `<DependedModules>` 中的 `Optional="true"` 属性；应仅在 `<DependedModules>` 中保留官方硬依赖，将可选前置排序（如 `Bannerlord.Harmony`、`StoryMode`）全部放在 `<DependedModuleMetadatas order="LoadBeforeThis" optional="true" />`。

---

## 三、正确应该怎么做（全栈作图与二创实战要点）

### 1. 地形、水文与高程基准
- **统一海平面与内陆抬升**：设置 `<water_properties> water_exists="false"`，以可见大洋平面 + 无 `<body_flags>` 的 `bo_editor_plane`（`tag="snapped_water_body"`）统一锁定海平面 **`Z = 1.000 m`**；内陆适当抬升并平滑雕切出海口，避免低洼海岸被水面渗漫。
- **按真实引擎公式雕切河槽**：`river_generator` 的水面高程取决于以 `R = terrain_size × params[8]` 为半径的 `9×9` 高程均值减去 `TerrainHeightOffset` 并与 `params[4]` 取最大值。按该闭式公式配合矢量样条深 U 河谷，可同时保证岸边不露阶、河心不泛白。
- **开凿沙洲出海口前必先查高程**：先在高分辨率高度图上实测狭窄卡口（`< 1.8u`）再平滑深挖至 `H ≈ 0.35m`，不要误切旁边已有宽航道的真实半岛。

### 2. 远近景双轨视觉与 D3D11 安全 13 层 PBR
- **镜头距离自动过渡**：使用引擎原生 `vista_diffuse_blend_type="2"`、`vista_diffuse_blend_amount="0.880"`、`vista_blend_start="55.000"`、`vista_blend_end="185.000"`。贴地 `≤ 55u` 完全展示清晰全 2K PBR 地表，拉远 `≥ 185u` 平滑过渡为 8K BC7 卫星全貌，所有地表层使用 `albedo_factor_mode="2"`（乘法模式）并校色对齐卫星主色调。
- **全 2K 原生规范 PBR 封包**：漫反射统一 `2048² DXT1 + for_terrain`，法线统一 `2048² BC5 + is_bumpmap + for_terrain`（DirectX `nor_dx`），高光 `512² DXT1 + is_specularmap + for_terrain`（`R=0, G=Gloss, B=AO`），高度 `1024² BC4 + for_terrain`。
- **真宏观破平铺与高度混合边界**：`bigdetailmap_scale` 在着色器中作为除数使用，设 `bigdetailmap_mode="2"` + `scale=14.0..18.0` 即可实现大尺度自然渐变；在岩石、卵石河岸、古罗马石路与碎石土路开启 `use_transparency_of_ground_slope="true"` 让石块自然破草而出，但在带垄沟的农田层保持 `"false"` 以免沟谷透草形成斑马纹。
- **巧用 `L0` 零切片基底压低 D3D11 切片数**：`pbr_terrain.rs` 中 `L0` 自动承接全部剩余权重且占用 `0` 个权重数组切片。将主草地并入 `L0`、清空离岸纯深海节点 `L1..L12` 并去除极微弱隐形底噪，在连续 `4097²` 网格上用自顶向下 Porter-Duff 逆变换 `w_k = f_k / sum(f_0..f_k)` 写回 `WGHT`，即可零色偏、零接缝地将 13 层总切片稳定压在 `1,800` 以下（远低于 `2,048` 硬件红线），同时别忘给扩展层 `L9..L12` 在全部 256 个 `<node>` 写齐 `<variable layer="k" value="8" />` 并同步 `layer_is_used_mask_*`。

### 3. 四季雪雨、道路与植被
- **连续真四季雪雨图**：使用 `1024×1024` `snow_flowmap`，确保 `R` 通道跨海岸平滑连续、`B=255` 推到离岸深海再羽化，并按 GPU 三次方雪效公式验证盛夏 `0%`、深冬自然覆盖。
- **自然弯曲的历史路网**：采用 ≥16 方向干地 + 桥梁隧道图做两阶段共享主干路由（先生成主干树折扣权重，再连支线消除平行双轨），接干地约束有机 S 弯样条，确保 `100%` 联通桥梁且绝不渗入水体。
- **分树种比例植被**：按官方原版各树种真实比例缩放（阔叶树 `0.13..0.32`，松树 `0.62..1.14`），避开海面、蓝河、桥面、主干道与村庄外环生产道具，近景可用短视距零阴影野花提升层次感。

### 4. 四模式防旱地行舟导航、桥梁与浮力物理
- **四模式硬验收**：修改 `navmesh.bin` 后必用精确点在多边形内（PIP）+ 共享边算法同时验证 4 种模式：`Default`（带桥真实陆块）、`NoBridge`（去桥必须被大河隔断，绝不涉水）、`Naval`（仅保留真实有港海盆，分水岭用 `Group 22` 隔断）、`All`（全图单连通），且 7 项流形检查全部为 `0`、总面数控制在 `< 125,000`。
- **零旱地行舟 + 零陆军踩河双赢方案**：
  - 对干湿混合的海岸/河岸四边形与长边做硬锁 `≥ 2.05u` 的流形细分；
  - 用严格内点采样（不以岸线角点判含水）+ 全局 `NAVAL` BFS 连通校验 + `O(1)` 并查集 `NoBridge` 守卫（若翻为可行走陆地会合并两个被河隔开的陆块，则自动降落为不可行走的 `Group 7` 峭壁兜底）清除跨干地半岛的 `NAVAL` 面；
  - 岸线顶点贴边时，`River (11)` 贴蓝水外缘干岸线（防陆军踩水），`Sea (18)` 贴湿水线 `H < 0.985m`（防沿海干滩），全程硬锁所有 `NAVAL` 共享门边 `≥ 2.00u`。
- **双层立交木桥与高海拔河面浮力**：桥梁实体选用开放高净空木桥并挂 `agent_only` 物理；上层 `Bridge (17)` 收窄至物理桥面以内、下层 `UnderBridge (25)` 用 `O(N³)` 最优 DP 去星三角剖分确保零窄星零碎片且与上层零共享边；在最终版导航生成后，用精确 OBB 覆盖检测为全部高海拔河面补齐紧贴河槽的 `bo_editor_plane` 浮力条，做到 `0` 沉船、`0` 干岸戳出、`0` 戳桥面。

### 5. 玩法适配与发布前离线自检清单
- **沙盒全剧本与故事/战帆兼容**：确保原版 9 大王国各有城镇、城堡、港口城镇与邻国，82 支贵族家族全员有封地，双 XSLT（`factions / kingdoms`）家城零悬空，藏身处仅使用含完整双兵种的原版匪帮文化，50:50 左右平衡港城与陆城避免商队全海无陆，全部港城配齐战帆 `BlockadePositionScript` 封锁弧线。
- **发布前必检项**：① 7 项流形全 `0` & 4 模式连通；② `D3D11` 权重切片 `≤ 1,950` & 全部地形贴图带 `for_terrain` 且格式合规；③ 三份 `DistanceCaches` 通过 C# 反序列化仿真且 `Naval` 覆盖 `100%` 海河面；④ 所有 `.rdc` 未压缩（`flag=0`）无孤儿文件；⑤ 清理模块内与系统盘 `ProgramData` 两处旧着色器缓存；⑥ 打包为标准两层根路径 `<ModId>/SubModule.xml`。

---

## 四、二次创作与开源许可
- **自由使用与二次创作**：本张大地图开源发布，欢迎任意个人、Mod 团队或 AI 开发者自由使用、魔改、提取参考或集成到自己的大型历史/架空 Mod 中。
- **外部开源素材署名**：如在二创中继续沿用了源自 Sentinel-2、Copernicus DEM、ESA WorldCover、Itiner-e / DARE 或 Poly Haven 的数据与贴图，请保留 `ATTRIBUTION.md` 中的对应开源协议与原作者署名。
