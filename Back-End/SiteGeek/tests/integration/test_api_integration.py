"""
DaiTech Full Backend & Frontend-Proxy Integration Test Suite
Branch: NimaBackendChanges <-> NimaChanges

Covers every API endpoint, business rule, auth/OTP flow, guest->user migration,
cart/5%-upsell math, satisfaction/dissatisfaction/reviews, checkout/addresses/sandbox
payment lifecycle, Next.js proxy parity, and main-branch isolation.

Run:
    python3 -m unittest discover -s tests/integration -v
    # or:
    python3 tests/integration/test_api_integration.py -v
"""

import json
import os
import random
import re
import subprocess
import unittest
import urllib.error
import urllib.parse
import urllib.request
import uuid

BACKEND_NIMA = os.environ.get("DAITECH_BACKEND_NIMA_URL", "http://localhost:5003")
ADMIN_NIMA = os.environ.get("DAITECH_ADMIN_NIMA_URL", "http://localhost:5004")
FRONTEND_PROXY = os.environ.get("DAITECH_FRONTEND_NIMA_URL", "http://localhost:3001")
BACKEND_MAIN = os.environ.get("DAITECH_BACKEND_MAIN_URL", "http://localhost:5001")
DB_CONTAINER = os.environ.get("DAITECH_DB_CONTAINER", "daitech-db")
AUTO_CLEANUP_DB = os.environ.get("DAITECH_AUTO_CLEANUP_DB", "1") == "1"

# Track synthetic artifacts created during this test run for spotless teardown
CREATED_PHONES = set()
CREATED_GUEST_GUIDS = set()
CREATED_REVIEW_IDS = []
CREATED_ORDER_IDS = []
STOCK_SNAPSHOT = {}
RATING_SNAPSHOT = {}


def api_request(
    base_url,
    path,
    method="GET",
    body=None,
    headers=None,
    timeout=15,
    expect_json=True,
):
    url = base_url.rstrip("/") + path
    req_headers = {"Accept": "application/json"}
    if headers:
        req_headers.update(headers)

    data = None
    if body is not None:
        data = json.dumps(body).encode("utf-8")
        req_headers.setdefault("Content-Type", "application/json; charset=utf-8")

    req = urllib.request.Request(url, data=data, headers=req_headers, method=method)
    try:
        with urllib.request.urlopen(req, timeout=timeout) as resp:
            raw = resp.read()
            resp_headers = dict(resp.headers.items())
            if expect_json:
                parsed = json.loads(raw.decode("utf-8")) if raw else None
            else:
                parsed = raw
            return resp.status, parsed, resp_headers
    except urllib.error.HTTPError as e:
        raw = e.read()
        resp_headers = dict(e.headers.items()) if e.headers else {}
        if expect_json:
            try:
                parsed = json.loads(raw.decode("utf-8")) if raw else None
            except Exception:
                parsed = {"raw": raw.decode("utf-8", errors="replace")}
        else:
            parsed = raw
        return e.code, parsed, resp_headers


def new_guest_id():
    g = str(uuid.uuid4())
    CREATED_GUEST_GUIDS.add(g)
    return g


def random_test_phone():
    # Use 0999xxxxxxx range exclusively for synthetic integration tests
    p = f"0999{random.randint(1000000, 9999999)}"
    CREATED_PHONES.add(p)
    return p


def to_persian_digits(s):
    table = str.maketrans("0123456789", "۰۱۲۳۴۵۶۷۸۹")
    return str(s).translate(table)


def _psql(sql):
    if not AUTO_CLEANUP_DB or not DB_CONTAINER:
        return None
    try:
        proc = subprocess.run(
            [
                "docker",
                "exec",
                DB_CONTAINER,
                "psql",
                "-U",
                "postgres",
                "-d",
                "SiteGeek",
                "-t",
                "-A",
                "-c",
                sql,
            ],
            capture_output=True,
            text=True,
            timeout=15,
        )
        if proc.returncode == 0:
            return proc.stdout.strip()
    except Exception:
        pass
    return None


def snapshot_product_state(product_ids):
    for pid in product_ids:
        if pid not in STOCK_SNAPSHOT:
            out = _psql(
                f'SELECT "StockQuantity", "ApprovedTotalReviews", "ApprovedRatingSum" '
                f'FROM "Product" WHERE "Id" = {int(pid)};'
            )
            if out and "|" in out:
                parts = out.split("|")
                if len(parts) == 3:
                    STOCK_SNAPSHOT[pid] = int(parts[0])
                    RATING_SNAPSHOT[pid] = (int(parts[1]), int(parts[2]))


def cleanup_synthetic_db_records():
    if not AUTO_CLEANUP_DB:
        return

    sql_parts = []

    # 1. Clean synthetic reviews + helpfulness rows
    if CREATED_REVIEW_IDS:
        rids = ",".join(str(int(x)) for x in set(CREATED_REVIEW_IDS))
        sql_parts.append(
            f'DELETE FROM "ProductReviewHelpfulness" WHERE "ProductReviewId" IN ({rids});'
        )
        sql_parts.append(f'DELETE FROM "ProductReview" WHERE "Id" IN ({rids});')

    # 2. Clean synthetic orders + order items + order notes + reward points
    if CREATED_ORDER_IDS:
        oids = ",".join(str(int(x)) for x in set(CREATED_ORDER_IDS))
        sql_parts.append(f'DELETE FROM "GenericAttribute" WHERE "KeyGroup" = \'Order\' AND "EntityId" IN ({oids});')
        sql_parts.append(f'DELETE FROM "OrderNote" WHERE "OrderId" IN ({oids});')
        sql_parts.append(f'DELETE FROM "OrderItem" WHERE "OrderId" IN ({oids});')
        sql_parts.append(f'DELETE FROM "Order" WHERE "Id" IN ({oids});')

    # 3. Clean synthetic guest & registered test customers and all dependent rows
    customer_conds = []
    if CREATED_PHONES:
        phones_sql = ",".join("'" + p.replace("'", "") + "'" for p in CREATED_PHONES)
        customer_conds.append(f'"Phone" IN ({phones_sql}) OR "Username" IN ({phones_sql})')
    if CREATED_GUEST_GUIDS:
        guids_sql = ",".join("'" + g.replace("'", "") + "'" for g in CREATED_GUEST_GUIDS)
        customer_conds.append(f'"CustomerGuid"::text IN ({guids_sql})')

    if customer_conds:
        where_clause = " OR ".join(customer_conds)
        cids_out = _psql(f'SELECT "Id" FROM "Customer" WHERE {where_clause};')
        cids = [
            int(line.strip())
            for line in (cids_out or "").splitlines()
            if line.strip().isdigit()
        ]
        if cids:
            cid_csv = ",".join(str(c) for c in cids)
            vote_keys = ",".join(f"'vote:{c}'" for c in cids)
            sql_parts.append(
                f'DELETE FROM "GenericAttribute" WHERE "KeyGroup" IN (\'ProductSatisfaction\', \'ProductDissatisfaction\') '
                f'AND ("Key" IN ({vote_keys}) OR "EntityId" IN ({cid_csv}));'
            )
            sql_parts.append(
                f'DELETE FROM "GenericAttribute" WHERE "KeyGroup" = \'ProductDissatisfaction\' '
                f'AND "Value" LIKE \'%[AUTOTEST]%\';'
            )
            sql_parts.append(
                f'DELETE FROM "GenericAttribute" WHERE "KeyGroup" = \'Customer\' AND "EntityId" IN ({cid_csv});'
            )
            sql_parts.append(
                f'DELETE FROM "GenericAttribute" WHERE "KeyGroup" = \'Order\' AND "EntityId" IN (SELECT "Id" FROM "Order" WHERE "CustomerId" IN ({cid_csv}));'
            )
            # Clear FK back-references first before deleting orders/addresses/customers
            sql_parts.append(
                f'UPDATE "Customer" SET "BillingAddress_Id" = NULL, "ShippingAddress_Id" = NULL '
                f'WHERE "Id" IN ({cid_csv});'
            )
            sql_parts.append(
                f'DELETE FROM "OrderNote" WHERE "OrderId" IN (SELECT "Id" FROM "Order" WHERE "CustomerId" IN ({cid_csv}));'
            )
            sql_parts.append(
                f'DELETE FROM "OrderItem" WHERE "OrderId" IN (SELECT "Id" FROM "Order" WHERE "CustomerId" IN ({cid_csv}));'
            )
            sql_parts.append(
                f'DELETE FROM "DiscountUsageHistory" WHERE "OrderId" IN (SELECT "Id" FROM "Order" WHERE "CustomerId" IN ({cid_csv}));'
            )
            sql_parts.append(
                f'DELETE FROM "GiftCardUsageHistory" WHERE "UsedWithOrderId" IN (SELECT "Id" FROM "Order" WHERE "CustomerId" IN ({cid_csv}));'
            )
            sql_parts.append(
                f'DELETE FROM "GenericAttribute" WHERE "KeyGroup" = \'Order\' '
                f'AND "EntityId" IN (SELECT "Id" FROM "Order" WHERE "CustomerId" IN ({cid_csv}));'
            )
            sql_parts.append(
                f'DELETE FROM "WalletHistory" WHERE "CustomerId" IN ({cid_csv});'
            )
            sql_parts.append(
                f'DELETE FROM "Order" WHERE "CustomerId" IN ({cid_csv});'
            )
            sql_parts.append(
                f'DELETE FROM "RewardPointsHistory" WHERE "CustomerId" IN ({cid_csv});'
            )
            sql_parts.append(
                f'DELETE FROM "ShoppingCartItem" WHERE "CustomerId" IN ({cid_csv});'
            )
            sql_parts.append(
                f'DELETE FROM "ProductReviewHelpfulness" WHERE "CustomerId" IN ({cid_csv}) '
                f'OR "ProductReviewId" IN (SELECT "Id" FROM "ProductReview" WHERE "CustomerId" IN ({cid_csv}));'
            )
            sql_parts.append(
                f'DELETE FROM "ProductReview" WHERE "CustomerId" IN ({cid_csv});'
            )
            sql_parts.append(
                f'DELETE FROM "Customer_CustomerRole_Mapping" WHERE "Customer_Id" IN ({cid_csv});'
            )
            sql_parts.append(
                f'DELETE FROM "CustomerPassword" WHERE "CustomerId" IN ({cid_csv});'
            )
            sql_parts.append(
                f'DELETE FROM "CustomerAddresses" WHERE "Customer_Id" IN ({cid_csv});'
            )
            sql_parts.append(
                f'DELETE FROM "ActivityLog" WHERE "CustomerId" IN ({cid_csv});'
            )
            sql_parts.append(
                f'DELETE FROM "Log" WHERE "CustomerId" IN ({cid_csv});'
            )
            sql_parts.append(
                f'DELETE FROM "Address" WHERE "FirstName" LIKE \'تست-%\' AND "Id" NOT IN (SELECT "BillingAddressId" FROM "Order") AND "Id" NOT IN (SELECT "ShippingAddressId" FROM "Order" WHERE "ShippingAddressId" IS NOT NULL);'
            )
            sql_parts.append(
                f'DELETE FROM "Customer" WHERE "Id" IN ({cid_csv});'
            )

    # 4. Restore exact stock & review aggregate counts on touched catalog products
    for pid, stock in STOCK_SNAPSHOT.items():
        rev_cnt, rev_sum = RATING_SNAPSHOT.get(pid, (0, 0))
        sql_parts.append(
            f'UPDATE "Product" SET "StockQuantity" = {int(stock)}, '
            f'"ApprovedTotalReviews" = {int(rev_cnt)}, "ApprovedRatingSum" = {int(rev_sum)} '
            f'WHERE "Id" = {int(pid)};'
        )

    if sql_parts:
        _psql("\n".join(sql_parts))


def setUpModule():
    # Snapshot products 8 & 9 (and any others we might order) so teardown restores exact stock/ratings
    status, data, _ = api_request(BACKEND_NIMA, "/api/products?pageSize=20")
    if status == 200 and data and isinstance(data.get("products"), list):
        pids = [int(p["id"]) for p in data["products"] if p.get("id")]
        snapshot_product_state(pids)


def tearDownModule():
    cleanup_synthetic_db_records()


class Test01HealthCorsAndIsolation(unittest.TestCase):
    def test_01_backend_nima_health(self):
        status, data, _ = api_request(BACKEND_NIMA, "/health")
        self.assertEqual(status, 200)
        self.assertEqual(data.get("status"), "healthy")
        self.assertEqual(data.get("database"), "connected")

        status2, data2, _ = api_request(BACKEND_NIMA, "/api/health")
        self.assertEqual(status2, 200)
        self.assertEqual(data2.get("status"), "healthy")

    def test_02_frontend_proxy_health(self):
        status, data, _ = api_request(FRONTEND_PROXY, "/api/health")
        self.assertEqual(status, 200)
        self.assertEqual(data.get("status"), "healthy")

    def test_03_cors_allows_localhost_3001(self):
        status, _, headers = api_request(
            BACKEND_NIMA,
            "/api/health",
            headers={"Origin": "http://localhost:3001"},
        )
        self.assertEqual(status, 200)
        acao = headers.get("Access-Control-Allow-Origin") or headers.get(
            "access-control-allow-origin"
        )
        self.assertEqual(acao, "http://localhost:3001")

    def test_04_main_backend_is_isolated_and_untouched(self):
        # main backend on :5001 must stay healthy while NOT containing NimaBackendChanges-only routes
        s_health, d_health, _ = api_request(BACKEND_MAIN, "/health")
        self.assertEqual(s_health, 200)
        self.assertEqual(d_health.get("status"), "healthy")

        s_home_main, _, _ = api_request(BACKEND_MAIN, "/api/storefront/home-config")
        self.assertEqual(
            s_home_main,
            404,
            "main backend (:5001) should not expose NimaBackendChanges-only /api/storefront/home-config",
        )

        s_home_nima, d_home_nima, _ = api_request(
            BACKEND_NIMA, "/api/storefront/home-config"
        )
        self.assertEqual(s_home_nima, 200)
        self.assertIn("promoBanners", d_home_nima)

        # Next.js NimaChanges proxy (:3001) MUST route to NimaBackendChanges (:5003), NOT main
        s_home_proxy, d_home_proxy, _ = api_request(
            FRONTEND_PROXY, "/api/storefront/home-config"
        )
        self.assertEqual(s_home_proxy, 200)
        self.assertIn("promoBanners", d_home_proxy)


class Test02CatalogAndProducts(unittest.TestCase):
    def test_01_products_list_schema_and_facets(self):
        status, data, _ = api_request(BACKEND_NIMA, "/api/products?page=1&pageSize=12")
        self.assertEqual(status, 200)
        self.assertIn("products", data)
        self.assertIn("pagination", data)
        self.assertIn("facets", data)
        self.assertGreater(len(data["products"]), 0)
        self.assertGreater(data["facets"]["maxPrice"], 0)
        self.assertGreaterEqual(data["pagination"]["totalItems"], len(data["products"]))

        first = data["products"][0]
        for key in ("id", "title", "price", "effectivePrice", "brand", "category", "isBundle"):
            self.assertIn(key, first)

    def test_02_products_sorting_cheap_and_expensive(self):
        s_cheap, d_cheap, _ = api_request(
            BACKEND_NIMA, "/api/products?sort=cheap&pageSize=30"
        )
        self.assertEqual(s_cheap, 200)
        prices = [float(p["effectivePrice"]) for p in d_cheap["products"]]
        self.assertEqual(prices, sorted(prices))

        s_exp, d_exp, _ = api_request(
            BACKEND_NIMA, "/api/products?sort=expensive&pageSize=30"
        )
        self.assertEqual(s_exp, 200)
        prices_desc = [float(p["effectivePrice"]) for p in d_exp["products"]]
        self.assertEqual(prices_desc, sorted(prices_desc, reverse=True))

        for sort_mode in ("latest", "bestseller", "recommended"):
            st, dt, _ = api_request(BACKEND_NIMA, f"/api/products?sort={sort_mode}")
            self.assertEqual(st, 200)
            self.assertIsInstance(dt.get("products"), list)

    def test_03_products_search_persian_arabic_english(self):
        # Persian search
        q_fa = urllib.parse.quote("اپسون")
        s1, d1, _ = api_request(BACKEND_NIMA, f"/api/products?q={q_fa}")
        self.assertEqual(s1, 200)
        self.assertGreater(len(d1["products"]), 0)

        # Arabic Yeh/Kaf normalization test
        q_ar = urllib.parse.quote("كابل")
        s2, d2, _ = api_request(BACKEND_NIMA, f"/api/products?q={q_ar}")
        self.assertEqual(s2, 200)
        self.assertIsInstance(d2["products"], list)

        # English model query
        s3, d3, _ = api_request(BACKEND_NIMA, "/api/products?q=4K")
        self.assertEqual(s3, 200)
        self.assertGreater(len(d3["products"]), 0)

    def test_04_products_filters_price_stock_discount_bundle(self):
        # Bundles only
        sb, db, _ = api_request(BACKEND_NIMA, "/api/products?bundlesOnly=true")
        self.assertEqual(sb, 200)
        self.assertGreater(len(db["products"]), 0)
        for p in db["products"]:
            self.assertTrue(p["isBundle"])

        # In-stock only
        si, di, _ = api_request(BACKEND_NIMA, "/api/products?inStock=true&pageSize=30")
        self.assertEqual(si, 200)
        for p in di["products"]:
            self.assertFalse(p["isOutOfStock"])

        # Discounted only
        sd, dd, _ = api_request(BACKEND_NIMA, "/api/products?onlyDiscounted=true")
        self.assertEqual(sd, 200)
        for p in dd["products"]:
            self.assertGreater(float(p["offPercent"]), 0)

        # Price range
        sp, dp, _ = api_request(
            BACKEND_NIMA, "/api/products?min_price=10000000&max_price=150000000"
        )
        self.assertEqual(sp, 200)
        for p in dp["products"]:
            self.assertGreaterEqual(float(p["effectivePrice"]), 10000000)
            self.assertLessEqual(float(p["effectivePrice"]), 150000000)

        # Parent category filter expands children
        s_cats, cats, _ = api_request(BACKEND_NIMA, "/api/categories")
        self.assertEqual(s_cats, 200)
        if cats:
            cat_q = urllib.parse.quote(cats[0]["name"])
            sc, dc, _ = api_request(BACKEND_NIMA, f"/api/products?category={cat_q}")
            self.assertEqual(sc, 200)
            self.assertIsInstance(dc["products"], list)

    def test_05_single_product_detail_full_contract(self):
        status, p, _ = api_request(BACKEND_NIMA, "/api/products/8")
        self.assertEqual(status, 200)
        self.assertEqual(p["id"], 8)
        self.assertIsInstance(p.get("specifications"), list)
        self.assertGreaterEqual(len(p["specifications"]), 4)
        self.assertIsInstance(p.get("highlights"), list)
        self.assertGreater(len(p["highlights"]), 0)
        self.assertIn("brandImage", p)
        self.assertIn("discountEndDateUtc", p)
        self.assertIn("satisfiedCount", p)
        self.assertIn("dissatisfiedCount", p)
        self.assertGreater(int(p.get("customerClubPoint", 0)), 0)
        self.assertIsInstance(p.get("quickAccessories"), list)
        self.assertGreater(len(p["quickAccessories"]), 0)
        # Ensure specs do not leak raw numeric stock counts
        for spec in p["specifications"]:
            self.assertNotRegex(
                f"{spec.get('name', '')} {spec.get('value', '')}",
                r"\d+\s*عدد",
                "Product spec must not expose raw warehouse stock counts",
            )

    def test_06_bundle_product_detail_real_guaranty_and_savings(self):
        status, p, _ = api_request(BACKEND_NIMA, "/api/products/9")
        self.assertEqual(status, 200)
        self.assertTrue(p["isBundle"])
        self.assertIsInstance(p.get("bundleItems"), list)
        self.assertGreaterEqual(len(p["bundleItems"]), 2)
        self.assertGreater(float(p.get("bundleSavings", 0)), 0)
        for item in p["bundleItems"]:
            self.assertIn("title", item)
            self.assertIn("warrantyTitle", item)
            self.assertTrue(len(item["warrantyTitle"]) > 3)
            self.assertIsInstance(item.get("specifications"), list)
            self.assertGreaterEqual(len(item["specifications"]), 4)

    def test_07_invalid_product_returns_404(self):
        status, _, _ = api_request(BACKEND_NIMA, "/api/products/999999")
        self.assertEqual(status, 404)

    def test_08_categories_brands_offers_and_pictures(self):
        sc, cats, _ = api_request(BACKEND_NIMA, "/api/categories?topMenuOnly=true")
        self.assertEqual(sc, 200)
        self.assertIsInstance(cats, list)
        self.assertGreater(len(cats), 0)

        sch, hcats, _ = api_request(BACKEND_NIMA, "/api/categories?homepageOnly=true")
        self.assertEqual(sch, 200)
        self.assertIsInstance(hcats, list)

        sb, brands, _ = api_request(BACKEND_NIMA, "/api/brands")
        self.assertEqual(sb, 200)
        self.assertIsInstance(brands, list)
        self.assertGreater(len(brands), 0)
        self.assertIn("productCount", brands[0])

        so, offers, _ = api_request(BACKEND_NIMA, "/api/offers")
        self.assertEqual(so, 200)
        self.assertIsInstance(offers, list)

        # Invalid picture ID -> 404
        sp404, _, _ = api_request(
            BACKEND_NIMA, "/api/pictures/999999", expect_json=False
        )
        self.assertEqual(sp404, 404)

        # Check valid picture if any product uses /api/pictures/{id}
        _, prod8, _ = api_request(BACKEND_NIMA, "/api/products/8")
        pic_url = prod8.get("image", "")
        if isinstance(pic_url, str) and pic_url.startswith("/api/pictures/"):
            sp200, raw_bytes, headers = api_request(
                BACKEND_NIMA, pic_url, expect_json=False
            )
            self.assertEqual(sp200, 200)
            self.assertGreater(len(raw_bytes), 100)


