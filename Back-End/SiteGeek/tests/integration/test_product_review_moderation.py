#!/usr/bin/env python3
"""
End-to-End Integration Test for Product Review Moderation (Storefront API + Admin Panel).

Covers:
1. Storefront POST /api/products/{id}/reviews creates an unapproved review (IsApproved=false).
2. Unapproved review is NOT returned by public GET /api/products/{id}/reviews.
3. Admin login + GET /Admin/ProductReview/List + POST /Admin/ProductReview/List (DataTables Ajax).
4. Admin GET & POST /Admin/ProductReview/Edit/{id} with IsApproved=true and EMPTY ReplyText=""
   (regression test for PostgresException 23502 NOT NULL constraint on ReplyText).
5. Approved review IS returned by public GET /api/products/{id}/reviews.
6. Admin POST /Admin/ProductReview/DisapproveSelected hides review again.
7. Admin POST /Admin/ProductReview/ApproveSelected republishes review.
8. Admin POST /Admin/ProductReview/Delete/{id} cleans up the test review.
"""

import os
import re
import sys
import json
import urllib.request
import urllib.parse
import http.cookiejar

API_BASE = os.environ.get("API_BASE", "http://localhost:5001")
ADMIN_BASE = os.environ.get("ADMIN_BASE", "http://localhost:5002")
ADMIN_EMAIL = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
ADMIN_PASSWORD = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
PRODUCT_ID = int(os.environ.get("TEST_PRODUCT_ID", "1"))


class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        return None


class SimpleAdminSession:
    """Minimal stdlib HTTP session that preserves cookies cleanly on http://localhost."""

    def __init__(self):
        self.cookies: dict[str, str] = {}
        self.opener = urllib.request.build_opener(NoRedirect())

    def _capture_cookies(self, headers):
        for raw in headers.get_all("Set-Cookie") or []:
            pair = raw.split(";", 1)[0].strip()
            if "=" in pair:
                k, v = pair.split("=", 1)
                self.cookies[k.strip()] = v.strip()

    def _cookie_header(self) -> str:
        return "; ".join(f"{k}={v}" for k, v in self.cookies.items())

    def request(self, method: str, url: str, data=None, headers=None, follow_redirects=True):
        hdrs = {
            "User-Agent": "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36",
            **(headers or {}),
        }
        if self.cookies:
            hdrs["Cookie"] = self._cookie_header()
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
                    next_url = urllib.parse.urljoin(url, loc)
                    return self.request("GET", next_url, follow_redirects=True)
            body = err.read().decode("utf-8", errors="replace")
            raise AssertionError(f"HTTP {err.code} on {method} {url}: {body[:400]}")


def extract_antiforgery(html: str) -> str:
    m = re.search(
        r'name="__RequestVerificationToken"[^>]*value="([^"]+)"', html
    ) or re.search(
        r'value="([^"]+)"[^>]*name="__RequestVerificationToken"', html
    )
    if not m:
        raise AssertionError("Could not find __RequestVerificationToken in HTML")
    return m.group(1)


def api_json(method: str, path: str, payload=None):
    url = f"{API_BASE}{path}"
    data = json.dumps(payload).encode("utf-8") if payload is not None else None
    req = urllib.request.Request(
        url,
        data=data,
        method=method,
        headers={"Content-Type": "application/json", "Accept": "application/json"},
    )
    with urllib.request.urlopen(req, timeout=15) as resp:
        return resp.status, json.loads(resp.read().decode("utf-8"))


def admin_login(session: SimpleAdminSession):
    status, _, html = session.request("GET", f"{ADMIN_BASE}/login")
    assert status == 200
    token = extract_antiforgery(html)

    form = urllib.parse.urlencode(
        {
            "Email": ADMIN_EMAIL,
            "Password": ADMIN_PASSWORD,
            "RememberMe": "false",
            "__RequestVerificationToken": token,
        }
    ).encode("utf-8")
    status, final_url, _ = session.request(
        "POST",
        f"{ADMIN_BASE}/login",
        data=form,
        headers={"Content-Type": "application/x-www-form-urlencoded"},
    )
    assert status == 200 and "/login" not in final_url.lower(), (
        f"Admin login failed: status={status}, url={final_url}"
    )


