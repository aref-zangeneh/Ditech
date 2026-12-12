"use client";

import React from "react";
import Image from "next/image";
import solarDelivery from "../../../public/images/icon/solar-delivery.svg";
import { formatPrice } from "@/lib/formatPrice";

/**
 * Cart Summary Card matching Figma 555:3865 (Desktop) & 1040:13323 (Mobile).
 */
export default function CartSummary({
  step = "basket",
  totalItems = 0,
  totalDiscountDisplay = 0,
  shippingCost = 0,
  shippingMethodId = "post",
  clubDiscount = 0,
  upsellExtraDiscount = 0,
  couponDiscount = 0,
  appliedCouponCode = "",
  giftCardDiscount = 0,
  appliedGiftCardCode = "",
  finalPayable = 0,
  isSubmitting = false,
  onNextStep,
  onPrevStep,
  onPlaceOrder,
}) {
  return (
    <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-[22px] sm:p-[25px] flex flex-col gap-[20px] yekanImp">
      {/* Header: سبد خرید ۳ محصول — Figma 619:3501 */}
      <p className="text-right leading-none">
        <span className="text-[13px] font-[400] text-[#292A33]">سبد خرید</span>{" "}
        <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
          {formatPrice(totalItems)} محصول
        </span>
      </p>

      {/* Breakdown Rows */}
      <div className="flex flex-col gap-[20px] w-full">
        {/* جمع تخفیف‌ها — Figma 594:1871 */}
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

        {/* Additional step-specific rows on Shipping & Payment steps */}
        {step !== "basket" && (
          <div className="flex items-center justify-between gap-[10px] w-full text-[13px]">
            <span className="text-[#292A33]">هزینه ارسال</span>
            <span className="text-[#6F7285] font-[500] whitespace-nowrap">
              {shippingCost > 0
                ? `${formatPrice(shippingCost)} تومان`
                : shippingMethodId === "tipax"
                ? "پس‌کرایه"
                : "رایگان"}
            </span>
          </div>
        )}

        {step !== "basket" && clubDiscount > 0 && (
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

        {step !== "basket" && couponDiscount > 0 && (
          <div className="flex items-center justify-between gap-[10px] w-full text-[12px]">
            <span className="text-[#14C753]">
              کد تخفیف ({appliedCouponCode})
            </span>
            <span className="text-[#14C753] font-[600] whitespace-nowrap">
              − {formatPrice(couponDiscount)} تومان
            </span>
          </div>
        )}

        {step !== "basket" && giftCardDiscount > 0 && (
          <div className="flex items-center justify-between gap-[10px] w-full text-[12px]">
            <span className="text-[#14C753]">
              کارت هدیه ({appliedGiftCardCode})
            </span>
            <span className="text-[#14C753] font-[600] whitespace-nowrap">
              − {formatPrice(giftCardDiscount)} تومان
            </span>
          </div>
        )}

        {/* Hairline Divider — Figma G100: #E3E6F8 */}
        <div className="w-full h-[1px] bg-[#E3E6F8]" aria-hidden="true" />

        {/* جمع سبد خرید — Figma 594:1860 */}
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

      {/* CTA Button + Delivery Note — Figma 555:3880 */}
      <div className="flex flex-col gap-[16px] w-full">
        {step === "basket" && (
          <button
            type="button"
            onClick={onNextStep}
            className="w-full h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] active:scale-[0.99] text-white text-[13px] font-[600] flex items-center justify-center transition-all cursor-pointer"
          >
            مرحله بعدی سفارش
          </button>
        )}

        {step === "shipping" && (
          <div className="flex flex-col gap-[10px]">
            <button
              type="button"
              onClick={onNextStep}
              className="w-full h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] active:scale-[0.99] text-white text-[13px] font-[600] flex items-center justify-center transition-all cursor-pointer"
            >
              مرحله بعدی سفارش
            </button>
            <button
              type="button"
              onClick={onPrevStep}
              className="w-full h-[40px] rounded-[10px] border border-[#E6E7EF] hover:border-[#F57313]/50 text-[#6F7285] hover:text-[#292A33] text-[12px] font-[500] flex items-center justify-center transition-colors cursor-pointer"
            >
              بازگشت به سبد خرید
            </button>
          </div>
        )}

        {step === "payment" && (
          <div className="flex flex-col gap-[10px]">
            <button
              type="button"
              disabled={isSubmitting}
              onClick={onPlaceOrder}
              className="w-full h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] disabled:bg-gray-300 active:scale-[0.99] text-white text-[13px] font-[600] flex items-center justify-center transition-all cursor-pointer"
            >
              {isSubmitting ? "در حال ثبت سفارش..." : "پرداخت و ثبت سفارش"}
            </button>
            <button
              type="button"
              onClick={onPrevStep}
              className="w-full h-[40px] rounded-[10px] border border-[#E6E7EF] hover:border-[#F57313]/50 text-[#6F7285] hover:text-[#292A33] text-[12px] font-[500] flex items-center justify-center transition-colors cursor-pointer"
            >
              بازگشت به مرحله ارسال
            </button>
          </div>
        )}

        {/* Delivery Note — Figma 555:3899 */}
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
      </div>
    </div>
  );
}
