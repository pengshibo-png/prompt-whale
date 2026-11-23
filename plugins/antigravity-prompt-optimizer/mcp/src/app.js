import {
  App,
  applyHostStyleVariables,
} from '@modelcontextprotocol/ext-apps';

const app = new App({ name: 'PromptOptimizerSidePane', version: '1.2.0' }, {});

const BLUE_THEMES = {
  glacier: {
    name: '#03 冰川微光',
    shortName: '冰川微光',
    topBg: '#F8FCFE', pageBg: '#EEF6FA', cardBg: '#FFFFFF', wellBg: '#F5FAFD',
    ctrlBg: '#E6F4FA', ctrlHover: '#D2ECFA', ctrlInk: '#075985',
    primary: '#0284C7', primaryHover: '#0369A1', accent: '#06B6D4', softWash: '#E0F2FE',
    border: '#D0E7F3', borderStrong: '#A4D1E8',
    ink: '#0C2334', inkSub: '#3F5F73', inkMuted: '#648396',
  },
  porcelain: {
    name: '#11 景德青花',
    shortName: '景德青花',
    topBg: '#F5F8FC', pageBg: '#F9FAFC', cardBg: '#FFFFFF', wellBg: '#FBFCFE',
    ctrlBg: '#E8EFFA', ctrlHover: '#D7E4F7', ctrlInk: '#244180',
    primary: '#2B4C9B', primaryHover: '#213C7E', accent: '#4F73C7', softWash: '#EDF2FB',
    border: '#D7E2F2', borderStrong: '#B5C9E6',
    ink: '#18284A', inkSub: '#4F6285', inkMuted: '#7486A6',
  },
  morandi: {
    name: '#12 雾霾蓝白',
    shortName: '雾霾蓝白',
    topBg: '#EEF3F8', pageBg: '#F4F7FA', cardBg: '#FFFFFF', wellBg: '#F8FAFC',
    ctrlBg: '#E5EDF5', ctrlHover: '#D4E1EE', ctrlInk: '#355373',
    primary: '#557AA1', primaryHover: '#46688C', accent: '#799EC4', softWash: '#ECF2F8',
    border: '#D6E1EC', borderStrong: '#B4C6D9',
    ink: '#1F3042', inkSub: '#55697D', inkMuted: '#788B9E',
  },
  indigo: {
    name: '#14 靛染蓝布',
    shortName: '靛染蓝布',
    topBg: '#F1F4F9', pageBg: '#F7F9FC', cardBg: '#FFFFFF', wellBg: '#FAFBFD',
    ctrlBg: '#E6ECF5', ctrlHover: '#D6E0EE', ctrlInk: '#283D6B',
    primary: '#2E477A', primaryHover: '#233863', accent: '#5270AB', softWash: '#EBF0F8',
    border: '#D6DFEC', borderStrong: '#B3C3DC',
    ink: '#17233D', inkSub: '#4D5D7A', inkMuted: '#73829C',
  },
  mint: {
    name: '#17 薄荷海风',
    shortName: '薄荷海风',
    topBg: '#E4F6FA', pageBg: '#EEF9FB', cardBg: '#FFFFFF', wellBg: '#F6FCFD',
    ctrlBg: '#DAF2F7', ctrlHover: '#C2E9F2', ctrlInk: '#0E6B82',
    primary: '#0891B2', primaryHover: '#0E7490', accent: '#22D3EE', softWash: '#E2F7FB',
    border: '#C4E8F0', borderStrong: '#95D5E4',
    ink: '#0C2E38', inkSub: '#416873', inkMuted: '#678D96',
  },
  arctic: {
    name: '#19 极光冰蓝',
    shortName: '极光冰蓝',
    topBg: '#E2EFF8', pageBg: '#EBF4FA', cardBg: '#FFFFFF', wellBg: '#F6FAFD',
    ctrlBg: '#DCECF7', ctrlHover: '#C7E1F3', ctrlInk: '#075985',
    primary: '#0369A1', primaryHover: '#075985', accent: '#38BDF8', softWash: '#E2F2FC',
    border: '#C5DFEF', borderStrong: '#98C5E2',
    ink: '#0B2538', inkSub: '#43647A', inkMuted: '#6A899E',
  },
};

let currentMode = 'standard';
let currentModel = 'deepseek-v4.1-flash';
let currentThemeId = 'glacier';
let saveDraftTimer = null;

