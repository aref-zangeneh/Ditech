import assert from 'node:assert/strict';
import fs from 'node:fs';
import http from 'node:http';
import path from 'node:path';

const ADMIN_BASE = process.env.ADMIN_BASE || 'http://localhost:5002';
const HOST_HEADER = process.env.HOST_HEADER || '';
const ADMIN_EMAIL = process.env.ADMIN_EMAIL || 'admin@daitech.ir';
const ADMIN_PASSWORD = process.env.ADMIN_PASSWORD || 'Daitech@Admin2026!';
const STAGE_XLSX = process.env.STAGE_XLSX || '';

function rawHttpRequest(urlStr, { method = 'GET', headers = {}, body } = {}) {
  return new Promise((resolve, reject) => {
    const u = new URL(urlStr);
    const reqHeaders = { ...headers };
    if (HOST_HEADER) reqHeaders['Host'] = HOST_HEADER;
    const req = http.request({
      hostname: u.hostname,
      port: u.port || 80,
      path: u.pathname + u.search,
      method,
      headers: reqHeaders,
    }, (res) => {
      const chunks = [];
      res.on('data', (c) => chunks.push(c));
      res.on('end', () => {
        const buf = Buffer.concat(chunks);
        resolve({
          status: res.statusCode || 0,
          headers: {
            get: (k) => {
              const v = res.headers[k.toLowerCase()];
              return Array.isArray(v) ? v.join(', ') : (v ?? null);
            },
            getSetCookie: () => {
              const sc = res.headers['set-cookie'];
              return Array.isArray(sc) ? sc : (sc ? [sc] : []);
            },
          },
          text: async () => buf.toString('utf8'),
          json: async () => JSON.parse(buf.toString('utf8')),
          arrayBuffer: async () => buf.buffer.slice(buf.byteOffset, buf.byteOffset + buf.byteLength),
        });
      });
    });
    req.on('error', reject);
    if (body) req.write(body);
    req.end();
  });
}

class CookieSession {
  constructor() {
    this.cookies = new Map();
  }
  storeFrom(res) {
    const setCookies = typeof res.headers.getSetCookie === 'function'
      ? res.headers.getSetCookie()
      : (res.headers.get('set-cookie') ? [res.headers.get('set-cookie')] : []);
    for (const sc of setCookies) {
      const pair = sc.split(';')[0];
      const eq = pair.indexOf('=');
      if (eq > 0) {
        const k = pair.slice(0, eq).trim();
        const v = pair.slice(eq + 1).trim();
        if (!v || /expires=Thu,\s*01 Jan 1970/i.test(sc)) this.cookies.delete(k);
        else this.cookies.set(k, v);
      }
    }
  }
  header() {
    return Array.from(this.cookies.entries()).map(([k, v]) => `${k}=${v}`).join('; ');
  }
  async fetch(url, opts = {}) {
    const maxRedirects = 8;
    let currentUrl = url.startsWith('http') ? url : `${ADMIN_BASE}${url}`;
    let method = opts.method || 'GET';
    let body = opts.body;
    let headers = { ...(opts.headers || {}) };

    // Convert FormData to Buffer when using node:http with HOST_HEADER
    if (HOST_HEADER && typeof FormData !== 'undefined' && body instanceof FormData) {
      const tmpReq = new Response(body);
      const ct = tmpReq.headers.get('content-type');
      const ab = await tmpReq.arrayBuffer();
      body = Buffer.from(ab);
      headers['Content-Type'] = ct;
      headers['Content-Length'] = String(body.length);
    } else if (HOST_HEADER && typeof body === 'string') {
      body = Buffer.from(body, 'utf8');
      headers['Content-Length'] = String(body.length);
    }

    for (let i = 0; i < maxRedirects; i++) {
      const h = { ...headers };
      const c = this.header();
      if (c) h['Cookie'] = c;
      const res = HOST_HEADER
        ? await rawHttpRequest(currentUrl, { method, headers: h, body })
        : await fetch(currentUrl, { method, headers: h, body, redirect: 'manual' });
      this.storeFrom(res);
      if (opts.noRedirect) return res;
      if ([301, 302, 303, 307, 308].includes(res.status)) {
        const loc = res.headers.get('location');
        if (!loc) return res;
        let nextUrl = loc.startsWith('http') ? loc : new URL(loc, currentUrl).toString();
        if (HOST_HEADER) {
          const parsedNext = new URL(nextUrl);
          const baseU = new URL(ADMIN_BASE);
          parsedNext.hostname = baseU.hostname;
          parsedNext.port = baseU.port;
          nextUrl = parsedNext.toString();
        }
        currentUrl = nextUrl;
        if (res.status === 303 || ((res.status === 301 || res.status === 302) && method === 'POST')) {
          method = 'GET';
          body = undefined;
          delete headers['Content-Type'];
          delete headers['Content-Length'];
        }
        continue;
      }
      return res;
    }
    throw new Error(`Too many redirects for ${url}`);
  }
}