class Test03ContentStorefrontAndProxy(unittest.TestCase):
    def test_01_home_config(self):
        status, data, _ = api_request(BACKEND_NIMA, "/api/storefront/home-config")
        self.assertEqual(status, 200)
        self.assertIn("promoBanners", data)
        self.assertIn("fullWidthBanner", data)
        self.assertIn("categoryRows", data)
        self.assertGreaterEqual(len(data["promoBanners"]), 2)
        self.assertGreaterEqual(len(data["categoryRows"]), 4)

    def test_02_footer_has_faq_chevron_and_4_features(self):
        status, data, _ = api_request(BACKEND_NIMA, "/api/footer")
        self.assertEqual(status, 200)
        self.assertEqual(len(data["features"]), 4)
        faq = next((f for f in data["features"] if f["key"] == "faq"), None)
        self.assertIsNotNone(faq)
        self.assertTrue(
            faq.get("hasChevron"),
            "AUD-BE-04: /api/footer FAQ feature must include hasChevron=true",
        )
        self.assertIn("column1", data)
        self.assertIn("column2", data)
        self.assertIn("socials", data)
        self.assertIn("socialLinks", data)
        self.assertGreaterEqual(len(data["socialLinks"]), 5)

    def test_02b_social_links_public_placement_and_admin_crud(self):
        # 1. Public GET /api/social-links (direct + proxy + placements)
        s_all, d_all, _ = api_request(FRONTEND_PROXY, "/api/social-links")
        self.assertEqual(s_all, 200)
        self.assertIsInstance(d_all.get("items"), list)
        self.assertGreaterEqual(len(d_all["items"]), 5)
        self.assertIn("instagram", d_all.get("map", {}))
        self.assertIn("telegram", d_all.get("map", {}))
        self.assertIn("whatsapp", d_all.get("map", {}))
        for item in d_all["items"]:
            self.assertNotIn("sitegeek", item.get("url", "").lower())

        for placement in ("footer", "login"):
            sp, dp, _ = api_request(
                FRONTEND_PROXY, f"/api/social-links?placement={placement}"
            )
            self.assertEqual(sp, 200)
            self.assertGreaterEqual(len(dp.get("items", [])), 5)

        # 2. Unauthenticated write MUST return 401
        s_unauth, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/social-links",
            "POST",
            {"platform": "linkedin", "title": "لینکدین", "url": "https://linkedin.com/company/daitech"},
        )
        self.assertEqual(s_unauth, 401)

        # 3. Admin login -> Create / Update / Delete social link -> verify reflected live & cleaned up
        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        s_alog, d_alog, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": admin_email, "password": admin_password},
        )
        self.assertEqual(s_alog, 200, "Admin login should succeed for social-links CRUD test")
        admin_hdrs = {"Authorization": f"Bearer {d_alog['token']}"}

        # Bad URL -> 400
        s_bad_url, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/social-links",
            "POST",
            {"id": "autotest-bad", "platform": "linkedin", "title": "تست", "url": "javascript:alert(1)"},
            headers=admin_hdrs,
        )
        self.assertEqual(s_bad_url, 400)

        # Create custom social link
        s_cr, d_cr, _ = api_request(
            FRONTEND_PROXY,
            "/api/social-links",
            "POST",
            {
                "id": "autotest-linkedin",
                "platform": "linkedin",
                "title": "لینکدین دای‌تک (تست)",
                "url": "https://linkedin.com/company/daitech-ir",
                "handle": "daitech-ir",
                "isActive": True,
                "showInFooter": True,
                "showInLogin": False,
                "displayOrder": 99,
            },
            headers=admin_hdrs,
        )
        self.assertEqual(s_cr, 200)
        try:
            # Appears in footer placement & /api/footer, but NOT in login placement
            _, d_foot, _ = api_request(FRONTEND_PROXY, "/api/social-links?placement=footer")
            _, d_log, _ = api_request(FRONTEND_PROXY, "/api/social-links?placement=login")
            _, d_ftr, _ = api_request(FRONTEND_PROXY, "/api/footer")

            self.assertTrue(any(x["id"] == "autotest-linkedin" for x in d_foot["items"]))
            self.assertFalse(any(x["id"] == "autotest-linkedin" for x in d_log["items"]))
            self.assertTrue(any(x["id"] == "autotest-linkedin" for x in d_ftr["socialLinks"]))
            self.assertEqual(d_ftr["socials"]["linkedin"], "https://linkedin.com/company/daitech-ir")
        finally:
            s_del, _, _ = api_request(
                FRONTEND_PROXY,
                "/api/social-links/autotest-linkedin",
                "DELETE",
                headers=admin_hdrs,
            )
            self.assertEqual(s_del, 200)

        # Verify cleanly removed from public response
        _, d_after, _ = api_request(FRONTEND_PROXY, "/api/social-links")
        self.assertFalse(any(x["id"] == "autotest-linkedin" for x in d_after["items"]))

    def test_03_partners_blogs_and_topics(self):
        sp, partners, _ = api_request(BACKEND_NIMA, "/api/partners")
        self.assertEqual(sp, 200)
        self.assertIsInstance(partners, list)

        sb, blogs, _ = api_request(BACKEND_NIMA, "/api/blogs")
        self.assertEqual(sb, 200)
        self.assertIn("posts", blogs)
        self.assertIn("pagination", blogs)
        if blogs["posts"]:
            slug = blogs["posts"][0]["slug"]
            sbd, post, _ = api_request(
                BACKEND_NIMA, f"/api/blogs/{urllib.parse.quote(slug)}"
            )
            self.assertEqual(sbd, 200)
            self.assertEqual(post["slug"], slug)
            self.assertIn("body", post)

        sb404, _, _ = api_request(BACKEND_NIMA, "/api/blogs/nonexistent-slug-xyz")
        self.assertEqual(sb404, 404)

        st404, _, _ = api_request(BACKEND_NIMA, "/api/topics/NonExistentTopicXYZ")
        self.assertEqual(st404, 404)

    def test_03b_cms_text_template_topics_list_and_admin_crud(self):
        # 1. Public list of CMS text pages returns DaiTech Persian pages
        s_list, d_list, _ = api_request(FRONTEND_PROXY, "/api/topics")
        self.assertEqual(s_list, 200)
        pages = d_list.get("pages", [])
        sys_names = {p.get("systemName") for p in pages}
        for expected in ("ConditionsOfUse", "AboutUs", "Faq", "ContactUs", "ShippingInfo", "CorporateSales", "Warranty"):
            self.assertIn(expected, sys_names, f"Missing seeded CMS text page {expected}")

        # 2. Fetch ConditionsOfUse directly and via alias 'rules' -> structured Figma template fields
        s_rules, d_rules, _ = api_request(FRONTEND_PROXY, "/api/topics/ConditionsOfUse")
        self.assertEqual(s_rules, 200)
        self.assertEqual(d_rules.get("templateStyle"), "text-template")
        self.assertTrue(d_rules.get("heroTitle"))
        self.assertTrue(d_rules.get("heroSubtitle"))
        self.assertGreaterEqual(len(d_rules.get("sections", [])), 3)

        s_alias, d_alias, _ = api_request(FRONTEND_PROXY, "/api/topics/rules")
        self.assertEqual(s_alias, 200)
        self.assertEqual(d_alias.get("systemName"), "ConditionsOfUse")

        # 3. Unauthenticated POST /api/topics must fail with 401
        s_unauth, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/topics",
            "POST",
            {"systemName": "AutoTestUnauthPage", "title": "تست"},
        )
        self.assertEqual(s_unauth, 401)

        # 4. Admin JWT full CRUD: Create -> Read -> Update -> Delete
        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        s_alog, d_alog, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": admin_email, "password": admin_password},
        )
        self.assertEqual(s_alog, 200)
        admin_hdrs = {"Authorization": f"Bearer {d_alog['token']}"}

        test_sys = "AutoTestTextTemplatePage"
        try:
            s_cr, d_cr, _ = api_request(
                FRONTEND_PROXY,
                "/api/topics",
                "POST",
                {
                    "systemName": test_sys,
                    "title": "صفحه تستی قالب متنی",
                    "heroTitle": "عنوان بنر نارنجی\nصفحه تستی",
                    "heroSubtitle": "زیرعنوان توضیحی داخل بنر نارنجی برای بررسی اتصال بک‌اند و فرانت‌اند.",
                    "sections": [
                        {"title": "بخش اول تست", "content": "متن پاراگراف اول برای بررسی نمایش بخش‌ها."},
                        {"title": "بخش دوم تست", "content": "متن پاراگراف دوم برای بررسی ترتیب و فاصله."},
                    ],
                },
                headers=admin_hdrs,
            )
            self.assertEqual(s_cr, 200)
            self.assertEqual(d_cr.get("heroTitle"), "عنوان بنر نارنجی\nصفحه تستی")
            self.assertEqual(len(d_cr.get("sections", [])), 2)
            self.assertIn("<h2>بخش اول تست</h2>", d_cr.get("body", ""))

            # Public read verifies persisted GenericAttribute + Body
            s_get, d_get, _ = api_request(FRONTEND_PROXY, f"/api/topics/{test_sys}")
            self.assertEqual(s_get, 200)
            self.assertEqual(d_get.get("sections")[1]["title"], "بخش دوم تست")

            # Admin update sections
            s_upd, d_upd, _ = api_request(
                FRONTEND_PROXY,
                f"/api/topics/{test_sys}",
                "PUT",
                {
                    "heroTitle": "عنوان ویرایش‌شده بنر",
                    "sections": [
                        {"title": "بخش ویرایش‌شده", "content": "محتوای جدید پس از ویرایش."}
                    ],
                },
                headers=admin_hdrs,
            )
            self.assertEqual(s_upd, 200)
            self.assertEqual(d_upd.get("heroTitle"), "عنوان ویرایش‌شده بنر")
            self.assertEqual(len(d_upd.get("sections", [])), 1)
        finally:
            s_del, _, _ = api_request(
                FRONTEND_PROXY,
                f"/api/topics/{test_sys}",
                "DELETE",
                headers=admin_hdrs,
            )
            self.assertEqual(s_del, 200)

        s_gone, _, _ = api_request(FRONTEND_PROXY, f"/api/topics/{test_sys}")
        self.assertEqual(s_gone, 404)

    def test_03c_contact_page_info_and_messages_submission_admin_inbox(self):
        # 1. Public contact page info returns Figma 780:6093 defaults
        s_info, d_info, _ = api_request(FRONTEND_PROXY, "/api/contact/info")
        self.assertEqual(s_info, 200)
        self.assertTrue(d_info.get("officeAddress"))
        self.assertTrue(d_info.get("primaryPhone"))
        self.assertTrue(d_info.get("workingHours"))
        self.assertTrue(d_info.get("email"))

        # 2. Validation rejects invalid phone / empty message
        s_bad, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/contact/messages",
            "POST",
            {
                "fullName": "علی رضایی",
                "phone": "12345",
                "email": "test@example.com",
                "subject": "تست",
                "message": "پیام تستی با شماره نامعتبر",
            },
        )
        self.assertEqual(s_bad, 400)

        # 3. Public submission with ALL 5 Figma fields (Persian digits phone accepted & normalized)
        s_sub, d_sub, _ = api_request(
            FRONTEND_PROXY,
            "/api/contact/messages",
            "POST",
            {
                "fullName": "تست-اتوماتیک تماس",
                "phone": "۰۹۱۲۳۴۵۶۷۸۹",
                "email": "contact-test@daitech.ir",
                "subject": "مشاوره خرید پروژکتور سالنی",
                "message": "سلام، لطفاً برای تجهیز سالن کنفرانس ۵۰ نفره راهنمایی بفرمایید.",
            },
        )
        self.assertEqual(s_sub, 200, f"Submit contact message failed: {d_sub}")
        ticket = d_sub.get("ticket", {})
        ticket_id = ticket.get("id")
        self.assertTrue(ticket_id)
        self.assertTrue(str(ticket.get("trackingCode", "")).startswith("DT-"))
        self.assertEqual(ticket.get("phone"), "09123456789")
        self.assertEqual(ticket.get("email"), "contact-test@daitech.ir")
        self.assertEqual(ticket.get("subject"), "مشاوره خرید پروژکتور سالنی")
        self.assertEqual(ticket.get("status"), "new")
        self.assertFalse(ticket.get("isRead"))

        # 4. Unauthenticated GET /api/contact/messages must return 401
        s_unauth, _, _ = api_request(FRONTEND_PROXY, "/api/contact/messages")
        self.assertEqual(s_unauth, 401)

        # 5. Admin JWT inbox list, detail, status update, and delete cleanup
        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        s_alog, d_alog, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": admin_email, "password": admin_password},
        )
        self.assertEqual(s_alog, 200)
        admin_hdrs = {"Authorization": f"Bearer {d_alog['token']}"}

        try:
            s_lst, d_lst, _ = api_request(
                FRONTEND_PROXY,
                "/api/contact/messages?q=contact-test@daitech.ir",
                headers=admin_hdrs,
            )
            self.assertEqual(s_lst, 200)
            self.assertTrue(any(m.get("id") == ticket_id for m in d_lst.get("messages", [])))

            s_upd, d_upd, _ = api_request(
                FRONTEND_PROXY,
                f"/api/contact/messages/{ticket_id}",
                "PATCH",
                {
                    "isRead": True,
                    "status": "answered",
                    "adminNote": "پاسخ تلفنی ارائه شد.",
                },
                headers=admin_hdrs,
            )
            self.assertEqual(s_upd, 200)
            self.assertTrue(d_upd["ticket"]["isRead"])
            self.assertEqual(d_upd["ticket"]["status"], "answered")
            self.assertEqual(d_upd["ticket"]["adminNote"], "پاسخ تلفنی ارائه شد.")
        finally:
            s_del, _, _ = api_request(
                FRONTEND_PROXY,
                f"/api/contact/messages/{ticket_id}",
                "DELETE",
                headers=admin_hdrs,
            )
            self.assertEqual(s_del, 200)

        s_gone_msg, _, _ = api_request(
            FRONTEND_PROXY,
            f"/api/contact/messages/{ticket_id}",
            headers=admin_hdrs,
        )
        self.assertEqual(s_gone_msg, 404)

    def test_03d_corporate_sales_cms_image_upload_and_requests_lifecycle(self):
        # 1. Public GET /api/corporate-sales/content returns Figma 780:6445 defaults
        s_cfg, orig_cfg, _ = api_request(FRONTEND_PROXY, "/api/corporate-sales/content")
        self.assertEqual(s_cfg, 200)
        self.assertTrue(orig_cfg.get("heroTitle"))
        self.assertTrue(orig_cfg.get("heroDescription"))
        self.assertTrue(orig_cfg.get("heroImageUrl"))
        self.assertTrue(orig_cfg.get("consultationPhone"))
        self.assertEqual(len(orig_cfg.get("benefits", [])), 3)
        self.assertIn("فراتر از فروش", orig_cfg.get("introParagraph", ""))
        self.assertTrue(orig_cfg.get("formTitle"))

        # 2. Unauthenticated PUT /api/corporate-sales/content must return 401
        s_unauth_put, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/corporate-sales/content",
            "PUT",
            {"heroTitle": "تست غیرمجاز"},
        )
        self.assertEqual(s_unauth_put, 401)

        # 3. Validation rejects bad phone / missing fields
        s_bad_req, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/corporate-sales/requests",
            "POST",
            {
                "organizationName": "شرکت تست",
                "phone": "1234",
                "activityType": "فناوری اطلاعات",
                "message": "پیام تستی با شماره نامعتبر",
            },
        )
        self.assertEqual(s_bad_req, 400)

        # 4. Public POST /api/corporate-sales/requests with ALL 4 Figma fields (Persian digits accepted)
        s_sub, d_sub, _ = api_request(
            FRONTEND_PROXY,
            "/api/corporate-sales/requests",
            "POST",
            {
                "organizationName": "شرکت فناوری دای‌تک تست",
                "phone": "۰۹۱۲۸۷۶۵۴۳۲",
                "activityType": "آموزشی و کنفرانس",
                "message": "سلام، درخواست پیش‌فاکتور رسمی برای تجهیز ۳ سالن همایش داریم.",
            },
        )
        self.assertEqual(s_sub, 201, f"Submit corporate sales request failed: {d_sub}")
        req_id = d_sub.get("id")
        self.assertTrue(req_id)
        self.assertTrue(str(d_sub.get("trackingCode", "")).startswith("CS-"))
        self.assertEqual(d_sub.get("organizationName"), "شرکت فناوری دای‌تک تست")
        self.assertEqual(d_sub.get("phone"), "09128765432")
        self.assertEqual(d_sub.get("activityType"), "آموزشی و کنفرانس")
        self.assertEqual(d_sub.get("status"), "new")

        # 5. Unauthenticated GET /api/corporate-sales/requests must return 401
        s_unauth_list, _, _ = api_request(FRONTEND_PROXY, "/api/corporate-sales/requests")
        self.assertEqual(s_unauth_list, 401)

        # 6. Admin JWT: test CMS text update, multipart hero-image upload -> /api/pictures/{id},
        #    inbox list/detail/patch/delete, and restore original CMS content
        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        s_alog, d_alog, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": admin_email, "password": admin_password},
        )
        self.assertEqual(s_alog, 200)
        admin_hdrs = {"Authorization": f"Bearer {d_alog['token']}"}

        try:
            # 6a. Update textual & explanatory CMS content
            edited_cfg = dict(orig_cfg)
            edited_cfg["heroTitle"] = "عنوان ویرایش‌شده تست خرید سازمانی"
            edited_cfg["introParagraph"] = "پاراگراف توضیحی ویرایش‌شده جهت تست CMS."
            s_put, d_put, _ = api_request(
                FRONTEND_PROXY,
                "/api/corporate-sales/content",
                "PUT",
                edited_cfg,
                headers=admin_hdrs,
            )
            self.assertEqual(s_put, 200)
            self.assertEqual(d_put["heroTitle"], "عنوان ویرایش‌شده تست خرید سازمانی")
            self.assertEqual(d_put["introParagraph"], "پاراگراف توضیحی ویرایش‌شده جهت تست CMS.")

            # 6b. Upload real 1x1 PNG image via POST /api/corporate-sales/hero-image
            import base64
            png_bytes = base64.b64decode(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg=="
            )
            boundary = "----DaitechCorpUploadBoundary7806445"
            body_parts = (
                f"--{boundary}\r\n"
                f'Content-Disposition: form-data; name="file"; filename="test-hero.png"\r\n'
                f"Content-Type: image/png\r\n\r\n"
            ).encode("utf-8") + png_bytes + f"\r\n--{boundary}--\r\n".encode("utf-8")

            upload_req = urllib.request.Request(
                f"{BACKEND_NIMA}/api/corporate-sales/hero-image",
                data=body_parts,
                method="POST",
                headers={
                    "Authorization": f"Bearer {d_alog['token']}",
                    "Content-Type": f"multipart/form-data; boundary={boundary}",
                },
            )
            with urllib.request.urlopen(upload_req, timeout=15) as up_resp:
                self.assertEqual(up_resp.status, 200)
                up_data = json.loads(up_resp.read().decode("utf-8"))
            pic_id = up_data.get("pictureId")
            self.assertTrue(pic_id and pic_id > 0)
            self.assertEqual(up_data.get("heroImageUrl"), f"/api/pictures/{pic_id}")

            # Verify /api/pictures/{pic_id} serves exact PNG binary through Next.js proxy
            with urllib.request.urlopen(f"{FRONTEND_PROXY}/api/pictures/{pic_id}", timeout=15) as pic_resp:
                self.assertEqual(pic_resp.status, 200)
                self.assertIn("image/png", pic_resp.headers.get("Content-Type", ""))
                self.assertEqual(pic_resp.read(), png_bytes)

            # 6c. Admin inbox list, detail, PATCH status & adminNote
            s_lst, d_lst, _ = api_request(
                FRONTEND_PROXY,
                "/api/corporate-sales/requests?q=09128765432",
                headers=admin_hdrs,
            )
            self.assertEqual(s_lst, 200)
            self.assertTrue(any(r.get("id") == req_id for r in d_lst.get("items", [])))

            s_det, d_det, _ = api_request(
                FRONTEND_PROXY,
                f"/api/corporate-sales/requests/{req_id}",
                headers=admin_hdrs,
            )
            self.assertEqual(s_det, 200)
            self.assertEqual(d_det.get("activityType"), "آموزشی و کنفرانس")

            s_pat, d_pat, _ = api_request(
                FRONTEND_PROXY,
                f"/api/corporate-sales/requests/{req_id}",
                "PATCH",
                {
                    "isRead": True,
                    "status": "quoted",
                    "adminNote": "پیش‌فاکتور رسمی ارسال شد.",
                },
                headers=admin_hdrs,
            )
            self.assertEqual(s_pat, 200)
            self.assertTrue(d_pat.get("isRead"))
            self.assertEqual(d_pat.get("status"), "quoted")
            self.assertEqual(d_pat.get("adminNote"), "پیش‌فاکتور رسمی ارسال شد.")
        finally:
            # Always restore original CMS config & delete synthetic request
            restore_payload = dict(orig_cfg)
            if not restore_payload.get("heroImagePictureId"):
                restore_payload["heroImagePictureId"] = 0
            api_request(
                FRONTEND_PROXY,
                "/api/corporate-sales/content",
                "PUT",
                restore_payload,
                headers=admin_hdrs,
            )
            s_del, _, _ = api_request(
                FRONTEND_PROXY,
                f"/api/corporate-sales/requests/{req_id}",
                "DELETE",
                headers=admin_hdrs,
            )
            self.assertEqual(s_del, 200)

        s_gone, _, _ = api_request(
            FRONTEND_PROXY,
            f"/api/corporate-sales/requests/{req_id}",
            headers=admin_hdrs,
        )
        self.assertEqual(s_gone, 404)

    def test_03e_product_requests_cms_image_upload_and_5field_lifecycle(self):
        # 1. Public GET /api/product-requests/content returns Figma 1504:8468 defaults
        s_cfg, orig_cfg, _ = api_request(FRONTEND_PROXY, "/api/product-requests/content")
        self.assertEqual(s_cfg, 200)
        self.assertTrue(orig_cfg.get("heroTitle"))
        self.assertTrue(orig_cfg.get("heroDescription"))
        self.assertTrue(orig_cfg.get("heroImageUrl"))
        self.assertTrue(orig_cfg.get("consultationPhone"))
        self.assertTrue(orig_cfg.get("formTitle"))

        # 2. Unauthenticated PUT /api/product-requests/content must return 401
        s_unauth_put, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/product-requests/content",
            "PUT",
            {"heroTitle": "تست غیرمجاز"},
        )
        self.assertEqual(s_unauth_put, 401)

        # 3. Validation rejects unsafe javascript: productUrl & invalid phone
        s_bad_url, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/product-requests",
            "POST",
            {
                "productName": "Epson EH-LS12000B",
                "productUrl": "javascript:alert(1)",
                "phone": "09123456789",
                "email": "user@daitech.ir",
                "description": "تست امنیت لینک",
            },
        )
        self.assertEqual(s_bad_url, 400)

        s_bad_phone, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/product-requests",
            "POST",
            {
                "productName": "Epson EH-LS12000B",
                "productUrl": "https://epson.com/eh-ls12000b",
                "phone": "12345",
                "email": "user@daitech.ir",
                "description": "تست شماره نامعتبر",
            },
        )
        self.assertEqual(s_bad_phone, 400)

        # 4. Public POST /api/product-requests with ALL 5 Figma fields (Persian digits & schemeless URL normalized)
        s_sub, d_sub, _ = api_request(
            FRONTEND_PROXY,
            "/api/product-requests",
            "POST",
            {
                "productName": "ویدئو پروژکتور لیزری اپسون EH-LS12000B",
                "productUrl": "epson.com/for-home/projectors/eh-ls12000b",
                "phone": "۰۹۱۲۱۱۱۲۲۳۳",
                "email": "requester-test@daitech.ir",
                "description": "نیازمند ۲ دستگاه با گارانتی و رنگ مشکی هستم.",
            },
        )
        self.assertEqual(s_sub, 201, f"Submit product request failed: {d_sub}")
        req_id = d_sub.get("id")
        self.assertTrue(req_id)
        self.assertTrue(str(d_sub.get("trackingCode", "")).startswith("PR-"))
        self.assertEqual(d_sub.get("productName"), "ویدئو پروژکتور لیزری اپسون EH-LS12000B")
        self.assertEqual(d_sub.get("productUrl"), "https://epson.com/for-home/projectors/eh-ls12000b")
        self.assertEqual(d_sub.get("phone"), "09121112233")
        self.assertEqual(d_sub.get("email"), "requester-test@daitech.ir")
        self.assertEqual(d_sub.get("description"), "نیازمند ۲ دستگاه با گارانتی و رنگ مشکی هستم.")
        self.assertEqual(d_sub.get("status"), "new")

        # 5. Unauthenticated GET /api/product-requests must return 401
        s_unauth_list, _, _ = api_request(FRONTEND_PROXY, "/api/product-requests")
        self.assertEqual(s_unauth_list, 401)

        # 6. Admin JWT: test CMS text update, multipart hero-image upload -> /api/pictures/{id},
        #    inbox list/detail/patch/delete, and restore original CMS content
        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        s_alog, d_alog, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": admin_email, "password": admin_password},
        )
        self.assertEqual(s_alog, 200)
        admin_hdrs = {"Authorization": f"Bearer {d_alog['token']}"}

        try:
            edited_cfg = dict(orig_cfg)
            edited_cfg["heroTitle"] = "عنوان ویرایش‌شده تست درخواست محصول"
            edited_cfg["heroDescription"] = "توضیحات ویرایش‌شده تست CMS درخواست محصول."
            s_put, d_put, _ = api_request(
                FRONTEND_PROXY,
                "/api/product-requests/content",
                "PUT",
                edited_cfg,
                headers=admin_hdrs,
            )
            self.assertEqual(s_put, 200)
            self.assertEqual(d_put["heroTitle"], "عنوان ویرایش‌شده تست درخواست محصول")
            self.assertEqual(d_put["heroDescription"], "توضیحات ویرایش‌شده تست CMS درخواست محصول.")

            import base64
            png_bytes = base64.b64decode(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg=="
            )
            boundary = "----DaitechProdReqUploadBoundary15048468"
            body_parts = (
                f"--{boundary}\r\n"
                f'Content-Disposition: form-data; name="file"; filename="test-pr-hero.png"\r\n'
                f"Content-Type: image/png\r\n\r\n"
            ).encode("utf-8") + png_bytes + f"\r\n--{boundary}--\r\n".encode("utf-8")

            upload_req = urllib.request.Request(
                f"{BACKEND_NIMA}/api/product-requests/hero-image",
                data=body_parts,
                method="POST",
                headers={
                    "Authorization": f"Bearer {d_alog['token']}",
                    "Content-Type": f"multipart/form-data; boundary={boundary}",
                },
            )
            with urllib.request.urlopen(upload_req, timeout=15) as up_resp:
                self.assertEqual(up_resp.status, 200)
                up_data = json.loads(up_resp.read().decode("utf-8"))
            pic_id = up_data.get("pictureId")
            self.assertTrue(pic_id and pic_id > 0)
            self.assertEqual(up_data.get("heroImageUrl"), f"/api/pictures/{pic_id}")

            with urllib.request.urlopen(f"{FRONTEND_PROXY}/api/pictures/{pic_id}", timeout=15) as pic_resp:
                self.assertEqual(pic_resp.status, 200)
                self.assertIn("image/png", pic_resp.headers.get("Content-Type", ""))
                self.assertEqual(pic_resp.read(), png_bytes)

            s_lst, d_lst, _ = api_request(
                FRONTEND_PROXY,
                "/api/product-requests?q=EH-LS12000B",
                headers=admin_hdrs,
            )
            self.assertEqual(s_lst, 200)
            self.assertTrue(any(r.get("id") == req_id for r in d_lst.get("items", [])))

            s_det, d_det, _ = api_request(
                FRONTEND_PROXY,
                f"/api/product-requests/{req_id}",
                headers=admin_hdrs,
            )
            self.assertEqual(s_det, 200)
            self.assertEqual(d_det.get("email"), "requester-test@daitech.ir")

            s_pat, d_pat, _ = api_request(
                FRONTEND_PROXY,
                f"/api/product-requests/{req_id}",
                "PATCH",
                {
                    "isRead": True,
                    "status": "sourcing",
                    "adminNote": "در حال استعلام از تأمین‌کننده امارات.",
                },
                headers=admin_hdrs,
            )
            self.assertEqual(s_pat, 200)
            self.assertTrue(d_pat.get("isRead"))
            self.assertEqual(d_pat.get("status"), "sourcing")
            self.assertEqual(d_pat.get("adminNote"), "در حال استعلام از تأمین‌کننده امارات.")
        finally:
            restore_payload = dict(orig_cfg)
            if not restore_payload.get("heroImagePictureId"):
                restore_payload["heroImagePictureId"] = 0
            api_request(
                FRONTEND_PROXY,
                "/api/product-requests/content",
                "PUT",
                restore_payload,
                headers=admin_hdrs,
            )
            s_del, _, _ = api_request(
                FRONTEND_PROXY,
                f"/api/product-requests/{req_id}",
                "DELETE",
                headers=admin_hdrs,
            )
            self.assertEqual(s_del, 200)

        s_gone_pr, _, _ = api_request(
            FRONTEND_PROXY,
            f"/api/product-requests/{req_id}",
            headers=admin_hdrs,
        )
        self.assertEqual(s_gone_pr, 404)

    def test_04_nextjs_proxy_parity(self):
        endpoints = [
            "/api/products?pageSize=4",
            "/api/products/8",
            "/api/products/9",
            "/api/categories",
            "/api/brands",
            "/api/offers",
            "/api/footer",
            "/api/storefront/home-config",
            "/api/blogs",
        ]
        for ep in endpoints:
            s_dir, d_dir, _ = api_request(BACKEND_NIMA, ep)
            s_prx, d_prx, _ = api_request(FRONTEND_PROXY, ep)
            self.assertEqual(s_dir, 200, f"Direct failed for {ep}")
            self.assertEqual(s_prx, 200, f"Proxy failed for {ep}")
            if isinstance(d_dir, dict):
                self.assertEqual(set(d_dir.keys()), set(d_prx.keys()), f"Key drift on {ep}")
            elif isinstance(d_dir, list):
                self.assertEqual(len(d_dir), len(d_prx), f"List length drift on {ep}")


