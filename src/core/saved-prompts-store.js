import crypto from 'node:crypto';
import fs from 'node:fs';
import path from 'node:path';
import { DATA_DIR } from './config-store.js';

export const SAVED_PROMPTS_FILE = path.join(DATA_DIR, 'saved-prompts.json');

const STARTER_PROMPTS = [
  {
    title: '只读排查根因',
    category: '排查',
    pinned: true,
    content: '请先只读排查以下问题的根因并给出定位证据与分析结论，在我确认前不要修改任何文件：\n\n',
  },
  {
    title: '复杂改动先出方案',
    category: '规划',
    pinned: true,
    content: '请先调研相关代码，梳理完整修改方案、涉及文件、边界风险与验证计划，待我确认后再开始改代码：\n\n',
  },
  {
    title: '代码审查与边界检查',
    category: '评审',
    pinned: false,
    content: '请审查当前改动，重点检查边界条件、错误处理、状态一致性与潜在回归风险，先输出问题清单，暂不直接修改代码。',
  },
];

function deriveTitle(content) {
  const firstLine = String(content || '')
    .split(/\r?\n/)
    .map((l) => l.trim())
    .find(Boolean) || '未命名提示词';
  return firstLine.length > 24 ? firstLine.slice(0, 24) + '…' : firstLine;
}

function normalizeCategory(category) {
  const clean = String(category || '').trim();
  return clean || '通用';
}

function writeRawItems(items, filePath = SAVED_PROMPTS_FILE) {
  fs.mkdirSync(path.dirname(filePath), { recursive: true });
  fs.writeFileSync(filePath, JSON.stringify(items, null, 2) + '\n', 'utf8');
}

function readRawItems(filePath = SAVED_PROMPTS_FILE, { seedDefaults = filePath === SAVED_PROMPTS_FILE } = {}) {
  try {
    if (!fs.existsSync(filePath)) {
      if (!seedDefaults) return [];
      const now = new Date().toISOString();
      const seeded = STARTER_PROMPTS.map((tpl) => ({
        id: crypto.randomUUID(),
        title: tpl.title,
        category: tpl.category,
        content: tpl.content,
        pinned: Boolean(tpl.pinned),
        useCount: 0,
        createdAt: now,
        updatedAt: now,
      }));
      writeRawItems(seeded, filePath);
      return seeded;
    }
    const parsed = JSON.parse(fs.readFileSync(filePath, 'utf8'));
    return Array.isArray(parsed) ? parsed : [];
  } catch {
    return [];
  }
}

function sortPrompts(items) {
  return [...items].sort((a, b) => {
    const pinDiff = Number(Boolean(b.pinned)) - Number(Boolean(a.pinned));
    if (pinDiff !== 0) return pinDiff;
    const tA = Date.parse(a.updatedAt || a.createdAt || 0) || 0;
    const tB = Date.parse(b.updatedAt || b.createdAt || 0) || 0;
    if (tB !== tA) return tB - tA;
    return (b.useCount || 0) - (a.useCount || 0);
  });
}

export function listSavedPrompts({
  query = '',
  category = '',
  filePath = SAVED_PROMPTS_FILE,
  seedDefaults = filePath === SAVED_PROMPTS_FILE,
} = {}) {
  const all = sortPrompts(readRawItems(filePath, { seedDefaults }));
  const q = String(query || '').trim().toLowerCase();
  const cat = String(category || '').trim().toLowerCase();

  return all.filter((item) => {
    if (cat && cat !== 'all' && cat !== '全部') {
      if (normalizeCategory(item.category).toLowerCase() !== cat) return false;
    }
    if (q) {
      const hay = `${item.title || ''}\n${item.category || ''}\n${item.content || ''}`.toLowerCase();
      if (!hay.includes(q)) return false;
    }
    return true;
  });
}

export function getPromptCategories({
  filePath = SAVED_PROMPTS_FILE,
  seedDefaults = filePath === SAVED_PROMPTS_FILE,
} = {}) {
  const items = readRawItems(filePath, { seedDefaults });
  const set = new Set();
  for (const item of items) {
    set.add(normalizeCategory(item.category));
  }
  return Array.from(set);
}

export function createSavedPrompt(
  { title = '', content = '', category = '通用', pinned = false } = {},
  { filePath = SAVED_PROMPTS_FILE, seedDefaults = filePath === SAVED_PROMPTS_FILE } = {}
) {
  const cleanContent = String(content || '').trim();
  if (!cleanContent) {
    const err = new Error('提示词内容不能为空');
    err.statusCode = 400;
    throw err;
  }

  const cleanTitle = String(title || '').trim() || deriveTitle(cleanContent);
  const cleanCategory = normalizeCategory(category);
  const now = new Date().toISOString();

  const items = readRawItems(filePath, { seedDefaults });
  const item = {
    id: crypto.randomUUID(),
    title: cleanTitle,
    category: cleanCategory,
    content: cleanContent,
    pinned: Boolean(pinned),
    useCount: 0,
    createdAt: now,
    updatedAt: now,
  };

  items.unshift(item);
  writeRawItems(items, filePath);
  return item;
}

export function updateSavedPrompt(
  id,
  patch = {},
  { filePath = SAVED_PROMPTS_FILE, seedDefaults = filePath === SAVED_PROMPTS_FILE } = {}
) {
  const items = readRawItems(filePath, { seedDefaults });
  const idx = items.findIndex((it) => it.id === id);
  if (idx === -1) {
    const err = new Error('未找到指定的常用提示词');
    err.statusCode = 404;
    throw err;
  }

  const current = items[idx];
  const nextContent = patch.content !== undefined ? String(patch.content).trim() : current.content;
  if (!nextContent) {
    const err = new Error('提示词内容不能为空');
    err.statusCode = 400;
    throw err;
  }

  const nextTitle =
    patch.title !== undefined
      ? String(patch.title).trim() || deriveTitle(nextContent)
      : current.title;

  const nextCategory =
    patch.category !== undefined
      ? normalizeCategory(patch.category)
      : normalizeCategory(current.category);

  const nextPinned = patch.pinned !== undefined ? Boolean(patch.pinned) : Boolean(current.pinned);

  const updated = {
    ...current,
    title: nextTitle,
    category: nextCategory,
    content: nextContent,
    pinned: nextPinned,
    updatedAt: new Date().toISOString(),
  };

  items[idx] = updated;
  writeRawItems(items, filePath);
  return updated;
}

export function deleteSavedPrompt(
  id,
  { filePath = SAVED_PROMPTS_FILE, seedDefaults = filePath === SAVED_PROMPTS_FILE } = {}
) {
  const items = readRawItems(filePath, { seedDefaults });
  const next = items.filter((it) => it.id !== id);
  if (next.length === items.length) {
    return false;
  }
  writeRawItems(next, filePath);
  return true;
}

export function recordPromptUse(
  id,
  { filePath = SAVED_PROMPTS_FILE, seedDefaults = filePath === SAVED_PROMPTS_FILE } = {}
) {
  const items = readRawItems(filePath, { seedDefaults });
  const idx = items.findIndex((it) => it.id === id);
  if (idx === -1) return null;

  const updated = {
    ...items[idx],
    useCount: (items[idx].useCount || 0) + 1,
    lastUsedAt: new Date().toISOString(),
  };
  items[idx] = updated;
  writeRawItems(items, filePath);
  return updated;
}
