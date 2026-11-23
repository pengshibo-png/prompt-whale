import fs from 'node:fs';
import http from 'node:http';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

import { loadSettings, resolveApiKey, saveSettings } from '../core/config-store.js';
import { loadGlossary, saveGlossary } from '../core/glossary.js';
import { clearHistory, listHistory } from '../core/history-store.js';
import { loadNudgeRules } from '../core/nudge-engine.js';
import { optimizePrompt, optimizePromptStream } from '../core/optimizer.js';
import {
  createSavedPrompt,
  deleteSavedPrompt,
  getPromptCategories,
  listSavedPrompts,
  recordPromptUse,
  SAVED_PROMPTS_FILE,
  updateSavedPrompt,
} from '../core/saved-prompts-store.js';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const UI_HTML_PATH = path.join(__dirname, 'preview-ui.html');

function sendJson(res, statusCode, payload) {
  const body = JSON.stringify(payload);
  res.writeHead(statusCode, {
    'content-type': 'application/json; charset=utf-8',
    'cache-control': 'no-store',
  });
  res.end(body);
}

function readJsonBody(req, maxBytes = 512 * 1024) {
  return new Promise((resolve, reject) => {
    const chunks = [];
    let total = 0;
    req.on('data', (chunk) => {
      total += chunk.length;
      if (total > maxBytes) {
        reject(new Error('请求体过大'));
        req.destroy();
        return;
      }
      chunks.push(chunk);
    });
    req.on('end', () => {
      const raw = Buffer.concat(chunks).toString('utf8').trim();
      if (!raw) return resolve({});
      try {
        resolve(JSON.parse(raw));
      } catch (err) {
        reject(new Error(`无效的 JSON 请求体: ${err.message}`));
      }
    });
    req.on('error', reject);
  });
}

function sanitizeSettingsForClient(settings) {
  const cloned = structuredClone(settings);
  const hasResolvedKey = Boolean(resolveApiKey(cloned.llm));
  if (cloned.llm?.apiKey) {
    cloned.llm.apiKey = '***configured***';
  }
  if (Array.isArray(cloned.llm?.fallbackProviders)) {
    for (const fb of cloned.llm.fallbackProviders) {
      if (fb?.apiKey) fb.apiKey = '***configured***';
    }
  }
  cloned.llm.hasActiveKey = hasResolvedKey;
  return cloned;
}

