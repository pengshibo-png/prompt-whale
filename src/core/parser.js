function extractTag(raw, tagName) {
  const regex = new RegExp(`<${tagName}>([\\s\\S]*?)<\\/${tagName}>`, 'i');
  const match = raw.match(regex);
  return match ? match[1].trim() : null;
}

function parseBulletLines(block) {
  if (!block || !block.trim()) return [];
  return block
    .split(/\r?\n/)
    .map((line) => line.trim())
    .filter((line) => line.length > 0 && line !== '无' && line !== '暂无' && line.toLowerCase() !== 'none')
    .map((line) => line.replace(/^[-*•]\s*/, '').trim())
    .filter(Boolean);
}

function stripAccidentalOuterFence(text) {
  if (!text) return '';
  const trimmed = text.trim();
  const fenceMatch = trimmed.match(/^```(?:markdown|md|text|prompt)?\r?\n([\s\S]*?)\r?\n```$/i);
  if (fenceMatch && !fenceMatch[1].includes('```')) {
    return fenceMatch[1].trim();
  }
  return trimmed;
}

/**
 * Parses XML-delimited optimizer LLM output with graceful fallback if tags are missing/partial.
 */
export function parseOptimizerOutput(rawOutput) {
  if (!rawOutput || typeof rawOutput !== 'string') {
    return {
      optimizedPrompt: '',
      summary: [],
      openQuestions: [],
    };
  }

  const extractedPrompt = extractTag(rawOutput, 'optimized_prompt');
  const extractedSummary = extractTag(rawOutput, 'summary');
  const extractedQuestions = extractTag(rawOutput, 'open_questions');

  if (extractedPrompt !== null) {
    return {
      optimizedPrompt: stripAccidentalOuterFence(extractedPrompt),
      summary: parseBulletLines(extractedSummary || ''),
      openQuestions: parseBulletLines(extractedQuestions || ''),
    };
  }

  // Fallback if model omitted tags: strip any trailing <summary>/<open_questions> if partially present
  const cleaned = rawOutput
    .replace(/<summary>[\s\S]*$/i, '')
    .replace(/^<optimized_prompt>/i, '')
    .trim();

  return {
    optimizedPrompt: stripAccidentalOuterFence(cleaned),
    summary: parseBulletLines(extractedSummary || ''),
    openQuestions: parseBulletLines(extractedQuestions || ''),
  };
}
