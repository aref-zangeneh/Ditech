#!/usr/bin/env python3
"""
Automated verification test for Admin Orders List (/Admin/Order/List) minimal redesign & ellipsis rendering.
Verifies:
1. /css/admin/daitech-rtl.css contains #orders-grid minimal styling & .dt-cell-ellipsis rules.
2. /Admin/Order/List loads HTTP 200 with all custom renderers (ellipsis, badges, Persian payment chip).
3. POST /Admin/Order/OrderList returns HTTP 200 with valid JSON rows.
"""

import os
import re
import json
import urllib.request
import urllib.parse

ADMIN_BASE = os.environ.get("ADMIN_BASE", "http://localhost:5002")
ADMIN_EMAIL = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
ADMIN_PASSWORD = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")


class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        return None


class SimpleAdminSession:
    def __init__(self):
        self.cookies: dict[str, str] = {}
        self.opener = urllib.request.build_opener(NoRedirect())

    def _capture_cookies(self, headers):
        for raw in headers.get_all("Set-Cookie") or []:
            pair = raw.split(";", 1)[0].strip()
            if "=" in pair:
                k, v = pair.split("=", 1)
                self.cookies[k.strip()] = v.strip()

    def request(self, method: str, url: str, data=None, headers=None, follow_redirects=True):
        hdrs = {
            "User-Agent": "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36",
            **(headers or {}),
        }
        if self.cookies:
            hdrs["Cookie"] = "; ".join(f"{k}={v}" for k, v in self.cookies.items())
        req = urllib.request.Request(url, data=data, method=method, headers=hdrs)
        try:
            resp = self.opener.open(req, timeout=15)
            self._capture_cookies(resp.headers)
            return resp.status, resp.geturl(), resp.read().decode("utf-8", errors="replace")
        except urllib.error.HTTPError as err:
            self._capture_cookies(err.headers)
            if follow_redirects and err.code in (301, 302, 303, 307, 308):
                loc = err.headers.get("Location")
                if loc:
                    return self.request("GET", urllib.parse.urljoin(url, loc), follow_redirects=True)
            raise AssertionError(f"HTTP {err.code} on {method} {url}")


def run():
    print("=== Admin Orders Table Minimal UI & Ellipsis Test ===")
    session = SimpleAdminSession()

    # 1. Verify CSS rules exist
    status, _, css = session.request("GET", f"{ADMIN_BASE}/css/admin/daitech-rtl.css")
    assert status == 200
    assert "#orders-grid" in css and ".dt-cell-ellipsis" in css and "text-overflow: ellipsis" in css
    assert ".dt-order-pill" in css and ".dt-payment-chip" in css
    assert ".dt-orders-summary-bar" in css and ".dt-summary-chip" in css
    print("[PASS] 1. Minimal #orders-grid, ellipsis & compact summary-bar CSS rules served")

    # 2. Admin login
    _, _, login_html = session.request("GET", f"{ADMIN_BASE}/login")
    m = re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"', login_html)
    assert m, "Missing antiforgery token"
    form = urllib.parse.urlencode(
        {
            "Email": ADMIN_EMAIL,
            "Password": ADMIN_PASSWORD,
            "RememberMe": "false",
            "__RequestVerificationToken": m.group(1),
        }
    ).encode("utf-8")
    status, final_url, _ = session.request(
        "POST",
        f"{ADMIN_BASE}/login",
        data=form,
        headers={"Content-Type": "application/x-www-form-urlencoded"},
    )
    assert status == 200 and "/login" not in final_url.lower()
    print("[PASS] 2. Admin login succeeded")

    # 3. GET /Admin/Order/List
    status, _, html = session.request("GET", f"{ADMIN_BASE}/Admin/Order/List")
    assert status == 200
    for fn in [
        "renderColumnOrderNumber",
        "renderColumnOrderStatus",
        "renderColumnPaymentStatus",
        "renderColumnCustomer",
        "renderColumnTruncatedText",
        "renderColumnOrderTotal",
        "renderColumnPaymentMethod",
    ]:
        assert fn in html, f"Missing renderer {fn} in /Admin/Order/List"
    assert 'id="orders-summary-bar"' in html, "Missing compact #orders-summary-bar"
    print("[PASS] 3. /Admin/Order/List renders all custom minimal/ellipsis renderers & compact summary bar")

    # 4. POST /Admin/Order/OrderList DataTables JSON
    m2 = re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"', html)
    assert m2
    grid_form = urllib.parse.urlencode(
        {
            "Draw": "1",
            "Start": "0",
            "Length": "15",
            "Page": "1",
            "PageSize": "15",
            "__RequestVerificationToken": m2.group(1),
        }
    ).encode("utf-8")
    status, _, body = session.request(
        "POST",
        f"{ADMIN_BASE}/Admin/Order/OrderList",
        data=grid_form,
        headers={"Content-Type": "application/x-www-form-urlencoded"},
    )
    assert status == 200
    payload = json.loads(body)
    rows = payload.get("Data") or payload.get("data") or []
    assert len(rows) > 0, "Expected at least 1 order row"
    print(f"[PASS] 4. POST /Admin/Order/OrderList returned {len(rows)} order rows cleanly")
    print("=== ALL ADMIN ORDERS TABLE CHECKS PASSED ===")


if __name__ == "__main__":
    run()
