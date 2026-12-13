/**
 * Demo & static reference fixtures matching Figma Checkout & Order Response screens:
 * - Shipping Info: 621:3856
 * - Choose Address: 679:3041
 * - Add Address + Location Map: 679:3406
 * - Buyer Info Modal: 775:5518
 * - Payment + Gift Card Modal: 669:2980 & 1105:8157
 * - Order Response Successful: 669:3630
 * - Order Response Failed: 672:2709
 */

export function getUpcomingDeliverySlots(count = 4) {
  const fallback = [
    { id: "slot-1", dayLabel: "فردا", timeLabel: "۹ صبح تا ۱۱ شب" },
    { id: "slot-2", dayLabel: "پس‌فردا", timeLabel: "۹ صبح تا ۱۱ شب" },
    { id: "slot-3", dayLabel: "۳ روز آینده", timeLabel: "۹ صبح تا ۱۱ شب" },
    { id: "slot-4", dayLabel: "۴ روز آینده", timeLabel: "۹ صبح تا ۱۱ شب" },
  ];
  try {
    const fmt = new Intl.DateTimeFormat("fa-IR-u-ca-persian", {
      weekday: "long",
      day: "numeric",
      month: "long",
      timeZone: "Asia/Tehran",
    });
    const slots = [];
    const now = new Date();
    for (let i = 1; i <= count; i += 1) {
      const d = new Date(now.getTime() + i * 24 * 60 * 60 * 1000);
      const parts = fmt.formatToParts(d);
      const weekday = parts.find((p) => p.type === "weekday")?.value || "";
      const day = parts.find((p) => p.type === "day")?.value || "";
      const month = parts.find((p) => p.type === "month")?.value || "";
      const dayLabel = [weekday, day, month].filter(Boolean).join(" ").trim();
      slots.push({
        id: `slot-${i}`,
        dayLabel: dayLabel || fallback[i - 1]?.dayLabel || `روز ${i}`,
        timeLabel: "۹ صبح تا ۱۱ شب",
      });
    }
    return slots;
  } catch {
    return fallback.slice(0, count);
  }
}

export const CHECKOUT_DELIVERY_SLOTS = getUpcomingDeliverySlots(4);

export const IRAN_PROVINCES = [
  "تهران",
  "البرز",
  "اصفهان",
  "فارس",
  "خراسان رضوی",
  "آذربایجان شرقی",
  "آذربایجان غربی",
  "گیلان",
  "مازندران",
  "خوزستان",
  "قم",
  "یزد",
  "کرمان",
  "کرمانشاه",
  "همدان",
  "قزوین",
  "زنجان",
  "اردبیل",
  "مرکزی",
  "کردستان",
  "گلستان",
  "لرستان",
  "هرمزگان",
  "بوشهر",
  "سیستان و بلوچستان",
  "سمنان",
  "خراسان جنوبی",
  "خراسان شمالی",
  "چهارمحال و بختیاری",
  "کهگیلویه و بویراحمد",
  "ایلام",
];

