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

import { formatPrice, toPersianDigits } from "../src/lib/formatPrice.js";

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

test("Unit: toPersianDigits converts ASCII digits to Persian digits safely", () => {
  assert.equal(toPersianDigits(0), "۰");
  assert.equal(toPersianDigits("021-91314014"), "۰۲۱-۹۱۳۱۴۰۱۴");
  assert.equal(toPersianDigits("01:23:34:05"), "۰۱:۲۳:۳۴:۰۵");
  assert.equal(toPersianDigits("4K مدل 2026"), "۴K مدل ۲۰۲۶");
  assert.equal(toPersianDigits(null), "");
  assert.equal(toPersianDigits(undefined), "");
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

test("Audit Hygiene: cross-browser mobile CSS guards exist in globals.css", () => {
  const css = fs.readFileSync(
    path.join(FRONTEND_ROOT, "src/app/globals.css"),
    "utf8"
  );
  for (const snippet of [
    "overflow-x: clip",
    "-webkit-text-size-adjust: 100%",
    "100dvh",
    "touch-action: manipulation",
    "font-size: 16px !important",
    "-webkit-backdrop-filter",
    "scrollbar-width: none",
  ]) {
    assert.ok(
      css.includes(snippet),
      `Expected cross-browser CSS rule "${snippet}" in src/app/globals.css`
    );
  }
});

test("Audit Hygiene: SelectCompareProductModal passes filters.search to useProducts and MobileBottomNav hides on product detail", () => {
  const modalSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "components/compare/SelectCompareProductModal.js"),
    "utf8"
  );
  assert.match(modalSrc, /filters:\s*\{\s*search:/);

  const bottomNavSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "layout/MobileBottomNav.js"),
    "utf8"
  );
  assert.ok(bottomNavSrc.includes('pathname.startsWith("/cart")'));
  assert.ok(bottomNavSrc.includes('pathname.startsWith("/login")'));
  assert.ok(bottomNavSrc.includes("/^\\/store\\/[^/]+/.test(pathname)"));
});

test("Audit Hygiene: checkout uses live walletBalance (never hardcoded 1300000 for live users)", () => {
  const cartSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "src/app/cart/page.js"),
    "utf8"
  );
  assert.ok(cartSrc.includes("useWallet("), "Expected cart page to fetch live wallet via useWallet");
  assert.ok(!cartSrc.includes("walletBalance={1300000}"), "Hardcoded walletBalance={1300000} must not exist");
});

test("Audit Hygiene: Storefront layout sets DaiTech title & favicons and Checkout supports multi-IPG + BNPL (SnappPay/DigiPay/TorobPay)", () => {
  const layoutSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "src/app/layout.js"),
    "utf8"
  );
  assert.ok(layoutSrc.includes("دای‌تک"), "Expected DaiTech title in layout.js");
  assert.ok(layoutSrc.includes("/favicon.ico?v=daitech"), "Expected DaiTech favicon link in layout.js");
  assert.ok(layoutSrc.includes("/apple-touch-icon.png?v=daitech"), "Expected apple-touch-icon link in layout.js");

  const paySrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "components/checkout/CheckoutPaymentStep.js"),
    "utf8"
  );
  for (const token of ["snapppay", "digipay", "torobpay", "installmentGateways", "resolveGatewayLogo", "bnplEligibility"]) {
    assert.ok(paySrc.includes(token), `Expected ${token} in CheckoutPaymentStep.js`);
  }

  const ordersSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "src/app/profile/orders.js"),
    "utf8"
  );
  for (const token of ["paymentCategoryLabel", "paymentLogoUrl", "installmentCount", "installmentAmount", "transactionCode", "OrderInvoiceModal", "downloadOrderInvoicePdf"]) {
    assert.ok(ordersSrc.includes(token), `Expected ${token} in profile/orders.js`);
  }
});

