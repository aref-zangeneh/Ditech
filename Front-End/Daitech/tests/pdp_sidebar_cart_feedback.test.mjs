import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const pdpSrc = fs.readFileSync(
  path.resolve("Front-End/Daitech/src/app/store/[id]/page.js"),
  "utf8"
);
const sidebarSrc = fs.readFileSync(
  path.resolve("Front-End/Daitech/components/productDetail/ProductDetailsTabsSection.js"),
  "utf8"
);

console.log("=== PDP Sticky Sidebar Add-to-Cart Feedback Test ===");

// 1. PDP page imports useMemo, calls useCart() before any early return, and computes inCartQty
assert.match(
  pdpSrc,
  /import\s+React,\s*\{[^}]*\buseMemo\b[^}]*\}\s+from\s+"react"/,
  "PDP page must import useMemo from react"
);
const useCartIdx = pdpSrc.indexOf("useCart()");
const earlyReturnIdx = pdpSrc.indexOf("if (isLoading)");
assert.ok(useCartIdx > 0 && earlyReturnIdx > 0, "Both useCart() and if (isLoading) must exist");
assert.ok(
  useCartIdx < earlyReturnIdx,
  "useCart() must be invoked before early returns to obey React Rules of Hooks"
);
assert.match(
  pdpSrc,
  /cartFeedback=\{cartFeedback\}[\s\S]*inCartQty=\{inCartQty\}/,
  "PDP page must pass cartFeedback and inCartQty to ProductDetailsTabsSection"
);

// 2. Sidebar card shows green added state, persistent in-cart badge with quantity, and link to /cart
assert.match(
  sidebarSrc,
  /const\s+sidebarJustAdded\s*=\s*Boolean\(cartFeedback\?\.ok\)/,
  "Sidebar must derive sidebarJustAdded from cartFeedback?.ok"
);
assert.match(
  sidebarSrc,
  /bg-\[#14C753\]/,
  "Sidebar button must transition to emerald green (#14C753) on add success"
);
assert.match(
  sidebarSrc,
  /به سبد خرید اضافه شد/,
  "Sidebar button must show 'به سبد خرید اضافه شد' confirmation"
);
assert.match(
  sidebarSrc,
  /در سبد شما \(\{formatPrice\(inCartQty\)\} عدد\)/,
  "Sidebar must display persistent in-cart quantity pill"
);
assert.match(
  sidebarSrc,
  /href="\/cart"[\s\S]*مشاهده سبد/,
  "Sidebar in-cart pill must include a direct link to /cart"
);

console.log("[PASS] 1. PDP passes live inCartQty & cartFeedback safely before early returns");
console.log("[PASS] 2. Sticky sidebar displays green confirmation state, persistent quantity pill, and /cart link");
console.log("=== ALL PDP SIDEBAR CART FEEDBACK CHECKS PASSED ===");
