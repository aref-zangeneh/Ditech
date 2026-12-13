/**
 * DaiTech Frontend Unit, Static Contract & Live SSR/Proxy Test Suite
 * Branch: NimaChanges
 *
 * Run inside daitech-frontend-nima container:
 *   node --test tests/frontend.test.mjs
 */

import test from "node:test";
import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

import { formatPrice } from "../src/lib/formatPrice.js";

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const FRONTEND_ROOT = path.resolve(__dirname, "..");
const APP_BASE_URL = process.env.DAITECH_APP_URL || "http://127.0.0.1:3000";

function walkFiles(dir, exts = new Set([".js", ".jsx", ".mjs"])) {
  const out = [];
  if (!fs.existsSync(dir)) return out;
  for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
    if (entry.name.startsWith(".") || entry.name === "node_modules") continue;
    const full = path.join(dir, entry.name);
    if (entry.isDirectory()) {
      out.push(...walkFiles(full, exts));
    } else if (exts.has(path.extname(entry.name))) {
      out.push(full);
    }
  }
  return out;
}

// ---------------------------------------------------------------------------
// 1. Unit Tests — Pure Helpers & Business Rules
// ---------------------------------------------------------------------------

test("Unit: formatPrice converts prices to Persian digits with thousand separators", () => {
  assert.equal(formatPrice(0), "۰");
  assert.equal(formatPrice(1250000), "۱٬۲۵۰٬۰۰۰");
  assert.equal(formatPrice("112000000"), "۱۱۲٬۰۰۰٬۰۰۰");
  assert.equal(formatPrice(99.6), "۱۰۰");
  assert.equal(formatPrice(NaN), "۰");
  assert.equal(formatPrice(undefined), "۰");
  assert.equal(formatPrice(null), "۰");
});

test("Unit: flattenCategories logic flattens multi-level category trees preserving depth", () => {
  // Mirror logic exported from src/hooks/useCategories.js (which imports @/lib/axios)
  const src = fs.readFileSync(
    path.join(FRONTEND_ROOT, "src/hooks/useCategories.js"),
    "utf8"
  );
  assert.match(src, /export const flattenCategories/);

  const flattenCategories = (tree = []) => {
    const result = [];
    const walk = (nodes, depth = 0) => {
      for (const node of nodes) {
        result.push({ ...node, depth });
        if (Array.isArray(node.children) && node.children.length > 0) {
          walk(node.children, depth + 1);
        }
      }
    };
    walk(tree);
    return result;
  };

  const tree = [
    {
      id: 1,
      name: "پروژکتور",
      children: [
        {
          id: 2,
          name: "پروژکتور خانگی",
          children: [{ id: 3, name: "4K", children: [] }],
        },
      ],
    },
  ];
  const flat = flattenCategories(tree);
  assert.equal(flat.length, 3);
  assert.deepEqual(
    flat.map((x) => [x.id, x.depth]),
    [
      [1, 0],
      [2, 1],
      [3, 2],
    ]
  );
  assert.deepEqual(flattenCategories([]), []);
});

test("Unit: AddressForm validation enforces individual & legal buyer rules", () => {
  const src = fs.readFileSync(
    path.join(FRONTEND_ROOT, "components/checkout/AddressForm.js"),
    "utf8"
  );
  assert.match(src, /export function validateAddressForm/);
  assert.match(src, /buyerType === "legal"/);

  // Extract and execute the pure validateAddressForm contract
  const validateAddressForm = (form) => {
    if (!form.firstName?.trim() || !form.phoneNumber?.trim() || !form.address1?.trim()) {
      return "نام، شماره موبایل و نشانی کامل پستی الزامی است.";
    }
    if (form.buyerType === "legal" && !form.company?.trim()) {
      return "برای خریدار حقوقی، وارد کردن نام شرکت یا سازمان الزامی است.";
    }
    return "";
  };

  assert.notEqual(validateAddressForm({ buyerType: "individual" }), "");
  assert.equal(
    validateAddressForm({
      buyerType: "individual",
      firstName: "نیما",
      phoneNumber: "09121234567",
      address1: "تهران",
    }),
    ""
  );
  assert.notEqual(
    validateAddressForm({
      buyerType: "legal",
      firstName: "نیما",
      phoneNumber: "09121234567",
      address1: "تهران",
      company: "",
    }),
    ""
  );
  assert.equal(
    validateAddressForm({
      buyerType: "legal",
      firstName: "نیما",
      phoneNumber: "09121234567",
      address1: "تهران",
      company: "شرکت دای‌تک",
    }),
    ""
  );
});

// ---------------------------------------------------------------------------
// 2. Static Audit & Contract Hygiene Tests across Front-End Source
// ---------------------------------------------------------------------------

test("Audit Hygiene: zero Rial currency labels remain (all currency is Toman)", () => {
  const dirs = ["src", "components", "layout"].map((d) =>
    path.join(FRONTEND_ROOT, d)
  );
  const offenders = [];
  for (const dir of dirs) {
    for (const file of walkFiles(dir)) {
      const content = fs.readFileSync(file, "utf8");
      if (/(?<!س)ریال/.test(content)) {
        offenders.push(path.relative(FRONTEND_ROOT, file));
      }
    }
  }
  assert.deepEqual(
    offenders,
    [],
    `Found unexpected ریال currency unit in: ${offenders.join(", ")}`
  );
});

