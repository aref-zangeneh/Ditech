import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const infoViewSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Product/_CreateOrUpdate.Info.cshtml"),
  "utf8"
);
const factorySrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Factories/ProductModelFactory.cs"),
  "utf8"
);

console.log("=== Product Highlight Color Preset + Color Picker Test ===");

// 1. ProductModelFactory fixes Selected check for non-empty ColorCode
assert.match(
  factorySrc,
  /Selected\s*=\s*product != null && !string\.IsNullOrEmpty\(item\.ColorCode\)/,
  "ProductModelFactory must select matching predefined color when ColorCode is non-empty"
);

// 2. _CreateOrUpdate.Info.cshtml binds hidden Color input synced with preset select, native color picker, hex input, and clear button
assert.match(infoViewSrc, /<input type="hidden" id="Color" name="Color"/, "Hidden #Color input must bind model.Color");
assert.match(infoViewSrc, /<select id="ColorPresetSelect"/, "Preset dropdown #ColorPresetSelect must exist");
assert.match(infoViewSrc, /<input type="color"[\s\S]{0,120}id="ColorPickerInput"/, "Native HTML5 color picker #ColorPickerInput must exist");
assert.match(infoViewSrc, /<input type="text"[\s\S]{0,120}id="ColorHexInput"/, "Editable hex input #ColorHexInput must exist");
assert.match(infoViewSrc, /id="ColorClearBtn"/, "Clear button #ColorClearBtn must exist");
assert.match(infoViewSrc, /رنگ سفارشی \(Color Picker\)/, "Custom color option must be available in preset select");

console.log("[PASS] 1. ProductModelFactory selects saved ColorCode accurately");
console.log("[PASS] 2. Product Create/Edit Color field includes preset dropdown + color picker + hex input + clear button");
console.log("=== ALL PRODUCT COLOR PICKER CHECKS PASSED ===");