function extractToken(html) {
  const m = html.match(/name="__RequestVerificationToken"[^>]*value="([^"]+)"/i)
    || html.match(/value="([^"]+)"[^>]*name="__RequestVerificationToken"/i);
  assert.ok(m && m[1], 'Anti-forgery token not found in HTML');
  return m[1];
}

const results = [];
async function test(name, fn) {
  try {
    await fn();
    results.push({ name, ok: true });
    console.log(`✅ PASS: ${name}`);
  } catch (err) {
    results.push({ name, ok: false, error: err?.message || String(err) });
    console.error(`❌ FAIL: ${name} -> ${err?.message || err}`);
  }
}

async function loginAdmin(session) {
  const loginPage = await session.fetch('/login?ReturnUrl=%2FAdmin');
  assert.equal(loginPage.status, 200);
  const html = await loginPage.text();
  const token = extractToken(html);

  const form = new URLSearchParams();
  form.set('Email', ADMIN_EMAIL);
  form.set('Password', ADMIN_PASSWORD);
  form.set('RememberMe', 'false');
  form.set('__RequestVerificationToken', token);

  const res = await session.fetch('/login?ReturnUrl=%2FAdmin', {
    method: 'POST',
    headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
    body: form.toString(),
  });
  const body = await res.text();
  assert.equal(res.status, 200);
  assert.ok(body.includes('Admin') && !body.includes('name="Password"'), 'Expected authenticated Admin dashboard');
}

const session = new CookieSession();
let exportedProductsXlsx = null;

await test('01. SuperAdmin login to Admin Panel', async () => {
  await loginAdmin(session);
});