class Test04AuthOtpAndProfileLifecycle(unittest.TestCase):
    def test_01_full_otp_signup_migration_profile_login_reset_lifecycle(self):
        phone = random_test_phone()
        phone_fa = to_persian_digits(phone)
        guest1 = new_guest_id()

        # 1. Invalid phone format -> 400
        s_bad, d_bad, _ = api_request(
            FRONTEND_PROXY, "/api/auth/check-phone", "POST", {"phone": "12345"}
        )
        self.assertEqual(s_bad, 400)
        self.assertIn("۰۹۱۲۳۴۵۶۷۸۹", d_bad.get("message", ""))

        # 2. Check new phone (Persian digits accepted & normalized)
        s_chk, d_chk, _ = api_request(
            FRONTEND_PROXY, "/api/auth/check-phone", "POST", {"phone": phone_fa}
        )
        self.assertEqual(s_chk, 200)
        self.assertFalse(d_chk["exists"])
        self.assertEqual(d_chk["phone"], phone)

        # 3. Login / Reset OTP on non-existent phone -> 404
        for purpose in ("login", "reset"):
            s404, _, _ = api_request(
                FRONTEND_PROXY,
                "/api/auth/otp/send",
                "POST",
                {"phone": phone, "purpose": purpose},
            )
            self.assertEqual(s404, 404)

        # 4. Seed guest cart + wishlist + product satisfaction BEFORE signup
        g_hdrs = {"X-Guest-Id": guest1}
        s_gc, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/cart/items",
            "POST",
            {"productId": 8, "quantity": 1},
            headers=g_hdrs,
        )
        self.assertEqual(s_gc, 200)
        s_gw, _, _ = api_request(
            FRONTEND_PROXY, "/api/wishlist/toggle/8", "POST", headers=g_hdrs
        )
        self.assertEqual(s_gw, 200)
        s_gs, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/products/8/satisfaction",
            "POST",
            {"action": "like"},
            headers=g_hdrs,
        )
        self.assertEqual(s_gs, 200)

        # 5. Send signup OTP -> returns 4-digit devCode
        s_otp, d_otp, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/otp/send",
            "POST",
            {"phone": phone, "purpose": "signup"},
        )
        self.assertEqual(s_otp, 200)
        dev_code = d_otp.get("devCode")
        self.assertTrue(dev_code and len(dev_code) == 4 and dev_code.isdigit())

        # 6. Verify with invalid length & wrong code -> 400
        s_short, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/otp/verify",
            "POST",
            {"phone": phone, "code": "12", "purpose": "signup"},
        )
        self.assertEqual(s_short, 400)

        wrong_code = "0000" if dev_code != "0000" else "9999"
        s_wrong, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/otp/verify",
            "POST",
            {"phone": phone, "code": wrong_code, "purpose": "signup"},
        )
        self.assertEqual(s_wrong, 400)

        # 7. Verify with valid code (using Persian digits!) -> returns verificationToken
        s_ver, d_ver, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/otp/verify",
            "POST",
            {"phone": phone_fa, "code": to_persian_digits(dev_code), "purpose": "signup"},
        )
        self.assertEqual(s_ver, 200)
        self.assertTrue(d_ver.get("verified"))
        vtoken = d_ver.get("verificationToken")
        self.assertTrue(vtoken)

        # 8. Reusing consumed OTP code -> 400
        s_reuse_otp, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/otp/verify",
            "POST",
            {"phone": phone, "code": dev_code, "purpose": "signup"},
        )
        self.assertEqual(s_reuse_otp, 400)

        # 9. Complete signup validation (short password -> 400, bad token -> 401)
        s_spw, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/complete-signup",
            "POST",
            {"phone": phone, "verificationToken": vtoken, "password": "123"},
        )
        self.assertEqual(s_spw, 400)

        s_btok, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/complete-signup",
            "POST",
            {"phone": phone, "verificationToken": "INVALID_TOKEN", "password": "Password@1"},
        )
        self.assertEqual(s_btok, 401)

        # 10. Complete signup (passing X-Guest-Id so guest cart/wishlist/satisfaction migrate!)
        s_comp, d_comp, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/complete-signup",
            "POST",
            {"phone": phone, "verificationToken": vtoken, "password": "Password@1"},
            headers=g_hdrs,
        )
        self.assertEqual(s_comp, 200)
        jwt_token = d_comp.get("token")
        self.assertTrue(jwt_token and jwt_token.count(".") == 2)
        self.assertEqual(d_comp["user"]["phone"], phone)
        self.assertEqual(d_comp["user"]["tierName"], "سطح برنزی")
        self.assertEqual(d_comp["user"]["pointsBalance"], 0)

        # 11. Reusing verificationToken -> 401
        s_recomp, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/complete-signup",
            "POST",
            {"phone": phone, "verificationToken": vtoken, "password": "Password@1"},
        )
        self.assertEqual(s_recomp, 401)

        auth_hdrs = {"Authorization": f"Bearer {jwt_token}"}

        # 12. Verify guest cart, wishlist, AND satisfaction vote migrated cleanly to authenticated account!
        s_mc, d_mc, _ = api_request(FRONTEND_PROXY, "/api/cart", headers=auth_hdrs)
        self.assertEqual(s_mc, 200)
        self.assertEqual(d_mc["totalItems"], 1)
        self.assertEqual(d_mc["items"][0]["productId"], 8)

        s_mw, d_mw, _ = api_request(FRONTEND_PROXY, "/api/wishlist", headers=auth_hdrs)
        self.assertEqual(s_mw, 200)
        self.assertIn(8, d_mw["productIds"])

        s_ms, d_ms, _ = api_request(
            FRONTEND_PROXY, "/api/products/8/satisfaction", headers=auth_hdrs
        )
        self.assertEqual(s_ms, 200)
        self.assertEqual(d_ms["userVote"], "like")

        # Clear migrated satisfaction vote so counts return to baseline
        api_request(
            FRONTEND_PROXY,
            "/api/products/8/satisfaction",
            "POST",
            {"action": "clear"},
            headers=auth_hdrs,
        )

        # 13. /api/auth/me auth guard (no token -> 401, forged token -> 401, valid -> 200)
        s_noauth, _, _ = api_request(FRONTEND_PROXY, "/api/auth/me")
        self.assertEqual(s_noauth, 401)

        s_badjwt, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/me",
            headers={"Authorization": "Bearer aaa.bbb.ccc"},
        )
        self.assertEqual(s_badjwt, 401)

        s_me, d_me, _ = api_request(FRONTEND_PROXY, "/api/auth/me", headers=auth_hdrs)
        self.assertEqual(s_me, 200)
        self.assertEqual(d_me["user"]["phone"], phone)

        # 14. Update Profile (including legal fields & Persian digit normalization)
        s_upd, d_upd, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/profile",
            "PUT",
            {
                "firstName": "تست-اتوماتیک",
                "lastName": "دای‌تک",
                "nationalCode": "۰۰۱۲۳۴۵۶۷۸",
                "company": "شرکت تست دای‌تک",
                "economicCode": "۴۱۱۱۲۳۴۵۶۷۸۹",
                "useLegalInfo": True,
            },
            headers=auth_hdrs,
        )
        self.assertEqual(s_upd, 200)
        self.assertEqual(d_upd["user"]["firstName"], "تست-اتوماتیک")
        self.assertEqual(d_upd["user"]["nationalCode"], "0012345678")
        self.assertEqual(d_upd["user"]["economicCode"], "411123456789")
        self.assertTrue(d_upd["user"]["useLegalInfo"])

        # 15. Password login: wrong -> 401, Persian-digit phone + right password -> 200
        s_wlog, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": phone, "password": "WrongPassword"},
        )
        self.assertEqual(s_wlog, 401)

        s_log, d_log, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": phone_fa, "password": "Password@1"},
        )
        self.assertEqual(s_log, 200)
        self.assertTrue(d_log.get("token"))

        # 16. Passwordless OTP login
        s_l1, d_l1, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/otp/send",
            "POST",
            {"phone": phone, "purpose": "login"},
        )
        self.assertEqual(s_l1, 200)
        s_l2, d_l2, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/otp/verify",
            "POST",
            {"phone": phone, "code": d_l1["devCode"], "purpose": "login"},
        )
        self.assertEqual(s_l2, 200)
        self.assertTrue(d_l2.get("token"))

        # 17. Reset password flow + verify guest cart migration during ResetPassword (AUD-BE-01)
        guest2 = new_guest_id()
        g2_hdrs = {"X-Guest-Id": guest2}
        api_request(
            FRONTEND_PROXY,
            "/api/cart/items",
            "POST",
            {"productId": 9, "quantity": 1},
            headers=g2_hdrs,
        )

        s_r1, d_r1, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/otp/send",
            "POST",
            {"phone": phone, "purpose": "reset"},
        )
        self.assertEqual(s_r1, 200)
        s_r2, d_r2, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/otp/verify",
            "POST",
            {"phone": phone, "code": d_r1["devCode"], "purpose": "reset"},
        )
        self.assertEqual(s_r2, 200)
        s_r3, d_r3, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/reset-password",
            "POST",
            {
                "phone": phone,
                "verificationToken": d_r2["verificationToken"],
                "newPassword": "NewPassword@2",
            },
            headers=g2_hdrs,
        )
        self.assertEqual(s_r3, 200)
        new_jwt = d_r3["token"]

        # Verify guest2 product #9 migrated into user's cart on ResetPassword!
        s_rcart, d_rcart, _ = api_request(
            FRONTEND_PROXY, "/api/cart", headers={"Authorization": f"Bearer {new_jwt}"}
        )
        self.assertEqual(s_rcart, 200)
        cart_pids = {it["productId"] for it in d_rcart["items"]}
        self.assertIn(9, cart_pids, "AUD-BE-01: ResetPassword must migrate guest cart items")

        # Old password must now fail; new password must succeed
        s_old, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": phone, "password": "Password@1"},
        )
        self.assertEqual(s_old, 401)
        s_new, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": phone, "password": "NewPassword@2"},
        )
        self.assertEqual(s_new, 200)

        # 18. Register endpoint validation & Persian digit error message
        s_reg_bad, d_reg_bad, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/register",
            "POST",
            {"firstName": "تست", "phone": "1234", "password": "Password@1"},
        )
        self.assertEqual(s_reg_bad, 400)
        self.assertIn("۰۹۱۲۳۴۵۶۷۸۹", d_reg_bad.get("message", ""))

        s_reg_dup, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/register",
            "POST",
            {"firstName": "تست", "phone": phone, "password": "Password@1"},
        )
        self.assertEqual(s_reg_dup, 409)

        # 19. Logout
        s_out, d_out, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/logout",
            "POST",
            headers={"Authorization": f"Bearer {new_jwt}"},
        )
        self.assertEqual(s_out, 200)
        self.assertTrue(d_out.get("ok"))


class Test05Wishlist(unittest.TestCase):
    def test_01_wishlist_toggle_add_remove_and_404(self):
        hdrs = {"X-Guest-Id": new_guest_id()}
        s0, d0, _ = api_request(FRONTEND_PROXY, "/api/wishlist", headers=hdrs)
        self.assertEqual(s0, 200)
        self.assertEqual(d0["count"], 0)

        s1, d1, _ = api_request(FRONTEND_PROXY, "/api/wishlist/toggle/8", "POST", headers=hdrs)
        self.assertEqual(s1, 200)
        self.assertTrue(d1["isFavorite"])
        self.assertEqual(d1["count"], 1)
        self.assertIn(8, d1["productIds"])

        s2, d2, _ = api_request(FRONTEND_PROXY, "/api/wishlist/toggle/8", "POST", headers=hdrs)
        self.assertEqual(s2, 200)
        self.assertFalse(d2["isFavorite"])
        self.assertEqual(d2["count"], 0)

        s404, _, _ = api_request(
            FRONTEND_PROXY, "/api/wishlist/toggle/999999", "POST", headers=hdrs
        )
        self.assertEqual(s404, 404)


class Test06ShoppingCartAndUpsellMath(unittest.TestCase):
    def test_01_cart_crud_batch_stock_guard_and_5pct_upsell_parity(self):
        hdrs = {"X-Guest-Id": new_guest_id()}

        # Invalid product -> 400 / 404
        s_bad, _, _ = api_request(
            FRONTEND_PROXY, "/api/cart/items", "POST", {"productId": 0, "quantity": 1}, headers=hdrs
        )
        self.assertEqual(s_bad, 400)
        s_nf, _, _ = api_request(
            FRONTEND_PROXY, "/api/cart/items", "POST", {"productId": 999999, "quantity": 1}, headers=hdrs
        )
        self.assertEqual(s_nf, 404)

        # Add 1st product (#8)
        s1, c1, _ = api_request(
            FRONTEND_PROXY, "/api/cart/items", "POST", {"productId": 8, "quantity": 1}, headers=hdrs
        )
        self.assertEqual(s1, 200)
        self.assertEqual(c1["totalItems"], 1)
        self.assertFalse(c1["upsellDiscountEligible"])
        self.assertEqual(float(c1["upsellExtraDiscount"]), 0.0)
        self.assertGreater(int(c1["estimatedClubPoints"]), 0)
        self.assertTrue(len(c1["items"][0].get("warrantyTitle", "")) > 3)
        cart_item_id = c1["items"][0]["id"]

        # Stock-exceeding PATCH must return 400 WITHOUT revealing numeric stock digits!
        s_over, d_over, _ = api_request(
            FRONTEND_PROXY,
            f"/api/cart/items/{cart_item_id}",
            "PATCH",
            {"quantity": 999999},
            headers=hdrs,
        )
        self.assertEqual(s_over, 400)
        self.assertNotRegex(
            d_over.get("message", ""),
            r"[0-9۰-۹]",
            "Stock cap error message must not leak numeric warehouse stock quantity",
        )

        # Empty batch -> 400
        s_eb, _, _ = api_request(
            FRONTEND_PROXY, "/api/cart/items/batch", "POST", {"items": []}, headers=hdrs
        )
        self.assertEqual(s_eb, 400)

        # Batch add a 2nd distinct product (#9) -> activates 5% upsell extra discount
        s_b, c2, _ = api_request(
            FRONTEND_PROXY,
            "/api/cart/items/batch",
            "POST",
            {"items": [{"productId": 9, "quantity": 1}]},
            headers=hdrs,
        )
        self.assertEqual(s_b, 200)
        self.assertEqual(c2["totalItems"], 2)
        self.assertTrue(c2["upsellDiscountEligible"])

        min_line = min(float(it["lineTotal"]) for it in c2["items"])
        expected_5pct = round(min_line * 0.05)
        self.assertEqual(float(c2["upsellExtraDiscount"]), float(expected_5pct))

        # Checkout extras MUST agree 100% with Cart on upsellExtraDiscount & estimatedClubPoints
        s_ex, ex, _ = api_request(FRONTEND_PROXY, "/api/checkout/extras", headers=hdrs)
        self.assertEqual(s_ex, 200)
        self.assertEqual(
            float(ex["upsellExtraDiscount"]),
            float(c2["upsellExtraDiscount"]),
            "Cart and Checkout Extras upsellExtraDiscount must match exactly",
        )
        self.assertEqual(
            int(ex["loyalty"]["estimatedPoints"]),
            int(c2["estimatedClubPoints"]),
            "Cart and Checkout Extras estimatedClubPoints must match exactly",
        )
        self.assertEqual(len(ex["upsells"]), 3)
        for u in ex["upsells"]:
            self.assertEqual(
                float(u["discountedPrice"]),
                float(round(float(u["price"]) * 0.95)),
            )

        # Quantity=0 via PATCH removes item cleanly
        s_z, cz, _ = api_request(
            FRONTEND_PROXY,
            f"/api/cart/items/{cart_item_id}",
            "PATCH",
            {"quantity": 0},
            headers=hdrs,
        )
        self.assertEqual(s_z, 200)
        self.assertEqual(cz["totalItems"], 1)

        # DELETE /api/cart clears entire cart
        s_clr, c_clr, _ = api_request(FRONTEND_PROXY, "/api/cart", "DELETE", headers=hdrs)
        self.assertEqual(s_clr, 200)
        self.assertTrue(c_clr.get("ok"))
        self.assertGreaterEqual(c_clr.get("removed", 0), 1)
        s_after, c_after, _ = api_request(FRONTEND_PROXY, "/api/cart", headers=hdrs)
        self.assertEqual(s_after, 200)
        self.assertEqual(c_after["totalItems"], 0)
        self.assertEqual(len(c_after["items"]), 0)


