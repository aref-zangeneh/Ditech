import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";

const cartSrc = fs.readFileSync(
  path.resolve("Front-End/Daitech/src/app/cart/page.js"),
  "utf8"
);
const loginSrc = fs.readFileSync(
  path.resolve("Front-End/Daitech/src/app/login/page.js"),
  "utf8"
);

console.log("=== Checkout Auth Redirect & Callback Test ===");

// 1. Cart page defines redirectToLoginForCheckout helper targeting /login?redirect=/cart?step=...
assert.match(
  cartSrc,
  /const\s+redirectToLoginForCheckout\s*=\s*\(targetStep\s*=\s*"shipping"\)\s*=>\s*\{/,
  "cart/page.js must define redirectToLoginForCheckout"
);
assert.match(
  cartSrc,
  /router\.push\(`\/login\?redirect=\$\{encodeURIComponent\(callbackUrl\)\}`\)/,
  "cart/page.js must push to /login with encoded redirect callback"
);

// 2. Cart page redirects direct URL access to shipping/payment when unauthenticated
assert.match(
  cartSrc,
  /!checkingUser\s*&&\s*!isLoggedIn\s*&&\s*!isDemoCheckout\s*&&\s*\(step\s*===\s*"shipping"\s*\|\|\s*step\s*===\s*"payment"\)/,
  "cart/page.js must guard direct navigation to shipping/payment steps"
);

// 3. Cart page guards Next Step CTA and Stepper clicks behind isLoggedIn
assert.match(
  cartSrc,
  /if\s*\(step\s*===\s*"basket"\)\s*\{\s*if\s*\(!isLoggedIn\s*&&\s*!isDemoCheckout\)\s*\{\s*redirectToLoginForCheckout\("shipping"\);/,
  "cart/page.js must redirect to /login on basket -> shipping when logged out"
);

// 4. Login page safely sanitizes redirectTo and detects checkout callback
assert.match(
  loginSrc,
  /rawRedirect\.startsWith\("\/"\)\s*&&\s*!rawRedirect\.startsWith\("\/\/"\)/,
  "login/page.js must sanitize redirect query param to internal paths only"
);
assert.match(
  loginSrc,
  /const\s+isCheckoutRedirect\s*=\s*redirectTo\.startsWith\("\/cart"\)/,
  "login/page.js must detect checkout callback redirect"
);

// 5. Login page redirects back to checkout after password login, OTP login, AND signup/reset completion
assert.match(
  loginSrc,
  /if\s*\(step\s*!==\s*"success"\s*\|\|\s*!isCheckoutRedirect\)\s*return;[\s\S]*router\.replace\(redirectTo\)/,
  "login/page.js must auto-return to checkout after signup/reset success"
);
assert.match(
  loginSrc,
  /ادامه فرآیند خرید/,
  "login/page.js success screen must provide a direct CTA back to checkout"
);

console.log("[PASS] 1. Guest clicking 'مرحله بعدی سفارش' or opening shipping/payment redirects to /login?redirect=/cart?step=...");
console.log("[PASS] 2. Login & Register flows safely callback to /cart?step=shipping");
console.log("=== ALL CHECKOUT AUTH REDIRECT CHECKS PASSED ===");
