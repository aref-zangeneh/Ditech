"""
Comprehensive End-to-End Integration Test Suite for DaiTech Multi-Provider Dynamic SMS System:
- Kavenegar REST API (sms/send.json, verify/lookup.json, account/info.json, error codes)
- SMS.ir REST API v1 (X-API-KEY, /v1/send/bulk, /v1/send/verify, /v1/credit, error codes)
- Melipayamak Classic REST (rest.payamak-panel.com: SendSMS, BaseServiceNumber, GetCredit, error codes)
- Melipayamak Console API (console.melipayamak.com: send/simple, send/shared, receive/credit)
- Dynamic Settings CRUD & Schema Validation (missing secrets, duplicate lines, invalid lines)
- Multi-Line Sender Management (3 lines per provider, active filtering, switching between Line 1 & Line 2, rejecting inactive Line 3)
- Send SMS Hub (/Admin/SMS/Send + /Admin/SMS/SendAjax): Simple, Template/OTP, Queue-Only, Sandbox Mode, Multi-recipient mixed valid/invalid
- SMSTemplate Provider + SenderLine override
- Full automatic DB cleanup of temporary test data
"""

import html as html_lib
import http.cookiejar
import http.server
import json
import re
import socketserver
import subprocess
import threading
import urllib.parse
import urllib.request

BASE_URL = "http://localhost:5002"
EMAIL = "admin@daitech.ir"
PASSWORD = "Daitech@Admin2026!"

CAPTURED_REQUESTS = []
MOCK_FAIL_MODE = {}


