import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';

const root = path.resolve(import.meta.dirname, '..');
const layoutPath = path.join(root, 'src/7.Presentation/Presentation/Areas/Admin/Views/Shared/_AdminLayout.cshtml');
const layout = fs.readFileSync(layoutPath, 'utf8');

// 1. Must NOT use static server ConvertToUserTimeAsync(DateTime.Now) for footer clock
assert.ok(!layout.includes('var tehranNow = await dateTimeHelper.ConvertToUserTimeAsync(DateTime.Now);'), 'Footer must not rely on server-side ConvertToUserTimeAsync(DateTime.Now)');

// 2. Must render live client-side clock element using browser local system time
assert.ok(layout.includes('id="daitech-footer-clock"'), 'Footer must contain #daitech-footer-clock element');
assert.ok(layout.includes('new Date()'), 'Footer clock must read local browser system time via new Date()');
assert.ok(layout.includes("Intl.DateTimeFormat('en-US-u-ca-persian'"), 'Footer clock must format Persian Jalali date client-side');
assert.ok(layout.includes('setInterval(updateFooterClock, 1000)'), 'Footer clock must update live every second');

// 3. Footer column alignment balanced (right / center / left)
assert.match(layout, /text-md-right text-center/, 'Footer first column must align right in RTL desktop view');
assert.match(layout, /text-md-left text-center/, 'Footer last column must align left in RTL desktop view');

// 4. Functional unit check of Persian Jalali formatting with Intl
const sample = new Date('2026-12-23T10:27:14Z');
const jalaliFmt = new Intl.DateTimeFormat('en-US-u-ca-persian', { year: 'numeric', month: '2-digit', day: '2-digit' });
const parts = jalaliFmt.formatToParts(sample);
const y = parts.find((p) => p.type === 'year')?.value;
const m = parts.find((p) => p.type === 'month')?.value;
const d = parts.find((p) => p.type === 'day')?.value;
assert.ok(y && m && d, 'Intl Persian calendar parts must be valid');

console.log(`✅ admin_footer_clock_test passed (sample Jalali: ${y}/${m}/${d})`);
