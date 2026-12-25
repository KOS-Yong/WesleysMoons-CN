# 更新日志

## 0.0.6

- 补充 GitHub 源码仓库链接；汉化规则、字幕、配置与玩法行为无变化。

## 0.0.5

### 汉化规则目录归类

- `custom-localization` 下按翻译类型建立子目录：物品、敌人、扫描节点、交互提示、HUD 提示、星球导航、环境文本、加工台、剧情媒体、配置面板；前置汉化会递归读取子目录中的 `.cfg`。
- 跨类型的运行时正则兜底统一放入 `dynamic-fallback`；后续新增或修改规则先按类型放入对应目录，只有跨类型兜底才进入 `dynamic-fallback`。
- 本次仅整理 Wesley 专属规则文件，其他整合包模组配置不迁入发布包。

### 规则容量与字幕配置

- `MaxRegexRules` 调整为 `4096`；本包当前正则约 1464 条，测试整合包全部规则合计约 2050 条，保留后续补全余量。
- `CollectUntranslatedText` 保持关闭，正常游玩不收集未翻译文本。
- 字幕字号定为 `32`；空白软盘 `disk/disc` 两种写法的手持名与丢弃提示兜底规则已纳入。
- 补全 `Glass of glass'os`（玻璃脆圈杯）丢弃提示兜底规则。
- 补全三角定位提示标题 `Recommended locations` 及坐标列表中的星球名规则。
- 补全 `Donnahue's note`（唐纳休的笔记）在丢弃提示中紧贴中文动词时的无词边界规则，兼容撇号与无撇号拼写。
- 补全 `Cavil's keycard`（卡维尔钥匙卡）在丢弃提示中紧贴中文动词时的无词边界规则，兼容撇号与无撇号拼写。
- 补全玫瑰神庙路线确认提示 `Routing to the Junic Temples`；补全外部仪式圈警告短句的尾随换行变体 `Hide`、`Goodbye`，以及损坏排版的撞击位置 `Est mat d im act l cat on: 132-Trite`。

### 移除终端星球分类工具

- 移除独立配套插件 `V81MoonCatalogueSorter` 及其配置 `local.v81.mooncatalogue.cfg`；终端 `moons` 列表恢复默认排列，不再插入“原版星球 / 模组星球”分区标题。
- 保留星球名称、双语别名、天气与导航汉化规则；本次只移除分区排序工具，不改星球译名。

### 剧情阵营名一致性

- 剧情日志与录像带字幕中的阵营名统一以 `Triton 军方` 为准，原误写的 `Titan 军方` 已更正。

### 航线提示与日志通知补全

- 多航线提示正文 `Discovered: Infernis, Motra, Asteroid-13` 改为精确条目，优先整句替换为 `发现：熔岩炼狱（Infernis）、雪峰监狱（Motra）、小行星13号（Asteroid-13）`；避免整句规则被通用星球名词规则提前截断。
- 补全磁带日志收集通知中的星球名规则，覆盖 `Asteroid-13`、`Infernis`、`Atlantica`、`Acidir`、`Etern`、`Gratar`、`Utril`、`Empra`、`Motra`、`Gloom`、`Oldred`、`Filitrios`，通知前缀保留现有中文，名称显示对应中文译名。

### 新增电视语音字幕

- 补全 **Expanded Facility 可交互电视（TvInteract）** 两条 Westerman 语音字幕：
  - 成功结果：`WestermanVo6WinNew`，暂定配置 `expanded-facility-tv-westerman-win`，共 11 条，覆盖约 39.0 秒。
  - 失败结果：`WestermanVo6FailNew`，暂定配置 `expanded-facility-tv-westerman-fail`，共 15 条，覆盖约 40.8 秒。
- 两条规则按音频片段名精确匹配，不绑定场景对象名；新增配置与既有字幕配置的文案、时间轴相互独立，不改动回轨道清空录像带字幕的会话逻辑。
- 电视语音使字幕库由 **90 个配置、914 条字幕**扩充为 **92 个配置、940 条字幕**，本次净增 2 个配置、26 条字幕。

### 新增剧情与受害者语音字幕