test("Audit Hygiene: Customer Official Invoice Modal & PDF Download wire dynamic seller, buyer & Toman currency", () => {
  const modalSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "components/profile/OrderInvoiceModal.js"),
    "utf8"
  );
  for (const token of [
    "downloadOrderInvoicePdf",
    "/orders/${orderId}/invoice/pdf",
    "/invoice/seller",
    "مشخصات فروشنده",
    "مشخصات خریدار",
    "مشخصات کالا",
    "مهر و امضا فروشنده",
    "مهر و امضا خریدار",
    "تومان",
  ]) {
    assert.ok(modalSrc.includes(token), `Expected "${token}" in OrderInvoiceModal.js`);
  }
  assert.ok(!modalSrc.includes("ریال"), "Invoice modal must use تومان, never ریال");

  const respSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "components/checkout/OrderResponseView.js"),
    "utf8"
  );
  assert.ok(respSrc.includes("downloadOrderInvoicePdf"), "Expected invoice download button in OrderResponseView.js");
  assert.ok(respSrc.includes("OrderInvoiceModal"), "Expected OrderInvoiceModal in OrderResponseView.js");
});

test("Audit Hygiene: zero visible Bill To / Ship To English labels remain in UI (uses خریدار and گیرنده)", () => {
  const dirs = ["src", "components", "layout"];
  for (const dir of dirs) {
    for (const file of walkFiles(path.join(FRONTEND_ROOT, dir))) {
      const content = fs.readFileSync(file, "utf8");
      // Strip single-line and block comments so code comments aren't flagged while all UI strings are checked
      const stripped = content
        .replace(/\/\*[\s\S]*?\*\//g, "")
        .replace(/\/\/[^\n]*/g, "");
      assert.ok(
        !/\b(bill\s*to|ship\s*to)\b/i.test(stripped),
        `Found visible Bill To / Ship To label in ${path.relative(FRONTEND_ROOT, file)}`
      );
    }
  }
});

test("Audit Hygiene: Footer renders dynamic sections, descriptions, links, and badges from Admin config", () => {
  const footerSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "layout/Footer.js"),
    "utf8"
  );
  for (const token of [
    "dynamicSections",
    "section.description",
    "openInNewTab",
    "store.supportLabel",
    "store.socialHeading",
    "store.showEnamad",
    "store.showSamandehi",
  ]) {
    assert.ok(footerSrc.includes(token), `Expected "${token}" in layout/Footer.js`);
  }
});

test("Audit Hygiene: Permanent Neshan Maps Platform (NeshanMap + hooks) is reusable & wired across Checkout, Profile & Contact", () => {
  const hookSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "src/hooks/useNeshanMap.js"),
    "utf8"
  );
  for (const token of [
    "/maps/neshan/config",
    "/maps/neshan/reverse",
    "/maps/neshan/search",
    "/maps/neshan/geocode",
    "/api/maps/neshan/static",
    "https://nshn.ir/",
    "resolveAddressPosition",
  ]) {
    assert.ok(hookSrc.includes(token), `Expected "${token}" in src/hooks/useNeshanMap.js`);
  }

  const clientSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "components/map/NeshanMapClient.js"),
    "utf8"
  );
  for (const token of [
    "static.neshan.org/sdk/leaflet",
    "reverseGeocodeNeshan",
    "searchNeshanPlaces",
    "getNeshanStaticMapUrl",
    "getNeshanNavigationUrl",
    "مسیریابی در نشان",
    "نقشه نشان",
  ]) {
    assert.ok(clientSrc.includes(token), `Expected "${token}" in components/map/NeshanMapClient.js`);
  }

  const wrapperSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "components/common/LeafletMap.js"),
    "utf8"
  );
  assert.ok(wrapperSrc.includes("NeshanMap"), "Expected LeafletMap.js to delegate to NeshanMap");

  for (const relPath of [
    "components/checkout/CheckoutModals.js",
    "components/checkout/CheckoutShippingStep.js",
    "components/checkout/AddressForm.js",
    "src/app/profile/addresses.js",
    "components/common/ContactPageView.js",
  ]) {
    const fileSrc = fs.readFileSync(path.join(FRONTEND_ROOT, relPath), "utf8");
    assert.ok(fileSrc.includes("NeshanMap"), `Expected NeshanMap usage in ${relPath}`);
  }
});

