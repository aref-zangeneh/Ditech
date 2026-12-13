"use client";

import React, { useMemo, useState } from "react";
import Link from "next/link";
import { useOrders } from "@/hooks/useCheckout";
import { formatPrice } from "@/lib/formatPrice";
import ProfilePagination from "../../../components/profile/ProfilePagination";
import OrderInvoiceModal, {
  downloadOrderInvoicePdf,
} from "../../../components/profile/OrderInvoiceModal";
import {
  DEMO_ORDERS,
  toPersianDigits,
} from "../../../components/profile/profileDemoData";

function NoteDoneIcon({ color = "#14C753" }) {
  return (
    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <rect x="4" y="3.5" width="16" height="17" rx="3" stroke={color} strokeWidth="1.6" />
      <path d="M8.5 12L11 14.5L15.5 9.5" stroke={color} strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  );
}

function TimeQuarterIcon({ color = "#F59E0B" }) {
  return (
    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <circle cx="12" cy="12" r="8.5" stroke={color} strokeWidth="1.6" />
      <path d="M12 7.5V12L15 14" stroke={color} strokeWidth="1.6" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  );
}

function ShippingLoadingIcon({ color = "#F57313" }) {
  return (
    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <path
        d="M3.5 7.5H14.5V16H3.5V7.5ZM14.5 10H18.2L20.5 12.6V16H14.5V10Z"
        stroke={color}
        strokeWidth="1.5"
        strokeLinejoin="round"
      />
      <circle cx="7.5" cy="17.5" r="1.75" stroke={color} strokeWidth="1.5" />
      <circle cx="17" cy="17.5" r="1.75" stroke={color} strokeWidth="1.5" />
    </svg>
  );
}

function NoteRemoveIcon({ color = "#F61919" }) {
  return (
    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <rect x="4" y="3.5" width="16" height="17" rx="3" stroke={color} strokeWidth="1.6" />
      <path d="M9.5 9.5L14.5 14.5M14.5 9.5L9.5 14.5" stroke={color} strokeWidth="1.6" strokeLinecap="round" />
    </svg>
  );
}

function ChevronLeftOrange() {
  return (
    <svg width="12" height="12" viewBox="0 0 12 12" fill="none" className="shrink-0" aria-hidden="true">
      <path d="M7.5 2.5L4 6L7.5 9.5" stroke="#F57313" strokeWidth="1.6" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  );
}

function ChevronRightDark() {
  return (
    <svg width="14" height="14" viewBox="0 0 14 14" fill="none" className="shrink-0" aria-hidden="true">
      <path d="M5.25 3L9.25 7L5.25 11" stroke="#292A33" strokeWidth="1.6" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  );
}

function DownloadIcon() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <path d="M12 4V15M12 15L8 11M12 15L16 11" stroke="#6F7285" strokeWidth="1.6" strokeLinecap="round" strokeLinejoin="round" />
      <path d="M5 17.5V18.5C5 19.33 5.67 20 6.5 20H17.5C18.33 20 19 19.33 19 18.5V17.5" stroke="#6F7285" strokeWidth="1.6" strokeLinecap="round" />
    </svg>
  );
}

function ShieldCheckOrange() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <path
        d="M12 3L5 6V11.5C5 16.05 7.98 20.17 12 21.5C16.02 20.17 19 16.05 19 11.5V6L12 3Z"
        stroke="#F57313"
        strokeWidth="1.6"
        strokeLinejoin="round"
      />
      <path d="M9 12L11 14L15 10" stroke="#F57313" strokeWidth="1.6" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  );
}

function SmsCodeOrange() {
  return (
    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <rect x="3.5" y="5.5" width="17" height="13" rx="3" stroke="#F57313" strokeWidth="1.6" />
      <path d="M7.5 12H9.5M11.5 12H13.5M15.5 12H16.5" stroke="#F57313" strokeWidth="1.8" strokeLinecap="round" />
    </svg>
  );
}

function GoldCoinIcon() {
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <circle cx="12" cy="12" r="10" fill="#FFD43B" />
      <circle cx="12" cy="12" r="7.5" stroke="#F59F00" strokeWidth="1.4" />
      <path d="M12 8.2L15 12L12 15.8L9 12L12 8.2Z" fill="#FFF3BF" stroke="#F08C00" strokeWidth="1.1" />
    </svg>
  );
}