- 按确认范围补全第一组清晰剧情台词与第二类受害者哀求/随机语音，共新增 **50 个字幕配置、108 条字幕**；连同电视语音，0.0.5 字幕库由 **92 个配置、940 条字幕**扩充为 **142 个配置、1048 条字幕**。
- 剧情台词：
  - 帝皇之城阶段二广播（`Phase2Start`）：4 条，覆盖约 14.3 秒。
  - 玩具店蛋糕语音（`CakeTalk2`）：2 条，覆盖约 4.0 秒。
  - 美术馆看守人语音（`kenjinitsthecaretaker`）：2 条，覆盖约 5.8 秒。
  - `vo8` 已被既有 `empra-cutscene-vo8` 配置覆盖，本次不重复建立规则。
- 受害者语音按场景分组：
  - **Expanded Facility**：13 个配置、25 条，覆盖 `VictimVo2`–`VictimVo5`、`VictimVo7`–`VictimVo15`。
  - **Extended Mineshaft**：20 个配置、45 条，覆盖随机哀求、传送带、掩埋、准备、受伤等语音。
  - **Extort Scene**：14 个配置、30 条，覆盖 `VictimBeg1`–`VictimBeg14`。
- Expanded Facility 与 Extended Mineshaft 存在同名 `VictimVo*` 片段；新增规则同时校验播放对象名，Expanded 匹配 `Audio Source` 一类对象，Extended 随机语音匹配 `GuyRandomVo`，避免两个场景互相错配。
- `VictimVo1`、`VictimVo6`（Expanded Facility）语音识别未得到清晰台词，未建立空字幕规则；敌方叫声、呼吸/研磨/吞咽声、恐怖庄园收音机、环境音乐与机关音效继续按排除范围处理。

### 变体怪物扫描标签补全

- 补全 **22 条变体怪物/敌人及衍生武器扫描标签**，并补充 **10 条内部敌人名兼容规则**，统一写入 Wesley 专属 `wesley-enemies.cfg`；测试整合包与发布暂存包文件哈希一致，无重复规则、空译文或正则编译错误。
- 扫描标签对齐既有内部译名与原版基础怪物叫法：
  - `Assimilation tendrils` = 同化触须
  - `Springwater Hotfish` = 熔岩鳐
  - `Bracken?` = 宇宙花人？
  - `Backwater Aquafish` = 碧水鳐
  - `Backoiler Spillfish` = 油污鳐
  - `Backwater Cryofish` = 寒冰鳐
  - `Droop` = 垂落人
  - `void-head` = 暗泉
  - `Black and white confetbees` = 黑白彩纸蜂
  - `Contaminated Snare flea` = 污染抱脸虫
  - `Skinned Thumper` = 剥皮爬行者
  - `Lasso man` = 奔跑套索
- 暂定译名，待 Wiki 或游戏内核对后精校：
  - `Cadaver monstrosity` = 尸骸巨兽
  - `Exterminator` = 清剿者
  - `Blatodara swarm` = 布拉托达拉群
  - `Rat` = 老鼠
  - `Cosmic bracken` = 宇宙花人
  - `Forest Elder` = 森林长者
  - `Shadow creature` = 暗影生物
  - `White mold` = 白色霉菌
- 变体衍生武器/弹药扫描标签：
  - `Spooky double-barrel` = 幽灵双管霰弹枪
  - `Spooky shotgun shell` = 幽灵霰弹弹药
- 内部敌人名兼容规则覆盖 `LavaStingray`、`AquaStingray`、`OilStingray`、`CryoStingray`、`CosmicFlowerman`、`DroopMan`、`Confetbees`、`BlackwhiteConfetbees`、`ContaminatedCentipede`、`RunningLasso`，供命中反馈、图鉴或其他读取 `enemyType.enemyName` 的场景显示中文。
- 场景道具、机关、玩家尸体、陷阱枪械、收音机与画作机关未纳入敌人规则；`Lurker` 当前挂在陷阱门对象下，敌人归属待游戏内确认后再补规则。敌人扫描面板中的长篇英文图鉴/描述暂未纳入本轮名称补全，待确认范围后再单独翻译。

### 室内扫描节点与副标题补全

