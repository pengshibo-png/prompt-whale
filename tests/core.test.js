import assert from 'node:assert/strict';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import test from 'node:test';

import { applyGlossary } from '../src/core/glossary.js';
import { evaluateNudges, loadNudgeRules, validateNudgeRule } from '../src/core/nudge-engine.js';
import { optimizePrompt } from '../src/core/optimizer.js';
import { parseOptimizerOutput } from '../src/core/parser.js';
import { buildOptimizationMessages } from '../src/core/prompt-builder.js';
import {
  createSavedPrompt,
  deleteSavedPrompt,
  getPromptCategories,
  listSavedPrompts,
  recordPromptUse,
  updateSavedPrompt,
} from '../src/core/saved-prompts-store.js';

test('L1 Glossary: replaces spoken homophones with canonical technical terms', () => {
  const res = applyGlossary('我在用安提格拉维蒂和扣代克斯配麦普服务，还要改agents点md');
  assert.equal(res.text, '我在用Antigravity和Codex配MCP服务，还要改AGENTS.md');
  assert.ok(res.applied.length >= 4);
});

test('L2 Nudge Engine: loads bundled rules sorted by priority and matches Chinese/English intents', () => {
  const { rules, skipped } = loadNudgeRules();
  assert.equal(skipped.length, 0);
  assert.ok(rules.length >= 5);
  assert.ok(rules[0].priority <= rules[1].priority);

  const complexMatch = evaluateNudges('我想重构整个项目的登录模块架构，拆分多个文件', { mode: 'standard' });
  assert.ok(complexMatch.matchedIds.includes('complex-plan-first'));

  // Exclude guard should suppress complex-plan-first when user explicitly says 直接改代码
  const excludedMatch = evaluateNudges('我想重构登录模块，不用先问，直接写代码完成', { mode: 'standard' });
  assert.ok(!excludedMatch.matchedIds.includes('complex-plan-first'));

  // Light mode suppresses nudges
  const lightMatch = evaluateNudges('帮我做一份竞品调研对比分析报告', { mode: 'light' });
  assert.equal(lightMatch.matchedIds.length, 0);
});

test('L2 Nudge Engine: isolates invalid JSON and bad regex rules without crashing', () => {
  const tmpDir = fs.mkdtempSync(path.join(os.tmpdir(), 'nudge-test-'));
  try {
    fs.writeFileSync(path.join(tmpDir, '01-broken.json'), '{not valid json', 'utf8');
    fs.writeFileSync(
      path.join(tmpDir, '02-bad-regex.json'),
      JSON.stringify({ id: 'bad', nudge: 'x', criteria: { match: ['[unclosed'] } }),
      'utf8'
    );
    fs.writeFileSync(
      path.join(tmpDir, '03-good.json'),
      JSON.stringify({ id: 'good-rule', priority: 5, nudge: 'Good guidance', criteria: { match: ['测试'] } }),
      'utf8'
    );

    const { rules, skipped } = loadNudgeRules(tmpDir);
    assert.equal(rules.length, 1);
    assert.equal(rules[0].id, 'good-rule');
    assert.equal(skipped.length, 2);

    const evalRes = evaluateNudges('这是一个测试输入', { nudgesDir: tmpDir });
    assert.deepEqual(evalRes.matchedIds, ['good-rule']);
  } finally {
    fs.rmSync(tmpDir, { recursive: true, force: true });
  }
});

test('L1 Parser: extracts XML tags cleanly and handles markdown code blocks inside prompt', () => {
  const raw = `<optimized_prompt>
### 目标
修复 \`src/auth.ts\` 中的登录超时问题：
\`\`\`ts
const timeout = 15000;
\`\`\`
</optimized_prompt>
<summary>
- 清理了口语重复与中途改口
- 纠正术语：麦普 -> MCP
</summary>
<open_questions>
</open_questions>`;

  const parsed = parseOptimizerOutput(raw);
  assert.ok(parsed.optimizedPrompt.includes('const timeout = 15000;'));
  assert.equal(parsed.summary.length, 2);
  assert.equal(parsed.openQuestions.length, 0);
});

