# V81 Deposit Desk Null Guard

这是一个只针对 `DepositItemsDesk`（公司收购柜台）空引用的 BepInEx 客户端兼容补丁。

## 解决的问题

自定义地图（如 Wesley 的 `Musema`）里放置的公司柜台预制体缺少 `CompanyMood` 数据，原版代码一启动就崩：

```text
DepositItemsDesk.SetCompanyMood   -> NullReferenceException
DepositItemsDesk.UpdateEffects    -> 每帧 NullReferenceException（实测一次场景 6 万次）
DepositItemsDesk.DetectNoise      -> 每走一步/每次交互 NullReferenceException
```

其中 `DetectNoise` 的异常发生在 `RoundManager.PlayAudibleNoise` 的监听器循环里，会中断本次噪声广播，导致该场景怪物听不到脚步。

## v1.1 的做法

不再把 `currentMood` 留空，而是补一个**中性兜底 CompanyMood**：

- 耐心值 `3`、易怒度 `1`、判定速度 `1`、灵敏度 `1`，与游戏字段默认值一致；
- `maximumItemsToAnger = -1`，关闭暴怒判定；
- `enableMonsterAnimationIndex` 为空，关闭怪物显形动画；
- 所有音效字段指向一个运行时生成的静音片段，避免空音频告警；
- 之后交给原版方法正常执行，门、售卖、噪声监听、柜台被拿空的流程都按原生逻辑走。

只有当柜台连音频源（`doorWindowAudio` / `constantWallAudio`）都缺失时，才跳过音效相关更新。

同一个柜台只记录一条警告，重复问题不再刷日志。

## 不会做什么

- 不修改游戏本体、Wesley、LethalLevelLoader 或任何汉化 / 字幕文件。
- 不修改存档、网络协议或柜台物品同步逻辑。
- 不修复 `ShipInventoryUpdated`、`LethalModDataLib`、`DawnLib`、`SpawnableEnemyWithRarity` 等其他模组错误。
- 不恢复缺失的音效素材：柜台听起来是安静的，但逻辑与交互可用。

## 日志里会看到

```text
[Warning:V81 Deposit Desk Null Guard] [DepositDeskGuard] DepositItemsDesk 'DoorAndHookAnim' is missing: CompanyMood. Applied a neutral fallback company mood ...
```

每个出问题的柜台一条，属于预期行为。

## 安装

```text
BepInEx/plugins/V81DepositDeskGuard/V81DepositDeskGuard.dll
```

需要 BepInEx 与 Harmony。当前 Yz-V81 模组包已具备。

## 卸载

删除 `BepInEx/plugins/V81DepositDeskGuard/` 即可，不留配置与存档痕迹。

## 分享

可随相同模组包一起分发。遇到相同自定义柜台问题的玩家需要各自安装；联机时建议所有玩家使用相同版本。没有该问题的玩家安装后通常无可见变化。

## 从源码构建

```powershell
dotnet build .\V81DepositDeskGuard.csproj -c Release
```

产物：`bin\Release\V81DepositDeskGuard.dll`
