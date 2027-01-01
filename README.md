# PP16 Board Fix

Pummel Party 16 Players 的非官方棋盘补丁。个人模式下，第九名玩家初始化时可能因计分板访问不存在的名次图标而中断。补丁跳过缺失的图标，保留实际名次和分数更新。

## 安装

1. 先安装 BepInEx 5 和 PummelParty16 0.1.0，保留原模组。
2. 房主和所有玩家退出游戏，在 [Releases](https://github.com/ttthhx/PP16-BoardFix/releases/latest) 下载 PP16-BoardFix-1.0.0.zip，把其中的 BepInEx 文件夹合并到 PummelParty.exe 所在目录。
3. 重启游戏，确认 BepInEx/LogOutput.log 出现 `[PP16Fix] scoreboard guard active`。新开九人个人模式房间，测试掷骰、走棋和名次变化。

卸载时退出游戏，移除 `BepInEx/plugins/PP16BoardFix.dll` 即可。

## 验证范围

本机使用 BepInEx 5.4.23.5 和游戏自带 Mono 离线验证了两个 Harmony 补丁的注册与 256 种名次切换。测试使用空图标，在排名写回后停止。未验证真实界面渲染和九人跨机联机。第 9–16 名可能没有名次图标。

## 构建和测试

Windows x64 下需要 .NET Framework 4.x 编译器及已安装 BepInEx 的游戏。离线测试另需 64 位 Python 3。按实际路径修改下方变量。

```powershell
$game = 'D:\Program Files (x86)\Steam\steamapps\common\Pummel Party'
.\src\build.ps1 -GameDir $game
.\test\check.ps1 -GameDir $game
```

生成文件位于 `BepInEx/plugins/PP16BoardFix.dll`。仓库不包含游戏文件或原模组。