function normalizeStatusKey(order) {
  if (typeof order?.orderStatusId === "number") {
    if (order.orderStatusId === 30) return "delivered";
    if (order.orderStatusId === 20) return "processing";
    if (order.orderStatusId === 40) return "cancelled";
    return "pending";
  }
  const raw = String(order?.status || order?.orderStatus || "").toLowerCase();
  if (raw.includes("deliver") || raw.includes("complete") || raw.includes("done") || raw.includes("تکمیل")) return "delivered";
  if (raw.includes("process") || raw.includes("ship") || raw.includes("progress") || raw.includes("پردازش")) return "processing";
  if (raw.includes("cancel") || raw.includes("fail") || raw.includes("refund") || raw.includes("لغو")) return "cancelled";
  return "pending";
}

function getStatusMeta(statusKey) {
  switch (statusKey) {
    case "delivered":
      return { label: "تحویل شده", color: "#14C753", Icon: NoteDoneIcon };
    case "processing":
      return { label: "درحال انجام", color: "#F57313", Icon: ShippingLoadingIcon };
    case "cancelled":
      return { label: "لغو شده", color: "#F61919", Icon: NoteRemoveIcon };
    default:
      return { label: "در انتظار تایید", color: "#F59E0B", Icon: TimeQuarterIcon };
  }
}

function formatTehranDate(rawDate) {
  if (!rawDate) return "";
  try {
    return new Date(rawDate).toLocaleDateString("fa-IR", {
      day: "numeric",
      month: "long",
      year: "numeric",
      timeZone: "Asia/Tehran",
    });
  } catch {
    return "";
  }
}

function formatTehranTime(rawDate) {
  if (!rawDate) return "";
  try {
    return new Date(rawDate).toLocaleTimeString("fa-IR", {
      hour: "2-digit",
      minute: "2-digit",
      hour12: false,
      timeZone: "Asia/Tehran",
    });
  } catch {
    return "";
  }
}

function normalizeOrder(order) {
  const statusKey = normalizeStatusKey(order);
  const rawDate = order.createdOnUtc || order.createdAt;
  const paidRawDate = order.paidDateUtc || rawDate;
  const createdDate = order.persianDate
    ? order.persianDate
    : formatTehranDate(rawDate) || "—";
  const paidDateLabel = formatTehranDate(paidRawDate) || createdDate;
  const paidTimeLabel = formatTehranTime(paidRawDate);

  const items = (order.items || []).map((item, idx) => ({
    id: item.id || idx + 1,
    productId: item.productId || item.id || 8,
    name: item.title || item.name || item.productName || "محصول دای‌تک",
    warranty: item.warranty || "گارانتی خدمات ۲۴ ماهه دای‌تک",
    quantity: Number(item.quantity || 1),
    unitPrice: Number(item.unitPrice || item.price || 0),
    discountAmount: Number(item.discountAmount || 0),
    image: item.image || item.pictureUrl || "/images/khanegi_projector.png",
  }));

  const shipAddr = order.shippingAddress || order.address || null;
  const billInfo = order.billingInfo || order.billingAddress || null;
  const isLegal = Boolean(order.legalInvoice || order.buyerType === "legal" || billInfo?.buyerType === "legal");

  const computedDiscount =
    Number(order.productDiscount || 0) +
    Number(order.couponDiscount || 0) +
    Number(order.clubDiscount || 0);

  return {
    id: order.id,
    orderNumber: String(order.orderNumber || order.id),
    trackingCode: String(order.trackingCode || `0347075234${order.id || "0975"}`),
    deliveryCode: String(order.deliveryCode || "56974"),
    statusKey,
    persianDate: createdDate,
    paymentDateTime:
      order.paymentDateTime ||
      (paidTimeLabel ? `${paidDateLabel} - ${paidTimeLabel}` : paidDateLabel),
    total: Number(order.total || 0),
    discount: Number(order.discount ?? computedDiscount),
    shippingFee: Number(order.shippingFee ?? order.shippingCost ?? 0),
    giftCardAmount: Number(order.giftCardAmount ?? order.giftCardDiscount ?? 0),
    paymentStatus:
      order.paymentStatus ||
      (statusKey === "cancelled" ? "لغو شده" : "پرداخت موفق"),
    paymentGateway: order.paymentGateway || order.paymentMethod || "درگاه آنلاین",
    paymentMethod: order.paymentMethod || order.paymentGateway || "پرداخت آنلاین",
    paymentCategory: order.paymentCategory || "online_gateway",
    paymentCategoryLabel:
      order.paymentCategoryLabel ||
      (order.paymentCategory === "installment"
        ? "پرداخت اقساطی (BNPL)"
        : order.paymentCategory === "wallet"
        ? "کیف پول دای‌تک"
        : order.paymentCategory === "offline"
        ? "پرداخت در محل"
        : "پرداخت آنلاین"),
    paymentProviderType: order.paymentProviderType || "",
    paymentLogoUrl: order.paymentLogoUrl || "",
    installmentCount: Number(order.installmentCount || 1),
    installmentAmount: Number(order.installmentAmount || 0),
    transactionCode: order.transactionCode || "",
    shippingMethod: order.shippingMethod || "اکسپرس - ویژه تهران",
    recipientName:
      order.recipientName || shipAddr?.receiver || "امیرحسین صفری",
    recipientPhone:
      order.recipientPhone || shipAddr?.phoneNumber || "09187529286",
    recipientAddressText: shipAddr
      ? [shipAddr.province, shipAddr.city, shipAddr.address1, shipAddr.address2]
          .filter(Boolean)
          .join("، ")
      : "",
    legalInvoice: isLegal,
    buyerTypeLabel: isLegal ? "خریدار حقوقی (فاکتور رسمی)" : "خریدار حقیقی",
    buyerDisplayName: isLegal
      ? billInfo?.company || billInfo?.fullName || billInfo?.receiver || "شرکت دای‌تک"
      : billInfo?.fullName || billInfo?.receiver || order.recipientName || "امیرحسین صفری",
    buyerTaxIdLabel: isLegal
      ? billInfo?.economicCode
        ? `کد اقتصادی: ${toPersianDigits(billInfo.economicCode)}`
        : billInfo?.companyNationalId
        ? `شناسه ملی: ${toPersianDigits(billInfo.companyNationalId)}`
        : ""
      : billInfo?.nationalCode
      ? `کد ملی: ${toPersianDigits(billInfo.nationalCode)}`
      : "",
    earnedPoints:
      typeof order.earnedPoints === "number"
        ? order.earnedPoints
        : Math.max(50, Math.round(Number(order.total || 0) / 1000000) * 10),
    items,
  };
}