- 复核 WesleysInteriors 配套室内包与变体包中的扫描标签、物品名和副标题，新增 18 条 Wesley 专属扫描规则，写入 `wesley-scan-nodes.cfg`；除表情符号 `:)` 外，当前 bundle 内可提取的扫描标签、敌人名、物品名与静态副标题均已被规则覆盖。
- 扫描标签：
  - `Article shredder` = 粉碎机
  - `Button` = 按钮
  - `Secure door` = 安全门
  - `Mysterious painting` = 神秘画作
  - `Plasma apparatice` = 等离子装置
  - `Void tattered metal sheet` = 虚空破旧金属片
  - `Void wedding ring` = 虚空婚戒
  - `Rigged Double Barrel` = 改装双管霰弹枪
  - `Bloody double-barrel` = 血腥双管霰弹枪
  - `Bloody Shotgun shell` = 血腥霰弹弹药
  - `Welcome home trap` = 归乡陷阱
  - `Trap weight` = 陷阱配重
  - `Toxic apparatus` = 有毒装置
- 扫描副标题：
  - `Can be accessed from terminal` = 可从终端访问
  - `Disable here` = 在此停用
  - `Charges batteries` = 可给电池充电
  - `Breakable` = 可破坏
  - `Explosive` = 易爆
- 原版通用地雷、炮塔、尸体标签与动态价值文本由原版/前置汉化处理；恐怖庄园三台收音机、`Lurker` 归属和长篇敌人图鉴描述仍按待确认范围保留。

### HUD 警告与配套提示补全

- 补全命运物品触发后的红色警告正文：`A Cosmic Entity of unknown power has turned it's focus towards this planet.` 译为“一个力量未知的宇宙实体已将注意力转向这颗星球。”；该正文分布在 9 个场景 bundle 的 `AlterActivator`/种子触发对象上。
- 旧动态规则只把单词 `Unknown` 译作“未知”，曾被审计误判为整条正文已覆盖；本次新增整句精确规则，避免正文仍以英文残留。
- 同步补全 HUD 弹窗标题与正文：
  - `Route Discovered!` = 发现航线！
  - `Error` = 错误；`Not enough credits to purchase this item.` = 信用点不足，无法购买此物品。
  - `To read the manual:` = 阅读手册：；`Press Z to inspect closely. Press Q and E to flip the pages.` = 按 Z 近距离查看，按 Q / E 翻页。
- 补充 Oldred 场景裸交互提示 `go` = 前往；新增规则分别写入 Wesley 专属 `wesley-hud-tips.cfg` 与 `wesley-interaction-tips.cfg`，未混入其他模组配置。
- 补全大炸药手持交互提示：`Light fuse: [LMB]` 译为“点燃引线：[LMB]”；点燃后的 `Throw/扔出 dynamite: [LMB]` 译为“扔出大炸药：[LMB]”，兼容 `Big dynamite` 与已中文化动词。
- 已按当前 Wesley 规则复核审计清单中的交互/提示文本；本次新增规则已同步测试整合包与发布暂存包。枪械保险提示的既有措辞差异打包前单独核对。

### 美术馆商店空位标签补全

- 商店空槽脚本字段 `emptyString` 与已购字段 `purchasedString` 补入 Wesley 专属规则：`Empty` = 空置；`Purchased!` = 已购买！。既有 `Empty haunted relic`（空置幽魂圣物）规则保持不变，不被独立 `Empty` 规则覆盖。
- 商店目录复核补全四条 Wesley 物品名：`Golden cup` = 金杯；`Homemade flashbang` = 自制闪光弹；`Toy robot` = 玩具机器人；`Weed killer` = 除草剂。通用 `Ammo`、`Shotgun`、`Boombox`、`Radar-booster` 等原版/通用工具仍由前置或原版汉化处理，未在本包重复编写规则。
- 截图中的黄色宣传海报 `BuymeSignButCool`（512×512）文案 `HEY YOU / THIS ITEM IS AWESOME GET IT NOW` 属于烘焙像素贴图，普通 cfg 正则/精确规则无法匹配；经确认，海报不做资源级汉化，不打包贴图、PNG 或 bundle 替换，保留原版英文。
- 同场景 `Note` 留言牌、`GiftShop` 店招、`Discount` 折扣牌、棋盘 `Start` 小标签，以及翻译机屏幕烘焙文字一并列入不处理范围；后续不再为这些像素贴图规划运行时替换方案。

### 录像带名称统一中文显示