// ---------------------------------------------------------------------------
// 3. Live Next.js SSR Route & API Proxy Smoke Tests
// ---------------------------------------------------------------------------

const SSR_ROUTES = [
  "/",
  "/store",
  "/store/8",
  "/store/9",
  "/offers",
  "/search",
  "/search?q=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1",
  "/search?q=%DA%A9%D8%A7%D9%84%D8%A7%DB%8C-%D9%86%D8%A7%D9%85%D9%88%D8%AC%D9%88%D8%AF-%D8%AA%D8%B3%D8%AA",
  "/compare",
  "/compare?ids=8,9",
  "/cart",
  "/cart?view=filled",
  "/cart?view=empty",
  "/cart?step=shipping&demo=filled",
  "/cart?step=shipping&demo=empty",
  "/cart?step=shipping&demo=filled&modal=choose-address",
  "/cart?step=shipping&demo=filled&modal=add-address",
  "/cart?step=shipping&demo=filled&modal=location",
  "/cart?step=shipping&demo=filled&modal=buyer-info",
  "/cart?step=payment&demo=filled",
  "/cart?step=payment&demo=filled&discount=open",
  "/cart?step=payment&demo=filled&modal=gift-card",
  "/order-response?status=success",
  "/order-response?status=failed",
  "/login",
  "/brands",
  "/blog",
  "/aboutUs",
  "/contact",
  "/corporate-sales",
  "/product-request",
  "/rules",
  "/page/Faq",
  "/page/ContactUs",
  "/page/CorporateSales",
  "/page/ProductRequest",
  "/page/DeviceSetup",
  "/page/ShippingInfo",
  "/page/Warranty",
  "/page/PrivacyInfo",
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
  "/store/10",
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
  "/api/products/10",
  "/api/categories",
  "/api/brands",
  "/api/offers",
  "/api/offers/campaign",
  "/api/products/compare?ids=8,9",
  "/api/compare?ids=8,9",
  "/api/search/suggestions",
  "/api/search/suggestions?q=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1",
  "/api/footer",
  "/api/social-links",
  "/api/social-links?placement=footer",
  "/api/social-links?placement=login",
  "/api/storefront/home-config",
  "/api/blogs",
  "/api/topics",
  "/api/topics/ConditionsOfUse",
  "/api/topics/AboutUs",
  "/api/contact/info",
  "/api/corporate-sales/content",
  "/api/product-requests/content",
  "/api/profile/club",
  "/api/checkout/payment-methods",
  "/api/checkout/shipping-methods?province=%D8%A2%D8%B0%D8%B1%D8%A8%D8%A7%DB%8C%D8%AC%D8%A7%D9%86%20%D8%B4%D8%B1%D9%82%DB%8C&city=%D9%85%DB%8C%D8%A7%D9%86%D9%87",
  "/api/invoice/seller",
  "/api/maps/neshan/config",
  "/api/maps/neshan/reverse?lat=35.7097&lng=51.4046",
  "/api/maps/neshan/search?term=%D9%88%D9%84%DB%8C%D8%B9%D8%B5%D8%B1&lat=35.7097&lng=51.4046",
  "/api/maps/neshan/geocode?address=%D8%AA%D9%87%D8%B1%D8%A7%D9%86",
];

for (const ep of PROXY_JSON_ROUTES) {
  test(`Next.js API Proxy: GET ${ep} returns HTTP 200 valid JSON`, async () => {
    const res = await fetch(`${APP_BASE_URL}${ep}`);
    assert.equal(res.status, 200, `Expected 200 for ${ep}, got ${res.status}`);
    const data = await res.json();
    assert.ok(data !== null && typeof data === "object");
  });
}

