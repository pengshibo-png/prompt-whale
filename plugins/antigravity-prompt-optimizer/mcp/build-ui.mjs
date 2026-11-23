import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import * as esbuild from 'esbuild';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const OUT_DIR = path.join(__dirname, 'ui');
const OUT_HTML = path.join(OUT_DIR, 'app.html');

const built = await esbuild.build({
  entryPoints: [path.join(__dirname, 'src', 'app.js')],
  bundle: true,
  minify: true,
  format: 'esm',
  target: ['es2022'],
  write: false,
});

const jsBundle = built.outputFiles[0].text.replace(/<\/script>/gi, '<\\/script>');

const html = `<!doctype html>
<html lang="zh-CN" data-theme="light" data-blue-theme="glacier">
<head>
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1" />
  <title>提示词整理</title>
  <style>
    :root {
      --bg-top: #F8FCFE;
      --bg-page: #EEF6FA;
      --bg-well: #F5FAFD;
      --bg-card: #FFFFFF;
      --bg-raised: #E6F4FA;
      --bg-raised-hover: #D2ECFA;
      --ctrl-ink: #075985;
      --text-primary: #0C2334;
      --text-secondary: #3F5F73;
      --text-muted: #648396;
      --hairline: #D0E7F3;
      --hairline-strong: #A4D1E8;
      --btn-primary-bg: #0284C7;
      --btn-primary-hover: #0369A1;
      --btn-primary-fg: #ffffff;
      --accent: #0284C7;
      --accent-cyan: #06B6D4;
      --accent-soft: #E0F2FE;
      --positive: #059669;
      --danger: #DC2626;
      --inset-top: 0 1px 2px rgba(12, 35, 52, 0.04);
      --font-ui: var(--font-sans, "Geist", "Inter", "Microsoft YaHei UI", system-ui, -apple-system, sans-serif);
      --font-mono: ui-monospace, "JetBrains Mono", "Cascadia Code", Consolas, monospace;
      --ease: cubic-bezier(0.22, 1, 0.36, 1);
    }

    * { box-sizing: border-box; }

    body {
      margin: 0;
      padding: 16px;
      background: var(--bg-page);
      color: var(--text-primary);
      font-family: var(--font-ui);
      font-size: 14px;
      line-height: 22px;
      -webkit-font-smoothing: antialiased;
    }

    .shell {
      display: flex;
      flex-direction: column;
      gap: 16px;
    }

    /* Header */
    .topbar {
      display: flex;
      align-items: center;
      justify-content: space-between;
      flex-wrap: wrap;
      gap: 8px;
      padding: 8px 10px;
      border-radius: 10px;
      background: var(--bg-top);
      border: 1px solid var(--hairline);
    }

    .topbar-right {
      display: inline-flex;
      align-items: center;
      gap: 8px;
      min-width: 0;
    }

    .theme-picker {
      display: inline-flex;
      align-items: center;
      gap: 5px;
      height: 26px;
      padding: 0 6px 0 8px;
      border-radius: 7px;
      background: var(--bg-raised);
      border: 1px solid var(--hairline-strong);
      flex-shrink: 0;
      transition: background-color 140ms var(--ease), border-color 140ms var(--ease);
    }

    .theme-picker:hover {
      background: var(--bg-raised-hover);
    }

    .theme-swatches {
      display: inline-flex;
      align-items: center;
      gap: 2px;
      flex-shrink: 0;
    }

    .theme-swatch-dot {
      width: 7px;
      height: 7px;
      border-radius: 999px;
      border: 1px solid rgba(12, 35, 52, 0.14);
    }

    select.theme-select {
      flex: 0 0 auto;
      width: auto;
      height: 22px;
      padding: 0 2px;
      border: none;
      border-radius: 4px;
      background: transparent;
      color: var(--ctrl-ink);
      font-family: var(--font-ui);
      font-size: 11.5px;
      font-weight: 500;
      cursor: pointer;
    }

    select.theme-select:hover {
      color: var(--text-primary);
    }

    select.theme-select option {
      background: #ffffff;
      color: #0c2334;
    }

    .brand {
      display: flex;
      align-items: center;
      gap: 8px;
      font-size: 14px;
      font-weight: 500;
      color: var(--text-primary);
      letter-spacing: 0;
    }

    .brand-mark {
      width: 24px;
      height: 24px;
      padding: 2px;
      border-radius: 7px;
      background: #f4f9fd;
      border: 1px solid var(--hairline-strong);
      flex-shrink: 0;
    }

    .status-wrap {
      display: inline-flex;
      align-items: center;
      gap: 6px;
      font-family: var(--font-mono);
      font-size: 11.5px;
      line-height: 16px;
      color: var(--text-muted);
      font-variant-numeric: tabular-nums;
      max-width: 120px;
      overflow: hidden;
    }

    .status-text {
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    .status-dot {
      width: 6px;
      height: 6px;
      border-radius: 999px;
      background: var(--text-muted);
      flex-shrink: 0;
      transition: background-color 160ms var(--ease);
    }
    .status-dot[data-tone="success"] { background: var(--positive); }
    .status-dot[data-tone="accent"]  { background: var(--accent); }
    .status-dot[data-tone="warning"] { background: var(--accent); }
    .status-dot[data-tone="danger"]  { background: var(--danger); }

    .status-text[data-tone="danger"] { color: var(--danger); }

    /* Control Strip */
    .control-strip {
      display: flex;
      align-items: center;
      gap: 8px;
    }

    .mode-group {
      display: inline-flex;
      align-items: center;
      height: 32px;
      padding: 2px;
      background: var(--bg-card);
      border: 1px solid var(--hairline);
      border-radius: 8px;
      flex-shrink: 0;
    }

    .mode-pill {
      height: 26px;
      padding: 0 12px;
      border: none;
      border-radius: 6px;
      background: transparent;
      color: var(--text-secondary);
      font-family: var(--font-ui);
      font-size: 13px;
      font-weight: 400;
      cursor: pointer;
      transition: background-color 140ms var(--ease), color 140ms var(--ease);
    }

    .mode-pill:hover { color: var(--text-primary); }

    .mode-pill.active {
      background: var(--accent);
      color: #ffffff;
      font-weight: 500;
      box-shadow: none;
    }

    .mode-pill:focus-visible,
    .btn:focus-visible,
    select:focus-visible,
    .history-toggle:focus-visible,
    .history-item:focus-visible {
      outline: 2px solid var(--accent);
      outline-offset: 2px;
    }

    select {
      flex: 1;
      min-width: 0;
      height: 32px;
      padding: 0 10px;
      background: var(--bg-card);
      color: var(--text-secondary);
      border: 1px solid var(--hairline);
      border-radius: 8px;
      font-family: var(--font-mono);
      font-size: 12px;
      cursor: pointer;
      transition: border-color 140ms var(--ease), color 140ms var(--ease);
    }

    select:hover {
      border-color: var(--hairline-strong);
      color: var(--text-primary);
    }

    /* Drafting Cards */
    .sheet {
      background: var(--bg-card);
      border: 1px solid var(--hairline);
      border-radius: 12px;
      padding: 16px;
      display: flex;
      flex-direction: column;
      gap: 12px;
      box-shadow: 0 1px 3px rgba(12, 35, 52, 0.04);
    }

    .sheet-result {
      border-left: 2px solid var(--accent);
    }

    .sheet-result.enter {
      animation: sheetEnter 260ms var(--ease) both;
    }

    @keyframes sheetEnter {
      from { opacity: 0; transform: translateY(6px); }
      to   { opacity: 1; transform: translateY(0); }
    }

    .sheet-head {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 8px;
    }

    .sheet-label {
      font-size: 13px;
      font-weight: 500;
      color: var(--text-secondary);
    }

    .mono-meta {
      font-family: var(--font-mono);
      font-size: 12px;
      line-height: 16px;
      color: var(--text-muted);
      font-variant-numeric: tabular-nums;
    }

    textarea {
      width: 100%;
      min-height: 104px;
      padding: 12px;
      background: var(--bg-well);
      color: var(--text-primary);
      border: 1px solid var(--hairline);
      border-radius: 8px;
      font-family: var(--font-ui);
      font-size: 14px;
      line-height: 22px;
      resize: vertical;
      transition: border-color 140ms var(--ease);
    }

    textarea::placeholder { color: var(--text-muted); }

    textarea:focus {
      outline: none;
      border-color: var(--hairline-strong);
    }

    #optOutput {
      min-height: 152px;
    }

    /* Actions */
    .action-bar {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 8px;
      flex-wrap: wrap;
    }

    .action-group {
      display: flex;
      align-items: center;
      gap: 8px;
      flex-wrap: wrap;
    }

    .btn {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      gap: 8px;
      height: 32px;
      padding: 0 12px;
      border-radius: 8px;
      border: 1px solid var(--hairline);
      background: var(--bg-raised);
      color: var(--ctrl-ink);
      font-family: var(--font-ui);
      font-size: 13px;
      font-weight: 500;
      cursor: pointer;
      box-shadow: var(--inset-top);
      transition: background-color 140ms var(--ease), border-color 140ms var(--ease), transform 120ms var(--ease), opacity 140ms var(--ease);
    }

    .btn:hover:not(:disabled) {
      background: var(--bg-raised-hover);
      border-color: var(--hairline-strong);
    }

    .btn:active:not(:disabled) {
      transform: scale(0.98);
    }

    .btn:disabled {
      opacity: 0.45;
      cursor: not-allowed;
    }

    .btn-primary {
      height: 36px;
      padding: 0 16px;
      background: var(--btn-primary-bg);
      color: var(--btn-primary-fg);
      border-color: transparent;
      box-shadow: none;
    }

    .btn-primary:hover:not(:disabled) {
      background: var(--btn-primary-hover);
      border-color: transparent;
    }

    .btn-ghost {
      background: transparent;
      border-color: transparent;
      box-shadow: none;
      color: var(--text-secondary);
      padding: 0 8px;
    }

    .btn-ghost:hover:not(:disabled) {
      color: var(--text-primary);
      background: var(--bg-raised);
      border-color: transparent;
    }

    .icon {
      width: 16px;
      height: 16px;
      flex-shrink: 0;
      color: var(--text-muted);
    }

    .btn-primary .icon {
      color: currentColor;
      opacity: 0.82;
    }

    .kbd {
      display: inline-flex;
      align-items: center;
      height: 18px;
      padding: 0 4px;
      border-radius: 4px;
      font-family: var(--font-mono);
      font-size: 11px;
      line-height: 1;
      border: 1px solid currentColor;
      opacity: 0.45;
    }

    /* Meta notes inside result sheet */
    .notes-section {
      padding-top: 12px;
      border-top: 1px solid var(--hairline);
      display: flex;
      flex-direction: column;
      gap: 4px;
    }

    .notes-title {
      font-size: 12px;
      font-weight: 500;
      color: var(--text-muted);
    }

    .notes-list {
      margin: 0;
      padding-left: 16px;
      font-size: 13px;
      line-height: 20px;
      color: var(--text-secondary);
    }

    .notes-list li + li { margin-top: 4px; }

    .questions-section {
      padding: 12px;
      border-radius: 8px;
      background: var(--accent-soft);
      border-left: 2px solid var(--accent);
      display: flex;
      flex-direction: column;
      gap: 4px;
    }

    .questions-section .notes-title { color: var(--ctrl-ink); font-weight: 600; }
    .questions-section .notes-list  { color: var(--text-primary); }

    /* History drawer */
    .history-wrap {
      display: flex;
      flex-direction: column;
      gap: 8px;
    }

    .history-toggle {
      display: flex;
      align-items: center;
      justify-content: space-between;
      width: 100%;
      height: 36px;
      padding: 0 12px;
      background: transparent;
      border: 1px solid var(--hairline);
      border-radius: 8px;
      color: var(--text-secondary);
      font-family: var(--font-ui);
      font-size: 13px;
      font-weight: 500;
      cursor: pointer;
      transition: background-color 140ms var(--ease), color 140ms var(--ease), border-color 140ms var(--ease);
    }

    .history-toggle:hover {
      background: var(--bg-card);
      color: var(--text-primary);
      border-color: var(--hairline-strong);
    }

    .history-toggle-left {
      display: inline-flex;
      align-items: center;
      gap: 8px;
    }

    .chevron {
      transition: transform 180ms var(--ease);
    }

    .history-toggle[aria-expanded="true"] .chevron {
      transform: rotate(180deg);
    }

    .history-list {
      display: flex;
      flex-direction: column;
      gap: 4px;
      max-height: 200px;
      overflow-y: auto;
    }

    .history-item {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 12px;
      width: 100%;
      height: 36px;
      padding: 0 12px;
      background: var(--bg-card);
      border: 1px solid var(--hairline);
      border-radius: 8px;
      color: var(--text-primary);
      font-family: var(--font-ui);
      font-size: 13px;
      text-align: left;
      cursor: pointer;
      transition: background-color 140ms var(--ease), border-color 140ms var(--ease);
    }

    .history-item:hover {
      background: var(--bg-raised);
      border-color: var(--hairline-strong);
    }

    .history-snippet {
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      flex: 1;
    }

    .history-meta {
      font-family: var(--font-mono);
      font-size: 12px;
      color: var(--text-muted);
      font-variant-numeric: tabular-nums;
      flex-shrink: 0;
    }

    .muted-empty {
      padding: 12px;
      font-size: 13px;
      color: var(--text-muted);
      text-align: center;
    }

    /* Saved prompts drawer */
    .prompts-drawer {
      display: flex;
      flex-direction: column;
      gap: 8px;
    }

    .prompts-toolbar {
      display: flex;
      align-items: center;
      gap: 8px;
    }

    .field-input {
      height: 30px;
      padding: 0 10px;
      background: var(--bg-well);
      color: var(--text-primary);
      border: 1px solid var(--hairline);
      border-radius: 6px;
      font-family: var(--font-ui);
      font-size: 12px;
      min-width: 0;
      flex: 1;
    }

    .field-input:focus {
      outline: none;
      border-color: var(--hairline-strong);
    }

    .prompt-editor {
      padding: 10px;
      border-radius: 8px;
      background: var(--bg-card);
      border: 1px solid var(--hairline);
      border-left: 2px solid var(--accent);
      display: flex;
      flex-direction: column;
      gap: 8px;
    }

    .prompt-editor textarea {
      min-height: 76px;
      font-size: 13px;
      padding: 8px 10px;
    }

    .prompt-editor-row {
      display: flex;
      align-items: center;
      gap: 6px;
    }

    .prompt-item {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 8px;
      padding: 8px 10px;
      background: var(--bg-card);
      border: 1px solid var(--hairline);
      border-radius: 8px;
      transition: background-color 140ms var(--ease), border-color 140ms var(--ease);
    }

    .prompt-item.pinned {
      border-left: 2px solid var(--accent);
    }

    .prompt-item:hover {
      background: var(--bg-raised);
      border-color: var(--hairline-strong);
    }

    .prompt-item-main {
      flex: 1;
      min-width: 0;
      cursor: pointer;
    }

    .prompt-item-title-row {
      display: flex;
      align-items: center;
      gap: 6px;
    }

    .prompt-item-title {
      font-size: 13px;
      font-weight: 500;
      color: var(--text-primary);
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    .prompt-item-cat {
      font-size: 11px;
      color: var(--ctrl-ink);
      padding: 0 5px;
      border-radius: 4px;
      background: var(--bg-raised);
      border: 1px solid var(--hairline);
      flex-shrink: 0;
    }

    .prompt-item-snippet {
      font-size: 12px;
      color: var(--text-secondary);
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      margin-top: 2px;
    }

    .prompt-item-actions {
      display: flex;
      align-items: center;
      gap: 4px;
      flex-shrink: 0;
    }

    .btn-xs {
      height: 24px;
      padding: 0 7px;
      font-size: 11px;
      border-radius: 6px;
    }

    .pin-label {
      display: inline-flex;
      align-items: center;
      gap: 5px;
      font-size: 12px;
      color: var(--text-secondary);
      cursor: pointer;
      user-select: none;
    }

    .pin-label input { accent-color: var(--accent); }

    .hidden { display: none !important; }
  </style>
</head>
<body>
  <div class="shell">
    <header class="topbar">
      <div class="brand">
        <svg class="brand-mark" viewBox="4 10 116 78" fill="none" aria-hidden="true">
          <defs>
            <linearGradient id="fwBody" x1="0" y1="0" x2="0" y2="1">
              <stop offset="0%" stop-color="#607eff"/>
              <stop offset="100%" stop-color="#405cf0"/>
            </linearGradient>
            <clipPath id="fwClip">
              <path d="M88 48C82 33 68 21 46 21C21 21 9 36 9 53C9 72 26 82 48 82C68 82 81 71 89 58C91 54 90 51 88 48Z"/>
            </clipPath>
          </defs>
          <path d="M78 47C89 46 98 35 108 30C116 27 118 36 111 45C106 51 103 52 103 53C105 55 112 58 115 64C117 71 109 73 101 68C93 63 86 60 78 60Z" fill="#405cf0"/>
          <path d="M52 26C58 13 71 12 72 20C73 25 67 29 64 31Z" fill="#4866f8"/>
          <g clip-path="url(#fwClip)">
            <path d="M88 48C82 33 68 21 46 21C21 21 9 36 9 53C9 72 26 82 48 82C68 82 81 71 89 58C91 54 90 51 88 48Z" fill="url(#fwBody)"/>
            <path d="M7 59C15 65 27 65 39 63C56 61 72 65 86 62C84 88 15 89 7 59Z" fill="#fafcff"/>
          </g>
          <ellipse cx="42.5" cy="39.5" rx="6.5" ry="2.9" transform="rotate(-12 42.5 39.5)" fill="#ffffff"/>
          <ellipse cx="28" cy="49.8" rx="5.2" ry="5.5" fill="#16204c"/>
          <circle cx="27" cy="48.2" r="2" fill="#ffffff"/>
          <path d="M47 60C56 58 65 65 64 72C62 78 50 75 45 67C44 63 45 61 47 60Z" fill="#4664f6"/>
        </svg>
        <span>提示词整理</span>
      </div>
      <div class="topbar-right">
        <div class="theme-picker" title="随时切换 6 套蓝白风格（自动同步到桌面窗与工作台）">
          <span class="theme-swatches" aria-hidden="true">
            <span class="theme-swatch-dot" id="themeDotPrimary" style="background:#0284C7;"></span>
            <span class="theme-swatch-dot" id="themeDotAccent" style="background:#06B6D4;"></span>
          </span>
          <select id="themeSelect" class="theme-select" aria-label="切换蓝白风格">
            <option value="glacier">#03 冰川微光</option>
            <option value="porcelain">#11 景德青花</option>
            <option value="morandi">#12 雾霾蓝白</option>
            <option value="indigo">#14 靛染蓝布</option>
            <option value="mint">#17 薄荷海风</option>
            <option value="arctic">#19 极光冰蓝</option>
          </select>
        </div>
        <div class="status-wrap">
          <span class="status-dot" id="statusDot"></span>
          <span class="status-text" id="statusText">初始化</span>
        </div>
      </div>
    </header>

    <div class="control-strip">
      <div class="mode-group" role="group" aria-label="整理档位">
        <button type="button" class="mode-pill" data-mode="light">轻度</button>
        <button type="button" class="mode-pill active" data-mode="standard">标准</button>
        <button type="button" class="mode-pill" data-mode="deep">深度</button>
      </div>
      <select id="modelSelect" aria-label="预处理模型"></select>
    </div>

    <section class="sheet">
      <div class="sheet-head">
        <label class="sheet-label" for="rawInput">原始口述</label>
        <span class="mono-meta" id="rawCount">0 字</span>
      </div>
      <textarea id="rawInput" placeholder="粘贴或口述原始需求"></textarea>
      <div class="action-bar">
        <div class="action-group">
          <button type="button" class="btn btn-primary" id="optimizeBtn">
            <svg class="icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
              <line x1="4" y1="6" x2="14" y2="6"/><line x1="4" y1="12" x2="20" y2="12"/><line x1="4" y1="18" x2="12" y2="18"/><polyline points="17 15 20 18 17 21"/>
            </svg>
            <span id="optimizeBtnLabel">整理提示词</span>
            <span class="kbd">Ctrl ↵</span>
          </button>
          <button type="button" class="btn" id="sendBuiltinBtn" title="使用 Antigravity 内置模型整理">
            <svg class="icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
              <polyline points="4 17 10 11 4 5"/><line x1="12" y1="19" x2="20" y2="19"/>
            </svg>
            <span>交内置模型</span>
          </button>
        </div>
        <button type="button" class="btn btn-ghost" id="clearBtn">清空</button>
      </div>
    </section>

    <section class="sheet sheet-result hidden" id="previewCard">
      <div class="sheet-head">
        <label class="sheet-label" for="optOutput">整理结果</label>
        <span class="mono-meta" id="optMeta"></span>
      </div>
      <textarea id="optOutput" placeholder="整理后的提示词"></textarea>
      <div class="action-bar">
        <button type="button" class="btn btn-primary" id="sendChatBtn">
          <svg class="icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
            <line x1="12" y1="19" x2="12" y2="5"/><polyline points="5 12 12 5 19 12"/>
          </svg>
          <span>发送到当前对话</span>
        </button>
        <div class="action-group">
          <button type="button" class="btn btn-ghost" id="savePromptFromOptBtn">
            <svg class="icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
              <path d="M19 21l-7-5-7 5V5a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2z"/>
            </svg>
            <span>存为常用</span>
          </button>
          <button type="button" class="btn btn-ghost" id="attachCtxBtn">
            <svg class="icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
              <path d="M21.44 11.05l-9.19 9.19a6 6 0 0 1-8.49-8.49l9.19-9.19a4 4 0 0 1 5.66 5.66l-9.2 9.19a2 2 0 0 1-2.83-2.83l8.49-8.48"/>
            </svg>
            <span>附为上下文</span>
          </button>
          <button type="button" class="btn btn-ghost" id="copyBtn">
            <svg class="icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
              <rect x="9" y="9" width="13" height="13" rx="2" ry="2"/><path d="M5 15H4a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h9a2 2 0 0 1 2 2v1"/>
            </svg>
            <span id="copyBtnLabel">复制</span>
          </button>
        </div>
      </div>

      <div class="notes-section hidden" id="summaryBox">
        <div class="notes-title">改动说明</div>
        <ul class="notes-list" id="summaryList"></ul>
      </div>

      <div class="questions-section hidden" id="questionsBox">
        <div class="notes-title">待确认</div>
        <ul class="notes-list" id="questionsList"></ul>
      </div>
    </section>

    <div class="history-wrap">
      <button type="button" class="history-toggle" id="promptsToggle" aria-expanded="false">
        <span class="history-toggle-left">
          <svg class="icon chevron" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
            <polyline points="6 9 12 15 18 9"/>
          </svg>
          <span>常用提示词</span>
        </span>
        <span class="mono-meta" id="promptsCount">0</span>
      </button>
      <div class="prompts-drawer hidden" id="promptsDrawer">
        <div class="prompts-toolbar">
          <input type="text" class="field-input" id="promptSearch" placeholder="搜索常用提示词..." />
          <button type="button" class="btn btn-xs" id="newPromptToggleBtn">+ 新建</button>
        </div>
        <div class="prompt-editor hidden" id="promptEditor">
          <div class="prompt-editor-row">
            <input type="text" class="field-input" id="promptTitleInput" placeholder="名称（留空自动取首行）" />
            <input type="text" class="field-input" id="promptCatInput" placeholder="分类" value="通用" style="max-width:86px;" />
          </div>
          <textarea id="promptContentInput" placeholder="输入自定义常用提示词内容..."></textarea>
          <div class="action-bar">
            <label class="pin-label">
              <input type="checkbox" id="promptPinnedInput" />
              <span>置顶</span>
            </label>
            <div class="action-group">
              <button type="button" class="btn btn-ghost btn-xs" id="cancelPromptEditBtn">取消</button>
              <button type="button" class="btn btn-primary btn-xs" id="savePromptEditBtn">保存</button>
            </div>
          </div>
        </div>
        <div class="history-list" id="promptsList"></div>
      </div>
    </div>

    <div class="history-wrap">
      <button type="button" class="history-toggle" id="historyToggle" aria-expanded="false">
        <span class="history-toggle-left">
          <svg class="icon chevron" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
            <polyline points="6 9 12 15 18 9"/>
          </svg>
          <span>历史草稿</span>
        </span>
        <span class="mono-meta" id="historyCount">0</span>
      </button>
      <div class="history-list hidden" id="historyList"></div>
    </div>
  </div>

  <script type="module">${jsBundle}</script>
</body>
</html>
`;

fs.mkdirSync(OUT_DIR, { recursive: true });
fs.writeFileSync(OUT_HTML, html, 'utf8');
console.log(`Built unslopped MCP App HTML: ${OUT_HTML} (${Buffer.byteLength(html, 'utf8')} bytes)`);
