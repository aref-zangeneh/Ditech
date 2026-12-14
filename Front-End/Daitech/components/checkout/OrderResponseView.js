"use client";

import React, { useState } from "react";
import Link from "next/link";
import CartStepIndicator from "./CartStepIndicator";
import { formatPrice } from "@/lib/formatPrice";
import OrderInvoiceModal, {
  downloadOrderInvoicePdf,
} from "../profile/OrderInvoiceModal";
import {
  DEMO_ORDER_SUCCESS,
  DEMO_ORDER_FAILED,
  toPersianDigits,
} from "./checkoutDemoData";

/**
 * Pixel-perfect Order Response screens matching Figma:
 * - Successful: 669:3630 (Desktop) & 1050:7549 (Mobile)
 * - Failed: 672:2709 (Desktop) & 1050:7974 (Mobile)
 */
export default function OrderResponseView({
  status = "success", // "success" | "failed"
  order = null,
  onRetry,
  showStepper = true,
}) {
  const isSuccess = status === "success";
  const [invoiceOpen, setInvoiceOpen] = useState(false);
  const [downloadingInvoice, setDownloadingInvoice] = useState(false);
  const resolvedOrderId = Number(order?.id || order?.orderId || 0);

  const handleInvoiceAction = async () => {
    if (resolvedOrderId > 0) {
      setDownloadingInvoice(true);
      const res = await downloadOrderInvoicePdf(
        resolvedOrderId,
        order?.orderNumber
      );
      setDownloadingInvoice(false);
      if (res.ok) return;
    }
    setInvoiceOpen(true);
  };

  const orderNumber = toPersianDigits(
    order?.orderNumber ||
      (isSuccess ? DEMO_ORDER_SUCCESS.orderNumber : DEMO_ORDER_FAILED.orderNumber)
  );

  const gatewayName =
    order?.gatewayName ||
    order?.paymentGateway ||
    order?.paymentMethod ||
    DEMO_ORDER_SUCCESS.gatewayName;

  const paymentCategory = order?.paymentCategory || "online_gateway";
  const paymentCategoryLabel =
    order?.paymentCategoryLabel ||
    (paymentCategory === "installment"
      ? "پرداخت اقساطی (BNPL)"
      : paymentCategory === "wallet"
      ? "کیف پول دای‌تک"
      : paymentCategory === "offline"
      ? "پرداخت در محل"
      : "پرداخت آنلاین");
  const isInstallment = paymentCategory === "installment";
  const installmentCount = Number(order?.installmentCount || 4);
  const installmentAmount = Number(order?.installmentAmount || 0);
  const paymentLogoUrl = order?.paymentLogoUrl || "";

  const paidAt = order?.paidAt || DEMO_ORDER_SUCCESS.paidAt;

  const shippingCost =
    order?.shippingCost !== undefined && order?.shippingCost !== null
      ? Number(order.shippingCost)
      : DEMO_ORDER_SUCCESS.shippingCost;

  const totalAmount =
    order?.total !== undefined && order?.total !== null
      ? Number(order.total)
      : order?.amount !== undefined && order?.amount !== null
      ? Number(order.amount)
      : DEMO_ORDER_SUCCESS.total;

  const createdAt = order?.createdAt || DEMO_ORDER_SUCCESS.createdAt;

  const recipientName =
    order?.recipientName ||
    order?.shippingAddress?.receiver ||
    order?.address?.receiver ||
    DEMO_ORDER_SUCCESS.recipientName;

  const recipientPhone = toPersianDigits(
    order?.recipientPhone ||
      order?.shippingAddress?.phoneNumber ||
      order?.address?.phoneNumber ||
      DEMO_ORDER_SUCCESS.recipientPhone
  );

  const shippingMethod =
    order?.shippingMethod || DEMO_ORDER_SUCCESS.shippingMethod;

  const detailsHref =
    order?.id || order?.orderId
      ? `/profile?tab=orders&orderId=${encodeURIComponent(order.id || order.orderId)}`
      : "/profile?tab=orders";

  const row1 = [
    {
      label: "درگاه و نوع پرداخت",
      value: gatewayName,
      sub: isInstallment
        ? `${paymentCategoryLabel} • ${toPersianDigits(installmentCount)} قسط`
        : paymentCategoryLabel,
      logo: paymentLogoUrl,
    },
    { label: "تاریخ و ساعت پرداخت", value: toPersianDigits(paidAt) },
    {
      label: "هزینه ارسال",
      value:
        shippingCost > 0
          ? `${formatPrice(shippingCost)} تومان`
          : "رایگان / پس‌کرایه",
    },
    { label: "مبلغ سفارش", value: `${formatPrice(totalAmount)} تومان` },
  ];

  const row2 = [
    { label: "تاریخ ثبت", value: toPersianDigits(createdAt) },
    { label: "نام و نام خانوادگی گیرنده", value: recipientName },
    { label: "شماره تلفن", value: recipientPhone },
    { label: "روش ارسال", value: shippingMethod },
  ];

  return (
    <div className="max-w-[1340px] mx-auto px-4 py-6 sm:py-8 space-y-[30px] yekanImp">
      {/* Top 3-step stepper — all 3 green checkmarks (Figma 669:3630 & 672:2709) */}
      {showStepper && (
        <CartStepIndicator currentStep="done" canJumpToDone={false} />
      )}

      {/* Main White Surface Card — Figma 1340px width, min-h 600px, rounded-[20px] */}
      <section
        aria-label={isSuccess ? "پاسخ سفارش موفق" : "پاسخ سفارش ناموفق"}
        className="w-full bg-white border border-[#E6E7EF] rounded-[20px] min-h-[520px] sm:min-h-[600px] px-[20px] sm:px-[40px] py-[44px] sm:py-[64px] flex flex-col items-center justify-center"
      >
        {/* Top Centered Illustration + Title + Order Number + Primary CTA */}
        <div className="flex flex-col items-center gap-[20px] w-full max-w-[746px]">
          <div className="flex flex-col items-center gap-[28px] w-full">
            <div className="flex flex-col items-center gap-[10px] w-full">
              <img
                src={
                  isSuccess
                    ? "/images/checkout/order-success.svg"
                    : "/images/checkout/order-failed.svg"
                }
                alt={isSuccess ? "پرداخت موفق" : "پرداخت ناموفق"}
                width={100}
                height={100}
                className="w-[100px] h-[100px] shrink-0"
              />

              <h1 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33] text-center leading-[28px]">
                {isSuccess
                  ? "سفارش شما با موفقیت پرداخت و ثبت شد"
                  : "پرداخت ناموفق!"}
              </h1>

              {!isSuccess && (
                <p className="text-[13px] font-[400] text-[#6F7285] text-center leading-[24px] max-w-[540px]">
                  در صورت کسر مبلغ از حساب شما، وجه مربوطه ظرف ۴۸ ساعت به
                  حساب‌تان بازگردانده خواهد شد.
                </p>
              )}
            </div>

            {/* Order Number Block — Figma 669:4055 & 672:2774 */}
            <div className="flex flex-col items-center justify-center gap-[5px] text-[#6F7285]">
              <span className="text-[13px] font-[400] leading-normal">
                شماره سفارش شما
              </span>
              <span className="text-[16px] font-[600] leading-normal faNum">
                {orderNumber}
              </span>
            </div>
          </div>

          {/* Primary Orange Button (224x50px, rounded-[10px]) — Figma 669:4089 & 672:2777 */}
          {isSuccess ? (
            <div className="flex flex-wrap items-center justify-center gap-3 w-full">
              <Link
                href={detailsHref}
                className="w-full sm:w-[224px] h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] active:scale-[0.99] text-white text-[13px] font-[600] flex items-center justify-center transition-all"
              >
                مشاهده جزئیات
              </Link>
              <button
                type="button"
                onClick={handleInvoiceAction}
                disabled={downloadingInvoice}
                className="w-full sm:w-[190px] h-[50px] rounded-[10px] border border-[#E6E7EF] bg-white hover:bg-[#F9F9FD] disabled:opacity-60 text-[#292A33] text-[13px] font-[600] flex items-center justify-center gap-2 transition-all cursor-pointer"
              >
                <span>{downloadingInvoice ? "در حال دریافت..." : "دانلود فاکتور"}</span>
              </button>
            </div>
          ) : onRetry ? (
            <button
              type="button"
              onClick={onRetry}
              className="w-full sm:w-[224px] h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] active:scale-[0.99] text-white text-[13px] font-[600] flex items-center justify-center transition-all cursor-pointer"
            >
              پرداخت مجدد
            </button>
          ) : (
            <Link
              href="/cart?step=payment&demo=filled"
              className="w-full sm:w-[224px] h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] active:scale-[0.99] text-white text-[13px] font-[600] flex items-center justify-center transition-all"
            >
              پرداخت مجدد
            </Link>
          )}
        </div>

        {/* Success 2-Row × 4-Column Order Summary Grid — Figma 775:5590 */}
        {isSuccess && (
          <div className="w-full max-w-[898px] mt-[44px] sm:mt-[56px] flex flex-col gap-[24px] sm:gap-[30px]">
            {/* Row 1 */}
            <div className="grid grid-cols-2 md:flex md:items-center md:justify-between gap-y-[22px] gap-x-[16px] md:gap-[0px]">
              {row1.map((cell, idx) => (
                <React.Fragment key={cell.label}>
                  <div className="flex-1 flex flex-col items-center justify-center gap-[6px] text-center px-2">
                    <span className="text-[12px] sm:text-[13px] font-[400] text-[#292A33]">
                      {cell.label}
                    </span>
                    <span className="text-[13px] font-[600] text-[#292A33] faNum inline-flex items-center justify-center gap-1.5">
                      {cell.logo && (
                        <img
                          src={cell.logo}
                          alt={cell.value}
                          className="h-[18px] max-w-[54px] object-contain"
                        />
                      )}
                      <span>{cell.value}</span>
                    </span>
                    {cell.sub && (
                      <span className="text-[11px] font-[500] text-[#F57313]">
                        {cell.sub}
                      </span>
                    )}
                  </div>
                  {idx < row1.length - 1 && (
                    <div
                      className="hidden md:block w-[1px] h-[28px] bg-[#E6E7EF] shrink-0"
                      aria-hidden="true"
                    />
                  )}
                </React.Fragment>
              ))}
            </div>

            {/* Horizontal Divider */}
            <div className="w-full h-[1px] bg-[#E6E7EF]" aria-hidden="true" />

            {/* Row 2 */}
            <div className="grid grid-cols-2 md:flex md:items-center md:justify-between gap-y-[22px] gap-x-[16px] md:gap-[0px]">
              {row2.map((cell, idx) => (
                <React.Fragment key={cell.label}>
                  <div className="flex-1 flex flex-col items-center justify-center gap-[6px] text-center px-2">
                    <span className="text-[12px] sm:text-[13px] font-[400] text-[#292A33]">
                      {cell.label}
                    </span>
                    <span className="text-[13px] font-[600] text-[#292A33] faNum inline-flex items-center justify-center gap-1.5">
                      {cell.logo && (
                        <img
                          src={cell.logo}
                          alt={cell.value}
                          className="h-[18px] max-w-[54px] object-contain"
                        />
                      )}
                      <span>{cell.value}</span>
                    </span>
                    {cell.sub && (
                      <span className="text-[11px] font-[500] text-[#F57313]">
                        {cell.sub}
                      </span>
                    )}
                  </div>
                  {idx < row2.length - 1 && (
                    <div
                      className="hidden md:block w-[1px] h-[28px] bg-[#E6E7EF] shrink-0"
                      aria-hidden="true"
                    />
                  )}
                </React.Fragment>
              ))}
            </div>

            {/* Installment & Transaction Code Pills */}
            {(order?.transactionCode || (isInstallment && installmentAmount > 0)) && (
              <div className="pt-2 flex flex-wrap items-center justify-center gap-2.5">
                {isInstallment && installmentAmount > 0 && (
                  <span className="inline-flex items-center gap-2 px-4 py-1.5 rounded-full bg-[#FFF3EB] text-[#F57313] text-[12px] font-[600]">
                    <span>
                      طرح اقساط: {toPersianDigits(installmentCount)} قسط ماهانه ×{" "}
                      {formatPrice(installmentAmount)} تومان
                    </span>
                  </span>
                )}
                {order?.transactionCode && (
                  <span className="inline-flex items-center gap-2 px-4 py-1.5 rounded-full bg-[#F1F1FB] text-[#6F7285] text-[12px]">
                    <span>شماره پیگیری تراکنش:</span>
                    <strong className="text-[#292A33] font-[600]" dir="ltr">
                      {order.transactionCode}
                    </strong>
                  </span>
                )}
              </div>
            )}
          </div>
        )}
      </section>

      {isSuccess && (
        <OrderInvoiceModal
          open={invoiceOpen}
          onClose={() => setInvoiceOpen(false)}
          order={{
            id: resolvedOrderId || 0,
            orderNumber: order?.orderNumber || DEMO_ORDER_SUCCESS.orderNumber,
            total: totalAmount,
            shippingFee: shippingCost,
            shippingMethod,
            paymentGateway: gatewayName,
            paymentCategory,
            paymentCategoryLabel,
            installmentCount,
            installmentAmount,
            transactionCode: order?.transactionCode || "",
            paymentStatus: "پرداخت‌شده",
            recipientName,
            recipientPhone,
            items: order?.items || [],
          }}
          demoMode={!resolvedOrderId}
        />
      )}
    </div>
  );
}
