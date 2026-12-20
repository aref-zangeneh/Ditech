#!/usr/bin/env python3
"""
Automated verification test for global minimal Admin tables across the entire Admin Panel.
Verifies:
1. /css/admin/daitech-rtl.css serves the global minimal table rules & ellipsis truncation.
2. Key Admin table pages all return HTTP 200 and load the updated CSS (?v=daitech8) + auto-tooltip script.
"""

import os
import re
import urllib.request
import urllib.parse

ADMIN_BASE = os.environ.get("ADMIN_BASE", "http://localhost:5002")
ADMIN_EMAIL = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
ADMIN_PASSWORD = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")

ADMIN_TABLE_PAGES = [
    "/Admin/Order/List",
    "/Admin/Product/List",
    "/Admin/Customer/List",
    "/Admin/ProductReview/List",
    "/Admin/Currency/List",
    "/Admin/Payment/Methods",
    "/Admin/Blog/List",
]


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
    print("=== Global Admin Minimal Tables Verification ===")
    session = SimpleAdminSession()

    # 1. Verify global minimal table CSS rules
    status, _, css = session.request("GET", f"{ADMIN_BASE}/css/admin/daitech-rtl.css?v=daitech8")
    assert status == 200
    assert ".content .card table.dataTable" in css
    assert ".content .card table.table" in css
    assert "text-overflow: ellipsis" in css
    assert ".dataTables_paginate .paginate_button.active .page-link" in css
    print("[PASS] 1. Global minimal table CSS & ellipsis rules verified")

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

    # 3. Verify all major Admin table pages load HTTP 200 with v=daitech8 & tooltip helper
    for path in ADMIN_TABLE_PAGES:
        status, _, html = session.request("GET", f"{ADMIN_BASE}{path}")
        assert status == 200, f"{path} returned HTTP {status}"
        assert "daitech-rtl.css?v=daitech8" in html, f"{path} missing daitech-rtl.css?v=daitech8"
        assert "applyDaitechTableTooltips" in html, f"{path} missing auto-tooltip script"
        print(f"[PASS] 3. {path} -> HTTP 200 with global minimal table CSS & tooltips")

    print("=== ALL GLOBAL ADMIN TABLE CHECKS PASSED ===")


if __name__ == "__main__":
    run()
