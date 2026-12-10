# 化学方程式（ChemEquation）

[![build](https://github.com/YCGUO-3847/chem-equation/actions/workflows/build.yml/badge.svg)](https://github.com/YCGUO-3847/chem-equation/actions/workflows/build.yml)
[![release](https://img.shields.io/github/v/release/YCGUO-3847/chem-equation)](https://github.com/YCGUO-3847/chem-equation/releases/latest)
[![license](https://img.shields.io/github/license/YCGUO-3847/chem-equation)](LICENSE)

用ds写的一个用于练习和检查化学方程式配平的 Windows 桌面小工具。

> **本程序是 ClassIsland 插件「化学方程式」的独立软件版**，不依赖 ClassIsland 即可单独运行。
> 插件版仓库（作为 ClassIsland 插件安装使用）：
> <https://github.com/YCGUO-3847/classisland-chemequation>

桌面上常驻一个紫色「化」字小方块，点开就是方程式编辑面板：在括号里填系数、横线上写化学式，
点一下就能检查这条方程式是否「化学式写对了、原子配平了」。

> A small Windows desktop tool for writing and checking chemical equations.

## 功能

- **桌面小窗**：启动后出现在屏幕左侧居中，可拖动、可拖动右下角缩放，位置和大小会自动记住。
- **方程式编辑**：每条方程式为 `（系数）化学式 ＋ （系数）化学式 ＝ （系数）化学式`。
  两侧都能继续追加项，系数留空按 1 计算。
- **配平校验**：逐项比较左右两边每种元素的原子个数，未配平时指出差异，例如 `O：左 2 / 右 1`。
- **化学式书写顺序校验**：
  - 金属元素必须写在非金属元素左侧，`OCa` 会报错；
  - 两种非金属之间按非金属性由弱到强排列，`O2C` 会报错；
  - 括号基团按酸根处理，不能排在金属左侧，`(OH)2Ca` 会报错；
  - 氢的位置不强制（`HCl` 与 `CH4` 都合法）。
- **气体 / 沉淀标记**：`↑` 表示生成物为气体（要求反应物中没有气体），
  `↓` 表示生成物为沉淀（要求反应物中没有固体），标在反应物上会报错。
- **内置小键盘**：数字、括号、`+`、`=`、A–Z 字母、退格、清空，支持大写/小写切换。
- **常用化合价与元素周期表**：化合价表随窗口查看，周期表为独立窗口，118 种元素可点开查看
  名称、原子序数、相对原子质量。

## 运行

需要 Windows 10 1803 及以上、x64。

- **免安装**：从 [Releases](https://github.com/YCGUO-3847/chem-equation/releases/latest) 下载
  `chem-equation-win-x64-v*.zip`（自包含版本，**不需要装 .NET**），解压后双击 `ChemEquation.exe`。
  压缩包内的原生库（`libSkiaSharp.dll` 等）必须与 exe 放在一起。
- **自行编译**：见下方「构建」。

启动后桌面左侧会出现「化」小窗：单击打开主窗口，拖动可移动，右下角可缩放。
关闭主窗口只是隐藏，重新点「化」即可恢复之前的内容。退出程序用小窗右键菜单的「退出程序」。

## 构建

需要 .NET 8 SDK。

```bash
dotnet build -c Release
```

发布（框架依赖，体积小，需要目标机器装有 .NET 8 运行时）：

```bash
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o publish
```

发布（自包含，拷走即可运行）：

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
```

也可以直接用 GitHub Actions：推送到仓库后会自动构建并上传产物（见 `.github/workflows/build.yml`）。

## 项目结构

```
.
├── Program.cs               # 入口，单实例互斥量
├── App.axaml / App.axaml.cs # 应用初始化，启动小窗
├── Services/
│   ├── Chemistry.cs         # 化学式解析、书写顺序检查、配平与标记校验
│   ├── PeriodicTable.cs     # 118 种元素、金属/非金属、电负性、化合价数据
│   └── States.cs            # 常见气体与难溶固体分类
└── Views/
    ├── ChemWindow.cs        # 主窗口
    ├── EquationRow.cs       # 单条方程式控件
    ├── LauncherWindow.cs    # 桌面「化」字小窗
    ├── PeriodicTableWindow.cs
    ├── WindowManager.cs     # 窗口单例与配置持久化
    ├── Palette.cs           # 配色
    └── NativeMethods.cs     # 窗口定位
```

界面全部用 C# 构建，未使用 XAML 视图（只有 `App.axaml` 用于应用级主题配置）。

## 已知限制

- 只处理中性物质，不支持离子电荷（如 `Fe3+`、`SO4^2-`）参与配平。
- 不判断反应是否真实存在，只做原子守恒、书写顺序与标记语义校验。
- `↑` / `↓` 用内置的常见气体 / 难溶固体表判断反应物状态，拿不准的物质按「不是气体 / 不是固体」
  处理以避免误报；它不校验生成物本身是否真是气体。
- 元素数据与化合价数据为内置，仅供查阅。

## 许可证

[GNU General Public License v3.0](LICENSE)

本程序以 GPL-3.0 发布。如果你修改并分发本程序，需要同样以 GPL-3.0 开放源代码。

## 与插件版的关系

本仓库是 **独立软件版**：自带窗口与应用入口，双击即用，不依赖 ClassIsland。

插件版仓库 <https://github.com/YCGUO-3847/classisland-chemequation> 是同一套化学逻辑与界面的
ClassIsland 插件封装，安装到 ClassIsland 后以桌面小窗 + 主界面组件的形式使用。

两者共享以下实现：化学式解析、书写顺序校验、配平校验、气体/沉淀标记校验、小键盘、
化合价表与元素周期表。