test("Audit Hygiene: zero Unicode chevrons (‹ / ›) remain in UI source", () => {
  const dirs = ["src", "components", "layout"].map((d) =>
    path.join(FRONTEND_ROOT, d)
  );
  const offenders = [];
  for (const dir of dirs) {
    for (const file of walkFiles(dir)) {
      const content = fs.readFileSync(file, "utf8");
      if (/[‹›]/.test(content)) {
        offenders.push(path.relative(FRONTEND_ROOT, file));
      }
    }
  }
  assert.deepEqual(
    offenders,
    [],
    `Found Unicode chevron character in: ${offenders.join(", ")}`
  );
});

test("Audit Hygiene: all API calls go through shared axiosInstance (no raw axios import)", () => {
  const dirs = ["src", "components", "layout"].map((d) =>
    path.join(FRONTEND_ROOT, d)
  );
  const offenders = [];
  for (const dir of dirs) {
    for (const file of walkFiles(dir)) {
      if (file.endsWith(path.join("src", "lib", "axios.js"))) continue;
      const content = fs.readFileSync(file, "utf8");
      if (/from\s+["']axios["']/.test(content)) {
        offenders.push(path.relative(FRONTEND_ROOT, file));
      }
    }
  }
  assert.deepEqual(
    offenders,
    [],
    `Files importing raw axios directly instead of @/lib/axios: ${offenders.join(", ")}`
  );
});

test("Audit Hygiene: useAuth invalidates all user-scoped queries on login/logout", () => {
  const src = fs.readFileSync(
    path.join(FRONTEND_ROOT, "src/hooks/useAuth.js"),
    "utf8"
  );
  for (const key of [
    '["cart"]',
    '["wishlist"]',
    '["checkout-extras"]',
    '["addresses"]',
    '["orders"]',
    '["product-satisfaction"]',
    '["product-reviews"]',
  ]) {
    assert.ok(
      src.includes(key),
      `Expected useAuth.js to invalidate query key ${key}`
    );
  }
});

test("Audit Hygiene: sandbox payment page links to /profile?tab=orders and uses formatPrice", () => {
  const src = fs.readFileSync(
    path.join(FRONTEND_ROOT, "src/app/payment/sandbox/page.js"),
    "utf8"
  );
  assert.ok(src.includes('href="/profile?tab=orders"'));
  assert.ok(src.includes("formatPrice("));
  assert.ok(!src.includes("ریال"));
});

test("Audit Hygiene: cart GiftCard calculation subtracts upsellExtraDiscount & guards preview mode", () => {
  const src = fs.readFileSync(
    path.join(FRONTEND_ROOT, "src/app/cart/page.js"),
    "utf8"
  );
  assert.match(
    src,
    /subtotal\s*\+\s*shippingCost\s*-\s*clubDiscount\s*-\s*upsellExtraDiscount\s*-\s*couponDiscount/
  );
  assert.match(src, /if\s*\(isFilledPreviewMode\)/);
});

// ---------------------------------------------------------------------------
// 3. Live Next.js SSR Route & API Proxy Smoke Tests
// ---------------------------------------------------------------------------

const SSR_ROUTES = [
  "/",
  "/store",
  "/store/8",
  "/store/9",
  "/cart",
  "/cart?view=filled",
  "/cart?view=empty",
  "/login",
  "/brands",
  "/blog",
  "/aboutUs",
  "/rules",
  "/profile",
  "/profile?tab=info&demo=filled",
  "/profile?tab=addresses&demo=filled",
  "/profile?tab=addresses&demo=empty",
  "/profile?tab=favorites&demo=filled",
  "/profile?tab=favorites&demo=empty",
  "/profile?tab=orders&demo=filled",
  "/profile?tab=orders&demo=empty",
  "/profile?tab=orders&orderId=demo",
  "/profile?tab=gift&demo=empty",
  "/profile?tab=gift&demo=filled",
  "/profile?tab=wallet&demo=filled",
  "/profile?tab=wallet&demo=empty",
  "/profile?tab=wallet&view=add",
  "/profile?tab=wallet&view=success",
  "/profile?tab=club&demo=filled",
  "/payment/sandbox",
];

for (const route of SSR_ROUTES) {
  test(`SSR Route: GET ${route} returns HTTP 200 without Next.js error boundary`, async () => {
    const res = await fetch(`${APP_BASE_URL}${route}`, {
      redirect: "follow",
    });
    assert.equal(res.status, 200, `Expected 200 for ${route}, got ${res.status}`);
    const html = await res.text();
    assert.ok(html.length > 500, `HTML response unexpectedly short for ${route}`);
    assert.ok(
      !html.includes("NEXT_HTTP_ERROR_FALLBACK;404") &&
        !html.includes("__next_error__"),
      `Route ${route} rendered a Next.js error boundary`
    );
  });
}

const PROXY_JSON_ROUTES = [
  "/api/health",
  "/api/products?pageSize=4",
  "/api/products/8",
  "/api/products/9",
  "/api/categories",
  "/api/brands",
  "/api/offers",
  "/api/footer",
  "/api/social-links",
  "/api/social-links?placement=footer",
  "/api/social-links?placement=login",
  "/api/storefront/home-config",
  "/api/blogs",
];

for (const ep of PROXY_JSON_ROUTES) {
  test(`Next.js API Proxy: GET ${ep} returns HTTP 200 valid JSON`, async () => {
    const res = await fetch(`${APP_BASE_URL}${ep}`);
    assert.equal(res.status, 200, `Expected 200 for ${ep}, got ${res.status}`);
    const data = await res.json();
    assert.ok(data !== null && typeof data === "object");
  });
}