const rawInput = document.getElementById('rawInput');
const rawCount = document.getElementById('rawCount');
const optOutput = document.getElementById('optOutput');
const optMeta = document.getElementById('optMeta');
const modelSelect = document.getElementById('modelSelect');
const themeSelect = document.getElementById('themeSelect');
const themeDotPrimary = document.getElementById('themeDotPrimary');
const themeDotAccent = document.getElementById('themeDotAccent');
const statusDot = document.getElementById('statusDot');
const statusText = document.getElementById('statusText');
const optimizeBtn = document.getElementById('optimizeBtn');
const optimizeBtnLabel = document.getElementById('optimizeBtnLabel');
const sendBuiltinBtn = document.getElementById('sendBuiltinBtn');
const sendChatBtn = document.getElementById('sendChatBtn');
const attachCtxBtn = document.getElementById('attachCtxBtn');
const copyBtn = document.getElementById('copyBtn');
const copyBtnLabel = document.getElementById('copyBtnLabel');
const clearBtn = document.getElementById('clearBtn');
const summaryBox = document.getElementById('summaryBox');
const summaryList = document.getElementById('summaryList');
const questionsBox = document.getElementById('questionsBox');
const questionsList = document.getElementById('questionsList');
const historyToggle = document.getElementById('historyToggle');
const historyCount = document.getElementById('historyCount');
const historyList = document.getElementById('historyList');
const previewCard = document.getElementById('previewCard');
const savePromptFromOptBtn = document.getElementById('savePromptFromOptBtn');
const promptsToggle = document.getElementById('promptsToggle');
const promptsCount = document.getElementById('promptsCount');
const promptsDrawer = document.getElementById('promptsDrawer');
const promptSearch = document.getElementById('promptSearch');
const newPromptToggleBtn = document.getElementById('newPromptToggleBtn');
const promptEditor = document.getElementById('promptEditor');
const promptTitleInput = document.getElementById('promptTitleInput');
const promptCatInput = document.getElementById('promptCatInput');
const promptContentInput = document.getElementById('promptContentInput');
const promptPinnedInput = document.getElementById('promptPinnedInput');
const cancelPromptEditBtn = document.getElementById('cancelPromptEditBtn');
const savePromptEditBtn = document.getElementById('savePromptEditBtn');
const promptsList = document.getElementById('promptsList');

let savedPromptsCache = [];
let editingPromptId = null;

function setStatus(msg, tone = 'muted') {
  statusText.textContent = msg;
  statusText.dataset.tone = tone;
  statusDot.dataset.tone = tone;
}

function applyBlueTheme(themeId) {
  const id = BLUE_THEMES[themeId] ? themeId : 'glacier';
  const t = BLUE_THEMES[id];
  currentThemeId = id;
  const root = document.documentElement;
  root.dataset.theme = 'light';
  root.dataset.blueTheme = id;
  const s = root.style;
  s.setProperty('--bg-top', t.topBg);
  s.setProperty('--bg-page', t.pageBg);
  s.setProperty('--bg-well', t.wellBg);
  s.setProperty('--bg-card', t.cardBg);
  s.setProperty('--bg-raised', t.ctrlBg);
  s.setProperty('--bg-raised-hover', t.ctrlHover);
  s.setProperty('--ctrl-ink', t.ctrlInk);
  s.setProperty('--text-primary', t.ink);
  s.setProperty('--text-secondary', t.inkSub);
  s.setProperty('--text-muted', t.inkMuted);
  s.setProperty('--hairline', t.border);
  s.setProperty('--hairline-strong', t.borderStrong);
  s.setProperty('--btn-primary-bg', t.primary);
  s.setProperty('--btn-primary-hover', t.primaryHover);
  s.setProperty('--accent', t.primary);
  s.setProperty('--accent-cyan', t.accent);
  s.setProperty('--accent-soft', t.softWash);
  if (themeSelect) themeSelect.value = id;
  if (themeDotPrimary) themeDotPrimary.style.background = t.primary;
  if (themeDotAccent) themeDotAccent.style.background = t.accent;
  try { localStorage.setItem('po_blue_theme', id); } catch {}
  return t;
}

function syncModeButtons() {
  document.querySelectorAll('.mode-pill').forEach((btn) => {
    const active = btn.dataset.mode === currentMode;
    btn.classList.toggle('active', active);
    btn.setAttribute('aria-pressed', active ? 'true' : 'false');
  });
}

function updateCharCount() {
  rawCount.textContent = `${rawInput.value.length} 字`;
}

