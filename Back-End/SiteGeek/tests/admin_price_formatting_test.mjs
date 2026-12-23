import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const decimalTpl = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Shared/EditorTemplates/Decimal.cshtml"),
  "utf8"
);
const decimalNullTpl = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Shared/EditorTemplates/DecimalNullable.cshtml"),
  "utf8"
);
const doubleTpl = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Shared/EditorTemplates/Double.cshtml"),
  "utf8"
);
const adminScripts = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Shared/_AdminScripts.cshtml"),
  "utf8"
);
const productList = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Product/List.cshtml"),
  "utf8"
);
const combinationsView = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Product/_CreateOrUpdate.ProductAttributes.Combinations.cshtml"),
  "utf8"
);

console.log("=== Admin Panel 3-Digit Price Formatting Test ===");

// 1. All Kendo NumericTextBox decimal/double templates use #,##0.#### thousands grouping
for (const [name, src] of [
  ["Decimal.cshtml", decimalTpl],
  ["DecimalNullable.cshtml", decimalNullTpl],
  ["Double.cshtml", doubleTpl],
]) {
  assert.match(src, /#,##0\.####/, `${name} must use #,##0.#### format for 3-digit grouping`);
  assert.doesNotMatch(src, /"#\.####/, `${name} must not omit thousands separator`);
}

// 2. Global JS helper formatDaitechNumber exists in _AdminScripts.cshtml
assert.match(adminScripts, /window\.formatDaitechNumber\s*=\s*function/, "_AdminScripts.cshtml must define window.formatDaitechNumber");
assert.match(adminScripts, /toLocaleString\('en-US'/, "formatDaitechNumber must format with 3-digit comma separators");

// 3. Product List & Combinations renderers format price columns with formatDaitechNumber
assert.match(productList, /window\.formatDaitechNumber\(data\)/, "Product/List.cshtml renderColumnPrice must use window.formatDaitechNumber");
assert.match(combinationsView, /window\.formatDaitechNumber\(data\)/, "Combinations view must format prices with window.formatDaitechNumber");
assert.doesNotMatch(combinationsView, /\.toFixed\(2\)/, "Combinations view must not output raw ungrouped .toFixed(2) prices");

console.log("[PASS] 1. Kendo Decimal/DecimalNullable/Double EditorTemplates use #,##0.#### 3-digit grouping");
console.log("[PASS] 2. Global window.formatDaitechNumber helper registered in _AdminScripts.cshtml");
console.log("[PASS] 3. Product List & Attribute Combinations price columns render clean 3-digit grouped values");
console.log("=== ALL ADMIN 3-DIGIT PRICE FORMATTING CHECKS PASSED ===");
