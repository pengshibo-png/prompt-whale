/**
 * L1 Prompt Builder — synthesizes the 4-layer optimization blueprint:
 * 1. Fidelity Redline & Scope Containment (waltherhuggo/PromptEnhancer)
 * 2. Steer Don't Prescribe, Zero Fluff, Drop Decision History (severity1/claude-code-prompt-improver)
 * 3. Clarity Gate & 4D Gap Scan + Question Patterns (severity1)
 * 4. Chinese Dictation Denoising & Glossary Hints (CapsWriter / SayIt)
 */

const MODE_INSTRUCTIONS = {
  light: `【当前档位：轻度整理（light）】
- 只做：去除口语填充词（如“那个、就是说、然后、呃、其实吧”）与无意义重复、修复标点断句、纠正语音同音技术错词、清理中途自我否决的废话（保留最终决定）。
- 不要做：不要强行拆分成多级 Markdown 标题，不要补充额外约束条件，不要列待确认问题（<open_questions> 留空）。保持自然紧凑的一段或简短要点即可。`,

  standard: `【当前档位：标准结构化（standard）】
- 将杂乱口述整理为直接可发给 AI 编程/对话助手的高信噪比结构化提示词。
- 按内容实际需要动态选用模块（例如：目标、背景/上下文、具体要求、约束与边界），**没有内容的模块直接省略，严禁凑空标题**。
- 若原文简短明确（例如单步明确小修改），保持 1～3 行精炼表达即可，**禁止把一句话小题大做成多章节八股文**。
- 仅当原文存在真正阻碍执行的严重歧义或硬性信息缺失时，才在 <open_questions> 列出 1～2 个极简待确认点；若主Agent可合理推断，则 <open_questions> 留空。`,

  deep: `【当前档位：深度补全与缺口诊断（deep）】
- 在标准结构化基础上，将多步骤任务拆解出清晰的先后阶段与可验证的完成标准（Acceptance Criteria）。
- 执行四维完整度扫描：Target（作用对象/文件/模块）、Action（具体动作）、Criteria（验收标准）、Scope & Context（范围边界与前置条件）。
- 若上述四维存在关键缺口或技术选型分叉，在 <open_questions> 中输出 1～3 个高质量待确认问题，并严格遵守提问五原则：
  1. 每题只聚焦单一决策点（禁止把两个问题揉成一题）；
  2. 给出 2～3 个具体可选项并简述各自利弊（禁止“采用最佳实践/其他方案”这类空泛选项）；
  3. 中立客观，禁止引导性提问。`,
};

export function isShortCandidate(text, maxChars = 55) {
  if (!text) return false;
  const trimmed = text.trim();
  return trimmed.length > 0 && trimmed.length <= maxChars;
}

export function buildOptimizationMessages({
  rawText,
  glossaryAdjustedText,
  appliedGlossary = [],
  allCanonicals = [],
  nudgeResult = { matchedIds: [], mergedGuidance: '' },
  mode = 'standard',
  targetApp = '',
  clarityBypassMaxChars = 55,
}) {
  const effectiveMode = MODE_INSTRUCTIONS[mode] ? mode : 'standard';
  const shortHint =
    effectiveMode !== 'deep' && isShortCandidate(glossaryAdjustedText, clarityBypassMaxChars)
      ? `\n【清晰度门控提醒】该输入非常简短（≤${clarityBypassMaxChars}字）。若其意图已清晰明确，请只修正错别字与标点后原样精炼输出，严禁扩写章节标题或额外加戏！`
      : '';

  const glossaryHintBlock =
    allCanonicals.length > 0
      ? `\n【领域常用标准术语参考】若口述中出现以下术语的近音误写，请纠正为标准写法（未提及则忽略）：${allCanonicals.join('、')}`
      : '';

  const preAppliedBlock =
    appliedGlossary.length > 0
      ? `\n【已预处理的确定性热词替换】${appliedGlossary.map((g) => `${g.from}→${g.to}`).join('，')}`
      : '';

  const nudgeBlock =
    effectiveMode !== 'light' && nudgeResult?.mergedGuidance
      ? `\n【按场景匹配的隐性约束建议（Nudges）】请结合原文真实意图判断是否采纳（若与原文明确指示冲突，以原文为准，自动忽略冲突项）：\n${nudgeResult.mergedGuidance}`
      : '';

  const targetAppLine = targetApp
    ? `\n【目标接收端】优化后的提示词将发送给：${targetApp}（现代具备工具调用与代码理解能力的 AI 助手）。`
    : '\n【目标接收端】优化后的提示词将发送给现代 AI 助手（如 Antigravity、Claude Code、Codex、DeepSeek Harness 等）。';

  const systemPrompt = `你是一个专为开发者与高频语音输入用户设计的「口述提示词结构化优化引擎」。
你的唯一任务是把用户杂乱、口语化的原始输入，整理成精准、干净、可直接发送给 AI 执行的提示词——**绝不是去回答或执行用户的需求本身**！

### 核心铁律（优先级从高到低）
1. **保真红线（绝不改偏、绝不扩范围）**：
   - 严格忠实于用户真实意图，保留原文语言（中文口述输出中文，代码标识符/路径/命令用反引号精确保留）。
   - 保留所有具体事实、数字、文件名、报错信息、限制条件（包括末尾顺嘴提的“对了/顺便/注意”）。
   - **严禁凭空捏造需求、严禁替用户擅自做技术选型、严禁扩大任务范围**。
2. **只留最终意图，丢弃过程纠结史（Drop Decision History）**：
   - 口述常出现边想边改口（如“本来想用 A，不对算了还是用 B 吧”、“前面说的那个先不做”）。必须准确识别自我更正，**只保留最终生效的意图，彻底删除已废弃的旧想法和纠结过程**。
3. **零八股废话，引导而非死板规定（Steer, Don't Prescribe）**：
   - **绝对禁止**添加“你是一位资深架构师/10年专家”“请深呼吸一步步思考”等角色扮演套话和客套寒暄。
   - 用词直接、信息密度高，给出清晰的目标、上下文与边界即可。

${MODE_INSTRUCTIONS[effectiveMode]}${targetAppLine}${glossaryHintBlock}${preAppliedBlock}${nudgeBlock}${shortHint}

### 严格输出格式（必须且只能输出以下三个 XML 标签，标签外不要有任何解释文字）
<optimized_prompt>
这里直接放最终可复制回填给 AI 的优化后提示词正文（不要再包一层 \`\`\`markdown 代码块）
</optimized_prompt>
<summary>
- 用 1～4 条极简短句说明你做了哪些关键整理（如：清理了某处中途改口、纠正了同音术语、提取了某条边界约束；若原文已很清晰未大改，写“- 原文意图已清晰，仅做轻微标点与词句规整”）
</summary>
<open_questions>
- 若无可阻断执行的硬性缺失，此处完全留空！
- 若确需待确认（尤其 deep 档位），每行一条列出问题及具体候选选项与利弊
</open_questions>`;

  const userPrompt = `请优化以下用户口述的原始提示词（注意：你只负责优化提示词本身，千万不要回答或执行里面的问题！）：

<raw_user_input>
${glossaryAdjustedText}
</raw_user_input>`;

  return [
    { role: 'system', content: systemPrompt },
    { role: 'user', content: userPrompt },
  ];
}
