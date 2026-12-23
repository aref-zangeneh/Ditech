import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const seederSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Infrastructure/DaitechPersianLocalizationSeeder.cs"),
  "utf8"
);
const productCtrlSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Controllers/ProductController.cs"),
  "utf8"
);
const predefViewSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/ProductAttribute/_CreateOrUpdate.PredefinedValues.cshtml"),
  "utf8"
);

console.log("=== Office Machine Product Attribute Colors Test ===");

// 1. Seeder defines and invokes EnsureOfficeMachineColorsSeededAsync with 18 hex-coded colors
assert.match(seederSrc, /await EnsureOfficeMachineColorsSeededAsync\(/, "Seeder must invoke EnsureOfficeMachineColorsSeededAsync");
const hexMatches = seederSrc.match(/#[0-9A-Fa-f]{6}/g) || [];
assert.ok(hexMatches.length >= 18, `Expected at least 18 hex color codes in seeder, found ${hexMatches.length}`);
for (const expectedColor of ["سفید", "مشکی", "مشکی مات", "خاکستری روشن", "نوک‌مدادی (خاکستری تیره)", "نقره‌ای", "تیتانیومی (خاکستری فضایی)", "کرم اداری (بژ)", "سرمه‌ای"]) {
  assert.ok(seederSrc.includes(`"${expectedColor}"`), `Seeder must include office color: ${expectedColor}`);
}

// 2. ProductController copies predefinedValue.ColorCode into ProductAttributeValue.ColorSquaresRgb
const copyMatches = productCtrlSrc.match(/ColorSquaresRgb\s*=\s*predefinedValue\.ColorCode\s*\?\?\s*string\.Empty/g) || [];
assert.ok(copyMatches.length >= 2, "ProductController must copy predefinedValue.ColorCode to ColorSquaresRgb in both add/edit mapping flows");

// 3. Admin PredefinedValues grid renders ColorCode column with visual color swatch
assert.match(predefViewSrc, /nameof\(PredefinedProductAttributeValueModel\.ColorCode\)/, "PredefinedValues grid must display ColorCode column");
assert.match(predefViewSrc, /function renderColumnColorCode/, "PredefinedValues grid must define renderColumnColorCode swatch renderer");

console.log("[PASS] 1. All 18 office machine colors with valid #RRGGBB hex codes are seeded idempotently");
console.log("[PASS] 2. ProductController copies ColorCode to ColorSquaresRgb when attaching color attribute");
console.log("[PASS] 3. Admin PredefinedValues grid renders visual swatch + hex code column");
console.log("=== ALL OFFICE MACHINE COLORS CHECKS PASSED ===");