- 按游戏内反馈，23 条剧情录像带在手持/丢弃/扫描提示中统一显示为中文译名 +“录像带”，标签与下方星球副标题保持一致；例如 `Infernis videotape` 显示为 `熔岩炼狱 录像带`，`Bury the child videotape` 显示为 `埋葬孩童 录像带`。
- 除精确物品规则外，另在 `wesley-dynamic-regex.cfg` 增加手持提示兜底正则，同时匹配英文 `videotape` 和已被通用规则译成的“录像带”后缀，避免部分录像带因原始提示词存在空格、省略号或变体撇号而残留英文。
- 录像带下方的星球副标题、航线弹窗、剧情日志与星球导航沿用现有中文译名；`56-Vow` 在任务简报字幕与相关剧情日志中保留原名，不再音译为“瓦奥”；录像机与插入录像带提示未改动。
- 规则写入 Wesley 专属 `00-wesley-tape-names.cfg`、`wesley-items.cfg` 与 `wesley-dynamic-regex.cfg`；测试整合包与发布暂存包对应文件哈希一致。测试包旧聚合配置中残留的录像带旧音译、通用星球名规则已标注停用，发布暂存包不包含该旧聚合文件。

### 结局票券收集横幅补全

- 修复收集横幅中结局票券后缀仍显示英文 `ticket` 的问题；`Grind the deluded ticket`、`Incinerate the lies ticket`、`Medicate the unwell ticket`、`Reshape the incapable ticket`、`Teach the disloyal ticket` 及撇号变体统一显示为“「译名」票券已收集！”。
- 除五条全名正则外，在 `wesley-dynamic-regex.cfg` 增加独立 `ticket` 兜底规则，覆盖物品名先被拆译、后缀残留在横幅中的情况；测试整合包与发布暂存包动态规则哈希一致。

### 大型材料收集横幅补全

- 补全收集横幅中大型材料残留英文的问题：`Large plastic stock` = 大塑料；`Large wire roll` = 大线卷；`Large cable rolls` = 大电缆卷。
- 三条规则写入 Wesley 专属 `wesley-dynamic-regex.cfg`，与既有精确物品译名保持一致；测试整合包与发布暂存包动态规则哈希一致。

### 其余 Wesley 物品收集横幅兜底补全

- 排查确认：收集横幅/HUD 奖励行回退物品名时，不一定命中扫描/手持标签的精确规则；本次为 `wesley-items.cfg` 中仍缺动态兜底的 Wesley's Moons 物品统一补全名正则，不引入其他模组物品。
- 共新增 **468 条**动态物品名规则，覆盖剧情道具、变体怪物部件、材料、工具、手办/玩偶、钥匙、日志/录音与 Wesley 专属装备；撇号、连字符与空格变体均可命中。
- 补全后动态规则共 **1055 条**，两包 `wesley-dynamic-regex.cfg` 哈希一致，离线正则编译无错误；海报、标牌、店招、棋盘 `Start`、翻译机屏幕等烘焙贴图仍不做资源级替换。

### 手持提示译名补全

- 补全手持丢弃提示中去掉冠词后的 `great mystery` 译名，显示为“巨大谜团”；原始扫描/物品名 `The great mystery` 仍沿用既有规则，规则写入 Wesley 专属 `wesley-items.cfg`，测试整合包与发布暂存包哈希一致。
- 补全 `Cunningham's visit` 在丢弃提示中紧贴中文动词时的匹配：原词边界规则在“丢弃Cunningham's visit”这种无空格拼接下不成立，新增无词边界子串规则与撇号变体，显示为“坎宁安来访记录”。

### 翻译机屏幕贴图处理说明

- 翻译机屏幕上的 `[Insert log]`、`>Translate` 与状态文字属于烘焙在 `corescene.lethalbundle` 贴图中的像素文本，普通 cfg 规则无法匹配。
- 原计划通过运行时插件替换这四张烘焙屏幕贴图；实测材质/贴图遍历替换会带来卡顿，该方案已废弃，未纳入 0.0.5 发布包。
- 对应插件 DLL、中文 PNG 与构建残留已从测试整合包和发布暂存包移除；翻译机物品标签与交互提示仍保留 cfg 规则，屏幕烘焙英文保持原版。

### 命运物品标签前缀调整

- 六件结局命运物品的扫描 / 手持标签不再叠加 `命运之物：` 前缀，避免与下方 `Destiny item` 副标题重复；标签只显示原中文译名：
  - `Mycete case` = 菌类标本箱
  - `Chunk of harold` = 哈罗德碎块
  - `Stone of purification` = 净化之石
  - `Secret coordinates` = 秘密坐标
  - `Very secret coordinates` = 绝密坐标
  - `Harrington's research 4` 及兼容拼写 = 哈林顿研究记录 / 研究 4 / 研究日志 4