await test('02. Content Management: SMSTemplate List has Add New & Create/Edit/Delete works end-to-end', async () => {
  const listRes = await session.fetch('/Admin/SMSTemplate/List');
  assert.equal(listRes.status, 200);
  const listHtml = await listRes.text();
  assert.ok(listHtml.includes('/Admin/SMSTemplate/Create'), 'SMSTemplate/List must render Add New link');

  const createGet = await session.fetch('/Admin/SMSTemplate/Create');
  assert.equal(createGet.status, 200);
  const createHtml = await createGet.text();
  const token = extractToken(createHtml);

  const uniqueName = `DT_QA_SMS_${Date.now()}`;
  const form = new URLSearchParams();
  form.set('__RequestVerificationToken', token);
  form.set('Name', uniqueName);
  form.set('Body', 'پیام تست خودکار دای‌تک %Order.OrderNumber%');
  form.set('SMSAccountId', '0');
  form.set('IsActive', 'true');
  form.set('save-continue', 'save-continue');

  const createPost = await session.fetch('/Admin/SMSTemplate/Create', {
    method: 'POST',
    headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
    body: form.toString(),
  });
  assert.equal(createPost.status, 200);
  const editHtml = await createPost.text();
  assert.ok(editHtml.includes(uniqueName), 'Created SMS template should open on Edit page with its name');
  const idMatch = editHtml.match(/name="Id"[^>]*value="(\d+)"/i) || editHtml.match(/action="\/Admin\/SMSTemplate\/Delete\/(\d+)"/i);
  assert.ok(idMatch && Number(idMatch[1]) > 0, 'Created SMS template must have positive ID');
  const createdId = Number(idMatch[1]);

  // Clean up created SMS template and verify it is actually removed
  const delTok = extractToken(editHtml);
  const delForm = new URLSearchParams();
  delForm.set('__RequestVerificationToken', delTok);
  const delRes = await session.fetch(`/Admin/SMSTemplate/Delete/${createdId}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
    body: delForm.toString(),
  });
  assert.equal(delRes.status, 200);
  const afterDelHtml = await delRes.text();
  assert.ok(!afterDelHtml.includes('thisaccountisinuse') && !afterDelHtml.includes('atleastoneaccountisrequired'), 'SMS template deletion must not fail with legacy account-in-use errors');
  const checkEdit = await session.fetch(`/Admin/SMSTemplate/Edit/${createdId}`, { noRedirect: true });
  assert.equal(checkEdit.status, 302, 'Deleted SMS template Edit URL should redirect back to List');
});

await test('03. Content Management: MessageTemplate List has Add New & Create/Edit/Delete works end-to-end', async () => {
  const listRes = await session.fetch('/Admin/MessageTemplate/List');
  assert.equal(listRes.status, 200);
  const listHtml = await listRes.text();
  assert.ok(listHtml.includes('/Admin/MessageTemplate/Create'), 'MessageTemplate/List must render Add New link');

  const createGet = await session.fetch('/Admin/MessageTemplate/Create');
  assert.equal(createGet.status, 200);
  const createHtml = await createGet.text();
  assert.ok(createHtml.includes('id="Name"') && !createHtml.includes('type="hidden" id="Name"'), 'MessageTemplate Create must render editable Name input');
  const token = extractToken(createHtml);

  const uniqueName = `DT.QA.Email.${Date.now()}`;
  const form = new URLSearchParams();
  form.set('__RequestVerificationToken', token);
  form.set('Name', uniqueName);
  form.set('Subject', 'موضوع تست خودکار دای‌تک');
  form.set('Body', '<p>متن تست خودکار قالب پیام دای‌تک</p>');
  form.set('IsActive', 'true');
  form.set('SendImmediately', 'true');
  form.set('EmailAccountId', '1');
  form.set('save-continue', 'save-continue');

  const createPost = await session.fetch('/Admin/MessageTemplate/Create', {
    method: 'POST',
    headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
    body: form.toString(),
  });
  assert.equal(createPost.status, 200);
  const editHtml = await createPost.text();
  assert.ok(editHtml.includes(uniqueName), 'Created Message template should open on Edit page with its name');
  const idMatch = editHtml.match(/action="\/Admin\/MessageTemplate\/Delete\/(\d+)"/i) || editHtml.match(/name="Id"[^>]*value="(\d+)"/i);
  assert.ok(idMatch && Number(idMatch[1]) > 0, 'Created Message template must have positive ID');
  const createdId = Number(idMatch[1]);

  // Clean up created Message template
  const delTok = extractToken(editHtml);
  const delForm = new URLSearchParams();
  delForm.set('__RequestVerificationToken', delTok);
  const delRes = await session.fetch(`/Admin/MessageTemplate/Delete/${createdId}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
    body: delForm.toString(),
  });
  assert.equal(delRes.status, 200);
});

await test('04. Content Management: Topic & Blog List pages render Add New buttons', async () => {
  for (const [url, expected] of [
    ['/Admin/Topic/List', '/Admin/Topic/Create'],
    ['/Admin/Blog/BlogPosts', '/Admin/Blog/Create'],
  ]) {
    const res = await session.fetch(url);
    assert.equal(res.status, 200, `${url} should return 200`);
    const html = await res.text();
    assert.ok(html.includes(expected), `${url} must contain Add New link ${expected}`);
  }
});

