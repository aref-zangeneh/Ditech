import { formatPrice } from "@/lib/formatPrice";

const PERSIAN_DIGITS = ["۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹"];

/**
 * Converts ASCII digits to Persian digits for Persian UI metadata (order codes,
 * dates, phone numbers, postal codes, points). Never use on English model SKUs.
 */
export function toPersianDigits(value) {
  if (value === null || value === undefined) return "";
  return String(value).replace(/\d/g, (d) => PERSIAN_DIGITS[Number(d)]);
}

/**
 * Converts a numeric Toman amount into natural Persian words ending with "تومان".
 */
export function numberToPersianTomanWords(value) {
  const num = Math.floor(Number(value));
  if (!Number.isFinite(num) || num <= 0) return "";

  const ones = ["", "یک", "دو", "سه", "چهار", "پنج", "شش", "هفت", "هشت", "نه"];
  const teens = [
    "ده",
    "یازده",
    "دوازده",
    "سیزده",
    "چهارده",
    "پانزده",
    "شانزده",
    "هفده",
    "هجده",
    "نوزده",
  ];
  const tens = [
    "",
    "ده",
    "بیست",
    "سی",
    "چهل",
    "پنجاه",
    "شصت",
    "هفتاد",
    "هشتاد",
    "نود",
  ];
  const hundreds = [
    "",
    "صد",
    "دویست",
    "سیصد",
    "چهارصد",
    "پانصد",
    "ششصد",
    "هفتصد",
    "هشتصد",
    "نهصد",
  ];
  const scales = ["", "هزار", "میلیون", "میلیارد", "تریلیون"];

  function threeDigitWords(n) {
    const parts = [];
    const h = Math.floor(n / 100);
    const rem = n % 100;
    if (h > 0) parts.push(hundreds[h]);
    if (rem >= 10 && rem < 20) {
      parts.push(teens[rem - 10]);
    } else {
      const t = Math.floor(rem / 10);
      const o = rem % 10;
      if (t > 0) parts.push(tens[t]);
      if (o > 0) parts.push(ones[o]);
    }
    return parts.join(" و ");
  }

  let remaining = num;
  let scaleIndex = 0;
  const groups = [];

  while (remaining > 0 && scaleIndex < scales.length) {
    const chunk = remaining % 1000;
    if (chunk > 0) {
      const chunkWords = threeDigitWords(chunk);
      const scaleLabel = scales[scaleIndex];
      groups.unshift(scaleLabel ? `${chunkWords} ${scaleLabel}` : chunkWords);
    }
    remaining = Math.floor(remaining / 1000);
    scaleIndex += 1;
  }

  return `${groups.join(" و ")} تومان`;
}

export const DEMO_USER = {
  id: 1001,
  firstName: "امیرحسین",
  lastName: "صفری",
  fullName: "امیرحسین صفری",
  phone: "۰۹۱۸۷۵۲۹۲۸۶",
  nationalCode: "۲۲۵۶۳۷۹۴۳۱",
  email: "msn.amirhossein@gmail.com",
  gender: "male",
  shebaNumber: "IR120170000000123456789012",
  birthDate: "۱۲ بهمن ۱۳۷۷",
  buyerType: "individual",
  company: "شرکت فنی مهندسی دای‌تک",
  economicCode: "۴۵۶۴۳۴۲۵",
  walletBalance: 789300000,
  loyaltyPoints: 23,
  nextTierPoints: 50,
  tierName: "سطح سفید",
  nextTierName: "سطح برنزی",
  sidebarTierName: "سطح برنزی",
};

