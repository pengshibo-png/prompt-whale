import crypto from 'node:crypto';
import fs from 'node:fs';
import path from 'node:path';
import { DATA_DIR, loadSettings } from './config-store.js';

const HISTORY_FILE = path.join(DATA_DIR, 'history.json');

function readHistoryArray() {
  try {
    if (!fs.existsSync(HISTORY_FILE)) return [];
    const data = JSON.parse(fs.readFileSync(HISTORY_FILE, 'utf8'));
    return Array.isArray(data) ? data : [];
  } catch {
    return [];
  }
}

function writeHistoryArray(items) {
  fs.mkdirSync(DATA_DIR, { recursive: true });
  fs.writeFileSync(HISTORY_FILE, JSON.stringify(items, null, 2) + '\n', 'utf8');
}

/**
 * Immediately saves a raw draft entry BEFORE calling external LLM so long spoken inputs are never lost.
 */
export function saveDraftEntry({ rawText, mode = 'standard', targetApp = '', model = '' }) {
  const settings = loadSettings();
  if (settings.optimizer?.saveHistory === false) return null;

  const maxItems = settings.optimizer?.maxHistoryItems || 100;
  const items = readHistoryArray();
  const entry = {
    id: crypto.randomUUID(),
    createdAt: new Date().toISOString(),
    status: 'draft',
    mode,
    targetApp,
    model,
    rawText,
    optimizedPrompt: '',
    summary: [],
    openQuestions: [],
    matchedNudges: [],
    appliedGlossary: [],
    latencyMs: 0,
  };

  items.unshift(entry);
  writeHistoryArray(items.slice(0, maxItems));
  return entry.id;
}

export function completeHistoryEntry(id, patch) {
  if (!id) return;
  const settings = loadSettings();
  if (settings.optimizer?.saveHistory === false) return;

  const items = readHistoryArray();
  const idx = items.findIndex((item) => item.id === id);
  if (idx === -1) return;
  items[idx] = {
    ...items[idx],
    ...patch,
    updatedAt: new Date().toISOString(),
  };
  writeHistoryArray(items);
}

export function listHistory(limit = 50) {
  return readHistoryArray().slice(0, limit);
}

export function clearHistory() {
  writeHistoryArray([]);
}
