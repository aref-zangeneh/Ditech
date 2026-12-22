import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const jsonFa = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/App_Data/Localization/daitech-admin-fa.json"),
  "utf8"
);
const xmlFa = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/App_Data/Localization/fa-IR.sitegeekres.xml"),
  "utf8"
);
const adminCss = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/wwwroot/css/admin/daitech-rtl.css"),
  "utf8"
);

console.log("=== Admin Product Inventory LowStockActivity & Minimalist Form UI Test ===");

// 1. No 'هیچ‌کام' or 'هیچکام' typo in localization files; proper 'هیچ‌کدام' is present
assert.doesNotMatch(jsonFa, /هیچ‌?کام/, "daitech-admin-fa.json must not contain the typo هیچ‌کام");
assert.doesNotMatch(xmlFa, /هیچ‌?کام/, "fa-IR.sitegeekres.xml must not contain the typo هیچ‌کام");
assert.match(
  jsonFa,
  /"enums\.domain\.entities\.catalog\.enums\.lowstockactivity\.nothing":\s*"هیچ‌کدام"/,
  "daitech-admin-fa.json must map LowStockActivity.Nothing to هیچ‌کدام"
);
assert.match(
  xmlFa,
  /Enums\.SiteGeek\.Domain\.Catalog\.LowStockActivity\.Nothing">\s*<Value>هیچ‌کدام<\/Value>/,
  "fa-IR.sitegeekres.xml must map LowStockActivity.Nothing to هیچ‌کدام"
);

// 2. Minimalist product form & inventory CSS rules exist
assert.match(adminCss, /#product-inventory-area \.form-group\.row/, "daitech-rtl.css must style #product-inventory-area rows");
assert.match(adminCss, /#product-form select\.form-control/, "daitech-rtl.css must style #product-form select controls cleanly");
assert.match(adminCss, /#product-form \.k-widget\.k-numerictextbox/, "daitech-rtl.css must unify Kendo NumericTextBox width/height in #product-form");

console.log("[PASS] 1. Typo 'هیچ‌کام' replaced with 'هیچ‌کدام' across all Persian localization files");
console.log("[PASS] 2. Minimalist #product-form & #product-inventory-area styles present in daitech-rtl.css");
console.log("=== ALL PRODUCT INVENTORY & LOWSTOCK UI CHECKS PASSED ===");
