---
name: prompt-optimizer
description: >-
  Transform rambling or voice-dictated user prompts into clear, structured,
  high-signal prompts using Antigravity's built-in model, and pause for human
  preview and confirmation before executing the underlying request. Trigger ONLY
  when the user prefixes their input with "优化：" / "轻度优化：" / "深度优化：" / "/opt"
  or explicitly asks to optimize/structure their prompt before execution.
---

# Prompt Optimizer（Antigravity 内置模型版）

## 目标与红线

将用户口述产生的冗长、杂乱、含口误或中途改口的原始需求，**在不消耗外部 API Key 的前提下直接用 Antigravity 内置模型**整理为低歧义、高可执行性的结构化提示词，并**强制等待用户预览确认后再执行**。

### 核心铁律（严格按优先级遵守）

1. **绝不提前执行原需求**：本轮只优化提示词本身，禁止回答里面的问题、禁止改文件、禁止跑变更命令。
2. **保真红线（绝不改偏、绝不扩范围）**：
   - 忠实保留用户真实意图、原文语言、数字、文件路径、报错信息与末尾补充条件（“对了/顺便/注意”）。
   - 严禁凭空捏造需求、严禁替用户擅自做技术选型、严禁扩大改动范围。
3. **只留最终意图，丢弃过程纠结史（Drop Decision History）**：
   - 准确识别口述中的中途自我修正（“本来想用 A，不对算了还是用 B 吧”、“前面说的先不做”），**仅保留最终生效的决定，彻底删除已废弃想法与口语填充词**。
4. **零八股废话，引导而非死板规定（Steer, Don't Prescribe）**：
   - 严禁添加“你是一位拥有 10 年经验的资深架构师”“请深呼吸一步步思考”等角色扮演套话。
   - 按需动态选用模块，无内容的模块直接省略，严禁凑空标题。
5. **清晰度门控（Clarity Gate）**：
   - 在 `light` / `standard` 档位下，若原文已简短明确（约 ≤ 55 字且无明显歧义），只修标点与同音错词并精炼输出，不强拆多级标题。

---

## 三种优化档位

- **轻度整理（`轻度优化：` / `light`）**：去口语废话、修标点与语音同音技术错词、清理自我改口，保持自然紧凑段落/要点，不补额外场景约束，不列待确认问题。
- **标准结构化（`优化：` / `/opt` / `standard`，默认）**：去噪纠偏 + 丢弃改口历史 + 动态结构化（目标 / 背景 / 具体要求 / 约束边界）+ 按场景补齐隐性约束（参考 [references/glossary-and-nudges.md](references/glossary-and-nudges.md)）+ 仅在存在真正阻碍执行的硬缺口时列 1～2 条待确认。
- **深度补全（`深度优化：` / `deep`）**：标准结构化 + 明确阶段拆解与验收标准 + 执行**四维缺口扫描**（Target 作用对象 / Action 具体动作 / Criteria 验收标准 / Scope & Context 范围与上下文），若存在关键缺口或选型分叉，产出 1～3 条高质量待确认问题（每题单一决策点、2～3 个具体选项并附各自利弊、禁止引导性提问）。

---

## 工作区术语纠偏

- 优先对照当前对话上下文、工作区已有目录/文件名，以及 [references/glossary-and-nudges.md](references/glossary-and-nudges.md) 中的常用技术语音同音词表，自动修正语音误识词（如 `安提格拉维蒂 → Antigravity`、`扣代克斯 → Codex`、`麦普 → MCP`、`agents点md → AGENTS.md`）。

---

## 固定输出格式（第一轮预览）

严格按以下简洁结构回复用户，然后**立即停止并等待用户确认**：

### ✨ 优化后提示词（预览）

```markdown
（此处放可直接执行的结构化提示词正文）
```

**整理摘要**
- （1～3 条极简说明：清理了哪处中途改口、纠正了哪些同音词、补入了哪条边界约束）

**待确认缺口**（*若无硬性缺口，直接省略整节*）
- （1～3 条聚焦问题及选项利弊）

> 回复 **「执行」** 直接按以上版本开始干活；也可以告诉我需要微调的地方，或回复 **「轻度」/「深度」** 切换档位重新整理。

---

## 第二轮流转（用户确认后）

- 当用户回复「执行」「确认」「按这个来」「ok」或补充了待确认项/微调意见时，**立即将确认后的优化提示词（合并用户补充）作为正式任务目标展开执行**，不再重复优化。
