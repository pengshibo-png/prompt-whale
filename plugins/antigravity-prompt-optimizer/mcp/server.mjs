#!/usr/bin/env node
import fs from 'node:fs';
import path from 'node:path';
import readline from 'node:readline';
import { fileURLToPath, pathToFileURL } from 'node:url';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const APP_URI = 'ui://prompt-optimizer/app.html';
const UI_HTML_PATH = path.join(__dirname, 'ui', 'app.html');
const CORE_ROOT = process.env.PROMPT_OPTIMIZER_ROOT || path.resolve(__dirname, '..', '..', '..');

function parseDataDir(argv) {
  for (const arg of argv) {
    if (arg.startsWith('--data_dir=')) return arg.slice('--data_dir='.length);
  }
  return path.join(__dirname, '.data');
}

const DATA_DIR = parseDataDir(process.argv.slice(2));
const DRAFT_FILE = path.join(DATA_DIR, 'sidepane-draft.json');
const VALID_THEMES = new Set(['glacier', 'porcelain', 'morandi', 'indigo', 'mint', 'arctic']);

let coreModulesPromise = null;
async function loadCoreModules() {
  if (!coreModulesPromise) {
    coreModulesPromise = (async () => {
      const optimizerUrl = pathToFileURL(path.join(CORE_ROOT, 'src', 'core', 'optimizer.js')).href;
      const configUrl = pathToFileURL(path.join(CORE_ROOT, 'src', 'core', 'config-store.js')).href;
      const historyUrl = pathToFileURL(path.join(CORE_ROOT, 'src', 'core', 'history-store.js')).href;
      const savedPromptsUrl = pathToFileURL(path.join(CORE_ROOT, 'src', 'core', 'saved-prompts-store.js')).href;
      const [optimizer, configStore, historyStore, savedPromptsStore] = await Promise.all([
        import(optimizerUrl),
        import(configUrl),
        import(historyUrl),
        import(savedPromptsUrl),
      ]);
      return { optimizer, configStore, historyStore, savedPromptsStore };
    })();
  }
  return coreModulesPromise;
}

function readSavedDraft() {
  try {
    if (!fs.existsSync(DRAFT_FILE)) return { rawText: '', mode: 'standard', model: '' };
    return JSON.parse(fs.readFileSync(DRAFT_FILE, 'utf8'));
  } catch {
    return { rawText: '', mode: 'standard', model: '' };
  }
}

function writeSavedDraft(patch) {
  try {
    fs.mkdirSync(DATA_DIR, { recursive: true });
    const next = { ...readSavedDraft(), ...patch, updatedAt: new Date().toISOString() };
    fs.writeFileSync(DRAFT_FILE, JSON.stringify(next, null, 2), 'utf8');
    return next;
  } catch {
    return patch;
  }
}

