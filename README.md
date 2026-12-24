# 五子棋 Gomoku

基于 **C# / .NET** 的五子棋游戏，包含三个界面版本：

- **Windows WPF 版**：.NET Framework 4.8，可使用 Visual Studio 2019 打开 `Gomoku.sln` 调试。
- **Android MAUI 版**：.NET 10 / .NET MAUI，针对 Android 手机触摸操作。
- **iPhone / iPad MAUI 版**：.NET 10 / .NET MAUI，复用同一移动版界面，支持 iOS 15 及以上。

## 功能

- 15 × 15 棋盘，黑棋先手，双方轮流落子。
- 支持“本地双人”和“人机对战”两种模式；人机模式中玩家执黑，电脑执白。
- 电脑会优先争取获胜、封堵对手的立即获胜点，并评估活四、活三等棋形。
- 电脑在后台计算，计算期间锁定棋盘和设置，避免重复落子。
- 横向、纵向、两条斜线方向的五连及以上胜负判定。
- 棋盘下满且无胜者时判定和棋。
- 获胜棋子以红色圆环标出，最后一手以红点标出。
- 支持悔棋，包括分出胜负或和棋之后；人机模式下通常一次撤销玩家和电脑的最近两手。
- 支持一键重新开始。
- 显示总手数和最后一手坐标（列 A–O，行 1–15）。

WPF 版还支持鼠标悬停预览、键盘焦点与屏幕阅读器名称；Android 和 iOS 版针对触摸操作和小屏幕重新绘制棋盘，并支持上下滚动。

## Windows WPF 开发环境

- Visual Studio 2019（16.x）或更高版本
- .NET Framework 4.8 开发工具包 / Targeting Pack
- MSBuild
- Any CPU
- 无第三方 NuGet 依赖

### 使用 Visual Studio 2019

打开根目录的 `Gomoku.sln`，选择 `Debug` 或 `Release`，按 `F5` 调试运行。

> `Gomoku.sln` 只包含 WPF 项目，可继续使用 Visual Studio 2019。移动项目使用独立的 `Gomoku.Mobile.sln`，不会影响原来的 WPF 解决方案。

可执行文件输出位置：

```text
src/Gomoku/bin/Debug/Gomoku.exe
src/Gomoku/bin/Release/Gomoku.exe
```

### 使用 MSBuild 命令行

以下命令中的 Visual Studio 版本路径可根据实际安装版本调整：

```bat
"C:\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe" src\Gomoku\Gomoku.csproj /restore /p:Configuration=Release /p:Platform="Any CPU" /m
```

## Android / iOS MAUI 移动版

移动项目位于 `src/Gomoku.Maui/`，目标框架为：

```text
net10.0-android
net10.0-ios
```

它通过 csproj 链接直接复用 WPF 项目中的 `Models` 和 `AI`，不需要复制游戏逻辑。

### Android 快速开始

1. 安装支持 .NET 10 的 Visual Studio，并勾选“.NET Multi-platform App UI 开发”；或安装 .NET 10 SDK 后运行：

   ```powershell
   dotnet workload install maui
   ```

2. 用支持 .NET 10 的开发环境打开 `Gomoku.Mobile.sln`，将 `Gomoku.Maui` 设为启动项目。
3. 连接开启 USB 调试的 Android 手机，或启动模拟器。
4. 选择 `net10.0-android` 目标并运行。

命令行构建：

```powershell
dotnet build src/Gomoku.Maui/Gomoku.Maui.csproj -f net10.0-android -c Debug
```

生成签名 Release APK、安装到手机以及常见问题，请参阅 **[Android 运行与打包说明](docs/ANDROID.md)**。

### iPhone 快速开始

iOS 编译、模拟器运行和真机签名需要 **Mac + Xcode**。Windows 可以继续修改代码，但 VS2019 不支持 .NET MAUI，也不能单独完成 iOS 构建。

在 Mac 上安装 .NET 10 SDK、匹配版本的 Xcode 和 MAUI iOS 工作负载后：

```bash
dotnet workload install maui
dotnet build src/Gomoku.Maui/Gomoku.Maui.csproj -f net10.0-ios -c Debug
```

iPhone 真机运行需要 Apple ID 签名；TestFlight 或 App Store 分发通常还需要付费 Apple Developer Program 账号。没有付费账号时，可使用 `.github/workflows/ios-unsigned-ipa.yml` 在 GitHub 的 macOS runner 上手动构建**未签名 IPA**，用于验证编译或后续重签名，但不能直接安装到 iPhone。详细步骤请参阅 **[iOS / iPhone 运行与打包说明](docs/IOS.md)**。

## 项目结构

```text
Gomoku.sln                  # WPF 解决方案，可用 VS2019 打开
Gomoku.Mobile.sln           # Android / iOS MAUI 解决方案
docs/
├── ANDROID.md              # Android 运行、签名和安装说明
└── IOS.md                  # iOS 模拟器、真机、签名和发布说明
src/
├── Gomoku/                  # Windows WPF 版
│   ├── App.xaml / App.xaml.cs
│   ├── MainWindow.xaml / MainWindow.xaml.cs
│   ├── AI/
│   │   └── HeuristicGomokuPlayer.cs  # 候选点攻防评分电脑棋手
│   ├── Models/
│   │   ├── Stone.cs
│   │   ├── GameMode.cs
│   │   ├── GameStatus.cs
│   │   ├── BoardPosition.cs
│   │   └── GomokuGame.cs
│   └── ViewModels/
└── Gomoku.Maui/             # Android / iOS MAUI 版
    ├── MainPage.xaml / MainPage.xaml.cs
    ├── Rendering/
    │   ├── BoardGeometry.cs # 棋盘坐标与触摸命中
    │   └── BoardDrawable.cs # 棋盘和棋子绘制
    ├── Platforms/
    │   ├── Android/
    │   └── iOS/
    └── Resources/
```

`GomokuGame` 与 `HeuristicGomokuPlayer` 均不依赖 WPF，由 Windows、Android 和 iOS 版本共同编译使用。修改这些共享文件会同时影响三个平台。

## 当前规则说明

当前采用无禁手的自由五子棋规则：任意方向形成连续五子或更长连线均视为获胜。人机模式固定玩家执黑、电脑执白，电脑采用启发式攻防评分，并非必胜 AI。暂未实现难度选择、玩家执白、禁手规则、计时、联机或棋谱保存。
