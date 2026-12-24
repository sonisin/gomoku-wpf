# Android 版运行与打包说明

Android 与 iOS 共用同一个 **.NET MAUI** 项目。本文只说明 Android；iPhone 构建、签名和发布请参阅 [IOS.md](IOS.md)。原有 WPF 项目保持不变，`GomokuGame` 和 `HeuristicGomokuPlayer` 通过 csproj 链接直接编译进移动应用，没有复制规则代码。

## 1. 开发环境

需要：

- 支持 .NET 10 的 Visual Studio（安装“.NET Multi-platform App UI 开发”工作负载），或单独安装 .NET 10 SDK。
- .NET MAUI 工作负载。项目采用 Android/iOS 多目标，还原时会同时检查两个平台工作负载，建议安装完整 `maui`。
- Android SDK、Android SDK Platform-Tools 和 JDK；使用 Visual Studio 工作负载时会一并安装。
- 一部开启“开发者选项”和“USB 调试”的 Android 手机，或 Android 模拟器。

只使用命令行时，可在安装 .NET 10 SDK 后执行：

```powershell
dotnet workload install maui
```

如果提示没有写入权限，请使用管理员终端，或者改用 Visual Studio Installer 安装工作负载。

> 项目包含 `net10.0-android` 和 `net10.0-ios` 两个目标，Android 构建时请显式使用 `-f net10.0-android`，并使用 .NET 10 SDK。降级到旧版 .NET 时，除了修改目标框架，还需要适配 `DisplayAlertAsync` 等新版 API。

## 2. 用 Visual Studio 运行

1. 用支持 .NET 10 的 Visual Studio 打开根目录的 `Gomoku.Mobile.sln`。
2. 将 `Gomoku.Maui` 设为启动项目。
3. 在设备列表中选择已连接的 Android 手机或模拟器。
4. 按 `F5` 调试运行，或按 `Ctrl+F5` 直接运行。

手机连接后，需要在“允许 USB 调试吗？”对话框中允许当前电脑。可在终端确认设备已连接：

```powershell
adb devices
```

如果显示 `unauthorized`，请检查手机上的授权提示；如果没有设备，请检查数据线、驱动和 USB 调试设置。

## 3. 用命令行运行

在仓库根目录执行：

```powershell
dotnet restore src/Gomoku.Maui/Gomoku.Maui.csproj
dotnet build src/Gomoku.Maui/Gomoku.Maui.csproj -f net10.0-android -c Debug
```

连接设备或启动模拟器后，可构建并启动：

```powershell
dotnet build src/Gomoku.Maui/Gomoku.Maui.csproj `
  -f net10.0-android `
  -c Debug `
  -t:Run
```

## 4. 生成 Release APK

### 自己手机测试：使用 Debug 部署

直接通过 Visual Studio 或 `-t:Run` 安装 Debug 应用即可，不需要先创建正式签名密钥。

### 分发给其他人：创建正式签名密钥

在 PowerShell 中使用 JDK 自带的 `keytool`：

```powershell
keytool -genkeypair -v `
  -keystore gomoku-release.keystore `
  -alias gomoku `
  -keyalg RSA `
  -keysize 2048 `
  -validity 10000
```

请妥善保存 keystore 和密码。**keystore 丢失后将无法用同一签名更新应用。** 仓库的 `.gitignore` 已忽略 `*.keystore` 和 `*.jks`，不要把密钥提交到 Git。

然后发布签名 APK：

```powershell
dotnet publish src/Gomoku.Maui/Gomoku.Maui.csproj `
  -f net10.0-android `
  -c Release `
  -p:AndroidPackageFormat=apk `
  -p:AndroidKeyStore=true `
  -p:AndroidSigningKeyStore="C:\path\to\gomoku-release.keystore" `
  -p:AndroidSigningKeyAlias=gomoku `
  -p:AndroidSigningStorePass="你的密钥库密码" `
  -p:AndroidSigningKeyPass="你的密钥密码"
```

密码会出现在命令历史中。正式操作时更推荐通过安全的环境变量或 CI 密钥配置传入。

生成的 APK 位于类似下面的目录：

```text
src/Gomoku.Maui/bin/Release/net10.0-android/publish/
```

请查找其中的 `*-Signed.apk`，实际文件名和子目录以发布输出为准。

## 5. 安装 APK

### 通过 ADB

```powershell
adb install -r "C:\path\to\Gomoku.Maui-Signed.apk"
```

### 直接传到手机

把 APK 复制到手机并点击安装。如果系统提示“禁止安装未知来源应用”，请按提示允许文件管理器或浏览器安装应用。

所有对局和 AI 计算都在本机完成，不会上传棋局数据。Android 构建可能自动加入 `INTERNET` 权限，但应用代码没有联网功能。

## 6. 项目结构

```text
src/Gomoku.Maui/
├── Gomoku.Maui.csproj       # Android / iOS 目标、共享代码链接、应用信息
├── MauiProgram.cs           # MAUI 启动配置
├── App.xaml                 # 颜色、按钮和卡片样式
├── MainPage.xaml            # 手机布局
├── MainPage.xaml.cs         # 触摸落子、回合流程、AI 调度、悔棋
├── Rendering/
│   ├── BoardGeometry.cs     # 棋盘坐标与触摸命中计算
│   └── BoardDrawable.cs     # 棋盘、棋子和胜利标记绘制
├── Platforms/
│   ├── Android/             # Android Activity、Application、清单
│   └── iOS/                 # iOS AppDelegate、Program、Info.plist
└── Resources/               # 应用图标和启动画面
```

共享代码仍位于：

```text
src/Gomoku/Models/
src/Gomoku/AI/HeuristicGomokuPlayer.cs
```

修改这些文件会同时影响 WPF、Android 和 iOS 版本。不要在 MAUI 项目中复制另一份游戏规则。

## 7. 常见问题

### 提示缺少 Android 或 MAUI 工作负载

安装“.NET Multi-platform App UI 开发”工作负载，或执行 `dotnet workload install maui`，然后重新打开终端。

### 找不到 Android SDK 或 JDK

最简单的处理方式是通过 Visual Studio Installer 安装 Android SDK 和 JDK。也可以在 Android SDK 设置中检查 SDK 路径，并确保 `adb` 所在的 `platform-tools` 目录已加入 `PATH`。

### 棋盘点击位置不准确

绘制和触摸判断共用 `BoardGeometry`。如果修改棋盘边距、行列数或 `GraphicsView` 布局，请同步检查该文件。

### 思考时为什么不能悔棋或重新开始

AI 会在后台读取当前对局。思考期间锁定棋盘、模式和对局操作，可以避免计算过程中同一局棋被悔棋或重置。AI 完成后会自动恢复操作。