export function createOptimizerServer(options = {}) {
  const promptStoreOpts = options.promptsFile
    ? { filePath: options.promptsFile, seedDefaults: Boolean(options.seedDefaultPrompts) }
    : { filePath: SAVED_PROMPTS_FILE, seedDefaults: true };

  return http.createServer(async (req, res) => {
    const url = new URL(req.url || '/', 'http://127.0.0.1');
    const pathname = url.pathname;

    try {
      if (req.method === 'GET' && (pathname === '/' || pathname === '/index.html')) {
        const html = fs.readFileSync(UI_HTML_PATH, 'utf8');
        res.writeHead(200, { 'content-type': 'text/html; charset=utf-8' });
        res.end(html);
        return;
      }

      if (req.method === 'GET' && pathname === '/api/health') {
        const settings = loadSettings();
        sendJson(res, 200, {
          ok: true,
          pid: process.pid,
          version: '1.0.0',
          defaultModel: settings.llm?.defaultModel,
          defaultMode: settings.optimizer?.defaultMode,
          hasActiveKey: Boolean(resolveApiKey(settings.llm)),
        });
        return;
      }

      if (req.method === 'POST' && pathname === '/api/optimize') {
        const body = await readJsonBody(req);
        const result = await optimizePrompt(body.rawText, {
          mode: body.mode,
          model: body.model,
          targetApp: body.targetApp,
        });
        sendJson(res, 200, { ok: true, result });
        return;
      }

      if (req.method === 'POST' && pathname === '/api/optimize/stream') {
        const body = await readJsonBody(req);
        res.writeHead(200, {
          'content-type': 'text/event-stream; charset=utf-8',
          'cache-control': 'no-cache, no-transform',
          connection: 'keep-alive',
        });

        const sendEvent = (event, data) => {
          res.write(`event: ${event}\ndata: ${JSON.stringify(data)}\n\n`);
        };

        try {
          const result = await optimizePromptStream(
            body.rawText,
            {
              mode: body.mode,
              model: body.model,
              targetApp: body.targetApp,
            },
            (progress) => sendEvent('progress', progress)
          );
          sendEvent('done', { ok: true, result });
        } catch (err) {
          sendEvent('error', { ok: false, error: err.message });
        } finally {
          res.end();
        }
        return;
      }

      if (req.method === 'GET' && pathname === '/api/history') {
        const limit = Number(url.searchParams.get('limit') || 50);
        sendJson(res, 200, { ok: true, items: listHistory(limit) });
        return;
      }

      if (req.method === 'DELETE' && pathname === '/api/history') {
        clearHistory();
        sendJson(res, 200, { ok: true });
        return;
      }

      if (req.method === 'GET' && pathname === '/api/settings') {
        sendJson(res, 200, { ok: true, settings: sanitizeSettingsForClient(loadSettings()) });
        return;
      }

      if (req.method === 'PUT' && pathname === '/api/settings') {
        const patch = await readJsonBody(req);
        if (patch?.llm?.apiKey === '***configured***') {
          delete patch.llm.apiKey;
        }
        const updated = saveSettings(patch);
        sendJson(res, 200, { ok: true, settings: sanitizeSettingsForClient(updated) });
        return;
      }

      if (req.method === 'GET' && pathname === '/api/glossary') {
        sendJson(res, 200, { ok: true, terms: loadGlossary() });
        return;
      }

      if (req.method === 'PUT' && pathname === '/api/glossary') {
        const body = await readJsonBody(req);
        if (!Array.isArray(body.terms)) {
          sendJson(res, 400, { ok: false, error: 'terms 必须是数组' });
          return;
        }
        saveGlossary(body.terms);
        sendJson(res, 200, { ok: true, terms: loadGlossary() });
        return;
      }

      if (req.method === 'GET' && pathname === '/api/nudges') {
        const { rules, skipped } = loadNudgeRules();
        sendJson(res, 200, {
          ok: true,
          rules: rules.map(({ _compiledMatch, _compiledExclude, ...rest }) => rest),
          skipped,
        });
        return;
      }

      if (req.method === 'GET' && pathname === '/api/prompts') {
        const query = url.searchParams.get('q') || '';
        const category = url.searchParams.get('category') || '';
        sendJson(res, 200, {
          ok: true,
          items: listSavedPrompts({ query, category, ...promptStoreOpts }),
          categories: getPromptCategories(promptStoreOpts),
        });
        return;
      }

      if (req.method === 'POST' && pathname === '/api/prompts') {
        const body = await readJsonBody(req);
        const item = createSavedPrompt(body, promptStoreOpts);
        sendJson(res, 201, { ok: true, item });
        return;
      }

      const promptUseMatch = pathname.match(/^\/api\/prompts\/([^/]+)\/use$/);
      if (req.method === 'POST' && promptUseMatch) {
        const id = decodeURIComponent(promptUseMatch[1]);
        const item = recordPromptUse(id, promptStoreOpts);
        if (!item) {
          sendJson(res, 404, { ok: false, error: '未找到指定的常用提示词' });
          return;
        }
        sendJson(res, 200, { ok: true, item });
        return;
      }

      const promptIdMatch = pathname.match(/^\/api\/prompts\/([^/]+)$/);
      if (promptIdMatch) {
        const id = decodeURIComponent(promptIdMatch[1]);
        if (req.method === 'PUT') {
          const body = await readJsonBody(req);
          const item = updateSavedPrompt(id, body, promptStoreOpts);
          sendJson(res, 200, { ok: true, item });
          return;
        }
        if (req.method === 'DELETE') {
          const deleted = deleteSavedPrompt(id, promptStoreOpts);
          if (!deleted) {
            sendJson(res, 404, { ok: false, error: '未找到指定的常用提示词' });
            return;
          }
          sendJson(res, 200, { ok: true, deleted: true });
          return;
        }
      }

      sendJson(res, 404, { ok: false, error: `Not found: ${pathname}` });
    } catch (err) {
      sendJson(res, err.statusCode || 500, { ok: false, error: err.message || 'Internal error' });
    }
  });
}

const isMain = process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url);
if (isMain) {
  const settings = loadSettings();
  const host = settings.server?.host || '127.0.0.1';
  const port = Number(process.env.PROMPT_OPT_PORT || settings.server?.port || 17890);

  const server = createOptimizerServer();
  server.on('error', (err) => {
    if (err.code === 'EADDRINUSE') {
      console.log(`[prompt-optimizer] 服务已在 http://${host}:${port} 运行中`);
      process.exit(0);
    }
    console.error('[prompt-optimizer] 启动失败:', err);
    process.exit(1);
  });

  server.listen(port, host, () => {
    console.log(`[prompt-optimizer] 核心引擎已启动: http://${host}:${port}`);
  });
}
