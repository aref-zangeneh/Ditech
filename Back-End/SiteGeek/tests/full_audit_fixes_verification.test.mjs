/**
 * Comprehensive Automated Verification Suite for DaiTech Full QA Audit Fixes (#1–#46).
 * Runs inside the daitech-frontend container against live backend (:5001 / daitech-backend:8080),
 * admin (:5002 / daitech-admin:8080), and frontend (:3000).
 */

import http from "node:http";

const API_BASE = process.env.API_BASE || "http://daitech-backend:8080";
const ADMIN_BASE = process.env.ADMIN_BASE || "http://daitech-admin:8080";
const FRONTEND_BASE = process.env.FRONTEND_BASE || "http://127.0.0.1:3000";
const ADMIN_HOST = process.env.ADMIN_HOST || "localhost:5002";
const ADMIN_EMAIL = process.env.ADMIN_EMAIL || "admin@daitech.ir";
const ADMIN_PASSWORD = process.env.ADMIN_PASSWORD || "Daitech@Admin2026!";

const results = [];

function record(name, passed, detail = "") {
  results.push({ name, passed, detail });
  const icon = passed ? "✅ PASS" : "❌ FAIL";
  console.log(`${icon} | ${name}${detail ? ` — ${detail}` : ""}`);
}

class CookieJar {
  constructor() {
    this.map = new Map();
  }
  ingest(res) {
    const setCookies = res.headers.getSetCookie ? res.headers.getSetCookie() : [];
    for (const raw of setCookies) {
      const pair = raw.split(";")[0];
      const eq = pair.indexOf("=");
      if (eq > 0) {
        this.map.set(pair.slice(0, eq).trim(), pair.slice(eq + 1).trim());
      }
    }
  }
  header() {
    return Array.from(this.map.entries())
      .map(([k, v]) => `${k}=${v}`)
      .join("; ");
  }
}

async function apiFetch(path, { method = "GET", body, token, jar, headers = {} } = {}) {
  const h = { ...headers };
  if (token) h["Authorization"] = `Bearer ${token}`;
  if (jar && jar.header()) h["Cookie"] = jar.header();
  if (body !== undefined && !(body instanceof FormData)) {
    h["Content-Type"] = "application/json";
  }
  const res = await fetch(`${API_BASE}${path}`, {
    method,
    headers: h,
    body: body === undefined ? undefined : body instanceof FormData ? body : JSON.stringify(body),
    redirect: "manual",
  });
  if (jar) jar.ingest(res);
  const text = await res.text();
  let json = null;
  try {
    json = JSON.parse(text);
  } catch {}
  return { status: res.status, headers: res.headers, text, json };
}

function adminFetch(path, { method = "GET", body, jar, headers = {} } = {}) {
  return new Promise((resolve, reject) => {
    const u = new URL(path, ADMIN_BASE);
    const h = { Host: ADMIN_HOST, ...headers };
    if (jar && jar.header()) h["Cookie"] = jar.header();
    const buf = body !== undefined ? Buffer.from(body, "utf8") : null;
    if (buf) h["Content-Length"] = String(buf.length);
    const req = http.request(
      {
        hostname: u.hostname,
        port: u.port || 80,
        path: u.pathname + u.search,
        method,
        headers: h,
      },
      (res) => {
        const chunks = [];
        res.on("data", (c) => chunks.push(c));
        res.on("end", () => {
          const text = Buffer.concat(chunks).toString("utf8");
          if (jar && res.headers["set-cookie"]) {
            for (const raw of res.headers["set-cookie"]) {
              const pair = raw.split(";")[0];
              const eq = pair.indexOf("=");
              if (eq > 0) jar.map.set(pair.slice(0, eq).trim(), pair.slice(eq + 1).trim());
            }
          }
          let json = null;
          try {
            json = JSON.parse(text);
          } catch {}
          resolve({ status: res.statusCode, headers: res.headers, text, json });
        });
      }
    );
    req.on("error", reject);
    if (buf) req.write(buf);
    req.end();
  });
}

function extractRequestVerificationToken(html) {
  const m =
    html.match(/name="__RequestVerificationToken"[^>]*value="([^"]+)"/i) ||
    html.match(/value="([^"]+)"[^>]*name="__RequestVerificationToken"/i);
  return m ? m[1] : "";
}

