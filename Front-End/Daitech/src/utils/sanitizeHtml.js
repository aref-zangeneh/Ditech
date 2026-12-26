/**
 * Lightweight deterministic HTML sanitizer for storefront rich-text fields
 * (product full descriptions, blog bodies, topic pages, brand descriptions, SEO blocks).
 * Strips dangerous executable tags, inline event handlers, and javascript:/data: URIs
 * while preserving safe formatting markup.
 */
const DANGEROUS_BLOCKS_RE =
  /<\s*(script|iframe|object|embed|style|link|meta|base|form|input|button|textarea|select|svg|math)\b[^>]*>[\s\S]*?<\s*\/\s*\1\s*>|<\s*(script|iframe|object|embed|style|link|meta|base|form|input|button|textarea|select|svg|math)\b[^>]*\/?>/gi;

const EVENT_ATTR_RE =
  /\s+on[a-z0-9_-]+\s*=\s*(?:"[^"]*"|'[^']*'|[^\s>]+)/gi;

const DANGEROUS_URI_RE =
  /\b(href|src|action|formaction|xlink:href)\s*=\s*(?:"\s*(?:javascript|vbscript|data\s*:\s*text\/html)[^"]*"|'\s*(?:javascript|vbscript|data\s*:\s*text\/html)[^']*'|(?:javascript|vbscript|data\s*:\s*text\/html)[^\s>]*)/gi;

export function sanitizeHtml(rawHtml) {
  if (!rawHtml || typeof rawHtml !== "string") return "";
  let clean = rawHtml.replace(DANGEROUS_BLOCKS_RE, "");
  clean = clean.replace(EVENT_ATTR_RE, "");
  clean = clean.replace(DANGEROUS_URI_RE, '$1="#"');
  return clean;
}

export default sanitizeHtml;
