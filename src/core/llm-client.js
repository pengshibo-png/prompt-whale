import { loadSettings, resolveApiKey } from './config-store.js';

function buildCompletionsUrl(baseUrl) {
  const trimmed = String(baseUrl || '').replace(/\/+$/, '');
  if (trimmed.endsWith('/chat/completions')) return trimmed;
  return `${trimmed}/chat/completions`;
}

function buildProviderCandidates(llmCfg, explicitModel, explicitApiKey) {
  const candidates = [];
  const primaryKey = explicitApiKey || resolveApiKey(llmCfg);
  if (primaryKey) {
    candidates.push({
      provider: llmCfg.provider || 'primary',
      baseUrl: llmCfg.baseUrl,
      apiKey: primaryKey,
      model: explicitModel || llmCfg.defaultModel || 'deepseek-v4.1-flash',
      extraBody: llmCfg.extraBody || {},
    });
  }

  for (const fb of llmCfg.fallbackProviders || []) {
    const fbKey = resolveApiKey(fb);
    if (!fbKey) continue;
    candidates.push({
      provider: fb.provider || 'fallback',
      baseUrl: fb.baseUrl,
      apiKey: fbKey,
      model: fb.defaultModel || 'deepseek-v4-flash',
      extraBody: fb.extraBody || {},
    });
  }
  return candidates;
}

export async function callChatCompletion(messages, options = {}) {
  const settings = loadSettings();
  const llmCfg = { ...settings.llm, ...(options.llm || {}) };
  const candidates = buildProviderCandidates(llmCfg, options.model, options.apiKey);

  if (candidates.length === 0) {
    throw new Error(
      `未找到可用的 API Key。请确认环境变量 ${llmCfg.apiKeyEnv || 'ALIYUN_TOKEN_PLAN_API_KEY'} 已配置，或在配置面板填写自定义 API Key。`
    );
  }

  const timeoutMs = options.timeoutMs || llmCfg.timeoutMs || 45000;
  const temperature = options.temperature ?? llmCfg.temperature ?? 0.2;
  const maxAttempts = options.retries ?? 2;

  let lastError;

  for (const cand of candidates) {
    const url = buildCompletionsUrl(cand.baseUrl);
    const body = {
      model: cand.model,
      messages,
      temperature,
      stream: false,
      ...(cand.extraBody || {}),
      ...(options.extraBody || {}),
    };

    for (let attempt = 1; attempt <= maxAttempts; attempt++) {
      const startedAt = Date.now();
      try {
        const res = await fetch(url, {
          method: 'POST',
          headers: {
            authorization: `Bearer ${cand.apiKey}`,
            'content-type': 'application/json',
          },
          body: JSON.stringify(body),
          signal: AbortSignal.timeout(timeoutMs),
        });

        const text = await res.text();
        if (!res.ok) {
          const isTransient = res.status >= 500 || res.status === 429;
          const err = new Error(`[${cand.provider}/${cand.model}] HTTP ${res.status}: ${text.slice(0, 320)}`);
          if (isTransient && attempt < maxAttempts) {
            lastError = err;
            await new Promise((r) => setTimeout(r, 500 * attempt));
            continue;
          }
          // Non-transient error (e.g., 401 subscription_expired / 404 model_not_found): try next fallback provider!
          lastError = err;
          break;
        }

        const json = JSON.parse(text);
        const choice = json?.choices?.[0]?.message || {};
        return {
          content: choice.content || '',
          reasoningContent: choice.reasoning_content || '',
          model: json.model || cand.model,
          provider: cand.provider,
          usage: json.usage || null,
          latencyMs: Date.now() - startedAt,
        };
      } catch (err) {
        lastError = err;
        if (attempt < maxAttempts && (err.name === 'TypeError' || /fetch|socket|50\d/i.test(err.message))) {
          await new Promise((r) => setTimeout(r, 500 * attempt));
          continue;
        }
        break;
      }
    }
  }

  throw lastError || new Error('所有已配置的 LLM 端点均调用失败');
}

export async function streamChatCompletion(messages, options = {}, onDelta = () => {}) {
  const settings = loadSettings();
  const llmCfg = { ...settings.llm, ...(options.llm || {}) };
  const candidates = buildProviderCandidates(llmCfg, options.model, options.apiKey);

  if (candidates.length === 0) {
    throw new Error(`未找到可用的 API Key（${llmCfg.apiKeyEnv || 'ALIYUN_TOKEN_PLAN_API_KEY'}）`);
  }

  const timeoutMs = options.timeoutMs || llmCfg.timeoutMs || 45000;
  const temperature = options.temperature ?? llmCfg.temperature ?? 0.2;
  let lastError;

  for (const cand of candidates) {
    const url = buildCompletionsUrl(cand.baseUrl);
    const startedAt = Date.now();
    try {
      const res = await fetch(url, {
        method: 'POST',
        headers: {
          authorization: `Bearer ${cand.apiKey}`,
          'content-type': 'application/json',
        },
        body: JSON.stringify({
          model: cand.model,
          messages,
          temperature,
          stream: true,
          ...(cand.extraBody || {}),
          ...(options.extraBody || {}),
        }),
        signal: AbortSignal.timeout(timeoutMs),
      });

      if (!res.ok || !res.body) {
        const errText = await res.text().catch(() => '');
        lastError = new Error(`[${cand.provider}/${cand.model}] Stream HTTP ${res.status}: ${errText.slice(0, 320)}`);
        continue;
      }

      const decoder = new TextDecoder('utf-8');
      let buffer = '';
      let fullContent = '';
      let resolvedModel = cand.model;

      for await (const chunk of res.body) {
        buffer += decoder.decode(chunk, { stream: true });
        const lines = buffer.split(/\r?\n/);
        buffer = lines.pop() || '';

        for (const line of lines) {
          const trimmed = line.trim();
          if (!trimmed.startsWith('data:')) continue;
          const payload = trimmed.slice(5).trim();
          if (!payload || payload === '[DONE]') continue;
          try {
            const parsed = JSON.parse(payload);
            if (parsed.model) resolvedModel = parsed.model;
            const delta = parsed?.choices?.[0]?.delta?.content;
            if (delta) {
              fullContent += delta;
              onDelta(delta, fullContent);
            }
          } catch {
            // Ignore non-JSON keepalive
          }
        }
      }

      return {
        content: fullContent,
        model: resolvedModel,
        provider: cand.provider,
        latencyMs: Date.now() - startedAt,
      };
    } catch (err) {
      lastError = err;
      continue;
    }
  }

  throw lastError || new Error('所有已配置的流式 LLM 端点均调用失败');
}
