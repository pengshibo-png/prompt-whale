#!/usr/bin/env node
import fs from 'node:fs';
import { optimizePrompt } from '../core/optimizer.js';

function parseArgs(argv) {
  const args = { mode: 'standard', model: '', targetApp: '', json: false, textParts: [] };
  for (let i = 0; i < argv.length; i++) {
    const a = argv[i];
    if (a === '--mode' || a === '-m') {
      args.mode = argv[++i] || 'standard';
    } else if (a === '--model') {
      args.model = argv[++i] || '';
    } else if (a === '--app') {
      args.targetApp = argv[++i] || '';
    } else if (a === '--json') {
      args.json = true;
    } else {
      args.textParts.push(a);
    }
  }
  return args;
}

async function main() {
  const args = parseArgs(process.argv.slice(2));
  let input = args.textParts.join(' ').trim();

  if (!input && !process.stdin.isTTY) {
    input = fs.readFileSync(0, 'utf8').trim();
  }

  if (!input) {
    console.error('用法: node src/cli/cli.js [--mode light|standard|deep] [--model <id>] [--json] "口述提示词..."');
    process.exit(1);
  }

  const res = await optimizePrompt(input, {
    mode: args.mode,
    model: args.model || undefined,
    targetApp: args.targetApp || undefined,
  });

  if (args.json) {
    console.log(JSON.stringify(res, null, 2));
  } else {
    console.log(res.optimizedPrompt);
    if (res.summary.length > 0) {
      console.error(`\n[整理摘要 · ${res.latencyMs}ms · ${res.model}]`);
      for (const s of res.summary) console.error(`  • ${s}`);
    }
    if (res.openQuestions.length > 0) {
      console.error('\n[待确认缺口]');
      for (const q of res.openQuestions) console.error(`  ? ${q}`);
    }
  }
}

main().catch((err) => {
  console.error('[prompt-optimizer error]', err.message);
  process.exit(1);
});
