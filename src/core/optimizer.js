import { loadSettings } from './config-store.js';
import { applyGlossary, loadGlossary } from './glossary.js';
import { completeHistoryEntry, saveDraftEntry } from './history-store.js';
import { callChatCompletion, streamChatCompletion } from './llm-client.js';
import { evaluateNudges } from './nudge-engine.js';
import { parseOptimizerOutput } from './parser.js';
import { buildOptimizationMessages } from './prompt-builder.js';

export async function optimizePrompt(rawInput, options = {}) {
  const rawText = String(rawInput || '').trim();
  if (!rawText) {
    throw new Error('输入内容为空，请先输入或口述需要优化的提示词。');
  }

  const settings = loadSettings();
  const mode = options.mode || settings.optimizer?.defaultMode || 'standard';
  const targetApp = options.targetApp || '';
  const model = options.model || settings.llm?.defaultModel || 'deepseek-v4.1-flash';

  // 1. Draft protection first (never lose a 500-word spoken prompt!)
  const draftId =
    options.saveHistory === false
      ? null
      : saveDraftEntry({ rawText, mode, targetApp, model });

  try {
    // 2. Glossary hotword pre-processing + hints
    const glossaryRes =
      settings.optimizer?.enableGlossary === false
        ? { text: rawText, applied: [], allCanonicals: loadGlossary().map((t) => t.canonical) }
        : applyGlossary(rawText);

    // 3. Declarative Nudge Engine evaluation
    const nudgeResult =
      settings.optimizer?.enableNudges === false
        ? { matchedIds: [], matchedRules: [], mergedGuidance: '' }
        : evaluateNudges(glossaryRes.text, { mode });

    // 4. Build L1 optimization messages
    const messages = buildOptimizationMessages({
      rawText,
      glossaryAdjustedText: glossaryRes.text,
      appliedGlossary: glossaryRes.applied,
      allCanonicals: glossaryRes.allCanonicals,
      nudgeResult,
      mode,
      targetApp,
      clarityBypassMaxChars: settings.optimizer?.clarityBypassMaxChars ?? 55,
    });

    // 5. Call LLM (supports mock/custom caller for unit tests)
    const caller = options.llmCaller || callChatCompletion;
    const llmRes = await caller(messages, {
      model,
      timeoutMs: options.timeoutMs,
      temperature: options.temperature,
      extraBody: options.extraBody,
    });

    // 6. Parse XML structured tags
    const parsed = parseOptimizerOutput(llmRes.content);
    const result = {
      id: draftId,
      rawText,
      optimizedPrompt: parsed.optimizedPrompt || glossaryRes.text,
      summary: parsed.summary,
      openQuestions: parsed.openQuestions,
      appliedGlossary: glossaryRes.applied,
      matchedNudges: nudgeResult.matchedIds,
      mode,
      targetApp,
      model: llmRes.model || model,
      latencyMs: llmRes.latencyMs || 0,
      usage: llmRes.usage || null,
    };

    completeHistoryEntry(draftId, {
      status: 'completed',
      optimizedPrompt: result.optimizedPrompt,
      summary: result.summary,
      openQuestions: result.openQuestions,
      appliedGlossary: result.appliedGlossary,
      matchedNudges: result.matchedNudges,
      model: result.model,
      latencyMs: result.latencyMs,
    });

    return result;
  } catch (err) {
    completeHistoryEntry(draftId, {
      status: 'error',
      error: err.message,
    });
    throw err;
  }
}

export async function optimizePromptStream(rawInput, options = {}, onProgress = () => {}) {
  const rawText = String(rawInput || '').trim();
  if (!rawText) {
    throw new Error('输入内容为空，请先输入或口述需要优化的提示词。');
  }

  const settings = loadSettings();
  const mode = options.mode || settings.optimizer?.defaultMode || 'standard';
  const targetApp = options.targetApp || '';
  const model = options.model || settings.llm?.defaultModel || 'deepseek-v4.1-flash';

  const draftId =
    options.saveHistory === false
      ? null
      : saveDraftEntry({ rawText, mode, targetApp, model });

  try {
    const glossaryRes =
      settings.optimizer?.enableGlossary === false
        ? { text: rawText, applied: [], allCanonicals: [] }
        : applyGlossary(rawText);

    const nudgeResult =
      settings.optimizer?.enableNudges === false
        ? { matchedIds: [], matchedRules: [], mergedGuidance: '' }
        : evaluateNudges(glossaryRes.text, { mode });

    const messages = buildOptimizationMessages({
      rawText,
      glossaryAdjustedText: glossaryRes.text,
      appliedGlossary: glossaryRes.applied,
      allCanonicals: glossaryRes.allCanonicals,
      nudgeResult,
      mode,
      targetApp,
      clarityBypassMaxChars: settings.optimizer?.clarityBypassMaxChars ?? 55,
    });

    const streamRes = await streamChatCompletion(
      messages,
      { model, timeoutMs: options.timeoutMs, extraBody: options.extraBody },
      (_delta, fullSoFar) => {
        // Extract live <optimized_prompt> preview while streaming
        const openIdx = fullSoFar.indexOf('<optimized_prompt>');
        if (openIdx !== -1) {
          const afterOpen = fullSoFar.slice(openIdx + '<optimized_prompt>'.length);
          const closeIdx = afterOpen.indexOf('</optimized_prompt>');
          const livePrompt = (closeIdx !== -1 ? afterOpen.slice(0, closeIdx) : afterOpen).trimStart();
          onProgress({ stage: 'streaming', livePrompt });
        }
      }
    );

    const parsed = parseOptimizerOutput(streamRes.content);
    const result = {
      id: draftId,
      rawText,
      optimizedPrompt: parsed.optimizedPrompt || glossaryRes.text,
      summary: parsed.summary,
      openQuestions: parsed.openQuestions,
      appliedGlossary: glossaryRes.applied,
      matchedNudges: nudgeResult.matchedIds,
      mode,
      targetApp,
      model: streamRes.model || model,
      latencyMs: streamRes.latencyMs || 0,
    };

    completeHistoryEntry(draftId, {
      status: 'completed',
      optimizedPrompt: result.optimizedPrompt,
      summary: result.summary,
      openQuestions: result.openQuestions,
      appliedGlossary: result.appliedGlossary,
      matchedNudges: result.matchedNudges,
      model: result.model,
      latencyMs: result.latencyMs,
    });

    return result;
  } catch (err) {
    completeHistoryEntry(draftId, { status: 'error', error: err.message });
    throw err;
  }
}
