# گزارش جامع تغییرات و پیشرفت پروژه دای‌تک (Daitech-Proj)

این سند گزارش کامل تمام کارهای انجام‌شده روی پروژه **DaiTech** (بک‌اند `.NET / SiteGeek`، پنل ادمین `MVC/Razor`، دیتابیس `PostgreSQL 17` و فرانت‌اند `Next.js 15`) است و پس از هر تغییر جدید به‌روزرسانی می‌شود.

---

## معماری و سرویس‌های اجرایی (Docker)
کل پروژه در قالب ۴ کانتینر مجزا روی شبکه `daitech-net` از طریق `docker-compose.yml` اجرا می‌شود:
- **`daitech-db` (`postgres:17-alpine`)**: دیتابیس `SiteGeek` با افزونه `citext` (`docker/postgres/init-citext.sql`).
- **`daitech-backend` (`.NET` REST API — پورت `5001`)**: سرویس API فروشگاه (`Back-End/SiteGeek/Dockerfile`) با سلامت `/health`.
- **`daitech-admin` (پنل مدیریت — پورت `5002`)**: پنل ادمین SiteGeek (`Back-End/SiteGeek/Dockerfile.admin`) با ورود مدیر (`admin@daitech.ir` / `Daitech@Admin2026!`) و ریدایرکت `/` ← `/Admin`.
- **`daitech-frontend` (`Next.js 15` — پورت `3000`)**: وب‌سایت فروشگاه (`Front-End/Daitech/Dockerfile`) با پراکسی `/api/:path*` ← `http://backend:8080/api/:path*`.

---

## فهرست کارهای انجام‌شده (به ترتیب زمانی)

### ۱. داکرایز کامل، سازگاری PostgreSQL و رفع خطاهای پایه
- رفع خطاهای کامپایل و ساخت فرانت‌اند در لینوکس (حساسیت حروف بزرگ/کوچک در `RadioCheckBox` و `YekanBakhFaNum`، حذف `_app.js` معیوب، بارگذاری کلاینتی `LeafletMapClient.js`).
- رفع خطاهای کامپایل بک‌اند و سازگاری کامل با PostgreSQL (`FluentMigrator` generator `"PostgreSQL"`، جایگزینی `NVARCHAR(MAX)` در `CarouselBuilder.cs`، فعال‌سازی `Npgsql.EnableLegacyTimestampBehavior`، اصلاح `FluentMigratorMetadataReader.cs` و `PostgreSqlDataProvider.BulkInsertEntitiesAsync`).
- رفع حلقه ریدایرکت ورود ادمین با Seed کامل ۸۰ مجوز `StandardPermissionProvider` و ۸۷ نگاشت نقش.
- اصلاح کشف `FluentValidation` در `ServiceCollectionExtensions.cs`، رفع باگ جمع‌شدن فیلدهای اجباری در CSS ادمین، رفع باگ کش `LanguageService.cs`، افزودن ستون جاافتاده `CreatedOnUtc` به `RewardPointsHistory` (رفع خطای DataTables در `/Admin/Customer/Edit`) و ریدایرکت صفحه اصلی پورت `5002` به `/Admin`.

### ۲. فارسی‌سازی کامل پنل ادمین (۶,۴۴۶ کلید ترجمه)
- ترجمه کامل و وارد کردن **۶,۴۴۶** ردیف `LocaleStringResource` برای زبان فارسی (`LanguageId = 3`) در دیتابیس و ذخیره فایل بکاپ در `Back-End/SiteGeek/src/7.Presentation/Presentation/App_Data/Localization/fa-IR.sitegeekres.xml`.
- تکمیل کلیدهای جاافتاده فارسی در بخش محصولات، موجودی، مشخصات فنی و ترکیبات ویژگی.

### ۳. اتصال دسته‌بندی‌ها (Categories) به پنل ادمین
- پیاده‌سازی اندپوینت درختی `GET /api/categories` در `ProductsController.cs` (شامل شمارش محصولات و ساختار والد/فرزند).
- اتصال مگامنو «دسته‌بندی محصولات» در هدر (`components/menuNavbar/productCategory.js`)، فیلتر دسته‌بندی در سایدبار فروشگاه (`CategoryFilterAccordion.jsx`، `CategoryTags.js`) و صفحه `/store`.

### ۴. بازطراحی و اتصال کامل صفحه جزئیات محصول (`/store/[id]`) مطابق فیگما
- پیاده‌سازی صفحه محصول مطابق فایل فیگما (`Daitech-UIX--Copy-`، فریم `553:924`) در `Front-End/Daitech/src/app/store/[id]/page.js`.
- اتصال **لیست علاقه‌مندی‌ها** (`GET /api/wishlist`، `POST /api/wishlist/toggle/{id}` و تب علاقه‌مندی‌ها در `/profile`).
- اتصال **دیدگاه‌های کاربران و امتیازدهی** (`GET/POST /api/products/{id}/reviews`، `POST .../helpful`).
- اتصال **تصاویر محصول** (`GET /api/pictures/{id}`), **محصولات مرتبط** و کنترل‌های ادمین (`disableBuyButton`، `disableWishlistButton`، `callForPrice`، `allowCustomerReviews`، `warrantyTitle`).