export const IRAN_CITIES_BY_PROVINCE = {
  تهران: ["تهران", "شهریار", "اسلام‌شهر", "ورامین", "پردیس", "دماوند", "ری", "رباط‌کریم", "پاکدشت"],
  البرز: ["کرج", "فردیس", "هشتگرد", "نظرآباد", "ماهدشت", "کمال‌شهر"],
  اصفهان: ["اصفهان", "کاشان", "نجف‌آباد", "خمینی‌شهر", "شاهین‌شهر", "فولادشهر", "شهرضا"],
  فارس: ["شیراز", "مرودشت", "جهرم", "کازرون", "فسا", "لار", "داراب"],
  "خراسان رضوی": ["مشهد", "نیشابور", "سبزوار", "تربت حیدریه", "قوچان", "کاشمر"],
  "آذربایجان شرقی": ["تبریز", "میانه", "مراغه", "مرند", "اهر", "بناب", "سراب", "شبستر", "جلفا", "آذرشهر", "بستان‌آباد", "اسکو"],
  "آذربایجان غربی": ["ارومیه", "خوی", "بوکان", "مهاباد", "میاندوآب", "سلماس", "نقده"],
  گیلان: ["رشت", "بندر انزلی", "لاهیجان", "لنگرود", "تالش", "آستارا", "صومعه‌سرا"],
  مازندران: ["ساری", "بابل", "آمل", "قائم‌شهر", "چالوس", "بابلسر", "نوشهر", "بهشهر", "تنکابن"],
  خوزستان: ["اهواز", "دزفول", "آبادان", "خرمشهر", "ماهشهر", "اندیمشک", "شوشتر", "بهبهان"],
  قم: ["قم", "قنوات", "جعفریه"],
  یزد: ["یزد", "میبد", "اردکان", "مهریز", "بافق"],
  کرمان: ["کرمان", "سیرجان", "رفسنجان", "جیرفت", "بم", "زرند"],
  کرمانشاه: ["کرمانشاه", "اسلام‌آباد غرب", "جوانرود", "کنگاور", "سرپل ذهاب"],
  همدان: ["همدان", "ملایر", "نهاوند", "تویسرکان", "اسدآباد"],
  قزوین: ["قزوین", "تاکستان", "الوند", "آبیک"],
  زنجان: ["زنجان", "ابهر", "خرمدره", "قیدار"],
  اردبیل: ["اردبیل", "پارس‌آباد", "مشگین‌شهر", "خلخال"],
  مرکزی: ["اراک", "ساوه", "خمین", "محلات", "دلیجان"],
  کردستان: ["سنندج", "سقز", "مریوان", "بانه", "قروه"],
  گلستان: ["گرگان", "گنبد کاووس", "بندر ترکمن", "علی‌آباد کتول", "آق‌قلا"],
  لرستان: ["خرم‌آباد", "بروجرد", "دورود", "کوهدشت", "الیگودرز"],
  هرمزگان: ["بندرعباس", "کیش", "قشم", "میناب", "بندر لنگه"],
  بوشهر: ["بوشهر", "برازجان", "گناوه", "کنگان", "عسلویه"],
  "سیستان و بلوچستان": ["زاهدان", "چابهار", "زابل", "ایرانشهر", "سراوان"],
  سمنان: ["سمنان", "شاهرود", "دامغان", "گرمسار"],
  "خراسان جنوبی": ["بیرجند", "قائن", "طبس", "فردوس"],
  "خراسان شمالی": ["بجنورد", "شیروان", "اسفراین"],
  "چهارمحال و بختیاری": ["شهرکرد", "بروجن", "فارسان", "لردگان"],
  "کهگیلویه و بویراحمد": ["یاسوج", "دوگنبدان (گچساران)", "دهدشت"],
  ایلام: ["ایلام", "دهلران", "ایوان", "آبدانان"],
};

export const DEMO_BUYER_FILLED = {
  firstName: "امیرحسین",
  lastName: "صفری",
  nationalCode: "۲۲۵۶۳۷۹۴۳۱",
  phone: "۰۹۲۹۳۴۵۹۸۶۷",
  email: "msn.amirhossein@gmail.com",
  gender: "مرد",
  birthDate: "۱۲ بهمن ۱۳۷۷",
  ibanNumber: "",
  company: "شرکت دای‌تک",
  economicCode: "۴۵۶۴۳۴۲۵",
  companyNationalId: "۱۴۰۰۹۸۷۶۵۴۳",
  registrationNumber: "۵۱۲۳۴۰",
  landlinePhone: "۰۲۱۹۱۳۱۴۰۱۴",
  legalProvince: "تهران",
  legalCity: "تهران",
  legalAddress: "تهران، میدان ولیعصر، بلوار کشاورز، پلاک ۳",
  legalZipPostalCode: "۱۴۱۶۷۵۳۹۵۵",
};

export const DEMO_BUYER_INDIVIDUAL_ONLY = {
  ...DEMO_BUYER_FILLED,
  company: "",
  economicCode: "",
  companyNationalId: "",
  registrationNumber: "",
  landlinePhone: "",
  legalAddress: "",
  legalZipPostalCode: "",
};

