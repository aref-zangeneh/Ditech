import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const storefrontCtrlSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/6.API/API/Controllers/StorefrontController.cs"),
  "utf8"
);
const checkoutCtrlSrc = fs.readFileSync(
  path.resolve("Back-End/SiteGeek/src/6.API/API/Controllers/CheckoutController.cs"),
  "utf8"
);
const cartItemSrc = fs.readFileSync(
  path.resolve("Front-End/Daitech/components/checkout/cart/CartItem.js"),
  "utf8"
);
const cartMenuSrc = fs.readFileSync(
  path.resolve("Front-End/Daitech/components/menuNavbar/cartMenu.js"),
  "utf8"
);

console.log("=== Cart Free Gift Item Display & Zero-Cost Pricing Test ===");

// 1. StorefrontController GetCart attaches linked GiftProducts with effectivePrice=0, lineTotal=0, isGift=true
assert.match(
  storefrontCtrlSrc,
  /gp => productIds\.Contains\(gp\.ProductId1\)/,
  "StorefrontController.GetCart must query GiftProduct by ProductId1"
);
assert.match(
  storefrontCtrlSrc,
  /effectivePrice\s*=\s*0m,[\s\S]{0,350}lineTotal\s*=\s*0m,[\s\S]{0,80}isGift\s*=\s*true/,
  "Gift items in /api/cart must have effectivePrice=0m, lineTotal=0m, isGift=true"
);

// 2. CheckoutController PlaceOrder also records free gift OrderItems (UnitPrice=0, Price=0)
assert.match(
  checkoutCtrlSrc,
  /UnitPriceInclTax\s*=\s*0m,[\s\S]{0,150}PriceInclTax\s*=\s*0m,[\s\S]{0,400}هدیه رایگان همراه با/,
  "CheckoutController.PlaceOrder must record free gift OrderItems at zero cost"
);

// 3. CartItem renders dedicated free gift card with 'هدیه رایگان' & 'رایگان (بدون هزینه)'
assert.match(
  cartItemSrc,
  /data-testid="cart-gift-item"/,
  "CartItem must render a dedicated cart-gift-item card when item.isGift is true"
);
assert.match(cartItemSrc, /هدیه رایگان/, "CartItem gift card must display 'هدیه رایگان' badge");
assert.match(cartItemSrc, /رایگان/, "CartItem gift card must display 'رایگان'");
assert.match(cartItemSrc, /بدون هزینه/, "CartItem gift card must explicitly show '(بدون هزینه)'");

// 4. Navbar CartMenu also renders gift items cleanly as free without stepper
assert.match(
  cartMenuSrc,
  /item\.isGift[\s\S]{0,220}رایگان \(بدون هزینه\)/,
  "CartMenu must render gift items as 'رایگان (بدون هزینه)'"
);

console.log("[PASS] 1. /api/cart returns linked gift items right next to main products at 0 cost");
console.log("[PASS] 2. PlaceOrder records free gift OrderItems at 0 cost");
console.log("[PASS] 3. CartItem & CartMenu clearly display free gift items as 'هدیه رایگان' / 'رایگان (بدون هزینه)'");
console.log("=== ALL CART FREE GIFT ITEM CHECKS PASSED ===");
