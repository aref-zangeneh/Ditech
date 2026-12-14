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
 * Formats any numeric price value with Persian digits (fa-IR) regardless of input/keyboard digits.
 * Non-price numbers elsewhere in the site intentionally preserve their original (Persian or English) digits.
 */
export function formatPrice(value) {
  const num = Number(value);
  if (!Number.isFinite(num)) return "۰";
  return Math.round(num).toLocaleString("fa-IR");
}
