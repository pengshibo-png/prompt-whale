# Prompt Whale · 大肥鲸口述提示词优化器

> 一只安静陪伴在 AI 对话框旁的动态蓝白鲸鱼桌宠：**点击即滤杂留精、保真结构化回填，悬停即选常用提示词**。面向 Antigravity、Claude Code、Codex、DeepSeek Harness、CodeBuddy、WorkBuddy、Cursor 及各类终端 / 网页 AI 工具。

---

## 核心特性速览

- **跨全平台 AI 输入框即点即优**：基于 Windows 原生 WPF + UI Automation + 剪贴板安全双通道，自动读取当前 AI 对话框中的草稿，经预览确认后一键回填原输入框（**绝不自动按发送键**）。
- **动态「大肥鲸」桌面悬浮宠**：30 FPS 纯矢量帧动画（轻盈起伏、摆尾、眨眼、悬停喷水冒泡），采用无焦点抢占窗口（`WS_EX_NOACTIVATE`），支持自由拖拽定位；隐藏时自动停止渲染，零空转负担。
- **悬停快捷常用提示词库**：鼠标悬停在大肥鲸上自动展开预设常用提示词卡片，单击直填当前对话框；支持自定义增删改查、分类筛选、置顶与使用频次统计，在桌面端、Web 工作台与 Antigravity 侧边栏间实时共享。
- **6 套蓝白主题随时实时切换**：内置 `#03 冰川微光`、`#11 景德青花`、`#12 雾霾蓝白`、`#14 靛染蓝布`、`#17 薄荷海风`、`#19 极光冰蓝`，可在预览窗顶栏、托盘菜单、Web 工作台或 Antigravity 侧边栏零重启即时换肤并跨端持久同步。
- **零第三方依赖核心引擎**：核心优化引擎与本地 HTTP/SSE 服务仅使用 Node.js 内置模块；Windows 桌面端单文件 C# 直接由系统自带 `.NET Framework 4.x csc.exe` 编译，无需安装 Visual Studio 或臃肿运行时。

---

## 一、项目背景

随着语音输入与 AI 编程 / 对话助手的普及，越来越多开发者习惯直接对着输入框口述一段几百字的需求。但在高频真实使用中，很快会遇到四个反复出现的痛点：

1. **口述天然夹杂纠结史与中途改口**
   口语表达往往边说边调整（例如：“本来想用 Python 定时打包成 zip……不对算了，还是用 Node.js 直接删 14 天前的日志吧”）。如果原样发给 AI，模型很容易把用户已经否决的旧方案也误当成需求写进代码。
2. **语音识别对技术术语的同音误识**
   日常口述中的专业词极易被识别错位（如 `安提格拉维蒂` → `Antigravity`、`扣代克斯` → `Codex`、`麦普` → `MCP`、`agents点md` → `AGENTS.md`），导致主模型理解偏差或反复返工。
3. **市面上的“提示词优化器”容易过度加戏或侵入工作流**
   许多工具喜欢强行套上“你是一位拥有 10 年经验的资深架构师”等八股文、把一句 20 字的简单修改扩写成五大章节，甚至擅自帮用户做技术选型或直接自动发送；还有不少工具只绑定某一个网页插件，切到桌面客户端或终端 CLI 就完全失效。
4. **多 AI 客户端切换时，常用提示词与体验割裂**
   开发者往往同时使用 Antigravity、Claude Code、Codex、DeepSeek Harness、CodeBuddy、WorkBuddy、Cursor、终端和多个网页端 AI。同一批高频约束提示词（如“先只读排查根因再改代码”“复杂改动先出方案”）每次都要反复复制粘贴，效率很低。

**Prompt Whale（大肥鲸）** 正是为解决这四个痛点而生：像鲸鱼吞吐海水、滤去杂质只留精华一样，把杂乱冗长的原始口述无痛提纯为高信噪比、忠实原意的结构化提示词，并把常用提示词库与统一交互带到你正在使用的每一个 AI 工具里。

---

## 二、使用方法（如何使用）

### 1. 环境要求

- **Node.js >= 20**（核心服务、CLI、Web 工作台跨平台可用，零第三方 npm 依赖）
- **Windows 10 / 11**（仅桌面大肥鲸悬浮宠与快捷方式脚本需要系统内置 `.NET Framework 4.x`）
- 任意 **OpenAI 兼容接口** 的大模型 API Key（默认配置支持阿里云 Token Plan / 商汤 SenseNova / 百度千帆，也支持一键改配 DeepSeek、OpenAI、本地 Ollama 等）

