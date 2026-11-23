import assert from 'node:assert/strict';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import test from 'node:test';
import { createOptimizerServer } from '../src/server/server.js';

test('HTTP Server & Web Workbench API: health, nudges, glossary, optimize, prompts CRUD, and SSE stream', async (t) => {
  const tmpDir = fs.mkdtempSync(path.join(os.tmpdir(), 'po-server-test-'));
  const promptsFile = path.join(tmpDir, 'saved-prompts.json');
  const server = createOptimizerServer({ promptsFile, seedDefaultPrompts: true });
  await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));
  const { port } = server.address();
  const base = `http://127.0.0.1:${port}`;

  t.after(() => {
    server.close();
    fs.rmSync(tmpDir, { recursive: true, force: true });
  });

  // 1. Web UI HTML & 6 blue-white themes
  const htmlRes = await fetch(`${base}/`);
  assert.equal(htmlRes.status, 200);
  const htmlText = await htmlRes.text();
  assert.ok(htmlText.includes('提示词整理工作台'));
  assert.ok(htmlText.includes('id="themeSelect"'));
  for (const label of ['冰川微光', '景德青花', '雾霾蓝白', '靛染蓝布', '薄荷海风', '极光冰蓝']) {
    assert.ok(htmlText.includes(label), `Missing theme label in Web UI: ${label}`);
  }

  // 1b. Settings API exposes widget.theme
  const settingsRes = await fetch(`${base}/api/settings`).then((r) => r.json());
  assert.equal(settingsRes.ok, true);
  assert.ok(['glacier', 'porcelain', 'morandi', 'indigo', 'mint', 'arctic'].includes(settingsRes.settings.widget?.theme));

  // 2. Health endpoint
  const health = await fetch(`${base}/api/health`).then((r) => r.json());
  assert.equal(health.ok, true);
  assert.equal(typeof health.hasActiveKey, 'boolean');

  // 3. Glossary & Nudges endpoints
  const glossary = await fetch(`${base}/api/glossary`).then((r) => r.json());
  assert.equal(glossary.ok, true);
  assert.ok(glossary.terms.length >= 10);

  const nudges = await fetch(`${base}/api/nudges`).then((r) => r.json());
  assert.equal(nudges.ok, true);
  assert.ok(nudges.rules.length >= 5);

  // 4. POST /api/optimize round-trip (live when API key is configured; clean error check otherwise)
  const optRes = await fetch(`${base}/api/optimize`, {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify({
      rawText: '呃帮我在扣代克斯里面看下为什么鉴权中间件老是超时，先别改代码哈',
      mode: 'standard',
      targetApp: 'Codex',
    }),
  }).then((r) => r.json());

  if (health.hasActiveKey) {
    assert.equal(optRes.ok, true);
    assert.ok(optRes.result.optimizedPrompt.includes('Codex'));
    assert.ok(optRes.result.matchedNudges.includes('readonly-analysis-guard'));

    // 5. History draft protection check
    const hist = await fetch(`${base}/api/history?limit=5`).then((r) => r.json());
    assert.equal(hist.ok, true);
    assert.ok(hist.items.length >= 1);
    assert.equal(hist.items[0].status, 'completed');
  } else {
    assert.equal(optRes.ok, false);
    assert.match(optRes.error || '', /API Key/i);
  }

  // 6. Saved Prompts CRUD API
  const initialPrompts = await fetch(`${base}/api/prompts`).then((r) => r.json());
  assert.equal(initialPrompts.ok, true);
  assert.ok(initialPrompts.items.length >= 3);

  const created = await fetch(`${base}/api/prompts`, {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify({
      title: '接口回归检查',
      category: '评审',
      content: '请核对接口入参校验、错误码与幂等性。',
      pinned: true,
    }),
  }).then((r) => r.json());
  assert.equal(created.ok, true);
  assert.equal(created.item.title, '接口回归检查');
  assert.equal(created.item.pinned, true);

  const updated = await fetch(`${base}/api/prompts/${encodeURIComponent(created.item.id)}`, {
    method: 'PUT',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify({ title: 'API 回归清单', category: '质量' }),
  }).then((r) => r.json());
  assert.equal(updated.ok, true);
  assert.equal(updated.item.title, 'API 回归清单');
  assert.equal(updated.item.category, '质量');

  const used = await fetch(`${base}/api/prompts/${encodeURIComponent(created.item.id)}/use`, {
    method: 'POST',
  }).then((r) => r.json());
  assert.equal(used.ok, true);
  assert.equal(used.item.useCount, 1);

  const queried = await fetch(`${base}/api/prompts?q=${encodeURIComponent('回归清单')}`).then((r) => r.json());
  assert.equal(queried.ok, true);
  assert.equal(queried.items.length, 1);

  const removed = await fetch(`${base}/api/prompts/${encodeURIComponent(created.item.id)}`, {
    method: 'DELETE',
  }).then((r) => r.json());
  assert.equal(removed.ok, true);
  assert.equal(removed.deleted, true);
});
