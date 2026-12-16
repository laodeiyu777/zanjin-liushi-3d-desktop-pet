<div align="center">
  <img src="assets/icon.png" width="128" alt="攒劲柳师图标">
  <h1>攒劲柳师 3D · 桌面宠物</h1>
  <p>把柳师请到你的 Windows 桌面上 —— 3D 互动桌面宠物，v1.0.0</p>
</div>

![运行效果](assets/screenshot.png)

## 这是什么

「攒劲柳师 3D」是一个 Windows 桌面宠物小程序：一位操着西北口音的柳师盘腿坐在你的桌面上，可以跟他谝两句、递个馍、看他打盹伸懒腰，也能听他劝你歇一歇。

- 单文件绿色版，不需要安装
- WPF 3D 实时渲染
- 32 段原声语音，带口型同步

## 功能

| 功能 | 说明 |
| --- | --- |
| 3D 形象 | 实时 3D 渲染，可转身、可跟着鼠标转头看 |
| 语音口型 | 内置 32 段原声，按语音节奏驱动口型 |
| 点肚子 | 点一下递个馍，连点三下逗他笑 |
| 动作 | 站起来活动一下 / 坐下打个盹 / 睡醒伸懒腰 / 转个身 / 转回正面 / 跟着鼠标看 |
| 原声簿 | 32 段语音分 6 类：招呼与笑声、吃馍闲话、宽心解愁、人生道理、柳师劝你、人间百味 |
| 右键菜单 | 请柳师谝两句、递个馍馍、再听一遍、大小、只看字幕、保持置顶、关于攒劲柳师、请柳师回家、退出 |
| 退出动画 | 推门离开 |

## 下载与运行

1. 下载 [`dist/攒劲柳师3D_v1.0.0.exe`](dist/攒劲柳师3D_v1.0.0.exe)
2. 双击运行

运行环境：Windows 7 / 8 / 10 / 11（32 位程序，依赖系统自带的 .NET Framework 4.x；Win10 / Win11 已内置）。

程序未做数字签名，首次运行时 SmartScreen 可能会提示，选择「更多信息 → 仍要运行」即可。

校验（可选）：

```powershell
certutil -hashfile 攒劲柳师3D_v1.0.0.exe SHA256
```

结果应与 [`dist/SHA256SUMS.txt`](dist/SHA256SUMS.txt) 一致。

## 操作

- 左键点肚子：递馍 / 逗笑
- 右键：打开菜单
- 「退出」或「请柳师回家」：推门离开并退出程序

## 从源码构建

源码在 [`src/`](src/)，C# / WPF（.NET Framework 4.x），没有外部依赖：

- 用 Visual Studio 打开 [`src/solution.sln`](src/solution.sln)（安装「.NET 桌面开发」工作负载），选 Release 生成；
- 或者直接用 MSBuild 命令行：

```powershell
msbuild src\solution.sln /p:Configuration=Release
```

生成结果在 `src\攒劲柳师3D_v1.0.0\bin\Release\攒劲柳师3D_v1.0.0.exe`。

源码结构：

| 文件 | 说明 |
| --- | --- |
| `DesktopPetWindow.cs` | 主窗口：气泡台词、点击/拖拽、右键菜单、打盹/伸懒腰/推门退出 |
| `MasterModel3D.cs` | 柳师的 3D 模型与姿态动画（程序化生成） |
| `ExitGateVisual.cs` | 退出时的推门动画 |
| `ResourceStore.cs` | 读取内嵌语音、台词与图标 |
| `App.cs` | 程序入口 |
| `Properties/Resources.resx` | 31 段语音 + 告别语音 + 图标 + 全部台词文本 |

## 文件说明

```
assets/    图标与运行截图
dist/      可执行程序与 SHA-256 校验值
src/       源代码（Visual Studio 解决方案）
README.md
```

## 版本记录

- **v1.0.0**（2026-12-16）：首个版本

## 说明

- 源码由 v1.0.0 可执行程序反编译还原整理而来，已去掉反编译标记，可正常编译，行为与原版一致。
- 「攒劲柳师」为个人趣味项目，形象与语音均为自制内容。