### 2. 配置 API Key（严禁写入仓库）

任选以下两种方式之一：

**方式 A：配置环境变量（推荐）**

参考根目录 [`.env.example`](.env.example)，在终端或系统环境变量中设置对应 Key：

```powershell
# 默认配置（config/settings.default.json）读取的环境变量名
setx ALIYUN_TOKEN_PLAN_API_KEY "your_api_key_here"

# 可选：配置备用 Provider 环境变量，主端点异常时自动故障转移
setx SENSENOVA_API_KEY "your_fallback_key_here"
setx QIANFAN_TOKEN_PLAN_API_KEY "your_fallback_key_here"
```

**方式 B：使用本地覆写文件切换任意 OpenAI 兼容端点**

复制 [`config/settings.example.json`](config/settings.example.json) 为 `config/settings.json`（已被 `.gitignore` 严格忽略），按需修改 `baseUrl`、`apiKeyEnv` 与 `defaultModel`：

```json
{
  "llm": {
    "provider": "openai-compatible",
    "baseUrl": "https://api.deepseek.com/v1",
    "apiKey": "",
    "apiKeyEnv": "OPENAI_API_KEY",
    "defaultModel": "deepseek-chat"
  },
  "widget": {
    "theme": "glacier"
  }
}
```

### 3. 编译原生桌宠并创建桌面快捷方式（Windows）

```powershell
# 1) 编译 Windows 原生大肥鲸微件到 %LOCALAPPDATA%\PromptOptimizer\PromptOptimizer.exe
npm run build:native

# 2) （可选）生成 6 尺寸喷水蓝白鲸鱼图标并在桌面创建「提示词整理.lnk」快捷方式
powershell -ExecutionPolicy Bypass -File scripts/create-desktop-shortcut.ps1
```

### 4. 启动、停止与日常使用

```bat
:: 启动本地核心引擎 + 大肥鲸桌面悬浮宠
scripts\start.cmd

:: 停止全部进程
scripts\stop.cmd
```

启动后，你可以通过 **4 种入口** 无缝使用：

| 使用入口 | 触发方式 | 适用场景 |
|---|---|---|
| **大肥鲸桌面悬浮宠** | 切到任意受支持 AI 应用时自动浮现；**单击**自动抓取当前输入框并整理；**悬停**展开常用提示词一键填入；**按住拖拽**调整位置；**`Alt + O`** 全局唤出预览窗 | Antigravity、CodeBuddy、WorkBuddy、Codex/ChatGPT、DeepSeek Harness、Claude、Cursor、VS Code、终端及主流 AI 网页 |
| **系统托盘菜单** | 右键右下角鲸鱼托盘图标 | 随时切换 **6 套蓝白风格**、切换「仅 AI 白名单 / 全部窗口」、开关悬浮宠、设置开机自启、打开 Web 工作台 |
| **Web 在线工作台** | 浏览器访问 `http://127.0.0.1:17890` | 流式预览三档整理效果、可视化管理「常用提示词」库、回溯「历史草稿箱」、在线编辑语音热词表与查看场景规则 |
| **CLI 命令行** | `node src/cli/cli.js --mode standard "你的口述内容"` | 脚本管道集成、快速终端整理与调试 |

#### 6 套内置蓝白风格一览

| 风格编号与名称 | 风格 ID | 视觉气质 |
|---|---|---|
| `#03 冰川微光`（默认） | `glacier` | 清透冰川白底 + 澄澈天蓝主色 |
| `#11 景德青花` | `porcelain` | 温润瓷白底 + 古典青花钴蓝 |
| `#12 雾霾蓝白` | `morandi` | 低饱和雾蓝灰白，适合长时间沉浸阅读 |
| `#14 靛染蓝布` | `indigo` | 极简冷白 + 沉稳靛青蓝 |
| `#17 薄荷海风` | `mint` | 淡薄荷水蓝 + 通透青绿海蓝 |
| `#19 极光冰蓝` | `arctic` | 浅冰蓝画布 + 深海极光蓝高光 |

在任意一端切换风格后，设置会自动写入本地 `config/settings.json`，预览窗、悬停卡片、托盘勾选状态、Web 工作台与 Antigravity 侧边栏即时保持一致。

#### 配套 Antigravity 侧边栏插件（可选）

源码位于 `plugins/antigravity-prompt-optimizer/`，支持在 Antigravity 对话中使用 `优化：` / `轻度优化：` / `深度优化：` / `/opt` 前缀，或在右侧辅助栏打开交互式面板：

