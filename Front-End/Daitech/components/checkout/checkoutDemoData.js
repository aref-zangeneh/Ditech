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

export const CHECKOUT_DELIVERY_SLOTS = [
  { id: "slot-1", dayLabel: "شنبه ۱۵ اردیبهشت", timeLabel: "۹ صبح تا ۱۱ شب" },
  { id: "slot-2", dayLabel: "یکشنبه ۱۶ اردیبهشت", timeLabel: "۹ صبح تا ۱۱ شب" },
  { id: "slot-3", dayLabel: "دوشنبه ۱۷ اردیبهشت", timeLabel: "۹ صبح تا ۱۱ شب" },
  { id: "slot-4", dayLabel: "سه‌شنبه ۱۸ اردیبهشت", timeLabel: "۹ صبح تا ۱۱ شب" },
];

export const IRAN_PROVINCES = [
  "تهران",
  "البرز",
  "اصفهان",
  "فارس",
  "خراسان رضوی",
  "آذربایجان شرقی",
  "گیلان",
  "مازندران",
  "خوزستان",
  "قم",
  "یزد",
  "کرمان",
  "کرمانشاه",
  "همدان",
];

export const IRAN_CITIES_BY_PROVINCE = {
  تهران: ["تهران", "شهریار", "اسلام‌شهر", "ورامین", "پردیس", "دماوند"],
  البرز: ["کرج", "فردیس", "هشتگرد", "نظرآباد"],
  اصفهان: ["اصفهان", "کاشان", "نجف‌آباد", "خمینی‌شهر"],
  فارس: ["شیراز", "مرودشت", "جهرم", "کازرون"],
  "خراسان رضوی": ["مشهد", "نیشابور", "سبزوار", "تربت حیدریه"],
  "آذربایجان شرقی": ["تبریز", "مراغه", "مرند", "اهر"],
  گیلان: ["رشت", "بندر انزلی", "لاهیجان", "لنگرود"],
  مازندران: ["ساری", "بابل", "آمل", "قائم‌شهر", "چالوس"],
  خوزستان: ["اهواز", "دزفول", "آبادان", "خرمشهر"],
  قم: ["قم"],
  یزد: ["یزد", "میبد", "اردکان"],
  کرمان: ["کرمان", "سیرجان", "رفسنجان"],
  کرمانشاه: ["کرمانشاه", "اسلام‌آباد غرب"],
  همدان: ["همدان", "ملایر", "نهاوند"],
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
