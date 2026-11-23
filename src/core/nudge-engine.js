import fs from 'node:fs';
import path from 'node:path';
import { NUDGES_DIR } from './config-store.js';

const VALID_MODES = new Set(['light', 'standard', 'deep']);
const VALID_FLAGS = new Set(['i', 'm', 's', 'u']);

function compileFlags(flags) {
  if (!Array.isArray(flags)) return '';
  const unique = new Set();
  for (const f of flags) {
    if (VALID_FLAGS.has(f)) unique.add(f);
    if (f === 'ignorecase') unique.add('i');
    if (f === 'multiline') unique.add('m');
    if (f === 'dotall') unique.add('s');
  }
  return [...unique].join('');
}

/**
 * Validates a declarative nudge JSON rule (modeled on severity1/claude-code-prompt-improver rules.py).
 * Returns an array of validation error strings (empty = valid).
 */
export function validateNudgeRule(row, seenIds = new Set()) {
  const errors = [];
  if (!row || typeof row !== 'object' || Array.isArray(row)) {
    return ['rule must be a JSON object'];
  }

  if (!row.id || typeof row.id !== 'string') {
    errors.push("missing or non-string 'id'");
  } else if (seenIds.has(row.id)) {
    errors.push(`duplicate id '${row.id}'`);
  }

  if (!row.nudge || typeof row.nudge !== 'string') {
    errors.push("missing or non-string 'nudge'");
  }

  if (row.modes !== undefined) {
    if (!Array.isArray(row.modes) || row.modes.some((m) => !VALID_MODES.has(m))) {
      errors.push("'modes' must be an array of 'light' | 'standard' | 'deep'");
    }
  }

  const criteria = row.criteria;
  if (criteria !== undefined) {
    if (!criteria || typeof criteria !== 'object' || Array.isArray(criteria)) {
      errors.push("'criteria' must be an object");
    } else {
      const flags = compileFlags(criteria.flags);
      for (const field of ['match', 'exclude']) {
        if (criteria[field] !== undefined) {
          if (!Array.isArray(criteria[field])) {
            errors.push(`'criteria.${field}' must be an array of regex strings`);
          } else {
            for (const pattern of criteria[field]) {
              try {
                new RegExp(pattern, flags);
              } catch (err) {
                errors.push(`invalid ${field} regex '${pattern}': ${err.message}`);
              }
            }
          }
        }
      }
    }
  }

  return errors;
}

/**
 * Loads all valid nudge rules from nudgesDir. Invalid files/rows are isolated and skipped.
 */
export function loadNudgeRules(nudgesDir = NUDGES_DIR) {
  const rules = [];
  const skipped = [];
  const seenIds = new Set();

  if (!fs.existsSync(nudgesDir)) {
    return { rules, skipped };
  }

  let entries = [];
  try {
    entries = fs
      .readdirSync(nudgesDir)
      .filter((name) => name.endsWith('.json'))
      .sort();
  } catch (err) {
    return { rules, skipped: [{ file: nudgesDir, error: err.message }] };
  }

  for (const fileName of entries) {
    const fullPath = path.join(nudgesDir, fileName);
    let parsed;
    try {
      parsed = JSON.parse(fs.readFileSync(fullPath, 'utf8'));
    } catch (err) {
      skipped.push({ file: fileName, error: `JSON parse failed: ${err.message}` });
      continue;
    }

    const rows = Array.isArray(parsed) ? parsed : [parsed];
    for (const row of rows) {
      const errors = validateNudgeRule(row, seenIds);
      if (errors.length > 0) {
        skipped.push({ file: fileName, id: row?.id || '<unknown>', error: errors.join('; ') });
        continue;
      }
      seenIds.add(row.id);
      const flags = compileFlags(row.criteria?.flags);
      rules.push({
        ...row,
        enabled: row.enabled !== false,
        priority: typeof row.priority === 'number' ? row.priority : 100,
        _compiledMatch: (row.criteria?.match || []).map((p) => new RegExp(p, flags)),
        _compiledExclude: (row.criteria?.exclude || []).map((p) => new RegExp(p, flags)),
      });
    }
  }

  rules.sort((a, b) => a.priority - b.priority);
  return { rules, skipped };
}

/**
 * Evaluates prompt text against loaded nudge rules with per-rule fault isolation.
 */
export function evaluateNudges(text, { mode = 'standard', nudgesDir = NUDGES_DIR, rulesOverride = null } = {}) {
  if (!text || typeof text !== 'string' || !text.trim()) {
    return { matchedIds: [], matchedRules: [], mergedGuidance: '' };
  }

  const rules = rulesOverride || loadNudgeRules(nudgesDir).rules;
  const matched = [];

  for (const rule of rules) {
    try {
      if (rule.enabled === false) continue;
      if (Array.isArray(rule.modes) && !rule.modes.includes(mode)) continue;

      const matchRes = rule._compiledMatch || [];
      const excludeRes = rule._compiledExclude || [];

      if (matchRes.length > 0 && !matchRes.some((re) => re.test(text))) {
        continue;
      }
      if (excludeRes.length > 0 && excludeRes.some((re) => re.test(text))) {
        continue;
      }

      matched.push({
        id: rule.id,
        priority: rule.priority ?? 100,
        description: rule.description || '',
        nudge: rule.nudge,
      });
    } catch {
      // Fault-isolated: one broken rule never suppresses others
      continue;
    }
  }

  matched.sort((a, b) => a.priority - b.priority);

  return {
    matchedIds: matched.map((m) => m.id),
    matchedRules: matched,
    mergedGuidance: matched.map((m, idx) => `${idx + 1}. [${m.id}] ${m.nudge}`).join('\n'),
  };
}