export const DEMO_ADDRESSES = [
  {
    id: 101,
    firstName: "امیرحسین",
    lastName: "صفری",
    phoneNumber: "09187529286",
    province: "تهران",
    city: "تهران",
    address1:
      "تهران میدان ولیعصر، بلوار کشاورز، بعد از فلسطین، نبش کبکانیان، پلاک ۳ طبقه ۳ واحد ۱۳",
    zipPostalCode: "6717697757",
    buyerType: "individual",
    isDefault: true,
    lat: 35.7117,
    lng: 51.4044,
  },
  {
    id: 102,
    firstName: "امیرحسین",
    lastName: "صفری",
    phoneNumber: "09187529286",
    province: "تهران",
    city: "تهران",
    address1:
      "تهران، خیابان شریعتی، بالاتر از میرداماد، کوچه زیبا، پلاک ۱۸، واحد ۴",
    zipPostalCode: "1948834125",
    buyerType: "individual",
    isDefault: false,
    lat: 35.7644,
    lng: 51.4412,
  },
  {
    id: 103,
    firstName: "امیرحسین",
    lastName: "صفری",
    phoneNumber: "09187529286",
    province: "تهران",
    city: "تهران",
    company: "شرکت فنی مهندسی دای‌تک",
    economicCode: "45643425",
    address1:
      "تهران، سعادت‌آباد، بلوار سرو غربی، نبش خیابان بخشایش، مجتمع اداری دای‌تک، طبقه ۵",
    zipPostalCode: "1998754321",
    buyerType: "legal",
    isDefault: false,
    lat: 35.7801,
    lng: 51.3752,
  },
];

export const DEMO_FAVORITES = [
  {
    id: 8,
    name: "ویدئو پروژکتور 4K خانگی اپسون EH-TW7100",
    price: 112000000,
    oldPrice: 126000000,
    image: "/images/khanegi_projector.png",
  },
  {
    id: 2,
    name: "پروژکتور خانگی اپتما مدل Optoma HD28E",
    price: 119270000,
    oldPrice: 154900000,
    image: "/images/edari_projector.png",
  },
  {
    id: 3,
    name: "ویدئو پروژکتور سالنی پاناسونیک PT-VZ580",
    price: 92500000,
    oldPrice: 105000000,
    image: "/images/salon_projector.png",
  },
  {
    id: 4,
    name: "ویدئو پروژکتور سینمایی سونی VPL-HW65ES",
    price: 128000000,
    oldPrice: 145000000,
    image: "/images/amozeshi_projector.png",
  },
  {
    id: 5,
    name: "پروژکتور جیبی شیائومی Mi Smart Projector 2",
    price: 32900000,
    oldPrice: 38500000,
    image: "/images/portable-projector.png",
  },
];