- 下方副标题 `Destiny item` 仍译为“命运物品”，获得记录 `Destiny item obtained` 仍译为“获得命运物品”。
- 哈林顿研究 1～3、普通坠落日志与未标记 `Destiny item` 的种子 / 装置类物品不添加命运标签。
- 研究 4 专属规则仍前置，通用研究规则排除编号 4，并补齐撇号 / 无撇号、`research log 4` 兼容拼写。

### 待游玩验收

- **录像带名称**：手持各剧情录像带时，确认丢弃/查看/扫描提示与下方副标题统一显示为中文译名 +“录像带”，例如 `熔岩炼狱 录像带`；航线与日志中的星球名不受影响。
- **巨大谜团**：手持 `The great mystery` 时，确认丢弃提示中的物品名显示为“巨大谜团”，查看提示保持中文。
- **命运物品**：核对六件结局命运物品标签只显示中文译名，下方副标题显示“命运物品”；确认标签不重复出现 `命运之物：` 前缀，哈林顿研究 1～3 和未标记支线材料也不被误标。
- **冷雾密林（Release）/ Expanded Facility**：进入试炼设施触发受害者随机语音，确认哀求、呼救、受伤类短句按时间轴显示中文；可交互电视成功/失败语音仍需分别核对。
- **Extended Mineshaft**：核对随机受害者语音、传送带语音、掩埋语音、准备语音与受伤语音的字幕是否随场景播放显示。
- **Extort Scene**：核对 `VictimBeg1`–`VictimBeg14` 哀求短句是否显示中文，重点听辨破碎残句的语气与上下文是否通顺。
- **剧情台词**：核对帝皇之城阶段二广播、玩具店蛋糕语音、美术馆看守人语音的中文显示与台词含义。
- **变体怪物扫描**：到对应室内/地表场景扫描同化触须、熔岩鳐、宇宙花人、碧水鳐、油污鳐、寒冰鳐、垂落人、暗泉、黑白彩纸蜂、污染抱脸虫、剥皮爬行者、奔跑套索、尸骸巨兽、清剿者、布拉托达拉群、老鼠、宇宙花人（Cosmic bracken）、森林长者、暗影生物、白色霉菌，以及幽灵双管霰弹枪与幽灵霰弹弹药，确认扫描标题显示中文；暂定译名需结合实际外形与 Wiki 再精校。
- **室内扫描节点**：在 Extended Mineshaft、Expanded Facility、玩具店、温室、美术馆、橡胶房等场景核对粉碎机、按钮、安全门、神秘画作、等离子装置、虚空破旧金属片、虚空婚戒、改装双管霰弹枪、血腥双管霰弹枪、血腥霰弹弹药、归乡陷阱、陷阱配重、有毒装置，以及终端访问、停用、充电、可破坏、易爆等副标题。
- **HUD 与配套提示**：触发命运物品/种子触发对象后，确认红色警告正文显示“一个力量未知的宇宙实体已将注意力转向这颗星球。”；再核对购买失败提示、录像带结束后的“发现航线！”弹窗、手持手册时的近距离查看/翻页提示，以及大炸药“点燃引线”和点燃后“扔出大炸药”提示。
- **玫瑰神庙**：确认路线确认提示显示“正在前往玫瑰神庙”；外部仪式圈触发的警告/求救短句与撞击位置排版文本显示中文。
- **美术馆商店标签**：在空商店槽位扫描确认显示“空置”；购买商品后确认提示显示“已购买！”；商店目录中核对金杯、自制闪光弹、玩具机器人、除草剂四条物品名显示中文。黄色海报、留言牌、店招、折扣牌与棋盘 `Start` 按已确认范围保留原版英文，不纳入本次贴图验收。
- 失败段电视台词“在看幼儿把方块往圆孔里塞”、`Phase2Start` 中未核实的生物/代号名 `Pistachiocyphus`、部分受害者破碎残句（如 `VictimBeg7`、`VictimBeg10`、`VictimVo11`）均为语音识别暂定译文，待 Wiki 或原文核对后精校；未核实代号保留英文，不强行音译。

### 打包状态

- 0.0.4 已交付压缩包不回改；本次 0.0.5 已核对版本号、字幕库统计、规则文件、更新日志与包结构。
- 0.0.5 发布包按 Thunderstore 规范生成；游戏内语音、场景标签仍可在后续游玩中慢慢核验。

