# iOS / iPhone 版运行与发布说明

Android 与 iOS 共用同一个 .NET MAUI 项目和同一套棋盘界面。本文只说明 iOS；Android 打包请参阅 [ANDROID.md](ANDROID.md)。

## 1. 环境要求

- macOS。
- 与当前 .NET MAUI iOS 工作负载匹配的 Xcode，并至少打开 Xcode 一次完成组件安装。
- .NET 10 SDK。
- .NET MAUI 工作负载：

  ```bash
  dotnet workload install maui
  ```

  虽然只构建 iOS，但项目同时声明了 Android 和 iOS 目标，还原时会检查两个平台的工作负载，因此建议直接安装完整 `maui`。

- iPhone 模拟器运行不需要开发者账号。
- 安装到自己的 iPhone 需要 Apple ID 和代码签名；TestFlight、App Store 或正式对外分发通常需要付费的 Apple Developer Program 账号。

> Windows 上可以使用支持 .NET 10 的 Visual Studio 修改代码，并配对 Mac 进行 iOS 构建和部署；也可以把代码提交到 GitHub 后，在 Mac 上拉取并构建。**Visual Studio 2019 不支持 .NET MAUI，不能用于构建此移动项目。**

当前 iOS 最低系统版本为 **iOS 15.0**，设备系列配置同时包含 iPhone 和 iPad。

## 2. 打开项目

在 Mac 上使用支持 .NET 10 的 Visual Studio Code、JetBrains Rider 或其他兼容 IDE 打开：

```text
Gomoku.Mobile.sln
```

也可以直接打开 `src/Gomoku.Maui/Gomoku.Maui.csproj`。运行目标选择 `net10.0-ios`，再选择 iPhone 模拟器或已连接的 iPhone。

## 3. 命令行运行模拟器

先查看可用模拟器：

```bash
xcrun simctl list devices available
```

Apple Silicon Mac 通常使用 `iossimulator-arm64`：

```bash
dotnet build src/Gomoku.Maui/Gomoku.Maui.csproj \
  -f net10.0-ios \
  -c Debug \
  -p:RuntimeIdentifier=iossimulator-arm64 \
  -t:Run
```

Intel Mac 将 RuntimeIdentifier 改为 `iossimulator-x64`。如果只想编译而不启动模拟器，去掉 `-t:Run`。

## 4. 部署到自己的 iPhone

1. 用数据线连接 iPhone，并在手机上信任这台 Mac。
2. 在 Xcode 的 **Settings → Accounts** 中添加 Apple ID。
3. 在 IDE 的 iOS 签名设置中选择你的 Team，并让 Xcode / Visual Studio 自动管理签名。
4. 确认 Bundle ID `com.gomoku.mobile` 可用。如果提示该 ID 已被其他开发者注册，请把 `Gomoku.Maui.csproj` 中的 `ApplicationId` 改为你自己的唯一反向域名，例如 `com.yourname.gomoku`。
5. 选择 iPhone 设备并运行。
6. 如果手机提示开发者证书不受信任，在 iPhone 的 **设置 → 通用 → VPN与设备管理** 中信任对应开发者。

使用免费 Apple ID 进行真机调试时，签名描述文件存在有效期和安装数量限制；有效期过后需要重新部署。

## 5. 使用 GitHub Actions 构建未签名 IPA

仓库中的 `.github/workflows/ios-unsigned-ipa.yml` 提供手动触发的云端构建。它使用 GitHub 托管的 macOS 机器编译 `ios-arm64` 版本，不需要 Apple 开发者账号、证书或描述文件。

> 该工作流生成的是**未签名 IPA**，不能直接安装到普通 iPhone，也不能上传 TestFlight / App Store。它适用于验证 iOS 编译结果，或交给后续签名、重签名流程处理。

使用步骤：

1. 先把工作流文件及要构建的代码提交并推送到 GitHub。工作流只构建 GitHub 上的提交，不会读取本机未提交的文件。
2. 在 GitHub 仓库打开 **Actions**，左侧选择 **iOS unsigned IPA**。
3. 点击 **Run workflow**，选择要构建的分支并再次确认。
4. 构建完成后，在运行页面的 **Artifacts** 中下载 `Gomoku-unsigned-<运行编号>`。
5. 解压下载的 ZIP，可得到 `Gomoku-unsigned.ipa` 和对应的 `.sha256` 校验文件。

`workflow_dispatch` 手动触发入口通常只有在工作流文件进入默认分支后才会显示。若仓库为私有仓库，macOS 构建消耗的 Actions 分钟数以 GitHub 当前计费规则为准。

## 6. Release、TestFlight 与 App Store

正式发布前：

1. 在 Apple Developer 后台确认 App ID、分发证书和 Provisioning Profile。
2. 在 IDE 中选择 `Release`、`ios-arm64` 和正确的分发签名。
3. 可执行发布命令，或使用 IDE 的 Archive / 发布功能：

   ```bash
   dotnet publish src/Gomoku.Maui/Gomoku.Maui.csproj \
     -f net10.0-ios \
     -c Release \
     -p:RuntimeIdentifier=ios-arm64 \
     -p:ArchiveOnBuild=true
   ```

4. 根据签名和发布方式，在发布输出目录找到 `.ipa` 或归档文件。
5. 使用 Xcode Organizer 或 Transporter 上传到 App Store Connect，然后在 TestFlight 中添加测试人员，或提交 App Store 审核。

不要把 `.p12`、`.mobileprovision`、App Store Connect API 密钥等签名文件提交到 Git。

## 7. 本项目的 iOS 适配

- 使用与 Android 相同的触摸棋盘、胜负规则和 AI。
- 在 `MainPage.xaml` 中启用 iOS 安全区，避免内容贴近刘海、灵动岛或底部 Home 指示条。
- 支持 iPhone 竖屏和左右横屏；iPad 还支持倒置竖屏。
- 棋盘过小时页面可滚动，按钮和状态信息不会被强制压缩。
- 应用没有联网功能，棋局和 AI 计算均在设备本地完成。

## 8. 常见问题

### 提示需要 Xcode 或 iOS SDK

在 Mac 上安装与 .NET MAUI 工作负载匹配的 Xcode，启动一次并接受许可、安装所需组件，然后重新打开终端。

### Windows 上无法单独构建 iOS

这是 Apple 平台和签名工具链的限制。请配对 Mac、使用云 Mac、直接在 macOS 上构建，或使用第 5 节的 GitHub Actions 工作流进行云端编译。Actions 产物若未签名，仍不能直接安装到 iPhone。

### 真机签名失败

检查 Team、Bundle ID、证书、设备 UDID 和 Provisioning Profile。免费账号与付费开发者账号可用的发布能力不同。

### 模拟器可以运行，真机无法安装

优先检查签名描述文件是否包含当前 iPhone 的 UDID，以及开发者证书是否已在手机上被信任。