const TOOLS = [
  {
    name: 'open_prompt_optimizer',
    title: '提示词优化台',
    description:
      '打开 Antigravity 右侧辅助栏「提示词优化台」交互面板：支持口述长需求结构化优化、三档切换、实时预览编辑，并一键发送到当前对话或附加为上下文。',
    inputSchema: {
      type: 'object',
      properties: {
        initialText: {
          type: 'string',
          description: '可选：预填入优化台输入框的原始口述草稿。',
        },
        mode: {
          type: 'string',
          enum: ['light', 'standard', 'deep'],
          description: '可选：初始优化档位（light / standard / deep）。',
        },
      },
    },
    _meta: {
      ui: {
        resourceUri: APP_URI,
      },
      'com.google.antigravity/ui': {
        entrypoints: [{ type: 'aux_pane', title: '提示词优化台' }],
      },
    },
  },
  {
    name: 'app_optimize_prompt',
    title: 'Execute prompt optimization (App-only)',
    description: 'Internal app-only tool to optimize raw spoken prompt via local Prompt Optimizer core engine.',
    inputSchema: {
      type: 'object',
      properties: {
        rawText: { type: 'string' },
        mode: { type: 'string', enum: ['light', 'standard', 'deep'] },
        model: { type: 'string' },
      },
      required: ['rawText'],
    },
    _meta: {
      ui: {
        visibility: ['app'],
      },
    },
  },
  {
    name: 'app_save_draft',
    title: 'Save side pane draft (App-only)',
    description: 'Internal app-only tool to persist draft text eagerly.',
    inputSchema: {
      type: 'object',
      properties: {
        rawText: { type: 'string' },
        mode: { type: 'string' },
        model: { type: 'string' },
      },
    },
    _meta: {
      ui: {
        visibility: ['app'],
      },
    },
  },
  {
    name: 'app_get_history',
    title: 'Get recent optimization history (App-only)',
    description: 'Internal app-only tool to load recent saved drafts and optimizations.',
    inputSchema: {
      type: 'object',
      properties: {
        limit: { type: 'number' },
      },
    },
    _meta: {
      ui: {
        visibility: ['app'],
      },
    },
  },
  {
    name: 'app_list_prompts',
    title: 'List saved prompts (App-only)',
    description: 'Internal app-only tool to list custom frequently used prompts.',
    inputSchema: {
      type: 'object',
      properties: {
        query: { type: 'string' },
        category: { type: 'string' },
      },
    },
    _meta: { ui: { visibility: ['app'] } },
  },
  {
    name: 'app_create_prompt',
    title: 'Create saved prompt (App-only)',
    description: 'Internal app-only tool to save a new custom prompt.',
    inputSchema: {
      type: 'object',
      properties: {
        title: { type: 'string' },
        category: { type: 'string' },
        content: { type: 'string' },
        pinned: { type: 'boolean' },
      },
      required: ['content'],
    },
    _meta: { ui: { visibility: ['app'] } },
  },
  {
    name: 'app_update_prompt',
    title: 'Update saved prompt (App-only)',
    description: 'Internal app-only tool to edit an existing custom prompt.',
    inputSchema: {
      type: 'object',
      properties: {
        id: { type: 'string' },
        title: { type: 'string' },
        category: { type: 'string' },
        content: { type: 'string' },
        pinned: { type: 'boolean' },
      },
      required: ['id'],
    },
    _meta: { ui: { visibility: ['app'] } },
  },
  {
    name: 'app_delete_prompt',
    title: 'Delete saved prompt (App-only)',
    description: 'Internal app-only tool to delete a custom prompt.',
    inputSchema: {
      type: 'object',
      properties: {
        id: { type: 'string' },
      },
      required: ['id'],
    },
    _meta: { ui: { visibility: ['app'] } },
  },
  {
    name: 'app_use_prompt',
    title: 'Record saved prompt use (App-only)',
    description: 'Internal app-only tool to increment prompt usage counter.',
    inputSchema: {
      type: 'object',
      properties: {
        id: { type: 'string' },
      },
      required: ['id'],
    },
    _meta: { ui: { visibility: ['app'] } },
  },
  {
    name: 'app_set_theme',
    title: 'Set UI blue-white theme (App-only)',
    description: 'Internal app-only tool to switch and persist one of the 6 blue-white UI themes.',
    inputSchema: {
      type: 'object',
      properties: {
        theme: {
          type: 'string',
          enum: ['glacier', 'porcelain', 'morandi', 'indigo', 'mint', 'arctic'],
        },
      },
      required: ['theme'],
    },
    _meta: { ui: { visibility: ['app'] } },
  },
];

const RESOURCES = [
  {
    uri: APP_URI,
    name: 'Prompt Optimizer Side Pane App',
    description: 'Interactive side-pane UI for voice-dictated prompt optimization.',
    mimeType: 'text/html;profile=mcp-app',
    _meta: {
      ui: {
        prefersBorder: false,
      },
    },
  },
];

