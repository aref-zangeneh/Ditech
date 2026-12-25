import fs from 'node:fs';
import path from 'node:path';
import assert from 'node:assert/strict';

const root = path.resolve(path.dirname(new URL(import.meta.url).pathname), '..');

const read = (rel) => fs.readFileSync(path.join(root, rel), 'utf8');

console.log('Running Admin Universal Excel Export/Import verification suite...');

// 1. ExcelStyleHelper: Vazirmatn font, RTL sheet, Jalali dates, Persian booleans, Linux-safe widths, tolerant parsers
const styleHelper = read('src/2.Application/Application/ExportImport/Help/ExcelStyleHelper.cs');
assert.match(styleHelper, /DefaultFontName\s*=\s*"Vazirmatn"/, 'ExcelStyleHelper must default to Vazirmatn font');
assert.match(styleHelper, /worksheet\.View\.RightToLeft\s*=\s*true/, 'ExcelStyleHelper must set RTL sheet direction');
assert.match(styleHelper, /FormatJalaliDateTime/, 'ExcelStyleHelper must format DateTime as Persian Jalali');
assert.match(styleHelper, /"بله"\s*:\s*"خیر"/, 'ExcelStyleHelper must render booleans in Persian');
assert.doesNotMatch(styleHelper, /AutoFitColumns\s*\(/, 'ExcelStyleHelper must NOT call GDI+ AutoFitColumns on Linux Docker');
assert.match(styleHelper, /TryParseDecimal/, 'ExcelStyleHelper must provide Persian/English decimal parser');
assert.match(styleHelper, /TryParseInt/, 'ExcelStyleHelper must provide Persian/English int parser');
assert.match(styleHelper, /TryParseBool/, 'ExcelStyleHelper must provide Persian/English bool parser');
assert.match(styleHelper, /TryParseDateTime/, 'ExcelStyleHelper must provide Jalali/Gregorian date parser');
console.log('  [PASS] 1. ExcelStyleHelper enforces Vazirmatn, RTL, Jalali dates, Persian bools, safe widths & parsers');

// 2. Existing PropertyManager & ExportManager wired to ApplyPersianVazirmatnStyle + no ToOADate bug
const propMgr = read('src/2.Application/Application/ExportImport/Help/PropertyManager.cs');
assert.match(propMgr, /ExcelStyleHelper\.ApplyPersianVazirmatnStyle/, 'PropertyManager must apply Persian Vazirmatn styling');
assert.match(propMgr, /ExcelStyleHelper\.DefaultFontName/, 'PropertyManager caption style must use Vazirmatn');

const exportMgr = read('src/2.Application/Application/ExportImport/ExportManager.cs');
const styleCalls = (exportMgr.match(/ExcelStyleHelper\.ApplyPersianVazirmatnStyle/g) || []).length;
assert.ok(styleCalls >= 3, `ExportManager must call ApplyPersianVazirmatnStyle in all direct ExcelPackage exporters (found ${styleCalls})`);
assert.doesNotMatch(exportMgr, /CreatedOnUtc\.ToOADate\(\)/, 'ExportManager must NOT export raw OADate floats for order dates');
console.log('  [PASS] 2. Legacy PropertyManager & ExportManager upgraded to Vazirmatn + RTL + Persian dates');

// 3. ExcelImportReport contract
const reportModel = read('src/2.Application/Application/ExportImport/ExcelImportReport.cs');
assert.match(reportModel, /class ExcelImportRowError/, 'ExcelImportRowError must exist');
assert.match(reportModel, /RowNumber/, 'ExcelImportRowError must include RowNumber');
assert.match(reportModel, /Identifier/, 'ExcelImportRowError must include Identifier');
assert.match(reportModel, /Reason/, 'ExcelImportRowError must include Reason');
assert.match(reportModel, /UpdatedCount/, 'ExcelImportReport must track UpdatedCount');
assert.match(reportModel, /CreatedCount/, 'ExcelImportReport must track CreatedCount');
assert.match(reportModel, /MatchedColumns/, 'ExcelImportReport must track MatchedColumns');
assert.match(reportModel, /IgnoredColumns/, 'ExcelImportReport must track IgnoredColumns');
console.log('  [PASS] 3. ExcelImportReport model tracks summary KPIs and per-row error details');

// 4. Full non-image Product export/import partial
const prodExcel = read('src/7.Presentation/Presentation/Areas/Admin/Services/AdminUniversalExcelService.Products.cs');
const requiredProductCols = [
  '"ProductId"', '"Name"', '"SKU"', '"ProductType"', '"RequiredProductIds"',
  '"Published"', '"ShortDescription"', '"FullDescription"', '"Categories"',
  '"Manufacturers"', '"Guaranty"', '"Color"', '"ProductTags"', '"CustomerClubPoint"',
  '"Specifications"', '"Price"', '"OldPrice"', '"ProductCost"', '"StockQuantity"',
  '"LowStockActivity"', '"Weight"', '"Length"', '"Width"', '"Height"', '"SeName"',
  '"MetaTitle"', '"MetaKeywords"', '"MetaDescription"'
];
for (const col of requiredProductCols) {
  assert.ok(prodExcel.includes(col), `ProductColumns must include ${col}`);
}
assert.doesNotMatch(prodExcel, /Picture1|Picture2|Picture3|ProductPicture/, 'Product Excel export/import must exclude product images as requested');
assert.doesNotMatch(prodExcel, /colCount\s*!=\s*96/, 'Product import must never require fixed column count');
console.log('  [PASS] 4. Product Excel covers all non-image fields, excludes images, skips missing columns');

// 5. Universal service covers all core + generic entities & client table fallback
const univSvc = read('src/7.Presentation/Presentation/Areas/Admin/Services/AdminUniversalExcelService.cs');
const requiredEntities = [
  '"product"', '"category"', '"manufacturer"', '"order"', '"customer"', '"blog"',
  '"contactmessages"', '"corporatesales"', '"productrequests"', '"productfeedback"',
  '"discount"', '"giftcard"', '"affiliate"', '"vendor"', '"topic"', '"productreview"',
  '"producttag"', '"productattribute"', '"productattributecombination"', '"specificationattribute"', '"guaranty"',
  '"currency"', '"stateprovince"', '"city"', '"warehouse"', '"shippingmethod"',
  '"deliverydate"', '"productavailabilityrange"', '"storepickuppoint"', '"festival"',
  '"newslettersubscription"', '"urlredirect"', '"urlrecord"', '"returnrequest"',
  '"customerclub"', '"customerclublevel"', '"customerrole"', '"wallet"', '"campaign"',
  '"language"', '"localestringresource"', '"store"', '"taxcategory"', '"measureweight"',
  '"measuredimension"', '"emailaccount"', '"sms"', '"messagetemplate"', '"smstemplate"',
  '"scheduletask"', '"reviewtype"', '"setting"', '"shipment"', '"activitylog"', '"log"'
];
for (const ent of requiredEntities) {
  assert.ok(univSvc.includes(ent), `AdminUniversalExcelService registry must include ${ent}`);
}
assert.match(univSvc, /EnsureNoNullStrings/, 'Generic importer must guard non-null string properties for PostgreSQL');
assert.match(univSvc, /ExportClientTable/, 'Service must support ExportClientTable for computed report grids');
console.log('  [PASS] 5. Universal Excel service registers 50+ Admin tables + generic reflection & report exporter');

// 6. Controller & DI & Existing Controllers wired
const ctrl = read('src/7.Presentation/Presentation/Areas/Admin/Controllers/AdminExcelController.cs');
assert.match(ctrl, /public virtual async Task<IActionResult> Export\(/, 'AdminExcelController must expose Export');
assert.match(ctrl, /public virtual async Task<IActionResult> Import\(/, 'AdminExcelController must expose Import');
assert.match(ctrl, /public virtual async Task<IActionResult> ExportClientTable\(/, 'AdminExcelController must expose ExportClientTable');
assert.match(ctrl, /AuthorizeEntityAsync/, 'AdminExcelController must enforce per-entity ACL permissions');
assert.match(ctrl, /\[SaveSelectedTab\(ignore:\s*true\)\]/, 'AdminExcelController must ignore SaveSelectedTab filter for JSON POST requests');

const startup = read('src/7.Presentation/Presentation/Infrastructure/SiteGeekPresentationStartup.cs');
assert.match(startup, /AddScoped<IAdminUniversalExcelService,\s*AdminUniversalExcelService>/, 'IAdminUniversalExcelService must be registered in DI');

for (const relCtrl of [
  'src/7.Presentation/Presentation/Areas/Admin/Controllers/ProductController.cs',
  'src/7.Presentation/Presentation/Areas/Admin/Controllers/CategoryController.cs',
  'src/7.Presentation/Presentation/Areas/Admin/Controllers/ManufacturerController.cs',
  'src/7.Presentation/Presentation/Areas/Admin/Controllers/OrderController.cs',
  'src/7.Presentation/Presentation/Areas/Admin/Controllers/CustomerController.cs'
]) {
  const cSrc = read(relCtrl);
  assert.match(cSrc, /IAdminUniversalExcelService/, `${relCtrl} must delegate Excel actions to IAdminUniversalExcelService`);
}
console.log('  [PASS] 6. AdminExcelController, DI registration, and existing Admin controllers wired');

// 7. Global UI partial, layout inclusion, and RTL CSS
const partial = read('src/7.Presentation/Presentation/Areas/Admin/Views/Shared/_AdminExcelTools.cshtml');
assert.match(partial, /dt-universal-excel-modal/, 'Global partial must render universal import/report modal');
assert.match(partial, /dt-excel-errors-tbody/, 'Global partial must render per-row error report table');
assert.match(partial, /\/Admin\/AdminExcel\/Export/, 'Global partial must call universal Export endpoint');
assert.match(partial, /\/Admin\/AdminExcel\/Import/, 'Global partial must call universal Import endpoint');
assert.match(partial, /\/Admin\/AdminExcel\/ExportClientTable/, 'Global partial must support ExportClientTable fallback');
assert.match(partial, /DaitechExcelImportReport/, 'Global partial must display TempData reports from classic form imports');

const layout = read('src/7.Presentation/Presentation/Areas/Admin/Views/Shared/_AdminLayout.cshtml');
assert.match(layout, /PartialAsync\("_AdminExcelTools"\)/, '_AdminLayout.cshtml must include _AdminExcelTools');

const css = read('src/7.Presentation/Presentation/wwwroot/css/admin/daitech-rtl.css');
assert.match(css, /\.dt-excel-toolbar/, 'daitech-rtl.css must style .dt-excel-toolbar');
assert.match(css, /\.dt-excel-kpi-grid/, 'daitech-rtl.css must style .dt-excel-kpi-grid');
console.log('  [PASS] 7. Global Admin Excel UI toolbar, modal, TempData report bridge & CSS verified');

console.log('\nALL Admin Universal Excel static & architecture assertions PASSED!');