```bash
cd plugins/antigravity-prompt-optimizer/mcp
npm install
node build-ui.mjs
```

如需将插件复制到其他目录运行，可通过环境变量 `PROMPT_OPTIMIZER_ROOT` 指向本仓库根目录。

---

## 三、项目的构造思想

Prompt Whale 的设计不是“给大模型套个润色壳”，而是围绕**高保真、低打扰、强解耦、可演进**沉淀出的五项工程原则：

### 1. 保真红线（Fidelity Redline & Scope Containment）
优化器的唯一职责是**把用户的真实意图提纯并结构化**，而不是替用户回答问题或擅自扩展需求。系统在 Prompt 规则与测试断言中严格锁定：
- 保留用户原语言，精确保留文件路径、标识符、数值、命令和末尾顺口补充的约束；
- 严禁凭空捏造功能、严禁擅自拍板技术选型、严禁扩大任务范围。

### 2. 只留最终意图，丢弃纠结史（Drop Decision History）& 零八股废话（Steer, Don't Prescribe）
针对口述“边想边改口”的典型特征，显式要求模型识别自我更正并彻底剔除已否决的旧想法，只保留最终拍板的方案；同时彻底禁止“你是一位 10 年资深专家”“请深呼吸”等低信息密度套话，用清晰的目标、上下文与约束直接引导下游 AI Agent。

### 3. 清晰度门控与四维缺口扫描（Clarity Gate & 4D Gap Scan）
按任务复杂度提供三档渐进控制，避免“杀鸡用牛刀”：
- **`light`（轻度整理）**：只去口语废话、修标点、纠偏同音术语、清改口，不强行加标题或追问；
- **`standard`（标准结构化）**：启用清晰度门控（默认 `≤ 55` 字的明确短指令只做轻修，不强塞多级标题）；长需求按内容动态组织模块，空模块直接省略；
- **`deep`（深度补全与缺口诊断）**：沿 **Target（对象）/ Action（动作）/ Criteria（验收标准）/ Scope & Context（边界上下文）** 四维扫描关键缺失，按“单题单决策、2～3 个带利弊的具体选项、中立无引导”原则在 `<open_questions>` 中输出待确认项。

### 4. 不点不扰 + 草稿先行 + 人机确认闭环（Zero-Intrusion & Human-in-the-Loop）
- **平时静默**：悬浮宠只在命中白名单的 AI 窗口旁出现且绝不抢占焦点，用户不点击时完全不干预输入；
- **草稿先落盘**：点击整理前先把原始长口述写入 `data/history.json`，即使断网或 API 异常也绝不丢稿；
- **人工确认再回填**：整理结果先在轻量预览窗展示（附改动说明与待确认缺口），允许手动编辑和切换档位，确认后仅回填原输入框，**永远不代按发送键**。

### 5. 内核与多端外壳彻底解耦（Shared Core, Multi-Surface Shells）
所有优化规则、热词词典、声明式场景约束、历史记录、常用词库与主题配置全部收敛在纯 Node.js 核心层与本地 JSON 文件中；Windows 桌宠、Web 工作台、CLI、Antigravity MCP 插件只是不同形态的轻外壳，共享同一套规则与真源数据。

---

## 四、架构及实现方式

### 1. 四层解耦总览架构

```mermaid
flowchart TB
    subgraph L4["L4 · 多端交互外壳"]
        WPF["Windows 原生大肥鲸桌宠 (WPF / UIA / Win32)"]
        WEB["Web 在线工作台 (preview-ui.html)"]
        AGY["Antigravity 侧边栏插件 (MCP App)"]
        CLI["CLI 命令行 (src/cli/cli.js)"]
    end

    subgraph L3["L3 · 本地服务与状态真源"]
        SRV["原生 HTTP / SSE 服务 (127.0.0.1:17890)"]
        CFG["配置与主题 (settings.default.json + settings.json)"]
        DATA["本地数据 (saved-prompts.json / history.json)"]
    end

    subgraph L2["L2 · 声明式规则与词典"]
        GLOSS["同音技术热词表 (config/glossary.json)"]
        NUDGE["声明式场景约束引擎 (config/nudges/*.json)"]
    end

    subgraph L1["L1 · 核心优化内核 (src/core)"]
        OPT["编排器 optimizer.js"]
        BLD["提示词构建器 prompt-builder.js"]
        LLM["多 Provider LLM / SSE 客户端 llm-client.js"]
        PRS["XML 结构解析器 parser.js"]
    end

    WPF -->|HTTP REST| SRV
    WEB -->|HTTP + SSE| SRV
    AGY -->|MCP stdio 直调内核| OPT
    CLI -->|直调内核| OPT
    SRV --> OPT
    SRV --> CFG
    SRV --> DATA
    OPT --> GLOSS
    OPT --> NUDGE
    OPT --> BLD --> LLM --> PRS
```