export const DEMO_ORDERS = [
  {
    id: 327850,
    orderNumber: "327850",
    trackingCode: "03470752340975",
    deliveryCode: "56974",
    status: "processing",
    orderStatus: "Processing",
    createdAt: "2025-05-02T20:00:00Z",
    persianDate: "۱۲ اردیبهشت ۱۴۰۴",
    paymentDateTime: "۱۴۰۴/۰۲/۱۲ - ۲۳:۳۰",
    total: 231270000,
    subtotal: 231270000,
    discount: 14000000,
    shippingFee: 0,
    giftCardAmount: 500000,
    paymentStatus: "پرداخت موفق",
    paymentGateway: "زرین‌پال",
    paymentMethod: "درگاه آنلاین",
    shippingMethod: "اکسپرس - ویژه تهران",
    recipientName: "امیرحسین صفری",
    recipientPhone: "09187529286",
    earnedPoints: 200,
    items: [
      {
        id: 1,
        productId: 8,
        name: "ویدئو پروژکتور 4K خانگی اپسون EH-TW7100",
        warranty: "گارانتی خدمات ۲۴ ماهه دای‌تک",
        quantity: 1,
        unitPrice: 112000000,
        image: "/images/khanegi_projector.png",
      },
      {
        id: 2,
        productId: 2,
        name: "پروژکتور خانگی اپتما مدل Optoma HD28E",
        warranty: "گارانتی خدمات ۲۴ ماهه دای‌تک",
        quantity: 1,
        unitPrice: 119270000,
        image: "/images/edari_projector.png",
      },
    ],
  },
  {
    id: 327849,
    orderNumber: "327849",
    trackingCode: "03470752340911",
    deliveryCode: "48219",
    status: "delivered",
    orderStatus: "Delivered",
    createdAt: "2025-04-18T14:20:00Z",
    persianDate: "۲۹ فروردین ۱۴۰۴",
    paymentDateTime: "۱۴۰۴/۰۱/۲۹ - ۱۷:۵۰",
    total: 92500000,
    subtotal: 92500000,
    discount: 4500000,
    shippingFee: 250000,
    giftCardAmount: 0,
    paymentStatus: "پرداخت موفق",
    paymentGateway: "زرین‌پال",
    paymentMethod: "درگاه آنلاین",
    shippingMethod: "اکسپرس - ویژه تهران",
    recipientName: "امیرحسین صفری",
    recipientPhone: "09187529286",
    earnedPoints: 180,
    items: [
      {
        id: 3,
        productId: 3,
        name: "ویدئو پروژکتور سالنی پاناسونیک PT-VZ580",
        warranty: "گارانتی خدمات ۲۴ ماهه دای‌تک",
        quantity: 1,
        unitPrice: 92500000,
        image: "/images/salon_projector.png",
      },
      {
        id: 4,
        productId: 5,
        name: "پروژکتور جیبی شیائومی Mi Smart Projector 2",
        warranty: "گارانتی خدمات ۲۴ ماهه دای‌تک",
        quantity: 1,
        unitPrice: 32900000,
        image: "/images/portable-projector.png",
      },
    ],
  },
  {
    id: 327848,
    orderNumber: "327848",
    trackingCode: "03470752340872",
    deliveryCode: "77412",
    status: "pending",
    orderStatus: "Pending",
    createdAt: "2025-04-10T10:15:00Z",
    persianDate: "۲۱ فروردین ۱۴۰۴",
    paymentDateTime: "۱۴۰۴/۰۱/۲۱ - ۱۳:۴۵",
    total: 160900000,
    subtotal: 160900000,
    discount: 8500000,
    shippingFee: 0,
    giftCardAmount: 250000,
    paymentStatus: "در انتظار تایید",
    paymentGateway: "زرین‌پال",
    paymentMethod: "درگاه آنلاین",
    shippingMethod: "پست پیشتاز",
    recipientName: "امیرحسین صفری",
    recipientPhone: "09187529286",
    earnedPoints: 250,
    items: [
      {
        id: 5,
        productId: 4,
        name: "ویدئو پروژکتور سینمایی سونی VPL-HW65ES",
        warranty: "گارانتی خدمات ۲۴ ماهه دای‌تک",
        quantity: 1,
        unitPrice: 128000000,
        image: "/images/amozeshi_projector.png",
      },
      {
        id: 6,
        productId: 5,
        name: "پروژکتور جیبی شیائومی Mi Smart Projector 2",
        warranty: "گارانتی خدمات ۲۴ ماهه دای‌تک",
        quantity: 1,
        unitPrice: 32900000,
        image: "/images/portable-projector.png",
      },
      {
        id: 7,
        productId: 8,
        name: "پرده نمایش برقی دای‌تک سایز ۲۰۰ اینچ",
        warranty: "گارانتی خدمات ۱۸ ماهه دای‌تک",
        quantity: 1,
        unitPrice: 12500000,
        image: "/images/parde_namayesh.png",
      },
    ],
  },
  {
    id: 327847,
    orderNumber: "327847",
    trackingCode: "03470752340744",
    deliveryCode: "91023",
    status: "cancelled",
    orderStatus: "Cancelled",
    createdAt: "2025-03-22T09:00:00Z",
    persianDate: "۲ فروردین ۱۴۰۴",
    paymentDateTime: "۱۴۰۴/۰۱/۰۲ - ۱۲:۳۰",
    total: 32900000,
    subtotal: 32900000,
    discount: 0,
    shippingFee: 0,
    giftCardAmount: 0,
    paymentStatus: "بازگشت به کیف پول",
    paymentGateway: "زرین‌پال",
    paymentMethod: "کیف پول",
    shippingMethod: "اکسپرس - ویژه تهران",
    recipientName: "امیرحسین صفری",
    recipientPhone: "09187529286",
    earnedPoints: 0,
    items: [
      {
        id: 8,
        productId: 5,
        name: "پروژکتور جیبی شیائومی Mi Smart Projector 2",
        warranty: "گارانتی خدمات ۲۴ ماهه دای‌تک",
        quantity: 1,
        unitPrice: 32900000,
        image: "/images/portable-projector.png",
      },
    ],
  },
];