class MockSmsGatewayHandler(http.server.BaseHTTPRequestHandler):
    def log_message(self, format, *args):
        pass  # keep test output clean

    def _record(self, method):
        length = int(self.headers.get("Content-Length", "0") or "0")
        raw_body = self.rfile.read(length).decode("utf-8", errors="ignore") if length > 0 else ""
        entry = {
            "method": method,
            "path": self.path,
            "headers": {k.lower(): v for k, v in self.headers.items()},
            "raw_body": raw_body,
        }
        ct = entry["headers"].get("content-type", "")
        if "application/json" in ct and raw_body:
            try:
                entry["json"] = json.loads(raw_body)
            except Exception:
                entry["json"] = None
        elif "application/x-www-form-urlencoded" in ct and raw_body:
            entry["form"] = {k: v[0] if len(v) == 1 else v for k, v in urllib.parse.parse_qs(raw_body).items()}
        CAPTURED_REQUESTS.append(entry)
        return entry

    def _send_json(self, status_code, payload):
        body = json.dumps(payload, ensure_ascii=False).encode("utf-8")
        self.send_response(status_code)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        entry = self._record("GET")
        p = self.path

        # 1. Kavenegar account/info.json
        if p.startswith("/kavenegar/v1/") and p.endswith("/account/info.json"):
            self._send_json(200, {
                "return": {"status": 200, "message": "تایید شد"},
                "entries": {"remaincredit": 2500000, "expiredate": 1999999999, "type": "master"},
            })
            return

        # 2. SMS.ir /v1/credit
        if p == "/smsir/v1/credit":
            if entry["headers"].get("x-api-key") != "SMSIR-TEST-KEY-999":
                self._send_json(401, {"status": 10, "message": "کلید نامعتبر"})
                return
            self._send_json(200, {"status": 1, "message": "موفق", "data": 642.5})
            return

        # 3. Melipayamak Console /api/receive/credit/{token}
        if p.startswith("/melipayamak-console/api/receive/credit/"):
            self._send_json(200, {"amount": 3120, "status": "Ok"})
            return

        self._send_json(404, {"error": f"Unknown GET {p}"})

    def do_POST(self):
        entry = self._record("POST")
        p = self.path

        # 1a. Kavenegar sms/send.json
        if p.startswith("/kavenegar/v1/") and p.endswith("/sms/send.json"):
            if MOCK_FAIL_MODE.get("kavenegar"):
                self._send_json(418, {"return": {"status": 418, "message": "اعتبار حساب کاربری کافی نیست"}, "entries": None})
                return
            form = entry.get("form", {})
            self._send_json(200, {
                "return": {"status": 200, "message": "تایید شد"},
                "entries": [{
                    "messageid": 91000101,
                    "message": form.get("message", ""),
                    "status": 1,
                    "statustext": "در صف ارسال",
                    "sender": form.get("sender", ""),
                    "receptor": form.get("receptor", ""),
                    "cost": 120,
                }],
            })
            return

        # 1b. Kavenegar verify/lookup.json
        if p.startswith("/kavenegar/v1/") and p.endswith("/verify/lookup.json"):
            form = entry.get("form", {})
            self._send_json(200, {
                "return": {"status": 200, "message": "تایید شد"},
                "entries": [{
                    "messageid": 91000102,
                    "status": 5,
                    "statustext": "ارسال به مخابرات",
                    "receptor": form.get("receptor", ""),
                    "cost": 150,
                }],
            })
            return

        # 2a. SMS.ir /v1/send/bulk
        if p == "/smsir/v1/send/bulk":
            if entry["headers"].get("x-api-key") != "SMSIR-TEST-KEY-999":
                self._send_json(401, {"status": 10, "message": "کلید نامعتبر"})
                return
            if MOCK_FAIL_MODE.get("smsir"):
                self._send_json(200, {"status": 102, "message": "اعتبار کافی نیست", "data": None})
                return
            self._send_json(200, {
                "status": 1,
                "message": "موفق",
                "data": {"packId": "pack-1", "messageIds": [92000201], "cost": 1.0},
            })
            return

        # 2b. SMS.ir /v1/send/verify
        if p == "/smsir/v1/send/verify":
            if entry["headers"].get("x-api-key") != "SMSIR-TEST-KEY-999":
                self._send_json(401, {"status": 10, "message": "کلید نامعتبر"})
                return
            self._send_json(200, {
                "status": 1,
                "message": "موفق",
                "data": {"messageId": 92000202, "cost": 1.0},
            })
            return

        # 3a. Melipayamak Classic SendSMS
        if p == "/melipayamak-classic/api/SendSMS/SendSMS":
            if MOCK_FAIL_MODE.get("melipayamak_classic"):
                self._send_json(200, {"Value": "35", "RetStatus": 1, "StrRetStatus": "Blacklist"})
                return
            self._send_json(200, {"Value": "93000301", "RetStatus": 1, "StrRetStatus": "Ok"})
            return

        # 3b. Melipayamak Classic BaseServiceNumber
        if p == "/melipayamak-classic/api/SendSMS/BaseServiceNumber":
            self._send_json(200, {"Value": "93000302", "RetStatus": 1, "StrRetStatus": "Ok"})
            return

        # 3c. Melipayamak Classic GetCredit
        if p == "/melipayamak-classic/api/SendSMS/GetCredit":
            self._send_json(200, {"Value": "1840", "RetStatus": 1, "StrRetStatus": "Ok"})
            return

        # 4a. Melipayamak Console send/simple/{token}
        if p.startswith("/melipayamak-console/api/send/simple/"):
            self._send_json(200, {"recId": 94000401, "status": "ارسال موفق بود"})
            return

        # 4b. Melipayamak Console send/shared/{token}
        if p.startswith("/melipayamak-console/api/send/shared/"):
            self._send_json(200, {"recId": 94000402, "status": "ارسال موفق بود"})
            return

        self._send_json(404, {"error": f"Unknown POST {p}"})


