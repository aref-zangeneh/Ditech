"use client";

import React from "react";
import Link from "next/link";
import Image from "next/image";
import solarDelivery from "../../public/images/icon/solar-delivery.svg";
import { formatPrice, toPersianDigits } from "@/lib/formatPrice";

export function resolveGatewayLogo(gw) {
  if (gw?.logoUrl && typeof gw.logoUrl === "string" && gw.logoUrl.trim()) {
    return gw.logoUrl.trim();
  }
  const key = `${gw?.id || ""} ${gw?.providerType || ""} ${gw?.iconKey || ""} ${gw?.systemName || ""} ${gw?.title || ""}`.toLowerCase();
  if (key.includes("mellat") || key.includes("ملت") || key.includes("behpardakht")) {
    return "/images/checkout/behpardakht-mellat.png";
  }
  if (key.includes("saman") || key.includes("سامان")) {
    return "/images/checkout/saman-kish.png";
  }
  if (key.includes("snapp") || key.includes("اسنپ")) {
    return "/images/checkout/snapppay.png";
  }
  if (key.includes("digipay") || key.includes("دیجی")) {
    return "/images/checkout/digipay.svg";
  }
  if (key.includes("torob") || key.includes("ترب")) {
    return "/images/checkout/torobpay.svg";
  }
  if (key.includes("wallet") || key.includes("کیف")) {
    return "/images/checkout/wallet.svg";
  }
  return null;
}

const DEFAULT_ONLINE_FALLBACK = [
  { id: "behpardakht", title: "به‌پرداخت ملت", providerType: "behpardakht", category: "online_gateway", isSandbox: false, logoUrl: "/images/checkout/behpardakht-mellat.png" },
  { id: "saman", title: "سامان کیش", providerType: "saman", category: "online_gateway", isSandbox: false, logoUrl: "/images/checkout/saman-kish.png" },
];

const DEFAULT_BNPL_FALLBACK = [
  {
    id: "snapppay",
    title: "اسنپ‌پی (SnappPay)",
    providerType: "snapppay",
    category: "installment",
    installmentCount: 4,
    installmentSubtitle: "پرداخت در ۴ قسط ماهانه بدون پیش‌پرداخت و سود",
    logoUrl: "/images/checkout/snapppay.png",
    isSandbox: true,
  },
  {
    id: "digipay",
    title: "دیجی‌پی (DigiPay)",
    providerType: "digipay",
    category: "installment",
    installmentCount: 4,
    installmentSubtitle: "خرید اقساطی ۴ ماهه با اعتبار دیجی‌پی",
    logoUrl: "/images/checkout/digipay.svg",
    isSandbox: true,
  },
  {
    id: "torobpay",
    title: "ترب‌پی (TorobPay)",
    providerType: "torobpay",
    category: "installment",
    installmentCount: 4,
    installmentSubtitle: "پرداخت در ۴ قسط ماهانه با اعتبار ترب‌پی",
    logoUrl: "/images/checkout/torobpay.svg",
    isSandbox: true,
  },
];

/**
 * Step 3: پرداخت — Multi-Gateway Online IPG + Wallet + BNPL Installments (SnappPay, DigiPay, TorobPay)
 * Matching Figma Desktop 669:2980 & Mobile 1049:6976
 */