async function handleToolCall(name, args = {}) {
  if (name === 'open_prompt_optimizer') {
    const { configStore, historyStore, savedPromptsStore } = await loadCoreModules();
    const settings = configStore.loadSettings();
    const saved = readSavedDraft();
    const initialText = typeof args.initialText === 'string' && args.initialText.trim()
      ? args.initialText
      : saved.rawText || '';
    const mode = args.mode || saved.mode || settings.optimizer?.defaultMode || 'standard';
    const availableModels = settings.llm?.availableModels || [
      { id: 'deepseek-v4.1-flash', label: 'DeepSeek V4.1 Flash（推荐·极速）' },
      { id: 'qwen3.8-flash', label: 'Qwen 3.8 Flash（极速）' },
    ];
    const defaultModel = saved.model || settings.llm?.defaultModel || 'deepseek-v4.1-flash';
    const theme = VALID_THEMES.has(settings.widget?.theme) ? settings.widget.theme : 'glacier';
    const history = historyStore.listHistory(15);
    const savedPrompts = savedPromptsStore.listSavedPrompts();

    return {
      content: [
        {
          type: 'text',
          text: '已在右侧辅助栏打开「提示词优化台」。可在面板中口述/粘贴原始提示词，管理并调用常用提示词，随时切换 6 套蓝白界面风格，预览编辑后一键发送至当前对话。',
        },
      ],
      structuredContent: {
        initialText,
        mode,
        theme,
        defaultModel,
        availableModels,
        hasActiveKey: Boolean(configStore.resolveApiKey(settings.llm)),
        history,
        savedPrompts,
      },
    };
  }

  if (name === 'app_optimize_prompt') {
    const { optimizer } = await loadCoreModules();
    const rawText = String(args.rawText || '').trim();
    if (!rawText) {
      return {
        isError: true,
        content: [{ type: 'text', text: '输入内容为空，请先输入或粘贴原始口述提示词。' }],
      };
    }
    writeSavedDraft({ rawText, mode: args.mode || 'standard', model: args.model || '' });
    const result = await optimizer.optimizePrompt(rawText, {
      mode: args.mode || 'standard',
      model: args.model || undefined,
      targetApp: 'Antigravity',
    });
    return {
      content: [{ type: 'text', text: result.optimizedPrompt }],
      structuredContent: result,
    };
  }

  if (name === 'app_save_draft') {
    const saved = writeSavedDraft({
      rawText: args.rawText ?? '',
      mode: args.mode || 'standard',
      model: args.model || '',
    });
    return {
      content: [{ type: 'text', text: 'ok' }],
      structuredContent: saved,
    };
  }

  if (name === 'app_get_history') {
    const { historyStore } = await loadCoreModules();
    const items = historyStore.listHistory(Number(args.limit || 15));
    return {
      content: [{ type: 'text', text: `Loaded ${items.length} history items` }],
      structuredContent: { items },
    };
  }

  if (name === 'app_list_prompts') {
    const { savedPromptsStore } = await loadCoreModules();
    const items = savedPromptsStore.listSavedPrompts({
      query: args.query || '',
      category: args.category || '',
    });
    const categories = savedPromptsStore.getPromptCategories();
    return {
      content: [{ type: 'text', text: `Loaded ${items.length} saved prompts` }],
      structuredContent: { items, categories },
    };
  }

  if (name === 'app_create_prompt') {
    const { savedPromptsStore } = await loadCoreModules();
    const item = savedPromptsStore.createSavedPrompt({
      title: args.title || '',
      category: args.category || '通用',
      content: args.content || '',
      pinned: Boolean(args.pinned),
    });
    const items = savedPromptsStore.listSavedPrompts();
    return {
      content: [{ type: 'text', text: `Saved prompt: ${item.title}` }],
      structuredContent: { item, items },
    };
  }

  if (name === 'app_update_prompt') {
    const { savedPromptsStore } = await loadCoreModules();
    const item = savedPromptsStore.updateSavedPrompt(String(args.id || ''), {
      title: args.title,
      category: args.category,
      content: args.content,
      pinned: args.pinned,
    });
    const items = savedPromptsStore.listSavedPrompts();
    return {
      content: [{ type: 'text', text: `Updated prompt: ${item.title}` }],
      structuredContent: { item, items },
    };
  }

  if (name === 'app_delete_prompt') {
    const { savedPromptsStore } = await loadCoreModules();
    const deleted = savedPromptsStore.deleteSavedPrompt(String(args.id || ''));
    const items = savedPromptsStore.listSavedPrompts();
    return {
      content: [{ type: 'text', text: deleted ? 'Deleted' : 'Not found' }],
      structuredContent: { deleted, items },
    };
  }

  if (name === 'app_use_prompt') {
    const { savedPromptsStore } = await loadCoreModules();
    const item = savedPromptsStore.recordPromptUse(String(args.id || ''));
    return {
      content: [{ type: 'text', text: item ? 'ok' : 'not_found' }],
      structuredContent: { item },
    };
  }

  if (name === 'app_set_theme') {
    const { configStore } = await loadCoreModules();
    const rawTheme = String(args.theme || '').trim().toLowerCase();
    const theme = VALID_THEMES.has(rawTheme) ? rawTheme : 'glacier';
    configStore.saveSettings({ widget: { theme } });
    return {
      content: [{ type: 'text', text: `Theme set to ${theme}` }],
      structuredContent: { theme },
    };
  }

  return {
    isError: true,
    content: [{ type: 'text', text: `Unknown tool: ${name}` }],
  };
}