## 0.0.4

### 新增录音字幕

- 新增 **矿工随机录音（Random Miner's Recording）** 中文字幕，共 10 条，覆盖约 27 秒的完整录音。
- 新增 **索洛弗录音（Solover's recording）** 中文字幕，共 11 条，覆盖约 35.5 秒的完整录音。
- 新增 **那个实体（The entity）** 中文字幕，共 45 条，覆盖约 134 秒的完整录音。
- 新增 **坎宁安来访记录（Cunningham's visit）** 中文字幕，共 24 条，区分 G.A.R.Y. 与坎宁安对白，并保留剧情中的 `[数据损坏]` 提示。
- 四段录音均按实际语音时间轴对齐中文日志；匹配规则同时限定物品对象与音频名，兼容运行时 `(Clone)` 对象，不影响原有字幕。
- 字幕库由 **82 个配置、796 条字幕**扩充为 **90 个配置、914 条字幕**；0.0.4 内先后补全八段录音/消息字幕，新增 8 个配置、118 条字幕。

### 字幕播放修复

- 修复 Galetry 播放录影带后，回到轨道时最后一句字幕可能冻结并残留到下一局的问题。`V81CassetteSubtitles` 更新至 **1.5.7**，在飞船进入轨道、准备再次降落时自动结束并清空当前录影带字幕会话；仅清理录影带会话，不影响手持录音字幕、已有字幕文案或时间轴。

### 材料与加工台

- 参考 Wesley's Moons Wiki 校正 16 件材料名称：塑料、铜线、电路板、锂电池、橡胶卷、化学品罐、电缆、钢锭，以及大线卷、电路板箱、大电缆卷、大橡胶卷、大锂电池箱、大化学品罐、大钢条、大塑料。
- 同步加工台屏幕、配方列表、材料需求与制作确认提示中的材料译名，修复材料及配方界面残留英文。

### WesleysInteriors 与场景交互

- 将 **WesleysInteriors** 配套模组的交互提示和日志纳入汉化范围，覆盖 138 组场景交互提示。
- 补全动态计数、验尸目标、死亡原因、皇城谜题、诅咒硬币讯息，以及钥匙、拉杆、机关、电梯等操作提示。
- 完善按键提示匹配，兼容原始大小写、全大写 UI，以及 `[LMB]`、`[E]` 等按键形式；为短提示 `Go up : [E]` 增加精确规则，避免被运行时短文本过滤跳过。
- 海莉·罗伯逊日志（RRLogs）已纳入剧情日志汉化并验证完整中文显示。

### 扫描标签、日志与界面文本

- 补全酸液罐（ACID TANK）、天穹秘境守望者（WATCHER OF COSMOCOS）、哈林顿研究记录（HARRINGTON RESEARCH）等扫描标签。
- 修复哈林顿研究记录、坠机日志及相关日志通知中的英文残留、大小写和编号显示问题。
- 剧情日志弹窗与录像带字幕中的星球名、人物名统一为新版中文译名；暂未确定合适译名的阵营与机构名（如 Triton 军方）恢复默认英文。
- “发现航线”弹窗与位置提示改为“数字+中文名（英文名）”格式，如 `位置：46 熔岩炼狱（Infernis）`；已覆盖全部 Wesley 星球与本体星球（65 个）。

### 兼容性与稳定性

- 将 19 条使用负向后顾、会被当前运行时配置解析器跳过的规则改为等效前缀捕获写法，无需修改运行时 DLL。
- 汉化规则同时兼容原版主题与 Y4NGZUI 一类会将文本转换为大写的 UI；本次仅包含配置层兼容，不包含 Y4NGZ 提示条代码旁路补丁。
- 已同步检查物品、材料、交互、日志、谜题与字幕规则，避免新增规则重复匹配或影响既有正常文本。

### 同化者消息录音字幕

- 补全四段 Hyx 同化者消息录音字幕：**译文消息 1（Translated message 1）**、**译文消息 2（Translated message 2）**、**译文消息 3（Translated message 3）**、**译文消息 4（Translated message 4）**。
- 四段录音分别对应音频 `Hyxlog1`–`Hyxlog4`，时长约 38.0 秒、40.3 秒、42.1 秒、53.3 秒；字幕配置按物品对象与音频名双重匹配，不改动既有 86 个字幕配置的时间轴和文案。
- 字幕库由 **86 个配置、886 条字幕**扩充为 **90 个配置、914 条字幕**，本次净增 4 个配置、28 条字幕。
- 第 1–3 段中文正文以现有 `HyxLogs.json` 分段为准并对齐语音时间轴；第 4 段未在日志、备份、翻译资料、Wiki 数据和本体序列化字段中找到英文原文，当前字幕为语音识别后的暂定译文，待原文确认后精校。