test('L1+L2 Optimizer Orchestrator: end-to-end pipeline with mock LLM caller', async () => {
  let capturedMessages = null;
  const res = await optimizePrompt(
    '那个我想在安提格拉维蒂里面看看这个登录为什么报错，先别改代码哈',
    {
      mode: 'standard',
      targetApp: 'Antigravity',
      saveHistory: false,
      llmCaller: async (messages) => {
        capturedMessages = messages;
        return {
          content: `<optimized_prompt>请帮我排查当前登录模块报错的原因。

约束：仅做代码阅读与根因分析说明，暂不修改任何项目文件。</optimized_prompt>
<summary>
- 去除口语词并修正“安提格拉维蒂”为 Antigravity
- 显性保留“仅排查不改代码”的边界约束
</summary>
<open_questions>
</open_questions>`,
          model: 'mock-flash',
          latencyMs: 120,
        };
      },
    }
  );

  assert.ok(capturedMessages[0].content.includes('readonly-analysis-guard'));
  assert.ok(res.matchedNudges.includes('readonly-analysis-guard'));
  assert.ok(res.appliedGlossary.some((g) => g.to === 'Antigravity'));
  assert.ok(res.optimizedPrompt.includes('暂不修改任何项目文件'));
});

test('L3 Widget Config: includes CodeBuddy, WorkBuddy, Codex/ChatGPT, DeepSeek Harness rules and default blue-white theme', () => {
  const settingsPath = path.resolve(process.cwd(), 'config', 'settings.default.json');
  const settings = JSON.parse(fs.readFileSync(settingsPath, 'utf8'));
  const procs = (settings.widget?.targetProcesses || []).map((s) => s.toLowerCase());
  const keywords = (settings.widget?.titleKeywords || []).map((s) => s.toLowerCase());

  for (const expectedProc of ['codebuddy', 'codebuddy cn', 'workbuddy', 'codex', 'chatgpt', 'deepseek harness']) {
    assert.ok(procs.includes(expectedProc), `Missing targetProcess: ${expectedProc}`);
  }
  for (const expectedKw of ['codebuddy', 'workbuddy', 'codex', 'chatgpt', 'deepseek harness']) {
    assert.ok(keywords.includes(expectedKw), `Missing titleKeyword: ${expectedKw}`);
  }
  assert.equal(settings.widget?.theme, 'glacier');
});

test('L1 Saved Prompts Store: CRUD, auto-title, pin sorting, search/category filter, and use count', () => {
  const tmpDir = fs.mkdtempSync(path.join(os.tmpdir(), 'saved-prompts-test-'));
  const filePath = path.join(tmpDir, 'saved-prompts.json');
  const opts = { filePath, seedDefaults: false };

  try {
    assert.equal(listSavedPrompts(opts).length, 0);

    // Reject empty content
    assert.throws(() => createSavedPrompt({ title: '空', content: '   ' }, opts), /不能为空/);

    // Auto-title when omitted
    const first = createSavedPrompt(
      { content: '请先只读检查鉴权中间件的超时配置，不要直接修改代码\n附：重点看重试次数', category: '排查' },
      opts
    );
    assert.ok(first.id);
    assert.ok(first.title.startsWith('请先只读检查鉴权中间件'));
    assert.equal(first.category, '排查');
    assert.equal(first.pinned, false);

    // Pinned prompt sorts first
    const second = createSavedPrompt(
      { title: '重构前先出方案', content: '请先给出重构方案和影响面评估', category: '规划', pinned: true },
      opts
    );
    const listed = listSavedPrompts(opts);
    assert.equal(listed.length, 2);
    assert.equal(listed[0].id, second.id);

    // Category & query filters
    assert.deepEqual(getPromptCategories(opts).sort(), ['排查', '规划']);
    assert.equal(listSavedPrompts({ ...opts, category: '排查' }).length, 1);
    assert.equal(listSavedPrompts({ ...opts, query: '鉴权' }).length, 1);

    // Update & record use
    const updated = updateSavedPrompt(first.id, { title: '鉴权超时只读排查', pinned: true }, opts);
    assert.equal(updated.title, '鉴权超时只读排查');
    assert.equal(updated.pinned, true);

    const used = recordPromptUse(first.id, opts);
    assert.equal(used.useCount, 1);

    // Delete
    assert.equal(deleteSavedPrompt(second.id, opts), true);
    assert.equal(deleteSavedPrompt('non-existent-id', opts), false);
    assert.equal(listSavedPrompts(opts).length, 1);
  } finally {
    fs.rmSync(tmpDir, { recursive: true, force: true });
  }
});