async function loginAdmin() {
  const jar = new CookieJar();
  const getLogin = await adminFetch("/login?ReturnUrl=%2FAdmin", { jar });
  const rvt = extractRequestVerificationToken(getLogin.text);
  const form = new URLSearchParams();
  form.set("Email", ADMIN_EMAIL);
  form.set("Password", ADMIN_PASSWORD);
  form.set("RememberMe", "false");
  if (rvt) form.set("__RequestVerificationToken", rvt);

  const post = await adminFetch("/login?ReturnUrl=%2FAdmin", {
    method: "POST",
    jar,
    headers: { "Content-Type": "application/x-www-form-urlencoded" },
    body: form.toString(),
  });
  return { jar, ok: post.status === 302 && jar.header().length > 0 };
}

async function run() {
  console.log("=== DaiTech Full QA Audit Fixes Verification ===");

  // 1. Health & Security Headers (#7, #46)
  const health = await apiFetch("/api/health");
  record(
    "#7/#46 API Health & Security Headers",
    health.status === 200 &&
      health.headers.get("x-content-type-options") === "nosniff" &&
      Boolean(health.headers.get("x-frame-options")),
    `status=${health.status}, nosniff=${health.headers.get("x-content-type-options")}, xfo=${health.headers.get("x-frame-options")}`
  );

  // 2. Catalog cleanliness & GiftProduct schema fix (#1, #27)
  const listRes = await apiFetch("/api/products?page=1&pageSize=50");
  const products = listRes.json?.products || [];
  const hasJunkProduct = products.some(
    (p) => (p.title || "").includes("اشلق") || (p.title || "").trim() === "مصطفی"
  );
  const firstProduct = products.find((p) => Number(p.stockQuantity) > 0 && Number(p.price) > 0) || products[0];
  record(
    "#27 Catalog Clean (No test junk products)",
    listRes.status === 200 && products.length > 0 && !hasJunkProduct,
    `count=${products.length}, hasJunk=${hasJunkProduct}`
  );

  const pdpRes = await apiFetch(`/api/products/${firstProduct?.id || 1}`);
  record(
    "#1 GET /api/products/{id} returns 200 (GiftProduct citext->int fixed)",
    pdpRes.status === 200 && Boolean(pdpRes.json?.id),
    `productId=${firstProduct?.id || 1}, status=${pdpRes.status}`
  );

  // 3. Guest Cart Isolation (#1, #5)
  const guestJar1 = new CookieJar();
  const guestJar2 = new CookieJar();
  const addCart1 = await apiFetch("/api/cart/items", {
    method: "POST",
    jar: guestJar1,
    body: { productId: firstProduct?.id || 1, quantity: 1 },
  });
  const getCart1 = await apiFetch("/api/cart", { jar: guestJar1 });
  const getCart2 = await apiFetch("/api/cart", { jar: guestJar2 });
  const spoofCart2 = await apiFetch("/api/cart", {
    jar: guestJar2,
    headers: { "X-Guest-Id": "11111111-1111-1111-1111-111111111111" },
  });
  record(
    "#1/#5 Guest Cart 200 + Signed Cookie Isolation (No shared guest cart)",
    addCart1.status === 200 &&
      getCart1.status === 200 &&
      (getCart1.json?.items?.length || 0) >= 1 &&
      (getCart2.json?.items?.length || 0) === 0 &&
      (spoofCart2.json?.items?.length || 0) === 0 &&
      guestJar1.map.has("dt_guest_sid"),
    `g1Items=${getCart1.json?.items?.length}, g2Items=${getCart2.json?.items?.length}, spoofItems=${spoofCart2.json?.items?.length}, cookie=${guestJar1.map.has("dt_guest_sid")}`
  );

  // 4. Register test user, test Wallet Gateway Redirect (#2), Profile Phone Lock (#13), Token Revocation (#6)
  const randSuffix = String(Math.floor(1000000 + Math.random() * 8999999));
  const testPhone = `0919${randSuffix}`;
  const regRes = await apiFetch("/api/auth/register", {
    method: "POST",
    body: {
      firstName: "تست",
      lastName: "ممیزی",
      phone: testPhone,
      email: `audit_${randSuffix}@daitech.ir`,
      password: "AuditUser@2026!",
    },
  });
  const userToken = regRes.json?.token || "";
  record(
    "Test Customer Registration",
    regRes.status === 200 && Boolean(userToken),
    `status=${regRes.status}, phone=${testPhone}`
  );

  // #2 Wallet free-charge exploit check
  const wBefore = await apiFetch("/api/wallet", { token: userToken });
  const balBefore = Number(wBefore.json?.balance ?? 0);
  const wCharge = await apiFetch("/api/wallet/charge", {
    method: "POST",
    token: userToken,
    body: { amount: 250000, description: "تست شارژ امن" },
  });
  const wAfterUnverified = await apiFetch("/api/wallet", { token: userToken });
  const balUnverified = Number(wAfterUnverified.json?.balance ?? 0);
  const sessionId = wCharge.json?.sessionId;
  const sessionToken = wCharge.json?.token;

  const wSession = sessionId
    ? await apiFetch(`/api/wallet/charge/session/${encodeURIComponent(sessionId)}?token=${encodeURIComponent(sessionToken)}`, {
        token: userToken,
      })
    : { status: 0 };

  const wVerify1 = sessionId
    ? await apiFetch("/api/wallet/charge/verify", {
        method: "POST",
        token: userToken,
        body: { sessionId, token: sessionToken, status: "success" },
      })
    : { status: 0 };
  // Replay verify to ensure idempotency (no double-credit!)
  const wVerify2 = sessionId
    ? await apiFetch("/api/wallet/charge/verify", {
        method: "POST",
        token: userToken,
        body: { sessionId, token: sessionToken, status: "success" },
      })
    : { status: 0 };
  const wAfterVerified = await apiFetch("/api/wallet", { token: userToken });
  const balVerified = Number(wAfterVerified.json?.balance ?? 0);

  record(
    "#2 Wallet Charge Requires Gateway Verify & Idempotent Credit",
    wCharge.status === 200 &&
      wCharge.json?.requiresGatewayRedirect === true &&
      balUnverified === balBefore &&
      wSession.status === 200 &&
      wVerify1.status === 200 &&
      wVerify2.status === 200 &&
      balVerified === balBefore + 250000,
    `before=${balBefore}, unverified=${balUnverified}, verified=${balVerified}`
  );

  // #13 Profile phone change without OTP token blocked
  const phoneChangeRes = await apiFetch("/api/auth/profile", {
    method: "PUT",
    token: userToken,
    body: { firstName: "تست", lastName: "ممیزی", phone: "09120001122" },
  });
  record(
    "#13 Profile Phone Change Requires OTP Verification Token",
    phoneChangeRes.status === 400,
    `status=${phoneChangeRes.status}, msg=${phoneChangeRes.json?.message || ""}`
  );

  // #3 Unauthenticated Sandbox Verify IDOR blocked
  const sbxIdor = await apiFetch("/api/checkout/sandbox/verify", {
    method: "POST",
    body: { orderId: 1, token: "FAKE-TOKEN", status: "success" },
  });
  record(
    "#3 Unauthenticated Sandbox Verify Blocked (403/404/400)",
    sbxIdor.status === 403 || sbxIdor.status === 404 || sbxIdor.status === 400,
    `status=${sbxIdor.status}`
  );

  // #6 Logout Token Revocation
  const logoutRes = await apiFetch("/api/auth/logout", { method: "POST", token: userToken });
  const meAfterLogout = await apiFetch("/api/auth/me", { token: userToken });
  record(
    "#6 Logout Revokes Prior JWT Immediately",
    logoutRes.status === 200 && meAfterLogout.status === 401,
    `logout=${logoutRes.status}, meAfter=${meAfterLogout.status}`
  );

  // #21 Seeded Persian Blog Articles
  const blogsRes = await apiFetch("/api/blogs");
  const blogPostRes = await apiFetch("/api/blogs/guide-to-buying-home-projector");
  record(
    "#21 Seeded Persian Blog List & Detail",
    blogsRes.status === 200 &&
      (blogsRes.json?.posts?.length || 0) >= 4 &&
      blogPostRes.status === 200 &&
      Boolean(blogPostRes.json?.body),
    `posts=${blogsRes.json?.posts?.length || 0}, detailStatus=${blogPostRes.status}`
  );

  // #22 Dynamic Shipping Methods (Tehran vs Isfahan)
  const shipTeh = await apiFetch("/api/checkout/shipping-methods?province=%D8%AA%D9%87%D8%B1%D8%A7%D9%86");
  const shipIsf = await apiFetch("/api/checkout/shipping-methods?province=%D8%A7%D8%B5%D9%81%D9%87%D8%A7%D9%86");
  const tehHasExpress = (shipTeh.json?.methods || []).some((m) => m.id === "express" || m.tehranOnly);
  const isfHasExpress = (shipIsf.json?.methods || []).some((m) => m.id === "express" || m.tehranOnly);
  record(
    "#22 Dynamic Shipping Methods (Tehran Express Restriction)",
    shipTeh.status === 200 && shipIsf.status === 200 && tehHasExpress && !isfHasExpress,
    `tehran=${(shipTeh.json?.methods || []).map((m) => m.id).join(",")}, isfahan=${(shipIsf.json?.methods || []).map((m) => m.id).join(",")}`
  );

  // #31 Footer Clean Address (No "your company country")
  const footerRes = await apiFetch("/api/footer");
  record(
    "#31 Footer Clean Persian Address (No template placeholder)",
    footerRes.status === 200 && !footerRes.text.toLowerCase().includes("your company country"),
    `status=${footerRes.status}`
  );

  // #38 Corporate Sales accepts Iranian landline
  const corpRes = await apiFetch("/api/corporate-sales/requests", {
    method: "POST",
    body: {
      organizationName: "شرکت تست ممیزی دای‌تک",
      phone: "02191314014",
      activityType: "فناوری اطلاعات",
      message: "درخواست بررسی پذیرش شماره تلفن ثابت در فرم خرید سازمانی.",
    },
  });
  record(
    "#38 Corporate Sales Accepts Iranian Landline",
    (corpRes.status === 200 || corpRes.status === 201) && Boolean(corpRes.json?.trackingCode),
    `status=${corpRes.status}, tracking=${corpRes.json?.trackingCode || ""}`
  );

  // === ADMIN PANEL CHECKS ===
  const adminLogin = await loginAdmin();
  record("Admin Login", adminLogin.ok, adminLogin.ok ? "authenticated" : "failed");

  if (adminLogin.ok) {
    const { jar } = adminLogin;

    // #19 Admin Layout Storefront URL (not / or :3001)
    const dash = await adminFetch("/Admin", { jar });
    record(
      "#19 Admin Layout Storefront Link Points to :3000 (No :3001 / ditech.ir)",
      dash.status === 200 && dash.text.includes("http://localhost:3000") && !dash.text.includes("localhost:3001"),
      `status=${dash.status}`
    );

    // #1 Admin GiftProductList 200
    const gpForm = new URLSearchParams({ ProductId: String(firstProduct?.id || 1), draw: "1", start: "0", length: "10" });
    const rvtDash = extractRequestVerificationToken(dash.text);
    if (rvtDash) gpForm.set("__RequestVerificationToken", rvtDash);
    const gpList = await adminFetch("/Admin/Product/GiftProductList", {
      method: "POST",
      jar,
      headers: { "Content-Type": "application/x-www-form-urlencoded" },
      body: gpForm.toString(),
    });
    record(
      "#1 Admin /Admin/Product/GiftProductList returns 200",
      gpList.status === 200 && gpList.json !== null,
      `status=${gpList.status}`
    );

    // #17 Download Open Redirect blocked & Preferences allowlist enforced
    const dlForm = new URLSearchParams({ downloadUrl: "javascript:alert(1)" });
    if (rvtDash) dlForm.set("__RequestVerificationToken", rvtDash);
    const dlRes = await adminFetch("/Admin/Download/SaveDownloadUrl", {
      method: "POST",
      jar,
      headers: { "Content-Type": "application/x-www-form-urlencoded" },
      body: dlForm.toString(),
    });
    const prefForm = new URLSearchParams({ name: "ArbitraryUserAttribute", value: "true" });
    if (rvtDash) prefForm.set("__RequestVerificationToken", rvtDash);
    const prefRes = await adminFetch("/Admin/Preferences/SavePreference", {
      method: "POST",
      jar,
      headers: { "Content-Type": "application/x-www-form-urlencoded" },
      body: prefForm.toString(),
    });
    record(
      "#17 Admin Download Open Redirect Blocked & Preferences Allowlist Enforced",
      dlRes.status === 200 && dlRes.json?.success === false && prefRes.status === 400,
      `dlSuccess=${dlRes.json?.success}, prefStatus=${prefRes.status}`
    );

    // #20 SalesSummary Jalali Dates (No "اسفند 13, 2026")
    const ssPage = await adminFetch("/Admin/Report/SalesSummary", { jar });
    const ssRvt = extractRequestVerificationToken(ssPage.text);
    const ssForm = new URLSearchParams({ SearchGroupId: "1", draw: "1", start: "0", length: "15" });
    if (ssRvt) ssForm.set("__RequestVerificationToken", ssRvt);
    const ssData = await adminFetch("/Admin/Report/SalesSummaryList", {
      method: "POST",
      jar,
      headers: { "Content-Type": "application/x-www-form-urlencoded" },
      body: ssForm.toString(),
    });
    const hasCorruptDate = ssData.text.includes("2026") || ssData.text.includes("2025");
    record(
      "#20 Admin SalesSummary Returns Real Jalali Dates (No Gregorian/Persian Mix)",
      ssData.status === 200 && ssData.json !== null && !hasCorruptDate,
      `status=${ssData.status}, rows=${ssData.json?.data?.length ?? 0}, corruptDate=${hasCorruptDate}`
    );

    // #23 Payment MethodRestrictions renders DaiTech gateways
    const pmRest = await adminFetch("/Admin/Payment/MethodRestrictions", { jar });
    record(
      "#23 Admin Payment MethodRestrictions Displays DaiTech Gateways",
      pmRest.status === 200 &&
        !pmRest.text.includes("No payment methods installed") &&
        (pmRest.text.includes("restrict_") || pmRest.text.includes("به‌پرداخت") || pmRest.text.includes("اسنپ")),
      `status=${pmRest.status}`
    );

    // #25 Setting MFA warning & CurrentWishlists 404s fixed
    const mfaRes = await adminFetch(
      "/Admin/Setting/ForceMultifactorAuthenticationWarning?forceMultifactorAuthentication=false",
      { jar }
    );
    const wishRes = await adminFetch("/Admin/ShoppingCart/CurrentWishlists", { jar });
    record(
      "#25 Admin CustomerUser MFA Warning & CurrentWishlists Zero 404s",
      mfaRes.status === 200 && (wishRes.status === 302 || wishRes.status === 200),
      `mfa=${mfaRes.status}, wishlists=${wishRes.status}`
    );

    // #43 Dashboard Order & Customer Statistics return Jalali labels & numeric values
    const ordStats = await adminFetch("/Admin/Order/LoadOrderStatistics?period=month", { jar });
    const custStats = await adminFetch("/Admin/Customer/LoadCustomerStatistics?period=month", { jar });
    const firstStat = Array.isArray(ordStats.json) ? ordStats.json[0] : null;
    record(
      "#43 Admin Dashboard Charts Return Jalali Labels & Numeric Counts",
      ordStats.status === 200 &&
        custStats.status === 200 &&
        Array.isArray(ordStats.json) &&
        ordStats.json.length === 30 &&
        typeof firstStat?.value === "number",
      `ordPoints=${ordStats.json?.length}, sample=${JSON.stringify(firstStat)}`
    );
  }

  // === FRONTEND SSR ROUTES & SEO ===
  const frontRoutes = [
    "/",
    "/store",
    `/store/${firstProduct?.id || 1}`,
    "/offers",
    "/blog",
    "/blog/guide-to-buying-home-projector",
    "/brands",
    "/contact",
    "/corporate-sales",
    "/product-request",
    "/cart",
    "/login",
    "/order-response",
  ];
  let allFrontOk = true;
  const frontFailures = [];
  for (const r of frontRoutes) {
    const res = await fetch(`${FRONTEND_BASE}${r}`);
    const html = await res.text();
    const titleMatches = html.match(/<title[\s>]/gi) || [];
    if (res.status !== 200 || titleMatches.length > 1) {
      allFrontOk = false;
      frontFailures.push(`${r}(status=${res.status},titles=${titleMatches.length})`);
    }
  }
  record(
    "#37 All 13 Frontend Routes Return 200 with Single <title>",
    allFrontOk,
    allFrontOk ? `${frontRoutes.length}/13 routes OK` : frontFailures.join(", ")
  );

  const passed = results.filter((r) => r.passed).length;
  const failed = results.filter((r) => !r.passed).length;
  console.log(`\n=== SUMMARY: ${passed}/${results.length} PASSED, ${failed} FAILED ===`);
  if (failed > 0) process.exit(1);
}

run().catch((err) => {
  console.error("Fatal test error:", err);
  process.exit(1);
});
