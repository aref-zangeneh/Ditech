"use client";

import React from "react";
import Link from "next/link";
import { formatPrice } from "@/lib/formatPrice";
import { CHECKOUT_DELIVERY_SLOTS, toPersianDigits } from "./checkoutDemoData";

/**
 * Step 2: اطلاعات ارسال و خریدار — Pixel-perfect implementation of Figma:
 * - Desktop: 621:3856 (including filled & empty states for legal buyer, address, and shipping methods)
 * - Mobile: 1040:14011
 */
export default function CheckoutShippingStep({
  currentUser,
  isPreviewMode = false,
  buyerType = "individual",
  onBuyerTypeChange,
  buyerInfo = {},
  onOpenBuyerModal,
  selectedAddress = null,
  onOpenChooseAddressModal,
  onOpenAddAddressModal,
  shippingMethods = [],
  shippingMethodId = "post",
  onSelectShippingMethod,
  shippingNotes = "",
  onShippingNotesChange,
  deliveryDate = "",
  onDeliveryDateChange,
}) {
  const fullBuyerName =
    `${buyerInfo.firstName || ""} ${buyerInfo.lastName || ""}`.trim() ||
    (currentUser
      ? `${currentUser.firstName || ""} ${currentUser.lastName || ""}`.trim()
      : "");

  const hasIndividualInfo = Boolean(fullBuyerName || buyerInfo.nationalCode);
  const hasLegalInfo = Boolean(
    buyerInfo.company && (buyerInfo.economicCode || buyerInfo.companyNationalId)
  );

  const isIndividualSelected = buyerType === "individual";
  const isLegalSelected = buyerType === "legal";

  const getShippingPriceText = (m) => {
    if (m.costText) return m.costText;
    const c = Number(m.cost || 0);
    if (c > 0) return `${formatPrice(c)} تومان`;
    if (m.id === "tipax") return "پرداخت هنگام تحویل";
    return "رایگان";
  };

  return (
    <div className="flex flex-col gap-[20px] w-full yekanImp">
      {/* Guest Login Hint Banner (only in real live checkout when unauthenticated) */}
      {!currentUser && !isPreviewMode && (
        <div className="bg-[#FFF3EB] border border-[#F57313]/30 rounded-[14px] px-4 py-3 flex flex-wrap items-center justify-between gap-2 text-[13px]">
          <span className="text-[#292A33]">
            برای ذخیره آدرس‌ها، امتیاز باشگاه مشتریان و پیگیری سفارش وارد حساب کاربری شوید.
          </span>
          <Link
            href="/login?redirect=/cart"
            className="text-[#F57313] font-[600] hover:underline"
          >
            ورود یا ثبت‌نام
          </Link>
        </div>
      )}

      {/* CARD 1: اطلاعات خریدار (Bill To) — Figma 775:5395 */}
      <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-[20px] sm:p-[30px] flex flex-col gap-[22px]">
        <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
          اطلاعات خریدار
        </h2>

        {/* Option 1: خریدار حقیقی */}
        <div className="flex items-start gap-[10px] w-full">
          <button
            type="button"
            onClick={() => onBuyerTypeChange?.("individual")}
            aria-label="انتخاب خریدار حقیقی"
            className="shrink-0 mt-[1px] cursor-pointer"
          >
            <img
              src={
                isIndividualSelected
                  ? "/images/checkout/checkbox-checked.svg"
                  : "/images/checkout/checkbox-unchecked.svg"
              }
              alt=""
              width={24}
              height={24}
              className="w-[24px] h-[24px]"
            />
          </button>

          <div className="flex flex-col gap-[16px] sm:gap-[20px] flex-1 min-w-0">
            <button
              type="button"
              onClick={() => onBuyerTypeChange?.("individual")}
              className="flex flex-col gap-[6px] text-right cursor-pointer w-fit"
            >
              <span
                className={`text-[13px] leading-normal ${
                  isIndividualSelected
                    ? "text-[#F57313] font-[600]"
                    : "text-[#292A33] font-[400]"
                }`}
              >
                خریدار حقیقی
              </span>
              <span className="text-[13px] font-[400] text-[#6F7285]">
                خرید به‌نام خودم
              </span>
            </button>

            {hasIndividualInfo ? (
              <div className="bg-white border border-[#E6E7EF] rounded-[12px] p-[14px] sm:p-[16px] w-full sm:w-fit flex items-center justify-between sm:justify-start gap-[16px] sm:gap-[20px]">
                {/* Desktop: Edit Circle first on right; Mobile: fields on right, edit circle on left (matches 621:3856 & 1040:14011) */}
                <button
                  type="button"
                  onClick={() => onOpenBuyerModal?.("individual")}
                  aria-label="ویرایش اطلاعات خریدار حقیقی"
                  className="hidden sm:flex bg-[#FFF3EB] hover:bg-[#ffe7d6] p-[6px] rounded-full shrink-0 transition-colors cursor-pointer"
                >
                  <img
                    src="/images/checkout/edit-pencil.svg"
                    alt=""
                    width={24}
                    height={24}
                    className="w-[24px] h-[24px]"
                  />
                </button>

                <div className="flex flex-col sm:flex-row sm:items-center gap-[10px] sm:gap-[20px] flex-1 min-w-0">
                  <div className="flex items-center justify-between sm:justify-start gap-[9px]">
                    <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                      خریدار
                    </span>
                    <span className="text-[13px] font-[400] text-[#292A33]">
                      {fullBuyerName || "—"}
                    </span>
                  </div>

                  {buyerInfo.nationalCode && (
                    <>
                      <div
                        className="hidden sm:block w-[1px] h-[24px] bg-[#E6E7EF] shrink-0"
                        aria-hidden="true"
                      />
                      <div className="flex items-center justify-between sm:justify-start gap-[9px]">
                        <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                          شناسه ملی
                        </span>
                        <span className="text-[13px] font-[400] text-[#292A33] faNum">
                          {toPersianDigits(buyerInfo.nationalCode)}
                        </span>
                      </div>
                    </>
                  )}
                </div>

                <button
                  type="button"
                  onClick={() => onOpenBuyerModal?.("individual")}
                  aria-label="ویرایش اطلاعات خریدار حقیقی"
                  className="sm:hidden flex bg-[#FFF3EB] p-[6px] rounded-full shrink-0 cursor-pointer"
                >
                  <img
                    src="/images/checkout/edit-pencil.svg"
                    alt=""
                    width={22}
                    height={22}
                    className="w-[22px] h-[22px]"
                  />
                </button>
              </div>
            ) : (
              <div>
                <button
                  type="button"
                  onClick={() => onOpenBuyerModal?.("individual")}
                  className="bg-[#FFF3EB] hover:bg-[#ffe7d6] text-[#F57313] h-[36px] px-[12px] py-[6px] rounded-full inline-flex items-center gap-[5px] text-[13px] font-[400] transition-colors cursor-pointer"
                >
                  <img
                    src="/images/checkout/plus-orange.svg"
                    alt=""
                    width={20}
                    height={20}
                    className="w-[20px] h-[20px]"
                  />
                  <span>افزودن اطلاعات خریدار حقیقی</span>
                </button>
              </div>
            )}
          </div>
        </div>

        {/* Option 2: خریدار حقوقی */}
        <div className="flex items-start gap-[10px] w-full">
          <button
            type="button"
            onClick={() => {
              onBuyerTypeChange?.("legal");
              if (!hasLegalInfo) onOpenBuyerModal?.("legal");
            }}
            aria-label="انتخاب خریدار حقوقی"
            className="shrink-0 mt-[1px] cursor-pointer"
          >
            <img
              src={
                isLegalSelected
                  ? "/images/checkout/checkbox-checked.svg"
                  : "/images/checkout/checkbox-unchecked.svg"
              }
              alt=""
              width={24}
              height={24}
              className="w-[24px] h-[24px]"
            />
          </button>

          <div className="flex flex-col gap-[16px] sm:gap-[20px] flex-1 min-w-0">
            <button
              type="button"
              onClick={() => onBuyerTypeChange?.("legal")}
              className="flex flex-col gap-[6px] text-right cursor-pointer w-fit"
            >
              <span
                className={`text-[13px] leading-normal ${
                  isLegalSelected
                    ? "text-[#F57313] font-[600]"
                    : "text-[#292A33] font-[400]"
                }`}
              >
                خریدار حقوقی
              </span>
              <span className="text-[13px] font-[400] text-[#6F7285]">
                خرید برای شرکت یا سازمان
              </span>
            </button>

            {hasLegalInfo ? (
              <div className="bg-white border border-[#E6E7EF] rounded-[12px] p-[14px] sm:p-[16px] w-full sm:w-fit flex items-center justify-between sm:justify-start gap-[16px] sm:gap-[20px]">
                <button
                  type="button"
                  onClick={() => onOpenBuyerModal?.("legal")}
                  aria-label="ویرایش اطلاعات خریدار حقوقی"
                  className="hidden sm:flex bg-[#FFF3EB] hover:bg-[#ffe7d6] p-[6px] rounded-full shrink-0 transition-colors cursor-pointer"
                >
                  <img
                    src="/images/checkout/edit-pencil.svg"
                    alt=""
                    width={24}
                    height={24}
                    className="w-[24px] h-[24px]"
                  />
                </button>

                <div className="flex flex-col sm:flex-row sm:flex-wrap sm:items-center gap-[10px] sm:gap-[20px] flex-1 min-w-0">
                  {fullBuyerName && (
                    <div className="flex items-center justify-between sm:justify-start gap-[9px]">
                      <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                        خریدار
                      </span>
                      <span className="text-[13px] font-[400] text-[#292A33]">
                        {fullBuyerName}
                      </span>
                    </div>
                  )}

                  {buyerInfo.company && (
                    <>
                      <div
                        className="hidden sm:block w-[1px] h-[24px] bg-[#E6E7EF] shrink-0"
                        aria-hidden="true"
                      />
                      <div className="flex items-center justify-between sm:justify-start gap-[9px]">
                        <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                          نام شرکت
                        </span>
                        <span className="text-[13px] font-[400] text-[#292A33]">
                          {buyerInfo.company}
                        </span>
                      </div>
                    </>
                  )}

                  {buyerInfo.economicCode && (
                    <>
                      <div
                        className="hidden sm:block w-[1px] h-[24px] bg-[#E6E7EF] shrink-0"
                        aria-hidden="true"
                      />
                      <div className="flex items-center justify-between sm:justify-start gap-[9px]">
                        <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                          کد اقتصادی
                        </span>
                        <span className="text-[13px] font-[400] text-[#292A33] faNum">
                          {toPersianDigits(buyerInfo.economicCode)}
                        </span>
                      </div>
                    </>
                  )}

                  {buyerInfo.companyNationalId && (
                    <>
                      <div
                        className="hidden sm:block w-[1px] h-[24px] bg-[#E6E7EF] shrink-0"
                        aria-hidden="true"
                      />
                      <div className="flex items-center justify-between sm:justify-start gap-[9px]">
                        <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                          شناسه ملی
                        </span>
                        <span className="text-[13px] font-[400] text-[#292A33] faNum">
                          {toPersianDigits(buyerInfo.companyNationalId)}
                        </span>
                      </div>
                    </>
                  )}
                </div>

                <button
                  type="button"
                  onClick={() => onOpenBuyerModal?.("legal")}
                  aria-label="ویرایش اطلاعات خریدار حقوقی"
                  className="sm:hidden flex bg-[#FFF3EB] p-[6px] rounded-full shrink-0 cursor-pointer"
                >
                  <img
                    src="/images/checkout/edit-pencil.svg"
                    alt=""
                    width={22}
                    height={22}
                    className="w-[22px] h-[22px]"
                  />
                </button>
              </div>
            ) : (
              <div>
                <button
                  type="button"
                  onClick={() => onOpenBuyerModal?.("legal")}
                  className="bg-[#FFF3EB] hover:bg-[#ffe7d6] text-[#F57313] h-[36px] px-[12px] py-[6px] rounded-full inline-flex items-center gap-[5px] text-[13px] font-[400] transition-colors cursor-pointer"
                >
                  <img
                    src="/images/checkout/plus-orange.svg"
                    alt=""
                    width={20}
                    height={20}
                    className="w-[20px] h-[20px]"
                  />
                  <span>افزودن اطلاعات خریدار حقوقی</span>
                </button>
              </div>
            )}
          </div>
        </div>
      </section>

      {/* CARD 2: آدرس دریافت سفارش (Ship To) — Figma 621:3915 (filled) & 679:3541 (empty) */}
      <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-[20px] sm:p-[30px]">
        {selectedAddress ? (
          <div className="flex flex-col sm:flex-row items-stretch sm:items-start justify-between gap-[18px]">
            {/* Right: Header + Address Details */}
            <div className="flex flex-col gap-[20px] flex-1 min-w-0">
              <div className="flex items-center justify-between sm:justify-start gap-[16px]">
                <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
                  آدرس دریافت سفارش
                </h2>
                <button
                  type="button"
                  onClick={onOpenChooseAddressModal}
                  className="bg-[#FFF3EB] hover:bg-[#ffe7d6] text-[#F57313] h-[36px] px-[12px] py-[6px] rounded-full inline-flex items-center gap-[5px] text-[13px] font-[400] transition-colors cursor-pointer shrink-0"
                >
                  <img
                    src="/images/checkout/location-pin.svg"
                    alt=""
                    width={20}
                    height={20}
                    className="w-[20px] h-[20px]"
                  />
                  <span>تغییر آدرس</span>
                </button>
              </div>

              <div className="flex flex-col gap-[10px] text-right">
                <div className="flex flex-col gap-[2px]">
                  <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                    گیرنده
                  </span>
                  <span className="text-[13px] font-[400] text-[#292A33]">
                    {selectedAddress.receiver ||
                      `${selectedAddress.firstName || ""} ${selectedAddress.lastName || ""}`.trim()}
                  </span>
                </div>

                <div className="flex flex-col gap-[2px]">
                  <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                    آدرس پستی
                  </span>
                  <span className="text-[13px] font-[400] text-[#292A33] leading-[22px]">
                    {selectedAddress.address1}
                  </span>
                </div>

                {selectedAddress.zipPostalCode && (
                  <div className="flex flex-col gap-[2px]">
                    <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                      کد پستی
                    </span>
                    <span className="text-[13px] font-[400] text-[#292A33] faNum">
                      {toPersianDigits(selectedAddress.zipPostalCode)}
                    </span>
                  </div>
                )}
              </div>
            </div>

            {/* Left: Map Preview Thumbnail — Figma 632:2344 (190x190px #F1F1FB rounded-[16px]) */}
            <div className="w-full sm:w-[190px] h-[150px] sm:h-[190px] rounded-[16px] bg-[#F1F1FB] shrink-0 relative overflow-hidden flex items-center justify-center">
              <svg
                className="w-full h-full opacity-55"
                viewBox="0 0 190 190"
                fill="none"
                xmlns="http://www.w3.org/2000/svg"
                aria-hidden="true"
              >
                <path d="M0 50H190M0 126H190M60 0V190M136 0V190" stroke="#E3E6F8" strokeWidth="4" />
                <path d="M0 95L190 62" stroke="#E6E7EF" strokeWidth="3" />
              </svg>
              <span className="absolute w-[36px] h-[36px] rounded-full bg-white shadow-xs flex items-center justify-center">
                <img
                  src="/images/checkout/location-pin.svg"
                  alt=""
                  width={20}
                  height={20}
                  className="w-[20px] h-[20px]"
                />
              </span>
            </div>
          </div>
        ) : (
          <div className="flex flex-col gap-[16px]">
            <div className="flex items-center justify-between sm:justify-start gap-[16px]">
              <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
                آدرس دریافت سفارش
              </h2>
              <button
                type="button"
                onClick={onOpenAddAddressModal}
                className="bg-[#FFF3EB] hover:bg-[#ffe7d6] text-[#F57313] h-[36px] px-[12px] py-[6px] rounded-full inline-flex items-center gap-[5px] text-[13px] font-[400] transition-colors cursor-pointer shrink-0"
              >
                <img
                  src="/images/checkout/plus-orange.svg"
                  alt=""
                  width={20}
                  height={20}
                  className="w-[20px] h-[20px]"
                />
                <span>افزودن آدرس</span>
              </button>
            </div>
            <p className="text-[13px] font-[400] text-[#292A33]">
              برای ادامه فرآیند خرید، لطفا آدرس را وارد کنید!
            </p>
          </div>
        )}
      </section>

      {/* CARD 3: روش ارسال — Figma 621:3856 & 679:3542 */}
      <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-[20px] sm:p-[30px] flex flex-col gap-[20px]">
        <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
          روش ارسال
        </h2>

        {!selectedAddress ? (
          <p className="text-[13px] font-[400] text-[#292A33]">
            لطفا ابتدا آدرس را وارد کنید.
          </p>
        ) : (
          <div className="flex flex-col gap-[20px]">
            {shippingMethods.map((m) => {
              const active = m.id === shippingMethodId;
              return (
                <button
                  key={m.id}
                  type="button"
                  onClick={() => onSelectShippingMethod?.(m.id)}
                  className="flex items-start gap-[10px] text-right cursor-pointer w-fit group"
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
                    className="w-[24px] h-[24px] shrink-0"
                  />
                  <div className="flex flex-col gap-[6px]">
                    <span
                      className={`text-[13px] leading-normal transition-colors ${
                        active
                          ? "text-[#F57313] font-[600]"
                          : "text-[#292A33] font-[400] group-hover:text-[#F57313]"
                      }`}
                    >
                      {m.title}
                    </span>
                    <span className="text-[13px] font-[400] text-[#6F7285] faNum">
                      {getShippingPriceText(m)}
                    </span>
                  </div>
                </button>
              );
            })}
          </div>
        )}
      </section>

      {/* CARD 4: توضیحات نحوه ارسال — Figma 775:5443 */}
      {selectedAddress && (
        <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-[20px] sm:p-[30px] flex flex-col gap-[16px]">
          <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
            توضیحات نحوه ارسال
          </h2>
          <div className="flex flex-col gap-[10px]">
            <label
              htmlFor="checkout-shipping-notes"
              className="text-[13px] font-[400] text-[#292A33]"
            >
              درمورد نحوه ارسال نکته‌ای دارید؟ اینجا بنویسید:
            </label>
            <textarea
              id="checkout-shipping-notes"
              rows={3}
              value={shippingNotes}
              onChange={(e) => onShippingNotesChange?.(e.target.value)}
              className="w-full min-h-[108px] rounded-[10px] bg-[#F1F1FB] border border-transparent focus:bg-white focus:border-[#E6E7EF] p-[16px] text-[13px] text-[#292A33] focus:outline-none transition-colors resize-none"
            />
          </div>
        </section>
      )}

      {/* CARD 5: زمان ارسال — Figma 657:2446 */}
      {selectedAddress && (
        <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-[20px] sm:p-[30px] flex flex-col gap-[20px]">
          <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
            زمان ارسال
          </h2>

          <div className="grid grid-cols-2 sm:flex sm:flex-wrap gap-[12px] sm:gap-[18px]">
            {CHECKOUT_DELIVERY_SLOTS.map((slot) => {
              const slotValue = `${slot.dayLabel} بازه ${slot.timeLabel}`;
              const active =
                deliveryDate === slotValue || deliveryDate === slot.id;
              return (
                <button
                  key={slot.id}
                  type="button"
                  onClick={() => onDeliveryDateChange?.(slotValue)}
                  className={`rounded-[10px] p-[14px] sm:p-[15px] min-w-[136px] flex flex-col items-start sm:items-center justify-center gap-[8px] transition-colors cursor-pointer faNum ${
                    active
                      ? "bg-[#F57313] text-white"
                      : "bg-[#F1F1FB] hover:bg-[#FFF3EB] text-[#292A33]"
                  }`}
                >
                  <span
                    className={`text-[13px] ${
                      active ? "font-[600] text-white" : "font-[400] text-[#292A33]"
                    }`}
                  >
                    {slot.dayLabel}
                  </span>
                  <span
                    className={`text-[12px] sm:text-[13px] font-[400] ${
                      active ? "text-white/95" : "text-[#6F7285]"
                    }`}
                  >
                    {slot.timeLabel}
                  </span>
                </button>
              );
            })}
          </div>
        </section>
      )}
    </div>
  );
}