function scheduleDraftSave() {
  if (saveDraftTimer) clearTimeout(saveDraftTimer);
  saveDraftTimer = setTimeout(() => {
    app
      .callServerTool({
        name: 'app_save_draft',
        arguments: {
          rawText: rawInput.value,
          mode: currentMode,
          model: modelSelect.value || currentModel,
        },
      })
      .catch(() => {});
  }, 450);
}

function renderModels(models, selected) {
  if (!Array.isArray(models) || models.length === 0) return;
  modelSelect.innerHTML = '';
  for (const m of models) {
    const opt = document.createElement('option');
    opt.value = m.id;
    opt.textContent = m.id;
    modelSelect.appendChild(opt);
  }
  if (selected) {
    modelSelect.value = selected;
    currentModel = selected;
  }
}

function formatModeLabel(mode) {
  if (mode === 'light') return '轻度';
  if (mode === 'deep') return '深度';
  return '标准';
}

function renderHistory(items) {
  historyList.innerHTML = '';
  const count = Array.isArray(items) ? items.length : 0;
  historyCount.textContent = count > 0 ? `${count}` : '0';

  if (count === 0) {
    const empty = document.createElement('div');
    empty.className = 'muted-empty';
    empty.textContent = '暂无草稿记录';
    historyList.appendChild(empty);
    return;
  }

  for (const it of items) {
    const row = document.createElement('button');
    row.type = 'button';
    row.className = 'history-item';

    const snippet = document.createElement('span');
    snippet.className = 'history-snippet';
    const text = (it.rawText || '').replace(/\s+/g, ' ').trim();
    snippet.textContent = text.slice(0, 44) + (text.length > 44 ? '…' : '');

    const meta = document.createElement('span');
    meta.className = 'history-meta';
    const ms = it.latencyMs ? `${(it.latencyMs / 1000).toFixed(1)}s` : '';
    meta.textContent = [formatModeLabel(it.mode), ms].filter(Boolean).join(' · ');

    row.appendChild(snippet);
    row.appendChild(meta);
    row.addEventListener('click', () => {
      rawInput.value = it.rawText || '';
      updateCharCount();
      if (it.optimizedPrompt) {
        optOutput.value = it.optimizedPrompt;
        optMeta.textContent = `${it.optimizedPrompt.length} 字 · 历史记录`;
        previewCard.classList.remove('hidden');
      }
      setStatus('已载入草稿', 'muted');
    });
    historyList.appendChild(row);
  }
}

function renderOptimizationResult(res) {
  if (!res) return;
  optOutput.value = res.optimizedPrompt || '';
  const sec = ((res.latencyMs || 0) / 1000).toFixed(1);
  optMeta.textContent = `${optOutput.value.length} 字 · ${sec}s · ${res.model || currentModel}`;
  previewCard.classList.remove('hidden');
  previewCard.classList.remove('enter');
  void previewCard.offsetWidth;
  previewCard.classList.add('enter');

  const summaryItems = [...(res.summary || [])];
  if (Array.isArray(res.matchedNudges) && res.matchedNudges.length > 0) {
    summaryItems.push(`场景约束：${res.matchedNudges.join('、')}`);
  }
  if (summaryItems.length > 0) {
    summaryList.innerHTML = '';
    for (const s of summaryItems) {
      const li = document.createElement('li');
      li.textContent = s;
      summaryList.appendChild(li);
    }
    summaryBox.classList.remove('hidden');
  } else {
    summaryBox.classList.add('hidden');
  }

  if (Array.isArray(res.openQuestions) && res.openQuestions.length > 0) {
    questionsList.innerHTML = '';
    for (const q of res.openQuestions) {
      const li = document.createElement('li');
      li.textContent = q;
      questionsList.appendChild(li);
    }
    questionsBox.classList.remove('hidden');
  } else {
    questionsBox.classList.add('hidden');
  }

  setStatus(`${sec}s 完成`, 'success');
}