class Test07ProductSatisfactionDissatisfactionAndReviews(unittest.TestCase):
    def test_01_satisfaction_like_toggle_and_dissatisfaction_isolation(self):
        hdrs = {"X-Guest-Id": new_guest_id()}

        # Baseline parity between /api/products/8 and /api/products/8/satisfaction
        _, prod8, _ = api_request(FRONTEND_PROXY, "/api/products/8", headers=hdrs)
        s0, sat0, _ = api_request(
            FRONTEND_PROXY, "/api/products/8/satisfaction", headers=hdrs
        )
        self.assertEqual(s0, 200)
        self.assertEqual(sat0["satisfiedCount"], prod8["satisfiedCount"])
        self.assertIsNone(sat0["userVote"])

        # Invalid action -> 400
        s_inv, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/products/8/satisfaction",
            "POST",
            {"action": "invalid_action"},
            headers=hdrs,
        )
        self.assertEqual(s_inv, 400)

        # Like -> +1 & persists
        s_lk, sat_lk, _ = api_request(
            FRONTEND_PROXY,
            "/api/products/8/satisfaction",
            "POST",
            {"action": "like"},
            headers=hdrs,
        )
        self.assertEqual(s_lk, 200)
        self.assertEqual(sat_lk["userVote"], "like")
        self.assertEqual(sat_lk["satisfiedCount"], sat0["satisfiedCount"] + 1)

        # Click like again -> toggle off back to baseline
        s_off, sat_off, _ = api_request(
            FRONTEND_PROXY,
            "/api/products/8/satisfaction",
            "POST",
            {"action": "like"},
            headers=hdrs,
        )
        self.assertEqual(s_off, 200)
        self.assertIsNone(sat_off["userVote"])
        self.assertEqual(sat_off["satisfiedCount"], sat0["satisfiedCount"])

        # Dissatisfaction empty reason -> 400
        s_empty, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/products/8/dissatisfaction",
            "POST",
            {"reason": "   "},
            headers=hdrs,
        )
        self.assertEqual(s_empty, 400)

        # Dissatisfaction valid -> sets dislike & does NOT appear in public reviews
        _, rev_before, _ = api_request(FRONTEND_PROXY, "/api/products/8/reviews", headers=hdrs)
        before_count = rev_before["total"]

        s_dis, d_dis, _ = api_request(
            FRONTEND_PROXY,
            "/api/products/8/dissatisfaction",
            "POST",
            {"reason": "[AUTOTEST] بازخورد خصوصی تست نارضایتی"},
            headers=hdrs,
        )
        self.assertEqual(s_dis, 200)
        self.assertTrue(d_dis["ok"])
        self.assertEqual(d_dis["userVote"], "dislike")
        self.assertEqual(d_dis["dissatisfiedCount"], sat0["dissatisfiedCount"] + 1)

        _, rev_after, _ = api_request(FRONTEND_PROXY, "/api/products/8/reviews", headers=hdrs)
        self.assertEqual(
            rev_after["total"],
            before_count,
            "Private dissatisfaction reason must NOT pollute public product reviews",
        )

    def test_02_reviews_create_reply_sort_and_helpful_toggle(self):
        hdrs = {"X-Guest-Id": new_guest_id()}

        # Empty review -> 400
        s_bad, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/products/8/reviews",
            "POST",
            {"author": "تست", "text": "  ", "rating": 5},
            headers=hdrs,
        )
        self.assertEqual(s_bad, 400)

        # Create root review
        s_c1, r1, _ = api_request(
            FRONTEND_PROXY,
            "/api/products/8/reviews",
            "POST",
            {"author": "کاربر تست ۱", "text": "[AUTOTEST] کیفیت تصویر عالی است", "rating": 5},
            headers=hdrs,
        )
        self.assertEqual(s_c1, 200)
        CREATED_REVIEW_IDS.append(r1["id"])
        self.assertEqual(r1["rating"], 5)
        self.assertEqual(r1["helpfulYesTotal"], 0)
        self.assertFalse(r1["userVotedHelpful"])

        # Create threaded reply
        s_c2, r2, _ = api_request(
            FRONTEND_PROXY,
            "/api/products/8/reviews",
            "POST",
            {
                "author": "کاربر تست ۲",
                "text": "[AUTOTEST] ممنون از نظر شما",
                "rating": 5,
                "replyToReviewId": r1["id"],
                "replyToAuthor": "کاربر تست ۱",
            },
            headers=hdrs,
        )
        self.assertEqual(s_c2, 200)
        CREATED_REVIEW_IDS.append(r2["id"])
        self.assertIn("در پاسخ به کاربر تست ۱", r2["text"])

        # Vote helpful on r1 -> 1st click = +1 / true, 2nd click = toggle off 0 / false
        s_v1, v1, _ = api_request(
            FRONTEND_PROXY,
            f"/api/products/8/reviews/{r1['id']}/helpful",
            "POST",
            {"isHelpful": True},
            headers=hdrs,
        )
        self.assertEqual(s_v1, 200)
        self.assertEqual(v1["helpfulYesTotal"], 1)
        self.assertTrue(v1["userVotedHelpful"])

        # Server-side sort=helpful puts r1 at top
        s_sh, d_sh, _ = api_request(
            FRONTEND_PROXY, "/api/products/8/reviews?sort=helpful", headers=hdrs
        )
        self.assertEqual(s_sh, 200)
        found_r1 = next((x for x in d_sh["reviews"] if x["id"] == r1["id"]), None)
        self.assertIsNotNone(found_r1)
        self.assertTrue(found_r1["userVotedHelpful"])

        # Toggle off helpful vote
        s_v2, v2, _ = api_request(
            FRONTEND_PROXY,
            f"/api/products/8/reviews/{r1['id']}/helpful",
            "POST",
            {"isHelpful": True},
            headers=hdrs,
        )
        self.assertEqual(s_v2, 200)
        self.assertEqual(v2["helpfulYesTotal"], 0)
        self.assertFalse(v2["userVotedHelpful"])

        # Verify sort=newest and sort=oldest
        for mode in ("newest", "oldest"):
            sm, dm, _ = api_request(
                FRONTEND_PROXY, f"/api/products/8/reviews?sort={mode}", headers=hdrs
            )
            self.assertEqual(sm, 200)
            self.assertIsInstance(dm["reviews"], list)


