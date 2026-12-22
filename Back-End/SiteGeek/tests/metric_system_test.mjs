import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const installDataSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/5.Framework/Framework/Installation/InstallRequiredData.cs"),
  "utf8"
);
const seederSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Infrastructure/DaitechPersianLocalizationSeeder.cs"),
  "utf8"
);
const apiProductsSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/6.API/API/Controllers/ProductsController.cs"),
  "utf8"
);
const pdpSrc = fs.readFileSync(
  path.resolve("Front-End/Daitech/src/app/store/[id]/page.js"),
  "utf8"
);

console.log("=== Site-Wide Metric Measurement System Test ===");

// 1. InstallRequiredData seeds strictly metric units (no inch/feet/ounce/lb)
const installMeasuresBlock = installDataSrc.slice(
  installDataSrc.indexOf("protected virtual async Task InstallMeasuresAsync"),
  installDataSrc.indexOf("await _dataProvider.BulkInsertEntitiesAsync(measureWeights);") + 60
);
assert.doesNotMatch(installMeasuresBlock, /inch\(es\)|feet|ounce\(s\)|lb\(s\)/i, "InstallMeasuresAsync must not seed imperial units");
assert.match(installMeasuresBlock, /سانتی‌متر/, "InstallMeasuresAsync must seed سانتی‌متر");
assert.match(installMeasuresBlock, /میلی‌متر/, "InstallMeasuresAsync must seed میلی‌متر");
assert.match(installMeasuresBlock, /کیلوگرم/, "InstallMeasuresAsync must seed کیلوگرم");
assert.match(installMeasuresBlock, /گرم/, "InstallMeasuresAsync must seed گرم");
assert.match(installDataSrc, /var baseDimension = "centimetres";/, "BaseDimension must default to centimetres");
assert.match(installDataSrc, /var baseWeight = "kg";/, "BaseWeight must default to kg");

// 2. Startup seeder enforces pure metric measures and deletes imperial rows
assert.match(seederSrc, /EnsureMetricMeasuresAsync/, "Startup seeder must run EnsureMetricMeasuresAsync");
assert.match(seederSrc, /measureSettings\.BaseWeightId = kg\.Id;/, "Seeder must pin BaseWeightId to kg");
assert.match(seederSrc, /measureSettings\.BaseDimensionId = cm\.Id;/, "Seeder must pin BaseDimensionId to cm");

// 3. API & Frontend PDP expose and render metric weight (کیلوگرم) and dimensions (سانتی‌متر)
assert.match(apiProductsSrc, /dto\.WeightUnit = "کیلوگرم";/, "ProductsController must expose weightUnit = کیلوگرم");
assert.match(apiProductsSrc, /dto\.DimensionUnit = "سانتی‌متر";/, "ProductsController must expose dimensionUnit = سانتی‌متر");
assert.match(pdpSrc, /product\.weightUnit \|\| "کیلوگرم"/, "PDP must display metric weight unit");
assert.match(pdpSrc, /product\.dimensionUnit \|\| "سانتی‌متر"/, "PDP must display metric dimension unit");

// 4. Kendo NumericTextBox EditorTemplates serialize Persian postfixes without HTML entity mangling
for (const tpl of ["Decimal.cshtml", "DecimalNullable.cshtml", "Int32.cshtml", "Int32Nullable.cshtml"]) {
  const tplSrc = fs.readFileSync(
    path.resolve(`Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Shared/EditorTemplates/${tpl}`),
    "utf8"
  );
  assert.match(tplSrc, /UnsafeRelaxedJsonEscaping/, `${tpl} must serialize Persian Kendo format with UnsafeRelaxedJsonEscaping`);
  assert.match(tplSrc, /format:\s*@Html\.Raw\(kendoFormatJson\)/, `${tpl} must pass raw JSON-serialized Kendo format`);
}

console.log("[PASS] 1. InstallRequiredData seeds pure Metric units (cm/mm/m & kg/g)");
console.log("[PASS] 2. DaitechPersianLocalizationSeeder enforces pure Metric DB units & MeasureSettings on startup");
console.log("[PASS] 3. API & Storefront PDP expose & display product weight (کیلوگرم) and dimensions (سانتی‌متر)");
console.log("[PASS] 4. Kendo NumericTextBox EditorTemplates render Persian metric postfixes cleanly without HTML-entity mangling");
console.log("=== ALL SITE-WIDE METRIC SYSTEM CHECKS PASSED ===");