function send(msg) {
  process.stdout.write(JSON.stringify(msg) + '\n');
}

async function handleRequest(req) {
  const { id, method, params } = req;
  if (!method) return;

  // Notifications have no id
  if (id === undefined || id === null) {
    return;
  }

  try {
    if (method === 'initialize') {
      send({
        jsonrpc: '2.0',
        id,
        result: {
          protocolVersion: params?.protocolVersion || '2025-03-26',
          capabilities: {
            tools: {},
            resources: {},
          },
          serverInfo: {
            name: 'prompt-optimizer-mcp',
            version: '1.0.0',
          },
        },
      });
      return;
    }

    if (method === 'ping') {
      send({ jsonrpc: '2.0', id, result: {} });
      return;
    }

    if (method === 'tools/list') {
      send({ jsonrpc: '2.0', id, result: { tools: TOOLS } });
      return;
    }

    if (method === 'tools/call') {
      const result = await handleToolCall(params?.name, params?.arguments || {});
      send({ jsonrpc: '2.0', id, result });
      return;
    }

    if (method === 'resources/list') {
      send({ jsonrpc: '2.0', id, result: { resources: RESOURCES } });
      return;
    }

    if (method === 'resources/read') {
      const uri = params?.uri;
      if (uri !== APP_URI) {
        send({
          jsonrpc: '2.0',
          id,
          error: { code: -32602, message: `Unknown resource URI: ${uri}` },
        });
        return;
      }
      const html = fs.readFileSync(UI_HTML_PATH, 'utf8');
      send({
        jsonrpc: '2.0',
        id,
        result: {
          contents: [
            {
              uri: APP_URI,
              mimeType: 'text/html;profile=mcp-app',
              text: html,
              _meta: { ui: { prefersBorder: false } },
            },
          ],
        },
      });
      return;
    }

    send({
      jsonrpc: '2.0',
      id,
      error: { code: -32601, message: `Method not found: ${method}` },
    });
  } catch (err) {
    process.stderr.write(`[prompt-optimizer-mcp] Error in ${method}: ${err?.stack || err}\n`);
    send({
      jsonrpc: '2.0',
      id,
      error: { code: -32603, message: err?.message || 'Internal server error' },
    });
  }
}

const rl = readline.createInterface({ input: process.stdin, crlfDelay: Infinity });
rl.on('line', (line) => {
  const trimmed = line.trim();
  if (!trimmed) return;
  try {
    const req = JSON.parse(trimmed);
    void handleRequest(req);
  } catch (err) {
    process.stderr.write(`[prompt-optimizer-mcp] Malformed JSON: ${err.message}\n`);
  }
});