### 2. 单次优化流水线（Pipeline）

```mermaid
flowchart LR
    A["原始口述 / 输入框文本"] --> B["1. 草稿先行落盘<br/>history-store.js"]
    B --> C["2. 长词优先热词纠偏<br/>glossary.js"]
    C --> D["3. 声明式场景约束匹配<br/>nudge-engine.js"]
    D --> E["4. 构建 L1 系统消息<br/>(档位+门控+XML格式)"]
    E --> F["5. 多 Provider 调用 / SSE 流式<br/>llm-client.js"]
    F --> G["6. 解析三标签输出<br/>optimized_prompt / summary / open_questions"]
    G --> H["7. 更新历史状态并呈送预览窗<br/>人工确认后回填(不自动发送)"]
```

### 3. 各层关键实现细节

#### （1）L1 核心引擎（`src/core/`）
- **`glossary.js`**：读取 `config/glossary.json`，对常见语音误识词按长度降序优先做确定性正则替换（ASCII 词带词边界保护，避免误伤单词子串），同时把全部标准术语表注入系统提示供 LLM 做上下文二次纠偏。
- **`prompt-builder.js`**：集中维护 `light / standard / deep` 三档指令、清晰度门控提示（`clarityBypassMaxChars`）、热词上下文与场景约束注入，并强制模型仅输出 `<optimized_prompt>`、`<summary>`、`<open_questions>` 三个 XML 区块。
- **`parser.js`**：提取三段 XML 结构，安全兼容提示词正文内嵌的 Markdown 代码块与多行列表，解析异常时回退原文不丢信息。
- **`llm-client.js`**：基于 Node.js 原生 `fetch` 实现同步与 SSE 流式调用（支持 `<optimized_prompt>` 流式实时预览）；内置多 Provider 故障转移列表与 `5xx / 429` 指数退避重试，自动按 `apiKey` → 环境变量 `apiKeyEnv` → 可选本地文件解析凭据。
- **`config-store.js` / `history-store.js` / `saved-prompts-store.js`**：实现 `settings.default.json` + 本地 `settings.json` 深度合并（`deepMerge`），以及历史草稿与常用提示词库的 CRUD、分类检索、自动标题生成、置顶排序与使用计数。

#### （2）L2 声明式场景约束引擎（`src/core/nudge-engine.js` + `config/nudges/*.json`）
- 启动或评估时扫描 `config/nudges/*.json`，校验每条规则的 `id`、`nudge`、`modes`、`criteria.match` 与 `criteria.exclude` 正则合法性；
- **单规则故障隔离**：任意规则文件 JSON 损坏或正则非法时仅记录到 `skipped` 并跳过，绝不阻塞主流程；
- 命中规则按 `priority` 升序拼接注入 L1 提示词，若与用户明确指令冲突（如用户主动说“不用先问，直接改代码”），由 `exclude` 守卫与原文优先原则自动避让。

#### （3）L3 本地 HTTP / SSE 服务与 Web 工作台（`src/server/`）
- **`server.js`**：使用原生 `node:http` 暴露 REST 与 SSE 流式接口，仅监听本机回环地址 `127.0.0.1`；对客户端返回配置前通过 `sanitizeSettingsForClient()` 掩码主 Provider 与备用 Provider 的 `apiKey`。
- **`preview-ui.html`**：单文件零构建现代前端工作台，通过 CSS 自定义属性管理 6 套蓝白主题，支持切换即刻持久化到 `/api/settings` 并在窗口重获焦点时与桌面端自动同步。