class AdminClient:
    def __init__(self):
        self.cj = http.cookiejar.CookieJar()
        self.opener = urllib.request.build_opener(urllib.request.HTTPCookieProcessor(self.cj))
        self.opener.addheaders = [
            ("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 Chrome/124.0.0.0 Safari/537.36")
        ]
        self.token = ""

    @staticmethod
    def _extract_token(html):
        m = re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"', html)
        if not m:
            m = re.search(r'value="([^"]+)"[^>]*name="__RequestVerificationToken"', html)
        return m.group(1) if m else ""

    def login(self):
        html = self.opener.open(f"{BASE_URL}/login?ReturnUrl=%2FAdmin").read().decode("utf-8", errors="ignore")
        tok = self._extract_token(html)
        assert tok, "Login antiforgery token missing"
        data = urllib.parse.urlencode({
            "Email": EMAIL,
            "Password": PASSWORD,
            "RememberMe": "false",
            "__RequestVerificationToken": tok,
        }).encode("utf-8")
        resp = self.opener.open(urllib.request.Request(f"{BASE_URL}/login?returnurl=%2FAdmin", data=data, method="POST"))
        assert "/Admin" in resp.geturl(), f"Admin login failed: {resp.geturl()}"
        self.refresh_token("/Admin/SMS/List")

    def refresh_token(self, path):
        html = self.opener.open(f"{BASE_URL}{path}").read().decode("utf-8", errors="ignore")
        tok = self._extract_token(html)
        if tok:
            self.token = tok
        return html

    def post_form(self, path, fields):
        fields = dict(fields)
        fields["__RequestVerificationToken"] = self.token
        data = urllib.parse.urlencode(fields).encode("utf-8")
        req = urllib.request.Request(f"{BASE_URL}{path}", data=data, method="POST")
        req.add_header("Content-Type", "application/x-www-form-urlencoded")
        resp = self.opener.open(req)
        body = resp.read().decode("utf-8", errors="ignore")
        new_tok = self._extract_token(body)
        if new_tok:
            self.token = new_tok
        return resp.geturl(), body

    def post_json(self, path, payload=None):
        data = json.dumps(payload or {}).encode("utf-8")
        req = urllib.request.Request(f"{BASE_URL}{path}", data=data, method="POST")
        req.add_header("Content-Type", "application/json")
        req.add_header("RequestVerificationToken", self.token)
        resp = self.opener.open(req)
        return json.loads(resp.read().decode("utf-8"))

    def get_json(self, path):
        resp = self.opener.open(f"{BASE_URL}{path}")
        return json.loads(resp.read().decode("utf-8"))


def db_scalar(sql):
    out = subprocess.check_output(
        ["docker", "exec", "daitech-db", "psql", "-U", "postgres", "-d", "SiteGeek", "-t", "-A", "-c", sql]
    ).decode("utf-8").strip()
    return out


