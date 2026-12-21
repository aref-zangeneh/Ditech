# 🚀 راهنمای راه‌اندازی سریع پروژه دای‌تک (DaiTech)

این راهنما برای کسی است که پروژه را از گیت‌هاب می‌گیرد و می‌خواهد آن را **فقط با Docker و یک دستور** روی لپ‌تاپ خودش اجرا کند.
نیازی به نصب .NET، Node.js یا PostgreSQL نیست؛ همه‌چیز داخل Docker اجرا می‌شود.

> ✅ این مراحل روی یک کلون کاملاً تمیز از گیت‌هاب تست شده‌اند: بیلد اول حدود **۳ دقیقه** طول کشید و همه سرویس‌ها سالم بالا آمدند.

---

## ۱) پیش‌نیازها (فقط دو چیز)

| ابزار | توضیح |
|---|---|
| **Docker Desktop** | از [docker.com/products/docker-desktop](https://www.docker.com/products/docker-desktop/) نصب کنید (مک / ویندوز / لینوکس). نسخه جدید شامل `docker compose` است. |
| **Git** | از [git-scm.com](https://git-scm.com/downloads) نصب کنید. |

**منابع پیشنهادی:** حداقل ۸ گیگابایت RAM و ۱۰ گیگابایت فضای خالی. در Docker Desktop حداقل ۴ گیگابایت RAM اختصاص دهید (`Settings ← Resources`).

بعد از نصب، **Docker Desktop را باز کنید** و صبر کنید آیکن نهنگ سبز/ثابت شود (یعنی Docker روشن است).

بررسی نصب:

```bash
docker --version
docker compose version
git --version
```

---

## ۲) دریافت پروژه و اجرا (۳ دستور)

```bash
git clone https://github.com/aref-zangeneh/Ditech.git
cd Ditech
cp .env.example .env
docker compose up -d --build
```

> 🪟 **ویندوز (PowerShell):** به‌جای `cp .env.example .env` بنویسید: `copy .env.example .env`

- مرحله `cp .env.example .env` **حتماً لازم است.** فایل `.env` عمداً داخل گیت نیست (چون رمزها در آن است) و بدون آن، رمز دیتابیس خالی می‌ماند.
- اولین اجرا حدود ۳ تا ۱۰ دقیقه طول می‌کشد (دانلود ایمیج‌ها و بیلد). اجراهای بعدی بسیار سریع‌اند (چند ثانیه).
- دیتابیس و جدول‌ها و اطلاعات اولیه (محصولات، دسته‌بندی‌ها، کاربر ادمین) **خودکار** در اولین اجرا ساخته می‌شوند.

### بررسی اینکه همه‌چیز بالا آمده

```bash
docker compose ps
```

باید ۵ سرویس `Up` باشند و `db`، `backend` و `admin` عبارت `(healthy)` داشته باشند.

---

## ۳) آدرس‌ها و ورودها

| بخش | آدرس | توضیح |
|---|---|---|
| 🛍️ **فروشگاه (سایت)** | http://localhost:3000 | سایت مشتریان |
| 🛠️ **پنل مدیریت** | http://localhost:5002/Admin | مدیریت سفارش، محصول، پرداخت، محتوا و... |
| ⚙️ **API بک‌اند** | http://localhost:5001/api/health | بررسی سلامت سرور |
| 🗄️ **مدیریت دیتابیس (Adminer)** | http://localhost:8081 | مشاهده و ویرایش جدول‌ها |

**ورود به پنل مدیریت:**

- ایمیل: `admin@daitech.ir`
- رمز: `Daitech@Admin2026!`

**ورود به Adminer (دیتابیس):**

- System: `PostgreSQL`
- Server: `db`
- Username: `postgres`
- Password: `Daitech@Strong2026!`
- Database: `SiteGeek`

> 🔐 این رمزها فقط برای توسعه‌ی لوکال‌اند. برای سرور واقعی حتماً داخل فایل `.env` تغییرشان دهید.

---

## ۴) دستورهای روزمره

```bash
docker compose up -d              # روشن کردن همه سرویس‌ها
docker compose stop               # خاموش کردن (داده‌ها حفظ می‌شوند)
docker compose down               # حذف کانتینرها (داده‌ها حفظ می‌شوند)
docker compose ps                 # وضعیت سرویس‌ها
docker compose logs -f backend    # لاگ زنده بک‌اند (یا admin / frontend / db)
docker compose restart admin      # ری‌استارت فقط یک سرویس
```

### بعد از تغییر در کد

کد داخل ایمیج Docker بیلد می‌شود؛ پس بعد از تغییر باید دوباره بیلد کنید:

```bash
docker compose up -d --build backend     # فقط بک‌اند (API)
docker compose up -d --build admin       # فقط پنل مدیریت
docker compose up -d --build frontend    # فقط سایت
docker compose up -d --build             # همه
```

### گرفتن آخرین تغییرات تیم

```bash
git pull
docker compose up -d --build
```

### ریست کامل (⚠️ همه‌ی دیتابیس پاک می‌شود)

```bash
docker compose down -v
docker compose up -d --build
```

`-v` یعنی حجم‌های داده (دیتابیس) هم پاک شوند. فقط وقتی می‌خواهید از صفر شروع کنید از آن استفاده کنید.

---

## ۵) تغییر پورت‌ها (اگر پورتی اشغال بود)

اگر خطای `port is already allocated` گرفتید، در فایل `.env` پورت را عوض کنید و دوباره اجرا کنید:

```env
FRONTEND_PORT=3000
BACKEND_PORT=5001
ADMIN_PORT=5002
```

سپس: `docker compose up -d`

> اگر `FRONTEND_PORT` را تغییر دادید، مقدار `CORS_ALLOWED_ORIGINS` را هم همان آدرس جدید بگذارید (مثلاً `http://localhost:3100`).

---

## ۶) آشنایی سریع با ساختار پروژه

```text
Ditech/
├── Back-End/SiteGeek/          # بک‌اند .NET: API + پنل مدیریت
│   └── src/
│       ├── 6.API/              # API فروشگاه (آدرس‌های /api/...)
│       └── 7.Presentation/     # پنل مدیریت (/Admin)
├── Front-End/Daitech/          # سایت Next.js (فارسی / راست‌چین)
├── docker/                     # اسکریپت اولیه دیتابیس
├── docker-compose.yml          # تعریف همه سرویس‌ها
├── .env.example                # نمونه تنظیمات (کپی کنید به .env)
└── PROJECT_CHANGELOG.md        # تاریخچه کارهای انجام‌شده
```

**۵ سرویس Docker:** `db` (PostgreSQL) ← `backend` (API) ← `admin` (پنل) ← `frontend` (سایت) + `adminer` (ابزار دیتابیس).

---

## ۷) واحد پول و قیمت‌ها

- قیمت‌ها در **سایت به تومان** نمایش داده می‌شوند (با جداکننده سه‌رقمی).
- هنگام اتصال به **درگاه پرداخت** مبلغ به **ریال (×۱۰)** ارسال می‌شود.
- درگاه پیش‌فرض، **درگاه سندباکس (تست)** است؛ هیچ پول واقعی کسر نمی‌شود. مدیریت درگاه‌ها: `پنل ادمین ← روش‌های پرداخت` (`/Admin/Payment/Methods`).

---

## ۸) تست یک خرید کامل (برای اطمینان از سالم بودن)

1. به http://localhost:3000 بروید، یک محصول را به سبد اضافه کنید.
2. ثبت‌نام/ورود کنید، آدرس اضافه کنید و تا مرحله پرداخت بروید.
3. **«درگاه بانکی تست (سندباکس)»** را انتخاب کنید و پرداخت را تکمیل کنید.
4. در پنل ادمین، `سفارشات` (`/Admin/Order/List`) را باز کنید؛ سفارش با وضعیت **«پرداخت شده - (شماره تراکنش)»** دیده می‌شود.

---

## ۹) عیب‌یابی (مشکلات رایج)

| مشکل | راه‌حل |
|---|---|
| `Cannot connect to the Docker daemon` | Docker Desktop را باز کنید و صبر کنید کامل روشن شود. |
| `port is already allocated` | پورت را در `.env` عوض کنید (بخش ۵) یا برنامه‌ای که آن پورت را گرفته ببندید. |
| سایت باز می‌شود ولی محصولی نیست / خطای API | ۳۰ ثانیه صبر کنید (بک‌اند هنوز آماده نشده)؛ بعد `docker compose ps` و `docker compose logs backend` را ببینید. |
| `backend` هیچ‌وقت `healthy` نمی‌شود | `docker compose logs backend --tail 80` را ببینید. اگر خطای دیتابیس بود: `docker compose down -v` و دوباره `up -d --build`. |
| رمز دیتابیس خالی / خطای اتصال | مطمئن شوید فایل `.env` را از `.env.example` کپی کرده‌اید. |
| بیلد خیلی کند است | طبیعی است؛ بار اول زمان‌بر است. RAM داکر را به ۴ تا ۶ گیگابایت برسانید. |
| تغییر کدم دیده نمی‌شود | حتماً `docker compose up -d --build <نام سرویس>` بزنید (بخش ۴). |
| پنل ادمین ظاهر قدیمی دارد | مرورگر را `Cmd/Ctrl + Shift + R` کنید (پاک کردن کش). |

---

## ۱۰) نکات مهم برای همکاری تیمی

- هیچ‌وقت فایل `.env` را روی گیت نگذارید (به‌صورت خودکار نادیده گرفته می‌شود).
- قبل از شروع کار: `git pull`.
- برای هر ویژگی جدید یک برنچ بسازید: `git checkout -b نام-برنچ`.
- بعد از هر تغییر مهم، توضیح کوتاهش را در `PROJECT_CHANGELOG.md` بنویسید.
- هر ویژگی جدید باید **تست خودکار** داشته باشد؛ تست‌های موجود در `Back-End/SiteGeek/tests/integration/` هستند و با `python3 <نام فایل>.py` اجرا می‌شوند (پس از بالا آمدن Docker).

---

موفق باشید! 🎯