#### （4）L4 Windows 原生大肥鲸桌宠（`native/PromptOptimizerWidget.cs` + `native/build.ps1`）
- **零外部 SDK 单文件编译**：纯 C# 5 + WPF 代码，通过系统自带 `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` 编译；为兼容路径中含单引号等特殊字符的目录，`build.ps1` 自动输出到 `%LOCALAPPDATA%\PromptOptimizer\PromptOptimizer.exe` 并通过 `root.txt` 绑定仓库路径，同时将 `create-desktop-shortcut.ps1` 生成的 6 尺寸喷水鲸鱼图标通过 `/win32icon:` 嵌入 EXE。
- **跨应用安全采集与回填（`InputBridge`）**：
  - 使用 `WS_EX_NOACTIVATE` 创建悬浮宠窗口，避免点击或显示时抢走宿主 AI 窗口焦点；拖拽判定按显示器 DPI 自适应缩放（`Math.Max(8, 7 * _dpiScale)`），杜绝高分屏下轻点误判为拖动。
  - 兼容 Antigravity、CodeBuddy / CodeBuddy CN、WorkBuddy、Codex / ChatGPT Desktop、DeepSeek Harness、Cursor、VS Code、终端与浏览器 AI 页面：先通过 UI Automation 读取焦点输入控件（过滤 `IsPassword`、只读控件以及 Electron/Chromium 内部页面 URL），若读不到再通过分步组合键 + `GetClipboardSequenceNumber()` 双阶段剪贴板校验安全采集，并恢复原剪贴板内容。
  - **终端安全通道**：识别到 Windows Terminal / PowerShell / cmd / WezTerm 等终端进程时，严禁发送 `Ctrl+C`，防止误杀正在运行的命令行进程。
- **动态换肤总线与矢量桌宠（`ThemeManager` + `FloatingButtonWindow`）**：
  - `ThemeManager` 集中管理 6 套蓝白主题的 17 个语义画刷资源，写入 `Application.Current.Resources` 并触发 `ThemeChanged` 事件，使 `PreviewWindow`、`QuickPromptsPopupWindow` 与系统托盘子菜单瞬间联动换色。
  - `FloatingButtonWindow` 使用 WPF 矢量几何与 30 FPS `DispatcherTimer` 驱动游动、摆尾、眨眼、拖拽倾角、悬停开心眼与水柱冒泡动画，隐藏时自动停表节省电量。

#### （5）Antigravity 侧边栏插件（`plugins/antigravity-prompt-optimizer/`）
- 通过 `mcp/server.mjs` 实现标准 JSON-RPC stdio MCP Server，暴露 `open_prompt_optimizer` 及 App-only 工具（`app_optimize_prompt`、`app_list_prompts`、`app_create_prompt`、`app_update_prompt`、`app_delete_prompt`、`app_use_prompt`、`app_set_theme` 等）；
- 直接复用仓库内 `src/core/` 模块，保证与桌面端、Web 工作台共享同一套优化引擎、常用词库和蓝白主题状态。

---

## 五、其他需要说明的内容

### 1. 目录结构

```text
prompt-whale/
├── .env.example                           # 环境变量配置模板（不含真实密钥）
├── .gitattributes                         # 锁定 .cmd/.ps1 为 CRLF、源码为 LF
├── .gitignore                             # 隔离密钥、本地配置、缓存、运行数据与二进制
├── LICENSE                                # MIT 开源协议
├── README.md                              # 项目说明文档
├── package.json                           # Node 入口脚本（零核心第三方依赖）
├── config/
│   ├── settings.default.json              # 默认配置与 AI 客户端白名单（无密钥）
│   ├── settings.example.json              # 通用 OpenAI 兼容端点覆写模板
│   ├── glossary.json                      # 个人与技术领域语音同音热词纠偏表
│   └── nudges/                            # 声明式场景约束规则（可热增删）
│       ├── 10-complex-plan.json           # 复杂重构先出方案
│       ├── 20-deliverable-format.json     # 调研分析结论先行与结构化呈现
│       ├── 30-decision-fork.json          # 选型分叉列选项与利弊
│       ├── 40-bugfix-scope.json           # 修 Bug 聚焦范围不顺手大改
│       └── 50-readonly-guard.json         # 只读排查禁改文件守卫
├── native/
│   ├── PromptOptimizerWidget.cs           # Windows 原生大肥鲸桌宠、预览窗、托盘与换肤引擎
│   └── build.ps1                          # 基于系统内置 csc.exe 的编译部署脚本
├── plugins/
│   └── antigravity-prompt-optimizer/      # 配套 Antigravity 插件源码（不含构建产物与依赖）
├── scripts/
│   ├── start.cmd / start.ps1              # 一键启动核心引擎与桌宠
│   ├── stop.cmd / stop.ps1                # 一键停止服务与桌宠
│   └── create-desktop-shortcut.ps1        # 绘制 6 尺寸鲸鱼图标、创建快捷方式并刷新图标缓存
├── src/
│   ├── core/                              # L1 + L2 纯解耦核心优化引擎与本地持久化模块
│   ├── server/                            # L3 原生 HTTP/SSE 服务与 Web 工作台
│   └── cli/                               # CLI 入口与 6 场景自动化基准评测套件
├── reports/
│   └── benchmark-report.md                # 示例端到端基准评测报告
└── tests/
    ├── core.test.js                       # 核心引擎、热词、规则隔离、常用词 CRUD 单元测试
    └── server.test.js                     # HTTP/SSE 接口与 Web 工作台集成测试
```