async function runOptimize() {
  const text = rawInput.value.trim();
  if (!text) {
    setStatus('请输入内容', 'warning');
    rawInput.focus();
    return;
  }

  optimizeBtn.disabled = true;
  optimizeBtnLabel.textContent = '整理中';
  setStatus('正在整理', 'accent');

  try {
    const callRes = await app.callServerTool({
      name: 'app_optimize_prompt',
      arguments: {
        rawText: text,
        mode: currentMode,
        model: modelSelect.value || currentModel,
      },
    });

    if (callRes?.isError) {
      const msg = callRes?.content?.[0]?.text || '整理失败';
      setStatus(msg, 'danger');
      return;
    }

    renderOptimizationResult(callRes?.structuredContent);
    optOutput.focus();
  } catch (err) {
    setStatus(`调用失败: ${err?.message || err}`, 'danger');
  } finally {
    optimizeBtn.disabled = false;
    optimizeBtnLabel.textContent = '整理提示词';
  }
}

function applyCapabilities() {
  const caps = app.getHostCapabilities() || {};
  sendChatBtn.classList.toggle('hidden', !caps.message);
  sendBuiltinBtn.classList.toggle('hidden', !caps.message);
  attachCtxBtn.classList.toggle('hidden', !caps.updateModelContext);
}

// Register SDK handlers BEFORE connect()
app.ontoolinput = ({ arguments: args }) => {
  if (args?.initialText) {
    rawInput.value = args.initialText;
    updateCharCount();
  }
  if (args?.mode) {
    currentMode = args.mode;
    syncModeButtons();
  }
};

app.ontoolresult = (result) => {
  const sc = result?.structuredContent;
  if (!sc) return;
  if (typeof sc.initialText === 'string' && sc.initialText && !rawInput.value.trim()) {
    rawInput.value = sc.initialText;
    updateCharCount();
  }
  if (sc.mode) {
    currentMode = sc.mode;
    syncModeButtons();
  }
  if (sc.theme) {
    applyBlueTheme(sc.theme);
  }
  if (sc.availableModels) {
    renderModels(sc.availableModels, sc.defaultModel);
  }
  if (Array.isArray(sc.history)) {
    renderHistory(sc.history);
  }
  if (Array.isArray(sc.savedPrompts)) {
    savedPromptsCache = sc.savedPrompts;
    renderSavedPrompts();
  }
  setStatus(sc.hasActiveKey ? '就绪' : '仅内置模型可用', sc.hasActiveKey ? 'success' : 'warning');
};

app.onhostcontextchanged = (ctx) => {
  if (ctx?.styles?.variables) applyHostStyleVariables(ctx.styles.variables);
  applyBlueTheme(currentThemeId);
};

// UI interactions
document.querySelectorAll('.mode-pill').forEach((btn) => {
  btn.addEventListener('click', () => {
    currentMode = btn.dataset.mode;
    syncModeButtons();
    scheduleDraftSave();
    if (!previewCard.classList.contains('hidden') && rawInput.value.trim()) {
      void runOptimize();
    }
  });
});

modelSelect.addEventListener('change', () => {
  currentModel = modelSelect.value;
  scheduleDraftSave();
});

themeSelect?.addEventListener('change', async () => {
  const id = themeSelect.value;
  const t = applyBlueTheme(id);
  try {
    await app.callServerTool({ name: 'app_set_theme', arguments: { theme: id } });
    setStatus(`风格：${t.shortName}`, 'success');
  } catch {
    setStatus(`风格：${t.shortName}`, 'muted');
  }
});

rawInput.addEventListener('input', () => {
  updateCharCount();
  scheduleDraftSave();
});

rawInput.addEventListener('keydown', (e) => {
  if ((e.ctrlKey || e.metaKey) && e.key === 'Enter') {
    e.preventDefault();
    void runOptimize();
  }
});

optOutput.addEventListener('keydown', (e) => {
  if ((e.ctrlKey || e.metaKey) && e.key === 'Enter') {
    e.preventDefault();
    sendChatBtn.click();
  }
});

optimizeBtn.addEventListener('click', () => void runOptimize());

sendBuiltinBtn.addEventListener('click', async () => {
  const text = rawInput.value.trim();
  if (!text) {
    setStatus('请输入内容', 'warning');
    rawInput.focus();
    return;
  }
  const prefix = currentMode === 'light' ? '轻度优化：' : currentMode === 'deep' ? '深度优化：' : '优化：';
  try {
    await app.sendMessage({
      role: 'user',
      content: [{ type: 'text', text: `${prefix}${text}` }],
    });
    setStatus('已发给内置模型', 'success');
  } catch (err) {
    setStatus(`发送失败: ${err?.message || err}`, 'danger');
  }
});