### 敌人、变体与星球名称

- 补全本体及配套室内包敌人/变体名称，覆盖尸花、同化生长体、感染地堡蜘蛛、黑豹、套索、蛛头、鳐鱼、狒狒鸭，以及漂浮头颅、冰海利维坦、同化员工、微笑者、吱嘎怪、蜂刺、长者、镀金小丑、尸爬行者、暗泉、攫取者、老鸟、剥皮爬行者、失控面具人/变体、持钥胡桃夹子、玩具脸小丑等。
- 修正 `Calist` 旧译“卡利斯特”为“坍塌皇城”；`Enable secondaries` 由“启用副武器”修正为“启用次要目标”。
- 星球别名 `Researcher_6_x1753B` 临时对应 Wiki 在建页 `ResearcherxB`，暂译“研究员xB”，待 Wiki 正式名称确认后精校。
- `Rataratus` 暂未找到 Wiki 正式中文名或可靠译名依据，本次不强行翻译，保留待后续确认。

### 模组配置面板

- 补全 WesleysInteriorTools 配套配置项标签与说明：次要目标、试炼、玩具店、单人/难度奖励倍率、奖励价值、室外胡桃夹子生成、试炼生效星球等。
- 补全 JLL 日志级别、全局过场开关等说明；配置项标签、开关说明与现有中文面板保持同一排版。
- 本次配置规则只写入 WesleysMoons_CN 专属配置文件，未混入其他模组的 cfg 文件。

### 扫描标签与交互提示

- 补全本体/配套场景中的扫描标题与副标题，包括迫击炮控制台、烧毁的消防出口、天界大脑、结晶系列物品、核心装置、老鸟、不稳定核心加热器、原子弹、孤独听者、神秘物品、存在体 1、引爆器、酸液储罐/泵、悬挂地雷、血井、祭坛、哀嚎头颅、海莉·罗伯逊等。
- 补全查看、进入、发射、装填、使用收银机/喇叭/钥匙/遥控器/吹风机、切换激光/灯光、喷洒、刺击、挤压、获取日志、关门、摇铃、出售物品、确认、戴上面具等整行交互提示；按键位 `[LMB]`、`[RMB]`、`[E]` 等以捕获组保留。
- 配套室内场景补充高级警棍挥击、拉动阀门、转动中等提示；原有已覆盖的基础敌人、通用废料和通用动作不重复写入 Wesley 专属规则。

### 场景文本与配套室内内容

- 补全 Berunah 场景诗句、Oldred 留言与诊断短提示、警报/门控电源等可读场景文本。
- 补全 WesleysInteriors 配套场景文本：目标数值、尸体验尸说明、死因、玩家编号、纪念捐赠诗句、转动状态等。
- 终端订单确认、取消和请求购买消息由前置动态终端规则处理，本次未在本包重复编写；BIOS 长启动日志包含设备编号、CPU 型号和占位字段，本次仅补可读诊断短行，长块待后续逐条核对，避免误译设备编号。

### 验收状态

- 已校验字幕 JSON 可正常解析，新增 4 个配置与 28 条 cue 无空文本、无时间轴倒置；Wesley 专属 cfg 全部正则编译通过，无重复精确规则冲突。
- **已验收**：四段译文消息录音（**译文消息 1–4 / Translated message 1–4**）字幕播放正常；飞船回到轨道后，当前录像带字幕自动结束并清空，未残留到下一局。
- **待游玩复查**：敌人/变体名称、扫描标题与副标题、整行交互提示、WesleysInteriorTools 与 JLL 配置说明、Berunah/Oldred 及配套室内场景文本；旧版四段录音、16 件材料与加工台、既有交互/扫描/航线译名、原版主题与 Y4NGZUI 大写化兼容，也需在实际流程中继续观察。
- **待精校**：译文消息 4 暂为语音识别暂定译文；`Researcher_6_x1753B` 暂译“研究员xB”；`Rataratus` 暂缺可靠中文译名；BIOS 长启动日志仅补可读诊断短行，长块待后续逐条核对。
- **兼容性说明**：规则兼容原版主题与 Y4NGZUI 一类大写化 UI；Y4NGZ 提示条旁路补丁属于其他工作任务，未混入 WesleysMoons_CN 目录。
- 本版本号为 **0.0.4**；规则文件已同步测试整合包 `V81_Yz_Wesleys_Moons`。

