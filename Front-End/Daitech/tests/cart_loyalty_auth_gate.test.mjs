import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const cartPagePath = path.resolve("Front-End/Daitech/src/app/cart/page.js");
const src = fs.readFileSync(cartPagePath, "utf8");

console.log("=== Cart Loyalty Card Auth Gate Test ===");

// 1. Derives isLoggedIn from currentUser
assert.match(
  src,
  /const\s+isLoggedIn\s*=\s*Boolean\(currentUser\)/,
  "cart/page.js must derive isLoggedIn = Boolean(currentUser)"
);

// 2. Returns null loyalty when not logged in
assert.match(
  src,
  /const\s+loyalty\s*=\s*useMemo\(\(\)\s*=>\s*\{\s*if\s*\(!isLoggedIn\)\s*\{\s*return\s+null;\s*\}/,
  "loyalty useMemo must return null when !isLoggedIn"
);

// 3. Sets clubDiscount to 0 when not logged in
assert.match(
  src,
  /const\s+clubDiscount\s*=\s*isLoggedIn\s*\?\s*Number\(loyalty\?\.tierDiscount\s*\|\|\s*0\)\s*:\s*0;/,
  "clubDiscount must be 0 when user is not logged in"
);

// 4. Guards CartRankingBox render behind isLoggedIn && loyalty
assert.match(
  src,
  /\{isLoggedIn\s*&&\s*loyalty\s*&&\s*step\s*!==\s*"payment"\s*&&\s*\(\s*<CartRankingBox/,
  "CartRankingBox must only render when isLoggedIn && loyalty && step !== 'payment'"
);

console.log("[PASS] 1. CartRankingBox and clubDiscount are strictly gated behind isLoggedIn");
console.log("=== ALL CART LOYALTY AUTH GATE CHECKS PASSED ===");