### ۵. مدیریت موجودی، مشخصات فنی (`Specification Attributes`) و تنوع/رنگ محصولات (`Product Attributes & Combinations`)
- فعال‌سازی مدیریت موجودی (`ManageStock` روی محصولات ۱ تا ۷ و `ManageStockByAttributes` روی محصول ۸).
- بررسی و تأیید صفحات `SpecificationAttribute` و `ProductAttribute` در پنل ادمین بدون هیچ خطای DataTables/Ajax.
- ارتقای `GET /api/products/{id}` و `POST /api/cart/items` برای پشتیبانی کامل از **تنوع‌های محصول با قیمت، قیمت قبلی، کد کالا (SKU) و موجودی مجزا** (مثلاً رنگ آبی ۱۱۲ میلیون / ۵ عدد و رنگ قرمز ۱۱۷ میلیون / ۳ عدد روی محصول #8).
- پیاده‌سازی انتخابگر رنگ/تنوع زنده در `/store/[id]` با به‌روزرسانی آنی قیمت، تخفیف، موجودی و SKU و ثبت دقیق تنوع در سبد خرید.

### ۶. موتور جستجوی جامع در کل اطلاعات محصولات
- ارتقای `GET /api/products?q=...` در `ProductsController.cs` برای جستجو در **تمام فیلدهای محصول**: عنوان، توضیحات، SKU (و شکل بدون خط‌تیره)، برندها، دسته‌بندی‌ها و والدها، گارانتی، مشخصات فنی، ویژگی‌ها/رنگ‌ها، SKU ترکیبات و تگ‌ها + نرمال‌سازی `ي/ك` عربی، ارقام فارسی/انگلیسی و جستجوی چندکلمه‌ای با رتبه‌بندی مرتبط‌ترین نتیجه.
- اتصال نوار جستجوی زنده (Debounced) در هدر دسکتاپ و موبایل (`layout/Navbar.js`) و همگام‌سازی پارامتر `?q=` با بنر جستجو در `/store`.

### ۷. سیستم کامل ورود، ثبت‌نام، پروفایل کاربری و خروج
- ساخت `AuthTokenHelper.cs` (توکن JWT با امضای `HMAC-SHA256`) و `AuthController.cs` (`/api/auth/register`، `/api/auth/login`، `/api/auth/me`، `/api/auth/profile`، `/api/auth/logout`) متصل به `Customer`، `CustomerPassword` (هش `SHA512 + Salt` بومی SiteGeek) و نقش `Registered`.
- انتقال خودکار سبد خرید و علاقه‌مندی‌های مهمان (`X-Guest-Id`) به حساب کاربری هنگام ورود یا ثبت‌نام.
- ساخت صفحه `/login` (دو تب ورود و ثبت‌نام)، هوک `useAuth.js`، به‌روزرسانی هدر (`Navbar.js` و `profileMenu.js`) و اتصال کامل `/profile` (اطلاعات حقیقی/حقوقی و خروج).

### ۸. اتصال کامل بخش برندها (Brands)
- ارتقای `GET /api/brands` (شمارش محصولات و رزولوشن لوگو از `PictureId` یا تصاویر محلی) و فیلتر چندبرنده در `GET /api/products?brand=...`.
- ساخت هوک `useBrands.js`، منوی کشویی `برندها` در هدر (`brandMenu.js`)، اسلایدر داینامیک برندها در صفحه اصلی (`Brands.js`)، فیلتر برند در سایدبار `/store` (`BrandFilterAccordion.jsx`)، صفحه اختصاصی `/brands` و کلیکی شدن تگ برند در صفحه محصول.

### ۹. فرآیند کامل خرید (`/cart`) مطابق فیگما + باشگاه مشتریان، کارت هدیه، کد تخفیف و پنل ادمین
- ساخت `CheckoutController.cs` شامل مدیریت آدرس‌ها (`/api/addresses`)، روش‌های ارسال (`/api/checkout/shipping-methods`)، اعتبارسنجی کد تخفیف (`/api/checkout/validate-coupon` — جدول `Discount`)، اعتبارسنجی کارت هدیه (`/api/checkout/validate-giftcard` — جداول `GiftCard` و `GiftCardUsageHistory`)، اطلاعات باشگاه مشتریان/Upsell/پیشنهادی (`/api/checkout/extras` — جداول `RewardPointsHistory` و `CrossSellProduct`)، ثبت سفارش واقعی (`/api/checkout/orders` — جداول `Order` و `OrderItem` با کسر خودکار موجودی انبار و واریز امتیاز پاداش) و تاریخچه سفارشات (`/api/orders`).
- اتصال زنده سبد خرید در هدر (`Navbar.js` با بج تعداد کالا + `cartMenu.js`).
- بازطراحی کامل `/cart` مطابق فیگما در ۴ مرحله (سبد خرید با علاقه‌مندی روی آیتم، باکس باشگاه مشتریان، Upsell و محصولات پیشنهادی ← اطلاعات ارسال و خریدار ← پرداخت با درگاه‌های به‌پرداخت ملت/سامان کیش/کیف پول/اسنپ‌پی، کد تخفیف و کارت هدیه و خلاصه سفارش ← رسید سفارش) + تب‌های `تاریخچه سفارشات` و `آدرس‌ها` در `/profile`.

### ۱۰. تفکیک کامل `BillTo` (صورت‌حساب) و `ShipTo` (تحویل‌گیرنده)
- جداسازی کامل `BillingAddressId` (**BillTo**) و `ShippingAddressId` (**ShipTo**) در `CheckoutController.cs` (ثبت دو آدرس مستقل در `Order` و بازگرداندن هر دو در پاسخ سفارش و `GET /api/orders`).
- افزودن چک‌باکس و انتخابگر/فرم مجزای آدرس صورت‌حساب در مرحله ۲ صفحه `/cart` و نمایش دو کارت جداگانه `Ship To` و `Bill To` در مرحله پرداخت، رسید سفارش و تاریخچه سفارشات (`/profile?tab=orders`).

### ۱۱. صفحه اصلی — بخش «دنبال چی می‌گردی؟» مطابق فیگما و متصل به بک‌اند
- افزودن پارامتر `homepageOnly=true` و فیلد `image` به `GET /api/categories` در `ProductsController.cs` (اولویت با تصویر آپلودشده در پنل ادمین `PictureId` + تصاویر برش‌خورده تمیز به‌عنوان پیش‌فرض).
- افزودن ۴ دسته‌بندی تکمیلی فیگما (`پروژکتور آموزشی`، `بورد هوشمند`، `پرده نمایش`، `لوازم جانبی`) با `ShowOnHomepage = true` در جدول `Category`.
- بازنویسی کامل `Front-End/Daitech/components/categorySlider/categorySlider.js` مطابق طراحی فیگما (کارت‌های داینامیک سفید با هاور نارنجی `#F57313` و متن سفید، شمارش کالا، دکمه‌های ناوبری و لینک مستقیم به `/store?category=...`).

### ۱۲. صفحه اصلی — بخش «از تخفیف‌ها جا نمون!» (جشنواره‌ها و تخفیف‌های شگفت‌انگیز)
- افزودن اندپوینت `GET /api/offers` (و `/api/products/offers`) در `ProductsController.cs` متصل به جشنواره‌های فعال صفحه اصلی (`Festival` + `FestivalItem` با زمان پایان واقعی `EndDate`) و محصولات تخفیف‌دار مستقیم (`OldPrice > Price`) همراه با ۴ مشخصه کلیدی (`SpecificationAttribute`) هر محصول.
- افزودن فیلتر `onlyDiscounted=true` به `GET /api/products` و اتصال دکمه‌های «مشاهده بیشتر» و «تخفیف‌های شگفت‌انگیز» در هدر به `/store?discounted=true`.
- ثبت جشنواره فعال تست (`جشنواره تخفیف‌های شگفت‌انگیز دای‌تک` با ۴ محصول) در جداول `Festival` و `FestivalItem` (قابل مدیریت در پنل ادمین ← `/Admin/Festival/List`).
- بازطراحی کامل `discountCard.js` و `discountSlider.js` مطابق فیگما (`369:2717`): بج نارنجی `% تخفیف`، شمارش معکوس زنده (ثانیه‌شمار واقعی از دیتابیس)، تگ دسته‌بندی، قیمت قبلی و قیمت تخفیف‌خورده، ۴ مشخصه فنی پایین کارت و نمایش کامل دسکتاپ و موبایل.

### ۱۳. اصلاح دقیق استایل، اندازه‌گیری آیکون‌ها و هم‌ترازی مطابق فیگما
- حذف قانون مشکل‌ساز `.discountSwiper/.categorySwiper/.brandsSwiper .swiper-slide img { width: 100%; height: 100%; }` در `globals.css` که باعث بزرگ‌شدن غیرعادی آیکون‌های ساعت و مشخصات کارت تخفیف می‌شد (بازگشت دقیق به `15×15px` و `20×20px`).
- اصلاح چیدمان هدر (`Navbar.js`) و بخش برندها (`Brands.js`) با کانتینر یکپارچه `max-w-[1340px] mx-auto px-4` (رفع کامل هم‌پوشانی «سایر» و «پشتیبانی و مشاوره خرید»).
- ظریف‌سازی کارت‌های «دنبال چی می‌گردی؟» (`categorySlider.js`)، «از تخفیف‌ها جا نمون!» (`discountCard.js`) و بنر فیلتر `/store` مطابق فیگما.

### ۱۴. صفحه اصلی — بخش «با توجه به نیازت انتخاب کن!» مطابق فیگما و متصل به فیلترهای واقعی فروشگاه
- بازنویسی کامل `components/projectorCategory/projector.js` مطابق طراحی فیگما (`361:171`) در کانتینر یکپارچه `max-w-[1340px]`:
  - ۴ کارت انتخابی بالا (`پروژکتور براساس کاربرد`، `براساس نوع`، `براساس قیمت`، `براساس رزلوشن`) با آیکون داخل دایره `#FFF3EB`، حالت هاور `#FFF3EB` و حالت فعال نارنجی `#F57313` همراه با فلش پایین.
  - رفع باگ ناپدید شدن زیرآیتم‌ها هنگام حرکت ماوس به سمت پایین (`activeIndex` پایدار).
  - اتصال هر ۲۰ زیرگزینه به فیلترهای واقعی `/store` (`?category=...`، `?q=...`، `?min_price=...&max_price=...`، `?brand=...`، `?discounted=true`).
- افزودن خواندن پارامترهای `min_price` و `max_price` از URL در `src/app/store/page.js`.

### ۱۵. بهینه‌سازی کامل ریسپانسیو موبایل (`390×844`) و تبلت (`768×1024`)
- پیاده‌سازی **منوی کشویی (Drawer) موبایل و تبلت** در `layout/Navbar.js` (متصل به دکمه همبرگری با لیست زنده دسته‌بندی‌ها، برندها، تخفیف‌ها، سبد خرید با بج تعداد کالا و ورود/پروفایل).
- رفع تداخل و بریدگی کارت‌های محصول در موبایل و تبلت با حذف `min-w-[255px]` ثابت در `ProductCard.js` و اصلاح گرید `ProductGrid.js` (`grid-cols-1 sm:grid-cols-2 lg:grid-cols-3`).
- افزودن `flex-wrap` به `SortTabs.jsx` و دکمه باز/بسته‌شدن فیلترها (`فیلترهای جستجو`) در `/store` برای موبایل و تبلت تا محصولات بلافاصله دیده شوند.
- بهبود تعداد اسلایدهای تبلت در اسلایدر برندها (`Brands.js`).


### ۱۶. بخش «جدیدترین محصولات» در صفحه اصلی (مطابق فیگما + اتصال زنده به بک‌اند + ریسپانسیو کامل)
- اتصال کامل [productSlider.js](Front-End/Daitech/components/productSlider/productSlider.js) به API زنده `GET /api/products?sort=latest&page=1&pageSize=10` (مرتب‌شده بر اساس `CreatedOnUtc` از دیتابیس) با مدیریت ایمن حالت‌های Loading (اسکلتون)، خطا و لیست خالی بدون کرش یا خطای کنسول.
- بازطراحی کامل [productCard.js](Front-End/Daitech/components/productCard/productCard.js) مطابق فیگما دسکتاپ (`350:2459`) و موبایل (`972:8284`): بج نارنجی درصد تخفیف (`۴۸×۴۸` دسکتاپ / `۳۶×۳۶` موبایل)، بج امتیاز ستاره‌دار در هاور، قیمت خط‌خورده + قیمت نهایی با ارقام فارسی، دکمه هاور «مشاهده و خرید»، مدیریت ایمن `isOutOfStock` و `callForPrice`، fallback خودکار تصویر در صورت خطا و لینک مستقیم به `/store/[id]`.
- پیاده‌سازی ریسپانسیو دقیق: در دسکتاپ بنر ثابت `تازه‌های دای‌تک` (`255×360`) کنار اسلایدر ۳/۴ کارته با دکمه‌های ناوبری و کانتینر یکپارچه `max-w-[1340px]`؛ در موبایل و تبلت اسلایدر افقی `slidesPerView="auto"` با بنر `174×271` به‌عنوان اسلاید اول کنار کارت‌های `174×271` (تبلت `195×271`) بدون سرریز افقی.
- اصلاح قواعد `.productSwiper` در [globals.css](Front-End/Daitech/src/app/globals.css)، افزودن پشتیبانی اختیاری `pageSize` در [useProducts.js](Front-End/Daitech/src/hooks/useProducts.js) و همگام‌سازی پارامتر `?sort=` در [store/page.js](Front-End/Daitech/src/app/store/page.js) برای لینک «مشاهده بیشتر» (`/store?sort=latest`).


### ۱۷. اصلاح چیدمان و ترازبندی بخش «برندهای معتبر» مطابق فیگما (دسکتاپ `356:4324` و موبایل `972:8641`)
- بازطراحی [Brands.js](Front-End/Daitech/components/brands/Brands.js) متصل به `GET /api/brands`: رفع باگ نبود `w-full` روی کارت‌های برند (که باعث باریک شدن کارت‌ها درون اسلایدهای Swiper می‌شد) و تنظیم دقیق ابعاد افقی کارت‌ها مطابق فیگما (`h-[141px]` با `rounded-[18px]` در دسکتاپ و `160×88` با `rounded-[12px]` در موبایل/تبلت).
- ترازبندی دقیق دکمه‌های قبلی/بعدی در دو طرف اسلایدر دسکتاپ (`flex items-center gap-4`) بدون بیرون‌زدگی از صفحه، یکپارچه‌سازی هدر بخش با مربع نارنجی و دکمه «مشاهده همه» (`/brands`)، افزودن اسکلتون بارگذاری و fallback ایمن تصویر در صورت خطا.


### ۱۸. اصلاح بخش «نمی‌دونی کدوم پروژکتور برات مناسبه؟» مطابق فیگما (دسکتاپ `361:107` و موبایل `973:8836`)
- بازطراحی بخش مشاوره تلفنی در [page.js](Front-End/Daitech/src/app/page.js) با کانتینر یکپارچه `max-w-[1340px] mx-auto px-4` (حذف `mx-[277px]` ثابت) برای هم‌ترازی کامل با سایر بخش‌های صفحه اصلی در دسکتاپ، تبلت و موبایل.
- تنظیم دقیق ابعاد، فونت، فاصله‌گذاری و ترازبندی چپ/راست ردیف پایین موبایل مطابق فیگما، و تبدیل دکمه تماس به لینک فعال `<a href="tel:02191314014">` با نمایش صحیح شماره (`dir="ltr"` و ارقام فارسی `faNum`).


### ۱۹. اتصال کامل بخش «ویدیو پروژکتورهای اقتصادی» و «مناسب فیلم و سریال» به بک‌اند و پنل ادمین
- افزودن پشتیبانی فیلتر بر اساس برچسب محصول (`GET /api/products?tag=...`) در [ProductsController.cs](Back-End/SiteGeek/src/6.API/API/Controllers/ProductsController.cs) متصل به جداول استاندارد `ProductTag` و `Product_ProductTag_Mapping` (قابل مدیریت مستقیم از **پنل ادمین ← کاتالوگ ← برچسب‌های محصول** و فیلد **برچسب‌های محصول** در صفحه ویرایش هر محصول).
- سید کردن برچسب‌های `اقتصادی` و `فیلم و سریال` در دیتابیس PostgreSQL و اتصال محصولات مرتبط به آن‌ها.
- بازطراحی کامل [twoCategory.js](Front-End/Daitech/components/twoCategory/twoCategory.js) مطابق فیگما دسکتاپ (`350:2923`) و موبایل (`973:8893`) با گرید ۳ ستونه واکنش‌گرا، جداکننده عمودی میانی در دسکتاپ، لینک مستقیم هر کاشی به `/store/[id]`، نمایش نام و قیمت در هاور، لینک عنوان هر ستون به `/store?tag=...` و fallback ایمن در صورت خالی بودن برچسب.
- همگام‌سازی پارامتر `?tag=` در [useProducts.js](Front-End/Daitech/src/hooks/useProducts.js) و [store/page.js](Front-End/Daitech/src/app/store/page.js).


### ۲۰. سیستم کامل بلاگ و بخش «مطالب منتخب بلاگ» (بک‌اند + فرانت‌اند + ادمین)
- پیاده‌سازی کنترلر اختصاصی [BlogsController.cs](Back-End/SiteGeek/src/6.API/API/Controllers/BlogsController.cs) با اندپوینت‌های `GET /api/blogs` (پشتیبانی از صفحه‌بندی، جستجوی فارسی، فیلتر برچسب و `featuredOnly`) و `GET /api/blogs/{slugOrId}` (جزئیات کامل HTML مقاله، استخراج خودکار تصویر شاخص، محاسبه زمان مطالعه و مطالب مرتبط) متصل به جدول استاندارد `Topic` (قابل مدیریت مستقیم از **پنل ادمین ← مدیریت محتوا ← صفحات (Topics)** با پیشوند `Blog-` در `SystemName`).
- سید کردن ۶ مقاله تخصصی فارسی دای‌تک در دیتابیس PostgreSQL.
- ایجاد هوک [useBlogs.js](Front-End/Daitech/src/hooks/useBlogs.js) و بازطراحی کامل بخش صفحه اصلی [blogs.js](Front-End/Daitech/components/blogs/blogs.js) مطابق فیگما دسکتاپ (`350:2975`) و موبایل، همراه با اصلاح `.blogSwiper` در [globals.css](Front-End/Daitech/src/app/globals.css).
- ساخت صفحات کامل آرشیو بلاگ ([blog/page.js](Front-End/Daitech/src/app/blog/page.js)) با جستجو، فیلتر تگ و صفحه‌بندی، و صفحه جزئیات مقاله ([blog/[slug]/page.js](Front-End/Daitech/src/app/blog/[slug]/page.js)) با ناوبری، تصویر شاخص، محتوای HTML، دعوت به خرید و مطالب مرتبط.


### ۲۱. بخش «بهمون اعتماد کردن!» مطابق فیگما و متصل به بک‌اند و پنل ادمین
- افزودن اندپوینت `GET /api/partners` در [BlogsController.cs](Back-End/SiteGeek/src/6.API/API/Controllers/BlogsController.cs) متصل به جدول `Topic` (با پیشوند `Partner-` در `SystemName`) و سید کردن ۶ سازمان همکار (دانشگاه صنعتی شریف، ایران خودرو دیزل، دانشگاه شهید بهشتی، سازمان آموزش و پرورش استثنایی، بانک ملت، بانک ملی ایران) در PostgreSQL.
- ایجاد هوک [usePartners.js](Front-End/Daitech/src/hooks/usePartners.js) و بازطراحی [collaboration.js](Front-End/Daitech/components/collaboration/collaboration.js) مطابق فیگما (`350:3009`) با کانتینر `max-w-[1340px]` (رفع بیرون‌زدگی کارت ششم در دسکتاپ `1440px`) و گرید واکنش‌گرا ۶ ستونه در دسکتاپ، ۳ ستونه در تبلت و ۲ ستونه در موبایل، همراه با اسکلتون بارگذاری و fallback ایمن تصویر.


### ۲۲. اتصال بخش متن سئو و «بیشتر بخوانید» زیر «بهمون اعتماد کردن!» به بک‌اند و پنل ادمین
- افزودن اندپوینت عمومی `GET /api/topics/{systemName}` در [BlogsController.cs](Back-End/SiteGeek/src/6.API/API/Controllers/BlogsController.cs) و به‌روزرسانی رکورد استاندارد `HomepageText` در جدول `Topic` دیتابیس PostgreSQL با متن فارسی تخصصی «خرید ویدئو پروژکتور» (قابل ویرایش مستقیم از **پنل ادمین ← مدیریت محتوا ← صفحات (Topics) ← HomepageText**).
- ایجاد هوک [useTopic.js](Front-End/Daitech/src/hooks/useTopic.js) و کامپوننت واکنش‌گرا و تعاملی [HomepageSeoText.js](Front-End/Daitech/components/common/HomepageSeoText.js) با کانتینر یکپارچه `max-w-[1340px] mx-auto px-4`، محو تدریجی پایین در حالت بسته، و دکمه فعال «بیشتر بخوانید / مشاهده کمتر» با چرخش نرم آیکون فلش، و جایگزینی بلوک استاتیک در [page.js](Front-End/Daitech/src/app/page.js).


### ۲۳. داینامیک‌سازی کامل فوتر سایت و صفحات متنی متصل به بک‌اند و پنل ادمین
- افزودن اندپوینت جامع `GET /api/footer` در [BlogsController.cs](Back-End/SiteGeek/src/6.API/API/Controllers/BlogsController.cs) متصل به جداول استاندارد `Store`، `Setting` و `Topic` (`IncludeInFooterColumn1` و `IncludeInFooterColumn2`).
- به‌روزرسانی اطلاعات فروشگاه در جدول `Store`، لینک شبکه‌های اجتماعی و توضیحات/کپی‌رایت فوتر در جدول `Setting`، و صفحات متنی فارسی (`AboutUs`, `ContactUs`, `ConditionsOfUse`, `Faq`, `CorporateSales`, `DeviceSetup`, `ShippingInfo`, `PrivacyInfo`) در جدول `Topic`.
- بازطراحی کامل [Footer.js](Front-End/Daitech/layout/Footer.js) با هوک [useFooter.js](Front-End/Daitech/src/hooks/useFooter.js): حذف کامل متن‌های استاتیک و نامرتبط (پلی‌استیشن!)، اصلاح باگ `felx` و `layout="fill"`، فعال‌سازی تمام لینک‌های ستون اول/دوم، شماره تماس `tel:`، شبکه‌های اجتماعی و ریسپانسیو کامل در دسکتاپ، تبلت و موبایل.
- ساخت مسیر داینامیک [page/[systemName]/page.js](Front-End/Daitech/src/app/page/%5BsystemName%5D/page.js) با کامپوننت [TopicPageView.js](Front-End/Daitech/components/common/TopicPageView.js) و اتصال مستقیم [aboutUs/page.js](Front-End/Daitech/src/app/aboutUs/page.js) و [rules/page.js](Front-End/Daitech/src/app/rules/page.js) به `GET /api/topics/{systemName}`.


### ۲۴. هماهنگ‌سازی کامل صفحه لیست محصولات (PLP / `/store`) با طرح فیگما (`457:1024`) و بک‌اند
- **بک‌اند ([ProductsController.cs](Back-End/SiteGeek/src/6.API/API/Controllers/ProductsController.cs))**: افزودن فیلد `availableForPreOrder` به `ProductDto` و افزودن آبجکت داینامیک `facets` (`minPrice`, `maxPrice`, `inStockCount`, `warrantyCount`, `discountedCount`) به خروجی `GET /api/products` تا سقف اسلایدر قیمت به‌صورت خودکار بر اساس گران‌ترین محصول دیتابیس تنظیم شود (رفع محدودیت ثابت ۸۰ میلیون تومان قبلی).
- **فرانت‌اند ([store/page.js](Front-End/Daitech/src/app/store/page.js)، [FilterSidebar/index.jsx](Front-End/Daitech/components/store/FilterSidebar/index.jsx)، [PriceRangeSlider.jsx](Front-End/Daitech/components/store/FilterSidebar/PriceRangeSlider.jsx)، [ProductCard.js](Front-End/Daitech/components/store/ProductCard.js)، [ProductGrid.js](Front-End/Daitech/components/store/ProductGrid.js)، [ResultHeader.js](Front-End/Daitech/components/store/ResultHeader.js))**:
  - افزودن مسیر ناوبری (Breadcrumb)، عنوان پویا و نوار ۵ کارته انتخاب سریع دسته‌بندی متصل به `GET /api/categories?topMenuOnly=true` در بالای صفحه مطابق فیگما (`457:1027`–`457:1049`).
  - افزودن هدر «فیلترها» با دکمه «حذف همه» (`457:1329`)، اسلایدر بازه قیمتی داینامیک با ارقام فارسی، چیپ فیلتر برچسب (`?tag=`)، و اسکلتون بارگذاری ۸ کارته.
  - ارتقای کارت محصول به گرید ۴ ستونه در `xl` (`1340px`) با بج امتیاز ستاره‌دار در هاور، نمایش وضعیت‌های `ناموجود` / `به‌زودی` / `تماس بگیرید`، دکمه «مشاهده و خرید» و fallback خودکار تصویر.


### ۲۵. فرم افزودن آدرس با اطلاعات «خریدار حقیقی / خریدار حقوقی» مطابق فیگما + نصب و کانفیگ Adminer
- **بک‌اند ([CheckoutController.cs](Back-End/SiteGeek/src/6.API/API/Controllers/CheckoutController.cs))**: توسعه `POST /api/addresses` و `GET /api/addresses` برای پشتیبانی کامل از `buyerType` (`individual` / `legal`)، `company` (نام شرکت/سازمان)، `economicCode` (کد اقتصادی)، `companyNationalId` (شناسه ملی شرکت)، `registrationNumber` (شماره ثبت)، `nationalCode` (کد ملی)، `landlinePhone` (تلفن ثابت)، `plaque` و `unit` با ذخیره‌سازی استاندارد در ستون‌های جدول `Address` و `CustomAttributes`.
- **فرانت‌اند ([AddressForm.js](Front-End/Daitech/components/checkout/AddressForm.js)، [AddAddressModal.js](Front-End/Daitech/components/checkout/AddAddressModal.js)، [profile/addresses.js](Front-End/Daitech/src/app/profile/addresses.js)، [cart/page.js](Front-End/Daitech/src/app/cart/page.js))**: ساخت کامپوننت یکپارچه `<AddressForm />` با سوییچ **خریدار حقیقی / خریدار حقوقی** مطابق فیگما و نمایش بج نوع خریدار + اطلاعات حقوقی روی تمام کارت‌های آدرس در پروفایل و مراحل ShipTo و BillTo سبد خرید.
- **مدیریت دیتابیس (Adminer در [docker-compose.yml](docker-compose.yml))**: نصب و راه‌اندازی سرویس `daitech-adminer` (`adminer:latest`) متصل به شبکه `daitech-net` با پیش‌تنظیم سرور `db` و پورت `8081` (`http://localhost:8081`).


### ۲۶. فعال‌سازی کامل بخش اختصاصی «مطالب وبلاگ» در مدیریت محتوا پنل ادمین
- افزودن آیتم منوی **مطالب وبلاگ** (`Admin.ContentManagement.Blog.BlogPosts` ← `/Admin/Blog/List`) زیر بخش **مدیریت محتوا** در [sitemap.config](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/sitemap.config).
- پیاده‌سازی کنترلر [BlogController.cs](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Controllers/BlogController.cs)، مدل‌ها ([BlogPostAdminModel.cs](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Models/Blogs/BlogPostAdminModel.cs)) و صفحات Razor ([List.cshtml](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Blog/List.cshtml)، [Create.cshtml](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Blog/Create.cshtml)، [Edit.cshtml](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Blog/Edit.cshtml)، [_CreateOrUpdate.cshtml](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Blog/_CreateOrUpdate.cshtml)) متصل به همان داده‌های `Topic` (`Blog-*`) جهت ایجاد، جستجو، ویرایش و حذف مستقیم مطالب بلاگ با همگام‌سازی لحظه‌ای با سایت (`/`, `/blog`, `/blog/[slug]`).


## ۲۷. رفع خطاهای ۵۰۰ در تنظیمات برنامه (AppSettings) و لیست ارزها (Currency) در پنل ادمین
- رفع `NullReferenceException` در `SettingModelFactory.PrepareAppSettingsModel` ([SettingModelFactory.cs](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Factories/SettingModelFactory.cs)) با مقداردهی امن `AppSettingsModel` و نگاشت امن زیربخش‌های `CacheConfig`، `DistributedCacheConfig`، `CommonConfig`، `HostingConfig`، `AzureBlobConfig` و `InstallationConfig` تا صفحه `/Admin/Setting/AppSettings` بدون خطا بارگذاری شود.
- رفع `DependencyResolutionException` روی `IExchangeRateProvider` در [CurrencyModelFactory.cs](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Factories/CurrencyModelFactory.cs) با حذف وابستگی استفاده‌نشده `IExchangeRateProvider` از سازنده تا صفحه `/Admin/Currency/List` به‌درستی اجرا شود.


## ۲۸. افزودن و پیکربندی کامل ارز «ریال ایران (IRR)» به‌عنوان ارز اصلی فروشگاه
- افزودن ارز **ریال ایران** (`CurrencyCode = IRR`، `Rate = 1.0000`، `DisplayLocale = fa-IR`، `CustomFormatting = #,##0 ریال`، `Published = true`، `DisplayOrder = 0`، `RoundingTypeId = 0`) در جدول `"Currency"` دیتابیس.
- تنظیم `ریال ایران` به‌عنوان **ارز اصلی فروشگاه** (`currencysettings.primarystorecurrencyid`)، **ارز اصلی نرخ تبدیل** (`currencysettings.primaryexchangeratecurrencyid`) و **ارز پیش‌فرض زبان فارسی** (`Language.DefaultCurrencyId`) همراه با غیرفعال کردن انتشار `USD` جهت جلوگیری از تداخل نمایش ارزها.


## ۲۹. رفع خطای DataTables Ajax در لیست سفارش‌ها (`/Admin/Order/List`)
- مقداردهی فیلد فراموش‌شده `_paymentMethodManager = paymentMethodManager;` در سازنده [OrderModelFactory.cs](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Factories/OrderModelFactory.cs) که باعث بروز `NullReferenceException` در `PrepareOrderListModelAsync` (و همچنین صفحات جزئیات سفارش) می‌شد.
- ایمن‌سازی کامل `PrepareOrderListModelAsync` در برابر مقادیر `null` برای `billingAddress`، `shippingAddress`، `PickupAddressId`، `customer`، `CityId` و `StateProvince` و نمایش نام خوانای روش پرداخت (`FriendlyName`) به‌جای متن موقت `"TODO - Developer interference needed"`.
- رفع خطای `LinqException: Expression 'duh.CreatedOnUtc' is not a Field` در `DiscountService.GetAllDiscountUsageHistoryAsync` ([DiscountService.cs](Back-End/SiteGeek/src/2.Application/Application/Discounts/DiscountService.cs)) با مرتب‌سازی روی ستون موجود `Id` تا صفحه جزئیات سفارش (`/Admin/Order/Edit/{id}`) نیز بدون خطا باز شود.
- ایمن‌سازی `PrepareOrderItemModelsAsync` در [OrderModelFactory.cs](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Factories/OrderModelFactory.cs) برای محصولات بدون گارانتی (`GuarantyId`) و رفع خطای `LinqException: Expression 's.CreatedOnUtc' is not a Field` در [ShipmentService.cs](Back-End/SiteGeek/src/2.Application/Application/Shipping/ShipmentService.cs) تا جدول مرسوله‌ها (`#shipments-grid`) در صفحه جزئیات سفارش نیز بدون خطا بارگذاری شود.


## ۳۰. فارسی‌سازی وضعیت پرداخت، سفارش، ارسال و فرمت «پرداخت شده - (شماره تراکنش)» در `/Admin/Order/List`
- به‌روزرسانی `OrderController.OrderList` ([OrderController.cs](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Controllers/OrderController.cs)) جهت نمایش ستون `PaymentStatusTransactionCode` به شکل `پرداخت شده - (شماره تراکنش)` (و در صورت نبود شماره تراکنش، فقط `پرداخت شده`).
- افزودن ترجمه‌های فارسی کامل `LocaleStringResource` (`LanguageId = 3`) برای تمام مقادیر Enumهای `PaymentStatus`، `OrderStatus` و `ShippingStatus` (از جمله `Paid` ← `پرداخت شده`) و عناوین ستون‌های جدول سفارش‌ها.


## ۳۱. بازطراحی کامل مدیریت روش‌های پرداخت و درگاه‌های بانکی + ساخت درگاه تست (سندباکس) و اتصال زنده به فروشگاه
- رفع `DependencyResolutionException` در [PaymentController.cs](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Controllers/PaymentController.cs) و پیاده‌سازی سیستم کامل مدیریت روش‌ها و درگاه‌های پرداخت (`GET/POST Methods`, `CreateMethod`, `EditMethod`, `ToggleMethod`, `ToggleSandboxMode`, `SetDefaultMethod`, `DeleteMethod`) مبتنی بر مدل مشترک [PaymentMethodConfig.cs](Back-End/SiteGeek/src/0.SharedKernel/SharedKernel/Settings/Payment/PaymentMethodConfig.cs) ذخیره‌شده در جدول `Setting` (`daitech.payment.methods`).
- طراحی رابط کاربری حرفه‌ای در [Methods.cshtml](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Payment/Methods.cshtml)، [CreateMethod.cshtml](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Payment/CreateMethod.cshtml)، [EditMethod.cshtml](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Payment/EditMethod.cshtml) و [_CreateOrUpdateMethod.cshtml](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Payment/_CreateOrUpdateMethod.cshtml) با قابلیت افزودن درگاه‌های واقعی (زرین‌پال، به‌پرداخت ملت، سامان‌کیش، پارسیان، پاسارگاد، آیدی‌پی و...)، کنترل کلیدها (MerchantId/Username/Password/CallbackUrl)، کارمزد اضافی، حداقل/حداکثر مبلغ سفارش و دکمه یک‌کلیک فعال/غیرفعال‌سازی درگاه تست (سندباکس).
- افزودن اندپوینت‌های `GET /api/checkout/payment-methods`، `GET /api/checkout/sandbox/{orderId}` و `POST /api/checkout/sandbox/verify` در [CheckoutController.cs](Back-End/SiteGeek/src/6.API/API/Controllers/CheckoutController.cs) با صدور شماره تراکنش واقعی (`AuthorizationTransactionCode`) پس از تایید پرداخت سندباکس.
- اتصال زنده صفحه سبد خرید ([page.js](Front-End/Daitech/src/app/cart/page.js) و [useCheckout.js](Front-End/Daitech/src/hooks/useCheckout.js)) به روش‌های پرداخت تعریف‌شده در ادمین و ساخت صفحه شبیه‌ساز درگاه بانکی شاپرک ([page.js](Front-End/Daitech/src/app/payment/sandbox/page.js)) با امکان تست پرداخت موفق و ناموفق.


## ۳۲. مرج اصولی برنچ‌های `NimaBackendChanges` و `NimaChanges` روی `main` و اجرای کامل استک داکر
- مرج بدون کانفلیکت (`--no-ff`) برنچ `origin/NimaBackendChanges` (`fadacb0` — احراز هویت OTP، مدیریت شبکه‌های اجتماعی در ادمین و API، اندپوینت‌های باندل/نظرسنجی/Upsell و تست‌های یکپارچه) روی `main` (`7b97f95`).
- مرج بدون کانفلیکت (`--no-ff`) برنچ `origin/NimaChanges` (`ab46be4` — بازطراحی صفحات فروشگاه مطابق فیگما، اتصال لینک‌های شبکه‌های اجتماعی و تست‌های فرانت‌اند) روی `main` (`669d81b`).
- بیلد و راه‌اندازی کامل هر ۵ کانتینر داکر (`daitech-db`، `daitech-backend`، `daitech-admin`، `daitech-frontend`، `daitech-adminer`) و تایید سلامت تمام سرویس‌ها و اندپوینت‌های کلیدی با کد وضعیت `200 OK`.


## ۳۳. الزام تایید ادمین پیش از انتشار دیدگاه‌های کاربران زیر محصولات
- تغییر `CreateProductReview` (`POST /api/products/{productId}/reviews`) در [StorefrontController.cs](Back-End/SiteGeek/src/6.API/API/Controllers/StorefrontController.cs) برای ثبت دیدگاه‌های جدید با `IsApproved = false` و ثبت شمارنده در `NotApprovedRatingSum` / `NotApprovedTotalReviews` تا پیش از تایید ادمین در سایت منتشر نشوند.
- فعال‌سازی تنظیم `catalogsettings.productreviewsmustbeapproved = True` در دیتابیس.
- به‌روزرسانی پیام بازخورد ثبت دیدگاه در [page.js](Front-End/Daitech/src/app/store/[id]/page.js) جهت نمایش پیام «دیدگاه شما با موفقیت ثبت شد و پس از تایید مدیر در سایت نمایش داده خواهد شد.» پس از ثبت دیدگاه.
- رفع خطای DataTables Ajax (`LinqException: Expression 'pr.CreatedOnUtc' is not a Field`) در `ProductService.GetAllProductReviewsAsync` ([ProductService.cs](Back-End/SiteGeek/src/2.Application/Application/Catalog/ProductService.cs)) جهت بارگذاری بدون خطای صفحه `/Admin/ProductReview/List`.
- رفع خطای `PostgresException: 23502 (null value in column "ReplyText")` هنگام ویرایش/تایید دیدگاه در [ProductReviewController.cs](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Controllers/ProductReviewController.cs) و [ProductService.cs](Back-End/SiteGeek/src/2.Application/Application/Catalog/ProductService.cs) با مقداردهی پیش‌فرض `string.Empty` برای `Title`، `ReviewText` و `ReplyText`.
- نوشتن و اجرای تست یکپارچه خودکار [test_product_review_moderation.py](Back-End/SiteGeek/tests/integration/test_product_review_moderation.py) جهت بررسی کامل چرخه ثبت دیدگاه، پنهان بودن قبل از تایید، جدول ادمین، ویرایش و تایید با `ReplyText` خالی، عدم تایید، تایید گروهی و حذف.


## ۳۴. مرج مجدد آخرین تغییرات `NimaBackendChanges` و `NimaChanges` روی `main` و همگام‌سازی اسکیمای دیتابیس + اجرای کامل داکر
- مرج بدون کانفلیکت (`--no-ff`) ۱۴ کامیت جدید `origin/NimaBackendChanges` (تا `c52dd89`) و ۱۰ کامیت جدید `origin/NimaChanges` (تا `43cba42`) روی `main`.
- افزودن ستون `CreatedOnUtc` به ۱۵ جدول موجود در PostgreSQL (`Affiliate`, `Product`, `ProductReview`, `Address`, `CustomerClub`, `GdprLog`, `Campaign`, `NewsLetterSubscription`, `QueuedSMS`, `GiftCard`, `OrderNote`, `ShoppingCartItem`, `Shipment`, `VendorNote`, `WalletHistory`) مطابق EntityBuilderهای جدید بدون از دست رفتن هیچ داده‌ای.
- بیلد و اجرای کامل هر ۵ کانتینر داکر (`daitech-db`، `daitech-backend`، `daitech-admin`، `daitech-frontend`، `daitech-adminer`)، تایید `200 OK` روی تمام اندپوینت‌ها و پاس شدن کامل تست یکپارچه [test_product_review_moderation.py](Back-End/SiteGeek/tests/integration/test_product_review_moderation.py).


## ۳۵. اصلاح نمایش و طراحی فلش‌های افزایش/کاهش (Spinner) در تمام ورودی‌های عددی Kendo (`kendoNumericTextBox`) پنل ادمین
- جایگزینی آیکون‌های خراب و حذف‌شده `Glyphicons Halflings` (`\e113` / `\e114`) با آیکون‌های استاندارد **Font Awesome 5 Free** (`\f077` / `\f078`) و بازطراحی کامل ظاهر `.k-numerictextbox` در [daitech-rtl.css](Back-End/SiteGeek/src/7.Presentation/Presentation/wwwroot/css/admin/daitech-rtl.css) (به‌همراه حذف سینتکس اضافی انتهای فایل و ارتقای نسخه کش در [_AdminScripts.cshtml](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Shared/_AdminScripts.cshtml) به `?v=daitech5`).
- افزودن تست خودکار [test_admin_numeric_spinners.py](Back-End/SiteGeek/tests/integration/test_admin_numeric_spinners.py) جهت تایید سرو شدن استایل‌های اصلاح‌شده و نسخه کش جدید در صفحات پنل ادمین.


## ۳۶. بازطراحی مینیمال و شیک جدول سفارشات (`/Admin/Order/List`) با برش متون طولانی (`...`)
- بازطراحی کامل رندررهای ستون‌های `#orders-grid` در [List.cshtml](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Order/List.cshtml) با برش تک‌خطی (`text-overflow: ellipsis`) و نمایش متن کامل روی هاور (`title`) برای آدرس صورتحساب، آدرس و روش ارسال، نام مشتری و وضعیت پرداخت، نمایش pill مدرن برای وضعیت سفارش و پرداخت، نمایش نام فارسی روش پرداخت (`درگاه سندباکس`، `به‌پرداخت ملت`، `سامان‌کیش` و...) و لینک مستقیم شماره سفارش.
- افزودن استایل مینیمال و مدرن `#orders-grid` در [daitech-rtl.css](Back-End/SiteGeek/src/7.Presentation/Presentation/wwwroot/css/admin/daitech-rtl.css) (`?v=daitech6`) و نوشتن تست خودکار [test_admin_orders_table.py](Back-End/SiteGeek/tests/integration/test_admin_orders_table.py).


## ۳۷. یکسان‌سازی واحد پولی (نمایش تومان در سایت، ارسال ریال ×۱۰ به درگاه پرداخت و جداسازی سه‌رقمی) + اصلاح فوتر جدول سفارشات
- افزودن توابع `toRials` و `formatRials` و تضمین جداسازی سه‌رقمی (`useGrouping: true`) در [formatPrice.js](Front-End/Daitech/src/lib/formatPrice.js).
- افزودن فیلدهای `amountInRials` (`OrderTotal × 10`) و `currency = "IRR"` در اندپوینت‌های درگاه پرداخت (`GetSandboxSession` و `VerifySandboxPayment`) در [CheckoutController.cs](Back-End/SiteGeek/src/6.API/API/Controllers/CheckoutController.cs) و نمایش مبلغ قابل پرداخت در [page.js](Front-End/Daitech/src/app/payment/sandbox/page.js) به‌صورت **ریال** با معادل تومانی و جداسازی سه‌رقمی.
- حذف فوتر حجیم و شلوغ `tfoot` جدول سفارشات (`/Admin/Order/List`) و جایگزینی آن با نوار خلاصه افقی، باریک و مینیمال (`#orders-summary-bar`) در [List.cshtml](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Order/List.cshtml) و [daitech-rtl.css](Back-End/SiteGeek/src/7.Presentation/Presentation/wwwroot/css/admin/daitech-rtl.css) (`?v=daitech7`).
- افزودن و اجرای تست‌های خودکار [test_currency_gateway_rials.py](Back-End/SiteGeek/tests/integration/test_currency_gateway_rials.py) و [test_admin_orders_table.py](Back-End/SiteGeek/tests/integration/test_admin_orders_table.py).


## ۳۸. تعمیم طراحی مینیمال، شیک و برش سه‌نقطه‌ای (`...`) جدول سفارشات به تمام جداول پنل ادمین
- تعمیم استایل مینیمال (هدر روشن، خطوط جداکننده ظریف، حذف خطوط عمودی شلوغ، برش تک‌خطی با `...` روی سلول‌های متنی طولانی، دکمه‌های مدرن و صفحه‌بندی نارنجی دایتک) به تمام جداول DataTables و `.table` در [daitech-rtl.css](Back-End/SiteGeek/src/7.Presentation/Presentation/wwwroot/css/admin/daitech-rtl.css) (`?v=daitech8`).
- افزودن اسکریپت سراسری `applyDaitechTableTooltips` در [_AdminScripts.cshtml](Back-End/SiteGeek/src/7.Presentation/Presentation/Areas/Admin/Views/Shared/_AdminScripts.cshtml) جهت افزودن خودکار `title` (نمایش متن کامل روی هاور) به تمام سلول‌های طولانی در همه جداول ادمین.
- نوشتن و اجرای تست خودکار [test_admin_global_tables.py](Back-End/SiteGeek/tests/integration/test_admin_global_tables.py) روی ۷ صفحه اصلی جداول ادمین.


## ۳۹. تدوین راهنمای جامع راه‌اندازی سریع با Docker (`GETTING_STARTED.md`) و به‌روزرسانی `README.md`
- تست عملی کلون تمیز از گیت‌هاب (`https://github.com/aref-zangeneh/Ditech.git`) با دستور `cp .env.example .env && docker compose up -d --build` و تایید بالا آمدن سالم هر ۵ کانتینر (`db`، `backend`، `admin`، `frontend`، `adminer`) و پاسخ `200 OK` تمام اندپوینت‌ها در حدود ۳ دقیقه.
- تدوین راهنمای کامل و قدم‌به‌قدم فارسی در [GETTING_STARTED.md](GETTING_STARTED.md) (پیش‌نیازها، راه‌اندازی تک‌دستوری، آدرس‌ها و اطلاعات ورود، دستورات روزمره داکر، تغییر پورت، ساختار پروژه، واحد پول، تست خرید سندباکس، عیب‌یابی و قوانین همکاری تیمی) و افزودن بخش Quick Start در [README.md](README.md).


## ۴۰. هماهنگ‌سازی هاور نارنجی فلش‌های منوی Navbar و فعال‌سازی اسکرول با ماوس و ترک‌پد روی تمام اسلایدرهای فروشگاه
- جایگزینی آیکون‌های ثابت `<Image src={arrowDown} />` در منوهای «برندها» و «سایر» با `<NavArrowDownSvg />` (`currentColor`) در [Navbar.js](Front-End/Daitech/layout/Navbar.js) تا مانند «دسته‌بندی محصولات»، فلش کنار همه آیتم‌های منو هنگام هاور به رنگ نارنجی دایتک (`#F57313`) تغییر رنگ دهد.
- افزودن ماژول `Mousewheel` (`forceToAxis: true, releaseOnEdges: true`) و `grabCursor={true}` به تمام ۹ کامپوننت اسلایدر Swiper فروشگاه (`categorySlider`, `discountSlider`, `productSlider`, `Brands`, `blogs`, `MainBanner`, `RelatedProductsSlider`, `QuickAccessoriesSection`, `RecommendedProductsSlider`) جهت اسکرول روان با ترک‌پد (سوایپ افقی دو انگشتی) و ماوس (درگ و Shift+Wheel).
- افزودن و اجرای تست خودکار [navbar_and_sliders.test.mjs](Front-End/Daitech/tests/navbar_and_sliders.test.mjs).


## ۴۱. یکنواخت‌سازی رنگ و رفتار هاور ۴ کارت بخش «با توجه به نیازت انتخاب کن!»
- جایگزینی ۴ آیکون SVG استاتیک ناهماهنگ (که در آن `projector-application.svg` به‌صورت ثابت دایره نارنجی و ۳ آیکون دیگر دایره کرم بودند) با کامپوننت SVG یکپارچه `TabIcon` در [projector.js](Front-End/Daitech/components/projectorCategory/projector.js) تا هر ۴ کارت در حالت غیرفعال (پس‌زمینه سفید، دایره `#FFF3EB` و آیکون نارنجی) و در حالت فعال/هاور (پس‌زمینه نارنجی `#F57313`، دایره سفید نیمه‌شفاف و آیکون سفید) کاملاً یکدست عمل کنند.
- افزودن و اجرای تست خودکار [projector_tabs_hover.test.mjs](Front-End/Daitech/tests/projector_tabs_hover.test.mjs).

---

## ۴۲. مخفی‌سازی باکس باشگاه مشتریان (سطح و امتیاز) در سبد خرید برای کاربران مهمان (لاگین‌نشده)

- **مشکل:** در صفحهٔ `/cart` حتی زمانی که کاربر وارد حساب کاربری نشده بود، باکس باشگاه مشتریان (`CartRankingBox`: «سطح شما»، «امتیاز شما»، «امتیاز شما از این خرید»، «تخفیف بر اساس رتبه») و تخفیف `۵۰,۰۰۰` تومانی رتبه برنزی نمایش داده و در محاسبه لحاظ می‌شد.
- **راه‌حل:** در `Front-End/Daitech/src/app/cart/page.js` وضعیت احراز هویت `isLoggedIn = Boolean(currentUser)` بررسی شده است؛ زمانی که کاربر لاگین نیست، مقدار `loyalty` برابر `null` و `clubDiscount` برابر `0` می‌شود و کامپوننت `CartRankingBox` صرفاً برای کاربران لاگین‌شده (`isLoggedIn && loyalty && step !== "payment"`) رندر می‌گردد.
- **تست خودکار:** فایل `Front-End/Daitech/tests/cart_loyalty_auth_gate.test.mjs` اضافه و با موفقیت اجرا شد.

---

## ۴۳. الزام ورود/ثبت‌نام پیش از ادامه فرآیند خرید و بازگشت خودکار (Callback) به چک‌اوت

- **تغییرات سبد خرید (`Front-End/Daitech/src/app/cart/page.js`):**
  - هنگام کلیک کاربر مهمان روی دکمهٔ «مرحله بعدی سفارش» در سبد خرید یا کلیک روی مراحل «اطلاعات ارسال / پرداخت» در استپر، کاربر به آدرس `/login?redirect=%2Fcart%3Fstep%3Dshipping` هدایت می‌شود.
  - دسترسی مستقیم از طریق URL به `/cart?step=shipping` یا `/cart?step=payment` نیز برای کاربران لاگین‌نشده محافظت شده و بدون نمایش فلش صفحهٔ ارسال/پرداخت، کاربر را به `/login` هدایت می‌کند.
- **تغییرات صفحه ورود و ثبت‌نام (`Front-End/Daitech/src/app/login/page.js`):**
  - پارامتر `redirect` به مسیرهای داخلی امن (`/`) محدود شد تا از Open Redirect جلوگیری شود.
  - پس از ورود با رمز عبور، ورود با کد OTP، و همچنین تکمیل ثبت‌نام یا بازیابی رمز عبور، کاربر به‌صورت خودکار (و همچنین با دکمهٔ مستقیم «ادامه فرآیند خرید») به `/cart?step=shipping` بازگردانده می‌شود.
- **تست خودکار:** فایل `Front-End/Daitech/tests/checkout_auth_redirect.test.mjs` اضافه و اجرا شد.

---

## ۴۴. نمایش وضعیت افزوده‌شدن به سبد خرید در کارت سایدبار صفحهٔ محصول (`/store/[id]`)

- **مشکل:** در صفحهٔ جزئیات محصول (`/store/[id]`)، هنگام کلیک روی دکمهٔ «افزودن به سبد» در کارت کوچک سایدبار (بخش توضیحات/مشخصات/دیدگاه‌ها)، هیچ بازخورد بصری یا نشانی از قرار گرفتن کالا در سبد خرید نمایش داده نمی‌شد.
- **راه‌حل:**
  - در `Front-End/Daitech/src/app/store/[id]/page.js` تعداد فعلی محصول در سبد خرید (`inCartQty`) از `useCart()` محاسبه شده و همراه با `cartFeedback` به `ProductDetailsTabsSection` ارسال شد.
  - در `Front-End/Daitech/components/productDetail/ProductDetailsTabsSection.js`:
    - بلافاصله پس از کلیک و ثبت موفق، دکمه با آیکون تیک به رنگ سبز (`#14C753`) و متن **«به سبد خرید اضافه شد»** تغییر می‌کند.
    - تا زمانی که محصول در سبد خرید باشد (`inCartQty > 0`)، یک نوار وضعیت سبز ملایم زیر دکمه با متن **«در سبد شما (X عدد)»** و لینک مستقیم **«مشاهده سبد»** (`/cart`) نمایش داده می‌شود و متن دکمه به **«افزودن یک عدد دیگر»** تغییر می‌کند.
    - در صورت بروز خطا نیز پیام خطا دقیقاً زیر دکمهٔ سایدبار نمایش داده می‌شود.
- **تست خودکار:** فایل `Front-End/Daitech/tests/pdp_sidebar_cart_feedback.test.mjs` اضافه و اجرا شد.

---

## ۴۵. هدر هوشمند چسبان با نمایش خودکار هنگام اسکرول به بالا (Reveal-on-Scroll-Up)

- **تغییرات (`Front-End/Daitech/layout/Navbar.js` و `Front-End/Daitech/src/app/layout.js`):**
  - هدر دسکتاپ و موبایل به حالت چسبان (`sticky top-0 z-40`) با انیمیشن نرم (`transition-transform duration-300 ease-out`) تبدیل شد.
  - هنگام اسکرول به پایین (پس از عبور از ارتفاع هدر)، هدر به‌صورت نرم به بالا جمع و محو می‌شود (`-translate-y-full`).
  - از هر جای صفحه به محض اسکرول به سمت بالا، هدر بلافاصله با سایهٔ ظریف به پایین می‌آید و در دسترس قرار می‌گیرد (`translate-y-0`).
  - هنگام باز بودن منوها، باکس جستجو یا منوی کشویی موبایل، هدر مخفی نمی‌شود و مودال‌های تمام‌صفحهٔ موبایل از والد `transform` جدا شدند تا `position: fixed` بدون اختلال عمل کند.
- **تست خودکار:** فایل `Front-End/Daitech/tests/sticky_reveal_header.test.mjs` اضافه و اجرا شد.

---

## ۴۶. رفع کامل باگ مجوز «محصول هدیه» (GiftProduct) و اصلاح سیستم ACL پنل ادمین

- **علت اصلی خطای «شما مجوز لازم جهت اجرای عملیات انتخابی را ندارید» هنگام افزودن محصول هدیه:**
  - در `ProductController.cs` متد `[HttpPost] GiftProductAddPopup(AddGiftProductModel model)` یک خط `return AccessDeniedView();` بدون شرط در ابتدای متد (قبل از بررسی مجوز `ManageProducts`) هاردکد شده بود!
  - علاوه بر آن، در `GiftProductBuilder.cs` و جدول PostgreSQL `"GiftProduct"` ستون‌های `ProductId1`، `ProductId2` و `DisplayOrder` به اشتباه از نوع `AsString(400)` / `citext` تعریف شده بودند که با مدل `int` در C# ناسازگار بود (خطای `NpgsqlDbType 'Varchar'`) و به `AsInt32().NotNullable()` / `integer NOT NULL` اصلاح شدند.
  - همچنین در `SiteGeekCatalogDefaults.cs` کلید کش `GiftProductsCacheKey` به اشتباه با `RelatedProductsCacheKey` یکسان بود (`SiteGeek.relatedproduct.byproduct.{0}-{1}`) که هم باعث نمایش‌ندادن هدیهٔ جدید و هم خطای `InvalidCastException` در لیست محصولات مرتبط می‌شد؛ به `SiteGeek.giftproduct.byproduct.{0}-{1}` اصلاح شد.
  - در `ProductModelFactory.cs` خط `return new GiftProductListModel();` زودهنگام از ابتدای `PrepareGiftProductListModelAsync` حذف شد و در `ProductService.cs` ابطال کش `GiftProduct` در `Insert/Update/Delete` اضافه شد.
- **اصلاحات کامل سیستم ACL (`PermissionService`, `SecurityController`, `StandardPermissionProvider`):**
  - در `PermissionService.cs` متد `ClearPermissionCacheAsync()` به `InsertPermissionRecordCustomerRoleMappingAsync`، `DeletePermissionRecordCustomerRoleMappingAsync`، `UpdatePermissionRecordAsync` و `DeletePermissionRecordAsync` اضافه شد تا هرگونه تغییر مجوز در `/Admin/Security/Permissions` بلافاصله بدون کشِ قدیمی اعمال شود.
  - در `SecurityController.cs` تزریق `ILogger` به `ILogger<SecurityController>` اصلاح شد و ریدایرکت‌های هاردکد شده به `https://sitegeek.com` در `AccessDenied` به نمایش View محلی تغییر یافتند.
  - در `StandardPermissionProvider.cs` مجوزهای جاافتادهٔ ادمین (`ManageCustomerClub`، `DeleteCustomerClub`، `ManageFestivals`، `ManageSMSAccounts`، `SendMarketingSMS`، `ManageSMSTemplates`، `ManageUrlRedirect`، `SellerInsertToCustomerClub`، `SellerApproveCustomerClub`) به لیست پیش‌فرض نقش `Administrators` اضافه شدند.
- **تست خودکار:** فایل `Back-End/SiteGeek/tests/acl_and_gift_product_test.mjs` اضافه و اجرا شد.

---

## ۴۷. اصلاح جهت نمایش محصول هدیه (`X -> Y`) و اتصال واقعی جدول `GiftProduct` به صفحهٔ محصول

- **علت مشکل:**
  - در `ProductService.cs` متد `HasGiftProductByProductId` به اشتباه `x.ProductId2 == productId` را چک می‌کرد (برعکس: روی محصول هدیه Y مقدار `true` می‌داد به‌جای محصول اصلی X).
  - در `ProductsController.cs` (`6.API`) جدول `GiftProduct` اصلاً خوانده نمی‌شد و به جای آن یک هدیهٔ پیش‌فرض ساختگی («به‌همراه هدیه ویژه دای‌تک») برای همهٔ کالاهای دارای گارانتی برگردانده می‌شد.
- **راه‌حل:**
  - در `ProductService.cs` شرط `HasGiftProductByProductId` به `x.ProductId1 == productId` اصلاح شد.
  - در `ProductsController.cs` (`GET /api/products/{id}`) مخزن `IRepository<GiftProduct>` تزریق شد تا برای محصول X (`ProductId1 == id`)، محصول(های) هدیهٔ واقعی Y (`ProductId2`) همراه با `id`، نام واقعی و تصویر واقعی آن‌ها برگردانده شود و برای محصولاتی که هدیه ندارند `hasGift = false` باشد.
  - در `Front-End/Daitech/src/app/store/[id]/page.js` باکس «به‌همراه هدیه» فقط بر اساس `Boolean(product.hasGift)` نمایش داده می‌شود و تصویر، نام واقعی محصول هدیه (Y) و لینک مستقیم به صفحهٔ Y را نشان می‌دهد.
- **تست خودکار:** فایل `Back-End/SiteGeek/tests/gift_product_direction_test.mjs` اضافه و اجرا شد.

---

## ۴۸. نمایش محصول هدیه به صورت آیتم مستقل و رایگان در سبد خرید و ثبت سفارش

- **بک‌اند (`StorefrontController.cs` و `CheckoutController.cs`):**
  - در `GET /api/cart` برای هر محصول اصلی موجود در سبد خرید (`ProductId1`)، محصولات هدیهٔ متصل (`ProductId2`) بلافاصله کنار محصول اصلی با `isGift: true`، `effectivePrice: 0`، `lineTotal: 0`، تعداد همگام با محصول اصلی و `giftForTitle` برگردانده می‌شوند (بدون افزودن هیچ هزینه‌ای به مبلغ کل سبد خرید و بدون حذف/تغییر جداگانه).
  - در `CheckoutController.PlaceOrder` نیز محصولات هدیه با قیمت `0` به عنوان `OrderItem` در سفارش ثبت می‌شوند تا در فاکتور و پنل ادمین نیز قابل مشاهده باشند.
- **فرانت‌اند (`CartItem.js` و `cartMenu.js`):**
  - کارت اختصاصی برای آیتم‌های `isGift` در صفحهٔ `/cart` و منوی کشویی سبد خرید طراحی شد: بج **«هدیه رایگان»**، زیرعنوان **«هدیه همراه با خرید: {نام محصول اصلی}»**، تعداد همگام با محصول اصلی، قیمت خط‌خوردهٔ کالا و نشان سبز **«✓ رایگان (بدون هزینه)»**.
- **تست خودکار:** فایل `Front-End/Daitech/tests/cart_gift_item.test.mjs` اضافه و اجرا شد.

---

## ۴۹. یکپارچه‌سازی کامل سیستم اندازه‌گیری متریک در کل سایت (دیتابیس، پنل ادمین و فروشگاه)

- **دیتابیس و تنظیمات پایه (`MeasureWeight`, `MeasureDimension`, `MeasureSettings`):**
  - واحدهای امپریال (`ounce`، `lb`، `inch`، `feet`) حذف و واحدهای متریک فارسی جایگزین شدند:
    - **وزن:** **کیلوگرم** (`kg`، ضریب `1`، واحد پایه `BaseWeightId`) و **گرم** (`grams`، ضریب `1000`).
    - **ابعاد:** **سانتی‌متر** (`centimetres`، ضریب `1`، واحد پایه `BaseDimensionId`)، **میلی‌متر** (`millimetres`، ضریب `10`) و **متر** (`meters`، ضریب `0.01`).
- **بک‌اند و نصب اولیه:**
  - `InstallRequiredData.cs` به‌گونه‌ای اصلاح شد که در نصب‌های تازه نیز صرفاً واحدهای متریک ایجاد شوند.
  - متد `EnsureMetricMeasuresAsync` به `DaitechPersianLocalizationSeeder.cs` اضافه شد تا در هر بار بالا آمدن سرور، واحدهای متریک و تنظیمات پایه تضمین شوند.
  - در `Decimal.cshtml`، `DecimalNullable.cshtml`، `Int32.cshtml` و `Int32Nullable.cshtml` (EditorTemplates مربوط به Kendo NumericTextBox) انکودینگ پسوندهای فارسی به `JsonSerializer.Serialize` با `UnsafeRelaxedJsonEscaping` اصلاح شد تا پسوندهای فارسی مانند `کیلوگرم` و `سانتی‌متر` بدون خراب‌شدن HTML Entity (`&0x644`) نمایش داده شوند.
  - در `ProductsController.cs` (`GET /api/products/{id}`) فیلدهای `weight`، `length`، `width`، `height` به همراه `weightUnit = "کیلوگرم"` و `dimensionUnit = "سانتی‌متر"` برگردانده می‌شوند.
- **فرانت‌اند (`Front-End/Daitech/src/app/store/[id]/page.js`):**
  - در جدول مشخصات فنی صفحهٔ محصول، وزن و ابعاد ثبت‌شده در ادمین با واحدهای **کیلوگرم** و **سانتی‌متر** نمایش داده می‌شوند.
- **تست خودکار:** فایل `Back-End/SiteGeek/tests/metric_system_test.mjs` اضافه و اجرا شد.

---

## ۵۰. اصلاح غلط املایی «هیچ‌کام» به «هیچ‌کدام» در عملیات کمبود موجودی و مینیمال‌سازی فرم‌های ساخت/ویرایش محصول

- **اصلاح بومی‌سازی (`daitech-admin-fa.json`, `fa-IR.sitegeekres.xml`, `LocaleStringResource`):**
  - گزینهٔ اشتباه «هیچ‌کام» در `LowStockActivity.Nothing` به **«هیچ‌کدام»** اصلاح شد (در کنار «غیرفعال کردن دکمه خرید» و «عدم انتشار»).
  - کلید `admin.catalog.products.fields.lowstockactivity` نیز به فارسی **«عملیات در زمان کمبود موجودی»** اصلاح گردید.
- **مرتب‌سازی و مینیمال‌سازی ورودی‌های فرم محصول (`daitech-rtl.css`):**
  - ارتفاع و عرض یکدست (`40px`، `max-width: 440px`)، حاشیهٔ ظریف (`#dde3ec`، `rounded 10px`)، فوکوس نارنجی دای‌تک، فلش SVG مینیمال برای `<select>`ها (حذف کشیدگی و فلش زشت پیش‌فرض)، ترازبندی عمودی برچسب‌ها، چک‌باکس با رنگ نارنجی برند و خطوط جداکنندهٔ ملایم در بخش موجودی (`#product-inventory-area`) و ارسال (`#product-shipping`) اعمال شد.
- **تست خودکار:** فایل `Back-End/SiteGeek/tests/inventory_lowstock_ui_test.mjs` اضافه و اجرا شد.

---

## ۵۱. افزودن مجموعه کامل رنگ‌های استاندارد ماشین‌های اداری با کد رنگ Hex در ویژگی‌های محصول

- **مقادیر از پیش تعریف‌شدهٔ ویژگی «رنگ» (`PredefinedProductAttributeValue` / `ProductAttributeId = 1`):**
  - ۱۸ رنگ استاندارد و تخصصی ماشین‌های اداری (ویدئو پروژکتور، پرینتر، اسکنر، فتوکپی، برد هوشمند، مانیتور و تجهیزات اداری) همراه با کد رنگ دقیق Hex (`#RRGGBB`) در دیتابیس ثبت و در سیدر استارتاپ `DaitechPersianLocalizationSeeder.EnsureOfficeMachineColorsSeededAsync` نیز به صورت Idempotent تعریف شد:
    - سفید (`#FFFFFF`)، مشکی (`#111827`)، مشکی مات (`#1F2937`)، مشکی پیانویی (`#0A0A0A`)، خاکستری روشن (`#D1D5DB`)، خاکستری/طوسی (`#6B7280`)، نوک‌مدادی (`#374151`)، نقره‌ای (`#C0C0C0`)، تیتانیومی/خاکستری فضایی (`#525866`)، سفید صدفی/شیری (`#F5F5F0`)، کرم اداری/بژ (`#E5DEC9`)، سفید و مشکی (`#2D3138`)، سفید و خاکستری (`#9CA3AF`)، سرمه‌ای (`#1E3A5F`)، آبی کاربنی (`#2563EB`)، قرمز (`#DC2626`)، طلایی شامپاینی (`#D4AF37`)، سبز زیتونی اداری (`#2F6F4E`).
- **اتصال خودکار کد رنگ هنگام تعریف محصول (`ProductController.cs`):**
  - هنگام افزودن ویژگی «رنگ» به یک محصول، `ColorCode` به‌صورت خودکار در `ProductAttributeValue.ColorSquaresRgb` کپی می‌شود.
- **نمایش بصری کد رنگ در پنل ادمین (`_CreateOrUpdate.PredefinedValues.cshtml`):**
  - ستون **«کد رنگ»** با دایرهٔ نمایش رنگ واقعی + کد `#RRGGBB` در جدول مقادیر از پیش تعریف‌شده (`/Admin/ProductAttribute/Edit/1`) اضافه شد.
- **تست خودکار:** فایل `Back-End/SiteGeek/tests/office_machine_colors_test.mjs` اضافه و اجرا شد.

---

## ۵۲. راست‌چین‌سازی و نرمال‌سازی فارسی تمام ویرایشگرهای متن (TinyMCE RichEditor) و Textareaها در کل پنل ادمین

- **ویرایشگر متن پیشرفته (`RichEditor.cshtml` و `tinymce-fa-content.css`):**
  - تشخیص خودکار زبان راست‌چین (`workContext.GetWorkingLanguageAsync().Rtl`) و تنظیم `directionality: "rtl"` و زبان فارسی `fa_IR` برای نوار ابزار TinyMCE در کل پنل ادمین (توضیحات کامل محصول، دسته‌بندی‌ها، برندها، ویژگی‌های محصول، مطالب بلاگ، صفحات موضوعی، قالب‌های ایمیل/پیامک و...).
  - بارگذاری فونت فارسی `yekanbakh` و استایل تایپوگرافی استاندارد فارسی (`tinymce-fa-content.css` با `direction: rtl`، `text-align: right`، فاصلهٔ خطوط `1.9`، لیست‌ها، نقل‌قول و جداول راست‌چین) داخل iframe ویرایشگر.
  - نرمال‌سازی خودکار حروف عربی به فارسی (`ي` ← `ی`، `ك` ← `ک`، `ۀ` ← `ه`) هنگام Paste و Blur.
- **تمام باکس‌های متنی ساده (`daitech-rtl.css` و `_AdminScripts.cshtml`):**
  - استایل مینیمال و یکدست برای قاب `.tox.tox-tinymce` و تمامی `textarea.form-control`های پنل ادمین (`direction: rtl`، `text-align: right`، فونت `yekanbakh`، گردی `10px`، فوکوس نارنجی دای‌تک) به همراه نرمال‌سازی خودکار حروف فارسی در Textareaها.
- **تست خودکار:** فایل `Back-End/SiteGeek/tests/admin_rtl_editors_test.mjs` اضافه و اجرا شد.

---

## ۵۳. افزودن Color Picker و ورودی کد رنگ Hex در کنار رنگ‌های از پیش تعریف‌شده برای «رنگ شاخص» محصول

- **تغییرات (`_CreateOrUpdate.Info.cshtml` و `ProductModelFactory.cs`):**
  - کنترل «رنگ شاخص» در ساخت و ویرایش محصول به یک کنترل ترکیبی و همگام (Two-Way Synced) ارتقا یافت:
    - منوی کشویی رنگ‌های از پیش تعریف‌شده (`#ColorPresetSelect`) شامل ۱۸ رنگ استاندارد ماشین‌های اداری + گزینهٔ «رنگ سفارشی (Color Picker)».
    - انتخابگر رنگ بصری (`<input type="color" id="ColorPickerInput">`) برای انتخاب هر رنگ دلخواه.
    - ورودی متنی کد رنگ هگز (`#ColorHexInput` با فرمت `#RRGGBB`) و دکمهٔ پاک‌کردن رنگ (`×`).
    - همگام‌سازی خودکار با فیلد مخفی `name="Color"` جهت ثبت دقیق در دیتابیس.
  - باگ معکوس بودن شرط `Selected` در `ProductModelFactory.cs` برای رنگ انتخاب‌شده نیز اصلاح شد.
- **تست خودکار:** فایل `Back-End/SiteGeek/tests/product_color_picker_test.mjs` اضافه و اجرا شد.

---

## ۵۴. یکپارچه‌سازی نمایش قیمت با جداکننده سه رقم سه رقم در تمام پنل ادمین

- **ورودی‌های عددی Kendo NumericTextBox (`Decimal.cshtml`, `DecimalNullable.cshtml`, `Double.cshtml`):**
  - فرمت از `#.####` (بدون جداکننده هزارگان) به **`#,##0.####`** تغییر یافت تا تمامی قیمت‌ها، هزینه‌ها، تخفیف‌ها و مقادیر عددی در صفحات ساخت/ویرایش محصول، تخفیف، سفارش، کارت هدیه و تنظیمات به‌صورت تمیز و سه‌رقم‌سه‌رقم جدا نمایش داده شوند (مثلاً `439,000,000 ریال`).
- **جداول لیست محصولات و ترکیب ویژگی‌ها (`_AdminScripts.cshtml`, `Product/List.cshtml`, `_CreateOrUpdate.ProductAttributes.Combinations.cshtml`):**
  - تابع کمکی سراسری `window.formatDaitechNumber` در `_AdminScripts.cshtml` اضافه شد.
  - رندررهای قیمت (`renderColumnPrice`، `renderColumnOldPrice` و `renderProductAttributesCombinationsColumnPrice`) به نمایش تمیز `dir="ltr"` با `tabular-nums` و جداکنندهٔ سه‌رقم‌سه‌رقم ارتقا یافتند.
- **ارز پایه (`Currency`):**
  - `ریال ایران (IRR)` با فرمت `#,##0 ریال` فعال و تایید شده است (بنابراین `PriceFormatter` در لیست سفارشات، کارت‌های هدیه، کیف پول، گزارش‌ها و سبدهای خرید نیز به‌طور خودکار سه‌رقم‌سه‌رقم نمایش می‌دهد).
- **تست خودکار:** فایل `Back-End/SiteGeek/tests/admin_price_formatting_test.mjs` اضافه و اجرا شد.

---

## ۵۵. بازطراحی برچسب‌های محصول و پشتیبانی سراسری از کاراکتر/اعداد فارسی و انگلیسی در تمام ورودی‌های ادمین

- **زیباسازی و کاربرپسندسازی برچسب‌های محصول (`daitech-rtl.css`, `_CreateOrUpdate.Info.cshtml`):**
  - استایل مدرن و راست‌چین برای `.tag-editor` طراحی شد (چیدمان Flex با `gap`، پس‌زمینه سفید با حاشیه گرد `10px`، فوکوس نارنجی `#F57313`، برچسب‌های کپسولی نارنجی‌ملایم با دکمه حذف دایره‌ای و افکت hover، منوی پیشنهادی `.ui-autocomplete` مدرن با سایه نرم و متن راست‌چین).
  - در `_CreateOrUpdate.Info.cshtml` گزینه `delimiter` به `',،;'` (پشتیبانی از کامای انگلیسی، کامای فارسی `،` و `;`) و `forceLowercase: false` (حفظ حروف بزرگ انگلیسی مثل `4K` و `HDMI`) تغییر یافت و راهنمای کوتاه `.dt-tags-hint` زیر فیلد اضافه شد.
- **پشتیبانی سراسری از اعداد و کاراکترهای فارسی و انگلیسی (`_AdminScripts.cshtml`):**
  - کش‌بستر CSS به `?v=daitech12` ارتقا یافت.
  - تابع کمکی `window.toEnglishDigits` و شنونده‌های سراسری در فاز Capture برای `keydown`، `paste`، `input` و `submit` اضافه شدند تا تمامی فیلدهای عددی (شامل `Kendo NumericTextBox`، `type="number"`، `data-val-number`، `data-val-digits` و `inputmode="numeric|decimal"`) بدون نیاز به تغییر زبان کیبورد، اعداد فارسی (`۰-۹`)، عربی (`٠-٩`)، ممیز فارسی (`٫`) و جداکننده هزارگان فارسی (`٬`) را فوراً و بی‌دردسر بپذیرند.
  - متدهای `number`، `digits`، `min`، `max` و `range` در `jQuery.validator.methods` برای پذیرش اعداد فارسی/عربی و کامای هزارگان wrap شدند.
- **تست خودکار:** فایل `Back-End/SiteGeek/tests/admin_tags_and_digits_test.mjs` اضافه و با موفقیت اجرا شد.

---

## ۵۶. حذف مقادیر پیش‌فرض ساختگی (Fallback) از صفحه جزئیات محصول (PDP)

- **صفحه محصول (`Front-End/Daitech/src/app/store/[id]/page.js`):**
  - آرایه‌های هاردکدشده `defaultHeroCards`، `fallbackOpticalSpecs` و `productHighlights` پیش‌فرض (تکنولوژی 3LCD، رزولوشن `3840 × 2160`، روشنایی `۴۵۰۰ لومن`، کنتراست `1:2,500,000`، `Google TV` و...) حذف شدند.
  - اکنون کارت‌های بالای صفحه و بخش ویژگی‌های تیک‌دار **فقط** در صورت ثبت داده واقعی در پنل ادمین نمایش داده می‌شوند.
  - در جدول مشخصات فنی (`specRows`)، مقادیر پیش‌فرض ساختگی برند («دای‌تک»)، دسته‌بندی («ویدئو پروژکتور») و گارانتی («گارانتی خدمات ۲۴ ماهه دای‌تک») حذف شدند و هر سطر تنها در صورت وجود مقدار واقعی درج می‌شود.
- **بخش تب‌های جزئیات (`Front-End/Daitech/components/productDetail/ProductDetailsTabsSection.js`):**
  - `fallbackPerItem` برای محصولات باندل و متن ثابت `fallbackDescription` برای محصولات بدون توضیحات حذف شدند.
  - در صورت خالی بودن توضیحات محصول، پیام تمیز «توضیحاتی برای این محصول ثبت نشده است.» نمایش داده می‌شود و دکمه «مشاهده بیشتر» مخفی می‌ماند.
- **جلوگیری از تزریق دیتای ساختگی توسط Seeder بک‌اند (`DaitechCatalogSeeder.cs`) و حذف `DT-{id}`:**
  - `DaitechCatalogSeeder.cs` هنگام بالا آمدن `backend` برای محصولات ساخته‌شده توسط ادمین که در لیست دمو (`skuProfiles`) نبودند، به‌صورت خودکار ۴ مشخصه فنی ثابت (`3LCD / DLP حرفه‌ای` و...) و `Highlights` ساختگی در دیتابیس درج می‌کرد؛ این رفتار متوقف شد (`if (!skuProfiles.TryGetValue(...)) continue;`).
  - رکوردهای ساختگی محصول شماره `9` از جداول `Product_SpecificationAttribute_Mapping` (۴ ردیف) و `GenericAttribute` (۱ ردیف `Highlights`) پاکسازی شدند.
  - ساخت شناسه جعلی `DT-${product.id}` در نبود `SKU` از صفحه محصول حذف شد.
- **تست خودکار:** فایل `Front-End/Daitech/tests/pdp_no_fake_fallbacks.test.mjs` اضافه و اجرا شد.

---

## ۵۷. هماهنگ‌سازی ساعت و چیدمان فوتر پنل ادمین با زمان سیستم کاربر

- **ساعت زنده فوتر (`_AdminLayout.cshtml`):**
  - محاسبهٔ ایستا با زمان سرور (`dateTimeHelper.ConvertToUserTimeAsync(DateTime.Now)`) حذف شد تا ساعت فوتر دیگر به تایم‌زون سرور/کانتینر وابسته نباشد.
  - اکنون `#daitech-footer-clock` به‌صورت زنده (به‌روزرسانی هر ۱ ثانیه) تاریخ شمسی (`Intl.DateTimeFormat('en-US-u-ca-persian')`) و ساعت محلی سیستم کاربر (`new Date()`) را نمایش می‌دهد (در حالت انگلیسی نیز تاریخ میلادی و ارقام لاتین نمایش داده می‌شود).
  - تراز سه ستون فوتر در دسکتاپ راست‌چین اصلاح شد (`text-md-right` / `text-center` / `text-md-left`).
- **تست خودکار:** فایل `Back-End/SiteGeek/tests/admin_footer_clock_test.mjs` اضافه و اجرا شد.

---

## ۵۸. بازبینی کامل و رفع جامع مشکلات محصولات باندل (محصول گروهی) در پنل ادمین و API فروشگاه

- **رفع مخفی‌شدن کارت‌های قیمت، موجودی و ارسال برای محصولات باندل (`_CreateOrUpdate.Info.cshtml`):**
  - در تابع `toggleProductType`، کارت‌های `product-price`، `product-inventory` و `product-shipping` برای `ProductType.GroupedProduct` فعال نگه داشته شدند تا ادمین بتواند قیمت باندل، قیمت خط‌خورده (تخفیف/صرفه‌جویی)، موجودی انبار و مشخصات ارسال باندل را مستقیماً تنظیم کند.
- **معماری چندبه‌چند (Many-to-Many) برای اقلام باندل (`ProductController.cs`, `ProductModelFactory.cs`, `AssociatedProductModel.cs`):**
  - لیست مرتب اقلام باندل در `RequiredProductIds` ذخیره می‌شود (با حفظ سازگاری کامل با `ParentGroupedProductId`های قبلی)؛ بنابراین یک محصول ساده می‌تواند همزمان عضو چند باندل باشد بدون آنکه از باندل دیگر حذف شود یا از لیست محصولات فروشگاه ناپدید گردد.
  - در `ProductModelFactory.SearchProductsAsync` پارامتر `hasparent: true` فعال شد تا محصولات عضو باندل هرگز از `/Admin/Product/List` غیب نشوند و `StockQuantityStr` برای محصولات باندل هم محاسبه شود.
  - جلوگیری از افزودن خود باندل یا باندل تودرتو (`GroupedProduct` داخل `GroupedProduct`)، حفظ اقلام باندل هنگام ذخیره فرم اصلی ویرایش محصول (`Edit [HttpPost]`)، و پاکسازی خودکار مراجع قدیمی هنگام حذف باندل یا تغییر نوع محصول به ساده.
- **ارتقای رابط کاربری جدول اقلام باندل و مودال درون‌صفحه‌ای افزودن محصول (`_CreateOrUpdate.Info.cshtml`, `AssociatedProductAddPopup.cshtml`, `ProductController.cs`, `admin.common.js`):**
  - جایگزینی پاپ‌آپ قدیمی `window.open` با **مودال درون‌صفحه‌ای Bootstrap (`#daitech-bundle-add-modal`) + اکشن AJAX (`AssociatedProductAddAjax`)** دارای جستجوی لحظه‌ای، نمایش قیمت سه‌رقمی، موجودی، نشان «عضو فعلی»، بسته‌شدن فوری و رفرش آنی جدول اقلام و نوار خلاصه باندل بدون ریلود صفحه (به‌همراه اصلاح کامل `AssociatedProductAddPopup` و تایپوی `OpenWindow` به‌عنوان مسیر پشتیبان).
  - افزودن نوار خلاصه زنده باندل (تعداد اقلام، جمع قیمت تکی به ریال، کمترین موجودی) و دکمه یک‌کلیک **«تنظیم قیمت خط‌خورده و موجودی از اقلام باندل»** (که همزمان حالت ردیابی موجودی را به `ManageStock` تغییر می‌دهد تا فیلد موجودی بلافاصله نمایان شود).
  - افزودن ستون‌های کد کالا (`SKU`)، قیمت سه‌رقمی، موجودی رنگی و وضعیت انتشار به جدول `#associatedproducts-grid`.
  - رفع نمایش متن اضافی «مرتبط شده به محصول» زیر محصولات آزاد در پاپ‌آپ.
- **لیست محصولات، آیکون‌ها، استایل و فارسی‌سازی کامل (`List.cshtml`, `_Table.Definition.cshtml`, `daitech-rtl.css?v=daitech13`, `DaitechPersianLocalizationSeeder.cs`):**
  - نمایش قیمت سه‌رقمی و نشان نارنجی `باندل` کنار نام محصولات باندل در `/Admin/Product/List`.
  - اصلاح آیکون‌های FontAwesome 5 در `_Table.Definition.cshtml` (`fa-pencil-alt` و `fa-trash-alt`) و یکنواخت‌سازی ارتفاع و فلش `<select>`ها در کل پنل ادمین.
  - فارسی‌سازی کامل عناوین و پیام‌های باندل (`محصولات داخل باندل`، `افزودن محصول به باندل`، `قالب محصول ساده`، `قالب محصول گروهی (باندل)`، `شناسه کالا (SKU)`، `مشخصات فنی`، `نمایش`، `به‌روزرسانی`، `انصراف`).
- **هماهنگی API فروشگاه و امنیت سبد خرید (`ProductsController.cs`, `StorefrontController.cs`):**
  - حذف fallback اشتباه `RelatedProductIds` به‌عنوان اقلام باندل، محاسبه خودکار قیمت و صرفه‌جویی باندل (و fallback امن به جمع قیمت اقلام در نبود قیمت دستی)، fallback تصویر باندل به اولین محصول زیرمجموعه، و جلوگیری از افزودن محصول یا باندل `۰ تومانی` به سبد خرید.
- **تست خودکار:** فایل `Back-End/SiteGeek/tests/admin_bundle_products_test.mjs` اضافه و اجرا شد.

---

## ۵۹. خروجی و بارگذاری هوشمند اکسل سراسری برای تمامی جداول پنل ادمین (فونت Vazirmatn، راست‌چین فارسی، ویرایش کامل محصولات و گزارش دقیق خطاها)

- **موتور استایل و خوانش اکسل فارسی (`ExcelStyleHelper.cs`, `ExcelImportReport.cs`):**
  - اعمال سراسری چیدمان راست‌به‌چپ (`RightToLeft = true`)، فونت استاندارد **`Vazirmatn`** روی تمام سلول‌ها، هدر تیره با نوار نارنجی دای‌تک، فریز سطر عنوان، AutoFilter، رنگ‌بندی راه‌راه سطرها، جداکننده سه‌رقمی اعداد روی فیلدهای غیرشناسه، تبدیل خودکار مقادیر بولی به `بله` / `خیر`، تبدیل تاریخ‌ها به **شمسی (`yyyy/MM/dd HH:mm`)** و محاسبه عرض ستون‌ها بدون وابستگی به GDI+ (سازگار کامل با کانتینر لینوکسی داکر).
  - پارسر هوشمند ورودی اکسل با پشتیبانی از اعداد فارسی (`۰-۹`) و انگلیسی، جداکننده‌های هزارگان و اعشار فارسی/انگلیسی، تاریخ‌های شمسی و میلادی و مقادیر بولی فارسی و انگلیسی.
- **ارتقای تمام خروجی‌های اکسل قبلی (`PropertyManager.cs`, `ExportManager.cs`):**
  - اتصال `PropertyManager` و هر ۳ خروجی مستقیم `ExportManager` به `ExcelStyleHelper.ApplyPersianVazirmatnStyle`؛ اصلاح باگ نمایش عدد خام `ToOADate()` برای تاریخ سفارشات و فارسی‌سازی وضعیت سفارش/پرداخت/ارسال.
- **سرویس جامع اکسل پنل ادمین (`IAdminUniversalExcelService.cs`, `AdminUniversalExcelService.cs`, `AdminUniversalExcelService.Products.cs`, `AdminExcelController.cs`, `SiteGeekPresentationStartup.cs`):**
  - **پوشش کامل محصولات (۹۵ ستون — تمام فیلدها به جز تصاویر):** شامل شناسه، نام، SKU، نوع محصول، باندل (`RequiredProductIds`)، توضیحات کوتاه و کامل، دسته‌بندی‌ها، برندها، گارانتی، رنگ شاخص، برچسب‌ها، امتیاز باشگاه مشتریان، مشخصات فنی (`نام: مقدار; ...`)، قیمت‌ها، مدیریت موجودی و انبار، وزن و ابعاد متریک، مالیات، ارسال، تاریخ‌ها، وضعیت انتشار و سئو (`SeName`، متا تگ‌ها).
  - **پوشش بیش از ۵۵ جدول پنل ادمین + خروجی گزارش‌های محاسباتی (`ExportClientTable`):** هندلر اختصاصی برای محصولات، دسته‌بندی‌ها، برندها، سفارشات، مشتریان، بلاگ، پیام‌های تماس، خرید سازمانی، درخواست محصول و گزارش نارضایتی + موتور جنریک برای سایر جداول (تخفیف‌ها، کارت هدیه، بازاریابان، فروشندگان، دیدگاه‌ها، گارانتی، ترکیبات ویژگی محصول، ارزها، استان/شهر، انبار، روش ارسال، جشنواره‌ها، خبرنامه، ریدایرکت، سئو، مرجوعی، باشگاه مشتریان، کیف پول، زبان‌ها، ترجمه‌ها، پیامک، ایمیل، تنظیمات و لاگ‌ها) با محافظ رشته‌های غیرتهی PostgreSQL و پاکسازی خودکار کش.
  - **بارگذاری انعطاف‌پذیر با رد کردن ستون‌های ناموجود:** در صورت نبود هر ستون در فایل اکسل، آن فیلد بدون تغییر مقدار فعلی دیتابیس رد می‌شود؛ ستون‌های ناشناخته گزارش و نادیده گرفته می‌شوند و هر ردیف به‌صورت ایزوله اعتبارسنجی می‌گردد.
  - اتصال مجدد دکمه‌های اکسل قبلی در `ProductController`، `CategoryController`، `ManufacturerController`، `OrderController` و `CustomerController` به سرویس جدید (با انتقال گزارش از طریق `TempData["DaitechExcelImportReport"]` یا JSON).
- **نوار ابزار سراسری و مودال گزارش کامل روی سایت (`_AdminExcelTools.cshtml`, `_AdminLayout.cshtml`, `_AdminScripts.cshtml`, `daitech-rtl.css?v=daitech14`):**
  - تزریق خودکار نوار ابزار «خروجی اکسل» و «به‌روزرسانی با اکسل» بالای **تمامی جداول پنل ادمین** (جداول DataTables، جداول ساده Razor و جداول گزارش خواندنی).
  - مودال بارگذاری اکسل دارای لینک دانلود الگوی فعلی، Drag & Drop، رفرش خودکار جدول پس از به‌روزرسانی و **پنل گزارش کامل نتیجه** شامل ۴ کارت آماری (کل ردیف‌ها، به‌روزرسانی موفق، رکورد جدید، دارای خطا)، نشانگر ستون‌های اعمال‌شده/ردشده، جدول تفکیکی ردیف‌های مشکل‌دار (`ردیف اکسل`، `شناسه/عنوان`، `دلیل دقیق مشکل`) و دکمه کپی گزارش خطاها.
- **تست خودکار و بررسی زنده:** فایل `Back-End/SiteGeek/tests/admin_universal_excel_test.mjs` اضافه و اجرا شد؛ خروجی `.xlsx` بخش‌های مختلف از نظر وجود `Vazirmatn` و `rightToLeft="1"` در XML بررسی و بارگذاری جزئی محصول (با ردیف سالم و ردیف‌های خطادار) به صورت زنده تست و ریستور شد.

---

## ۶۰. پیاده‌سازی سیستم داینامیک سرویس‌دهندگان پیامک (کاوه‌نگار، SMS.ir و ملی‌پیامک)، مدیریت چندخطی و مرکز ارسال پیامک

- **معماری داینامیک تنظیمات ارائه‌دهندگان و چند شماره خط (`SmsProviderModels.cs`, `SmsProviderConfigService.cs`):**
  - تعریف رجیستری فراداده‌ای `SmsProviderSchemaRegistry` مطابق مستندات رسمی هر سه سرویس:
    - **کاوه‌نگار (`Kavenegar`):** احراز هویت `ApiKey` در مسیر URL، `BaseUrl`، `DefaultVerifyTemplate`، `VerifyDeliveryType` (`sms`/`call`) و `TimeoutSeconds`.
    - **SMS.ir (`SmsIr` — REST v1):** احراز هویت هدر `X-API-KEY`، `BaseUrl`، `DefaultTemplateId`، `DefaultParameterName` و `TimeoutSeconds`.
    - **ملی‌پیامک (`Melipayamak`):** پشتیبانی از هر دو نسخه رسمی **REST کلاسیک** (`rest.payamak-panel.com` با `Username` + `Password`/`ApiKey` + `IsFlash`) و **کنسول جدید** (`console.melipayamak.com` با `ApiToken`) به‌همراه `DefaultBodyId` و `BaseUrl`.
  - امکان تعریف **نامحدود شماره خط ارسال‌کننده** برای هر ارائه‌دهنده (`SmsSenderLine`: شماره خط، عنوان/برچسب، نوع خط `خدماتی`/`تبلیغاتی`/`اشتراکی`، خط پیش‌فرض و وضعیت فعال/غیرفعال) همراه با اعتبارسنجی جلوگیری از خط تکراری و نبود فیلدهای الزامی.
  - پشتیبانی از حالت آزمایشی (**Sandbox Mode**) برای تست کامل بدون کسر اعتبار واقعی.
- **درایورهای رسمی ارتباط با وب‌سرویس و دیسپچر مرکزی (`KavenegarSmsProvider.cs`, `SmsIrSmsProvider.cs`, `MelipayamakSmsProvider.cs`, `SmsGatewayDispatcher.cs`, `SMSSender.cs`, `SMSAccountService.cs`, `WorkflowSMSService.cs`, `SiteGeekStartup.cs`):**
  - پیاده‌سازی کامل متدهای ارسال ساده، ارسال الگویی/خدماتی (OTP/Verify)، استعلام اعتبار و استعلام وضعیت تحویل برای هر سه ارائه‌دهنده به‌همراه ترجمه فارسی کدهای خطای رسمی هر سرویس.
  - نرمال‌سازی خودکار شماره‌های موبایل ایران (تبدیل ارقام فارسی، `+98`، `0098` و `9...` به `09...`)، ثبت خودکار تاریخچه ارسال در `QueuedSMS` با شماره خط دقیق، و رفع باگ‌های قدیمی `SMSSender`، `SMSAccountService.GetIsDefaultSMSAccount` و `SMSController.Delete`.
- **رابط کاربری داینامیک پنل ادمین و مرکز ارسال پیامک (`SMSController.cs`, `SMSTemplateController.cs`, `QueuedSMSController.cs`, `AdminMenu.cs`, `Views/SMS/*`, `Views/SMSTemplate/_CreateOrUpdate.cshtml`, `Views/QueuedSMS/*`, `daitech-rtl.css?v=daitech16`):**
  - بازطراحی فرم افزودن/ویرایش حساب پیامکی با کارت‌های انتخاب ارائه‌دهنده، نمایش زنده مستندات REST، رندر ۱۰۰٪ داینامیک فیلدهای هر سرویس، جدول چندخطی شماره‌های ارسال‌کننده، استعلام اعتبار لحظه‌ای (`CheckCredit`) و ارسال پیامک آزمایشی با انتخاب خط.
  - ایجاد صفحه اختصاصی **«مرکز ارسال پیامک» (`/Admin/SMS/Send`)** با منوی جدید در سایدبار، انتخاب ارائه‌دهنده + لیست آبشاری (Cascading) شماره‌های خط فعال همان ارائه‌دهنده، انتخاب حالت ساده (با شمارنده کاراکتر/صفحه) یا الگویی، ارسال گروهی/نقش کاربری، حالت ارسال فوری یا صف و نمایش جدول گزارش لحظه‌ای هر گیرنده.
  - افزودن انتخاب خط اختصاصی به قالب‌های پیامک (`SMSTemplate`) و دکمه «ارسال فوری» به صف پیامک‌ها (`QueuedSMS`).
- **تست‌های خودکار و زنده:**
  - تست معماری و ساختار: `Back-End/SiteGeek/tests/admin_sms_providers_test.mjs`
  - تست زنده E2E (۹ سناریو با سرور شبیه‌ساز HTTP برای کاوه‌نگار، SMS.ir، ملی‌پیامک کلاسیک و ملی‌پیامک کنسول + چندخطی + Sandbox + صف + قالب): `Back-End/SiteGeek/tests/integration/test_sms_providers_e2e.py`
  - تست بصری مرورگر روی `/Admin/SMS/Create`، `/Admin/SMS/List` و `/Admin/SMS/Send` (با رفع خطای `<script type="application/json">`، رفع باگ jQuery Validate روی `TimeoutSeconds` و بهبود ریسپانسیو selectها).

---

## ۶۱. تکمیل قابلیت ایجاد در مدیریت محتوا، رفع کامل بارگذاری اکسل محصولات و تأییدیه مجدد حذف در سراسر پنل ادمین

- **قابلیت افزودن مورد جدید در تمامی بخش‌های مدیریت محتوا (`SMSTemplateController.cs`, `SMSTemplateService.cs`, `SMSTemplateModelFactory.cs`, `MessageTemplateController.cs`, `MessageTemplateModelFactory.cs`, `MessageTemplateValidator.cs`, `MessageTokenProvider.cs`, `Views/SMSTemplate/*`, `Views/MessageTemplate/*`):**
  - فعال‌سازی دکمه «افزودن جدید» در لیست قالب‌های پیامکی (`/Admin/SMSTemplate/List`)، اصلاح هایلایت منوی سایدبار (`SMS templates`)، مقداردهی پیش‌فرض فعال (`IsActive = true`) و رفع باگ قدیمی `SMSTemplateService.DeleteSMSTemplateAsync` که مانع حذف قالب پیامکی فعال یا آخرین قالب می‌شد.
  - پیاده‌سازی کامل جریان افزودن قالب جدید ایمیل/پیام (`/Admin/MessageTemplate/List` و `Create` GET/POST + نمای `MessageTemplate/Create.cshtml` + قابل ویرایش کردن فیلد `Name` هنگام ایجاد + رفع NullReference در `MessageTokenProvider.GetTokenGroups` برای قالب جدید).
  - بررسی و تأیید وجود و سلامت دکمه افزودن در سایر بخش‌های مدیریت محتوا (`Topic/List` و `Blog/BlogPosts`).
- **رفع کامل بارگذاری اکسل محصولات در تمام مرورگرها و مسیرها (`_AdminExcelTools.cshtml`, `AdminExcelController.cs`, `ProductController.cs`, `Views/Product/List.cshtml`):**
  - افزودن `@Html.AntiForgeryToken()` مستقیم درون فرم `#dt-universal-excel-form` (رفع خطای 400 در صفحات بدون فرم POST)، نگهداری فایل انتخابی/Drag&Drop در متغیر JS برای سازگاری کامل با Safari و macOS، افزودن دکمه صریح «انتخاب فایل از سیستم» (`#dt-excel-pick-btn`) و نمایش خطای فارسی درون‌مودال.
  - پشتیبانی رسمی از هر دو فرمت `.xlsx` و `.csv` (UTF-8 / BOM)، افزایش سقف آپلود به ۵۰ مگابایت، تشخیص فایل‌های قدیمی `.xls` یا خراب با پیام فارسی شفاف، رفع شناسه تکراری `#importexcelPrice-window` و پشتیبانی انعطاف‌پذیر `UpdatetExcelPrice` از فایل‌های اکسل عمومی محصولات.
- **سیستم سراسری تأیید مجدد حذف در کل پنل ادمین (`_AdminDeleteConfirmModal.cshtml`, `_AdminLayout.cshtml`, `Table.cshtml`, `SMS/_CreateOrUpdate.cshtml`, `FooterSettings/Index.cshtml`, `Topic/_CreateOrUpdate.TextTemplate.cshtml`, `Product/_CreateOrUpdate.SuggestionProducts.cshtml`, `CustomerClub/_CustomerClubLevels.cshtml`, `Common/_Maintenance.DBBackups.cshtml` و ۱۲ نمای دیگر):**
  - پیاده‌سازی مودال یکپارچه فارسی راست‌به‌چپ `window.daitechConfirmDelete` با فوکوس پیش‌فرض روی «انصراف» و رهگیر سراسری فرم‌های حذف (`data-dt-confirm-delete` و مسیرهای `/Delete`).
  - الزام تأیید مجدد حذف برای حذف شماره خط پیامکی (`.dt-line-remove`)، تمامی دکمه‌های حذف جداول DataTables (`RenderButtonRemove` در `Table.cshtml`)، بخش‌ها/لینک‌ها/مزایای فوتر، بخش‌های صفحات متنی، جشنواره محصول، بازه‌های باشگاه مشتریان، بکاپ دیتابیس و تمامی فرم‌های حذف سفارشی پنل.
- **تست‌های خودکار و زنده:**
  - افزودن و اجرای مجموعه تست E2E در `Back-End/SiteGeek/tests/admin_content_excel_delete_confirm.test.mjs` (۹/۹ تست PASS).
  - تست تعاملی مرورگر روی `/Admin/SMSTemplate/List`، `/Admin/MessageTemplate/List`، `/Admin/Product/List` (هر دو مسیر مودال سراسری و دکمه بالای صفحه)، `/Admin/SMS/Create` و `/Admin/FooterSettings` با ۰ خطای کنسول و ۰ خطای HTTP.

---

## ۶۲. رفع جامع تمامی مشکلات گزارش ممیزی کل سیستم (امنیت، بک‌اند، دیتابیس، پنل ادمین و فرانت‌اند)

- **دیتابیس، بوت سرویس API و امنیت پایه (`SiteGeekEngine.cs`, `ApplicationBuilderExtensions.cs`, `ServiceCollectionExtensions.cs`, `Program.cs`, `appsettings.json`, `HealthController.cs`, `DaitechCatalogSeeder.cs`, `DaitechPersianLocalizationSeeder.cs`, `ShippingMethodStateProvinceMappingMigration.cs`):**
  - تعمیر خودکار ستون‌های جدول `GiftProduct` (`ProductId1`, `ProductId2`, `DisplayOrder` از `citext` به `integer`) که باعث خطای ۵۰۰ در `/api/products/{id}`، `/api/cart` و `/Admin/Product/GiftProductList` می‌شد.
  - افزودن مایگریشن رسمی `ShippingMethodStateProvinceMappingMigration`، رفع `NullReferenceException` در `StartEngineAsync`، اصلاح Rate Limiter بر پایه IP واقعی کاربر با پالیسی‌های اختصاصی (`auth-strict`, `public-form`, `neshan-proxy`)، افزودن هدرهای امنیتی و هندلر سراسری JSON، حذف نشت جزئیات استثنا در `/api/health`، تنظیم `DisplayFullErrorStack: false` و `AllowedHosts` صریح (شامل `backend` برای پراکسی داخلی داکر).
- **امنیت API، پرداخت، کیف پول، سبد خرید، احراز هویت و ارسال (`AuthTokenHelper.cs`, `AuthController.cs`, `WalletController.cs`, `CheckoutController.cs`, `StorefrontController.cs`, `OrderInvoiceController.cs`, `AdminPaymentMethodsController.cs`, `BlogsController.cs`, `NeshanMapController.cs`, `ProductsController.cs`, `CorporateSalesController.cs`, `ProductRequestsController.cs`, `ContactController.cs`):**
  - بستن کامل باگ شارژ رایگان کیف پول (`POST /api/wallet/charge` اکنون نشست پرداخت امضاشده ایجاد کرده و به درگاه هدایت می‌کند + تایید اتمی و Idempotent در `/api/wallet/charge/verify` با `SemaphoreSlim`).
  - احراز هویت و کنترل مالکیت روی نشست‌های پرداخت سندباکس، عدم تسویه خودکار سفارش‌های آنلاین/اقساطی بدون تایید درگاه، محاسبه زنده قیمت محصول در سبد خرید و ثبت سفارش و محدود کردن ویژگی‌های انتخابی به همان محصول، قفل اتمی `OrderPlacementLock` و جلوگیری از ثبت آدرس یتیم در سفارش‌های ناموفق.
  - جایگزینی `GUID` مشترک مهمان با کوکی `HttpOnly` امضاشده `dt_guest_sid` (کش‌شده در سطح `HttpContext.Items`) برای جداسازی کامل سبد خرید و فاکتور مهمان‌ها.
  - باطل‌سازی فوری توکن‌های قبلی JWT در خروج و تغییر رمز (`IatMs <= RevokedBeforeMs`)، الزام تایید OTP برای تغییر شماره موبایل در پروفایل، اتصال ارسال OTP به `ISmsGatewayDispatcher` با سقف تلاش و کول‌داون، محافظت از مهر رسمی فاکتور در `/api/pictures/{id}` با هدرهای `nosniff` و `CSP: sandbox`، مسدودسازی آپلود SVG و بررسی Magic Bytes لوگوها، پاکسازی HTML در `BlogsController`، اتصال روش‌های ارسال به جداول ادمین (با محدودیت تهران برای اکسپرس)، کسر موجودی هدایا، ثبت امتیاز صرفاً پس از تسویه، پذیرش تلفن ثابت در خرید سازمانی و Seed خودکار ۴ مقاله فارسی بلاگ دای‌تک.
- **پنل ادمین (اکسل، مجوزها، گزارش‌ها، محدودیت پرداخت، نمودارها، ریسپانسیو و فارسی‌سازی):**
  - تغییر برچسب‌های ارزی اکسل از `(ریال)` به `(تومان)`، ماسک کردن رمزها و کلیدهای حساس در خروجی اکسل، جلوگیری از Formula Injection و مسدود کردن دستکاری مبالغ مالی سفارش در ورود اکسل.
  - رفع Path Traversal در بکاپ دیتابیس (`MaintenanceService.cs`, `CommonController.cs`)، بازگردانی بررسی مجوز در `PictureController` و `DownloadController` و `QueuedSMSController` و `RoxyFilemanController`، جلوگیری از Open Redirect در `SaveDownloadUrl`، محدودسازی کلیدهای `PreferencesController` و `[NonAction]` کردن `SetAsDefault`.
  - یکپارچه‌سازی آدرس فروشگاه (`Store.Url` ← `http://localhost:3000`) در `_AdminLayout` و تمامی صفحات ادمین (حذف `localhost:3001` و `ditech.ir`) و پاکسازی برندینگ `سایت‌گیک` و غلط‌های املایی و داده‌های تستی (`اشلق`/`مصطفی`).
  - بازنویسی `SalesSummaryReportAsync` با تاریخ دقیق شمسی (`PersianCalendar`) و محاسبه صحیح سود همه سفارش‌ها، رفع تکثیر ارقام در `CustomerReportService`، نمایش کامل درگاه‌های داینامیک دای‌تک در `/Admin/Payment/MethodRestrictions`، رفع خطاهای ۴۰۴ در `CustomerUser` و `CurrentWishlists` و بازطراحی `PageNotFound.cshtml`، اصلاح نمودارهای پیشخوان با تاریخ شمسی و مقادیر عددی، اصلاح کارت‌های پروفایل مشتری و باشگاه مشتریان، و رفع اسکرول افقی جداول ادمین در موبایل (`daitech-rtl.css?v=daitech17`).
- **فرانت‌اند (`Next.js 15` — امنیت XSS، قرارداد DTO، چک‌اوت، کیف پول، سئو و UX):**
  - ایجاد `src/utils/sanitizeHtml.js` و اعمال روی هر ۵ نقطه `dangerouslySetInnerHTML`.
  - اصلاح نگاشت فیلدهای علاقه‌مندی‌ها (`favorite.js`)، کارت‌های هدیه (`CheckoutModals.js`)، باشگاه مشتریان (`CartRankingBox.js`, `profile/page.js`)، خرید سازمانی (`CorporateSalesPageView.js`) و حذف داده‌های ساختگی از `orders.js`، `OrderInvoiceModal.js`، `order-response/page.js`، `OrderResponseView.js`، `store/[id]/page.js` و `OffersHeroBanner.js`.
  - پشتیبانی کامل پرداخت شارژ کیف پول در `/payment/sandbox` و ابطال کش تمام کوئری‌های مرتبط، غیرفعال‌سازی دکمه ثبت سفارش هنگام کمبود موجودی کیف پول یا عدم واجد شرایط بودن BNPL، افزودن دکمه حذف کد تخفیف و کارت هدیه، پاکسازی خودکار توکن منقضی در `axios.js` و حفظ مسیر `redirect` در `/login`.
  - تبدیل `src/app/layout.js` به Server Component با `metadata` و `viewport` استاندارد (حذف `<title>` تکراری)، افزودن انتخابگر ستاره امتیاز به فرم ثبت دیدگاه، حذف پرکردن ردیف‌های دسته‌بندی با محصولات نامرتبط در `productSlider.js`، اصلاح فونت `.faNum` و حذف فایل‌های مرده بلااستفاده.
- **تست و تأیید نهایی:**
  - اجرای ۲۲ تست خودکار یکپارچه روی API، پنل ادمین و SSR فرانت‌اند: **۲۲/۲۲ PASS (۰ خطا)**.
  - بررسی زنده در مرورگر روی فروشگاه (`http://localhost:3000` در دسکتاپ `1440×900` و موبایل `390×844`) و پنل ادمین (`http://localhost:5002/Admin` در دسکتاپ `1440×900` و موبایل `375×812`): **۱۲/۱۲ PASS با ۰ خطای کنسول، ۰ خطای HTTP و ۰ سرریز افقی**.

---

## ۶۳. حذف کامل دکمه‌ها و مودال‌های قدیمی دانلود و آپلود اکسل/CSV از تمام بخش‌های پنل ادمین (حفظ انحصاری سیستم اکسل یکپارچه دای‌تک)

- **پاک‌سازی کامل رابط‌های قدیمی SiteGeek/NopCommerce در ۱۷ نمای پنل ادمین:**
  - `Product/List.cshtml`: حذف منوی کشویی قدیمی «خروجی» (XML/Excel/Price Excel)، دکمه‌های قدیمی «ورود از اکسل» و «به‌روزرسانی قیمت با اکسل»، مودال‌های `#importexcel-window` و `#importexcelPrice-window` و فرم‌ها/اسکریپت‌های انتخابی قدیمی (با حفظ دکمه‌های «جدید»، «فعال/غیرفعالسازی دکمه خرید»، «دانلود کاتالوگ PDF» و «حذف»).
  - `Category/List.cshtml` و `Manufacturer/List.cshtml`: حذف منوی خروجی قدیمی، دکمه `importexcel` و مودال `#importexcel-window`.
  - `Order/List.cshtml` و `Customer/List.cshtml` و `CustomerClub/List.cshtml`: حذف منوی قدیمی Export (XML/Excel/ExcelList) و فرم‌ها/اسکریپت‌های انتخابی قدیمی (با حفظ اسکریپت‌های فیلتر استان/شهر/منطقه و فاکتور PDF).
  - `NewsLetterSubscription/List.cshtml` و `StateProvince/List.cshtml`: حذف دکمه‌های قدیمی `ExportCSV`/`ImportFromCsv` و مودال `#importcsv-window`.
  - `StateProvince/EditCity.cshtml` و `Festival/Edit.cshtml` و `Festival/_SendNotification.cshtml`: حذف منوهای اکسل قدیمی مناطق/جشنواره‌ها، مودال‌های `#importzone-window` و `#importexcelPrice-window` و ورودی اکسل شماره تلفن قدیمی (با حفظ کامل دکمه‌های ذخیره و ارسال اعلان).
  - `Wallet/List.cshtml`: حذف منوی خالی و شکسته «خروجی» قدیمی.
  - بخش گزارش‌ها (`Report/SalesSummary.cshtml`, `Report/Bestsellers.cshtml`, `Report/SellingProducts.cshtml`, `Report/BestCustomersByNumberOfOrders.cshtml`, `Report/CustomerWithNoOrders.cshtml`): حذف تمامی دکمه‌ها و اسکریپت‌های قدیمی خروجی اکسل/XML.
- **بهینه‌سازی سیستم اکسل یکپارچه دای‌تک (`_AdminExcelTools.cshtml`):**
  - نگاشت صریح جدول `countries-grid` به موجودیت `stateprovince`.
  - خروجی‌گیری دقیق تمام صفحات زیر `/Admin/Report/*` به‌صورت خروجی جدول نمایش‌داده‌شده (فقط دکمه «خروجی اکسل» بدون دکمه گمراه‌کننده بارگذاری، حتی در گزارش‌هایی مثل `CustomerWithNoOrders` که شناسه جدول `customers-grid` را بازاستفاده می‌کنند).
- **تست و تأیید نهایی:**
  - به‌روزرسانی و اجرای تست‌های خودکار `Back-End/SiteGeek/tests/admin_content_excel_delete_confirm.test.mjs` روی ۱۴ مسیر پاک‌سازی‌شده: **۹/۹ PASS**.
  - بررسی بصری و عملکردی در مرورگر زنده روی ۱۱ صفحه کلیدی پنل ادمین (`http://localhost:5002`): **۱۱/۱۱ PASS با ۰ خطای کنسول، ۰ خطای HTTP و نمایش انحصاری نوار اکسل یکپارچه دای‌تک**.