## 0.0.3

- 新增地图揭示语音字幕：`AtlanticaReveal`、`MaprevealDuckstroid`、`LecaroReveal`、`UtrilReveal`、`CubatresReveal`、`ThalassoReveal`（对白原文取自 Wesley's Moons Wiki）。
- 新增 Empra 过场动画字幕：`vo1`–`vo8`、`TerminateAllIntruders`。
- 新增 Berunah 剧情/过场字幕与交互语音：`TheVoiceStart`、`Final vo1-2`、`Final vo2`–`vo4`、`TheVoiceEnd`、`TheVoiceHelp_*`。
- 字幕库更新为 82 个字幕配置、796 条字幕。
- 按 Wesley's Moons Wiki 的环境与设定重新校对全部星球译名。
- 新增本模组专属字幕字号配置 `[字幕样式] 字幕字号`（`V81.CassetteCaptions.cfg`，默认 22，范围 12–72，修改后立即生效），未写入前置模组的配置文件。
- 将 `屏蔽违禁词` 从主汉化前置模组 `Aueser.LCChineseProject.cfg` 的 `[Other]` 区迁移到本模组自己的 `V81.CassetteCaptions.cfg` → `[字幕内容]`，与字幕位置、字幕字号统一在 `WesleysMoons_CN` 配置面板下管理，并清理前置配置中残留的旧条目。
- 字幕位置配置新增 `显示字幕预览` 开关，开启后在字幕位置显示“这是一条测试字幕”，便于调整位置、区域大小和字号；关闭后恢复正常字幕。
- 移除 Galetry 写死的“收购价 30%”提示，改为“展厅可出售废料”，避免与 Company 动态收购价显示不一致。
- 剧情日志弹窗与录像带字幕中的星球名、阵营名、人物名统一替换为新版中文译名（如 Cosmocos→天穹秘境、Etern→永劫沙海、Trite→焦土城墟、Hyxellia→希克塞利亚等），并修正“发现航线”弹窗位置残留英文。
- 模组包整体整理：补齐 `V81BeltBagSellGuard`、`V81DepositDeskGuard`、`V81MoonCatalogueSorter` 三个配套插件及说明。

## 0.0.2

- 新增“找回的秘密日志”录音字幕，字幕库更新为 58 个字幕配置、711 条字幕。
- 录像带与录音字幕中的地名、星球名和人名保留英文，并统一中英文间距。
- 补全录像带标题提示、Cunningham / Geoffrey / Harrington 日志名匹配、Wesley 星球环境描述与百叶窗开关等汉化规则。
- “发现航线！位置：”后的星球名统一保留原英文。
- 提高规则上限：`MaxRegexRules = 1024`、`MaxIgnoreCaseRules = 8192`。
- 同步最新版 `V81RuntimeRegexPatcher` 与字幕位置配置。
- 从 manifest.json 的前置依赖中移除 Magic_Wesley-Wesleys_Moons，安装本汉化时不再强制解析 Wesley's Moons 本体。

## 0.0.1

- 首个发布版本，为 **Magic_Wesley-Wesleys_Moons** 提供简体中文本地化。
- 包含 Wesley's Moons 物品名称、模组配置面板（含 Alcatras JLL 配置项 `Banana launcher mode` 等）、星球与导航信息、剧情日志及录像带/录音字幕。
- 内置 34 份 Wesley 剧情日志 JSON，57 个字幕配置、698 条字幕。
- 附带 `V81RuntimeRegexPatcher`、`V81CassetteSubtitles`、`V81QuestTapeTerminalEnglish` 三个必要运行时插件。
- 字幕位置设置集成到 LethalConfig 的 `WesleysMoons_CN` 配置面板。
- 清单声明依赖 `BepInEx-BepInExPack-5.4.2100`、`Aueser-LC_Chinese_Project-3.4.1`、`AinaVT-LethalConfig-1.4.6`、`Magic_Wesley-Wesleys_Moons-7.0.18`。
