/**
 * Formats any numeric price value with Persian digits (fa-IR) regardless of input/keyboard digits.
 * Non-price numbers elsewhere in the site intentionally preserve their original (Persian or English) digits.
 */
export function formatPrice(value) {
  const num = Number(value);
  if (!Number.isFinite(num)) return "۰";
  return Math.round(num).toLocaleString("fa-IR");
}