export default function CheckoutPaymentStep({
  onlineGateways = [],
  installmentGateways = [],
  bnplEligibility = [],
  otherPaymentMethods = [],
  paymentMethod = "online",
  paymentGateway = "behpardakht",
  onSelectPaymentMethod,
  onSelectPaymentGateway,
  walletBalance = 0,
  payableTotal = 0,
  discountSectionOpen = false,
  onOpenDiscountSection,
  couponInput = "",
  onCouponInputChange,
  onApplyCoupon,
  isValidatingCoupon = false,
  couponMsg = null,
  appliedCoupon = null,
  onRemoveCoupon,
  giftCardMsg = null,
  appliedGiftCard = null,
  onRemoveGiftCard,
  onOpenGiftCardModal,
  activeShippingMethod = { title: "ارسال با پست پیشتاز" },
  deliveryDate = "شنبه ۱۵ اردیبهشت بازه ۹ صبح تا ۱۱ شب",
  items = [],
}) {
  const displayOnlineGateways =
    onlineGateways.length > 0 ? onlineGateways : DEFAULT_ONLINE_FALLBACK;

  const displayInstallmentGateways =
    installmentGateways.length > 0 ? installmentGateways : DEFAULT_BNPL_FALLBACK;

  const eligibilityMap = new Map(
    (Array.isArray(bnplEligibility) ? bnplEligibility : []).map((g) => [
      String(g.id || "").toLowerCase(),
      g,
    ])
  );

  const walletObj = otherPaymentMethods.find(
    (m) =>
      m.category === "wallet" ||
      `${m.id} ${m.title}`.toLowerCase().includes("wallet") ||
      m.title?.includes("کیف")
  );
  const walletId = walletObj?.id || "wallet";

  const extraMethods = otherPaymentMethods.filter(
    (m) =>
      m.id !== walletId &&
      m.category !== "wallet" &&
      m.category !== "installment" &&
      m.category !== "online_gateway"
  );

  const isOnlineSelected = paymentMethod === "online";
  const isWalletSelected = paymentMethod === walletId || paymentMethod === "wallet";
  const isInstallmentSelected =
    paymentMethod === "installment" ||
    displayInstallmentGateways.some((g) => g.id === paymentMethod);

  const activeBnplGatewayId =
    paymentMethod === "installment"
      ? paymentGateway
      : displayInstallmentGateways.some((g) => g.id === paymentMethod)
      ? paymentMethod
      : displayInstallmentGateways[0]?.id || "snapppay";

  return (
    <div className="flex flex-col gap-[20px] w-full yekanImp">
      {/* CARD 1: نحوه پرداخت — Figma 669:3065 */}
      <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-[20px] sm:p-[30px] flex flex-col gap-[24px]">
        <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
          نحوه پرداخت
        </h2>

        {/* Option 1: درگاه‌های پرداخت آنلاین (IPG) */}
        <div className="flex items-start gap-[10px] w-full">
          <button
            type="button"
            onClick={() => {
              onSelectPaymentMethod?.("online");
              if (!displayOnlineGateways.some((g) => g.id === paymentGateway)) {
                onSelectPaymentGateway?.(displayOnlineGateways[0].id);
              }
            }}
            aria-label="درگاه‌های پرداخت آنلاین"
            className="shrink-0 cursor-pointer"
          >
            <img
              src={
                isOnlineSelected
                  ? "/images/checkout/checkbox-checked.svg"
                  : "/images/checkout/checkbox-unchecked.svg"
              }
              alt=""
              width={24}
              height={24}
              className="w-[24px] h-[24px]"
            />
          </button>

          <div className="flex flex-col gap-[16px] flex-1 min-w-0">
            <button
              type="button"
              onClick={() => {
                onSelectPaymentMethod?.("online");
                if (!displayOnlineGateways.some((g) => g.id === paymentGateway)) {
                  onSelectPaymentGateway?.(displayOnlineGateways[0].id);
                }
              }}
              className="flex flex-col gap-[6px] text-right cursor-pointer w-fit"
            >
              <span
                className={`text-[13px] ${
                  isOnlineSelected
                    ? "text-[#F57313] font-[600]"
                    : "text-[#292A33] font-[400]"
                }`}
              >
                درگاه‌های پرداخت آنلاین
              </span>
              <span className="text-[13px] font-[400] text-[#6F7285]">
                جهت پرداخت اینترنتی با کلیه کارت‌های شتاب یکی از درگاه‌های زیر را انتخاب کنید
              </span>
            </button>

            <div className="flex flex-wrap items-center gap-[12px] sm:gap-[16px]">
              {displayOnlineGateways.map((gw) => {
                const active = isOnlineSelected && paymentGateway === gw.id;
                const logo = resolveGatewayLogo(gw);
                const minAmt = gw.minOrderAmount ? Number(gw.minOrderAmount) : null;
                const maxAmt = gw.maxOrderAmount ? Number(gw.maxOrderAmount) : null;
                const outOfBounds =
                  payableTotal > 0 &&
                  ((minAmt && payableTotal < minAmt) || (maxAmt && payableTotal > maxAmt));

                return (
                  <button
                    key={gw.id}
                    type="button"
                    onClick={() => {
                      onSelectPaymentMethod?.("online");
                      onSelectPaymentGateway?.(gw.id);
                    }}
                    className={`bg-white rounded-[10px] px-[12px] py-[10px] inline-flex items-center gap-[8px] transition-all cursor-pointer ${
                      active
                        ? "border-2 border-[#F57313] bg-[#FFFDFB]"
                        : "border border-[#E6E7EF] hover:border-[#F57313]/50"
                    } ${outOfBounds ? "opacity-60" : ""}`}
                  >
                    {logo ? (
                      <span className="w-[26px] h-[26px] relative overflow-hidden shrink-0 inline-flex items-center justify-center rounded-[6px]">
                        <img
                          src={logo}
                          alt={gw.title}
                          className={
                            logo.includes("behpardakht")
                              ? "w-[32px] h-[28px] max-w-none object-cover object-top"
                              : "w-[26px] h-[26px] object-contain"
                          }
                        />
                      </span>
                    ) : (
                      <span className="w-[26px] h-[26px] rounded-[6px] bg-[#FFF3EB] text-[#F57313] text-[10px] font-[700] flex items-center justify-center shrink-0">
                        {gw.isSandbox ? "تست" : "بانک"}
                      </span>
                    )}
                    <span
                      className={`text-[13px] whitespace-nowrap ${
                        active ? "text-[#292A33] font-[600]" : "text-[#6F7285] font-[400]"
                      }`}
                    >
                      {gw.title}
                    </span>
                    {gw.isSandbox && (
                      <span className="px-2 py-0.5 rounded-full text-[10px] font-[600] bg-[#FFF3EB] text-[#F57313]">
                        سندباکس
                      </span>
                    )}
                  </button>
                );
              })}
            </div>
          </div>
        </div>

        <div className="w-full h-px bg-[#F1F1FB]" aria-hidden="true" />

        {/* Option 2: استفاده از کیف پول — Figma 669:3074 */}
        <div className="flex items-start gap-[10px] w-full">
          <button
            type="button"
            onClick={() => onSelectPaymentMethod?.(walletId)}
            aria-label="استفاده از کیف پول"
            className="shrink-0 cursor-pointer"
          >
            <img
              src={
                isWalletSelected
                  ? "/images/checkout/checkbox-checked.svg"
                  : "/images/checkout/checkbox-unchecked.svg"
              }
              alt=""
              width={24}
              height={24}
              className="w-[24px] h-[24px]"
            />
          </button>

          <div className="flex flex-col gap-[8px] text-right">
            <button
              type="button"
              onClick={() => onSelectPaymentMethod?.(walletId)}
              className="flex flex-col gap-[6px] text-right cursor-pointer"
            >
              <span
                className={`text-[13px] ${
                  isWalletSelected
                    ? "text-[#F57313] font-[600]"
                    : "text-[#292A33] font-[400]"
                }`}
              >
                {walletObj?.title || "استفاده از کیف پول"}
              </span>
              <div className="flex items-center gap-[8px] text-[13px] text-[#6F7285]">
                <img
                  src="/images/checkout/wallet.svg"
                  alt=""
                  width={17}
                  height={18}
                  className="w-[17px] h-[18px] shrink-0"
                />
                <span>موجودی: {formatPrice(walletBalance)} تومان</span>
              </div>
            </button>
            {isWalletSelected && payableTotal > 0 && Number(walletBalance) < Number(payableTotal) && (
              <div className="flex flex-wrap items-center gap-2 text-[11px] text-[#F61919] pt-0.5">
                <span>موجودی کیف پول برای پرداخت کامل این سفارش کافی نیست.</span>
                <Link
                  href="/profile?tab=wallet&view=add"
                  className="text-[#F57313] underline font-[600]"
                >
                  افزایش موجودی کیف پول
                </Link>
              </div>
            )}
          </div>
        </div>

        <div className="w-full h-px bg-[#F1F1FB]" aria-hidden="true" />

        {/* Option 3: پرداخت اقساطی (BNPL — SnappPay, DigiPay, TorobPay, Custom) */}
        <div className="flex items-start gap-[10px] w-full">
          <button
            type="button"
            onClick={() => {
              onSelectPaymentMethod?.("installment");
              if (!displayInstallmentGateways.some((g) => g.id === paymentGateway)) {
                onSelectPaymentGateway?.(displayInstallmentGateways[0].id);
              }
            }}
            aria-label="پرداخت اقساطی"
            className="shrink-0 cursor-pointer"
          >
            <img
              src={
                isInstallmentSelected
                  ? "/images/checkout/checkbox-checked.svg"
                  : "/images/checkout/checkbox-unchecked.svg"
              }
              alt=""
              width={24}
              height={24}
              className="w-[24px] h-[24px]"
            />
          </button>

          <div className="flex flex-col gap-[16px] flex-1 min-w-0">
            <button
              type="button"
              onClick={() => {
                onSelectPaymentMethod?.("installment");
                if (!displayInstallmentGateways.some((g) => g.id === paymentGateway)) {
                  onSelectPaymentGateway?.(displayInstallmentGateways[0].id);
                }
              }}
              className="flex flex-col gap-[6px] text-right cursor-pointer w-fit"
            >
              <div className="flex items-center gap-2 flex-wrap">
                <span
                  className={`text-[13px] ${
                    isInstallmentSelected
                      ? "text-[#F57313] font-[600]"
                      : "text-[#292A33] font-[400]"
                  }`}
                >
                  پرداخت اقساطی و اعتباری
                </span>
                <span className="px-2 py-0.5 rounded-full text-[10px] font-[600] bg-[#FFF3EB] text-[#F57313]">
                  اسنپ‌پی • دیجی‌پی • ترب‌پی
                </span>
              </div>
              <span className="text-[13px] font-[400] text-[#6F7285]">
                بدون نیاز به چک و ضامن، سفارش خود را در اقساط ماهانه پرداخت کنید
              </span>
            </button>

            <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-3 gap-[12px]">
              {displayInstallmentGateways.map((gw) => {
                const active = isInstallmentSelected && activeBnplGatewayId === gw.id;
                const logo = resolveGatewayLogo(gw);
                const elig = eligibilityMap.get(String(gw.id || "").toLowerCase());
                const count = Math.max(2, Number(elig?.installmentCount || gw.installmentCount || 4));
                const monthly =
                  elig?.monthlyAmount != null
                    ? Number(elig.monthlyAmount)
                    : payableTotal > 0
                    ? Math.round(payableTotal / count)
                    : 0;
                const isEligible = elig ? Boolean(elig.eligible) : true;
                const ineligReason = elig && !elig.eligible ? elig.reason : "";

                return (
                  <button
                    key={gw.id}
                    type="button"
                    onClick={() => {
                      onSelectPaymentMethod?.("installment");
                      onSelectPaymentGateway?.(gw.id);
                    }}
                    className={`rounded-[12px] p-[14px] text-right flex flex-col gap-[10px] transition-all cursor-pointer ${
                      active
                        ? "border-2 border-[#F57313] bg-[#FFF9F5]"
                        : "border border-[#E6E7EF] bg-white hover:border-[#F57313]/50"
                    } ${!isEligible ? "opacity-65" : ""}`}
                  >
                    <div className="flex items-center justify-between gap-2 w-full">
                      <div className="flex items-center gap-[8px] min-w-0">
                        {logo ? (
                          <img
                            src={logo}
                            alt={gw.title}
                            className="h-[24px] max-w-[82px] object-contain shrink-0"
                          />
                        ) : (
                          <span className="px-2 py-1 rounded-[6px] bg-[#FFF3EB] text-[#F57313] text-[11px] font-[700] shrink-0">
                            اقساطی
                          </span>
                        )}
                      </div>
                      <div className="flex items-center gap-1.5 shrink-0">
                        <span className="px-2 py-0.5 rounded-full text-[10px] font-[600] bg-[#F1F1FB] text-[#292A33]">
                          {toPersianDigits(count)} قسط
                        </span>
                        {gw.isSandbox && (
                          <span className="px-2 py-0.5 rounded-full text-[10px] font-[600] bg-[#FFF3EB] text-[#F57313]">
                            سندباکس
                          </span>
                        )}
                      </div>
                    </div>

                    <div className="flex flex-col gap-[4px]">
                      <span
                        className={`text-[13px] ${
                          active ? "text-[#F57313] font-[600]" : "text-[#292A33] font-[500]"
                        }`}
                      >
                        {gw.title}
                      </span>
                      <span className="text-[11.5px] text-[#6F7285] leading-relaxed">
                        {gw.installmentSubtitle ||
                          gw.description ||
                          `پرداخت در ${toPersianDigits(count)} قسط ماهانه`}
                      </span>
                    </div>

                    {payableTotal > 0 && isEligible && (
                      <div className="pt-[8px] border-t border-[#E6E7EF]/80 flex items-center justify-between text-[11.5px]">
                        <span className="text-[#6F7285]">مبلغ هر قسط:</span>
                        <span className="text-[#292A33] font-[700]">
                          {formatPrice(monthly)} تومان
                        </span>
                      </div>
                    )}

                    {!isEligible && ineligReason && (
                      <div className="pt-[6px] border-t border-red-100 text-[11px] text-[#F61919]">
                        {toPersianDigits(ineligReason)}
                      </div>
                    )}
                  </button>
                );
              })}
            </div>
          </div>
        </div>

        {/* Any additional Admin-configured non-online methods (e.g. COD) */}
        {extraMethods.map((pm) => {
          const active = paymentMethod === pm.id;
          const logo = resolveGatewayLogo(pm);
          return (
            <React.Fragment key={pm.id}>
              <div className="w-full h-px bg-[#F1F1FB]" aria-hidden="true" />
              <div className="flex items-start gap-[10px] w-full">
                <button
                  type="button"
                  onClick={() => onSelectPaymentMethod?.(pm.id)}
                  className="shrink-0 cursor-pointer"
                >
                  <img
                    src={
                      active
                        ? "/images/checkout/checkbox-checked.svg"
                        : "/images/checkout/checkbox-unchecked.svg"
                    }
                    alt=""
                    width={24}
                    height={24}
                    className="w-[24px] h-[24px]"
                  />
                </button>
                <button
                  type="button"
                  onClick={() => onSelectPaymentMethod?.(pm.id)}
                  className="flex flex-col gap-[6px] text-right cursor-pointer"
                >
                  <div className="flex items-center gap-2">
                    {logo && (
                      <img src={logo} alt={pm.title} className="w-[22px] h-[22px] object-contain" />
                    )}
                    <span
                      className={`text-[13px] ${
                        active ? "text-[#F57313] font-[600]" : "text-[#292A33] font-[400]"
                      }`}
                    >
                      {pm.title}
                    </span>
                  </div>
                  {pm.description && (
                    <span className="text-[12px] text-[#6F7285]">{pm.description}</span>
                  )}
                </button>
              </div>
            </React.Fragment>
          );
        })}
      </section>

      {/* CARD 2: کد تخفیف یا کارت هدیه دارید؟ — Figma 669:3108 (collapsed) & 669:3507 (expanded) */}
      <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-[20px] sm:p-[30px] flex flex-col gap-[18px]">
        {!discountSectionOpen ? (
          <div className="flex items-center justify-between sm:justify-start gap-[16px]">
            <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
              کد تخفیف یا کارت هدیه دارید؟
            </h2>
            <button
              type="button"
              onClick={onOpenDiscountSection}
              className="bg-[#FFF3EB] hover:bg-[#ffe7d6] text-[#F57313] h-[36px] px-[12px] py-[6px] rounded-full inline-flex items-center gap-[5px] text-[13px] font-[400] transition-colors cursor-pointer shrink-0"
            >
              <img
                src="/images/checkout/plus-orange.svg"
                alt=""
                width={20}
                height={20}
                className="w-[20px] h-[20px]"
              />
              <span>افزودن</span>
            </button>
          </div>
        ) : (
          <>
            <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
              کد تخفیف یا کارت هدیه دارید؟
            </h2>

            <div className="flex flex-col md:flex-row items-stretch gap-[20px] md:gap-[30px] w-full">
              {/* Right Column: کد تخفیف را وارد نمایید */}
              <form
                onSubmit={onApplyCoupon}
                className="flex-1 flex flex-col gap-[8px]"
              >
                <label className="text-[13px] font-[400] text-[#6F7285] text-right">
                  کد تخفیف را وارد نمایید
                </label>
                <div className="flex items-center gap-[8px]">
                  <input
                    type="text"
                    value={couponInput}
                    onChange={(e) => onCouponInputChange?.(e.target.value)}
                    placeholder=""
                    className="flex-1 h-[44px] rounded-[10px] bg-[#F1F1FB] border border-transparent focus:bg-white focus:border-[#E6E7EF] px-[12px] text-[13px] text-[#292A33] focus:outline-none transition-colors"
                  />
                  <button
                    type="submit"
                    disabled={isValidatingCoupon}
                    className="h-[44px] px-[18px] rounded-[10px] border border-[#E6E7EF] hover:border-[#F57313] bg-white text-[#F57313] text-[13px] font-[400] transition-colors cursor-pointer shrink-0"
                  >
                    {isValidatingCoupon ? "..." : "بررسی"}
                  </button>
                </div>
              </form>

              {/* Vertical Hairline Divider — Figma 669:3554 */}
              <div
                className="hidden md:block w-[1px] h-[69px] bg-[#E6E7EF] self-end shrink-0"
                aria-hidden="true"
              />

              {/* Left Column: کارت هدیه را وارد نمایید */}
              <div className="flex-1 flex flex-col gap-[8px]">
                <label className="text-[13px] font-[400] text-[#6F7285] text-right">
                  کارت هدیه را وارد نمایید
                </label>
                <button
                  type="button"
                  onClick={onOpenGiftCardModal}
                  className="w-full h-[44px] rounded-[10px] border border-[#E6E7EF] hover:border-[#F57313] bg-white text-[#F57313] text-[13px] font-[400] flex items-center justify-center transition-colors cursor-pointer"
                >
                  انتخاب یا افزودن کارت هدیه
                </button>
              </div>
            </div>

            {/* Status Feedback Messages matching exact Figma 669:2980 colors */}
            {(couponMsg || appliedCoupon || giftCardMsg || appliedGiftCard) && (
              <div className="flex flex-col gap-[8px] pt-[4px]">
                {appliedCoupon ? (
                  <div className="text-[13px] flex flex-wrap items-center justify-between gap-2 bg-[#ECFDF3] border border-[#BBF7D0] rounded-[10px] px-3 py-2">
                    <p className="flex flex-wrap items-center gap-x-2 gap-y-1">
                      <span className="text-[#14C753] font-[600]">کد تخفیف اعمال شد</span>
                      <span className="text-[#6F7285] font-[400]">
                        مبلغ {formatPrice(appliedCoupon.discountAmount || 0)} تومان از مجموع سفارش شما کسر شد!
                      </span>
                    </p>
                    {onRemoveCoupon && (
                      <button
                        type="button"
                        onClick={onRemoveCoupon}
                        className="text-[12px] text-[#F61919] hover:underline font-[600] cursor-pointer shrink-0"
                      >
                        حذف ×
                      </button>
                    )}
                  </div>
                ) : couponMsg && !couponMsg.ok ? (
                  <p className="text-[13px] text-[#EF4444] font-[600]">
                    {couponMsg.text || "کد تخفیف معتبر نیست!"}
                  </p>
                ) : null}

                {appliedGiftCard ? (
                  <div className="text-[13px] flex flex-wrap items-center justify-between gap-2 bg-[#ECFDF3] border border-[#BBF7D0] rounded-[10px] px-3 py-2">
                    <p className="flex flex-wrap items-center gap-x-2 gap-y-1">
                      <span className="text-[#14C753] font-[600]">کارت هدیه اعمال شد</span>
                      <span className="text-[#6F7285] font-[400]">
                        مبلغ {formatPrice(appliedGiftCard.appliedAmount || 0)} تومان اعتبار کارت هدیه از سفارش شما کسر شد!
                      </span>
                    </p>
                    {onRemoveGiftCard && (
                      <button
                        type="button"
                        onClick={onRemoveGiftCard}
                        className="text-[12px] text-[#F61919] hover:underline font-[600] cursor-pointer shrink-0"
                      >
                        حذف ×
                      </button>
                    )}
                  </div>
                ) : giftCardMsg && !giftCardMsg.ok ? (
                  <p className="text-[13px] text-[#EF4444] font-[600]">
                    {giftCardMsg.text}
                  </p>
                ) : null}
              </div>
            )}
          </>
        )}
      </section>

      {/* CARD 3: خلاصه سفارش — Figma 669:2980 */}
      <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-[20px] sm:p-[30px] flex flex-col gap-[20px]">
        <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
          خلاصه سفارش
        </h2>

        {/* Peach Shipping Schedule Strip */}
        <div className="bg-[#FFF3EB] rounded-[10px] px-[16px] py-[12px] flex items-center gap-[10px] text-[#F57313] text-[12px] sm:text-[13px] font-[400] faNum">
          <Image
            src={solarDelivery}
            alt=""
            width={22}
            height={22}
            className="w-[22px] h-[22px] shrink-0"
          />
          <span>
            {activeShippingMethod?.title || "ارسال با پست پیشتاز"} {deliveryDate}
          </span>
        </div>

        {/* Ordered Items List */}
        <div className="flex flex-col divide-y divide-[#E6E7EF]">
          {items.map((item) => (
            <div
              key={item.id}
              className="py-[16px] first:pt-[4px] last:pb-0 flex items-center justify-between gap-[16px]"
            >
              <div className="flex items-center gap-[14px] min-w-0 flex-1">
                <img
                  src={item.image || "/images/blog1.png"}
                  alt={item.title}
                  className="w-[54px] h-[54px] rounded-[10px] object-contain bg-[#F9F9FD] p-1 shrink-0"
                />
                <div className="min-w-0">
                  <p className="text-[13px] font-[400] text-[#292A33] truncate">
                    {item.title}
                  </p>
                  {item.variantLabel && (
                    <p className="text-[11px] text-[#6F7285] mt-0.5">
                      {item.variantLabel}
                    </p>
                  )}
                </div>
              </div>

              <div className="flex items-center gap-[12px] shrink-0">
                {Number(item.quantity || 1) > 1 && (
                  <span className="bg-[#FFF3EB] text-[#F57313] px-[10px] py-[4px] rounded-full text-[11px] font-[400] whitespace-nowrap">
                    {formatPrice(item.quantity)} عدد
                  </span>
                )}
                <div className="inline-flex items-baseline gap-[3px] text-[#6F7285] whitespace-nowrap">
                  <span className="text-[13px] font-[400]">
                    {formatPrice(
                      item.lineTotal ??
                        Number(item.effectivePrice ?? item.price ?? 0) *
                          Number(item.quantity || 1)
                    )}
                  </span>
                  <span className="text-[11px] font-[400]">تومان</span>
                </div>
              </div>
            </div>
          ))}
        </div>
      </section>
    </div>
  );
}
