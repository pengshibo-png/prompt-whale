# 大肥鱼 · 口述提示词优化器（Prompt Optimizer）

面向 **Antigravity、Claude Code、Codex、DeepSeek Harness（DSH）、CodeBuddy、WorkBuddy、Cursor** 及常见终端/网页 AI 工具的跨平台口述提示词结构化优化器。

## 核心特性

- **大肥鱼动态桌宠（Windows 原生 WPF）**：基于无焦点抢占窗口（`WS_EX_NOACTIVATE`）与 UI Automation / 剪贴板双通道读写；点击桌宠即可自动读取当前 AI 对话框草稿、整理并预览回填（绝不自动发送）。
- **悬停快捷常用提示词**：鼠标悬停在大肥鱼桌宠上自动弹出常用提示词卡片，一键填入当前对话框；支持自定义增删改查、分类筛选与置顶，跨桌面端、Web 工作台与 Antigravity 侧边栏共享。
- **6 套蓝白主题随时实时切换**：内置 `#03 冰川微光`、`#11 景德青花`、`#12 雾霾蓝白`、`#14 靛染蓝布`、`#17 薄荷海风`、`#19 极光冰蓝`，在预览窗顶栏、系统托盘菜单、Web 工作台或 Antigravity 侧边栏切换后立即生效并跨端持久化同步。
- **四层解耦优化架构**：
  - **L1 规则内核**：保真红线（不扩范围、保留最终意图、剔除中途改口）、零角色扮演废话、清晰度门控、四维缺口扫描与同音技术热词纠偏（`config/glossary.json`）。
  - **L2 声明式场景约束**：`config/nudges/*.json` 优先级规则引擎，支持异常隔离与中英文匹配。
  - **L3 预览确认闭环**：支持轻度 / 标准 / 深度三档切换、手动微调、改动摘要与待确认缺口。
  - **L4 多端外壳**：Windows 原生桌宠 + 本地 Web 工作台 + Antigravity 侧边栏 MCP App 插件。

---

## 环境准备与凭据配置

- **Node.js >= 20**（核心服务零第三方 npm 依赖）
- **Windows 10 / 11**（仅桌面悬浮宠与快捷方式需要系统内置 `.NET Framework 4.x csc.exe`）

### 配置 LLM API Key（任选其一，严禁提交到仓库）

1. **通过环境变量配置**（推荐，参考 [`.env.example`](.env.example)）：

   ```powershell
   # 示例：配置默认 provider 对应的环境变量（或改用你自己的 OpenAI 兼容端点）
   setx ALIYUN_TOKEN_PLAN_API_KEY "your_api_key_here"
   ```

2. **通过本地配置文件覆盖**：复制 [`config/settings.example.json`](config/settings.example.json) 为 `config/settings.json`（已被 `.gitignore` 忽略），按需修改 `baseUrl`、`apiKeyEnv` 与 `defaultModel`。

---

## 快速开始

### 1. 编译原生桌宠并创建桌面快捷方式（Windows）

```powershell
# 编译原生悬浮微件到 %LOCALAPPDATA%\PromptOptimizer\PromptOptimizer.exe
npm run build:native

# （可选）在桌面创建带多分辨率鲸鱼图标的「提示词整理」快捷方式
powershell -ExecutionPolicy Bypass -File scripts/create-desktop-shortcut.ps1
```

> 注：若项目所在路径包含单引号等特殊字符，`native/build.ps1` 会自动将原生程序部署到 `%LOCALAPPDATA%\PromptOptimizer\PromptOptimizer.exe` 并通过 `root.txt` 关联项目根目录，避免 .NET CLR 路径解析限制。

### 2. 启动与停止

```bat
scripts\start.cmd
scripts\stop.cmd
```

启动后：
- 切换到受支持的 AI 客户端、编辑器、终端或网页时，大肥鱼桌宠会自动出现；点击整理或按 **`Alt + O`** 唤出预览窗，悬停可快速选用常用提示词。
- 浏览器访问 `http://127.0.0.1:17890` 使用 Web 工作台（支持流式预览、常用词库、历史草稿、热词表与 6 套蓝白风格切换）。

### 3. 命令行直接调用（CLI）

```bash
node src/cli/cli.js "呃我想在安提格拉维蒂里面看下登录超时原因先别改代码"
node src/cli/cli.js --mode deep "帮我给后台接口加一套防刷限流机制"
```

### 4. 配套 Antigravity 侧边栏插件（可选）

源码位于 `plugins/antigravity-prompt-optimizer/`：

```bash
cd plugins/antigravity-prompt-optimizer/mcp
npm install
node build-ui.mjs
```

如需将插件复制到其他目录运行，可通过环境变量 `PROMPT_OPTIMIZER_ROOT` 指定本仓库根目录。

---

## 测试与评测

```bash
# 运行核心引擎与 HTTP 服务测试（无 API Key 也可通过基础测试；配置 Key 后自动附带实测）
npm test

# 运行 6 组真实口述样本端到端评测（需已配置 API Key）
npm run benchmark

# 运行 Windows 跨应用桥接与主题自检（需先执行 npm run build:native）
"%LOCALAPPDATA%\PromptOptimizer\PromptOptimizer.exe" --test-bridge
```

---

## 目录结构

```text
prompt-optimizer/
├── config/
│   ├── settings.default.json           # 默认配置（不含任何真实密钥）
│   ├── settings.example.json           # 通用 OpenAI 兼容端点配置模板
│   ├── glossary.json                   # 语音同音技术热词纠偏表
│   └── nudges/*.json                   # 声明式场景约束规则
├── native/
│   ├── PromptOptimizerWidget.cs        # Windows WPF 桌宠、预览窗、托盘与 6 主题引擎
│   └── build.ps1                       # 原生 EXE 编译部署脚本
├── plugins/
│   └── antigravity-prompt-optimizer/   # 配套 Antigravity 插件源码（不含 node_modules 与构建产物）
├── scripts/
│   ├── start.cmd / start.ps1           # 一键启动服务与桌宠
│   ├── stop.cmd / stop.ps1             # 一键停止
│   └── create-desktop-shortcut.ps1     # 生成多分辨率鲸鱼图标与桌面快捷方式
├── src/
│   ├── core/                           # L1 + L2 核心优化引擎与常用词/历史存储
│   ├── server/                         # 本地 HTTP/SSE 服务与 Web 工作台
│   └── cli/                            # CLI 入口与评测脚本
├── reports/benchmark-report.md         # 示例基准评测报告
└── tests/                              # 单元与集成测试
```

## License

MIT License — 详见 [LICENSE](LICENSE)。