function StepBadge({ state }) {
  if (state === "done") {
    return (
      <span className="w-[22px] h-[22px] rounded-full bg-[#14C753] flex items-center justify-center shrink-0">
        <svg width="12" height="12" viewBox="0 0 12 12" fill="none" aria-hidden="true">
          <path d="M2.5 6.2L5 8.7L9.5 3.7" stroke="#FFFFFF" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" />
        </svg>
      </span>
    );
  }
  if (state === "active") {
    return (
      <span className="w-[22px] h-[22px] rounded-full border-2 border-[#F57313] bg-[#FFF3EB] flex items-center justify-center shrink-0">
        <span className="w-[8px] h-[8px] rounded-full bg-[#F57313]" />
      </span>
    );
  }
  return (
    <span className="w-[22px] h-[22px] rounded-full border-2 border-[#D4D6E4] bg-white flex items-center justify-center shrink-0">
      <span className="w-[6px] h-[6px] rounded-full bg-[#D4D6E4]" />
    </span>
  );
}

/**
 * Pixel-faithful Order Detail View (Figma node 693:10892)
 */
function OrderDetailView({ order, onBack, demoMode = false }) {
  const [invoiceOpen, setInvoiceOpen] = useState(false);
  const [downloadingPdf, setDownloadingPdf] = useState(false);

  const handleDownloadInvoice = async () => {
    if (demoMode || !order?.id || typeof order.id !== "number") {
      setInvoiceOpen(true);
      return;
    }
    setDownloadingPdf(true);
    const res = await downloadOrderInvoicePdf(order.id, order.orderNumber);
    setDownloadingPdf(false);
    if (!res.ok) {
      setInvoiceOpen(true);
    }
  };
  const stepStates = useMemo(() => {
    if (order.statusKey === "delivered") {
      return ["done", "done", "done"];
    }
    if (order.statusKey === "processing") {
      return ["done", "active", "upcoming"];
    }
    if (order.statusKey === "cancelled") {
      return ["done", "upcoming", "upcoming"];
    }
    return ["active", "upcoming", "upcoming"];
  }, [order.statusKey]);

  const steps = [
    { label: "درانتظار تایید", Icon: TimeQuarterIcon, state: stepStates[0] },
    { label: "درحال انجام", Icon: ShippingLoadingIcon, state: stepStates[1] },
    { label: "انجام شده", Icon: NoteDoneIcon, state: stepStates[2] },
  ];

  const paymentRow1 = [
    {
      label: "درگاه پرداخت",
      value: order.paymentGateway,
      logo: order.paymentLogoUrl,
    },
    { label: "تاریخ و ساعت پرداخت", value: toPersianDigits(order.paymentDateTime) },
    {
      label: "هزینه ارسال",
      value: order.shippingFee > 0 ? `${formatPrice(order.shippingFee)} تومان` : "رایگان",
    },
    { label: "مجموع تخفیف", value: `${formatPrice(order.discount)} تومان` },
    { label: "مبلغ سفارش", value: `${formatPrice(order.total)} تومان` },
    {
      label: "وضعیت پرداخت",
      value: order.paymentStatus,
      valueColor: order.statusKey === "cancelled" ? "text-[#F61919]" : "text-[#14C753]",
    },
  ];

  const isInstallmentOrder = order.paymentCategory === "installment";

  const paymentRow2 = [
    { label: "نوع پرداخت", value: order.paymentCategoryLabel },
    ...(isInstallmentOrder
      ? [
          {
            label: "جزئیات اقساط",
            value: `${toPersianDigits(Math.max(2, order.installmentCount))} قسط × ${formatPrice(
              order.installmentAmount || Math.round(order.total / Math.max(2, order.installmentCount))
            )} تومان`,
          },
        ]
      : [{ label: "کارت هدیه", value: `${formatPrice(order.giftCardAmount)} تومان` }]),
    {
      label: order.transactionCode ? "شماره پیگیری تراکنش" : "شناسه سفارش",
      value: toPersianDigits(order.transactionCode || order.trackingCode),
    },
  ];

  const orderInfoRow = [
    { label: "تاریخ ثبت", value: order.persianDate },
    { label: "نام و نام خانوادگی گیرنده", value: order.recipientName },
    { label: "شماره تلفن", value: toPersianDigits(order.recipientPhone) },
    { label: "روش ارسال", value: order.shippingMethod },
  ];

  const buyerInfoRow = [
    { label: "نوع خریدار", value: order.buyerTypeLabel },
    { label: "خریدار", value: order.buyerDisplayName },
    ...(order.buyerTaxIdLabel
      ? [{ label: "شناسه مالیاتی / ملی", value: order.buyerTaxIdLabel }]
      : []),
    ...(order.recipientAddressText
      ? [{ label: "نشانی گیرنده", value: order.recipientAddressText }]
      : []),
  ];

  return (
    <div className="w-full flex flex-col gap-[24px] yekanImp" dir="rtl">
      {/* Header Row — Figma 775:6069 */}
      <div className="flex flex-wrap items-center justify-between gap-[12px] w-full">
        <div className="flex flex-wrap items-center gap-[12px]">
          <button
            type="button"
            onClick={onBack}
            aria-label="بازگشت به تاریخچه سفارشات"
            className="w-[44px] h-[44px] rounded-[10px] border border-[#E6E7EF] bg-white hover:bg-[#F9F9FD] flex items-center justify-center transition-colors cursor-pointer"
          >
            <ChevronRightDark />
          </button>

          <h1 className="text-[18px] font-[600] text-[#292A33] leading-none">
            جزئیات سفارش
          </h1>

          <span className="w-px h-[14px] bg-[#E3E6F8]" />

          <span className="text-[13px] text-[#6F7285]">
            شماره سفارش: {toPersianDigits(order.orderNumber)}
          </span>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          <button
            type="button"
            onClick={() => setInvoiceOpen(true)}
            className="h-[44px] px-[12px] rounded-[10px] border border-[#E6E7EF] bg-white hover:bg-[#F9F9FD] inline-flex items-center gap-[8px] text-[13px] text-[#6F7285] hover:text-[#292A33] transition-colors cursor-pointer"
          >
            <span>مشاهده فاکتور</span>
          </button>
          <button
            type="button"
            onClick={handleDownloadInvoice}
            disabled={downloadingPdf}
            className="h-[44px] px-[12px] rounded-[10px] border border-[#F57313]/30 bg-[#FFF3EB] hover:bg-[#FFE4D1] disabled:opacity-60 inline-flex items-center gap-[8px] text-[13px] font-[500] text-[#F57313] transition-colors cursor-pointer"
          >
            <span>{downloadingPdf ? "در حال دریافت..." : "دانلود فاکتور"}</span>
            <DownloadIcon />
          </button>
        </div>
      </div>

      <OrderInvoiceModal
        open={invoiceOpen}
        onClose={() => setInvoiceOpen(false)}
        order={order}
        demoMode={demoMode}
      />

      {/* 3-Step Horizontal Stepper — Figma 693:11582 */}
      {order.statusKey === "cancelled" ? (
        <div className="w-full rounded-[12px] bg-red-50 border border-red-200 px-4 py-3 flex items-center gap-2.5 text-[#F61919] text-[13px] font-[500]">
          <NoteRemoveIcon color="#F61919" />
          <span>این سفارش لغو شده است.</span>
        </div>
      ) : (
        <div className="w-full overflow-x-auto pb-1">
          <div className="flex items-center gap-0 min-w-max">
            {steps.map((step, index) => {
              const isActive = step.state === "active";
              const iconColor =
                step.state === "done"
                  ? "#14C753"
                  : isActive
                  ? "#F57313"
                  : "#6F7285";

              return (
                <React.Fragment key={step.label}>
                  <div
                    className={`w-[160px] h-[44px] px-[11px] rounded-[10px] flex items-center justify-between gap-[8px] shrink-0 ${
                      isActive
                        ? "bg-white border border-[#E6E7EF]"
                        : "bg-[#F1F1FB]"
                    }`}
                  >
                    <div className="inline-flex items-center gap-[6px]">
                      <step.Icon color={iconColor} />
                      <span className="text-[11px] font-[400] text-[#292A33] whitespace-nowrap">
                        {step.label}
                      </span>
                    </div>
                    <StepBadge state={step.state} />
                  </div>

                  {index < steps.length - 1 && (
                    <div className="w-[36px] h-[2px] bg-[#E3E6F8] shrink-0" />
                  )}
                </React.Fragment>
              );
            })}
          </div>
        </div>
      )}

      {/* Order Contents — Figma 693:11675 */}
      <div className="w-full flex flex-col gap-[20px]">
        <h2 className="text-[16px] font-[600] text-[#292A33]">محتویات سفارش</h2>

        <div className="flex flex-col gap-[20px]">
          {order.items.map((item, idx) => (
            <React.Fragment key={item.id}>
              <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-[16px] w-full">
                <div className="flex items-start gap-[16px] sm:gap-[20px] flex-1 min-w-0">
                  <Link
                    href={`/store/${item.productId}`}
                    className="w-[96px] h-[96px] sm:w-[134px] sm:h-[134px] shrink-0 rounded-[14px] bg-[#F9F9FD] p-2.5 flex items-center justify-center"
                  >
                    <img
                      src={item.image}
                      alt={item.name}
                      className="w-full h-full object-contain"
                    />
                  </Link>

                  <div className="flex-1 min-w-0 flex flex-col justify-between gap-[14px] py-1">
                    <div className="flex flex-col gap-[12px]">
                      <Link
                        href={`/store/${item.productId}`}
                        className="text-[14px] font-[600] text-[#292A33] hover:text-[#F57313] leading-snug"
                      >
                        {item.name}
                      </Link>
                      <div className="inline-flex items-center gap-[8px]">
                        <ShieldCheckOrange />
                        <span className="text-[11px] text-[#292A33]">
                          {item.warranty}
                        </span>
                      </div>
                    </div>

                    <div>
                      <span className="inline-flex items-center px-[11px] py-[4px] rounded-full bg-[#FFF3EB] text-[#F57313] text-[11px]">
                        {toPersianDigits(item.quantity)} عدد
                      </span>
                    </div>
                  </div>
                </div>

                <div className="inline-flex items-baseline gap-[4px] text-[#F57313] sm:pb-1 shrink-0">
                  <span className="text-[16px] font-[600]">
                    {formatPrice(item.unitPrice * item.quantity)}
                  </span>
                  <span className="text-[11px]">تومان</span>
                </div>
              </div>

              {idx < order.items.length - 1 && (
                <div className="w-full h-px bg-[#E6E7EF]" />
              )}
            </React.Fragment>
          ))}
        </div>
      </div>

      {/* Dual Banners: Loyalty Points + Delivery Code — Figma 796:10408 */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-[20px] w-full">
        <div className="bg-white border border-[#E6E7EF] rounded-[8px] min-h-[44px] px-[14px] py-[8px] flex flex-wrap items-center gap-[8px]">
          <GoldCoinIcon />
          <span className="text-[20px] sm:text-[24px] font-[600] text-[#F57313] leading-none">
            {toPersianDigits(order.earnedPoints)}
          </span>
          <span className="text-[13px] text-[#F57313]">
            امتیاز باشگاه مشتریان
          </span>
          <span className="text-[13px] text-[#6F7285]">دریافت کرده‌اید!</span>
        </div>

        <div className="bg-[#FFF3EB] rounded-[8px] min-h-[44px] px-[14px] py-[8px] flex items-center gap-[10px]">
          <SmsCodeOrange />
          <span className="text-[13px] text-[#F57313]">کد تحویل سفارش:</span>
          <span className="text-[13px] font-[600] text-[#F57313] faNum">
            {toPersianDigits(order.deliveryCode)}
          </span>
        </div>
      </div>

      {/* Payment Info — Figma 775:6009 */}
      <div className="w-full flex flex-col gap-[16px]">
        <h2 className="text-[16px] font-[600] text-[#292A33]">اطلاعات پرداخت</h2>

        <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-y-4">
          {paymentRow1.map((cell, i) => (
            <div
              key={cell.label}
              className={`flex flex-col gap-[8px] px-2 lg:px-3 ${
                i > 0 ? "lg:border-r lg:border-[#E3E6F8]" : "lg:pr-0"
              }`}
            >
              <span className="text-[13px] font-[400] text-[#292A33]">
                {cell.label}
              </span>
              <span
                className={`text-[13px] font-[600] inline-flex items-center gap-1.5 ${
                  cell.valueColor || "text-[#292A33]"
                }`}
              >
                {cell.logo && (
                  <img
                    src={cell.logo}
                    alt={cell.value}
                    className="h-[18px] max-w-[54px] object-contain shrink-0"
                  />
                )}
                <span>{cell.value}</span>
              </span>
            </div>
          ))}
        </div>

        <div className="w-full h-px bg-[#E6E7EF]" />

        <div className="grid grid-cols-1 sm:grid-cols-3 lg:grid-cols-6 gap-y-4">
          {paymentRow2.map((cell, i) => (
            <div
              key={cell.label}
              className={`flex flex-col gap-[8px] px-2 lg:px-3 ${
                i > 0 ? "sm:border-r sm:border-[#E3E6F8]" : "lg:pr-0"
              }`}
            >
              <span className="text-[13px] font-[400] text-[#292A33]">
                {cell.label}
              </span>
              <span className="text-[13px] font-[600] text-[#292A33] faNum">
                {cell.value}
              </span>
            </div>
          ))}
        </div>
      </div>

      <div className="w-full h-px bg-[#E6E7EF]" />

      {/* Order Info — Figma 775:6050 */}
      <div className="w-full flex flex-col gap-[16px]">
        <h2 className="text-[16px] font-[600] text-[#292A33]">اطلاعات سفارش</h2>

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-y-4">
          {orderInfoRow.map((cell, i) => (
            <div
              key={cell.label}
              className={`flex flex-col gap-[8px] px-2 lg:px-3 ${
                i > 0 ? "lg:border-r lg:border-[#E3E6F8]" : "lg:pr-0"
              }`}
            >
              <span className="text-[13px] font-[400] text-[#292A33]">
                {cell.label}
              </span>
              <span className="text-[13px] font-[600] text-[#292A33]">
                {cell.value}
              </span>
            </div>
          ))}
        </div>

        <div className="w-full h-px bg-[#E6E7EF]" />

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-y-4">
          {buyerInfoRow.map((cell, i) => (
            <div
              key={cell.label}
              className={`flex flex-col gap-[8px] px-2 lg:px-3 ${
                i > 0 ? "lg:border-r lg:border-[#E3E6F8]" : "lg:pr-0"
              }`}
            >
              <span className="text-[13px] font-[400] text-[#6F7285]">
                {cell.label}
              </span>
              <span className="text-[13px] font-[600] text-[#292A33]">
                {cell.value}
              </span>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}

const FILTER_TABS = [
  { id: "all", label: "همه سفارشات", Icon: null },
  { id: "delivered", label: "تحویل شده", Icon: NoteDoneIcon },
  { id: "pending", label: "در انتظار تایید", Icon: TimeQuarterIcon },
  { id: "processing", label: "درحال انجام", Icon: ShippingLoadingIcon },
  { id: "cancelled", label: "لغو شده", Icon: NoteRemoveIcon },
];

const PAGE_SIZE = 3;

const Orders = ({
  demoMode = false,
  demoState = "filled",
  selectedOrderId = null,
  onSelectOrder,
}) => {
  const { data: apiOrders = [], isLoading } = useOrders();
  const [statusFilter, setStatusFilter] = useState("all");
  const [currentPage, setCurrentPage] = useState(1);
  const [invoiceModalOrder, setInvoiceModalOrder] = useState(null);
  const [downloadingOrderId, setDownloadingOrderId] = useState(null);

  const handleQuickInvoiceDownload = async (order) => {
    if (demoMode || !order?.id || typeof order.id !== "number") {
      setInvoiceModalOrder(order);
      return;
    }
    setDownloadingOrderId(order.id);
    const res = await downloadOrderInvoicePdf(order.id, order.orderNumber);
    setDownloadingOrderId(null);
    if (!res.ok) {
      setInvoiceModalOrder(order);
    }
  };

  const normalizedOrders = useMemo(() => {
    const rawList = demoMode
      ? demoState === "empty"
        ? []
        : DEMO_ORDERS
      : apiOrders;
    return rawList.map(normalizeOrder);
  }, [demoMode, demoState, apiOrders]);

  const selectedOrder = useMemo(() => {
    if (!selectedOrderId) return null;
    if (selectedOrderId === "demo") {
      return normalizedOrders[0] || normalizeOrder(DEMO_ORDERS[0]);
    }
    return (
      normalizedOrders.find(
        (o) =>
          String(o.id) === String(selectedOrderId) ||
          String(o.orderNumber) === String(selectedOrderId)
      ) || null
    );
  }, [selectedOrderId, normalizedOrders]);

  if (selectedOrder) {
    return (
      <OrderDetailView
        order={selectedOrder}
        onBack={() => onSelectOrder?.(null)}
        demoMode={demoMode}
      />
    );
  }

  const filteredOrders =
    statusFilter === "all"
      ? normalizedOrders
      : normalizedOrders.filter((o) => o.statusKey === statusFilter);

  const totalPages = Math.max(1, Math.ceil(filteredOrders.length / PAGE_SIZE));
  const safePage = Math.min(currentPage, totalPages);
  const visibleOrders = filteredOrders.slice(
    (safePage - 1) * PAGE_SIZE,
    safePage * PAGE_SIZE
  );

  return (
    <div className="w-full flex flex-col gap-[24px] yekanImp" dir="rtl">
      <div className="flex items-center justify-between w-full">
        <h1 className="text-[18px] font-[600] text-[#292A33] leading-none">
          تاریخچه سفارشات
        </h1>
      </div>

      {/* 5 Status Filter Pills — Exact Figma 693:10751 */}
      <div className="flex flex-wrap items-center gap-[10px] sm:gap-[12px] w-full">
        {FILTER_TABS.map(({ id, label, Icon }) => {
          const active = statusFilter === id;
          return (
            <button
              key={id}
              type="button"
              onClick={() => {
                setStatusFilter(id);
                setCurrentPage(1);
              }}
              className={`h-[44px] px-[12px] rounded-[10px] inline-flex items-center gap-[8px] text-[13px] font-[400] border transition-colors cursor-pointer ${
                active
                  ? "bg-[#F57313] border-[#F57313] text-white"
                  : "bg-white border-[#E6E7EF] text-[#6F7285] hover:bg-[#F1F1FB]"
              }`}
            >
              {Icon && <Icon color={active ? "#FFFFFF" : "#6F7285"} />}
              <span className="whitespace-nowrap">{label}</span>
            </button>
          );
        })}
      </div>

      {/* Loading / Empty / Filled */}
      {!demoMode && isLoading ? (
        <div className="py-16 text-center text-[#6F7285] text-[13px]">
          در حال دریافت سفارش‌ها...
        </div>
      ) : filteredOrders.length === 0 ? (
        /* Empty State — Exact Figma 739:5668 */
        <div className="flex-1 min-h-[340px] flex flex-col items-center justify-center gap-[24px] py-10">
          <img
            src="/images/profile/empty-orders.svg"
            alt="هیچ سفارشی پیدا نشد"
            className="w-[128px] h-[128px] object-contain"
          />
          <p className="text-[13px] font-[400] text-[#292A33] text-center">
            هیچ سفارشی پیدا نشد!
          </p>
        </div>
      ) : (
        /* Filled Orders List — Exact Figma 690:10189 */
        <div className="flex flex-col gap-[24px] w-full">
          {visibleOrders.map((order, idx) => {
            const meta = getStatusMeta(order.statusKey);
            const StatusIcon = meta.Icon;

            return (
              <React.Fragment key={order.id}>
                <div className="flex flex-col gap-[20px] w-full">
                  <div className="flex flex-col gap-[10px] w-full">
                    <div className="flex flex-wrap items-center justify-between gap-[12px] w-full">
                      <div className="inline-flex items-center gap-[8px]">
                        <StatusIcon color={meta.color} />
                        <span className="text-[16px] font-[600] text-[#292A33]">
                          {meta.label}
                        </span>
                      </div>

                      <div className="flex flex-wrap items-center gap-2">
                        <button
                          type="button"
                          onClick={() => handleQuickInvoiceDownload(order)}
                          disabled={downloadingOrderId === order.id}
                          className="bg-white hover:bg-[#F9F9FD] text-[#6F7285] hover:text-[#292A33] border border-[#E6E7EF] rounded-full px-[12px] py-[6px] inline-flex items-center gap-[6px] text-[12.5px] font-[500] transition-colors cursor-pointer disabled:opacity-60"
                        >
                          <DownloadIcon />
                          <span>
                            {downloadingOrderId === order.id
                              ? "در حال دانلود..."
                              : "دانلود فاکتور"}
                          </span>
                        </button>

                        <button
                          type="button"
                          onClick={() => onSelectOrder?.(order.id)}
                          className="bg-[#FFF3EB] hover:bg-[#FFE4D1] text-[#F57313] rounded-full px-[12px] py-[6px] inline-flex items-center gap-[6px] text-[13px] font-[400] transition-colors cursor-pointer"
                        >
                          <span>مشاهده جزئیات</span>
                          <ChevronLeftOrange />
                        </button>
                      </div>
                    </div>

                    <div className="flex flex-wrap items-center gap-x-[16px] gap-y-[8px] text-[13px] text-[#292A33]">
                      <span>{order.persianDate}</span>
                      <span className="w-px h-[12px] bg-[#E3E6F8] hidden sm:inline-block" />
                      <span>
                        شماره سفارش: {toPersianDigits(order.orderNumber)}
                      </span>
                      <span className="w-px h-[12px] bg-[#E3E6F8] hidden sm:inline-block" />
                      <span>مبلغ سفارش: {formatPrice(order.total)} تومان</span>
                      <span className="w-px h-[12px] bg-[#E3E6F8] hidden sm:inline-block" />
                      <span className="inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full bg-[#F1F1FB] text-[#292A33] text-[11.5px] font-[500]">
                        {order.paymentLogoUrl && (
                          <img
                            src={order.paymentLogoUrl}
                            alt={order.paymentGateway}
                            className="h-[15px] max-w-[44px] object-contain"
                          />
                        )}
                        <span>
                          {order.paymentCategoryLabel}: {order.paymentGateway}
                          {order.paymentCategory === "installment" && order.installmentCount > 1
                            ? ` (${toPersianDigits(order.installmentCount)} قسط)`
                            : ""}
                        </span>
                      </span>
                    </div>
                  </div>

                  {/* Product Thumbnails Strip */}
                  {order.items.length > 0 && (
                    <div className="flex flex-wrap items-center gap-[16px] sm:gap-[24px]">
                      {order.items.map((item) => (
                        <button
                          key={item.id}
                          type="button"
                          onClick={() => onSelectOrder?.(order.id)}
                          title={item.name}
                          className="w-[68px] h-[68px] rounded-[12px] bg-[#F9F9FD] p-1.5 flex items-center justify-center hover:ring-1 hover:ring-[#F57313]/40 transition-all cursor-pointer"
                        >
                          <img
                            src={item.image}
                            alt={item.name}
                            className="w-full h-full object-contain"
                          />
                        </button>
                      ))}
                    </div>
                  )}
                </div>

                {idx < visibleOrders.length - 1 && (
                  <div className="w-full h-px bg-[#E6E7EF]" />
                )}
              </React.Fragment>
            );
          })}

          <ProfilePagination
            currentPage={safePage}
            totalPages={totalPages}
            onPageChange={setCurrentPage}
          />
        </div>
      )}

      <OrderInvoiceModal
        open={Boolean(invoiceModalOrder)}
        onClose={() => setInvoiceModalOrder(null)}
        order={invoiceModalOrder}
        demoMode={demoMode}
      />
    </div>
  );
};

export default Orders;