sendChatBtn.addEventListener('click', async () => {
  const finalPrompt = optOutput.value.trim();
  if (!finalPrompt) return;
  try {
    await app.sendMessage({
      role: 'user',
      content: [{ type: 'text', text: finalPrompt }],
    });
    setStatus('已发送到对话', 'success');
  } catch (err) {
    setStatus(`发送失败: ${err?.message || err}`, 'danger');
  }
});

attachCtxBtn.addEventListener('click', async () => {
  const finalPrompt = optOutput.value.trim();
  if (!finalPrompt) return;
  try {
    await app.updateModelContext({
      content: [{ type: 'text', text: finalPrompt }],
    });
    setStatus('已附加为上下文', 'success');
  } catch (err) {
    setStatus(`附加失败: ${err?.message || err}`, 'danger');
  }
});

copyBtn.addEventListener('click', async () => {
  const text = optOutput.value.trim();
  if (!text) return;
  try {
    await navigator.clipboard.writeText(text);
  } catch {
    optOutput.select();
    document.execCommand('copy');
  }
  copyBtnLabel.textContent = '已复制';
  setStatus('已复制', 'success');
  setTimeout(() => {
    copyBtnLabel.textContent = '复制';
  }, 1200);
});

clearBtn.addEventListener('click', () => {
  rawInput.value = '';
  optOutput.value = '';
  previewCard.classList.add('hidden');
  updateCharCount();
  scheduleDraftSave();
  setStatus('就绪', 'muted');
  rawInput.focus();
});

function openPromptEditor(existing = null, prefillContent = '') {
  promptsDrawer.classList.remove('hidden');
  promptsToggle.setAttribute('aria-expanded', 'true');
  editingPromptId = existing?.id || null;
  promptTitleInput.value = existing?.title || '';
  promptCatInput.value = existing?.category || '通用';
  promptContentInput.value = existing ? (existing.content || '') : prefillContent;
  promptPinnedInput.checked = Boolean(existing?.pinned);
  promptEditor.classList.remove('hidden');
  promptTitleInput.focus();
}

function renderSavedPrompts() {
  promptsList.innerHTML = '';
  const q = (promptSearch.value || '').trim().toLowerCase();
  promptsCount.textContent = String(savedPromptsCache.length);

  const filtered = savedPromptsCache.filter((it) => {
    if (!q) return true;
    return `${it.title || ''}\n${it.category || ''}\n${it.content || ''}`.toLowerCase().includes(q);
  });

  if (filtered.length === 0) {
    const empty = document.createElement('div');
    empty.className = 'muted-empty';
    empty.textContent = q ? '无匹配的常用提示词' : '暂无常用提示词，点击「+ 新建」添加';
    promptsList.appendChild(empty);
    return;
  }

  for (const item of filtered) {
    const row = document.createElement('div');
    row.className = `prompt-item${item.pinned ? ' pinned' : ''}`;

    const main = document.createElement('div');
    main.className = 'prompt-item-main';
    main.title = '点击直接载入结果区（可一键发送到当前对话）';
    main.addEventListener('click', () => {
      optOutput.value = item.content || '';
      optMeta.textContent = `${optOutput.value.length} 字 · 常用词`;
      previewCard.classList.remove('hidden');
      setStatus(`已载入：${item.title}`, 'success');
      app.callServerTool({ name: 'app_use_prompt', arguments: { id: item.id } }).catch(() => {});
      optOutput.focus();
    });

    const titleRow = document.createElement('div');
    titleRow.className = 'prompt-item-title-row';
    const titleEl = document.createElement('span');
    titleEl.className = 'prompt-item-title';
    titleEl.textContent = item.title || '未命名提示词';
    const catEl = document.createElement('span');
    catEl.className = 'prompt-item-cat';
    catEl.textContent = item.category || '通用';
    titleRow.appendChild(titleEl);
    titleRow.appendChild(catEl);

    const snippetEl = document.createElement('div');
    snippetEl.className = 'prompt-item-snippet';
    snippetEl.textContent = (item.content || '').replace(/\s+/g, ' ').trim();

    main.appendChild(titleRow);
    main.appendChild(snippetEl);

    const actions = document.createElement('div');
    actions.className = 'prompt-item-actions';

    const rawBtn = document.createElement('button');
    rawBtn.type = 'button';
    rawBtn.className = 'btn btn-ghost btn-xs';
    rawBtn.textContent = '作原文';
    rawBtn.addEventListener('click', () => {
      rawInput.value = item.content || '';
      updateCharCount();
      scheduleDraftSave();
      setStatus(`已填入原文：${item.title}`, 'muted');
      rawInput.focus();
    });

    const editBtn = document.createElement('button');
    editBtn.type = 'button';
    editBtn.className = 'btn btn-ghost btn-xs';
    editBtn.textContent = '改';
    editBtn.addEventListener('click', () => openPromptEditor(item));

    const delBtn = document.createElement('button');
    delBtn.type = 'button';
    delBtn.className = 'btn btn-ghost btn-xs';
    delBtn.textContent = '删';
    delBtn.addEventListener('click', async () => {
      try {
        const res = await app.callServerTool({ name: 'app_delete_prompt', arguments: { id: item.id } });
        if (Array.isArray(res?.structuredContent?.items)) {
          savedPromptsCache = res.structuredContent.items;
          renderSavedPrompts();
          setStatus(`已删除：${item.title}`, 'muted');
        }
      } catch (err) {
        setStatus(`删除失败: ${err?.message || err}`, 'danger');
      }
    });

    actions.appendChild(rawBtn);
    actions.appendChild(editBtn);
    actions.appendChild(delBtn);

    row.appendChild(main);
    row.appendChild(actions);
    promptsList.appendChild(row);
  }
}

