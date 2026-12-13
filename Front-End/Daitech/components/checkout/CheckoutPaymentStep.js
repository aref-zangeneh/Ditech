"use client";

import React from "react";
import Link from "next/link";
import Image from "next/image";
import solarDelivery from "../../public/images/icon/solar-delivery.svg";
import { formatPrice } from "@/lib/formatPrice";

function resolveGatewayLogo(gw) {
  const key = `${gw?.id || ""} ${gw?.systemName || ""} ${gw?.title || ""}`.toLowerCase();
  if (key.includes("mellat") || key.includes("ملت") || key.includes("behpardakht")) {
    return "/images/checkout/behpardakht-mellat.png";
  }
  if (key.includes("saman") || key.includes("سامان")) {
    return "/images/checkout/saman-kish.png";
  }
  return null;
}

/**
 * Step 3: پرداخت — Pixel-perfect implementation of Figma:
 * - Desktop: 669:2980
 * - Mobile: 1049:6976
 */
export default function CheckoutPaymentStep({
  onlineGateways = [],
  otherPaymentMethods = [],
  paymentMethod = "online",
  paymentGateway = "mellat",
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
  giftCardMsg = null,
  appliedGiftCard = null,
  onOpenGiftCardModal,
  activeShippingMethod = { title: "ارسال با پست پیشتاز" },
  deliveryDate = "شنبه ۱۵ اردیبهشت بازه ۹ صبح تا ۱۱ شب",
  items = [],
}) {
  const displayGateways =
    onlineGateways.length > 0
      ? onlineGateways
      : [
          { id: "mellat", title: "به‌پرداخت ملت", isSandbox: false },
          { id: "saman", title: "سامان کیش", isSandbox: false },
        ];

  const hasWalletMethod = otherPaymentMethods.some((m) =>
    `${m.id} ${m.title}`.toLowerCase().includes("wallet") || m.title?.includes("کیف")
  );
  const hasInstallmentMethod = otherPaymentMethods.some((m) =>
    `${m.id} ${m.title}`.toLowerCase().includes("snapp") || m.title?.includes("اقساط")
  );
  const extraMethods = otherPaymentMethods.filter(
    (m) =>
      !`${m.id} ${m.title}`.toLowerCase().includes("wallet") &&
      !m.title?.includes("کیف") &&
      !`${m.id} ${m.title}`.toLowerCase().includes("snapp") &&
      !m.title?.includes("اقساط")
  );

  const walletId =
    otherPaymentMethods.find(
      (m) => `${m.id} ${m.title}`.toLowerCase().includes("wallet") || m.title?.includes("کیف")
    )?.id || "wallet";

  const installmentId =
    otherPaymentMethods.find(
      (m) => `${m.id} ${m.title}`.toLowerCase().includes("snapp") || m.title?.includes("اقساط")
    )?.id || "snapppay";

  const isOnlineSelected = paymentMethod === "online";
  const isWalletSelected = paymentMethod === walletId;
  const isInstallmentSelected = paymentMethod === installmentId;

  return (
    <div className="flex flex-col gap-[20px] w-full yekanImp">
      {/* CARD 1: نحوه پرداخت — Figma 669:3065 */}
      <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-[20px] sm:p-[30px] flex flex-col gap-[23px]">
        <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
          نحوه پرداخت
        </h2>

        {/* Option 1: درگاه‌های پرداخت آنلاین */}
        <div className="flex items-start gap-[10px] w-full">
          <button
            type="button"
            onClick={() => {
              onSelectPaymentMethod?.("online");
              if (!displayGateways.some((g) => g.id === paymentGateway)) {
                onSelectPaymentGateway?.(displayGateways[0].id);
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

          <div className="flex flex-col gap-[18px] flex-1 min-w-0">
            <button
              type="button"
              onClick={() => onSelectPaymentMethod?.("online")}
              className="flex flex-col gap-[8px] text-right cursor-pointer w-fit"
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
                جهت پرداخت یکی از درگاه‌های زیر رو انتخاب کنید
              </span>
            </button>

            <div className="flex flex-wrap items-center gap-[12px] sm:gap-[16px]">
              {displayGateways.map((gw) => {
                const active = isOnlineSelected && paymentGateway === gw.id;
                const logo = resolveGatewayLogo(gw);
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
                        ? "border-2 border-[#F57313]"
                        : "border border-[#E6E7EF] hover:border-[#F57313]/50"
                    }`}
                  >
                    {logo ? (
                      <span className="w-[24px] h-[24px] relative overflow-hidden shrink-0 inline-flex items-center justify-center">
                        <img
                          src={logo}
                          alt={gw.title}
                          width={24}
                          height={24}
                          className={
                            logo.includes("behpardakht")
                              ? "w-[32px] h-[28px] max-w-none object-cover object-top"
                              : "w-[24px] h-[24px] object-contain"
                          }
                        />
                      </span>
                    ) : (
                      <span className="w-[24px] h-[24px] rounded-[6px] bg-[#FFF3EB] text-[#F57313] text-[11px] font-[700] flex items-center justify-center shrink-0">
                        {gw.isSandbox ? "تست" : "بانک"}
                      </span>
                    )}
                    <span className="text-[13px] font-[400] text-[#6F7285] whitespace-nowrap">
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
              className="flex flex-col gap-[8px] text-right cursor-pointer"
            >
              <span
                className={`text-[13px] ${
                  isWalletSelected
                    ? "text-[#F57313] font-[600]"
                    : "text-[#292A33] font-[400]"
                }`}
              >
                استفاده از کیف پول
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

        {/* Option 3: پرداخت اقساطی (Snapp! Pay) */}
        <div className="flex items-start gap-[10px] w-full">
          <button
            type="button"
            onClick={() => onSelectPaymentMethod?.(installmentId)}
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

          <button
            type="button"
            onClick={() => onSelectPaymentMethod?.(installmentId)}
            className="flex flex-col gap-[8px] text-right cursor-pointer"
          >
            <span
              className={`text-[13px] ${
                isInstallmentSelected
                  ? "text-[#F57313] font-[600]"
                  : "text-[#292A33] font-[400]"
              }`}
            >
              پرداخت اقساطی
            </span>
            <div className="flex items-center gap-[8px] text-[13px] text-[#6F7285]">
              <img
                src="/images/checkout/snapppay.png"
                alt="Snapp! Pay"
                width={38}
                height={20}
                className="h-[20px] w-auto object-contain shrink-0"
              />
              <span>پرداخت در ۴ قسط بدون پیش‌پرداخت</span>
            </div>
          </button>
        </div>

        {/* Any additional Admin-configured non-online methods (e.g. COD) */}
        {extraMethods.map((pm) => {
          const active = paymentMethod === pm.id;
          return (
            <div key={pm.id} className="flex items-start gap-[10px] w-full">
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
                <span
                  className={`text-[13px] ${
                    active ? "text-[#F57313] font-[600]" : "text-[#292A33] font-[400]"
                  }`}
                >
                  {pm.title}
                </span>
                {pm.description && (
                  <span className="text-[12px] text-[#6F7285]">{pm.description}</span>
                )}
              </button>
            </div>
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
                  <p className="text-[13px] flex flex-wrap items-center gap-x-2 gap-y-1">
                    <span className="text-[#14C753] font-[600]">کد تخفیف اعمال شد</span>
                    <span className="text-[#6F7285] font-[400]">
                      مبلغ {formatPrice(appliedCoupon.discountAmount || 0)} تومان از مجموع سفارش شما کسر شد!
                    </span>
                  </p>
                ) : couponMsg && !couponMsg.ok ? (
                  <p className="text-[13px] text-[#EF4444] font-[600]">
                    {couponMsg.text || "کد تخفیف معتبر نیست!"}
                  </p>
                ) : null}

                {appliedGiftCard ? (
                  <p className="text-[13px] flex flex-wrap items-center gap-x-2 gap-y-1">
                    <span className="text-[#14C753] font-[600]">کارت هدیه اعمال شد</span>
                    <span className="text-[#6F7285] font-[400]">
                      مبلغ {formatPrice(appliedGiftCard.appliedAmount || 0)} تومان اعتبار کارت هدیه از سفارش شما کسر شد!
                    </span>
                  </p>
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
