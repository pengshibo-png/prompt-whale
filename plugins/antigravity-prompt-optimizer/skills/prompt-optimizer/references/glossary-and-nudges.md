# 术语同音纠偏表与场景约束参考（Glossary & Nudges）

## 1. 高频语音同音技术词纠偏表

口述文本中出现下列近音词时，结合上下文纠正为标准写法（未提及则忽略）：

| 标准写法 | 常见语音误识变体 |
|---|---|
| `Antigravity` | 安提格拉维蒂、安提格拉维特、安替格拉维蒂、anti gravity、antigrav |
| `Claude Code` | 克劳德扣的、克劳德code、克劳德代码、claudecode、cloud code |
| `Codex` | 扣代克斯、科德克斯、考代克斯、code x、口代克斯 |
| `DeepSeek Harness` | deepseek harness、迪普希克哈尼斯、deepseek哈尼斯 |
| `DSH` | d s h |
| `CodeBuddy` | 扣的巴迪、code buddy、科德巴迪 |
| `MCP` | 麦普、m c p |
| `AGENTS.md` | agents点md、agent点md、agents md |
| `CLAUDE.md` | claude点md、克劳德点md、claude md |
| `SKILL.md` | skill点md、skills点md、skill md |
| `Hook` | 虎克、霍克、互克 |
| `Subagent` | sub agent、萨布agent |
| `Token` | 偷肯、头肯、托肯 |
| `Prompt` | 普朗普特、普朗特、扑浪特 |
| `SenseNova` | 森斯诺瓦、sense nova |
| `UI Automation` | ui automation、u i automation、uia自动化 |

---

## 2. 按任务场景补齐隐性约束（Nudges，仅用于 `standard` / `deep`）

若与用户原文明确要求冲突（如用户明确说了“不用先问直接改”），以用户原文为准：

1. **复杂重构 / 多文件架构改动**：补入「如涉及多文件或结构性改动，请先给出简明修改方案与影响文件清单，待确认后再执行代码修改」。
2. **调研 / 对比 / 报告 / 方案梳理**：补入「结论先行，优先使用清晰分节、表格与要点列表呈现，避免冗长散文堆砌」。
3. **存在路线分叉 / 技术选型权衡**：补入「关键路线分叉请列出具体候选方案及其核心利弊供决策；可逆的次要实现细节请直接采用合理默认值并注明」。
4. **Bug 排查 / 报错修复**：补入「先定位根因，仅针对该问题做最小必要修改，不顺手重构无关代码，并说明验证修复的方法」。
5. **纯阅读 / 评估 / 咨询（无修改意图）**：补入「当前仅做阅读分析与结论说明，暂不修改项目文件」。

---

## 3. 待确认缺口（Open Questions）五条编写铁律

1. **单决策点**：每题只问一个决策点，禁止把“选什么库 + 怎么配参数”揉成一题。
2. **具体可选项**：给出 2～3 个具体选项，禁止“采用最佳实践 / 其他方案”等空泛选项。
3. **写清利弊（Trade-offs）**：每个选项用一句话交代适用前提与代价。
4. **中立无引导**：禁止带偏见的诱导式提问（如“是否采用更优秀的 A 方案？”）。
5. **克制数量**：`standard` 档位 0～2 题（能安全推断就不问），`deep` 档位 1～3 题。