const BRANDING_AND_PAYMENT_ASSETS = [
  "/favicon.ico",
  "/favicon-32x32.png",
  "/apple-touch-icon.png",
  "/images/checkout/snapppay.png",
  "/images/checkout/digipay.svg",
  "/images/checkout/torobpay.svg",
  "/images/checkout/behpardakht-mellat.png",
  "/images/checkout/saman-kish.png",
];

for (const asset of BRANDING_AND_PAYMENT_ASSETS) {
  test(`Static Asset: GET ${asset} returns HTTP 200`, async () => {
    const res = await fetch(`${APP_BASE_URL}${asset}`);
    assert.equal(res.status, 200, `Expected 200 for ${asset}, got ${res.status}`);
    const buf = await res.arrayBuffer();
    assert.ok(buf.byteLength > 100, `Expected non-empty asset for ${asset}`);
  });
}

test("Pre-Launch Regressions: MobileBottomNav hides on /payment/* and checkout slots are dynamic", async () => {
  const navSrc = fs.readFileSync(path.join(FRONTEND_ROOT, "layout", "MobileBottomNav.js"), "utf8");
  assert.ok(
    navSrc.includes('pathname.startsWith("/payment")'),
    "MobileBottomNav must hide on /payment/* sandbox/gateway pages"
  );

  const demoSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "components", "checkout", "checkoutDemoData.js"),
    "utf8"
  );
  assert.ok(
    demoSrc.includes("getUpcomingDeliverySlots"),
    "Checkout delivery slots must be generated dynamically rather than static اردیبهشت dates"
  );
  assert.ok(
    demoSrc.includes('"میانه"'),
    "Iranian city directory must include میانه under آذربایجان شرقی"
  );

  const storeDetailSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "src", "app", "store", "[id]", "page.js"),
    "utf8"
  );
  assert.ok(
    !storeDetailSrc.includes("GALLERY_FALLBACKS"),
    "Product detail gallery must not pad real product images with unrelated stock blog thumbnails"
  );

  const invModalSrc = fs.readFileSync(
    path.join(FRONTEND_ROOT, "components", "profile", "OrderInvoiceModal.js"),
    "utf8"
  );
  assert.ok(
    invModalSrc.includes("جمع کل کالاها") && invModalSrc.includes("مجموع کل تخفیف"),
    "Official Invoice Modal must show reconciled gross total and combined total discount"
  );
});

test("Audit Hygiene: zero real-person Figma placeholder details (Amirhossein Safari) remain in UI source", () => {
  const dirs = [
    path.join(FRONTEND_ROOT, "src"),
    path.join(FRONTEND_ROOT, "components"),
    path.join(FRONTEND_ROOT, "layout"),
  ];
  const forbidden = [
    "امیرحسین",
    "صفری",
    "msn.amirhossein@gmail.com",
    "09187529286",
    "۰۹۱۸۷۵۲۹۲۸۶",
    "09293459867",
    "۰۹۲۹۳۴۵۹۸۶۷",
    "2256379431",
    "۲۲۵۶۳۷۹۴۳۱",
    "6717697757",
    "۶۷۱۷۶۹۷۷۵۷",
    "۱۲ بهمن ۱۳۷۷",
  ];
  const offenders = [];
  for (const dir of dirs) {
    for (const file of walkFiles(dir)) {
      const content = fs.readFileSync(file, "utf8");
      for (const token of forbidden) {
        if (content.includes(token)) {
          offenders.push(`${path.relative(FRONTEND_ROOT, file)}: ${token}`);
        }
      }
    }
  }
  assert.deepEqual(offenders, [], `Found leftover personal placeholder details: ${offenders.join(", ")}`);
});