def main():
    # Start local mock HTTP gateway listening on all interfaces (reachable from Docker via host.docker.internal)
    httpd = socketserver.TCPServer(("0.0.0.0", 0), MockSmsGatewayHandler)
    port = httpd.server_address[1]
    thread = threading.Thread(target=httpd.serve_forever, daemon=True)
    thread.start()
    mock_host = f"http://host.docker.internal:{port}"
    print(f"[INFO] Mock SMS Gateway running on {mock_host}")

    created_account_ids = []
    created_template_ids = []
    initial_max_queued_id = int(db_scalar('SELECT COALESCE(MAX("Id"), 0) FROM "QueuedSMS"') or "0")

    results_summary = []

    def record_pass(case_id, title, detail):
        results_summary.append((case_id, "PASS", title, detail))
        print(f"  [PASS] {case_id}: {title} — {detail}")

    try:
        client = AdminClient()
        client.login()

        # --- TEST 1: Validation of missing required fields & duplicate sender lines ---
        client.refresh_token("/Admin/SMS/Create")
        url_invalid, body_invalid = client.post_form("/Admin/SMS/Create", {
            "save": "",
            "ProviderType": "Kavenegar",
            "OperatorName": "تست خطای اعتبارسنجی",
            "IsEnabled": "true",
            "ProviderSettingsJson": json.dumps({"ApiKey": "", "BaseUrl": f"{mock_host}/kavenegar"}),
            "SenderLinesJson": json.dumps([
                {"number": "10008663", "label": "خط ۱", "lineType": "service", "isDefault": True, "isActive": True},
                {"number": "10008663", "label": "خط تکراری", "lineType": "promotional", "isDefault": False, "isActive": True},
            ]),
        })
        assert "/Admin/SMS/Create" in url_invalid, "Invalid config should stay on Create page"
        unescaped_invalid = html_lib.unescape(body_invalid)
        assert "الزامی" in unescaped_invalid and "تکراری" in unescaped_invalid, "Validation errors for missing ApiKey & duplicate line must show in Persian"
        record_pass("T01", "اعتبارسنجی داینامیک تنظیمات و خطوط تکراری", "نبود کلید API و شماره خط تکراری هر دو با پیام فارسی مسدود شدند.")

        # --- TEST 2: Create Kavenegar Provider with 3 sender lines (2 active + 1 inactive) ---
        url_kav, _ = client.post_form("/Admin/SMS/Create", {
            "save-continue": "",
            "ProviderType": "Kavenegar",
            "OperatorName": "تست کاوه‌نگار دای‌تک",
            "IsEnabled": "true",
            "IsDefaultSMSAccount": "true",
            "SandboxMode": "false",
            "ProviderSettingsJson": json.dumps({
                "ApiKey": "KAV-TEST-KEY-123",
                "BaseUrl": f"{mock_host}/kavenegar",
                "DefaultVerifyTemplate": "daitech-otp",
                "VerifyDeliveryType": "sms",
                "TimeoutSeconds": "10",
            }),
            "SenderLinesJson": json.dumps([
                {"number": "10008663", "label": "خط خدماتی OTP", "lineType": "service", "isDefault": True, "isActive": True},
                {"number": "2000500666", "label": "خط تبلیغاتی جشنواره", "lineType": "promotional", "isDefault": False, "isActive": True},
                {"number": "10009999", "label": "خط غیرفعال", "lineType": "shared", "isDefault": False, "isActive": False},
            ]),
        })
        kav_id = int(re.search(r"/Edit/(\d+)", url_kav).group(1))
        created_account_ids.append(kav_id)

        kav_lines = client.get_json(f"/Admin/SMS/GetProviderLines?accountId={kav_id}")
        assert kav_lines["success"] is True and kav_lines["providerType"] == "Kavenegar"
        assert [l["number"] for l in kav_lines["lines"]] == ["10008663", "2000500666"], f"Expected 2 active lines, got {kav_lines['lines']}"
        record_pass("T02", "ثبت کاوه‌نگار با ۳ شماره خط (۲ فعال + ۱ غیرفعال)", f"AccountId={kav_id}؛ خروجی API فقط ۲ خط فعال را برگرداند.")

        # --- TEST 3: Kavenegar CheckCredit, Simple Send (Line 1 & Line 2), Verify/OTP Lookup & Error Handling ---
        kav_credit = client.post_json(f"/Admin/SMS/CheckCredit?id={kav_id}")
        assert kav_credit["success"] is True and float(kav_credit["balance"]) == 2500000.0
        assert CAPTURED_REQUESTS[-1]["path"] == "/kavenegar/v1/KAV-TEST-KEY-123/account/info.json"

        # Send via Line 1 (10008663)
        res_k1 = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": kav_id,
            "SenderLineNumber": "10008663",
            "SendMode": "simple",
            "ReceptorsRaw": "۰۹۱۲۳۴۵۶۷۸۹",  # Persian digits!
            "MessageBody": "سلام از خط اول کاوه‌نگار",
        })
        assert res_k1["success"] is True and res_k1["succeeded"] == 1 and res_k1["senderNumber"] == "10008663"
        req_k1 = CAPTURED_REQUESTS[-1]
        assert req_k1["path"] == "/kavenegar/v1/KAV-TEST-KEY-123/sms/send.json"
        assert req_k1["form"]["sender"] == "10008663" and req_k1["form"]["receptor"] == "09123456789"

        # Send via Line 2 (2000500666)
        res_k2 = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": kav_id,
            "SenderLineNumber": "2000500666",
            "SendMode": "simple",
            "ReceptorsRaw": "+989191112233",
            "MessageBody": "تخفیف ویژه از خط دوم کاوه‌نگار",
        })
        assert res_k2["success"] is True and res_k2["senderNumber"] == "2000500666"
        assert CAPTURED_REQUESTS[-1]["form"]["sender"] == "2000500666"
        assert CAPTURED_REQUESTS[-1]["form"]["receptor"] == "09191112233"

        # Verify Lookup (OTP template)
        res_k3 = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": kav_id,
            "SenderLineNumber": "10008663",
            "SendMode": "template",
            "ReceptorsRaw": "09120001122",
            "TemplateIdOrName": "daitech-otp",
            "TemplateParametersRaw": "token=48291\ntoken2=دای‌تک",
        })
        assert res_k3["success"] is True and res_k3["results"][0]["referenceId"] == 91000102
        req_k3 = CAPTURED_REQUESTS[-1]
        assert req_k3["path"] == "/kavenegar/v1/KAV-TEST-KEY-123/verify/lookup.json"
        assert req_k3["form"]["template"] == "daitech-otp" and req_k3["form"]["token"] == "48291" and req_k3["form"]["token2"] == "دای‌تک"

        # Error code 418 handling
        MOCK_FAIL_MODE["kavenegar"] = True
        res_k_err = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": kav_id,
            "SenderLineNumber": "10008663",
            "SendMode": "simple",
            "ReceptorsRaw": "09123456789",
            "MessageBody": "تست خطای اعتبار",
        })
        MOCK_FAIL_MODE["kavenegar"] = False
        assert res_k_err["success"] is False and "418" in res_k_err["results"][0]["message"]

        # Inactive line rejection
        res_k_inactive = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": kav_id,
            "SenderLineNumber": "10009999",
            "SendMode": "simple",
            "ReceptorsRaw": "09123456789",
            "MessageBody": "تست خط غیرفعال",
        })
        assert res_k_inactive["success"] is False and "غیرفعال" in res_k_inactive["results"][0]["message"]
        record_pass("T03", "ارسال ساده (هر دو خط)، ارسال الگویی (Lookup)، استعلام اعتبار و خطایابی کاوه‌نگار", "همه درخواست‌ها مطابق مستندات رسمی کاوه‌نگار ارسال و پاسخ‌ها پردازش شدند.")

        # --- TEST 4: Create SMS.ir Provider with 2 lines + Bulk, Verify, Credit & Error ---
        client.refresh_token("/Admin/SMS/Create")
        url_sir, _ = client.post_form("/Admin/SMS/Create", {
            "save-continue": "",
            "ProviderType": "SmsIr",
            "OperatorName": "تست SMS.ir دای‌تک",
            "IsEnabled": "true",
            "IsDefaultSMSAccount": "false",
            "SandboxMode": "false",
            "ProviderSettingsJson": json.dumps({
                "ApiKey": "SMSIR-TEST-KEY-999",
                "BaseUrl": f"{mock_host}/smsir",
                "DefaultTemplateId": "551100",
                "DefaultParameterName": "Code",
                "TimeoutSeconds": "10",
            }),
            "SenderLinesJson": json.dumps([
                {"number": "3000773201", "label": "خط خدماتی SMS.ir", "lineType": "service", "isDefault": True, "isActive": True},
                {"number": "3000773202", "label": "خط فروش SMS.ir", "lineType": "promotional", "isDefault": False, "isActive": True},
            ]),
        })
        sir_id = int(re.search(r"/Edit/(\d+)", url_sir).group(1))
        created_account_ids.append(sir_id)

        sir_credit = client.post_json(f"/Admin/SMS/CheckCredit?id={sir_id}")
        assert sir_credit["success"] is True and float(sir_credit["balance"]) == 642.5
        assert CAPTURED_REQUESTS[-1]["headers"].get("x-api-key") == "SMSIR-TEST-KEY-999"

        # Send via Line 2 (3000773202)
        res_s1 = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": sir_id,
            "SenderLineNumber": "3000773202",
            "SendMode": "simple",
            "ReceptorsRaw": "09128887766",
            "MessageBody": "پیامک تست از خط دوم SMS.ir",
        })
        assert res_s1["success"] is True and res_s1["results"][0]["referenceId"] == 92000201
        req_s1 = CAPTURED_REQUESTS[-1]
        assert req_s1["path"] == "/smsir/v1/send/bulk"
        assert req_s1["headers"].get("x-api-key") == "SMSIR-TEST-KEY-999"
        assert req_s1["json"]["lineNumber"] == 3000773202 and req_s1["json"]["mobiles"] == ["09128887766"]

        # Verify / Pattern Send
        res_s2 = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": sir_id,
            "SenderLineNumber": "3000773201",
            "SendMode": "template",
            "ReceptorsRaw": "09128887766",
            "TemplateIdOrName": "551100",
            "TemplateParametersRaw": "Code=77441\nUser=عارف",
        })
        assert res_s2["success"] is True and res_s2["results"][0]["referenceId"] == 92000202
        req_s2 = CAPTURED_REQUESTS[-1]
        assert req_s2["path"] == "/smsir/v1/send/verify"
        assert req_s2["json"]["templateId"] == 551100
        assert req_s2["json"]["parameters"] == [{"name": "Code", "value": "77441"}, {"name": "User", "value": "عارف"}]

        # Error code 102
        MOCK_FAIL_MODE["smsir"] = True
        res_s_err = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": sir_id,
            "SenderLineNumber": "3000773201",
            "SendMode": "simple",
            "ReceptorsRaw": "09128887766",
            "MessageBody": "تست خطا",
        })
        MOCK_FAIL_MODE["smsir"] = False
        assert res_s_err["success"] is False and "102" in res_s_err["results"][0]["message"]
        record_pass("T04", "ثبت و تست کامل SMS.ir (X-API-KEY، ارسال با خط انتخابی، Verify و Credit)", f"AccountId={sir_id}؛ هدر X-API-KEY و JSON مطابق نسخه ۱ رسمی تأیید شد.")

        # --- TEST 5: Create Melipayamak Classic REST Provider (2 lines) + SendSMS, BaseServiceNumber, Credit, Blacklist Error ---
        client.refresh_token("/Admin/SMS/Create")
        url_mc, _ = client.post_form("/Admin/SMS/Create", {
            "save-continue": "",
            "ProviderType": "Melipayamak",
            "OperatorName": "تست ملی‌پیامک کلاسیک",
            "IsEnabled": "true",
            "IsDefaultSMSAccount": "false",
            "SandboxMode": "false",
            "ProviderSettingsJson": json.dumps({
                "ApiMode": "ClassicRest",
                "Username": "daitech_user",
                "Password": "daitech_pass_secret",
                "BaseUrl": f"{mock_host}/melipayamak-classic",
                "DefaultBodyId": "154200",
                "IsFlash": "false",
                "TimeoutSeconds": "10",
            }),
            "SenderLinesJson": json.dumps([
                {"number": "5000400101", "label": "خط خدماتی ملی‌پیامک", "lineType": "service", "isDefault": True, "isActive": True},
                {"number": "5000400102", "label": "خط تبلیغاتی ملی‌پیامک", "lineType": "promotional", "isDefault": False, "isActive": True},
            ]),
        })
        mc_id = int(re.search(r"/Edit/(\d+)", url_mc).group(1))
        created_account_ids.append(mc_id)

        mc_credit = client.post_json(f"/Admin/SMS/CheckCredit?id={mc_id}")
        assert mc_credit["success"] is True and float(mc_credit["balance"]) == 1840.0
        assert CAPTURED_REQUESTS[-1]["json"]["username"] == "daitech_user"

        res_mc1 = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": mc_id,
            "SenderLineNumber": "5000400102",
            "SendMode": "simple",
            "ReceptorsRaw": "09351112233",
            "MessageBody": "پیامک از خط دوم ملی‌پیامک کلاسیک",
        })
        assert res_mc1["success"] is True and res_mc1["results"][0]["referenceId"] == 93000301
        req_mc1 = CAPTURED_REQUESTS[-1]
        assert req_mc1["path"] == "/melipayamak-classic/api/SendSMS/SendSMS"
        assert req_mc1["json"]["from"] == "5000400102" and req_mc1["json"]["isFlash"] is False

        res_mc2 = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": mc_id,
            "SenderLineNumber": "5000400101",
            "SendMode": "template",
            "ReceptorsRaw": "09351112233",
            "TemplateIdOrName": "154200",
            "TemplateParametersRaw": "علی;98765",
        })
        assert res_mc2["success"] is True and res_mc2["results"][0]["referenceId"] == 93000302
        req_mc2 = CAPTURED_REQUESTS[-1]
        assert req_mc2["path"] == "/melipayamak-classic/api/SendSMS/BaseServiceNumber"
        assert req_mc2["json"]["bodyId"] == 154200 and req_mc2["json"]["text"] == "علی;98765"

        # Blacklist code 35 translation
        MOCK_FAIL_MODE["melipayamak_classic"] = True
        res_mc_err = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": mc_id,
            "SenderLineNumber": "5000400101",
            "SendMode": "simple",
            "ReceptorsRaw": "09351112233",
            "MessageBody": "تست لیست سیاه",
        })
        MOCK_FAIL_MODE["melipayamak_classic"] = False
        assert res_mc_err["success"] is False and "لیست سیاه" in res_mc_err["results"][0]["message"]
        record_pass("T05", "ثبت و تست کامل ملی‌پیامک (نسخه REST کلاسیک: SendSMS، BaseServiceNumber، GetCredit و کد خطای ۳۵)", f"AccountId={mc_id}؛ ارسال با خط ۵۰۰۰۴۰۰۱۰۲ و خدماتی bodyId=154200 تأیید شد.")

        # --- TEST 6: Create Melipayamak Console API Provider + send/simple, send/shared, credit ---
        client.refresh_token("/Admin/SMS/Create")
        url_mcon, _ = client.post_form("/Admin/SMS/Create", {
            "save-continue": "",
            "ProviderType": "Melipayamak",
            "OperatorName": "تست ملی‌پیامک کنسول جدید",
            "IsEnabled": "true",
            "IsDefaultSMSAccount": "false",
            "SandboxMode": "false",
            "ProviderSettingsJson": json.dumps({
                "ApiMode": "ConsoleApi",
                "ApiToken": "MELI-CONSOLE-TOK-777",
                "BaseUrl": f"{mock_host}/melipayamak-console",
                "DefaultBodyId": "220100",
                "TimeoutSeconds": "10",
            }),
            "SenderLinesJson": json.dumps([
                {"number": "5000998877", "label": "خط کنسول ملی‌پیامک", "lineType": "service", "isDefault": True, "isActive": True},
            ]),
        })
        mcon_id = int(re.search(r"/Edit/(\d+)", url_mcon).group(1))
        created_account_ids.append(mcon_id)

        mcon_credit = client.post_json(f"/Admin/SMS/CheckCredit?id={mcon_id}")
        assert mcon_credit["success"] is True and float(mcon_credit["balance"]) == 3120.0

        res_mcon1 = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": mcon_id,
            "SenderLineNumber": "5000998877",
            "SendMode": "simple",
            "ReceptorsRaw": "09125554433",
            "MessageBody": "تست کنسول جدید ملی‌پیامک",
        })
        assert res_mcon1["success"] is True and res_mcon1["results"][0]["referenceId"] == 94000401
        assert CAPTURED_REQUESTS[-1]["path"] == "/melipayamak-console/api/send/simple/MELI-CONSOLE-TOK-777"
        assert CAPTURED_REQUESTS[-1]["json"]["from"] == "5000998877"

        res_mcon2 = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": mcon_id,
            "SenderLineNumber": "5000998877",
            "SendMode": "template",
            "ReceptorsRaw": "09125554433",
            "TemplateIdOrName": "220100",
            "TemplateParametersRaw": "سارا;55443",
        })
        assert res_mcon2["success"] is True and res_mcon2["results"][0]["referenceId"] == 94000402
        assert CAPTURED_REQUESTS[-1]["path"] == "/melipayamak-console/api/send/shared/MELI-CONSOLE-TOK-777"
        assert CAPTURED_REQUESTS[-1]["json"]["args"] == ["سارا", "55443"]
        record_pass("T06", "ثبت و تست کامل ملی‌پیامک (نسخه کنسول جدید: send/simple، send/shared و credit)", f"AccountId={mcon_id}؛ توکن مسیر و آرایه args تأیید شد.")

        # --- TEST 7: Sandbox Mode (Zero external HTTP call) + Multi-recipient mixed valid/invalid + Queue-Only ---
        client.refresh_token("/Admin/SMS/Create")
        url_sb, _ = client.post_form("/Admin/SMS/Create", {
            "save-continue": "",
            "ProviderType": "Kavenegar",
            "OperatorName": "کاوه‌نگار آزمایشی (Sandbox)",
            "IsEnabled": "true",
            "SandboxMode": "true",
            "ProviderSettingsJson": json.dumps({"ApiKey": "SANDBOX-KEY", "BaseUrl": f"{mock_host}/kavenegar"}),
            "SenderLinesJson": json.dumps([
                {"number": "10001122", "label": "خط سندباکس", "lineType": "service", "isDefault": True, "isActive": True},
            ]),
        })
        sb_id = int(re.search(r"/Edit/(\d+)", url_sb).group(1))
        created_account_ids.append(sb_id)

        req_count_before = len(CAPTURED_REQUESTS)
        res_sb = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": sb_id,
            "SenderLineNumber": "10001122",
            "SendMode": "simple",
            "ReceptorsRaw": "09121112233\n12345_bad_phone",
            "MessageBody": "تست سندباکس بدون تماس خارجی",
        })
        assert len(CAPTURED_REQUESTS) == req_count_before, "Sandbox mode must NOT send external HTTP request!"
        assert res_sb["succeeded"] == 1 and res_sb["failed"] == 1 and res_sb["sandboxMode"] is True

        # Queue-only mode test
        res_q = client.post_json("/Admin/SMS/SendAjax", {
            "SmsAccountId": sir_id,
            "SenderLineNumber": "3000773202",
            "SendMode": "simple",
            "ReceptorsRaw": "09129998877",
            "MessageBody": "تست ثبت در صف پیامک",
            "QueueOnly": True,
        })
        assert res_q["success"] is True and res_q["queued"] == 1
        q_from = db_scalar(f'SELECT "From" FROM "QueuedSMS" WHERE "Id" = {int(res_q["results"][0]["referenceId"])}')
        assert q_from == "3000773202", f"QueuedSMS.From must store selected sender line '3000773202', got '{q_from}'"
        record_pass("T07", "حالت آزمایشی (Sandbox)، ارسال گروهی مختلط (شماره سالم و نامعتبر) و ثبت در صف با خط انتخابی", "در Sandbox هیچ درخواست خارجی ارسال نشد و در حالت صف، شماره خط ۳۰۰۰۷۷۳۲۰۲ دقیقاً ثبت گردید.")

        # --- TEST 8: SMSTemplate Provider + Specific Sender Line Override ---
        client.refresh_token("/Admin/SMSTemplate/Create")
        url_tpl, _ = client.post_form("/Admin/SMSTemplate/Create", {
            "save-continue": "",
            "Name": "Test.MultiLine.Template",
            "Body": "سلام %Customer.FullName% — تست قالب چندخطی",
            "SMSAccountId": str(kav_id),
            "SenderLineNumber": "2000500666",
            "IsActive": "true",
        })
        tpl_id = int(re.search(r"/Edit/(\d+)", url_tpl).group(1))
        created_template_ids.append(tpl_id)
        tpl_edit_html = client.refresh_token(f"/Admin/SMSTemplate/Edit/{tpl_id}")
        assert "2000500666" in tpl_edit_html and "SenderLineNumber" in tpl_edit_html
        record_pass("T08", "انتخاب ارائه‌دهنده و خط اختصاصی در قالب پیامک (SMSTemplate)", f"TemplateId={tpl_id} با خط ۲۰۰۰۵۰۰۶۶۶ ذخیره و بازیابی شد.")

        # --- TEST 9: GetProvidersWithLines & /Admin/SMS/Send HTML Page ---
        all_prov = client.get_json("/Admin/SMS/GetProvidersWithLines")
        assert len(all_prov) >= 5, f"Expected at least 5 created providers, got {len(all_prov)}"
        send_html = html_lib.unescape(client.refresh_token("/Admin/SMS/Send"))
        assert "send-sms-provider" in send_html and "send-sms-line" in send_html and "تست کاوه‌نگار دای‌تک" in send_html
        record_pass("T09", "بارگذاری صفحه مرکز ارسال پیامک (/Admin/SMS/Send) و API لیست ارائه‌دهندگان و خطوط", f"تمامی {len(all_prov)} ارائه‌دهنده با خطوط فعال خود در صفحه ارسال بارگذاری شدند.")

        print("\n=== ALL 9 E2E INTEGRATION TEST SUITES PASSED 100% ===")

    finally:
        httpd.shutdown()
        # Clean up ALL temporary test rows so PostgreSQL remains spotless
        if created_template_ids:
            ids_csv = ",".join(str(x) for x in created_template_ids)
            db_scalar(f'DELETE FROM "SMSTemplate" WHERE "Id" IN ({ids_csv});')
            for tid in created_template_ids:
                db_scalar(f'DELETE FROM "Setting" WHERE lower("Name") = \'daitech.sms.template.senderline.{tid}\';')
        if created_account_ids:
            ids_csv = ",".join(str(x) for x in created_account_ids)
            db_scalar(f'DELETE FROM "SMSAccount" WHERE "Id" IN ({ids_csv});')
            for aid in created_account_ids:
                db_scalar(f'DELETE FROM "Setting" WHERE lower("Name") = \'daitech.sms.provider.{aid}\';')
        db_scalar(f'DELETE FROM "QueuedSMS" WHERE "Id" > {initial_max_queued_id};')
        db_scalar('UPDATE "Setting" SET "Value" = \'0\' WHERE lower("Name") = \'smsaccountsettings.defaultsmsaccountid\';')
        print("[CLEANUP] All temporary test SMS accounts, templates, settings, and queued SMS records removed cleanly.")


if __name__ == "__main__":
    main()
