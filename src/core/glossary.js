import fs from 'node:fs';
import { GLOSSARY_PATH } from './config-store.js';

function escapeRegex(str) {
  return str.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

function isAsciiWord(str) {
  return /^[A-Za-z0-9_.\s-]+$/.test(str);
}

export function loadGlossary(glossaryPath = GLOSSARY_PATH) {
  try {
    if (!fs.existsSync(glossaryPath)) return [];
    const raw = JSON.parse(fs.readFileSync(glossaryPath, 'utf8'));
    return Array.isArray(raw?.terms) ? raw.terms : [];
  } catch {
    return [];
  }
}

export function saveGlossary(terms, glossaryPath = GLOSSARY_PATH) {
  const payload = {
    description: '个人与技术领域口述同音错词纠偏词表（variants 为常见语音误识词，canonical 为标准写法）',
    terms,
  };
  fs.writeFileSync(glossaryPath, JSON.stringify(payload, null, 2) + '\n', 'utf8');
  return payload;
}

/**
 * Applies high-confidence glossary variant replacements and builds compact LLM hints.
 */
export function applyGlossary(rawText, terms = loadGlossary()) {
  if (!rawText || typeof rawText !== 'string' || !Array.isArray(terms) || terms.length === 0) {
    return { text: rawText || '', applied: [], allCanonicals: [] };
  }

  let current = rawText;
  const applied = [];
  const allCanonicals = [];

  for (const item of terms) {
    const canonical = item?.canonical?.trim();
    const variants = Array.isArray(item?.variants) ? item.variants : [];
    if (!canonical) continue;
    allCanonicals.push(canonical);

    // Sort longer variants first so partial substrings don't shadow longer matches
    const sortedVariants = [...variants]
      .map((v) => String(v || '').trim())
      .filter((v) => v && v.toLowerCase() !== canonical.toLowerCase())
      .sort((a, b) => b.length - a.length);

    for (const variant of sortedVariants) {
      // Short ambiguous 2-char Chinese words like "安提" shouldn't blindly replace inside unrelated words unless standalone/contextual;
      // keep deterministic replacement for variants >= 3 chars or multi-token ASCII, while passing all canonicals as LLM hints.
      const safeDirect = isAsciiWord(variant) ? variant.length >= 3 : variant.length >= 2;
      if (!safeDirect) continue;

      const pattern = isAsciiWord(variant)
        ? new RegExp(`(?<![A-Za-z0-9_])${escapeRegex(variant)}(?![A-Za-z0-9_])`, 'gi')
        : new RegExp(escapeRegex(variant), 'gi');

      if (pattern.test(current)) {
        current = current.replace(pattern, canonical);
        applied.push({ from: variant, to: canonical });
      }
    }
  }

  return {
    text: current,
    applied,
    allCanonicals,
  };
}