export const DEMO_GIFT_CARDS = [
  {
    id: "gc-1",
    code: "GIFT-DAITECH-250",
    amount: 2500000,
    status: "valid", // valid | used | expired
    expiryDate: "۱۲ بهمن ۱۴۰۵",
  },
  {
    id: "gc-2",
    code: "GIFT-VIP-500",
    amount: 5000000,
    status: "valid",
    expiryDate: "۲۵ اسفند ۱۴۰۵",
  },
  {
    id: "gc-3",
    code: "GIFT-NEWYEAR-100",
    amount: 1000000,
    status: "used",
    expiryDate: "۱۲ بهمن ۱۴۰۴",
  },
  {
    id: "gc-4",
    code: "GIFT-CLUB-150",
    amount: 1500000,
    status: "valid",
    expiryDate: "۳۰ فروردین ۱۴۰۶",
  },
  {
    id: "gc-5",
    code: "GIFT-WINTER-300",
    amount: 3000000,
    status: "expired",
    expiryDate: "۱۰ دی ۱۴۰۳",
  },
];

export const DEMO_WALLET_TRANSACTIONS = [
  {
    id: "tx-1",
    type: "refund", // refund | debit | credit
    label: "بازگشت وجه",
    amount: 32900000,
    dateTime: "۱۷:۴۵ / ۱۲ اردیبهشت ۱۴۰۴",
    description: "مرجوعی سفارش",
    orderId: null,
  },
  {
    id: "tx-2",
    type: "debit",
    label: "کاهش اعتبار",
    amount: 12500000,
    dateTime: "۱۷:۴۵ / ۱۰ اردیبهشت ۱۴۰۴",
    description: "ثبت سفارش",
    orderId: 327850,
  },
  {
    id: "tx-3",
    type: "credit",
    label: "افزایش اعتبار",
    amount: 2500000,
    dateTime: "۱۴:۲۰ / ۸ اردیبهشت ۱۴۰۴",
    description: "کارت هدیه",
    orderId: null,
  },
  {
    id: "tx-4",
    type: "credit",
    label: "افزایش اعتبار",
    amount: 5000000,
    dateTime: "۱۱:۰۵ / ۴ اردیبهشت ۱۴۰۴",
    description: "پرداخت آنلاین",
    orderId: null,
  },
  {
    id: "tx-5",
    type: "credit",
    label: "افزایش اعتبار",
    amount: 10000000,
    dateTime: "۱۹:۳۰ / ۲۸ فروردین ۱۴۰۴",
    description: "پرداخت آنلاین",
    orderId: null,
  },
  {
    id: "tx-6",
    type: "debit",
    label: "کاهش اعتبار",
    amount: 4500000,
    dateTime: "۱۶:۱۰ / ۲۰ فروردین ۱۴۰۴",
    description: "ثبت سفارش",
    orderId: 327849,
  },
];

export const WALLET_PRESET_AMOUNTS = [
  250000,
  500000,
  1000000,
  5000000,
  10000000,
  20000000,
];

