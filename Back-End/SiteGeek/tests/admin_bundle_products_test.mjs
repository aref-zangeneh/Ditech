import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';

const root = path.resolve(import.meta.dirname, '..');
const infoView = fs.readFileSync(path.join(root, 'src/7.Presentation/Presentation/Areas/Admin/Views/Product/_CreateOrUpdate.Info.cshtml'), 'utf8');
const popupView = fs.readFileSync(path.join(root, 'src/7.Presentation/Presentation/Areas/Admin/Views/Product/AssociatedProductAddPopup.cshtml'), 'utf8');
const listView = fs.readFileSync(path.join(root, 'src/7.Presentation/Presentation/Areas/Admin/Views/Product/List.cshtml'), 'utf8');
const tableDef = fs.readFileSync(path.join(root, 'src/7.Presentation/Presentation/Areas/Admin/Views/Shared/_Table.Definition.cshtml'), 'utf8');
const scriptsView = fs.readFileSync(path.join(root, 'src/7.Presentation/Presentation/Areas/Admin/Views/Shared/_AdminScripts.cshtml'), 'utf8');
const adminCommonJs = fs.readFileSync(path.join(root, 'src/7.Presentation/Presentation/wwwroot/js/admin.common.js'), 'utf8');
const rtlCss = fs.readFileSync(path.join(root, 'src/7.Presentation/Presentation/wwwroot/css/admin/daitech-rtl.css'), 'utf8');
const controller = fs.readFileSync(path.join(root, 'src/7.Presentation/Presentation/Areas/Admin/Controllers/ProductController.cs'), 'utf8');
const factory = fs.readFileSync(path.join(root, 'src/7.Presentation/Presentation/Areas/Admin/Factories/ProductModelFactory.cs'), 'utf8');
const assocModel = fs.readFileSync(path.join(root, 'src/7.Presentation/Presentation/Areas/Admin/Models/Catalog/AssociatedProductModel.cs'), 'utf8');
const seeder = fs.readFileSync(path.join(root, 'src/7.Presentation/Presentation/Infrastructure/DaitechPersianLocalizationSeeder.cs'), 'utf8');
const apiProducts = fs.readFileSync(path.join(root, 'src/6.API/API/Controllers/ProductsController.cs'), 'utf8');
const apiStorefront = fs.readFileSync(path.join(root, 'src/6.API/API/Controllers/StorefrontController.cs'), 'utf8');