class Test08AddressesCheckoutOrdersAndSandboxPayment(unittest.TestCase):
    def _create_authenticated_user(self):
        phone = random_test_phone()
        s1, d1, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/otp/send",
            "POST",
            {"phone": phone, "purpose": "signup"},
        )
        self.assertEqual(s1, 200)
        s2, d2, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/otp/verify",
            "POST",
            {"phone": phone, "code": d1["devCode"], "purpose": "signup"},
        )
        self.assertEqual(s2, 200)
        s3, d3, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/complete-signup",
            "POST",
            {
                "phone": phone,
                "verificationToken": d2["verificationToken"],
                "password": "Checkout@123",
            },
        )
        self.assertEqual(s3, 200)
        return {"Authorization": f"Bearer {d3['token']}"}

    def test_01_full_address_checkout_sandbox_payment_and_order_history(self):
        hdrs = self._create_authenticated_user()

        # 1. Address validation (missing required -> 400; legal missing company -> 400)
        s_b1, _, _ = api_request(
            FRONTEND_PROXY, "/api/addresses", "POST", {"firstName": ""}, headers=hdrs
        )
        self.assertEqual(s_b1, 400)

        s_b2, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/addresses",
            "POST",
            {
                "buyerType": "legal",
                "firstName": "تست-اتوماتیک",
                "phoneNumber": "09120000001",
                "address1": "تهران خیابان ولیعصر",
                "company": "",
            },
            headers=hdrs,
        )
        self.assertEqual(s_b2, 400)

        # 2. Create individual + legal addresses, delete legal address
        s_a1, a1_wrap, _ = api_request(
            FRONTEND_PROXY,
            "/api/addresses",
            "POST",
            {
                "buyerType": "individual",
                "firstName": "تست-اتوماتیک",
                "lastName": "حقیقی",
                "nationalCode": "۰۰۱۲۳۴۵۶۷۸",
                "phoneNumber": "۰۹۱۲۱۱۱۲۲۳۳",
                "province": "تهران",
                "city": "تهران",
                "address1": "خیابان آزادی پلاک ۱۰",
                "zipPostalCode": "۱۳۴۵۶۷۸۹۰۱",
            },
            headers=hdrs,
        )
        self.assertEqual(s_a1, 200)
        a1 = a1_wrap["address"]
        self.assertEqual(a1["phoneNumber"], "09121112233")
        self.assertEqual(a1["nationalCode"], "0012345678")
        ship_addr_id = a1["id"]

        s_a2, a2_wrap, _ = api_request(
            FRONTEND_PROXY,
            "/api/addresses",
            "POST",
            {
                "buyerType": "legal",
                "firstName": "تست-اتوماتیک",
                "lastName": "حقوقی",
                "company": "شرکت تست دای‌تک",
                "economicCode": "۴۱۱۱۲۳۴۵۶۷۸۹",
                "companyNationalId": "۱۴۰۰۱۲۳۴۵۶۷",
                "registrationNumber": "۳۵۵۶۵۷",
                "phoneNumber": "09121112244",
                "province": "تهران",
                "city": "تهران",
                "address1": "میدان ونک برج نگار",
            },
            headers=hdrs,
        )
        self.assertEqual(s_a2, 200)
        a2 = a2_wrap["address"]
        self.assertEqual(a2["buyerType"], "legal")
        self.assertEqual(a2["company"], "شرکت تست دای‌تک")

        s_del, _, _ = api_request(
            FRONTEND_PROXY, f"/api/addresses/{a2['id']}", "DELETE", headers=hdrs
        )
        self.assertEqual(s_del, 200)

        # 3. Shipping & Payment methods + Invalid coupon/giftcard -> 400
        s_sm, sm, _ = api_request(FRONTEND_PROXY, "/api/checkout/shipping-methods")
        self.assertEqual(s_sm, 200)
        self.assertGreater(len(sm["methods"]), 0)

        s_pm, pm, _ = api_request(FRONTEND_PROXY, "/api/checkout/payment-methods")
        self.assertEqual(s_pm, 200)
        self.assertGreater(len(pm["paymentMethods"]), 0)

        s_ic, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/validate-coupon",
            "POST",
            {"code": "INVALID_CODE_999", "subtotal": 50000000},
            headers=hdrs,
        )
        self.assertEqual(s_ic, 400)

        s_ig, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/validate-giftcard",
            "POST",
            {"code": "INVALID_GIFT_999", "subtotal": 50000000},
            headers=hdrs,
        )
        self.assertEqual(s_ig, 400)

        # 4. Empty cart checkout -> 400
        s_empty_ord, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/orders",
            "POST",
            {"addressId": ship_addr_id, "shippingMethodId": "post", "paymentMethod": "online"},
            headers=hdrs,
        )
        self.assertEqual(s_empty_ord, 400)

        # 5. Add 2 distinct products (#8 and #9) so 5% upsell discount & club discount apply
        s_add, cart, _ = api_request(
            FRONTEND_PROXY,
            "/api/cart/items/batch",
            "POST",
            {"items": [{"productId": 8, "quantity": 1}, {"productId": 9, "quantity": 1}]},
            headers=hdrs,
        )
        self.assertEqual(s_add, 200)
        self.assertTrue(cart["upsellDiscountEligible"])

        _, extras, _ = api_request(FRONTEND_PROXY, "/api/checkout/extras", headers=hdrs)
        post_method = next((m for m in sm["methods"] if m["id"] == "post"), sm["methods"][0])

        # 6. Place Order with Online Sandbox Gateway
        s_ord, ord_res, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/orders",
            "POST",
            {
                "addressId": ship_addr_id,
                "shippingAddressId": ship_addr_id,
                "billingSameAsShipping": True,
                "shippingMethodId": post_method["id"],
                "paymentMethod": "online",
                "paymentGateway": "sandbox",
                "buyerType": "individual",
                "deliveryDate": "فردا",
            },
            headers=hdrs,
        )
        self.assertEqual(s_ord, 200)
        order = ord_res["order"]
        order_id = order["id"]
        CREATED_ORDER_IDS.append(order_id)

        self.assertTrue(ord_res.get("requiresPaymentRedirect"))
        redirect_url = ord_res.get("paymentRedirectUrl", "")
        self.assertIn("/payment/sandbox?", redirect_url)

        # Verify exact math: total = subtotal + shipping - clubDiscount - upsellExtraDiscount
        expected_total = max(
            0.0,
            float(cart["totalPrice"])
            + float(post_method["cost"])
            - float(extras["loyalty"]["tierDiscount"])
            - float(cart["upsellExtraDiscount"]),
        )
        self.assertEqual(float(order["total"]), expected_total)
        self.assertEqual(
            float(order["upsellExtraDiscount"]), float(cart["upsellExtraDiscount"])
        )

        # Cart must now be empty
        _, cart_after, _ = api_request(FRONTEND_PROXY, "/api/cart", headers=hdrs)
        self.assertEqual(cart_after["totalItems"], 0)

        # Extract token from redirect URL
        parsed_q = urllib.parse.parse_qs(urllib.parse.urlparse(redirect_url).query)
        sandbox_token = parsed_q["token"][0]

        # 7. Sandbox session: bad token -> 400, valid token -> 200
        s_sb_bad, _, _ = api_request(
            FRONTEND_PROXY, f"/api/checkout/sandbox/{order_id}?token=WRONG"
        )
        self.assertEqual(s_sb_bad, 400)

        s_sb_ok, sb_data, _ = api_request(
            FRONTEND_PROXY,
            f"/api/checkout/sandbox/{order_id}?token={urllib.parse.quote(sandbox_token)}",
        )
        self.assertEqual(s_sb_ok, 200)
        self.assertFalse(sb_data["isPaid"])
        self.assertEqual(float(sb_data["amount"]), expected_total)

        # 8. Sandbox verify failed -> success -> idempotent repeat success
        s_vf, vf, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/sandbox/verify",
            "POST",
            {"orderId": order_id, "token": sandbox_token, "status": "failed"},
        )
        self.assertEqual(s_vf, 200)
        self.assertFalse(vf["success"])

        s_vs, vs, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/sandbox/verify",
            "POST",
            {
                "orderId": order_id,
                "token": sandbox_token,
                "status": "success",
                "cardNumber": "6037-9918-0000-1234",
            },
        )
        self.assertEqual(s_vs, 200)
        self.assertTrue(vs["success"])
        tx_code = vs["transactionCode"]
        self.assertTrue(tx_code)

        # Idempotency check: second verify returns SAME transactionCode
        s_vs2, vs2, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/sandbox/verify",
            "POST",
            {"orderId": order_id, "token": sandbox_token, "status": "success"},
        )
        self.assertEqual(s_vs2, 200)
        self.assertEqual(vs2["transactionCode"], tx_code)

        # 9. Verify order shows up in GET /api/orders as Paid (paymentStatusId == 30)
        s_hist, hist, _ = api_request(FRONTEND_PROXY, "/api/orders", headers=hdrs)
        self.assertEqual(s_hist, 200)
        matched_ord = next((o for o in hist["orders"] if o["id"] == order_id), None)
        self.assertIsNotNone(matched_ord)
        self.assertEqual(matched_ord["paymentStatusId"], 30)
        self.assertEqual(float(matched_ord["total"]), expected_total)
        self.assertEqual(len(matched_ord["items"]), 2)

    def test_02_bill_to_ship_to_dual_identity_tax_validation_and_immutability(self):
        hdrs = self._create_authenticated_user()

        # 1. Tax validation guards on profile
        s_bad_nat, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/profile",
            "PUT",
            {"firstName": "تست-اتوماتیک", "nationalCode": "12345"},
            headers=hdrs,
        )
        self.assertEqual(s_bad_nat, 400)

        s_bad_comp_nid, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/profile",
            "PUT",
            {"company": "شرکت الف", "companyNationalId": "12345"},
            headers=hdrs,
        )
        self.assertEqual(s_bad_comp_nid, 400)

        # 2. Save Individual identity first, then Legal identity -> BOTH must coexist non-destructively!
        s_p1, d_p1, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/profile",
            "PUT",
            {
                "firstName": "تست-اتوماتیک",
                "lastName": "خریدار",
                "nationalCode": "۰۰۱۲۳۴۵۶۷۸",
                "ibanNumber": "IR120170000000123456789012",
                "birthDate": "۱۵ فروردین ۱۳۷۵",
                "useLegalInfo": False,
            },
            headers=hdrs,
        )
        self.assertEqual(s_p1, 200)
        self.assertTrue(d_p1["user"]["hasIndividualProfile"])
        self.assertFalse(d_p1["user"]["hasLegalProfile"])

        s_p2, d_p2, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/profile",
            "PUT",
            {
                "company": "شرکت مهندسی الف",
                "economicCode": "۴۱۱۱۲۳۴۵۶۷۸۹",
                "companyNationalId": "۱۴۰۰۱۲۳۴۵۶۷",
                "registrationNumber": "۳۵۵۶۵۷",
                "landlinePhone": "02188776655",
                "useLegalInfo": True,
            },
            headers=hdrs,
        )
        self.assertEqual(s_p2, 200)
        self.assertTrue(d_p2["user"]["hasIndividualProfile"])
        self.assertTrue(d_p2["user"]["hasLegalProfile"])
        self.assertEqual(d_p2["user"]["nationalCode"], "0012345678")
        self.assertEqual(d_p2["user"]["birthDate"], "۱۵ فروردین ۱۳۷۵")
        self.assertEqual(d_p2["user"]["company"], "شرکت مهندسی الف")
        self.assertEqual(d_p2["user"]["companyNationalId"], "14001234567")
        self.assertEqual(d_p2["user"]["registrationNumber"], "355657")

        # Updating individual again MUST NOT wipe legal fields!
        s_p3, d_p3, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/profile",
            "PUT",
            {"firstName": "تست-اتوماتیک", "lastName": "خریدار-ویرایش", "useLegalInfo": False},
            headers=hdrs,
        )
        self.assertEqual(s_p3, 200)
        self.assertEqual(d_p3["user"]["company"], "شرکت مهندسی الف")
        self.assertEqual(d_p3["user"]["economicCode"], "411123456789")
        self.assertEqual(d_p3["user"]["companyNationalId"], "14001234567")

        # 3. Create 2 distinct Ship-To recipients, test PUT edit + PATCH default
        s_r1, r1_wrap, _ = api_request(
            FRONTEND_PROXY,
            "/api/addresses",
            "POST",
            {
                "firstName": "تست-اتوماتیک",
                "lastName": "خودم",
                "phoneNumber": "09121110001",
                "province": "تهران",
                "city": "تهران",
                "address1": "بلوار کشاورز پلاک ۱۰",
                "zipPostalCode": "1415512345",
            },
            headers=hdrs,
        )
        self.assertEqual(s_r1, 200)
        addr_self_id = r1_wrap["address"]["id"]

        s_r2, r2_wrap, _ = api_request(
            FRONTEND_PROXY,
            "/api/addresses",
            "POST",
            {
                "firstName": "تست-اتوماتیک",
                "lastName": "همکار",
                "phoneNumber": "09121110002",
                "province": "تهران",
                "city": "تهران",
                "address1": "خیابان ونک پلاک ۲۰",
                "zipPostalCode": "1991912345",
            },
            headers=hdrs,
        )
        self.assertEqual(s_r2, 200)
        addr_colleague_id = r2_wrap["address"]["id"]

        # Set colleague as default Ship-To address
        s_def, d_def, _ = api_request(
            FRONTEND_PROXY, f"/api/addresses/{addr_colleague_id}/default", "PATCH", headers=hdrs
        )
        self.assertEqual(s_def, 200)
        self.assertEqual(d_def["defaultAddressId"], addr_colleague_id)

        s_list, d_list, _ = api_request(FRONTEND_PROXY, "/api/addresses", headers=hdrs)
        self.assertEqual(s_list, 200)
        self.assertEqual(d_list["addresses"][0]["id"], addr_colleague_id)
        self.assertTrue(d_list["addresses"][0]["isDefault"])

        # Edit colleague address via PUT /api/addresses/{id}
        s_edit, d_edit, _ = api_request(
            FRONTEND_PROXY,
            f"/api/addresses/{addr_colleague_id}",
            "PUT",
            {
                "firstName": "تست-اتوماتیک",
                "lastName": "همکار",
                "phoneNumber": "09121110002",
                "province": "تهران",
                "city": "تهران",
                "address1": "خیابان ونک پلاک ۲۲ طبقه ۳",
                "zipPostalCode": "1991912345",
            },
            headers=hdrs,
        )
        self.assertEqual(s_edit, 200)
        self.assertEqual(d_edit["address"]["address1"], "خیابان ونک پلاک ۲۲ طبقه ۳")

        # 4. Order #1: Legal Bill-To (شرکت مهندسی الف) + Ship-To (همکار)
        api_request(
            FRONTEND_PROXY,
            "/api/cart/items",
            "POST",
            {"productId": 8, "quantity": 1},
            headers=hdrs,
        )
        s_o1, d_o1, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/orders",
            "POST",
            {
                "shippingAddressId": addr_colleague_id,
                "billingSameAsShipping": True,
                "shippingMethodId": "post",
                "paymentMethod": "cod",
                "buyerType": "legal",
            },
            headers=hdrs,
        )
        self.assertEqual(s_o1, 200)
        ord1 = d_o1["order"]
        CREATED_ORDER_IDS.append(ord1["id"])

        self.assertTrue(ord1["legalInvoice"])
        self.assertEqual(ord1["buyerType"], "legal")
        self.assertEqual(ord1["billingInfo"]["company"], "شرکت مهندسی الف")
        self.assertEqual(ord1["billingInfo"]["economicCode"], "411123456789")
        self.assertEqual(ord1["billingInfo"]["companyNationalId"], "14001234567")
        self.assertEqual(ord1["billingInfo"]["registrationNumber"], "355657")
        # Ship-To must stay the colleague recipient, NOT overwritten by Bill-To company!
        self.assertIn("همکار", ord1["shippingAddress"]["receiver"])
        self.assertEqual(ord1["shippingAddress"]["address1"], "خیابان ونک پلاک ۲۲ طبقه ۳")
        # Both Bill-To and Ship-To must be dedicated snapshot rows distinct from mutable address book ID
        self.assertNotEqual(ord1["billingAddress"]["id"], ord1["shippingAddress"]["id"])
        self.assertNotEqual(ord1["shippingAddress"]["id"], addr_colleague_id)

        # 5. Order #2: SAME buyer chooses Individual Bill-To + Ship-To (خودم)
        api_request(
            FRONTEND_PROXY,
            "/api/cart/items",
            "POST",
            {"productId": 9, "quantity": 1},
            headers=hdrs,
        )
        s_o2, d_o2, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/orders",
            "POST",
            {
                "shippingAddressId": addr_self_id,
                "billingSameAsShipping": True,
                "shippingMethodId": "post",
                "paymentMethod": "cod",
                "buyerType": "individual",
            },
            headers=hdrs,
        )
        self.assertEqual(s_o2, 200)
        ord2 = d_o2["order"]
        CREATED_ORDER_IDS.append(ord2["id"])

        self.assertFalse(ord2["legalInvoice"])
        self.assertEqual(ord2["buyerType"], "individual")
        self.assertEqual(ord2["billingInfo"]["company"], "")
        self.assertEqual(ord2["billingInfo"]["nationalCode"], "0012345678")

        # 6. IMMUTABILITY PROOF: Buyer edits Legal company/economicCode AND edits+deletes colleague address!
        s_mut, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/profile",
            "PUT",
            {
                "company": "شرکت جدید ب",
                "economicCode": "411999888777",
                "companyNationalId": "14009998887",
                "useLegalInfo": True,
            },
            headers=hdrs,
        )
        self.assertEqual(s_mut, 200)

        api_request(
            FRONTEND_PROXY,
            f"/api/addresses/{addr_colleague_id}",
            "PUT",
            {
                "firstName": "تست-اتوماتیک",
                "lastName": "تغییریافته",
                "phoneNumber": "09129999999",
                "province": "اصفهان",
                "city": "اصفهان",
                "address1": "نشانی جدید",
                "zipPostalCode": "8111111111",
            },
            headers=hdrs,
        )
        api_request(
            FRONTEND_PROXY,
            f"/api/addresses/{addr_colleague_id}",
            "DELETE",
            headers=hdrs,
        )

        # Fetch GET /api/orders -> Order #1 MUST retain frozen "شرکت مهندسی الف" + ORIGINAL colleague Ship-To!
        s_hist, hist, _ = api_request(FRONTEND_PROXY, "/api/orders", headers=hdrs)
        self.assertEqual(s_hist, 200)
        fetched_o1 = next((o for o in hist["orders"] if o["id"] == ord1["id"]), None)
        fetched_o2 = next((o for o in hist["orders"] if o["id"] == ord2["id"]), None)
        self.assertIsNotNone(fetched_o1)
        self.assertIsNotNone(fetched_o2)

        self.assertTrue(fetched_o1["legalInvoice"])
        self.assertEqual(fetched_o1["billingInfo"]["company"], "شرکت مهندسی الف")
        self.assertEqual(fetched_o1["billingInfo"]["economicCode"], "411123456789")
        self.assertEqual(fetched_o1["billingInfo"]["companyNationalId"], "14001234567")
        self.assertIn("همکار", fetched_o1["shippingAddress"]["receiver"])
        self.assertEqual(fetched_o1["shippingAddress"]["address1"], "خیابان ونک پلاک ۲۲ طبقه ۳")

        self.assertFalse(fetched_o2["legalInvoice"])
        self.assertEqual(fetched_o2["billingInfo"]["company"], "")
        self.assertEqual(fetched_o2["billingInfo"]["nationalCode"], "0012345678")

        # 7. Legal order guard on fresh user with NO legal info -> 400
        fresh_hdrs = self._create_authenticated_user()
        s_fa, fa_wrap, _ = api_request(
            FRONTEND_PROXY,
            "/api/addresses",
            "POST",
            {
                "firstName": "تست-اتوماتیک",
                "lastName": "جدید",
                "phoneNumber": "09123334455",
                "province": "تهران",
                "city": "تهران",
                "address1": "میدان انقلاب پلاک ۵",
            },
            headers=fresh_hdrs,
        )
        self.assertEqual(s_fa, 200)
        api_request(
            FRONTEND_PROXY,
            "/api/cart/items",
            "POST",
            {"productId": 8, "quantity": 1},
            headers=fresh_hdrs,
        )
        s_no_legal, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/orders",
            "POST",
            {
                "shippingAddressId": fa_wrap["address"]["id"],
                "shippingMethodId": "post",
                "paymentMethod": "cod",
                "buyerType": "legal",
            },
            headers=fresh_hdrs,
        )
        self.assertEqual(s_no_legal, 400)

    def test_22_compare_products_api_matrix_cap_and_related(self):
        # 1. Compare two real products via primary route & alias
        for ep in ("/api/products/compare?ids=8,9", "/api/compare?ids=8,9"):
            status, data, _ = api_request(FRONTEND_PROXY, ep)
            self.assertEqual(status, 200, f"Compare endpoint {ep} failed: {data}")
            self.assertEqual(data.get("maxSlots"), 4)
            prods = data.get("products", [])
            self.assertEqual(len(prods), 2)
            self.assertEqual([p["id"] for p in prods], [8, 9])

            groups = data.get("specGroups", [])
            self.assertGreaterEqual(len(groups), 1)
            for grp in groups:
                self.assertTrue(grp.get("groupName"))
                for row in grp.get("rows", []):
                    self.assertTrue(row.get("name"))
                    self.assertEqual(len(row.get("values", [])), 2)
                    self.assertIsInstance(row.get("hasDifference"), bool)

            related = data.get("relatedProducts", [])
            self.assertTrue(all(r["id"] not in (8, 9) for r in related))

        # 2. Max-4 cap when more than 4 IDs are requested
        s_cap, d_cap, _ = api_request(
            FRONTEND_PROXY, "/api/products/compare?ids=1,2,3,4,5,6,8,9"
        )
        self.assertEqual(s_cap, 200)
        self.assertLessEqual(len(d_cap.get("products", [])), 4)

        # 3. Empty IDs returns empty list gracefully without 500
        s_empty, d_empty, _ = api_request(FRONTEND_PROXY, "/api/products/compare")
        self.assertEqual(s_empty, 200)
        self.assertEqual(d_empty.get("products"), [])
        self.assertEqual(d_empty.get("maxSlots"), 4)

    def test_23_search_suggestions_idle_persian_english_and_empty(self):
        # 1. Idle state (empty query) returns popularSearches + categories + suggested products
        s_idle, d_idle, _ = api_request(FRONTEND_PROXY, "/api/search/suggestions")
        self.assertEqual(s_idle, 200)
        self.assertGreaterEqual(len(d_idle.get("popularSearches", [])), 3)
        self.assertIsInstance(d_idle.get("categories"), list)
        self.assertIsInstance(d_idle.get("products"), list)

        # 2. Persian query returns matching categories, products (capped by limit), totalProducts & availability fields
        q_fa = urllib.parse.quote("پروژکتور")
        s_fa, d_fa, _ = api_request(
            FRONTEND_PROXY, f"/api/search/suggestions?q={q_fa}&limit=4"
        )
        self.assertEqual(s_fa, 200)
        self.assertGreater(d_fa.get("totalProducts", 0), 0)
        self.assertLessEqual(len(d_fa.get("products", [])), 4)
        self.assertGreater(len(d_fa.get("categories", [])), 0)
        for p in d_fa.get("products", []):
            self.assertIn(
                p.get("availabilityStatus"),
                {"in_stock", "sourcing", "coming_soon", "out_of_stock"},
            )
            self.assertTrue(p.get("availabilityLabel"))

        # 3. Arabic Kaf/Yeh normalization matches Persian catalog
        q_ar = urllib.parse.quote("پروژكتور")
        s_ar, d_ar, _ = api_request(
            FRONTEND_PROXY, f"/api/search/suggestions?q={q_ar}&limit=4"
        )
        self.assertEqual(s_ar, 200)
        self.assertEqual(d_ar.get("totalProducts"), d_fa.get("totalProducts"))

        # 4. English model / SKU match (TW7100)
        s_en, d_en, _ = api_request(
            FRONTEND_PROXY, "/api/search/suggestions?q=TW7100&limit=4"
        )
        self.assertEqual(s_en, 200)
        self.assertTrue(any(p["id"] == 8 for p in d_en.get("products", [])))

        # 5. Unmatched query returns empty products cleanly
        q_none = urllib.parse.quote("کالای-ناموجود-تست-۹۹۹")
        s_none, d_none, _ = api_request(
            FRONTEND_PROXY, f"/api/search/suggestions?q={q_none}"
        )
        self.assertEqual(s_none, 200)
        self.assertEqual(d_none.get("products"), [])
        self.assertEqual(d_none.get("totalProducts"), 0)

    def test_24_offers_campaign_metadata_and_product_availability_fields(self):
        # 1. Both offers campaign routes return valid title, subtitle, ISO expiresAtUtc & counts
        for ep in ("/api/offers/campaign", "/api/products/offers/campaign"):
            status, data, _ = api_request(FRONTEND_PROXY, ep)
            self.assertEqual(status, 200, f"Offers campaign {ep} failed: {data}")
            self.assertTrue(data.get("title"))
            self.assertTrue(data.get("expiresAtUtc"))
            self.assertGreaterEqual(int(data.get("totalProducts", -1)), 0)
            self.assertGreaterEqual(int(data.get("maxOffPercent", -1)), 0)

        # 2. /api/offers preserves backward-compatible JSON array contract
        s_off, d_off, _ = api_request(FRONTEND_PROXY, "/api/offers")
        self.assertEqual(s_off, 200)
        self.assertIsInstance(d_off, list)
        if d_off:
            self.assertIn("endDateUtc", d_off[0])
            self.assertTrue(d_off[0]["endDateUtc"])

        # 3. /api/products emits availabilityStatus & availabilityLabel on every product
        s_prod, d_prod, _ = api_request(FRONTEND_PROXY, "/api/products?pageSize=20")
        self.assertEqual(s_prod, 200)
        prods = d_prod.get("products", [])
        self.assertGreater(len(prods), 0)
        valid_statuses = {"in_stock", "sourcing", "coming_soon", "out_of_stock"}
        valid_labels = {"موجود", "درحال تامین", "به‌زودی", "ناموجود"}
        for p in prods:
            self.assertIn(p.get("availabilityStatus"), valid_statuses)
            self.assertIn(p.get("availabilityLabel"), valid_labels)

    def test_25_wallet_charge_balance_checkout_deduction_and_insufficient_guard(self):
        # 1. Unauthenticated access must return 401
        s_unauth, _, _ = api_request(FRONTEND_PROXY, "/api/wallet")
        self.assertEqual(s_unauth, 401)
        s_unauth_gc, _, _ = api_request(FRONTEND_PROXY, "/api/wallet/giftcards")
        self.assertEqual(s_unauth_gc, 401)

        # 2. Fresh authenticated customer starts with 0 wallet balance everywhere
        hdrs = self._create_authenticated_user()
        s_me0, d_me0, _ = api_request(FRONTEND_PROXY, "/api/auth/me", headers=hdrs)
        self.assertEqual(s_me0, 200)
        self.assertEqual(float(d_me0["user"].get("walletBalance", -1)), 0.0)

        s_w0, d_w0, _ = api_request(FRONTEND_PROXY, "/api/wallet", headers=hdrs)
        self.assertEqual(s_w0, 200)
        self.assertEqual(float(d_w0.get("balance", -1)), 0.0)

        # 3. Minimum charge guard (< 10,000 -> 400)
        s_low, _, _ = api_request(
            FRONTEND_PROXY, "/api/wallet/charge", "POST", {"amount": 5000}, headers=hdrs
        )
        self.assertEqual(s_low, 400)

        # 4. Charge wallet 5,000,000 Toman -> reflects in /api/wallet, /api/auth/me, /api/checkout/payment-methods
        s_ch1, d_ch1, _ = api_request(
            FRONTEND_PROXY,
            "/api/wallet/charge",
            "POST",
            {"amount": 5000000, "description": "تست شارژ اول"},
            headers=hdrs,
        )
        self.assertEqual(s_ch1, 200, f"Wallet charge failed: {d_ch1}")
        self.assertEqual(float(d_ch1["balance"]), 5000000.0)

        s_me1, d_me1, _ = api_request(FRONTEND_PROXY, "/api/auth/me", headers=hdrs)
        self.assertEqual(s_me1, 200)
        self.assertEqual(float(d_me1["user"]["walletBalance"]), 5000000.0)

        s_pm1, d_pm1, _ = api_request(
            FRONTEND_PROXY, "/api/checkout/payment-methods", headers=hdrs
        )
        self.assertEqual(s_pm1, 200)
        self.assertEqual(float(d_pm1.get("walletBalance", -1)), 5000000.0)

        # 5. Insufficient wallet balance checkout guard (product 8 costs 112M > 5M -> 400)
        s_addr, d_addr, _ = api_request(
            FRONTEND_PROXY,
            "/api/addresses",
            "POST",
            {
                "firstName": "تست-کیف‌پول",
                "lastName": "دای‌تک",
                "phoneNumber": "09124445566",
                "province": "تهران",
                "city": "تهران",
                "address1": "خیابان مطهری پلاک ۱۰",
                "zipPostalCode": "1588612345",
            },
            headers=hdrs,
        )
        self.assertEqual(s_addr, 200)
        addr_id = d_addr["address"]["id"]

        api_request(
            FRONTEND_PROXY,
            "/api/cart/items",
            "POST",
            {"productId": 8, "quantity": 1},
            headers=hdrs,
        )
        s_insuff, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/orders",
            "POST",
            {
                "shippingAddressId": addr_id,
                "billingSameAsShipping": True,
                "shippingMethodId": "pickup",
                "paymentMethod": "wallet",
                "buyerType": "individual",
            },
            headers=hdrs,
        )
        self.assertEqual(s_insuff, 400)

        # 6. Top up wallet with 150,000,000 Toman -> place wallet order -> exact deduction persisted!
        s_ch2, d_ch2, _ = api_request(
            FRONTEND_PROXY,
            "/api/wallet/charge",
            "POST",
            {"amount": 150000000, "description": "تست شارژ خرید"},
            headers=hdrs,
        )
        self.assertEqual(s_ch2, 200)
        self.assertEqual(float(d_ch2["balance"]), 155000000.0)

        s_ord, d_ord, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/orders",
            "POST",
            {
                "shippingAddressId": addr_id,
                "billingSameAsShipping": True,
                "shippingMethodId": "pickup",
                "paymentMethod": "wallet",
                "buyerType": "individual",
            },
            headers=hdrs,
        )
        self.assertEqual(s_ord, 200, f"Wallet checkout failed: {d_ord}")
        order_obj = d_ord["order"]
        CREATED_ORDER_IDS.append(order_obj["id"])
        order_total = float(order_obj["total"])

        s_w_after, d_w_after, _ = api_request(FRONTEND_PROXY, "/api/wallet", headers=hdrs)
        self.assertEqual(s_w_after, 200)
        expected_remaining = 155000000.0 - order_total
        self.assertAlmostEqual(float(d_w_after["balance"]), expected_remaining, places=1)
        txs = d_w_after.get("transactions", [])
        self.assertTrue(any(t.get("type") == "debit" and t.get("orderId") == order_obj["id"] for t in txs))

    def test_26_customer_club_and_giftcards_api_validation(self):
        # 1. Customer Club API works for guest and authenticated user
        s_club, d_club, _ = api_request(FRONTEND_PROXY, "/api/profile/club")
        self.assertEqual(s_club, 200)
        self.assertGreaterEqual(len(d_club.get("tiers", [])), 3)
        self.assertTrue(d_club.get("currentTier", {}).get("name"))
        self.assertIsInstance(d_club.get("progressPercent"), int)

        # 2. Authenticated Gift Cards list & invalid code rejection
        hdrs = self._create_authenticated_user()
        s_gc, d_gc, _ = api_request(FRONTEND_PROXY, "/api/wallet/giftcards", headers=hdrs)
        self.assertEqual(s_gc, 200)
        self.assertIsInstance(d_gc.get("cards"), list)

        s_bad_gc, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/wallet/giftcards/redeem",
            "POST",
            {"code": "NON-EXISTENT-GIFT-9999"},
            headers=hdrs,
        )
        self.assertEqual(s_bad_gc, 400)

    def test_27_admin_product_feedback_and_search_offers_config_live_sync(self):
        # 1. Unauthenticated Admin endpoints must return 401
        s_u1, _, _ = api_request(FRONTEND_PROXY, "/api/admin/product-feedback")
        self.assertEqual(s_u1, 401)
        s_u2, _, _ = api_request(FRONTEND_PROXY, "/api/admin/search-offers-config")
        self.assertEqual(s_u2, 401)

        # 2. Admin JWT login
        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        s_alog, d_alog, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": admin_email, "password": admin_password},
        )
        self.assertEqual(s_alog, 200)
        admin_hdrs = {"Authorization": f"Bearer {d_alog['token']}"}

        # 3. Product dissatisfaction feedback -> appears in Admin API -> clean delete
        marker_reason = "تست-خودکار-گزارش-نارضایتی-ادمین"
        s_dis, d_dis, _ = api_request(
            FRONTEND_PROXY,
            "/api/products/8/dissatisfaction",
            "POST",
            {"reason": marker_reason, "author": "کاربر تست"},
            headers=admin_hdrs,
        )
        self.assertEqual(s_dis, 200, f"Submit dissatisfaction failed: {d_dis}")

        s_fb, d_fb, _ = api_request(
            FRONTEND_PROXY, "/api/admin/product-feedback", headers=admin_hdrs
        )
        self.assertEqual(s_fb, 200)
        matched = [x for x in d_fb.get("items", []) if x.get("reason") == marker_reason]
        self.assertTrue(len(matched) >= 1)
        for item in matched:
            s_del, _, _ = api_request(
                FRONTEND_PROXY,
                f"/api/admin/product-feedback/{item['id']}",
                "DELETE",
                headers=admin_hdrs,
            )
            self.assertEqual(s_del, 200)

        # 4. Search & Offers Config live sync between Admin Setting and Storefront APIs
        s_orig, orig_cfg, _ = api_request(
            FRONTEND_PROXY, "/api/admin/search-offers-config", headers=admin_hdrs
        )
        self.assertEqual(s_orig, 200)
        try:
            custom_cfg = {
                "popularSearches": ["کلمه-تست-ادمین", "پروژکتور خانگی"],
                "offersBannerTitle": "جشنواره تست ادمین",
                "offersBannerSubtitle": "زیرعنوان تست ادمین",
                "offersBannerEndDateUtc": None,
            }
            s_put, _, _ = api_request(
                FRONTEND_PROXY,
                "/api/admin/search-offers-config",
                "PUT",
                custom_cfg,
                headers=admin_hdrs,
            )
            self.assertEqual(s_put, 200)

            s_sug, d_sug, _ = api_request(FRONTEND_PROXY, "/api/search/suggestions")
            self.assertEqual(s_sug, 200)
            self.assertIn("کلمه-تست-ادمین", d_sug.get("popularSearches", []))

            s_off, d_off, _ = api_request(FRONTEND_PROXY, "/api/offers/campaign")
            self.assertEqual(s_off, 200)
            self.assertEqual(d_off.get("title"), "جشنواره تست ادمین")
            self.assertEqual(d_off.get("subtitle"), "زیرعنوان تست ادمین")
        finally:
            s_rest, _, _ = api_request(
                FRONTEND_PROXY,
                "/api/admin/search-offers-config",
                "PUT",
                orig_cfg,
                headers=admin_hdrs,
            )
            self.assertEqual(s_rest, 200)

    def test_28_admin_daitech_branding_and_favicons(self):
        """Verify Admin Panel & Storefront serve DaiTech branding/favicons with zero nopCommerce leaks."""
        asset_urls = [
            f"{ADMIN_NIMA}/favicon.ico",
            f"{ADMIN_NIMA}/icons/icons_0/favicon.ico",
            f"{ADMIN_NIMA}/icons/icons_0/favicon-32x32.png",
            f"{ADMIN_NIMA}/icons/icons_0/apple-touch-icon.png",
            f"{ADMIN_NIMA}/css/admin/images/logo.png",
            f"{ADMIN_NIMA}/css/admin/images/logo-mini.png",
            f"{FRONTEND_PROXY}/favicon.ico",
            f"{FRONTEND_PROXY}/favicon-32x32.png",
            f"{FRONTEND_PROXY}/apple-touch-icon.png",
        ]
        for url in asset_urls:
            with urllib.request.urlopen(url, timeout=10) as resp:
                self.assertEqual(resp.status, 200, f"Asset failed: {url}")
                data = resp.read()
                self.assertGreater(len(data), 100, f"Asset unexpectedly tiny: {url}")

        # Verify Admin webmanifest & favicon html_code carry DaiTech branding
        with urllib.request.urlopen(f"{ADMIN_NIMA}/icons/icons_0/site.webmanifest", timeout=10) as resp:
            manifest = json.loads(resp.read().decode("utf-8"))
            self.assertIn("دای‌تک", manifest.get("name", ""))
            self.assertEqual(manifest.get("theme_color"), "#F57313")

        with urllib.request.urlopen(f"{ADMIN_NIMA}/icons/icons_0/html_code.html", timeout=10) as resp:
            head_html = resp.read().decode("utf-8")
            self.assertIn("?v=daitech", head_html)
            self.assertIn("#F57313", head_html)

        # Verify Admin login/root HTML has zero nopCommerce / ناپ‌کامرس strings
        with urllib.request.urlopen(f"{ADMIN_NIMA}/login", timeout=10) as resp:
            login_html = resp.read().decode("utf-8", errors="ignore")
            self.assertNotIn("nopcommerce", login_html.lower())
            self.assertNotIn("ناپ‌کامرس", login_html)
            self.assertIn("daitech_logo.png", login_html)

    def test_29_admin_multi_gateway_ipg_and_bnpl_crud_with_custom_logos(self):
        """Verify Admin can define multiple Online IPGs & BNPL Installment gateways + upload custom logos."""
        import base64

        # 1. Unauthenticated access must return 401
        s_unauth, _, _ = api_request(FRONTEND_PROXY, "/api/admin/payment-methods")
        self.assertEqual(s_unauth, 401)

        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        s_alog, d_alog, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": admin_email, "password": admin_password},
        )
        self.assertEqual(s_alog, 200)
        admin_hdrs = {"Authorization": f"Bearer {d_alog['token']}"}

        # 2. Default catalog must include multiple Online IPGs + SnappPay, DigiPay, TorobPay
        s_list, d_list, _ = api_request(
            FRONTEND_PROXY, "/api/admin/payment-methods", headers=admin_hdrs
        )
        self.assertEqual(s_list, 200)
        methods = d_list.get("paymentMethods", [])
        ids = {m["id"] for m in methods}
        for required_id in ("sandbox", "behpardakht", "saman", "wallet", "snapppay", "digipay", "torobpay"):
            self.assertIn(required_id, ids, f"Missing built-in payment method {required_id}")

        created_ids = []
        uploaded_pic_ids = []
        png_bytes = base64.b64decode(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg=="
        )

        def upload_logo(gw_id, fname):
            boundary = f"----DaitechPayLogo{gw_id}"
            body = (
                f"--{boundary}\r\n"
                f'Content-Disposition: form-data; name="file"; filename="{fname}"\r\n'
                f"Content-Type: image/png\r\n\r\n"
            ).encode("utf-8") + png_bytes + f"\r\n--{boundary}--\r\n".encode("utf-8")
            req = urllib.request.Request(
                f"{BACKEND_NIMA}/api/admin/payment-methods/{gw_id}/logo",
                data=body,
                method="POST",
                headers={
                    "Authorization": f"Bearer {d_alog['token']}",
                    "Content-Type": f"multipart/form-data; boundary={boundary}",
                },
            )
            with urllib.request.urlopen(req, timeout=15) as r:
                self.assertEqual(r.status, 200)
                return json.loads(r.read().decode("utf-8"))

        try:
            # 3. Create custom Online IPG gateway #2 (Pasargad)
            s_c1, d_c1, _ = api_request(
                FRONTEND_PROXY,
                "/api/admin/payment-methods",
                "POST",
                {
                    "id": "test-pasargad-ipg",
                    "title": "درگاه تستی پاسارگاد",
                    "description": "پرداخت آنلاین آزمایشی پاسارگاد",
                    "category": "online_gateway",
                    "providerType": "pasargad",
                    "isActive": True,
                    "isSandbox": True,
                    "merchantId": "PEP-998877",
                    "terminalId": "TRM-1234",
                    "displayOrder": 50,
                },
                headers=admin_hdrs,
            )
            self.assertEqual(s_c1, 200, f"Create IPG failed: {d_c1}")
            ipg_id = d_c1["paymentMethod"]["id"]
            created_ids.append(ipg_id)

            # Upload custom logo for custom IPG
            up1 = upload_logo(ipg_id, "pasargad.png")
            pic1 = up1["pictureId"]
            uploaded_pic_ids.append(pic1)
            self.assertEqual(up1["logoUrl"], f"/api/pictures/{pic1}")

            # 4. Create custom BNPL Installment gateway (6 installments)
            s_c2, d_c2, _ = api_request(
                FRONTEND_PROXY,
                "/api/admin/payment-methods",
                "POST",
                {
                    "id": "test-custom-bnpl",
                    "title": "درگاه اقساطی تستی تارا",
                    "description": "پرداخت در ۶ قسط ماهانه",
                    "category": "installment",
                    "providerType": "tara",
                    "isActive": True,
                    "isSandbox": True,
                    "clientId": "tara-client-01",
                    "clientSecret": "tara-secret-01",
                    "installmentCount": 6,
                    "installmentSubtitle": "پرداخت در ۶ قسط ماهانه بدون کارمزد",
                    "bnplPurchaseType": "bnpl",
                    "minOrderAmount": 500000,
                    "maxOrderAmount": 900000000,
                    "displayOrder": 51,
                },
                headers=admin_hdrs,
            )
            self.assertEqual(s_c2, 200, f"Create BNPL failed: {d_c2}")
            bnpl_id = d_c2["paymentMethod"]["id"]
            created_ids.append(bnpl_id)

            # Upload custom logo for custom BNPL gateway
            up2 = upload_logo(bnpl_id, "tara.png")
            pic2 = up2["pictureId"]
            uploaded_pic_ids.append(pic2)
            self.assertEqual(up2["logoUrl"], f"/api/pictures/{pic2}")

            # 5. Verify both uploaded logos serve as valid PNG bytes via /api/pictures/{id}
            for pid in (pic1, pic2):
                with urllib.request.urlopen(f"{FRONTEND_PROXY}/api/pictures/{pid}", timeout=10) as pr:
                    self.assertEqual(pr.status, 200)
                    self.assertEqual(pr.read(), png_bytes)

            # 6. Verify Storefront GET /api/checkout/payment-methods live-reflects both gateways & logos
            s_pub, d_pub, _ = api_request(FRONTEND_PROXY, "/api/checkout/payment-methods")
            self.assertEqual(s_pub, 200)
            pub_map = {m["id"]: m for m in d_pub.get("paymentMethods", [])}
            self.assertIn(ipg_id, pub_map)
            self.assertEqual(pub_map[ipg_id]["logoUrl"], f"/api/pictures/{pic1}")
            self.assertEqual(pub_map[ipg_id]["category"], "online_gateway")
            self.assertIn(bnpl_id, pub_map)
            self.assertEqual(pub_map[bnpl_id]["logoUrl"], f"/api/pictures/{pic2}")
            self.assertEqual(pub_map[bnpl_id]["category"], "installment")
            self.assertEqual(pub_map[bnpl_id]["installmentCount"], 6)
        finally:
            for cid in created_ids:
                api_request(
                    FRONTEND_PROXY,
                    f"/api/admin/payment-methods/{cid}",
                    "DELETE",
                    headers=admin_hdrs,
                )
            if AUTO_CLEANUP_DB and uploaded_pic_ids:
                ids_sql = ",".join(str(int(x)) for x in uploaded_pic_ids)
                subprocess.run(
                    [
                        "docker", "exec", DB_CONTAINER, "psql", "-U", "postgres", "-d", "SiteGeek",
                        "-c", f'DELETE FROM "PictureBinary" WHERE "PictureId" IN ({ids_sql}); DELETE FROM "Picture" WHERE "Id" IN ({ids_sql});',
                    ],
                    stdout=subprocess.DEVNULL,
                    stderr=subprocess.DEVNULL,
                    check=False,
                )

    def test_30_bnpl_eligibility_snapppay_digipay_torobpay_and_bounds(self):
        """Verify BNPL eligibility API for SnappPay, DigiPay, TorobPay + min/max amount enforcement."""
        # 1. Valid order amount (40,000,000 Toman) -> all 3 BNPL providers eligible with 4 installments
        s_ok, d_ok, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/bnpl/eligibility",
            "POST",
            {"amount": 40000000},
        )
        self.assertEqual(s_ok, 200, f"BNPL eligibility failed: {d_ok}")
        by_id = {g["id"]: g for g in d_ok.get("gateways", [])}
        for provider in ("snapppay", "digipay", "torobpay"):
            self.assertIn(provider, by_id, f"Missing BNPL provider {provider} in eligibility")
            g = by_id[provider]
            self.assertTrue(g["eligible"], f"Expected {provider} eligible for 40M Toman")
            self.assertEqual(g["installmentCount"], 4)
            self.assertEqual(float(g["monthlyAmount"]), 10000000.0)
            self.assertEqual(float(g["amountRials"]), 400000000.0)
            self.assertTrue(g.get("logoUrl"))

        # 2. Below minimum (1,000 Toman < 100,000 min) -> ineligible with Persian reason
        s_low, d_low, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/bnpl/eligibility",
            "POST",
            {"amount": 1000},
        )
        self.assertEqual(s_low, 200)
        for g in d_low.get("gateways", []):
            if g["id"] in ("snapppay", "digipay", "torobpay"):
                self.assertFalse(g["eligible"])
                self.assertIn("حداقل", g.get("reason", ""))

        # 3. Above maximum (5,000,000,000 Toman > 1,000,000,000 max) -> ineligible with Persian reason
        s_hi, d_hi, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/bnpl/eligibility",
            "POST",
            {"amount": 5000000000},
        )
        self.assertEqual(s_hi, 200)
        for g in d_hi.get("gateways", []):
            if g["id"] in ("snapppay", "digipay", "torobpay"):
                self.assertFalse(g["eligible"])
                self.assertIn("حداکثر", g.get("reason", ""))

    def test_31_online_ipg_sandbox_checkout_and_order_payment_details(self):
        """End-to-end Online IPG Sandbox checkout -> verify/settle -> verify exact payment type in /api/orders."""
        hdrs = self._create_authenticated_user()
        s_addr, d_addr, _ = api_request(
            FRONTEND_PROXY,
            "/api/addresses",
            "POST",
            {
                "firstName": "تست-درگاه-آنلاین",
                "lastName": "دای‌تک",
                "phoneNumber": "09125551122",
                "province": "تهران",
                "city": "تهران",
                "address1": "خیابان ولیعصر پلاک ۲۲",
                "zipPostalCode": "1511912345",
            },
            headers=hdrs,
        )
        self.assertEqual(s_addr, 200)
        addr_id = d_addr["address"]["id"]

        s_add, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/cart/items",
            "POST",
            {"productId": 8, "quantity": 1},
            headers=hdrs,
        )
        self.assertEqual(s_add, 200)

        s_ord, d_ord, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/orders",
            "POST",
            {
                "shippingAddressId": addr_id,
                "billingSameAsShipping": True,
                "shippingMethodId": "pickup",
                "paymentMethod": "online",
                "paymentGateway": "sandbox",
                "buyerType": "individual",
            },
            headers=hdrs,
        )
        self.assertEqual(s_ord, 200, f"Online IPG order failed: {d_ord}")
        self.assertTrue(d_ord.get("requiresPaymentRedirect"))
        token = d_ord.get("paymentToken")
        self.assertTrue(token and token.startswith("SBX-"))
        order = d_ord["order"]
        CREATED_ORDER_IDS.append(order["id"])
        self.assertEqual(order["paymentCategory"], "online_gateway")
        self.assertEqual(order["paymentStatusId"], 10)

        # Sandbox session check
        s_sess, d_sess, _ = api_request(
            FRONTEND_PROXY,
            f"/api/checkout/sandbox/{order['id']}?token={token}",
            headers=hdrs,
        )
        self.assertEqual(s_sess, 200)
        self.assertEqual(d_sess["paymentCategory"], "online_gateway")
        self.assertFalse(d_sess["isPaid"])

        # Sandbox approve / settle
        s_ver, d_ver, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/sandbox/verify",
            "POST",
            {"orderId": order["id"], "token": token, "status": "success", "cardNumber": "6037-9918-0000-1234"},
            headers=hdrs,
        )
        self.assertEqual(s_ver, 200)
        self.assertTrue(d_ver.get("success"))
        self.assertTrue(str(d_ver.get("transactionCode", "")).startswith("IPG-"))
        self.assertEqual(d_ver.get("paymentCategory"), "online_gateway")

        # Verify persisted order in /api/orders clearly identifies Online IPG payment type
        s_my, d_my, _ = api_request(FRONTEND_PROXY, "/api/orders", headers=hdrs)
        self.assertEqual(s_my, 200)
        found = next((o for o in d_my.get("orders", []) if o["id"] == order["id"]), None)
        self.assertIsNotNone(found)
        self.assertEqual(found["paymentStatusId"], 30)
        self.assertEqual(found["orderStatusId"], 20)
        self.assertEqual(found["paymentCategory"], "online_gateway")
        self.assertIn("پرداخت آنلاین", found["paymentCategoryLabel"])
        self.assertEqual(found["transactionCode"], d_ver["transactionCode"])

    def test_32_bnpl_installment_e2e_snapppay_digipay_torobpay(self):
        """End-to-end BNPL Installment checkout + Sandbox Verify/Settle + User Order persistence for SnappPay, DigiPay & TorobPay."""
        hdrs = self._create_authenticated_user()
        s_addr, d_addr, _ = api_request(
            FRONTEND_PROXY,
            "/api/addresses",
            "POST",
            {
                "firstName": "تست-اقساطی",
                "lastName": "دای‌تک",
                "phoneNumber": "09126663344",
                "province": "تهران",
                "city": "تهران",
                "address1": "بلوار میرداماد پلاک ۴۰",
                "zipPostalCode": "1548912345",
            },
            headers=hdrs,
        )
        self.assertEqual(s_addr, 200)
        addr_id = d_addr["address"]["id"]

        for provider_id in ("snapppay", "digipay", "torobpay"):
            s_add, _, _ = api_request(
                FRONTEND_PROXY,
                "/api/cart/items",
                "POST",
                {"productId": 8, "quantity": 1},
                headers=hdrs,
            )
            self.assertEqual(s_add, 200)

            s_ord, d_ord, _ = api_request(
                FRONTEND_PROXY,
                "/api/checkout/orders",
                "POST",
                {
                    "shippingAddressId": addr_id,
                    "billingSameAsShipping": True,
                    "shippingMethodId": "pickup",
                    "paymentMethod": "installment",
                    "paymentGateway": provider_id,
                    "buyerType": "individual",
                },
                headers=hdrs,
            )
            self.assertEqual(s_ord, 200, f"BNPL order failed for {provider_id}: {d_ord}")
            self.assertTrue(d_ord.get("requiresPaymentRedirect"), f"Expected redirect for {provider_id}")
            token = d_ord.get("paymentToken")
            self.assertTrue(token and token.startswith("BNPL-"), f"Expected BNPL token for {provider_id}, got {token}")
            order = d_ord["order"]
            CREATED_ORDER_IDS.append(order["id"])

            self.assertEqual(order["paymentCategory"], "installment")
            self.assertEqual(order["paymentProviderType"], provider_id)
            self.assertEqual(order["installmentCount"], 4)
            self.assertGreater(float(order["installmentAmount"]), 0)
            self.assertTrue(order.get("paymentLogoUrl"))

            # Verify BNPL Sandbox Session
            s_sess, d_sess, _ = api_request(
                FRONTEND_PROXY,
                f"/api/checkout/sandbox/{order['id']}?token={token}",
                headers=hdrs,
            )
            self.assertEqual(s_sess, 200)
            self.assertEqual(d_sess["paymentCategory"], "installment")
            self.assertEqual(d_sess["providerType"], provider_id)
            self.assertEqual(d_sess["installmentCount"], 4)
            self.assertTrue(d_sess.get("logoUrl"))

            # Verify & Settle BNPL transaction
            s_ver, d_ver, _ = api_request(
                FRONTEND_PROXY,
                "/api/checkout/sandbox/verify",
                "POST",
                {"orderId": order["id"], "token": token, "status": "success"},
                headers=hdrs,
            )
            self.assertEqual(s_ver, 200)
            self.assertTrue(d_ver.get("success"))
            self.assertTrue(str(d_ver.get("transactionCode", "")).startswith("BNPL-"))
            self.assertEqual(d_ver.get("paymentCategory"), "installment")
            self.assertEqual(d_ver.get("paymentProviderType"), provider_id)
            self.assertEqual(d_ver.get("installmentCount"), 4)

            # Confirm exact BNPL details persisted in User Order History (/api/orders)
            s_my, d_my, _ = api_request(FRONTEND_PROXY, "/api/orders", headers=hdrs)
            self.assertEqual(s_my, 200)
            found = next((o for o in d_my.get("orders", []) if o["id"] == order["id"]), None)
            self.assertIsNotNone(found)
            self.assertEqual(found["paymentStatusId"], 30)
            self.assertEqual(found["orderStatusId"], 20)
            self.assertEqual(found["paymentCategory"], "installment")
            self.assertIn("اقساطی", found["paymentCategoryLabel"])
            self.assertEqual(found["paymentProviderType"], provider_id)
            self.assertEqual(found["installmentCount"], 4)
            self.assertGreater(float(found["installmentAmount"]), 0)
            self.assertTrue(found.get("paymentLogoUrl"))
            self.assertEqual(found["transactionCode"], d_ver["transactionCode"])

    def _admin_panel_opener(self):
        """Returns a urllib opener authenticated into Admin Panel (/Admin) via cookie login."""
        import http.cookiejar

        cj = http.cookiejar.CookieJar()
        opener = urllib.request.build_opener(urllib.request.HTTPCookieProcessor(cj))
        opener.addheaders = [
            (
                "User-Agent",
                "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 Chrome/120.0.0.0 Safari/537.36",
            )
        ]
        with opener.open(f"{ADMIN_NIMA}/login?returnUrl=%2FAdmin", timeout=15) as r:
            html = r.read().decode("utf-8", errors="ignore")
        m = re.search(
            r'name="__RequestVerificationToken"[^>]*value="([^"]+)"', html
        )
        token = m.group(1) if m else ""
        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        form = urllib.parse.urlencode(
            {
                "Email": admin_email,
                "Password": admin_password,
                "__RequestVerificationToken": token,
            }
        ).encode("utf-8")
        req = urllib.request.Request(
            f"{ADMIN_NIMA}/login?returnUrl=%2FAdmin",
            data=form,
            method="POST",
            headers={"Content-Type": "application/x-www-form-urlencoded"},
        )
        with opener.open(req, timeout=15) as _:
            pass
        return opener

    def test_33_admin_persian_rtl_layout_and_dynamic_invoice_seller_settings(self):
        """Verify Admin Panel is 100% Persian RTL and Seller Info is dynamically editable via Admin & API."""
        import html as html_lib

        opener = self._admin_panel_opener()

        # 1. Admin Dashboard must be Persian RTL with all DaiTech sidebar menus & zero sitegeek.com help links
        with opener.open(f"{ADMIN_NIMA}/Admin", timeout=20) as r:
            self.assertEqual(r.status, 200)
            admin_html = html_lib.unescape(r.read().decode("utf-8", errors="ignore"))

        self.assertIn('lang="fa"', admin_html)
        self.assertIn('dir="rtl"', admin_html)
        self.assertIn("styles.rtl.css", admin_html)
        self.assertIn("daitech-rtl.css", admin_html)
        self.assertNotIn("sitegeek.com", admin_html.lower())
        self.assertNotIn("nopcommerce", admin_html.lower())
        for persian_menu in (
            "سفارشات",
            "تنظیمات فروشنده و فاکتور رسمی",
            "پیام‌های تماس با ما",
            "درخواست محصولات ناموجود",
            "درگاه‌های پرداخت",
            "خروج",
        ):
            self.assertIn(persian_menu, admin_html, f"Missing Persian menu/label: {persian_menu}")

        # 2. Admin Invoice Seller Settings page renders in Persian RTL
        with opener.open(f"{ADMIN_NIMA}/Admin/InvoiceSettings", timeout=15) as r:
            self.assertEqual(r.status, 200)
            inv_cfg_html = html_lib.unescape(r.read().decode("utf-8", errors="ignore"))
        self.assertIn('dir="rtl"', inv_cfg_html)
        self.assertIn("مشخصات فروشنده", inv_cfg_html)
        self.assertIn("شناسه ملی", inv_cfg_html)

        # 3. Admin JWT dynamic Seller Settings API: unauth -> 401, Admin GET/PUT + public GET + restore
        s_unauth, _, _ = api_request(FRONTEND_PROXY, "/api/admin/invoice-seller")
        self.assertEqual(s_unauth, 401)

        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        s_alog, d_alog, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": admin_email, "password": admin_password},
        )
        self.assertEqual(s_alog, 200)
        admin_hdrs = {"Authorization": f"Bearer {d_alog['token']}"}

        s_orig, d_orig, _ = api_request(
            FRONTEND_PROXY, "/api/admin/invoice-seller", headers=admin_hdrs
        )
        self.assertEqual(s_orig, 200)
        orig_seller = d_orig["seller"]

        try:
            updated_payload = {
                "sellerName": "شرکت بازرگانی دای‌تک تست (سهامی خاص)",
                "nationalId": "14009998877",
                "economicCode": "411999888777",
                "registrationNumber": "654321",
                "province": "تهران",
                "city": "تهران",
                "postalCode": "1511943999",
                "address": "تهران، خیابان ولیعصر، برج دای‌تک، طبقه ۵",
                "phone": "021-91314014",
                "invoiceTitle": "صورتحساب فروش کالا",
                "watermarkText": "دای‌تک",
                "signatureTitle": "شرکت بازرگانی دای‌تک تست",
            }
            s_put, d_put, _ = api_request(
                FRONTEND_PROXY,
                "/api/admin/invoice-seller",
                "PUT",
                updated_payload,
                headers=admin_hdrs,
            )
            self.assertEqual(s_put, 200, f"Seller PUT failed: {d_put}")
            self.assertEqual(
                d_put["seller"]["sellerName"], "شرکت بازرگانی دای‌تک تست (سهامی خاص)"
            )

            # Public endpoint immediately reflects dynamic seller change
            s_pub, d_pub, _ = api_request(FRONTEND_PROXY, "/api/invoice/seller")
            self.assertEqual(s_pub, 200)
            self.assertEqual(
                d_pub["seller"]["sellerName"], "شرکت بازرگانی دای‌تک تست (سهامی خاص)"
            )
            self.assertEqual(d_pub["seller"]["economicCode"], "411999888777")
        finally:
            s_rest, _, _ = api_request(
                FRONTEND_PROXY,
                "/api/admin/invoice-seller",
                "PUT",
                orig_seller,
                headers=admin_hdrs,
            )
            self.assertEqual(s_rest, 200)

    def test_34_customer_and_admin_official_invoice_json_and_pdf_download(self):
        """End-to-end Official DaiTech Invoice verification for Individual + Legal/BNPL orders, PDF generation, access control & Admin download."""
        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        s_alog, d_alog, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": admin_email, "password": admin_password},
        )
        self.assertEqual(s_alog, 200)
        admin_hdrs = {"Authorization": f"Bearer {d_alog['token']}"}

        # Snapshot original seller settings so we can test live dynamic seller reflection on invoice
        s_orig, d_orig, _ = api_request(
            FRONTEND_PROXY, "/api/admin/invoice-seller", headers=admin_hdrs
        )
        self.assertEqual(s_orig, 200)
        orig_seller = d_orig["seller"]

        # Create Customer A (Legal buyer + SnappPay BNPL Installment) & Customer B (Individual + Online IPG)
        hdrs_a = self._create_authenticated_user()
        hdrs_b = self._create_authenticated_user()

        # Update Customer A Legal Profile
        s_pa, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/profile",
            "PUT",
            {
                "firstName": "رضا",
                "lastName": "کریمی",
                "nationalCode": "0071234567",
                "company": "شرکت مهندسی هوشمند دای‌تک پارس",
                "companyNationalId": "14005556677",
                "economicCode": "411555666777",
                "registrationNumber": "492810",
                "province": "تهران",
                "city": "تهران",
                "address1": "تهران، بلوار کشاورز، پلاک ۸۸",
                "zipPostalCode": "1415512345",
                "useLegalInfo": True,
            },
            headers=hdrs_a,
        )
        self.assertEqual(s_pa, 200)

        # Distinct Ship-To address for Customer A
        s_aa, d_aa, _ = api_request(
            FRONTEND_PROXY,
            "/api/addresses",
            "POST",
            {
                "firstName": "سارا",
                "lastName": "موسوی",
                "phoneNumber": "09127778899",
                "province": "تهران",
                "city": "تهران",
                "address1": "تهران، سعادت‌آباد، خیابان سرو پلاک ۱۲",
                "zipPostalCode": "1998812345",
            },
            headers=hdrs_a,
        )
        self.assertEqual(s_aa, 200)
        addr_a = d_aa["address"]["id"]

        # Add product #8 to Customer A cart and place Legal (from Customer Legal Profile) + SnappPay BNPL + Distinct Ship-To
        api_request(FRONTEND_PROXY, "/api/cart/items", "POST", {"productId": 8, "quantity": 1}, headers=hdrs_a)
        s_oa, d_oa, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/orders",
            "POST",
            {
                "shippingAddressId": addr_a,
                "billingSameAsShipping": True,
                "shippingMethodId": "post",
                "paymentMethod": "installment",
                "paymentGateway": "snapppay",
                "buyerType": "legal",
            },
            headers=hdrs_a,
        )
        self.assertEqual(s_oa, 200, f"Order A failed: {d_oa}")
        order_a_id = d_oa["order"]["id"]
        CREATED_ORDER_IDS.append(order_a_id)
        # Settle Order A BNPL sandbox payment
        api_request(
            FRONTEND_PROXY,
            "/api/checkout/sandbox/verify",
            "POST",
            {"orderId": order_a_id, "token": d_oa["paymentToken"], "status": "success"},
            headers=hdrs_a,
        )

        # Customer B: Individual + Online IPG
        s_pb, _, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/profile",
            "PUT",
            {
                "firstName": "هادی",
                "lastName": "محمدپور",
                "nationalCode": "0081112233",
            },
            headers=hdrs_b,
        )
        self.assertEqual(s_pb, 200)
        s_ab, d_ab, _ = api_request(
            FRONTEND_PROXY,
            "/api/addresses",
            "POST",
            {
                "firstName": "هادی",
                "lastName": "محمدپور",
                "phoneNumber": "09142700385",
                "province": "آذربایجان غربی",
                "city": "ارومیه",
                "address1": "خیابان پزشکیان، کوی سوم، پلاک ۶۱",
                "zipPostalCode": "5714898585",
                "nationalCode": "0081112233",
            },
            headers=hdrs_b,
        )
        self.assertEqual(s_ab, 200)
        addr_b = d_ab["address"]["id"]
        api_request(FRONTEND_PROXY, "/api/cart/items", "POST", {"productId": 9, "quantity": 1}, headers=hdrs_b)
        s_ob, d_ob, _ = api_request(
            FRONTEND_PROXY,
            "/api/checkout/orders",
            "POST",
            {
                "shippingAddressId": addr_b,
                "billingSameAsShipping": True,
                "shippingMethodId": "pickup",
                "paymentMethod": "online",
                "paymentGateway": "sandbox",
                "buyerType": "individual",
            },
            headers=hdrs_b,
        )
        self.assertEqual(s_ob, 200, f"Order B failed: {d_ob}")
        order_b_id = d_ob["order"]["id"]
        CREATED_ORDER_IDS.append(order_b_id)
        api_request(
            FRONTEND_PROXY,
            "/api/checkout/sandbox/verify",
            "POST",
            {"orderId": order_b_id, "token": d_ob["paymentToken"], "status": "success"},
            headers=hdrs_b,
        )

        try:
            # Update Seller Name dynamically to verify immediate reflection in BOTH Customer & Admin invoices
            dynamic_seller = dict(orig_seller)
            dynamic_seller["sellerName"] = "فروشگاه رسمی دای‌تک — تست داینامیک"
            s_put, _, _ = api_request(
                FRONTEND_PROXY,
                "/api/admin/invoice-seller",
                "PUT",
                dynamic_seller,
                headers=admin_hdrs,
            )
            self.assertEqual(s_put, 200)

            # 1. Customer A JSON Invoice (Legal + BNPL + Distinct Ship-To + Dynamic Seller)
            s_ia, d_ia, _ = api_request(
                FRONTEND_PROXY, f"/api/orders/{order_a_id}/invoice", headers=hdrs_a
            )
            self.assertEqual(s_ia, 200, f"Invoice A JSON failed: {d_ia}")
            inv_a = d_ia["invoice"]
            self.assertEqual(inv_a["seller"]["sellerName"], "فروشگاه رسمی دای‌تک — تست داینامیک")
            self.assertTrue(inv_a["buyer"]["isLegal"])
            self.assertEqual(inv_a["buyer"]["displayName"], "شرکت مهندسی هوشمند دای‌تک پارس")
            self.assertEqual(inv_a["buyer"]["companyNationalId"], "14005556677")
            self.assertEqual(inv_a["buyer"]["economicCode"], "411555666777")
            self.assertEqual(inv_a["buyer"]["registrationNumber"], "492810")
            self.assertTrue(inv_a["recipient"]["isDifferentFromBuyer"])
            self.assertEqual(inv_a["recipient"]["fullName"], "سارا موسوی")
            self.assertEqual(inv_a["payment"]["category"], "installment")
            self.assertEqual(inv_a["payment"]["installmentCount"], 4)
            self.assertTrue(inv_a["payment"]["isPaid"])
            self.assertTrue(str(inv_a["payment"]["transactionCode"]).startswith("BNPL-"))
            self.assertEqual(len(inv_a["items"]), 1)
            self.assertEqual(float(inv_a["shippingCost"]), 100000.0)
            self.assertIn("تومان", inv_a["grandTotalInWords"])

            # 2. Customer A real PDF download via Next.js proxy
            s_pa_pdf, pdf_a_bytes, hdrs_pa_pdf = api_request(
                FRONTEND_PROXY,
                f"/api/orders/{order_a_id}/invoice/pdf",
                headers=hdrs_a,
                expect_json=False,
            )
            self.assertEqual(s_pa_pdf, 200)
            self.assertTrue(pdf_a_bytes.startswith(b"%PDF-"), "Expected valid PDF header")
            self.assertGreater(len(pdf_a_bytes), 5000, "Expected non-trivial QuestPDF invoice binary")
            ct_lower = {k.lower(): v for k, v in hdrs_pa_pdf.items()}.get("content-type", "")
            self.assertIn("application/pdf", ct_lower)

            # 3. Customer B JSON & PDF Invoice (Individual + Online IPG)
            s_ib, d_ib, _ = api_request(
                FRONTEND_PROXY, f"/api/orders/{order_b_id}/invoice", headers=hdrs_b
            )
            self.assertEqual(s_ib, 200)
            inv_b = d_ib["invoice"]
            self.assertFalse(inv_b["buyer"]["isLegal"])
            self.assertEqual(inv_b["buyer"]["displayName"], "هادی محمدپور")
            self.assertEqual(inv_b["buyer"]["nationalCode"], "0081112233")
            self.assertEqual(inv_b["payment"]["category"], "online_gateway")
            self.assertTrue(inv_b["payment"]["isPaid"])

            s_pb_pdf, pdf_b_bytes, _ = api_request(
                FRONTEND_PROXY,
                f"/api/orders/{order_b_id}/invoice/pdf",
                headers=hdrs_b,
                expect_json=False,
            )
            self.assertEqual(s_pb_pdf, 200)
            self.assertTrue(pdf_b_bytes.startswith(b"%PDF-"))
            self.assertGreater(len(pdf_b_bytes), 5000)

            # 4. Security Isolation: unauth -> 401, Customer B accessing Customer A's invoice -> 403
            s_u, _, _ = api_request(FRONTEND_PROXY, f"/api/orders/{order_a_id}/invoice")
            self.assertEqual(s_u, 401)
            s_forb1, _, _ = api_request(
                FRONTEND_PROXY, f"/api/orders/{order_a_id}/invoice", headers=hdrs_b
            )
            self.assertEqual(s_forb1, 403)
            s_forb2, _, _ = api_request(
                FRONTEND_PROXY,
                f"/api/orders/{order_a_id}/invoice/pdf",
                headers=hdrs_b,
                expect_json=False,
            )
            self.assertEqual(s_forb2, 403)

            # 5. Admin access: Admin JWT API download + Admin Panel HTML/Print view + Admin Panel PDF download
            s_adm_pdf, adm_api_pdf, _ = api_request(
                FRONTEND_PROXY,
                f"/api/orders/{order_a_id}/invoice/pdf",
                headers=admin_hdrs,
                expect_json=False,
            )
            self.assertEqual(s_adm_pdf, 200)
            self.assertTrue(adm_api_pdf.startswith(b"%PDF-"))

            opener = self._admin_panel_opener()
            import html as html_lib
            with opener.open(
                f"{ADMIN_NIMA}/Admin/Order/CustomPdfInvoice?orderId={order_a_id}", timeout=20
            ) as r:
                self.assertEqual(r.status, 200)
                inv_html = html_lib.unescape(r.read().decode("utf-8", errors="ignore"))
            self.assertIn("صورتحساب فروش کالا", inv_html)
            self.assertIn("فروشگاه رسمی دای‌تک — تست داینامیک", inv_html)
            self.assertIn("شرکت مهندسی هوشمند دای‌تک پارس", inv_html)
            self.assertIn("مشخصات فروشنده", inv_html)
            self.assertIn("مشخصات خریدار", inv_html)
            self.assertIn("مشخصات کالا", inv_html)

            with opener.open(
                f"{ADMIN_NIMA}/Admin/Order/PdfInvoice?orderId={order_a_id}", timeout=20
            ) as r:
                self.assertEqual(r.status, 200)
                admin_pdf_bytes = r.read()
            self.assertTrue(admin_pdf_bytes.startswith(b"%PDF-"))
            self.assertGreater(len(admin_pdf_bytes), 5000)
        finally:
            s_rest, _, _ = api_request(
                FRONTEND_PROXY,
                "/api/admin/invoice-seller",
                "PUT",
                orig_seller,
                headers=admin_hdrs,
            )
            self.assertEqual(s_rest, 200)

    def test_35_dynamic_footer_admin_crud_and_storefront_sync(self):
        """Verify Admin Panel /Admin/FooterSettings & /api/admin/footer-config dynamically add/edit footer sections, texts & links in /api/footer."""
        import html as html_lib

        # 1. Admin Panel UI renders in Persian RTL with section/link builder & sidebar entry
        opener = self._admin_panel_opener()
        with opener.open(f"{ADMIN_NIMA}/Admin/FooterSettings", timeout=15) as r:
            self.assertEqual(r.status, 200)
            f_html = html_lib.unescape(r.read().decode("utf-8", errors="ignore"))
        self.assertIn('dir="rtl"', f_html)
        self.assertIn("تنظیمات فوتر سایت", f_html)
        self.assertIn("افزودن بخش جدید به فوتر", f_html)

        # 2. Unauthenticated admin footer API -> 401
        s_unauth, _, _ = api_request(FRONTEND_PROXY, "/api/admin/footer-config")
        self.assertEqual(s_unauth, 401)

        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        s_alog, d_alog, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": admin_email, "password": admin_password},
        )
        self.assertEqual(s_alog, 200)
        admin_hdrs = {"Authorization": f"Bearer {d_alog['token']}"}

        s_orig, d_orig, _ = api_request(
            FRONTEND_PROXY, "/api/admin/footer-config", headers=admin_hdrs
        )
        self.assertEqual(s_orig, 200)
        orig_footer = d_orig["footer"]

        try:
            updated = json.loads(json.dumps(orig_footer))
            updated["aboutDescription"] = "متن معرفی داینامیک تست فوتر دای‌تک"
            updated["sections"].append(
                {
                    "id": "sec-test-dynamic",
                    "title": "خدمات ویژه مشتریان",
                    "description": "پشتیبانی اختصاصی و مشاوره رایگان نصب پروژکتور",
                    "isActive": True,
                    "displayOrder": 3,
                    "links": [
                        {
                            "id": "lnk-test-1",
                            "title": "مقایسه محصولات",
                            "href": "/compare",
                            "openInNewTab": False,
                            "isActive": True,
                            "displayOrder": 1,
                        },
                        {
                            "id": "lnk-test-2",
                            "title": "درخواست کالای ناموجود",
                            "href": "/product-request",
                            "openInNewTab": True,
                            "isActive": True,
                            "displayOrder": 2,
                        },
                    ],
                }
            )
            s_put, d_put, _ = api_request(
                FRONTEND_PROXY,
                "/api/admin/footer-config",
                "PUT",
                updated,
                headers=admin_hdrs,
            )
            self.assertEqual(s_put, 200, f"Footer PUT failed: {d_put}")
            self.assertEqual(len(d_put["footer"]["sections"]), len(orig_footer["sections"]) + 1)

            # Verify live public /api/footer immediately reflects the new dynamic section, text & links
            s_pub, d_pub, _ = api_request(FRONTEND_PROXY, "/api/footer")
            self.assertEqual(s_pub, 200)
            self.assertEqual(d_pub["store"]["aboutDescription"], "متن معرفی داینامیک تست فوتر دای‌تک")
            sec_titles = [s["title"] for s in d_pub.get("sections", [])]
            self.assertIn("خدمات ویژه مشتریان", sec_titles)
            added = next(s for s in d_pub["sections"] if s["title"] == "خدمات ویژه مشتریان")
            self.assertEqual(added["description"], "پشتیبانی اختصاصی و مشاوره رایگان نصب پروژکتور")
            self.assertEqual(len(added["links"]), 2)
            self.assertTrue(added["links"][1]["openInNewTab"])
        finally:
            s_rest, _, _ = api_request(
                FRONTEND_PROXY,
                "/api/admin/footer-config",
                "PUT",
                orig_footer,
                headers=admin_hdrs,
            )
            self.assertEqual(s_rest, 200)

    def test_36_neshan_map_platform_admin_config_proxies_and_address_geo(self):
        """Verify permanent Neshan Maps Platform: Admin /Admin/NeshanSettings, safe public config (no ServiceApiKey leak), reverse/search/geocode proxies, Admin PUT sync, and address lat/lng persistence."""
        import html as html_lib

        # 1. Admin Panel UI renders in Persian RTL with sidebar link & key inputs
        opener = self._admin_panel_opener()
        with opener.open(f"{ADMIN_NIMA}/Admin/NeshanSettings", timeout=15) as r:
            self.assertEqual(r.status, 200)
            n_html = html_lib.unescape(r.read().decode("utf-8", errors="ignore"))
        self.assertIn('dir="rtl"', n_html)
        self.assertIn("تنظیمات سرویس نقشه", n_html)
        self.assertIn("تنظیمات نقشه نشان", n_html)
        self.assertIn("WebMapKey", n_html)
        self.assertIn("ServiceApiKey", n_html)

        # 2. Public config endpoint never exposes serviceApiKey
        s_cfg, d_cfg, _ = api_request(FRONTEND_PROXY, "/api/maps/neshan/config")
        self.assertEqual(s_cfg, 200)
        self.assertEqual(d_cfg.get("provider"), "neshan")
        self.assertNotIn("serviceApiKey", d_cfg, "Public Neshan config must NEVER expose serviceApiKey")
        self.assertIn("defaultCenter", d_cfg)
        self.assertIn("storeLocation", d_cfg)
        self.assertIn("sdk", d_cfg)

        # 3. Server-side proxied Reverse Geocoding, Place Search & Forward Geocoding
        s_rev, d_rev, _ = api_request(
            FRONTEND_PROXY, "/api/maps/neshan/reverse?lat=35.7097&lng=51.4046"
        )
        self.assertEqual(s_rev, 200)
        self.assertTrue(d_rev.get("formattedAddress"))
        self.assertEqual(d_rev.get("city"), "تهران")
        self.assertEqual(d_rev.get("province"), "تهران")

        s_bad_rev, _, _ = api_request(
            FRONTEND_PROXY, "/api/maps/neshan/reverse?lat=999&lng=999"
        )
        self.assertEqual(s_bad_rev, 400)

        s_srch, d_srch, _ = api_request(
            FRONTEND_PROXY,
            "/api/maps/neshan/search?term=%D9%88%D9%84%DB%8C%D8%B9%D8%B5%D8%B1&lat=35.7097&lng=51.4046",
        )
        self.assertEqual(s_srch, 200)
        self.assertGreaterEqual(d_srch.get("count", 0), 1)
        self.assertIn("location", d_srch["items"][0])

        s_geo, d_geo, _ = api_request(
            FRONTEND_PROXY,
            "/api/maps/neshan/geocode?address=%D8%AA%D9%87%D8%B1%D8%A7%D9%86+%D9%85%DB%8C%D8%AF%D8%A7%D9%86+%D8%A2%D8%B2%D8%A7%D8%AF%DB%8C",
        )
        self.assertEqual(s_geo, 200)
        self.assertIn("lat", d_geo.get("location", {}))
        self.assertIn("lng", d_geo.get("location", {}))

        # 4. Admin JWT config endpoint: unauth -> 401; PUT updates mapType/keys & NEVER leaks serviceApiKey publicly
        s_unauth, _, _ = api_request(FRONTEND_PROXY, "/api/admin/neshan-config")
        self.assertEqual(s_unauth, 401)

        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        s_alog, d_alog, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": admin_email, "password": admin_password},
        )
        self.assertEqual(s_alog, 200)
        admin_hdrs = {"Authorization": f"Bearer {d_alog['token']}"}

        s_orig, d_orig, _ = api_request(
            FRONTEND_PROXY, "/api/admin/neshan-config", headers=admin_hdrs
        )
        self.assertEqual(s_orig, 200)
        orig_cfg = d_orig["neshan"]

        try:
            updated = json.loads(json.dumps(orig_cfg))
            updated["mapType"] = "neshan"
            updated["webMapKey"] = "web.daitech-test-key-0001"
            updated["serviceApiKey"] = "service.daitech-secret-key-9999"
            updated["storeLabel"] = "دفتر مرکزی دای‌تک (تست نشان)"

            s_put, d_put, _ = api_request(
                FRONTEND_PROXY,
                "/api/admin/neshan-config",
                "PUT",
                updated,
                headers=admin_hdrs,
            )
            self.assertEqual(s_put, 200, f"Neshan PUT failed: {d_put}")
            self.assertEqual(d_put["neshan"]["mapType"], "neshan")

            # Verify public config updates cleanly & STILL hides serviceApiKey!
            s_pub2, d_pub2, _ = api_request(FRONTEND_PROXY, "/api/maps/neshan/config")
            self.assertEqual(s_pub2, 200)
            self.assertTrue(d_pub2["hasWebKey"])
            self.assertTrue(d_pub2["hasServiceKey"])
            self.assertEqual(d_pub2["webKey"], "web.daitech-test-key-0001")
            self.assertEqual(d_pub2["mapType"], "neshan")
            self.assertEqual(d_pub2["storeLocation"]["label"], "دفتر مرکزی دای‌تک (تست نشان)")
            self.assertNotIn("service.daitech-secret-key-9999", json.dumps(d_pub2))
            self.assertNotIn("serviceApiKey", d_pub2)
        finally:
            s_rest, _, _ = api_request(
                FRONTEND_PROXY,
                "/api/admin/neshan-config",
                "PUT",
                orig_cfg,
                headers=admin_hdrs,
            )
            self.assertEqual(s_rest, 200)

        # 5. Address Latitude / Longitude Persistence & Update via GenericAttribute
        g_hdrs = {"X-Guest-Id": new_guest_id()}
        s_cr, d_cr, _ = api_request(
            FRONTEND_PROXY,
            "/api/addresses",
            "POST",
            {
                "firstName": "آرش",
                "lastName": "نشان‌تست",
                "phoneNumber": "09120001122",
                "province": "تهران",
                "city": "تهران",
                "address1": "بلوار کشاورز، نبش کبکانیان",
                "zipPostalCode": "1415511223",
                "latitude": 35.710123,
                "longitude": 51.404987,
            },
            headers=g_hdrs,
        )
        self.assertEqual(s_cr, 200, f"Create geo address failed: {d_cr}")
        addr_id = d_cr["address"]["id"]
        self.assertAlmostEqual(float(d_cr["address"]["latitude"]), 35.710123, places=5)
        self.assertAlmostEqual(float(d_cr["address"]["longitude"]), 51.404987, places=5)

        s_ls, d_ls, _ = api_request(FRONTEND_PROXY, "/api/addresses", headers=g_hdrs)
        self.assertEqual(s_ls, 200)
        found = next((a for a in d_ls["addresses"] if a["id"] == addr_id), None)
        self.assertIsNotNone(found)
        self.assertAlmostEqual(float(found["latitude"]), 35.710123, places=5)
        self.assertAlmostEqual(float(found["longitude"]), 51.404987, places=5)

        # Update coordinates cleanly
        s_up, d_up, _ = api_request(
            FRONTEND_PROXY,
            f"/api/addresses/{addr_id}",
            "PUT",
            {
                "firstName": "آرش",
                "lastName": "نشان‌تست",
                "phoneNumber": "09120001122",
                "province": "اصفهان",
                "city": "اصفهان",
                "address1": "میدان نقش جهان",
                "zipPostalCode": "8146511223",
                "latitude": 32.657200,
                "longitude": 51.677600,
            },
            headers=g_hdrs,
        )
        self.assertEqual(s_up, 200)
        self.assertAlmostEqual(float(d_up["address"]["latitude"]), 32.6572, places=4)
        self.assertAlmostEqual(float(d_up["address"]["longitude"]), 51.6776, places=4)


