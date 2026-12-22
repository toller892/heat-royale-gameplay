# HEAT ROYALE｜为一场雨而战（V23.6.1）

> **谁能战到最后，雨就下在谁的家乡。**
>
> 一款由 AI 全链路深度协作完成的 **3D 热带高温生存竞技桌面端游戏**（Unity 6 / C#，**276 个脚本 · 51,064 行源码**），完整交付 macOS Universal 与 Windows x64 双端安装包、130 秒中文配音开场动画《十一秒的雨》、58.8 秒 1080p 实机电影版宣发片，以及搭载自定义 WebGL 熔融金属文字着色器的交互式宣发官网。

[![HEAT ROYALE｜为一场雨而战 电影版封面](promo-23.6.1/hero-cover.jpg)](https://toller892.github.io/heat-royale-gameplay/)

### 立即体验与下载

- **🎮 免安装浏览器直玩 3D 网页版（Unity 6 WebGL）**：https://toller892.github.io/heat-royale-gameplay/play/
- **🔥 电影级交互宣发官网（免登录公开访问）**：https://toller892.github.io/heat-royale-gameplay/
- **💻 下载试玩版 V23.6.1**：[macOS Universal（DMG · 220 MB）](https://github.com/toller892/heat-royale-gameplay/releases/download/v23.6.1/Heat-Royale-23.6.1-Mac-Internal.dmg)　·　[Windows x64（Setup.exe · 156 MB）](https://github.com/toller892/heat-royale-gameplay/releases/download/v23.6.1/Heat-Royale-23.6.1-Windows-x64-Setup.exe)　·　[Release 校验值与说明](https://github.com/toller892/heat-royale-gameplay/releases/tag/v23.6.1)
- **🎬 电影版宣发片 & 开场动画**：[在线直播（38.6 MB 流媒体版）](https://toller892.github.io/heat-royale-gameplay/promo-23.6.1/trailer-cinema.mp4)　·　[转发版 53 MB](https://github.com/toller892/heat-royale-gameplay/releases/download/v23.6.1/Heat-Royale-Bring-the-Rain-Home-Cinema-Share.mp4)　·　[1080p 母带 175 MB](https://github.com/toller892/heat-royale-gameplay/releases/download/v23.6.1/Heat-Royale-Bring-the-Rain-Home-Cinema-1080p.mp4)　·　[完整开场《十一秒的雨》118 MB](https://github.com/toller892/heat-royale-gameplay/releases/download/v23.6.1/Heat-Royale-23.6.1-Full-Opening.mp4)

---

## 实机高清宣发海报集（1920×1080）

| 01 · 神话军械与武器工艺 | 02 · 独立角色雕琢 |
| :---: | :---: |
| [![神话军械 · 武器工艺](promo-23.6.1/posters/poster-weapons.jpg)](https://toller892.github.io/heat-royale-gameplay/promo-23.6.1/posters/poster-weapons.jpg) | [![独立角色雕琢 · 三位出征者](promo-23.6.1/posters/poster-characters.jpg)](https://toller892.github.io/heat-royale-gameplay/promo-23.6.1/posters/poster-characters.jpg) |
| **03 · 场景细腻度与地标材质** | **04 · 光影剧场与暴雨倒影** |
| [![场景细腻度 · 砖石木纹与热带地标](promo-23.6.1/posters/poster-craft.jpg)](https://toller892.github.io/heat-royale-gameplay/promo-23.6.1/posters/poster-craft.jpg) | [![光影剧场 · 从双日烈焰到暴雨倒影](promo-23.6.1/posters/poster-lighting.jpg)](https://toller892.github.io/heat-royale-gameplay/promo-23.6.1/posters/poster-lighting.jpg) |

**05 · 局域网开黑与跨端联机（Mac ↔ Windows · 2–4 人 + AI 补齐 16 人）**

[![局域网开黑 · 跨端实时联机](promo-23.6.1/posters/poster-multiplayer.jpg)](https://toller892.github.io/heat-royale-gameplay/promo-23.6.1/posters/poster-multiplayer.jpg)

---

## 核心玩法与设计亮点

- **体温即生死（无传统血条）**：第二颗太阳升起三年后，全城造云机积攒一个月电力只够为一个街区降下一场雨。选手战衣体温从 **36.5°C** 一路飙升至 **100°C**——暴晒、交火与持续冲刺都会推高体温，逼近 100°C 触发过热锁死淘汰；利用阴影、雾池、浅海与季风暴雨快速降温，把雨带回家乡。
- **4 张东南亚实景地标地图 + 实机雨夜水洼倒影**：吉隆坡双子塔街区（KOPI 88）、马六甲鸡场街与河岸（双平面实时雨夜水洼倒影）、兰卡威天空之桥与缆车交火、仙本那水上屋浅海。
- **3 名独立骨骼角色 & 神话大招**：SUMMER、KEN、BRAN 各自拥有独立基础网格与表情时序；内置 7 类武器与「赤龙破阵」「孔雀开屏」「恒星降临」「阿波罗神降」等全屏神话爆发。
- **单人即玩 + 局域网联机**：支持桌面键鼠与笔记本触控板流畅瞄准；大厅按 **Enter** 单人开局、按 **J** 发起/加入 2–4 人局域网联机（AI 自动补齐 16 人）、按 **K / B** 切换角色，开场动画《十一秒的雨》可按 **Space** 跳过。

---

## AI 全链路工程落地

本项目不是单一演示 Demo，而是验证 **AI 从 0 到 1 贯穿 3D 游戏研发、自动化测试、实机电影摄制与交互发行全链路** 的完整闭环：

| 研发阶段 | AI 承担的工作 | 仓内对应源码与交付物 |
| :--- | :--- | :--- |
| **1. 游戏核心与程序化 3D** | 编写并迭代 **276 个 Unity C# 脚本（51,064 行）**：热力学体温系统、4 张地标地图、双平面实时雨夜倒影、独立骨骼角色、武器弹道与双全屏神话大招、局域网协议与 16 人 AI 对战 | [`src/unity/Assets/Scripts/`](src/unity/Assets/Scripts)（如 `BodyClimate22.cs`、`Story236.cs`、`Apollo21.cs`、`StarScore20.cs`、`StreetLight.cs`、`Lan23.cs`、`Match23.cs`、`MelakaWorld13.cs`、`Semporna18.cs`） |
| **2. 叙事分镜与中文配音** | 原创 130 秒开场故事《十一秒的雨》，结合 AI 辅助分镜插画与 **Qwen3-TTS** 合成中文角色对白并编排至游戏启动流程 | [`src/unity/Assets/Scripts/Story236.cs`](src/unity/Assets/Scripts/Story236.cs)、[`src/pipeline/cinema/Credits.txt`](src/pipeline/cinema/Credits.txt) |
| **3. 自动化构建与双端 QA** | 无头批处理打包 macOS Universal（arm64 + x86_64）与 Windows x64 安装包；6 轮跨图无人值守实机 QA 回归；Mono 跨平台 Mac↔Win TCP 联机互通测试（修复换图击碎掩体卡死与字幕错字） | [`src/pipeline/build/build.sh`](src/pipeline/build/build.sh)、[`src/unity/Assets/Scripts/RoundChecks2361.cs`](src/unity/Assets/Scripts/RoundChecks2361.cs)、[`src/pipeline/build/interop/verify.py`](src/pipeline/build/interop/verify.py) |
| **4. 实机电影摄制与后期** | 编写 Unity 引擎内电影运镜脚本自动拍摄 20+ 组实机镜头（含马六甲与吉隆坡雨夜水洼镜面反射），再经 Python/FFmpeg 分场景胶片调色、节奏剪辑、−14 LUFS 音频母带与黑屏/卡帧自动质检 | [`src/pipeline/cinema/CineShots.cs`](src/pipeline/cinema/CineShots.cs)、[`src/pipeline/cinema/edit.py`](src/pipeline/cinema/edit.py)、[`src/pipeline/cinema/video.py`](src/pipeline/cinema/video.py)、[`src/pipeline/cinema/audio/mix_cinema.py`](src/pipeline/cinema/audio/mix_cinema.py)、[`src/pipeline/cinema/export.sh`](src/pipeline/cinema/export.sh) |
| **5. 交互式电影宣发官网** | 单文件静态宣发官网：基于真实字体像素与距离场的 **WebGL 粘稠熔融金属文字着色器**、双态雨滴/热浪粒子画布、6 章节宣发片导航、交互式 `36.5°C–100°C` 体感模拟器与烈日/雨夜倒影滑块 | [`promo-23.6.1/index.html`](promo-23.6.1/index.html)、[`index.html`](index.html) |

---

## 仓库目录结构

```text
.
├── index.html                        # GitHub Pages 根入口（含 OG 卡片，自动跳转至 V23.6.1 宣发官网）
├── promo-23.6.1/                     # V23.6.1 电影级宣发官网（WebGL 熔融字效 + 19 张实机配图 + 38.6 MB 流媒体宣发片）
│   ├── index.html
│   ├── trailer-cinema.mp4
│   └── *.jpg
├── src/
│   ├── unity/                        # Unity 6 (6000.7.1f1) 完整游戏工程代码与配置
│   │   ├── Assets/Scripts/           # 276 个 C# 源码文件（51,064 行）
│   │   ├── Assets/Editor/            # 命令行批处理打包与检查脚本
│   │   ├── Assets/Kopi88.unity       # 主场景入口
│   │   ├── Packages/ & ProjectSettings/
│   │   └── AGENTS.md                 # 工程设计与角色独立建模规范
│   └── pipeline/
│       ├── build/                    # 双端批处理构建脚本与 Mac↔Windows LAN TCP 互通校验工具
│       └── cinema/                   # Unity 实机运镜拍摄脚本 (CineShots.cs) + Python/FFmpeg 电影剪辑与混音管线
├── p11.html ~ langkawi.html          # Prototype 11–16 历史版本演进实录页
└── Releases (v23.6.1)                # 双端正式安装包（含内置贴图/音频/模型资源）与 1080p 宣发母带
```

> 注：约 288 MB 的二进制贴图、3D 资产与音频资源已直接打包在 [Release `v23.6.1`](https://github.com/toller892/heat-royale-gameplay/releases/tag/v23.6.1) 的双端安装包内，未直接提交至 Git 历史以保持仓库轻量克隆。

---

## 安装说明与 SHA-256 校验（V23.6.1）

- **联机步骤**：房主与队友连接同一局域网，打开 **Heat Royale 23.6.1**，在大厅按 **J** 创建或加入房间（支持 2–4 人，AI 自动补齐 16 人）。
- **签名提示**：当前为试玩版本，macOS 版采用本地 ad-hoc 签名（未经 Apple 公证，首次打开如遇 Gatekeeper 提示请右键「打开」或于系统隐私设置放行），Windows 安装包未代码签名，安装时可自由选择目录。
- **SHA-256 校验值**：
  ```text
  a134923b2503afa7583a7da787f918a0177172b17c0f84818d47b4d13c11ca0c  Heat-Royale-23.6.1-Mac-Internal.dmg
  6f9be5b3592f28ea203121349581969ca2ca14a82083392ba8ac3e6a0df1ca08  Heat-Royale-23.6.1-Windows-x64-Setup.exe
  ```

---

## 历史版本迭代实录（Prototype 11 → V16）

- **[Prototype 16 · 兰卡威天空之桥](https://toller892.github.io/heat-royale-gameplay/langkawi.html)**（[1280×800 原片](https://github.com/toller892/heat-royale-gameplay/releases/download/p16/Langkawi-Sky-Bridge.mp4)）：缆车山间交会与第一人称开镜射击实录。
- **[Prototype 15 · 马六甲光影对比](https://toller892.github.io/heat-royale-gameplay/light.html)**（[1280×800 原片](https://github.com/toller892/heat-royale-gameplay/releases/download/p15/Melaka-Light-Comparison.mp4)）：V14 与 V15 鸡场街、红屋广场、河畔日落同机位光影对比。
- **[Prototype 14 · V13/V14 跑姿对比](https://toller892.github.io/heat-royale-gameplay/run.html)**（[900p 60fps 原片](https://github.com/toller892/heat-royale-gameplay/releases/download/p14/Heat-Royale-Run-Comparison-900p60.mp4)）：抬膝、持枪与急停半速回放对比。
- **[Prototype 13 · 马六甲游船与赤霄龙焰](https://toller892.github.io/heat-royale-gameplay/melaka.html)**（[1080p 60fps 原片](https://github.com/toller892/heat-royale-gameplay/releases/download/p13/Heat-Royale-Melaka-1080p60.mp4)）：鸡场街启程登船开神话箱与红屋广场「赤龙破阵」。
- **[Prototype 12 · 五款神话武器技能演示](https://toller892.github.io/heat-royale-gameplay/skills.html)**（[1080p 60fps 原片](https://github.com/toller892/heat-royale-gameplay/releases/download/p12/Heat-Royale-Skills-1080p60.mp4)）：试枪场主动技能与 0.2× 木箱破坏慢放。
- **[Prototype 11 · 双子塔与七款武器检视](https://toller892.github.io/heat-royale-gameplay/p11.html)**（[1080p 60fps 原片](https://github.com/toller892/heat-royale-gameplay/releases/download/p11/Heat-Royale-1080p60.mp4)）：最早期的双子塔降落实战与七款武器手部动作实录。

---

## 致谢与许可

- 宣发片配乐：*The Summoning* by Scott Buckley（CC BY 4.0）｜打击音效：Impact Sounds by Kenney（CC0 1.0）｜中文语音合成：Qwen3-TTS（详见 [`src/pipeline/cinema/Credits.txt`](src/pipeline/cinema/Credits.txt)）。
- 仓库内网页播放器与工程脚本源码遵循仓库 `LICENSE`（MIT）；游戏美术、音视频及宣发媒体素材版权归 Kopi Arcade 所有。
