#!/usr/bin/env python3
"""
Automated verification test for Admin Kendo NumericTextBox spinner arrows & CSS assets.
Verifies:
1. /css/admin/daitech-rtl.css?v=daitech5 returns HTTP 200 and contains Font Awesome 5 spinner rules.
2. Admin layout references daitech-rtl.css?v=daitech5 (cache-busted).
3. /Admin/Currency/Edit/12 renders #Rate as a Kendo NumericTextBox with HTTP 200.
"""

import os
import re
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
    print("=== Admin Kendo NumericTextBox Spinner Test ===")
    session = SimpleAdminSession()

    # 1. Verify daitech-rtl.css serves Font Awesome 5 spinner rules
    status, _, css = session.request("GET", f"{ADMIN_BASE}/css/admin/daitech-rtl.css?v=daitech5")
    assert status == 200, f"CSS returned {status}"
    assert "Font Awesome 5 Free" in css, "Missing Font Awesome 5 Free rule in daitech-rtl.css"
    assert r'content: "\f077"' in css and r'content: "\f078"' in css, "Missing up/down chevron icons"
    assert ".k-numerictextbox .k-numeric-wrap > .k-select" in css, "Missing .k-select layout rule"
    print("[PASS] 1. /css/admin/daitech-rtl.css?v=daitech5 serves Font Awesome 5 spinner rules")

    # 2. Login to Admin
    status, _, login_html = session.request("GET", f"{ADMIN_BASE}/login")
    assert status == 200
    m = re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"', login_html)
    assert m, "Missing antiforgery token on /login"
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

    # 3. Verify /Admin/Currency/Edit/12 loads v=daitech5 and kendoNumericTextBox #Rate
    status, _, edit_html = session.request("GET", f"{ADMIN_BASE}/Admin/Currency/Edit/12")
    assert status == 200
    assert "daitech-rtl.css?v=daitech5" in edit_html, "Layout is not loading daitech-rtl.css?v=daitech5"
    assert 'id="Rate"' in edit_html and "kendoNumericTextBox" in edit_html, "Missing #Rate kendoNumericTextBox"
    print("[PASS] 3. /Admin/Currency/Edit/12 loads cache-busted CSS and #Rate kendoNumericTextBox")
    print("=== ALL ADMIN NUMERIC SPINNER CHECKS PASSED ===")


if __name__ == "__main__":
    run()
