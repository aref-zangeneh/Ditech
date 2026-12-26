"use client";

import React from "react";
import Image from "next/image";
import solarDelivery from "../../../public/images/icon/solar-delivery.svg";
import { formatPrice } from "@/lib/formatPrice";

/**
 * Cart & Checkout Summary Card matching Figma:
 * - Basket (555:3865 & 1040:13323)
 * - Shipping Info (621:3856)
 * - Payment (669:2980)
 */
export default function CartSummary({
  step = "basket",
  totalItems = 0,
  totalDiscountDisplay = 0,
  shippingCost = 0,
  shippingMethodId = "post",
  hasSelectedAddress = true,
  clubDiscount = 0,
  upsellExtraDiscount = 0,
  couponDiscount = 0,
  appliedCouponCode = "",
  giftCardDiscount = 0,
  appliedGiftCardCode = "",
  finalPayable = 0,
  isSubmitting = false,
  paymentDisabled = false,
  paymentDisabledReason = "",
  onNextStep,
  onPrevStep,
  onPlaceOrder,
}) {
  const isPaymentStep = step === "payment";
  const isShippingStep = step === "shipping";
  const isBasketStep = step === "basket";

  return (
    <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-[22px] sm:p-[25px] flex flex-col gap-[20px] yekanImp">
      {/* Header on Basket & Mobile: سبد خرید ۳ محصول — Figma 619:3501 / 1040:14011 */}
      {isBasketStep && (
        <p className="text-right leading-none">
          <span className="text-[13px] font-[400] text-[#292A33]">سبد خرید</span>{" "}
          <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
            {formatPrice(totalItems)} محصول
          </span>
        </p>
      )}
      {isShippingStep && (
        <p className="text-right leading-none lg:hidden">
          <span className="text-[13px] font-[400] text-[#292A33]">سبد خرید</span>{" "}
          <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
            {formatPrice(totalItems)} محصول
          </span>
        </p>
      )}

      {/* Breakdown Rows */}
      <div className="flex flex-col gap-[18px] w-full">
        {/* جمع تخفیف‌ها */}
        <div className="flex items-center justify-between gap-[10px] w-full">
          <span className="text-[13px] font-[400] text-[#292A33]">
            جمع تخفیف‌ها
          </span>
          <div className="inline-flex items-baseline gap-[3px] text-[#6F7285] whitespace-nowrap">
            <span className="text-[16px] font-[600] leading-none">
              {formatPrice(totalDiscountDisplay)}
            </span>
            <span className="text-[11px] font-[400] leading-[20px]">تومان</span>
          </div>
        </div>

        {/* هزینه ارسال — shown on Payment step (Figma 669:2980) */}
        {isPaymentStep && (
          <>
            <div className="w-full h-[1px] bg-[#E3E6F8]" aria-hidden="true" />
            <div className="flex items-center justify-between gap-[10px] w-full">
              <span className="text-[13px] font-[400] text-[#292A33]">
                هزینه ارسال
              </span>
              {shippingCost > 0 ? (
                <div className="inline-flex items-baseline gap-[3px] text-[#6F7285] whitespace-nowrap">
                  <span className="text-[16px] font-[600] leading-none">
                    {formatPrice(shippingCost)}
                  </span>
                  <span className="text-[11px] font-[400] leading-[20px]">تومان</span>
                </div>
              ) : (
                <span className="text-[13px] font-[500] text-[#6F7285] whitespace-nowrap">
                  {shippingMethodId === "tipax" ? "پرداخت هنگام تحویل" : "رایگان"}
                </span>
              )}
            </div>
          </>
        )}

        {/* کد تخفیف — Figma 669:2980 */}
        {step !== "basket" && couponDiscount > 0 && (
          <>
            {isPaymentStep && <div className="w-full h-[1px] bg-[#E3E6F8]" aria-hidden="true" />}
            <div className="flex items-center justify-between gap-[10px] w-full">
              <span className="text-[13px] font-[400] text-[#292A33]">
                کد تخفیف
                {appliedCouponCode ? (
                  <span className="text-[11px] text-[#6F7285] mr-1">
                    ({appliedCouponCode})
                  </span>
                ) : null}
              </span>
              <div className="inline-flex items-baseline gap-[3px] text-[#6F7285] whitespace-nowrap">
                <span className="text-[16px] font-[600] leading-none" dir="ltr">
                  -{formatPrice(couponDiscount)}
                </span>
                <span className="text-[11px] font-[400] leading-[20px]">تومان</span>
              </div>
            </div>
          </>
        )}

        {/* کارت هدیه */}
        {step !== "basket" && giftCardDiscount > 0 && (
          <>
            {isPaymentStep && <div className="w-full h-[1px] bg-[#E3E6F8]" aria-hidden="true" />}
            <div className="flex items-center justify-between gap-[10px] w-full">
              <span className="text-[13px] font-[400] text-[#292A33]">
                کارت هدیه
                {appliedGiftCardCode ? (
                  <span className="text-[11px] text-[#6F7285] mr-1">
                    ({appliedGiftCardCode})
                  </span>
                ) : null}
              </span>
              <div className="inline-flex items-baseline gap-[3px] text-[#14C753] whitespace-nowrap">
                <span className="text-[16px] font-[600] leading-none" dir="ltr">
                  -{formatPrice(giftCardDiscount)}
                </span>
                <span className="text-[11px] font-[400] leading-[20px]">تومان</span>
              </div>
            </div>
          </>
        )}

        {/* تخفیف باشگاه مشتریان و مکمل (در صورت اعمال روی پرداخت) */}
        {isPaymentStep && clubDiscount > 0 && (
          <div className="flex items-center justify-between gap-[10px] w-full text-[12px]">
            <span className="text-[#14C753]">تخفیف باشگاه مشتریان</span>
            <span className="text-[#14C753] font-[600] whitespace-nowrap">
              − {formatPrice(clubDiscount)} تومان
            </span>
          </div>
        )}

        {step !== "basket" && upsellExtraDiscount > 0 && (
          <div className="flex items-center justify-between gap-[10px] w-full text-[12px]">
            <span className="text-[#14C753]">تخفیف ۵٪ کالای مکمل</span>
            <span className="text-[#14C753] font-[600] whitespace-nowrap">
              − {formatPrice(upsellExtraDiscount)} تومان
            </span>
          </div>
        )}

        {/* Hairline Divider — Figma G100: #E3E6F8 */}
        <div className="w-full h-[1px] bg-[#E3E6F8]" aria-hidden="true" />

        {/* جمع سبد خرید — Figma 594:1860 & 669:2980 */}
        <div className="flex items-center justify-between gap-[10px] w-full">
          <span className="text-[13px] font-[400] text-[#292A33] shrink-0">
            جمع سبد خرید
          </span>
          <div className="inline-flex items-baseline gap-[3px] text-[#F57313] whitespace-nowrap">
            <span className="text-[22px] sm:text-[24px] font-[600] leading-none">
              {formatPrice(finalPayable)}
            </span>
            <span className="text-[11px] font-[400] leading-[20px]">تومان</span>
          </div>
        </div>
      </div>

      {/* CTA Button + Optional Delivery Note */}
      <div className="flex flex-col gap-[16px] w-full">
        {isBasketStep && (
          <button
            type="button"
            onClick={onNextStep}
            className="w-full h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] active:scale-[0.99] text-white text-[13px] font-[600] flex items-center justify-center transition-all cursor-pointer"
          >
            مرحله بعدی سفارش
          </button>
        )}

        {isShippingStep && (
          <button
            type="button"
            onClick={onNextStep}
            className="w-full h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] active:scale-[0.99] text-white text-[13px] font-[600] flex items-center justify-center transition-all cursor-pointer"
          >
            مرحله بعدی سفارش
          </button>
        )}

        {isPaymentStep && (
          <div className="flex flex-col gap-2 w-full">
            <button
              type="button"
              disabled={isSubmitting || paymentDisabled}
              onClick={onPlaceOrder}
              className="w-full h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] disabled:bg-gray-300 disabled:text-gray-500 disabled:cursor-not-allowed active:scale-[0.99] text-white text-[13px] font-[600] flex items-center justify-center transition-all cursor-pointer"
            >
              {isSubmitting ? "در حال ثبت سفارش..." : "پرداخت و ثبت سفارش"}
            </button>
            {paymentDisabled && paymentDisabledReason && (
              <p className="text-[11px] text-[#F61919] text-center leading-relaxed">
                {paymentDisabledReason}
              </p>
            )}
          </div>
        )}

        {/* Delivery Note — shown on Basket & Shipping steps (Figma 555:3899 & 621:3856), hidden on Payment (669:2980) */}
        {!isPaymentStep && (
          <div className="flex items-center gap-[10px] py-[5px] w-full">
            <Image
              src={solarDelivery}
              alt=""
              width={24}
              height={24}
              className="w-[24px] h-[24px] shrink-0"
            />
            <p className="flex-1 text-[11px] font-[400] leading-[20px] text-[#6F7285] text-right">
              هزینه‌ی ارسال پس از انتخاب نحوه‌ی ارسال، به مبلغ کل اضافه می‌شود.
            </p>
          </div>
        )}
      </div>
    </div>
  );
}