class Test36PreLaunchE2ERegressions(unittest.TestCase):
    """Regression suite covering real pre-launch E2E bugs discovered & fixed across Admin + Storefront."""

    def test_01_tehran_only_express_shipping_filter_and_mianeh_neshan_search(self):
        # Non-Tehran destination (East Azerbaijan / Mianeh) must NOT offer Tehran-only Express courier
        mianeh_qs = urllib.parse.urlencode({"province": "آذربایجان شرقی", "city": "میانه"})
        s_m, d_m, _ = api_request(FRONTEND_PROXY, f"/api/checkout/shipping-methods?{mianeh_qs}")
        self.assertEqual(s_m, 200)
        mianeh_ids = [m["id"] for m in d_m.get("methods", [])]
        self.assertIn("post", mianeh_ids)
        self.assertIn("tipax", mianeh_ids)
        self.assertNotIn("express", mianeh_ids, "Tehran Express must not be returned for Mianeh")

        # Tehran destination MUST still include Express courier
        tehran_qs = urllib.parse.urlencode({"province": "تهران", "city": "تهران"})
        s_t, d_t, _ = api_request(FRONTEND_PROXY, f"/api/checkout/shipping-methods?{tehran_qs}")
        self.assertEqual(s_t, 200)
        tehran_ids = [m["id"] for m in d_t.get("methods", [])]
        self.assertIn("express", tehran_ids)

        # Neshan search for میدان امام میانه must resolve Mianeh coordinates cleanly
        neshan_qs = urllib.parse.urlencode({"term": "میدان امام میانه", "lat": 37.421, "lng": 47.715})
        s_ns, d_ns, _ = api_request(FRONTEND_PROXY, f"/api/maps/neshan/search?{neshan_qs}")
        self.assertEqual(s_ns, 200)
        items = d_ns.get("items", [])
        self.assertTrue(
            any("میانه" in (it.get("title", "") + " " + it.get("address", "")) for it in items),
            f"Expected Mianeh result in Neshan search, got: {items}",
        )

    def test_02_eshlagh_product_guaranty_order_and_invoice_integrity(self):
        # Product 10 (created by E2E scenario): real Brand اشلق, Guaranty ۲۴ ماهه اشلقی (اشلق گروپ), 85M -> 80M
        s_p, d_p, _ = api_request(FRONTEND_PROXY, "/api/products/10")
        self.assertEqual(s_p, 200)
        self.assertEqual(d_p.get("brand"), "اشلق")
        self.assertIn("۲۴ ماهه اشلقی", d_p.get("warrantyTitle", ""))
        self.assertIn("اشلق گروپ", d_p.get("warrantyTitle", ""))
        self.assertEqual(float(d_p.get("price", 0)), 85000000.0)
        self.assertEqual(float(d_p.get("off", 0)), 80000000.0)
        self.assertGreaterEqual(len(d_p.get("images", [])), 2)

        # Customer login for Qasem Soleimani & verify /api/orders returns real guaranty + productDiscount
        s_log, d_log, _ = api_request(
            FRONTEND_PROXY,
            "/api/auth/login",
            "POST",
            {"identifier": "09128475621", "password": "Ghasem@2026!"},
        )
        self.assertEqual(s_log, 200, f"Customer login failed: {d_log}")
        hdrs = {"Authorization": f"Bearer {d_log['token']}"}

        s_ord, d_ord, _ = api_request(FRONTEND_PROXY, "/api/orders", headers=hdrs)
        self.assertEqual(s_ord, 200)
        order_111 = next((o for o in d_ord.get("orders", []) if o.get("id") == 111), None)
        self.assertIsNotNone(order_111, "Expected E2E Order 111 to exist")
        self.assertGreaterEqual(float(order_111.get("productDiscount", 0)), 5000000.0)
        self.assertGreaterEqual(float(order_111.get("discount", 0)), 5000000.0)
        self.assertTrue(order_111.get("items"))
        self.assertIn("۲۴ ماهه اشلقی", order_111["items"][0].get("warranty", ""))

        # Customer Official Invoice JSON & PDF check
        s_inv, d_inv, _ = api_request(FRONTEND_PROXY, "/api/orders/111/invoice", headers=hdrs)
        self.assertEqual(s_inv, 200)
        inv_obj = d_inv.get("invoice", d_inv)
        self.assertEqual(inv_obj["seller"]["sellerName"], "دای‌تک")
        self.assertIn("ولیعصر", inv_obj["seller"]["address"])
        self.assertEqual(inv_obj["seller"]["phone"], "696969696")
        self.assertEqual(inv_obj["buyer"]["displayName"], "قاسم سلیمانی")

        pdf_req = urllib.request.Request(
            f"{FRONTEND_PROXY}/api/orders/111/invoice/pdf",
            headers=hdrs,
        )
        with urllib.request.urlopen(pdf_req, timeout=20) as resp:
            pdf_bytes = resp.read()
            self.assertEqual(resp.status, 200)
            self.assertTrue(pdf_bytes.startswith(b"%PDF-"), "Customer invoice must be a valid PDF")
            self.assertGreater(len(pdf_bytes), 5000)

    def test_03_admin_panel_discounts_logs_plugin_nav_staff_login_and_admin_pdf(self):
        import http.cookiejar

        def admin_session(email, password):
            jar = http.cookiejar.CookieJar()
            opener = urllib.request.build_opener(urllib.request.HTTPCookieProcessor(jar))
            opener.addheaders = [
                (
                    "User-Agent",
                    "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 Chrome/120.0.0.0 Safari/537.36",
                )
            ]
            with opener.open(f"{ADMIN_NIMA}/login?returnUrl=%2FAdmin", timeout=15) as r:
                login_html = r.read().decode("utf-8", "ignore")
            m = re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"', login_html)
            token = m.group(1) if m else ""
            form = urllib.parse.urlencode(
                {"Email": email, "Password": password, "__RequestVerificationToken": token}
            ).encode("utf-8")
            req = urllib.request.Request(
                f"{ADMIN_NIMA}/login?returnUrl=%2FAdmin",
                data=form,
                method="POST",
                headers={"Content-Type": "application/x-www-form-urlencoded"},
            )
            with opener.open(req, timeout=15) as _:
                pass
            with opener.open(f"{ADMIN_NIMA}/Admin", timeout=20) as dash:
                return opener, dash.geturl(), dash.status

        # 0. Redesigned Admin Login page matches DaiTech Storefront theme with zero legacy 404 assets
        login_page_req = urllib.request.Request(
            f"{ADMIN_NIMA}/login?ReturnUrl=%2FAdmin",
            headers={"User-Agent": "Mozilla/5.0 Chrome/120.0.0.0"},
        )
        with urllib.request.urlopen(login_page_req, timeout=15) as lr:
            login_page_html = lr.read().decode("utf-8", "ignore")
            self.assertEqual(lr.status, 200)
        self.assertIn("daitech_logo.png", login_page_html)
        self.assertIn("ورود به پنل مدیریت", login_page_html)
        self.assertIn("toggle-password", login_page_html)
        self.assertNotIn("user3.jpg", login_page_html)
        self.assertNotIn("online_shope.png", login_page_html)

        # 1. SuperAdmin session checks: Log, Discounts, Plugin nav, Order 111 Edit + Admin PDF Invoice
        admin_email = os.environ.get("ADMIN_EMAIL", "admin@daitech.ir")
        admin_password = os.environ.get("ADMIN_PASSWORD", "Daitech@Admin2026!")
        sa_opener, sa_url, sa_status = admin_session(admin_email, admin_password)
        self.assertEqual(sa_status, 200)
        self.assertIn("/Admin", sa_url)

        for path in [
            "/Admin/Log/List",
            "/Admin/Discount/List",
            "/Admin/Discount/Create",
            "/Admin/Guaranty/List",
            "/Admin/Order/Edit/111",
        ]:
            r = sa_opener.open(f"{ADMIN_NIMA}{path}", timeout=20)
            self.assertEqual(r.status, 200, f"Admin route {path} failed with {r.status}")

        # Plugin AdminNavigationPlugins must return 200 JSON [] (no 404 /page-not-found!)
        nav_r = sa_opener.open(f"{ADMIN_NIMA}/Admin/Plugin/AdminNavigationPlugins", timeout=15)
        self.assertEqual(nav_r.status, 200)
        self.assertEqual(json.loads(nav_r.read().decode("utf-8")), [])

        # Admin Printable Official Invoice HTML & Vector PDF Download for Order 111
        import html as html_lib
        adm_html_resp = sa_opener.open(f"{ADMIN_NIMA}/Admin/Order/CustomPdfInvoice?orderId=111", timeout=20)
        adm_html = html_lib.unescape(adm_html_resp.read().decode("utf-8", "ignore"))
        self.assertEqual(adm_html_resp.status, 200)
        self.assertIn("دای‌تک", adm_html)
        self.assertIn("قاسم سلیمانی", adm_html)
        self.assertIn("جمع کل کالاها", adm_html)
        self.assertIn("مجموع کل تخفیف", adm_html)
        self.assertIn("۵,۰۵۰,۰۰۰", adm_html)
        self.assertIn("جزئیات تخفیف", adm_html)

        adm_pdf = sa_opener.open(f"{ADMIN_NIMA}/Admin/Order/PdfInvoice?orderId=111", timeout=20)
        adm_pdf_bytes = adm_pdf.read()
        self.assertEqual(adm_pdf.status, 200)
        self.assertTrue(adm_pdf_bytes.startswith(b"%PDF-"), "Admin PdfInvoice must be valid PDF")
        self.assertGreater(len(adm_pdf_bytes), 5000)

        # 2. Staff user login verification (regression for Bug #7 email/username password login)
        st_opener, st_url, st_status = admin_session("eshlagh.staff@daitech.ir", "Eshlagh@2026!")
        self.assertEqual(st_status, 200)
        self.assertIn("/Admin", st_url, f"Staff user failed to reach /Admin: {st_url}")
        st_prod = st_opener.open(f"{ADMIN_NIMA}/Admin/Product/Edit/10", timeout=20)
        st_prod_html = st_prod.read().decode("utf-8", "ignore")
        self.assertEqual(st_prod.status, 200)
        self.assertIn("daitech-rtl.css?v=daitech4", st_prod_html)
        self.assertIn("max-width:110px", st_prod_html)

        # 3. Unified Admin picture upload preview box (Brand Edit + Guaranty Edit) & zero google-maps.gif 404
        st_mfg = st_opener.open(f"{ADMIN_NIMA}/Admin/Manufacturer/Edit/7", timeout=20)
        st_mfg_html = st_mfg.read().decode("utf-8", "ignore")
        self.assertEqual(st_mfg.status, 200)
        self.assertIn("daitech-thumb-box", st_mfg_html)
        self.assertIn("object-fit:contain", st_mfg_html)

        sa_ord = sa_opener.open(f"{ADMIN_NIMA}/Admin/Order/Edit/111", timeout=20)
        sa_ord_html = html_lib.unescape(sa_ord.read().decode("utf-8", "ignore"))
        self.assertEqual(sa_ord.status, 200)
        self.assertNotIn("google-maps.gif", sa_ord_html)
        self.assertNotIn("maps.google.com", sa_ord_html)
        self.assertNotIn("گوگل‌مپ", sa_ord_html)
        self.assertNotIn("گوگل مپ", sa_ord_html)
        self.assertIn("https://neshan.org/maps/share/37.421,47.715", sa_ord_html)
        self.assertIn("مشاهده آدرس در نقشه نشان", sa_ord_html)
        self.assertIn("میانه", sa_ord_html)
        self.assertIn("آذربایجان شرقی", sa_ord_html)

        # 4. Complete Persian localization across Admin forms & tables (0 dotted keys, 0 English col-form-labels)
        dotted_key_re = re.compile(
            r"\b(?:admin|plugins|widgets|shipping|pickup|customerclub|activitylog|permission|enums|account|address|authentication|shoppingcart)\.[a-z0-9_]+(?:\.[a-z0-9_]+)+",
            re.IGNORECASE,
        )
        col_label_re = re.compile(
            r'<label[^>]*class="[^"]*col-form-label[^"]*"[^>]*>(.*?)</label>',
            re.DOTALL | re.IGNORECASE,
        )
        persian_re = re.compile(r"[\u0600-\u06FF]")
        strip_tags_re = re.compile(r"<[^>]+>")

        localized_routes = [
            "/Admin/Customer/Edit/298",
            "/Admin/Customer/Create",
            "/Admin/Product/Edit/10",
            "/Admin/Order/Edit/111",
            "/Admin/GiftCard/Create",
            "/Admin/Discount/Create",
            "/Admin/Festival/Create",
            "/Admin/CustomerClub/Configure",
            "/Admin/Wallet/List",
            "/Admin/SMS/Create",
            "/Admin/SMSTemplate/Create",
            "/Admin/QueuedSMS/List",
            "/Admin/UrlRedirect/List",
            "/Admin/Security/Permissions",
        ]
        for route in localized_routes:
            resp_loc = sa_opener.open(f"{ADMIN_NIMA}{route}", timeout=20)
            self.assertEqual(resp_loc.status, 200, f"Route {route} failed")
            page_html = html_lib.unescape(resp_loc.read().decode("utf-8", "ignore"))
            no_scripts = re.sub(r"<script[^>]*>.*?</script>", " ", page_html, flags=re.DOTALL | re.IGNORECASE)
            no_styles = re.sub(r"<style[^>]*>.*?</style>", " ", no_scripts, flags=re.DOTALL | re.IGNORECASE)
            visible_txt = strip_tags_re.sub(" ", no_styles)
            found_dotted = [
                m.group(0)
                for m in dotted_key_re.finditer(visible_txt)
                if not m.group(0).lower().endswith((".js", ".css", ".png", ".jpg", ".svg", ".ico", ".cshtml", ".dll", ".ir", ".com", ".org"))
            ]
            self.assertEqual(found_dotted, [], f"Raw dotted resource keys leaked on {route}: {found_dotted[:5]}")
            bad_labels = []
            for lm in col_label_re.finditer(no_styles):
                lbl = strip_tags_re.sub("", lm.group(1)).strip()
                if lbl and not persian_re.search(lbl) and re.search(r"[A-Za-z]{2,}", lbl):
                    bad_labels.append(lbl)
            self.assertEqual(bad_labels, [], f"English form labels leaked on {route}: {bad_labels[:5]}")

        # Spot-check Customer Edit/298 fields from user screenshot
        cust_298 = html_lib.unescape(
            sa_opener.open(f"{ADMIN_NIMA}/Admin/Customer/Edit/298", timeout=20).read().decode("utf-8", "ignore")
        )
        for expected_fa in (
            "کد ملی",
            "شناسه ملی",
            "اتباع غیرایرانی",
            "شماره شبا",
            "شماره ثبت",
            "امتیاز باشگاه مشتریان",
            "سطح باشگاه مشتریان",
        ):
            self.assertIn(expected_fa, cust_298, f"Missing expected Persian label '{expected_fa}' on /Admin/Customer/Edit/298")

    def test_62_admin_all_repaired_routes_datatables_and_cache_invalidation(self):
        """Regression suite for Admin Panel full route repair, 15 CreatedOnUtc DataTables, Iran provinces, and immediate CRUD cache invalidation."""
        import html as html_lib
        import http.cookiejar
        import urllib.parse

        cj = http.cookiejar.CookieJar()
        opener = urllib.request.build_opener(urllib.request.HTTPCookieProcessor(cj))
        ua = "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36"

        def req(url, data=None, headers=None):
            h = {"User-Agent": ua}
            if headers:
                h.update(headers)
            r = urllib.request.Request(url, data=data, headers=h)
            with opener.open(r, timeout=20) as resp:
                return resp.status, resp.geturl(), resp.read().decode("utf-8", "ignore")

        st, _, login_html = req(f"{ADMIN_NIMA}/login?ReturnUrl=%2FAdmin")
        self.assertEqual(st, 200)
        tok = re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"', login_html).group(1)
        st, furl, dash_html = req(
            f"{ADMIN_NIMA}/login?ReturnUrl=%2FAdmin",
            data=urllib.parse.urlencode({
                "Email": "admin@daitech.ir",
                "Password": "Daitech@Admin2026!",
                "RememberMe": "false",
                "__RequestVerificationToken": tok,
            }).encode("utf-8"),
        )
        self.assertEqual(st, 200)
        self.assertIn("/Admin", furl)

        # 1. Verify ALL repaired GET routes return 200 OK, zero AccessDenied, zero broken doc-reference links
        repaired_get_routes = [
            "/Admin/Shipping/Providers",
            "/Admin/Shipping/ConfigureFixedByWeightByTotal",
            "/Admin/Shipping/Methods",
            "/Admin/Shipping/PickupPointProviders",
            "/Admin/StorePickupPoint/Configure",
            "/Admin/Shipping/Restrictions",
            "/Admin/Tax/Providers",
            "/Admin/Tax/Categories",
            "/Admin/Category/Create",
            "/Admin/Category/Edit/1",
            "/Admin/Authentication/ExternalMethods",
            "/Admin/Authentication/MultiFactorMethods",
            "/Admin/ExternalAuthentication/Methods",
            "/Admin/OneTimePassword/Configure",
            "/Admin/GoogleAuthenticator/Configure",
            "/Admin/PaymentCheckMoneyOrder/Configure",
            "/Admin/PaymentManual/Configure",
            "/Admin/Report/StateProvinceSales",
            "/Admin/Report/BestCustomersByOrderTotal",
            "/Admin/Report/BestCustomersByNumberOfOrders",
            "/Admin/SMSTemplate/Create",
            "/Admin/Festival/Edit/1",
            "/Admin/GiftCard/List",
            "/Admin/GiftCard/Create",
            "/Admin/QueuedSMS/List",
            "/Admin/CustomerClub/List",
            "/Admin/MessageTemplate/List",
            "/Admin/ProductReview/List",
            "/Admin/Campaign/List",
            "/Admin/ShoppingCart/CurrentCarts",
            "/Admin/Customer/GdprLog",
            "/Admin/UrlRedirect/List",
            "/Admin/StateProvince/List",
            "/Admin/SMS/List",
        ]
        csrf = tok
        for route in repaired_get_routes:
            st, final_url, body = req(f"{ADMIN_NIMA}{route}")
            self.assertEqual(st, 200, f"GET {route} returned {st}")
            self.assertNotIn("AccessDenied", final_url, f"SuperAdmin got AccessDenied on {route}")
            self.assertNotIn('OnAdmin/', body, f"Malformed relative doc-reference link leaked on {route}")
            self.assertNotIn('href="\\"{0}', body, f"Unformatted {{0}} link leaked on {route}")
            cm = re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"', body)
            if cm:
                csrf = cm.group(1)

        # Spot-check fixed labels & Iran provinces on Shipping/Restrictions, StateProvince/List, SMS/List
        _, _, restr_html = req(f"{ADMIN_NIMA}/Admin/Shipping/Restrictions")
        restr_html = html_lib.unescape(restr_html)
        self.assertNotIn("No countries defined", restr_html)
        self.assertIn("تهران", restr_html)
        self.assertIn("آذربایجان شرقی", restr_html)

        def decode_js_fa(raw_html):
            txt = html_lib.unescape(raw_html)
            return re.sub(r"\\u([0-9a-fA-F]{4})", lambda m: chr(int(m.group(1), 16)), txt)

        _, _, sms_html = req(f"{ADMIN_NIMA}/Admin/SMS/List")
        sms_html = decode_js_fa(sms_html)
        self.assertIn("نام اپراتور پیامک", sms_html)
        self.assertIn("شماره خط ارسال‌کننده", sms_html)
        self.assertNotIn("حساب جدید OperatorName", sms_html)

        _, _, sp_html = req(f"{ADMIN_NIMA}/Admin/StateProvince/List")
        sp_html = decode_js_fa(sp_html)
        self.assertIn("استان‌ها و شهرها", sp_html)
        self.assertIn("تعداد شهرها", sp_html)

        # 2. Verify ALL repaired DataTables AJAX POST endpoints return 200 valid JSON
        def dt_post(path, extra=None):
            payload = {
                "__RequestVerificationToken": csrf,
                "draw": "1",
                "start": "0",
                "length": "50",
                "Page": "1",
                "PageSize": "50",
            }
            if extra:
                payload.update(extra)
            st_p, _, raw = req(
                f"{ADMIN_NIMA}{path}",
                data=urllib.parse.urlencode(payload).encode("utf-8"),
                headers={
                    "X-Requested-With": "XMLHttpRequest",
                    "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8",
                    "RequestVerificationToken": csrf,
                },
            )
            self.assertEqual(st_p, 200, f"POST {path} returned {st_p}")
            data = json.loads(raw)
            self.assertFalse(data.get("error"), f"POST {path} returned DataTables error: {data.get('error')}")
            return data

        ajax_checks = [
            ("/Admin/Shipping/Providers", None),
            ("/Admin/Shipping/PickupPointProviders", None),
            ("/Admin/Tax/Providers", None),
            ("/Admin/Tax/Categories", None),
            ("/Admin/Authentication/ExternalMethods", None),
            ("/Admin/Authentication/MultiFactorMethods", None),
            ("/Admin/GiftCard/GiftCardList", None),
            ("/Admin/QueuedSMS/QueuedSMSList", None),
            ("/Admin/CustomerClub/CustomerClubList", None),
            ("/Admin/MessageTemplate/List", None),
            ("/Admin/ProductReview/List", None),
            ("/Admin/Campaign/List", None),
            ("/Admin/ShoppingCart/CurrentCarts", {"ShoppingCartTypeId": "1"}),
            ("/Admin/Customer/GdprLogList", None),
            ("/Admin/Festival/FestivalItemsList", {"FestivalId": "1"}),
            ("/Admin/Report/StateProvinceSalesList", None),
            ("/Admin/Report/ReportBestCustomersByOrderTotalList", {"OrderBy": "1"}),
            ("/Admin/Report/ReportBestCustomersByNumberOfOrdersList", {"OrderBy": "2"}),
            ("/Admin/StateProvince/StateProvinceList", None),
            ("/Admin/UrlRedirect/List", None),
        ]
        results = {}
        for path, extra in ajax_checks:
            results[path] = dt_post(path, extra)

        # Verify built-in providers & seeded Iran provinces + Festival items
        self.assertGreaterEqual(len(results["/Admin/Shipping/Providers"]["Data"]), 1)
        self.assertEqual(results["/Admin/Shipping/Providers"]["Data"][0]["ConfigurationUrl"], "/Admin/Shipping/ConfigureFixedByWeightByTotal")
        self.assertEqual(results["/Admin/Tax/Providers"]["Data"][0]["ConfigurationUrl"], "/Admin/Tax/Categories")
        self.assertGreaterEqual(results["/Admin/StateProvince/StateProvinceList"]["recordsTotal"], 31)
        self.assertGreaterEqual(results["/Admin/Festival/FestivalItemsList"]["recordsTotal"], 5)

        # 3. Verify immediate CRUD cache invalidation on TaxCategory (Add -> immediately visible -> Delete -> immediately gone)
        temp_name = "مالیات تست رگرسیون کش"
        st_add, _, add_raw = req(
            f"{ADMIN_NIMA}/Admin/Tax/CategoryAdd",
            data=urllib.parse.urlencode({
                "__RequestVerificationToken": csrf,
                "Name": temp_name,
                "DisplayOrder": "999",
            }).encode("utf-8"),
            headers={"X-Requested-With": "XMLHttpRequest", "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8"},
        )
        self.assertEqual(st_add, 200)
        after_add = dt_post("/Admin/Tax/Categories")
        matched = [row for row in after_add["Data"] if row.get("Name") == temp_name]
        self.assertEqual(len(matched), 1, "EntityRepository must invalidate TaxCategory cache immediately after insert")
        temp_id = matched[0]["Id"]

        st_del, _, _ = req(
            f"{ADMIN_NIMA}/Admin/Tax/CategoryDelete",
            data=urllib.parse.urlencode({
                "__RequestVerificationToken": csrf,
                "id": str(temp_id),
            }).encode("utf-8"),
            headers={"X-Requested-With": "XMLHttpRequest", "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8"},
        )
        self.assertEqual(st_del, 200)
        after_del = dt_post("/Admin/Tax/Categories")
        still_there = [row for row in after_del["Data"] if row.get("Id") == temp_id]
        self.assertEqual(still_there, [], "EntityRepository must invalidate TaxCategory cache immediately after delete")


if __name__ == "__main__":
    unittest.main(verbosity=2)