export const CLUB_TIERS = [
  {
    key: "white",
    name: "سطح سفید",
    minPoints: 5,
    color: "#6F7285",
    pillBg: "#F1F1FB",
    badge: "/images/profile/tier-white.svg",
    heroBadge: "/images/profile/club-hero-white.svg",
    column: "right",
    perks: [
      "ارسال رایگان برای سفارش‌های بالای ۵ میلیون تومان",
      "دریافت امتیاز باشگاه مشتریان در هر خرید",
    ],
  },
  {
    key: "bronze",
    name: "سطح برنزی",
    minPoints: 30,
    color: "#D9946F",
    pillBg: "#FFF1EB",
    badge: "/images/profile/tier-bronze.svg",
    heroBadge: "/images/profile/tier-bronze.svg",
    column: "right",
    perks: [
      "ارسال رایگان در تهران",
      "از ۳۰ تا ۶۰ امتیاز، ۱۵۰ هزار تومان تخفیف خرید بعدی",
      "اولویت در پشتیبانی و مشاوره تخصصی دای‌تک",
      "دسترسی زودهنگام به جشنواره‌های فروش ویژه",
    ],
  },
  {
    key: "silver",
    name: "سطح نقره‌ای",
    minPoints: 60,
    color: "#9193AF",
    pillBg: "#F1F1FB",
    badge: "/images/profile/tier-silver.svg",
    heroBadge: "/images/profile/tier-silver.svg",
    column: "right",
    perks: [
      "ارسال رایگان سراسر کشور",
      "از ۶۰ تا ۱۰۰ امتیاز، ۳۵۰ هزار تومان تخفیف خرید بعدی",
      "تخفیف ۵٪ ویژه لوازم جانبی و پایه نصب",
      "خدمات بررسی و کالیبراسیون رایگان دستگاه",
    ],
  },
  {
    key: "gold",
    name: "سطح طلایی",
    minPoints: 100,
    color: "#F79000",
    pillBg: "#FFF7E6",
    badge: "/images/profile/tier-gold.svg",
    heroBadge: "/images/profile/tier-gold.svg",
    column: "left",
    perks: [
      "ارسال اکسپرس رایگان در سراسر کشور",
      "از ۱۰۰ تا ۱۵۰ امتیاز، ۷۰۰ هزار تومان تخفیف خرید بعدی",
      "تمدید ۶ ماهه رایگان گارانتی خدمات دای‌تک",
      "هدیه ویژه سالگرد عضویت در باشگاه دای‌تک",
    ],
  },
  {
    key: "platinum",
    name: "سطح پلاتینیوم",
    minPoints: 150,
    color: "#A26ADD",
    pillBg: "#F5EEFF",
    badge: "/images/profile/tier-platinum.svg",
    heroBadge: "/images/profile/tier-platinum.svg",
    column: "left",
    perks: [
      "ارسال اکسپرس VIP رایگان بدون محدودیت مبلغ",
      "بالای ۱۵۰ امتیاز، ۱ میلیون تومان تخفیف پلکانی",
      "مشاور اختصاصی برای خریدهای خانگی و سازمانی",
      "نصب و راه‌اندازی رایگان ویدئو پروژکتور در محل",
      "دعوت اختصاصی به رونمایی محصولات جدید دای‌تک",
    ],
  },
];

export function resolveClubProgress(points = 0) {
  const safePoints = Math.max(0, Number(points) || 0);
  if (safePoints >= 150) {
    return {
      currentTier: CLUB_TIERS[4],
      nextTier: null,
      floorPoints: 150,
      targetPoints: 150,
      remaining: 0,
      progressPct: 100,
    };
  }
  if (safePoints >= 100) {
    return {
      currentTier: CLUB_TIERS[3],
      nextTier: CLUB_TIERS[4],
      floorPoints: 100,
      targetPoints: 150,
      remaining: 150 - safePoints,
      progressPct: Math.min(100, Math.round(((safePoints - 100) / 50) * 100)),
    };
  }
  if (safePoints >= 60) {
    return {
      currentTier: CLUB_TIERS[2],
      nextTier: CLUB_TIERS[3],
      floorPoints: 60,
      targetPoints: 100,
      remaining: 100 - safePoints,
      progressPct: Math.min(100, Math.round(((safePoints - 60) / 40) * 100)),
    };
  }
  if (safePoints >= 30) {
    return {
      currentTier: CLUB_TIERS[1],
      nextTier: CLUB_TIERS[2],
      floorPoints: 30,
      targetPoints: 60,
      remaining: 60 - safePoints,
      progressPct: Math.min(100, Math.round(((safePoints - 30) / 30) * 100)),
    };
  }
  return {
    currentTier: CLUB_TIERS[0],
    nextTier: CLUB_TIERS[1],
    floorPoints: 0,
    targetPoints: 30,
    remaining: Math.max(0, 30 - safePoints),
    progressPct: Math.min(100, Math.round((safePoints / 30) * 100)),
  };
}

export function formatTomanText(amount) {
  return `${formatPrice(amount)} تومان`;
}