def run():
    print("=== Product Review Moderation E2E Test ===")
    review_id = None
    session = SimpleAdminSession()

    try:
        # 1. Submit new review from Storefront API
        status, created = api_json(
            "POST",
            f"/api/products/{PRODUCT_ID}/reviews",
            {
                "author": "تست خودکار دیدگاه",
                "text": "این یک دیدگاه تستی برای بررسی تایید ادمین است.",
                "rating": 5,
            },
        )
        assert status == 200, f"Expected 200, got {status}"
        assert created.get("isApproved") is False, f"Expected isApproved=False, got {created}"
        assert created.get("requiresApproval") is True, f"Expected requiresApproval=True, got {created}"
        review_id = created["id"]
        print(f"[PASS] 1. Created unapproved review ID={review_id}")

        # 2. Verify unapproved review is NOT visible publicly
        _, public_before = api_json("GET", f"/api/products/{PRODUCT_ID}/reviews")
        public_ids_before = [r["id"] for r in public_before.get("reviews", [])]
        assert review_id not in public_ids_before, "Unapproved review leaked into public API!"
        print("[PASS] 2. Unapproved review is hidden from public storefront API")

        # 3. Login to Admin and check /Admin/ProductReview/List (GET + DataTables POST)
        admin_login(session)
        status, _, list_html = session.request("GET", f"{ADMIN_BASE}/Admin/ProductReview/List")
        assert status == 200
        list_token = extract_antiforgery(list_html)

        grid_form = urllib.parse.urlencode(
            {
                "Draw": "1",
                "Start": "0",
                "Length": "20",
                "Page": "1",
                "PageSize": "20",
                "__RequestVerificationToken": list_token,
            }
        ).encode("utf-8")
        status, _, grid_body = session.request(
            "POST",
            f"{ADMIN_BASE}/Admin/ProductReview/List",
            data=grid_form,
            headers={"Content-Type": "application/x-www-form-urlencoded"},
        )
        assert status == 200
        grid_json = json.loads(grid_body)
        grid_rows = grid_json.get("Data") or grid_json.get("data") or []
        grid_ids = [row.get("Id") or row.get("id") for row in grid_rows]
        assert review_id in grid_ids, f"Review {review_id} not found in Admin DataTables grid! keys={list(grid_json.keys())} ids={grid_ids}"
        print("[PASS] 3. Admin /Admin/ProductReview/List DataTables Ajax returned 200 with pending review")

        # 4. Admin Edit & Approve with EMPTY ReplyText (exact regression test for 23502)
        status, _, edit_html = session.request("GET", f"{ADMIN_BASE}/Admin/ProductReview/Edit/{review_id}")
        assert status == 200
        edit_token = extract_antiforgery(edit_html)

        edit_form = urllib.parse.urlencode(
            {
                "Id": str(review_id),
                "Title": "تست خودکار دیدگاه",
                "ReviewText": "این یک دیدگاه تستی برای بررسی تایید ادمین است.",
                "ReplyText": "",
                "IsApproved": "true",
                "__RequestVerificationToken": edit_token,
            }
        ).encode("utf-8")
        status, _, _ = session.request(
            "POST",
            f"{ADMIN_BASE}/Admin/ProductReview/Edit/{review_id}",
            data=edit_form,
            headers={"Content-Type": "application/x-www-form-urlencoded"},
        )
        assert status == 200, f"Edit/Approve failed: HTTP {status}"
        print("[PASS] 4. Admin Edit & Approve with empty ReplyText succeeded (no 23502 NOT NULL error)")

        # 5. Verify approved review IS NOW visible publicly
        _, public_after = api_json("GET", f"/api/products/{PRODUCT_ID}/reviews")
        public_ids_after = [r["id"] for r in public_after.get("reviews", [])]
        assert review_id in public_ids_after, "Approved review did NOT appear in public API!"
        print("[PASS] 5. Approved review is now live on public storefront API")

        # 6. Admin DisapproveSelected hides it again
        disapprove_form = urllib.parse.urlencode(
            {
                "selectedIds": str(review_id),
                "__RequestVerificationToken": list_token,
            }
        ).encode("utf-8")
        status, _, _ = session.request(
            "POST",
            f"{ADMIN_BASE}/Admin/ProductReview/DisapproveSelected",
            data=disapprove_form,
            headers={"Content-Type": "application/x-www-form-urlencoded"},
        )
        assert status == 200
        _, public_hidden = api_json("GET", f"/api/products/{PRODUCT_ID}/reviews")
        assert review_id not in [r["id"] for r in public_hidden.get("reviews", [])]
        print("[PASS] 6. Admin DisapproveSelected hid the review from storefront")

        # 7. Admin ApproveSelected republishes it
        approve_form = urllib.parse.urlencode(
            {
                "selectedIds": str(review_id),
                "__RequestVerificationToken": list_token,
            }
        ).encode("utf-8")
        status, _, _ = session.request(
            "POST",
            f"{ADMIN_BASE}/Admin/ProductReview/ApproveSelected",
            data=approve_form,
            headers={"Content-Type": "application/x-www-form-urlencoded"},
        )
        assert status == 200
        _, public_reapproved = api_json("GET", f"/api/products/{PRODUCT_ID}/reviews")
        assert review_id in [r["id"] for r in public_reapproved.get("reviews", [])]
        print("[PASS] 7. Admin ApproveSelected republished the review to storefront")

        print("=== ALL 7 REVIEW MODERATION E2E CHECKS PASSED ===")
    finally:
        # 8. Cleanup via Admin Delete endpoint
        if review_id is not None:
            try:
                _, _, del_html = session.request("GET", f"{ADMIN_BASE}/Admin/ProductReview/Edit/{review_id}")
                del_token = extract_antiforgery(del_html)
                del_form = urllib.parse.urlencode(
                    {"__RequestVerificationToken": del_token}
                ).encode("utf-8")
                status, _, _ = session.request(
                    "POST",
                    f"{ADMIN_BASE}/Admin/ProductReview/Delete/{review_id}",
                    data=del_form,
                    headers={"Content-Type": "application/x-www-form-urlencoded"},
                )
                assert status == 200
                print(f"[PASS] 8. Cleaned up test review ID={review_id} via Admin Delete")
            except Exception as exc:
                print(f"[WARN] Cleanup failed for review ID={review_id}: {exc}", file=sys.stderr)


if __name__ == "__main__":
    run()
