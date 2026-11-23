import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
export const PROJECT_ROOT = path.resolve(__dirname, '..', '..');
export const CONFIG_DIR = path.join(PROJECT_ROOT, 'config');
export const DATA_DIR = path.join(PROJECT_ROOT, 'data');
export const DEFAULT_SETTINGS_PATH = path.join(CONFIG_DIR, 'settings.default.json');
export const USER_SETTINGS_PATH = path.join(CONFIG_DIR, 'settings.json');
export const GLOSSARY_PATH = path.join(CONFIG_DIR, 'glossary.json');
export const NUDGES_DIR = path.join(CONFIG_DIR, 'nudges');

function expandHome(filePath) {
  if (!filePath || typeof filePath !== 'string') return '';
  if (filePath.startsWith('~/') || filePath.startsWith('~\\')) {
    return path.join(os.homedir(), filePath.slice(2));
  }
  return filePath;
}

function deepMerge(base, override) {
  if (!override || typeof override !== 'object' || Array.isArray(override)) {
    return override !== undefined ? override : base;
  }
  const out = { ...base };
  for (const [k, v] of Object.entries(override)) {
    if (
      v &&
      typeof v === 'object' &&
      !Array.isArray(v) &&
      base &&
      typeof base[k] === 'object' &&
      !Array.isArray(base[k])
    ) {
      out[k] = deepMerge(base[k], v);
    } else if (v !== undefined) {
      out[k] = v;
    }
  }
  return out;
}

export function loadSettings() {
  const defaults = JSON.parse(fs.readFileSync(DEFAULT_SETTINGS_PATH, 'utf8'));
  if (!fs.existsSync(USER_SETTINGS_PATH)) {
    return defaults;
  }
  try {
    const user = JSON.parse(fs.readFileSync(USER_SETTINGS_PATH, 'utf8'));
    return deepMerge(defaults, user);
  } catch {
    return defaults;
  }
}

export function saveSettings(partialSettings) {
  const current = loadSettings();
  const merged = deepMerge(current, partialSettings);
  fs.mkdirSync(CONFIG_DIR, { recursive: true });
  fs.writeFileSync(USER_SETTINGS_PATH, JSON.stringify(merged, null, 2) + '\n', 'utf8');
  return merged;
}

export function resolveApiKey(llmConfig = loadSettings().llm) {
  if (llmConfig.apiKey && llmConfig.apiKey.trim()) {
    return llmConfig.apiKey.trim();
  }
  if (llmConfig.apiKeyEnv && process.env[llmConfig.apiKeyEnv]?.trim()) {
    return process.env[llmConfig.apiKeyEnv].trim();
  }
  if (llmConfig.apiKeyFallbackFile) {
    const resolved = expandHome(llmConfig.apiKeyFallbackFile);
    if (resolved && fs.existsSync(resolved)) {
      try {
        const content = fs.readFileSync(resolved, 'utf8').trim();
        if (content) return content;
      } catch {
        // Ignore read error
      }
    }
  }
  return '';
}