export const DEMO_CHECKOUT_ADDRESSES = [
  {
    id: 9001,
    isDefault: true,
    firstName: "امیرحسین",
    lastName: "صفری",
    receiver: "امیرحسین صفری",
    phoneNumber: "۰۹۲۹۳۴۵۹۸۶۷",
    nationalCode: "۲۲۵۶۳۷۹۴۳۱",
    province: "تهران",
    city: "تهران",
    address1:
      "تهران میدان ولیعصر، بلوار کشاورز، بعد از فلسطین، نبش کبکانیان، پلاک ۳ طبقه ۳ واحد ۱۳",
    plaque: "۳",
    unit: "۱۳",
    zipPostalCode: "۶۷۱۷۶۹۷۷۵۷",
    lat: 35.7097,
    lng: 51.4046,
  },
  {
    id: 9002,
    isDefault: false,
    firstName: "امیرحسین",
    lastName: "صفری",
    receiver: "امیرحسین صفری",
    phoneNumber: "۰۹۱۲۳۴۵۶۷۸۹",
    nationalCode: "۲۲۵۶۳۷۹۴۳۱",
    province: "تهران",
    city: "تهران",
    address1:
      "تهران، خیابان شریعتی، بالاتر از میرداماد، کوچه زیبا، پلاک ۱۲ طبقه ۲ واحد ۴",
    plaque: "۱۲",
    unit: "۴",
    zipPostalCode: "۱۹۱۳۶۴۳۱۱۱",
    lat: 35.7575,
    lng: 51.4418,
  },
  {
    id: 9003,
    isDefault: false,
    firstName: "سارا",
    lastName: "محمدی",
    receiver: "سارا محمدی",
    phoneNumber: "۰۹۱۹۸۷۶۵۴۳۲",
    nationalCode: "۰۰۸۱۲۳۴۵۶۷",
    province: "تهران",
    city: "تهران",
    address1:
      "تهران، سعادت‌آباد، بلوار دریا، خیابان مطهری شمالی، پلاک ۲۸ واحد ۵",
    plaque: "۲۸",
    unit: "۵",
    zipPostalCode: "۱۹۹۸۸۳۴۵۶۷",
    lat: 35.7796,
    lng: 51.3742,
  },
];

export const DEMO_SHIPPING_METHODS = [
  {
    id: "post",
    title: "ارسال با پست پیشتاز",
    description: "ارسال با پست پیشتاز به سراسر کشور",
    cost: 100000,
    costText: "۱۰۰,۰۰۰ تومان",
  },
  {
    id: "tipax",
    title: "ارسال با تیپاکس",
    description: "پرداخت هنگام تحویل",
    cost: 0,
    costText: "پرداخت هنگام تحویل",
  },
  {
    id: "express",
    title: "اکسپرس ویژه تهران",
    description: "تحویل سریع در همان روز ویژه شهر تهران",
    cost: 200000,
    costText: "۲۰۰,۰۰۰ تومان",
  },
];

export const DEMO_GIFT_CARDS = [
  {
    id: "gc-1",
    code: "GIFT-7000-A",
    title: "کارت هدیه",
    status: "معتبر",
    expiresAt: "۱۲ بهمن ۱۴۰۵",
    amount: 7000000,
  },
  {
    id: "gc-2",
    code: "GIFT-7000-B",
    title: "کارت هدیه",
    status: "معتبر",
    expiresAt: "۱۲ بهمن ۱۴۰۵",
    amount: 7000000,
  },
];

export const DEMO_ORDER_SUCCESS = {
  orderNumber: "۴۵۹۸۵۹",
  gatewayName: "زرین‌پال",
  paidAt: "۲۳:۳۰ - ۱۴۰۱/۱۱/۱۲",
  shippingCost: 25000,
  total: 300000,
  createdAt: "۱۲ اردیبهشت ۱۴۰۴",
  recipientName: "امیرحسین صفری",
  recipientPhone: "۰۹۱۸۷۵۲۹۲۸۶",
  shippingMethod: "اکسپرس - ویژه تهران",
  transactionCode: "",
  orderId: "demo",
};

export const DEMO_ORDER_FAILED = {
  orderNumber: "۴۵۹۸۵۹",
  orderId: "demo",
};

export function toPersianDigits(val) {
  if (val === null || val === undefined) return "";
  return String(val).replace(/\d/g, (d) => "۰۱۲۳۴۵۶۷۸۹"[Number(d)]);
}