async function refreshSavedPrompts() {
  try {
    const res = await app.callServerTool({ name: 'app_list_prompts', arguments: {} });
    if (Array.isArray(res?.structuredContent?.items)) {
      savedPromptsCache = res.structuredContent.items;
      renderSavedPrompts();
    }
  } catch {
    // Ignore
  }
}

promptsToggle.addEventListener('click', async () => {
  const isHidden = promptsDrawer.classList.toggle('hidden');
  promptsToggle.setAttribute('aria-expanded', isHidden ? 'false' : 'true');
  if (!isHidden) {
    await refreshSavedPrompts();
  }
});

promptSearch.addEventListener('input', () => renderSavedPrompts());
newPromptToggleBtn.addEventListener('click', () => openPromptEditor(null, ''));
cancelPromptEditBtn.addEventListener('click', () => {
  promptEditor.classList.add('hidden');
  editingPromptId = null;
});

savePromptFromOptBtn.addEventListener('click', () => {
  const text = optOutput.value.trim() || rawInput.value.trim();
  if (!text) {
    setStatus('暂无可保存内容', 'warning');
    return;
  }
  openPromptEditor(null, text);
});

savePromptEditBtn.addEventListener('click', async () => {
  const content = promptContentInput.value.trim();
  if (!content) {
    setStatus('提示词内容不能为空', 'warning');
    promptContentInput.focus();
    return;
  }
  const args = {
    title: promptTitleInput.value.trim(),
    category: promptCatInput.value.trim() || '通用',
    content,
    pinned: promptPinnedInput.checked,
  };
  try {
    const res = editingPromptId
      ? await app.callServerTool({ name: 'app_update_prompt', arguments: { id: editingPromptId, ...args } })
      : await app.callServerTool({ name: 'app_create_prompt', arguments: args });
    if (Array.isArray(res?.structuredContent?.items)) {
      savedPromptsCache = res.structuredContent.items;
      renderSavedPrompts();
    }
    promptEditor.classList.add('hidden');
    editingPromptId = null;
    setStatus(`已保存：${res?.structuredContent?.item?.title || '常用词'}`, 'success');
  } catch (err) {
    setStatus(`保存失败: ${err?.message || err}`, 'danger');
  }
});

historyToggle.addEventListener('click', async () => {
  const isHidden = historyList.classList.toggle('hidden');
  historyToggle.setAttribute('aria-expanded', isHidden ? 'false' : 'true');
  if (!isHidden) {
    try {
      const res = await app.callServerTool({ name: 'app_get_history', arguments: { limit: 12 } });
      renderHistory(res?.structuredContent?.items || []);
    } catch {
      // Ignore
    }
  }
});

async function boot() {
  try {
    const cached = localStorage.getItem('po_blue_theme');
    applyBlueTheme(cached && BLUE_THEMES[cached] ? cached : 'glacier');
  } catch {
    applyBlueTheme('glacier');
  }
  syncModeButtons();
  await app.connect();
  const ctx = app.getHostContext();
  if (ctx?.styles?.variables) applyHostStyleVariables(ctx.styles.variables);
  applyBlueTheme(currentThemeId);
  applyCapabilities();
}

boot().catch((err) => {
  setStatus(`初始化失败: ${err?.message || err}`, 'danger');
});
