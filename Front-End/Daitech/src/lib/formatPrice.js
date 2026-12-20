const PERSIAN_DIGITS = ["۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹"];

/**
 * Converts ASCII digits (0-9) in a string or number to Persian digits (۰-۹).
 * Used for prices, UI counters, countdown timers, and badges per Figma design.
 */
export function toPersianDigits(value) {
  if (value === null || value === undefined) return "";
  return String(value).replace(/\d/g, (d) => PERSIAN_DIGITS[Number(d)]);
}

/**
 * Formats any numeric price value with Persian digits (fa-IR) and clean 3-digit grouping.
 * Storefront prices are displayed in Toman.
 */
export function formatPrice(value) {
  const num = Number(value);
  if (!Number.isFinite(num)) return "۰";
  return Math.round(num).toLocaleString("fa-IR", { useGrouping: true });
}

/**
 * Converts a Toman amount to Rials (× 10) for payment gateways (Shaparak / IPG / BNPL).
 */
export function toRials(tomanValue) {
  const num = Number(tomanValue);
  if (!Number.isFinite(num)) return 0;
  return Math.round(num * 10);
}

/**
 * Formats a Toman amount as Rials (× 10) with clean 3-digit Persian grouping for payment gateways.
 */
export function formatRials(tomanValue) {
  return toRials(tomanValue).toLocaleString("fa-IR", { useGrouping: true });
}
