# 五子棋 Gomoku

基于 **C# / .NET Framework 4.8 / WPF** 的五子棋游戏，支持本地双人和人机对战，可使用 Visual Studio 2019 直接打开、调试和发布。

## 功能

- 15 × 15 棋盘，黑棋先手，双方轮流落子。
- 支持“本地双人”和“人机对战”两种模式；人机模式中玩家执黑，电脑执白。
- 电脑会优先争取获胜、封堵对手的立即获胜点，并评估活四、活三等棋形。
- 电脑在后台计算，计算期间锁定棋盘和设置，避免重复落子。
- 横向、纵向、两条斜线方向的五连及以上胜负判定。
- 棋盘下满且无胜者时判定和棋。
- 获胜棋子以红色圆环标出，最后一手以红点标出。
- 鼠标悬停时显示当前方的落子预览。
- 支持悔棋，包括分出胜负或和棋之后；人机模式下通常一次撤销玩家和电脑的最近两手。
- 支持一键重新开始。
- 显示总手数和最后一手坐标（列 A–O，行 1–15）。
- 棋盘按钮支持键盘焦点与屏幕阅读器名称。

## 开发环境

- Visual Studio 2019（16.x）
- .NET Framework 4.8 开发工具包 / Targeting Pack
- MSBuild
- Any CPU
- 无第三方 NuGet 依赖

## 使用 Visual Studio 2019

1. 打开根目录下的 `Gomoku.sln`。
2. 选择 `Debug` 或 `Release`，平台保持 `Any CPU`。
3. 按 `F5` 调试运行，或按 `Ctrl+F5` 直接运行。
4. 发布时可使用“生成 → 发布”，或将配置切换为 `Release` 后重新生成。

可执行文件输出位置：

```text
src/Gomoku/bin/Debug/Gomoku.exe
src/Gomoku/bin/Release/Gomoku.exe
```

## 使用 MSBuild 命令行

以下命令中的 Visual Studio 版本路径可根据实际安装版本调整：

```bat
"C:\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe" Gomoku.sln /restore /p:Configuration=Release /p:Platform="Any CPU" /m
```

## 项目结构

```text
Gomoku.sln
src/Gomoku/
├── App.xaml / App.xaml.cs
├── MainWindow.xaml / MainWindow.xaml.cs
├── AI/
│   └── HeuristicGomokuPlayer.cs  候选点攻防评分电脑棋手
├── Models/
│   ├── Stone.cs            棋子类型
│   ├── GameMode.cs         双人 / 人机模式
│   ├── GameStatus.cs       对局状态
│   ├── BoardPosition.cs    棋盘坐标
│   └── GomokuGame.cs       棋盘、回合、胜负、悔棋等核心规则
└── ViewModels/
    ├── ViewModelBase.cs
    ├── RelayCommand.cs
    ├── CellViewModel.cs
    └── MainViewModel.cs
```

`GomokuGame` 与 `HeuristicGomokuPlayer` 均不依赖 WPF，可独立测试；界面状态由 `MainViewModel` 同步，`MainWindow` 只负责视图和数据绑定。

## 当前规则说明

当前采用无禁手的自由五子棋规则：任意方向形成连续五子或更长连线均视为获胜。人机模式固定玩家执黑、电脑执白，电脑采用启发式攻防评分，并非必胜 AI。暂未实现难度选择、玩家执白、禁手规则、计时、联机或棋谱保存。
