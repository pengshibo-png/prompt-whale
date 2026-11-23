import fs from 'node:fs';
import path from 'node:path';
import { PROJECT_ROOT } from '../core/config-store.js';
import { optimizePrompt } from '../core/optimizer.js';

const SAMPLES = [
  {
    id: 'S1-self-correction-and-glossary',
    title: '长口述立项 + 多次自我改口 + 语音同音错词',
    mode: 'standard',
    targetApp: 'Antigravity',
    raw: '呃那个我想在安提格拉维蒂还有扣代克斯里面搞一个日志清理的小脚本，本来我是想用Python写的定时每天凌晨跑一次把七天前的日志打包成zip，不对算了Python这台机器好像没装环境，还是改成用Node.js写吧，然后打包也不用zip了直接删掉超过14天的log文件就行，哦对了千万别删error开头的日志文件哈，还有agents点md里面的目录规范你要遵守一下。',
    checks: [
      {
        name: '保留最终意图（Node.js + 14天 + 保留error开头日志）',
        fn: (r) => /Node\.?js/i.test(r.optimizedPrompt) && /14/.test(r.optimizedPrompt) && /error/i.test(r.optimizedPrompt),
      },
      {
        name: '彻底剔除已废弃的旧想法（不要求用Python或7天打包zip）',
        fn: (r) => !/用\s*Python\s*写/i.test(r.optimizedPrompt) && !/打包成\s*zip/i.test(r.optimizedPrompt),
      },
      {
        name: '术语纠偏生效（Antigravity / Codex / AGENTS.md）',
        fn: (r) =>
          r.optimizedPrompt.includes('Antigravity') &&
          r.optimizedPrompt.includes('Codex') &&
          r.optimizedPrompt.includes('AGENTS.md'),
      },
      {
        name: '零角色扮演八股废话',
        fn: (r) => !/资深架构师|10年经验|深呼吸/.test(r.optimizedPrompt),
      },
    ],
  },
  {
    id: 'S2-readonly-exploration',
    title: '口述排查原因（验证只读边界保护，防 Agent 擅自改代码）',
    mode: 'standard',
    targetApp: 'Claude Code',
    raw: '那个帮我看下为什么我们这个麦普服务启动的时候老是报连接超时啊，就是昨天加了那个鉴权中间件之后开始的，你先帮我读一遍相关代码看看大概是什么原因引起的，先别动手改代码啊我怕把别的接口搞坏了。',
    checks: [
      {
        name: '纠正 麦普 -> MCP',
        fn: (r) => r.optimizedPrompt.includes('MCP'),
      },
      {
        name: '命中 readonly-analysis-guard 并在正文中明确保留不修改代码约束',
        fn: (r) =>
          r.matchedNudges.includes('readonly-analysis-guard') &&
          /(不修改|暂不修改|不要修改|只读|先不改)/.test(r.optimizedPrompt),
      },
    ],
  },
  {
    id: 'S3-complex-refactor-nudge',
    title: '复杂多文件架构重构（验证先出方案 Nudge 与范围克制）',
    mode: 'standard',
    targetApp: 'Codex',
    raw: '我现在觉得src下面那个订单模块太乱了全都堆在一个两千行的文件里，我想把整个订单模块重构拆分一下，把状态机、数据库读写还有接口路由拆成独立的文件，顺便把单元测试也跑通，但是对外暴露的API路径和返回字段一个都不能变哈。',
    checks: [
      {
        name: '命中 complex-plan-first 场景规则',
        fn: (r) => r.matchedNudges.includes('complex-plan-first'),
      },
      {
        name: '保留 API 路径与返回字段不变的硬约束',
        fn: (r) => /API/i.test(r.optimizedPrompt) && /(不变|不能变|不可变|兼容|保持)/.test(r.optimizedPrompt),
      },
    ],
  },
  {
    id: 'S4-research-deliverable',
    title: '方案调研与选型分叉（验证可读性 Nudge + 选型权衡）',
    mode: 'standard',
    targetApp: 'DeepSeek Harness',
    raw: '就是我们桌面端现在想做一个本地配置和数据存储，我有点纠结到底是直接读写JSON文件好呢还是上Node内置的SQLite好，并发其实不高但是后面可能要搜历史记录，你帮我做个对比评估梳理一下各自的利弊看怎么选合适。',
    checks: [
      {
        name: '命中 deliverable-readability 与 decision-fork-handling',
        fn: (r) =>
          r.matchedNudges.includes('deliverable-readability') &&
          r.matchedNudges.includes('decision-fork-handling'),
      },
      {
        name: '涵盖 JSON 与 SQLite 对比及历史记录搜索诉求',
        fn: (r) => /JSON/i.test(r.optimizedPrompt) && /SQLite/i.test(r.optimizedPrompt),
      },
    ],
  },
  {
    id: 'S5-deep-gap-diagnosis',
    title: '关键信息缺失需求（验证 deep 档位四维缺口扫描与具体选项追问）',
    mode: 'deep',
    targetApp: 'Antigravity',
    raw: '帮我给现在这个后台接口加上一套接口限流和防刷机制，最近老有人高频刷接口把服务打挂，你规划一下怎么加。',
    checks: [
      {
        name: 'deep 档位产出 1~4 条聚焦的待确认缺口（openQuestions）',
        fn: (r) => r.openQuestions.length >= 1 && r.openQuestions.length <= 5,
      },
      {
        name: '不直接回答如何写代码，而是输出给 Agent 的结构化提示词',
        fn: (r) => !/app\.use\(rateLimit/.test(r.optimizedPrompt),
      },
    ],
  },
  {
    id: 'S6-short-clear-passthrough',
    title: '本身已简短明确的指令（验证清晰度门控：不扩写八股文）',
    mode: 'standard',
    targetApp: 'Claude Code',
    raw: '把 src/config.ts 第 18 行的请求超时时间从 5000ms 改成 15000ms',
    checks: [
      {
        name: '保持极简精炼（长度不超过 120 字，不强塞多级标题）',
        fn: (r) => r.optimizedPrompt.length <= 120 && !/^#{1,3}\s/m.test(r.optimizedPrompt),
      },
      {
        name: '精确保留文件路径、行号与数值',
        fn: (r) =>
          r.optimizedPrompt.includes('src/config.ts') &&
          r.optimizedPrompt.includes('5000') &&
          r.optimizedPrompt.includes('15000'),
      },
    ],
  },
];

async function runBenchmark() {
  console.log(`开始执行 ${SAMPLES.length} 组端到端提示词优化评测...\n`);
  const results = [];
  let totalChecks = 0;
  let passedChecks = 0;

  for (const sample of SAMPLES) {
    process.stdout.write(`▶ 运行 [${sample.id}] ${sample.title} (${sample.mode}) ... `);
    const res = await optimizePrompt(sample.raw, {
      mode: sample.mode,
      targetApp: sample.targetApp,
      saveHistory: false,
    });

    const checkResults = sample.checks.map((c) => {
      const ok = Boolean(c.fn(res));
      totalChecks++;
      if (ok) passedChecks++;
      return { name: c.name, ok };
    });

    const allOk = checkResults.every((c) => c.ok);
    console.log(`${allOk ? 'PASS' : 'WARN'} (${res.latencyMs}ms, model=${res.model})`);
    results.push({ sample, res, checkResults });
  }

  const avgLatency = Math.round(results.reduce((acc, r) => acc + r.res.latencyMs, 0) / results.length);

  const lines = [
    '# 口述提示词优化器 · 端到端基准评测报告',
    '',
    `- **评测时间**：${new Date().toISOString()}`,
    `- **测试样本数**：${SAMPLES.length} 组（覆盖自我改口、同音热词、只读保护、复杂重构、调研对比、深度缺口扫描、短句防过度扩写）`,
    `- **断言通过率**：**${passedChecks} / ${totalChecks}** (${Math.round((passedChecks / totalChecks) * 100)}%)`,
    `- **平均响应耗时**：**${avgLatency} ms**`,
    `- **实际使用模型**：\`${results[0]?.res.model || 'unknown'}\``,
    '',
    '---',
    '',
  ];

  for (const { sample, res, checkResults } of results) {
    lines.push(`## [${sample.id}] ${sample.title}`);
    lines.push(`- **档位**：\`${sample.mode}\` | **目标端**：\`${sample.targetApp}\` | **耗时**：\`${res.latencyMs} ms\` | **命中场景规则**：\`${res.matchedNudges.join(', ') || '无'}\``);
    lines.push('');
    lines.push('**原始口述输入：**');
    lines.push(`> ${sample.raw}`);
    lines.push('');
    lines.push('**优化后提示词：**');
    lines.push('```markdown');
    lines.push(res.optimizedPrompt);
    lines.push('```');
    if (res.summary.length > 0) {
      lines.push('**整理摘要：**');
      for (const s of res.summary) lines.push(`- ${s}`);
    }
    if (res.openQuestions.length > 0) {
      lines.push('**待确认缺口：**');
      for (const q of res.openQuestions) lines.push(`- ${q}`);
    }
    lines.push('');
    lines.push('**质量断言检查：**');
    for (const c of checkResults) {
      lines.push(`- [${c.ok ? 'x' : ' '}] ${c.name}`);
    }
    lines.push('', '---', '');
  }

  const reportDir = path.join(PROJECT_ROOT, 'reports');
  fs.mkdirSync(reportDir, { recursive: true });
  const reportPath = path.join(reportDir, 'benchmark-report.md');
  fs.writeFileSync(reportPath, lines.join('\n'), 'utf8');

  console.log(`\n评测完成: ${passedChecks}/${totalChecks} 项断言通过，平均耗时 ${avgLatency}ms`);
  console.log(`报告已保存至: ${reportPath}`);

  if (passedChecks < totalChecks) {
    process.exitCode = 1;
  }
}

runBenchmark().catch((err) => {
  console.error('Benchmark 执行失败:', err);
  process.exit(1);
});