await test('05. Legacy Excel UI removed across Admin Panel; only DaiTech Universal Excel system remains', async () => {
  const cleanedRoutes = [
    '/Admin/Product/List',
    '/Admin/Category/List',
    '/Admin/Manufacturer/List',
    '/Admin/Order/List',
    '/Admin/Customer/List',
    '/Admin/CustomerClub/List',
    '/Admin/NewsLetterSubscription/List',
    '/Admin/StateProvince/List',
    '/Admin/Wallet/List',
    '/Admin/Report/SalesSummary',
    '/Admin/Report/Bestsellers',
    '/Admin/Report/SellingProducts',
    '/Admin/Report/BestCustomersByNumberOfOrders',
    '/Admin/Report/CustomerWithNoOrders',
  ];
  const forbiddenLegacyMarkers = [
    'id="importexcel-window"',
    'id="importexcelPrice-window"',
    'id="importcsv-window"',
    'id="importzone-window"',
    'name="exportexcel-all"',
    'name="exportxml-all"',
    'name="exportcsv"',
    'name="importexcel"',
    'name="importcsv"',
    'id="export-excel-selected-form"',
    'id="export-xml-selected-form"',
    'id="export-excel-price-selected-form"',
    'ExportSellingProductExcelAll',
    'ExportExcelBestCustomersByNumberOfOrders',
  ];

  for (const route of cleanedRoutes) {
    const res = await session.fetch(route);
    assert.equal(res.status, 200, `${route} should return 200`);
    const html = await res.text();
    for (const marker of forbiddenLegacyMarkers) {
      assert.ok(!html.includes(marker), `${route} must NOT contain legacy Excel/CSV marker: ${marker}`);
    }
    assert.ok(html.includes('id="dt-universal-excel-modal"'), `${route} must render DaiTech Universal Excel modal`);
    assert.ok(html.includes('id="dt-excel-pick-btn"'), `${route} must render DaiTech Universal Excel file picker`);
    assert.ok(html.includes('id="dt-universal-excel-form"'), `${route} must render DaiTech Universal Excel form`);
  }

  const prodHtml = await (await session.fetch('/Admin/Product/List')).text();
  const formBlock = prodHtml.slice(prodHtml.indexOf('id="dt-universal-excel-form"'), prodHtml.indexOf('id="dt-universal-excel-form"') + 700);
  assert.ok(formBlock.includes('__RequestVerificationToken'), 'Universal Excel form must include its own AntiForgeryToken');
});