// 1. Price, Shipping, and Inventory cards MUST remain visible for Bundle (Grouped) products
const groupedBranch = infoView.match(/else if \(selectedProductTypeId == groupedProductId\) \{[\s\S]*?\}/);
assert.ok(groupedBranch, 'groupedProductId branch must exist in _CreateOrUpdate.Info.cshtml');
assert.match(groupedBranch[0], /\[data-card-name=product-price\]'\)\.showElement\(\)/, 'Price card must stay visible for bundles');
assert.match(groupedBranch[0], /\[data-card-name=product-shipping\]'\)\.showElement\(\)/, 'Shipping card must stay visible for bundles');
assert.match(groupedBranch[0], /\[data-card-name=product-inventory\]'\)\.showElement\(\)/, 'Inventory card must stay visible for bundles');

// 2. Bundle Summary Bar + 1-click pricing sync + enriched grid columns + productId in UrlUpdate/UrlDelete
assert.ok(infoView.includes('id="dt-bundle-summary"'), 'Bundle summary bar must exist');
assert.ok(infoView.includes('id="btnSyncBundlePricing"'), '1-click bundle price/stock sync button must exist');
assert.ok(infoView.includes('new DataUrl("AssociatedProductDelete", "Product", new RouteValueDictionary { ["productId"] = Model.Id })'), 'UrlDelete must pass parent productId');
assert.ok(infoView.includes('new DataUrl("AssociatedProductUpdate", "Product", new RouteValueDictionary { ["productId"] = Model.Id })'), 'UrlUpdate must pass parent productId');
assert.ok(infoView.includes('type="button" id="btnRefreshAssociatedProducts"'), 'Refresh button must be type="button"');
assert.ok(infoView.includes("ev.data.type === 'daitech-refresh-associated-products'"), 'Parent page must listen for postMessage refresh');
assert.ok(assocModel.includes('public decimal Price { get; set; }'), 'AssociatedProductModel must include Price');
assert.ok(assocModel.includes('public int StockQuantity { get; set; }'), 'AssociatedProductModel must include StockQuantity');

// 3. Popup refresh, auto-close, no stray "مرتبط شده به محصول" on empty values, OpenWindow typo fixed
assert.ok(popupView.includes('@if (ViewBag.RefreshPage == true && ViewBag.ClosePage == true)'), 'Popup must NOT re-render form when closing');
assert.ok(popupView.includes("postMessage({ type: 'daitech-refresh-associated-products' }"), 'Popup must postMessage opener on save');
assert.ok(popupView.includes('row.AssociatedToProductName && String(row.AssociatedToProductName).trim().length > 0'), 'Popup must not render AssociatedToProductName for empty strings');
assert.ok(!adminCommonJs.includes("+ 'w'"), 'OpenWindow left coordinate typo must be fixed');

// 4. Many-to-many bundle membership, nested bundle protection, Edit preservation, Delete cleanup
assert.ok(controller.includes('GetOrderedBundleChildIdsAsync'), 'Controller must resolve ordered many-to-many bundle items');
assert.ok(controller.includes('tryToAddNestedBundle'), 'Controller must block adding a bundle inside another bundle');
assert.ok(controller.includes('product.RequiredProductIds = existingRequiredProductIds'), 'Edit POST must preserve live bundle items in RequiredProductIds');
assert.ok(factory.includes('hasparent: true'), 'Admin product list & popup must include products with ParentGroupedProductId so they never vanish');
assert.ok(!factory.includes('if (product.ProductType == ProductType.SimpleProduct)\n            {\n                productModel.StockQuantityStr'), 'StockQuantityStr must be computed for bundles too');

// 5. Product List shows Bundle Price and Bundle Badge
assert.ok(!listView.includes('if (row.ProductTypeId == @((int)ProductType.GroupedProduct)) return null;'), 'Product list must NOT hide bundle price');
assert.ok(listView.includes('dt-bundle-badge'), 'Product list must display bundle badge');

// 6. FontAwesome 5 icon fixes in _Table.Definition.cshtml & CSS cache buster
assert.ok(!tableDef.includes('fa-trash-can'), 'FA6 fa-trash-can must be replaced with FA5 fa-trash-alt');
assert.ok(!tableDef.includes('fas fa-pencil"'), 'FA6 fa-pencil must be replaced with FA5 fa-pencil-alt');
assert.ok(tableDef.includes('far fa-trash-alt') && tableDef.includes('fas fa-pencil-alt'), 'FA5 icons must be present');
const cssVersionMatch = scriptsView.match(/daitech-rtl\.css\?v=daitech(\d+)/);
assert.ok(cssVersionMatch && Number(cssVersionMatch[1]) >= 13, '_AdminScripts must have CSS cache buster >= daitech13');
assert.ok(rtlCss.includes('.dt-bundle-summary-bar') && rtlCss.includes('.dt-bundle-badge'), 'Bundle admin CSS classes must exist');

// 7. Persian Bundle localization seeder
assert.ok(seeder.includes('EnsureBundleLocalizationAndTemplatesAsync'), 'Seeder must normalize bundle localization & template names');
assert.ok(seeder.includes('محصولات داخل باندل') && seeder.includes('افزودن محصول به باندل'), 'Fluent Persian bundle labels must be seeded');

// 8. API bundle pricing fallback, no RelatedProductIds hijacking, and Cart 0-price guard
assert.ok(!apiProducts.includes('Fallback to RelatedProductIds'), 'API must not hijack RelatedProducts as BundleItems');
assert.ok(apiProducts.includes('if (dto.EffectivePrice <= 0 && individualSum > 0)'), 'API must compute fallback bundle price from child items when price is 0');
assert.ok(apiStorefront.includes('ResolveEffectiveBundlePriceAsync'), 'Storefront cart must resolve bundle effective price');
assert.ok(apiStorefront.includes('if (effectivePrice <= 0)'), 'Storefront AddToCart must reject 0-price products/bundles');

// 9. In-page Bootstrap Modal + AJAX bundle picker & inventory tracking sync
assert.ok(controller.includes('public virtual async Task<IActionResult> AssociatedProductAddAjax('), 'Controller must provide AssociatedProductAddAjax endpoint');
assert.ok(infoView.includes('id="daitech-bundle-add-modal"'), 'Admin edit page must include in-page Bootstrap modal for adding bundle items');
assert.ok(infoView.includes('AssociatedProductAddAjax'), 'In-page bundle picker must submit via AJAX and refresh grid without reload');
assert.ok(infoView.includes("String($invMethod.val()) === '0'"), 'Bundle pricing sync must enable ManageStock when DontManageStock is active');

console.log('✅ admin_bundle_products_test passed (all assertions green)');
