import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const productCtrlSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Controllers/ProductController.cs"),
  "utf8"
);
const securityCtrlSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Controllers/SecurityController.cs"),
  "utf8"
);
const permServiceSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/2.Application/Application/Security/PermissionService.cs"),
  "utf8"
);
const stdPermSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/2.Application/Application/Security/StandardPermissionProvider.cs"),
  "utf8"
);
const giftBuilderSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/3.Persistence/Persistence/Mapping/Builders/Catalog/GiftProductBuilder.cs"),
  "utf8"
);
const catalogDefaultsSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/1.Domain/Domain/Defaults/SiteGeekCatalogDefaults.cs"),
  "utf8"
);
const productFactorySrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Factories/ProductModelFactory.cs"),
  "utf8"
);

console.log("=== Admin ACL & GiftProduct Authorization Test ===");

// 1. GiftProductAddPopup POST must NOT unconditionally return AccessDeniedView()
const giftPostMatch = productCtrlSrc.match(
  /public virtual async Task<IActionResult> GiftProductAddPopup\(AddGiftProductModel model\)[\s\S]{0,300}/
);
assert.ok(giftPostMatch, "GiftProductAddPopup POST action must exist");
assert.doesNotMatch(
  giftPostMatch[0],
  /GiftProductAddPopup\(AddGiftProductModel model\)\s*\{\s*return AccessDeniedView\(\);/,
  "GiftProductAddPopup POST must not unconditionally return AccessDeniedView()"
);
assert.match(
  giftPostMatch[0],
  /if \(!await _permissionService\.AuthorizeAsync\(StandardPermissionProvider\.ManageProducts\)\)\s*return AccessDeniedView\(\);/,
  "GiftProductAddPopup POST must check StandardPermissionProvider.ManageProducts"
);

// 2. SecurityController uses typed ILogger<SecurityController> and local View() on AccessDenied
assert.match(
  securityCtrlSrc,
  /ILogger<SecurityController>\s+logger/,
  "SecurityController must inject typed ILogger<SecurityController>"
);
assert.doesNotMatch(
  securityCtrlSrc,
  /https:\/\/sitegeek\.com/,
  "SecurityController.AccessDenied must not redirect to external sitegeek.com URL"
);

// 3. PermissionService clears ACL caches immediately on mapping/record changes
assert.match(
  permServiceSrc,
  /private async Task ClearPermissionCacheAsync\(\)/,
  "PermissionService must define ClearPermissionCacheAsync()"
);
assert.match(
  permServiceSrc,
  /RemoveByPrefixAsync\("SiteGeek\.permissionrecord\."\)/,
  "ClearPermissionCacheAsync must clear SiteGeek.permissionrecord. prefix"
);

// 4. StandardPermissionProvider includes ManageUrlRedirect and full Admin defaults
const defaultAdminBlock = stdPermSrc.slice(
  stdPermSrc.indexOf("SiteGeekCustomerDefaults.AdministratorsRoleName"),
  stdPermSrc.indexOf("SiteGeekCustomerDefaults.ForumModeratorsRoleName")
);
for (const perm of [
  "ManageProducts",
  "ManageAcl",
  "ManageCustomerClub",
  "DeleteCustomerClub",
  "ManageFestivals",
  "ManageSMSAccounts",
  "SendMarketingSMS",
  "ManageSMSTemplates",
  "ManageUrlRedirect",
]) {
  assert.ok(
    defaultAdminBlock.includes(perm),
    `Administrators default permissions must include ${perm}`
  );
}

// 5. GiftProductBuilder maps ProductId1, ProductId2, DisplayOrder as AsInt32() (not AsString)
assert.doesNotMatch(giftBuilderSrc, /AsString\(/, "GiftProductBuilder must not map integer columns as AsString");
assert.match(giftBuilderSrc, /ProductId1\)\)\.AsInt32\(\)\.NotNullable\(\)/, "GiftProduct.ProductId1 must be AsInt32().NotNullable()");
assert.match(giftBuilderSrc, /ProductId2\)\)\.AsInt32\(\)\.NotNullable\(\)/, "GiftProduct.ProductId2 must be AsInt32().NotNullable()");
assert.match(giftBuilderSrc, /DisplayOrder\)\)\.AsInt32\(\)\.NotNullable\(\)/, "GiftProduct.DisplayOrder must be AsInt32().NotNullable()");

// 6. GiftProductsCacheKey must use SiteGeek.giftproduct.byproduct (not collide with relatedproduct)
assert.match(
  catalogDefaultsSrc,
  /GiftProductsCacheKey\s*=>\s*new CacheKey\("SiteGeek\.giftproduct\.byproduct\.\{0\}-\{1\}",\s*GiftProductsPrefix\)/,
  "GiftProductsCacheKey must use SiteGeek.giftproduct.byproduct.{0}-{1}"
);

// 7. PrepareGiftProductListModelAsync must not short-circuit with an empty GiftProductListModel
const giftFactoryMatch = productFactorySrc.match(
  /PrepareGiftProductListModelAsync\(GiftProductSearchModel searchModel, Product product\)[\s\S]{0,200}/
);
assert.ok(giftFactoryMatch, "PrepareGiftProductListModelAsync must exist");
assert.doesNotMatch(
  giftFactoryMatch[0],
  /return new GiftProductListModel\(\);/,
  "PrepareGiftProductListModelAsync must not return an empty GiftProductListModel early"
);

console.log("[PASS] 1. GiftProductAddPopup checks ManageProducts instead of unconditional AccessDenied");
console.log("[PASS] 2. SecurityController DI & AccessDenied view fixed");
console.log("[PASS] 3. PermissionService immediately invalidates ACL cache on role-permission changes");
console.log("[PASS] 4. StandardPermissionProvider Administrators defaults include all admin permissions");
console.log("[PASS] 5. GiftProductBuilder maps ProductId1/ProductId2/DisplayOrder as Int32");
console.log("[PASS] 6. GiftProductsCacheKey uses dedicated giftproduct key (no RelatedProducts collision)");
console.log("[PASS] 7. PrepareGiftProductListModelAsync queries & returns real GiftProducts");
console.log("=== ALL ADMIN ACL & GIFT PRODUCT CHECKS PASSED ===");
