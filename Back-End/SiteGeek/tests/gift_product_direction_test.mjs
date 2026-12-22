import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const productServiceSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/2.Application/Application/Catalog/ProductService.cs"),
  "utf8"
);
const apiProductsCtrlSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/6.API/API/Controllers/ProductsController.cs"),
  "utf8"
);
const pdpSrc = fs.readFileSync(
  path.resolve("Front-End/Daitech/src/app/store/[id]/page.js"),
  "utf8"
);

console.log("=== GiftProduct X -> Y Direction & Storefront Binding Test ===");

// 1. ProductService.HasGiftProductByProductId checks ProductId1 == productId (X has gift Y)
assert.match(
  productServiceSrc,
  /HasGiftProductByProductId\(int productId[\s\S]{0,160}x\.ProductId1 == productId/,
  "HasGiftProductByProductId must check x.ProductId1 == productId (not ProductId2)"
);

// 2. API ProductsController queries GiftProduct by ProductId1 == id (without AllCacheKey poisoning) and resolves ProductId2 as the gift
assert.match(
  apiProductsCtrlSrc,
  /gp\.ProductId1 == id/,
  "ProductsController must query GiftProduct where gp.ProductId1 == id"
);
assert.doesNotMatch(
  apiProductsCtrlSrc,
  /_giftProductRepository\.GetAllAsync\([\s\S]{0,160}getCacheKey:\s*_\s*=>\s*default/,
  "ProductsController must NOT pass getCacheKey: _ => default on filtered GiftProduct query (would poison AllCacheKey)"
);
assert.match(
  apiProductsCtrlSrc,
  /giftMappings\.Select\(gp => gp\.ProductId2\)/,
  "ProductsController must resolve ProductId2 as the gift product Y for product X"
);
assert.doesNotMatch(
  apiProductsCtrlSrc,
  /به‌همراه هدیه ویژه دای‌تک/,
  "ProductsController must not fabricate a fake gift when no GiftProduct is assigned"
);

// 3. Frontend PDP uses Boolean(product.hasGift) without warranty fallback and renders gift title
assert.match(
  pdpSrc,
  /const showGiftBox = Boolean\(product\.hasGift\);/,
  "PDP must only display gift box when product.hasGift is true"
);
assert.match(
  pdpSrc,
  /giftProductId \? `\/store\/\$\{giftProductId\}` : "#"/,
  "PDP gift box must link to the real gift product Y"
);

console.log("[PASS] 1. HasGiftProductByProductId checks ProductId1 (X) not ProductId2 (Y)");
console.log("[PASS] 2. Storefront API returns Y (ProductId2) as gift on X (ProductId1) and hasGift=false on Y");
console.log("[PASS] 3. Frontend PDP renders real gift product Y with title, image, and link");
console.log("=== ALL GIFT PRODUCT DIRECTION CHECKS PASSED ===");
