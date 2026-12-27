# Wesley's Moons 中文汉化包（WesleysMoons_CN）

《Lethal Company》**Magic_Wesley-Wesleys_Moons（Wesley's Moons）** 的简体中文语言扩展，提供物品名称、模组配置面板、星球与剧情内容、录像带/录音字幕。

> **测试说明**：本汉化由 AI 生成并经人工校正，目前处于测试阶段，后续持续更新。交流 QQ 群：**1135347402**。
> **源码仓库**：<https://github.com/KOS-Yong/WesleysMoons-CN>

> **前置依赖**：**BepInExPack 5.4.2100**、**Magic_Wesley-Wesleys_Moons 7.0.18**、**Aueser-LC_Chinese_Project 3.4.1**、**AinaVT-LethalConfig 1.4.6**。使用 Thunderstore / r2modman 类管理器安装时会自动解析这些前置（含 Wesley's Moons 本体及其依赖链）；手动安装时请先安装对应版本。

## 包含内容

- **物品汉化**：Wesley's Moons 的物品与废料名称、剧情日志物品、录像带、票券、软盘与关键物品名称。
- **模组配置面板**：Wesley's Moons 相关的 LethalConfig / WesleyMoonScripts / JLL 配置标签与说明，以及 Alcatras 的 JLL 配置项（包括 `Banana launcher mode`、`Gimmicks` 等）。
- **星球与导航**：Wesley 星球名称、星图显示、星球信息面板、发现航线提示、HUD 提示框（新星球、结局、命运物品、次级航线、终局警告等）与扫描节点提示（桥、断桥、枯树、可推动、酸液罐、天穹秘境守望者、哈林顿研究记录等）。
- **物品与互动提示**：Wesley 物品名称与批量物品映射，手持/互动 HUD 的物品说明（原料物品、命运物品、易碎品、注射剂剩余次数、卡片小游戏、吊车与迫击炮等操作提示），以及场景交互节点的中文提示（推车、提取数据、净化和祭坛互动、电梯与吊车操作等）；加工台屏幕的材料列表、可制作配方与制作确认提示；WesleysInteriors 的场景交互、动态计数、验尸目标、谜题与诅咒讯息。
- **剧情日志与字幕**：34 份 Wesley 剧情日志 JSON（含 Rubber Rooms 的海莉·罗伯逊日志）、剧情日志/录像带/终端日志名称，以及 142 个字幕配置、1048 条录影带、录音、地图揭示、过场动画、电视语音与场景受害者语音字幕（含 Repress 结局、Empra 过场、Berunah 剧情/过场字幕，矿工随机录音、索洛弗录音、那个实体、坎宁安来访记录、四段同化者消息录音、Expanded Facility 电视成功/失败语音，以及 Expanded Facility、Extended Mineshaft、Extort Scene 的受害者哀求与随机语音）。
- **运行时支持**：
  - `V81RuntimeRegexPatcher`：动态文本、飞船求救/自动驾驶警告弹窗整页文本、日志页双语原名。
  - `V81CassetteSubtitles`：录影带与录音字幕显示；字幕位置与字号相关设置集成在 LethalConfig 的 `WesleysMoons_CN` 配置面板中（水平偏移、底边距、文本区域宽度、文本区域高度、字幕字号）；飞船回到轨道时自动结束并清空当前录影带字幕会话，避免残留到下一局。
  - `V81QuestTapeTerminalEnglish`：剧情录像带与录音机在终端售卖列表中保留原英文名，避免影响售卖命令匹配。
  - `V81DepositDeskGuard`：Wesley 星球公司收购柜台缺少 `CompanyMood` 时的空引用防护。
  - `V81MoonCatalogueSegments`：终端星球目录按 Wesley's Moons 星球与原版星球分段显示。


## 配置说明

- 主汉化配置 `BepInEx/config/Aueser.LCChineseProject.cfg` 已启用自定义本地化与正则，`MaxRegexRules = 4096`；当前整合包加载的正则规则约 2050 条，保留后续补全余量。
- 在 LethalConfig 的 `WesleysMoons_CN` 面板中可调整字幕位置、宽度、高度与字幕字号（对应配置文件 `V81.CassetteCaptions.cfg`，字号范围 12–72，当前 32，修改后立即生效），并可在 `[字幕位置]` 勾选 `显示字幕预览` 显示“这是一条测试字幕”来辅助排版；诊断开关默认关闭，正常游玩不会额外生成音频导出文件。
- `[字幕内容] 屏蔽违禁词`（`V81.CassetteCaptions.cfg`）默认关闭，仅影响字幕显示，不改写字幕库原文；该开关与字幕字号、位置一样归属本模组自己的配置，不写入前置模组配置。
- `[星球分类] 启用星球分类`（`local.v81.mooncataloguesegments.cfg`）默认开启，控制终端星球目录是否按两段显示；关闭后保持游戏原有顺序与显示，不插入分组标题。
- `custom-localization` 下的 `.cfg` 统一平铺存放，不再建分类子文件夹；各分类对应 `wesley-<分类>.cfg`（物品、敌人、扫描节点、交互提示、HUD 提示、导航、环境文本、加工台、剧情字幕、配置面板、动态兜底）。前置汉化递归读取该目录下所有 `.cfg`，后续补全规则直接追加到对应命名的 cfg 末尾。

## 安装方法

### 使用 Thunderstore / r2modman 类管理器

1. 通过管理器安装本包，管理器会自动安装上述前置。
2. 安装完成后完全退出并重新启动游戏。

### 手动安装

1. 先安装上述前置模组（含 Wesley's Moons 本体及其依赖链）。
2. 将压缩包内的 `BepInEx` 文件夹合并到游戏 profile 根目录，覆盖同名配置与日志 JSON。
3. 完全关闭游戏进程后重新启动。

## 升级说明

- 版本更新时直接覆盖 `BepInEx` 文件夹即可。
- 发布包不包含 `.bak`、音频诊断导出、SRT 或其他调试文件。
- 若更新后仍看到旧文本，请确认没有重复的 `V81*.dll`。

## 已知限制

- **终端输入已知瑕疵**：终端输入框的光标 / 退格偶尔出现错位；遇到时退出当前终端界面后重新进入，即可恢复正常输入。
- 打字机逐字显示过程中的半截英文不会建立规则，避免误伤正常英文句子。
- 翻译机屏幕状态文字，以及美术馆黄色海报、留言牌、店招、折扣牌、棋盘 `Start` 等场景标牌均为烘焙像素贴图；0.0.5 起不做资源级贴图替换、不修改原始 bundle，保留原版英文。
- 模组更新新增物品、星球或剧情音源后可能需要补充规则。
- 若游戏或前置模组更新破坏 BepInEx、Harmony 或 TextMeshPro 接口，包内运行时 DLL 需要重新编译。

## 版权与来源说明

- `LC_Chinese_Project`、`LethalConfig`、Wesley's Moons 及其依赖模组的版权归各自作者所有；本模组提供中文语言配置、字幕时间轴、翻译后的剧情日志与自编运行时补丁。
- 若相关作者认为本模组的数据、命名或分发方式需要调整，请联系后修改或下架。