await test('06. Product Excel Export & Universal Import (.xlsx) succeed with 0 errors', async () => {
  const expRes = await session.fetch('/Admin/AdminExcel/Export?entity=product');
  assert.equal(expRes.status, 200);
  exportedProductsXlsx = Buffer.from(await expRes.arrayBuffer());
  assert.ok(exportedProductsXlsx.length > 4000, `Exported products.xlsx too small: ${exportedProductsXlsx.length}`);
  assert.equal(exportedProductsXlsx[0], 0x50, 'Exported file must start with PK zip magic byte');
  assert.equal(exportedProductsXlsx[1], 0x4B, 'Exported file must start with PK zip magic byte');

  if (STAGE_XLSX) {
    fs.mkdirSync(path.dirname(STAGE_XLSX), { recursive: true });
    fs.writeFileSync(STAGE_XLSX, exportedProductsXlsx);
  }

  // Get antiforgery token from a page WITHOUT a POST form (e.g. SMSTemplate/List) to verify universal form token!
  const smsListHtml = await (await session.fetch('/Admin/SMSTemplate/List')).text();
  const token = extractToken(smsListHtml);

  const fd = new FormData();
  fd.append('entity', 'product');
  fd.append('__RequestVerificationToken', token);
  fd.append('file', new Blob([exportedProductsXlsx], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' }), 'products.xlsx');

  const impRes = await session.fetch('/Admin/AdminExcel/Import', {
    method: 'POST',
    headers: { 'RequestVerificationToken': token, 'X-Requested-With': 'XMLHttpRequest' },
    body: fd,
  });
  assert.equal(impRes.status, 200);
  const json = await impRes.json();
  assert.equal(json.Success, true, `Universal product import failed: ${JSON.stringify(json)}`);
  assert.ok(json.UpdatedCount >= 1, `Expected UpdatedCount >= 1, got ${json.UpdatedCount}`);
  assert.equal(json.ErrorCount, 0, `Expected 0 errors, got ${JSON.stringify(json.Errors)}`);
});

await test('07. Product Excel Import supports UTF-8 CSV and rejects legacy .xls with clear Persian error', async () => {
  const prodHtml = await (await session.fetch('/Admin/Product/List')).text();
  const token = extractToken(prodHtml);

  // CSV test (idempotent: only Published column on product ID 1)
  const csvContent = '\uFEFFشناسه محصول,منتشر شده\n1,بله\n';
  const fdCsv = new FormData();
  fdCsv.append('entity', 'product');
  fdCsv.append('__RequestVerificationToken', token);
  fdCsv.append('file', new Blob([Buffer.from(csvContent, 'utf8')], { type: 'text/csv' }), 'products_partial.csv');

  const csvRes = await session.fetch('/Admin/AdminExcel/Import', {
    method: 'POST',
    headers: { 'RequestVerificationToken': token, 'X-Requested-With': 'XMLHttpRequest' },
    body: fdCsv,
  });
  assert.equal(csvRes.status, 200);
  const csvJson = await csvRes.json();
  assert.equal(csvJson.Success, true, `CSV import failed: ${JSON.stringify(csvJson)}`);
  assert.equal(csvJson.UpdatedCount, 1);
  assert.equal(csvJson.ErrorCount, 0);

  // Legacy .xls OLE2 test
  const fakeXls = Buffer.from([0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1, 0x00, 0x00]);
  const fdXls = new FormData();
  fdXls.append('entity', 'product');
  fdXls.append('__RequestVerificationToken', token);
  fdXls.append('file', new Blob([fakeXls], { type: 'application/vnd.ms-excel' }), 'old.xls');

  const xlsRes = await session.fetch('/Admin/AdminExcel/Import', {
    method: 'POST',
    headers: { 'RequestVerificationToken': token, 'X-Requested-With': 'XMLHttpRequest' },
    body: fdXls,
  });
  assert.equal(xlsRes.status, 200);
  const xlsJson = await xlsRes.json();
  assert.equal(xlsJson.Success, false);
  assert.ok(xlsJson.Message.includes('فرمت قدیمی') && !xlsJson.Message.includes('valid Package'), `Expected Persian .xls message, got: ${xlsJson.Message}`);
});

await test('08. Classic Product/ImportExcel & Product/UpdatetExcelPrice both succeed with exported products.xlsx', async () => {
  const prodHtml = await (await session.fetch('/Admin/Product/List')).text();
  const token = extractToken(prodHtml);

  const fd1 = new FormData();
  fd1.append('__RequestVerificationToken', token);
  fd1.append('importexcelfile', new Blob([exportedProductsXlsx], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' }), 'products.xlsx');

  const res1 = await session.fetch('/Admin/Product/ImportExcel', {
    method: 'POST',
    headers: { 'RequestVerificationToken': token, 'X-Requested-With': 'XMLHttpRequest' },
    body: fd1,
  });
  assert.equal(res1.status, 200);
  const j1 = await res1.json();
  assert.equal(j1.Success, true, `Product/ImportExcel failed: ${JSON.stringify(j1)}`);
  assert.equal(j1.ErrorCount, 0);

  // UpdatetExcelPrice should gracefully process universal products.xlsx via flexible importer!
  const fd2 = new FormData();
  fd2.append('__RequestVerificationToken', token);
  fd2.append('importpriceexcelfile', new Blob([exportedProductsXlsx], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' }), 'products.xlsx');

  const res2 = await session.fetch('/Admin/Product/UpdatetExcelPrice', {
    method: 'POST',
    headers: { 'RequestVerificationToken': token },
    body: fd2,
  });
  assert.equal(res2.status, 200);
  const html2 = await res2.text();
  assert.ok(!html2.includes('NotFixedExcelFile'), 'UpdatetExcelPrice must not fail with NotFixedExcelFile on universal products.xlsx');
  assert.ok(html2.includes('dt-pending-excel-report') || html2.includes('به‌روزرسانی'), 'UpdatetExcelPrice should deliver import report');
});

await test('09. Panel-wide Delete Double-Confirmation modal wired across SMS, DataTables, Footer, Blog & SocialLinks', async () => {
  const smsHtml = await (await session.fetch('/Admin/SMS/Create')).text();
  assert.ok(smsHtml.includes('id="dt-global-delete-confirm-modal"'), 'Global delete confirmation modal must be rendered in Admin layout');
  assert.ok(smsHtml.includes('window.daitechConfirmDelete'), 'window.daitechConfirmDelete helper must be defined');
  assert.ok(smsHtml.includes('تأیید حذف شماره پیامکی'), 'SMS sender line removal must trigger double-confirmation modal');

  const taxHtml = await (await session.fetch('/Admin/Tax/Categories')).text();
  assert.ok(taxHtml.includes('window.daitechConfirmDelete'), 'DataTables RenderButtonRemove grids must use daitechConfirmDelete');

  for (const url of ['/Admin/FooterSettings', '/Admin/Blog/BlogPosts', '/Admin/SocialLinks']) {
    const html = await (await session.fetch(url)).text();
    assert.ok(!html.includes('onsubmit="return confirm('), `${url} should not rely on native browser confirm()`);
  }
});

const failed = results.filter(r => !r.ok);
console.log(`\nSummary: ${results.length - failed.length}/${results.length} tests passed.`);
if (failed.length > 0) {
  process.exit(1);
}
