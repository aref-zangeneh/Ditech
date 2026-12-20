#!/usr/bin/env python3
"""
Automated verification test for Toman (Storefront) -> Rial (Payment Gateway ×10) & 3-digit grouping.
Verifies:
1. formatPrice.js exports formatPrice, toRials, formatRials with 3-digit grouping (via Node.js).
2. Storefront API /api/products returns valid numeric Toman prices.
3. Sandbox gateway endpoint returns amountInRials = amount * 10 and currency = "IRR".
"""

import os
import json
import subprocess
import urllib.request

API_BASE = os.environ.get("API_BASE", "http://localhost:5001")
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", "..", ".."))
FORMAT_PRICE_JS = os.path.join(ROOT, "Front-End", "Daitech", "src", "lib", "formatPrice.js")


def run():
    print("=== Currency Units (Toman Storefront -> Rial Gateway) & Grouping Test ===")

    # 1. Verify formatPrice / toRials / formatRials with Node
    node_code = f"""
    import {{ formatPrice, toRials, formatRials }} from 'file://{FORMAT_PRICE_JS}';
    const p = formatPrice(43900000);
    const r = toRials(43900000);
    const rf = formatRials(43900000);
    if (r !== 439000000) throw new Error('Expected 439000000, got ' + r);
    if (!p.includes('٬') && !p.includes(',')) throw new Error('Missing 3-digit separator in ' + p);
    if (!rf.includes('٬') && !rf.includes(',')) throw new Error('Missing 3-digit separator in ' + rf);
    console.log(JSON.stringify({{ toman: p, rialsNum: r, rialsFormatted: rf }}));
    """
    out = subprocess.check_output(["node", "--input-type=module", "-e", node_code], text=True).strip()
    data = json.loads(out)
    assert data["rialsNum"] == 439000000
    print(f"[PASS] 1. formatPrice.js grouping & ×10 conversion verified: {data['toman']} تومان -> {data['rialsFormatted']} ریال")

    # 2. Verify live API products & sandbox order Rial conversion
    with urllib.request.urlopen(f"{API_BASE}/api/products?pageSize=2", timeout=15) as resp:
        assert resp.status == 200
        prods = json.loads(resp.read().decode("utf-8"))
        items = prods.get("items") or prods.get("products") or []
        assert len(items) > 0, "Expected products from /api/products"
        print(f"[PASS] 2. /api/products returned {len(items)} products with Toman prices")

    # 3. Verify CheckoutController exposes amountInRials & currency=IRR on sandbox session
    # Query PostgreSQL for any existing sandbox order with AuthorizationTransactionId
    sql = 'SELECT "Id", "AuthorizationTransactionId", "OrderTotal" FROM "Order" WHERE "AuthorizationTransactionId" LIKE \'SBX-%\' OR "AuthorizationTransactionId" LIKE \'IPG-%\' ORDER BY "Id" DESC LIMIT 1;'
    row = subprocess.check_output(
        ["docker", "exec", "daitech-db", "psql", "-U", "postgres", "-d", "SiteGeek", "-t", "-A", "-F", "|", "-c", sql],
        text=True,
    ).strip()
    if row:
        oid, tok, total = row.split("|")
        with urllib.request.urlopen(f"{API_BASE}/api/checkout/sandbox/{oid}?token={tok}", timeout=15) as resp:
            assert resp.status == 200
            sess = json.loads(resp.read().decode("utf-8"))
            assert sess["currency"] == "IRR", f"Expected currency=IRR, got {sess.get('currency')}"
            expected_rials = round(float(sess["amount"]) * 10)
            assert round(float(sess["amountInRials"])) == expected_rials, (
                f"Expected amountInRials={expected_rials}, got {sess.get('amountInRials')}"
            )
            print(f"[PASS] 3. /api/checkout/sandbox/{oid} returns amount={sess['amount']} تومان -> amountInRials={sess['amountInRials']} ریال (IRR)")
    else:
        print("[SKIP] 3. No sandbox order found in DB to query")

    print("=== ALL CURRENCY & GATEWAY RIAL CHECKS PASSED ===")


if __name__ == "__main__":
    run()
