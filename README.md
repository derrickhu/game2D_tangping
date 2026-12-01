# 末日躺平：隔离惊魂 (Unity / 团结引擎 2022.3.62t8 多人联机版)

1:1 对标《躺平发育》核心体验打造的 **末日生化微恐题材 + 多人组队（双人合住大套间 / 相邻单人房交叉联防）** 2D 塔防小游戏项目，沉淀了跨编辑器与微信/抖音 WebGL 小游戏通用的 **C# WebSocket 权威联机底层框架**。

## 目录结构

- `Assets/`：团结引擎 (`2022.3.62t8`) 客户端工程
  - `Scenes/MainGame.unity`：完整游戏主场景
  - `Scripts/Network/`：可复用的跨平台 C# WebSocket 联机同步层（Editor 使用 `.NET ClientWebSocket` 线程安全队列，WebGL 小游戏自动切换 `Plugins/WebGL/WebSocketBridge.jslib`）
  - `Scripts/Gameplay/QuarantineWorldController.cs`：`26×34` 异形 9 房间迷宫渲染、角色摇杆平滑插值移动、全图自由拖拽缩放与原位点选交互
  - `Scripts/UI/HauntedUiController.cs`：幽暗主界面、经典 `1 变异暴君 VS 6 幸存者` 准备页、顶部存活状态与步骤任务引导条、原位绿色跳动 `[⬆]` 箭头、4 分类建造与升级弹窗
  - `Resources/Sprites/` & `Resources/Audio/`：末日微恐顶视角精灵贴图、防化砖与网格地砖、心跳氛围与抓门/机枪音效
- `Server/`：独立 Node.js + TypeScript 权威状态同步服务端（`ws://0.0.0.0:2567`）
  - `src/mapData.ts`：`26×34` 9 房间（3 间双人联防大套间 + 6 间 L型/U型异形单人房）地图与网格定义
  - `src/QuarantineRoom.ts`：`15Hz` 权威房间循环、6 位好友开黑房邀请码、25 秒选房倒计时、自动感应门与前置条件校验、暴君狂暴/震慑与残血逃回培养舱回血 AI

## 启动与联机试玩指南

```bash
# 1. 启动权威联机服务端 (默认监听 ws://0.0.0.0:2567)
cd Server
npm install
npm run start
```

2. 在 **团结引擎 `2022.3.62t8`** 中打开项目根目录 `/Users/rosa/rosa_games/game2D_tangping`（当前已在编辑器中打开），打开 `Assets/Scenes/MainGame.unity` 点击 **Play**：
   - **单人快速体验**：点击 **「▶ 开始游戏（快速匹配）」** ➔ 在 `1 VS 6` 准备界面点击 **「准备」** ➔ 推虚拟摇杆（或键盘 `WASD`）跑进任意隔离间点击 **「入舱躺平」**！
   - **双人/多人好友同房开黑**：一人点击 **「创建好友开黑房」** 获得 6 位房间号，好友点击 **「输入房号组队」** 输入该 6 位数字即可进入同一局 `1 VS 6` 大厅；开局后两人可一起冲进中央上/下的 **【A1 / A2 双人联防舱】** 各躺一张床共同守门发育，也可抢门对门单人房隔着走廊交叉火力互救！