### 2. 本地 HTTP API 速查（二次开发 / 集成参考）

服务默认监听 `http://127.0.0.1:17890`：

| 方法与路径 | 说明 |
|---|---|
| `GET /` | Web 工作台页面 |
| `GET /api/health` | 健康检查、默认模型与 API Key 就绪状态 |
| `POST /api/optimize` | 同步执行提示词优化（入参：`rawText`, `mode`, `model`, `targetApp`） |
| `POST /api/optimize/stream` | SSE 流式提示词优化（推送 `progress` / `done` / `error` 事件） |
| `GET / PUT /api/settings` | 读取 / 增量合并保存本地配置（含 `widget.theme` 蓝白主题切换，返回已脱敏） |
| `GET / POST / PUT / DELETE /api/prompts` | 常用提示词库的检索、新建、编辑、置顶与删除（支持 `POST /api/prompts/:id/use` 记次） |
| `GET / DELETE /api/history` | 查询或清空本地历史草稿箱 |
| `GET / PUT /api/glossary` | 查询或更新语音同音技术热词表 |
| `GET /api/nudges` | 查看已加载的声明式场景约束规则及跳过明细 |

### 3. 如何自定义扩展

- **新增个人语音热词**：在 Web 工作台「术语热词」页直接编辑，或修改 `config/glossary.json`，添加 `{ "canonical": "标准词", "variants": ["常见语音误识词"] }` 即可生效。
- **新增声明式场景约束**：在 `config/nudges/` 下新建一个 JSON 文件（如 `60-sql-safety.json`），定义 `id`、`priority`、`modes`、`criteria.match`、`criteria.exclude` 与 `nudge` 即可自动加载，无需改动业务代码。
- **新增受支持的桌面 AI 工具**：在本地 `config/settings.json` 的 `widget.targetProcesses` 与 `widget.titleKeywords` 中追加进程名或窗口标题关键词即可。

### 4. 测试与验证

```bash
# 运行全部核心单元与 HTTP 集成测试（无 API Key 亦可直接通过；配置 Key 后自动附带端到端实测）
npm test

# 运行 6 组真实场景口述样本基准评测（需配置 API Key）
npm run benchmark

# 运行 Windows 桌宠桥接逻辑、URL 过滤与 6 套蓝白主题自检（需先执行 npm run build:native）
"%LOCALAPPDATA%\PromptOptimizer\PromptOptimizer.exe" --test-bridge

# 运行带本地后端联调的自检
"%LOCALAPPDATA%\PromptOptimizer\PromptOptimizer.exe" --self-test
```

### 5. 安全、隐私与已知限制

- **纯本地运行**：除向用户自行配置的 LLM 端点发送待优化文本外，不连接任何第三方遥测或云端存储服务；HTTP 服务仅绑定 `127.0.0.1`。
- **凭据不入库**：`.gitignore` 默认屏蔽 `.env`、`config/settings.json`、`data/`、`bin/` 及各类缓存目录；请勿在公开仓库提交个人 API Key 或 `data/history.json`。
- **平台差异**：核心引擎、Web 工作台、CLI 与 Antigravity 插件源码跨平台运行；大肥鲸原生悬浮宠、UI Automation 跨应用读写与 `.lnk` 桌面快捷方式目前面向 **Windows 10 / 11** 设计。
- **终端与特殊受限窗口**：对管理员权限运行的宿主窗口，普通权限桌宠受 Windows UIPI 保护无法注入按键，可在预览窗内复制结果手动粘贴。

---

## License

本项目采用 [MIT License](LICENSE) 开源。桌面大肥鲸形象灵感致敬开源社区 MIT 协议鲸鱼桌宠设计理念，所有矢量图形、动画与 6 套蓝白主题色板均由本项目原创重绘实现。

---

## 作者与作品主页 / Author & Showcase

- **作品详情页**：[Prompt Whale · 大肥鲸口述提示词优化器](https://pengshibo.com/works/prompt-whale/)
- **作者官网**：[柔水.DESIGN（彭世博） · pengshibo.com](https://pengshibo.com/)
