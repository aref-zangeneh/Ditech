"use client";

import React, { useEffect, useState } from "react";
import axiosInstance from "@/lib/axios";
import { formatPrice } from "@/lib/formatPrice";
import { toPersianDigits } from "./profileDemoData";

const DEFAULT_SELLER = {
  sellerName: "فروشگاه تخصصی دای‌تک (DaiTech)",
  nationalId: "",
  economicCode: "",
  registrationNumber: "",
  province: "تهران",
  city: "تهران",
  postalCode: "",
  address: "تهران، میدان ولیعصر، خیابان فلسطین",
  phone: "021-91314014",
  website: "daitech.ir",
  invoiceTitle: "صورتحساب فروش کالا",
  watermarkText: "دای‌تک",
  signatureTitle: "فروشگاه تخصصی دای‌تک",
  footerNote: "",
  stampImageUrl: "",
};

function numberToPersianWords(amount, unit = "تومان") {
  let n = Math.round(Math.abs(Number(amount || 0)));
  if (!n) return `صفر ${unit}`;

  const ones = ["", "یک", "دو", "سه", "چهار", "پنج", "شش", "هفت", "هشت", "نه"];
  const teens = ["ده", "یازده", "دوازده", "سیزده", "چهارده", "پانزده", "شانزده", "هفده", "هجده", "نوزده"];
  const tens = ["", "", "بیست", "سی", "چهل", "پنجاه", "شصت", "هفتاد", "هشتاد", "نود"];
  const hundreds = ["", "یکصد", "دویست", "سیصد", "چهارصد", "پانصد", "ششصد", "هفتصد", "هشتصد", "نهصد"];
  const scales = ["", "هزار", "میلیون", "میلیارد", "تریلیون"];

  const parts = [];
  let idx = 0;
  while (n > 0 && idx < scales.length) {
    const chunk = n % 1000;
    if (chunk > 0) {
      const sub = [];
      const h = Math.floor(chunk / 100);
      const rem = chunk % 100;
      if (h > 0) sub.push(hundreds[h]);
      if (rem >= 10 && rem <= 19) {
        sub.push(teens[rem - 10]);
      } else {
        const t = Math.floor(rem / 10);
        const o = rem % 10;
        if (t > 0) sub.push(tens[t]);
        if (o > 0) sub.push(ones[o]);
      }
      let txt = sub.join(" و ");
      if (scales[idx]) txt = `${txt} ${scales[idx]}`;
      parts.unshift(txt);
    }
    n = Math.floor(n / 1000);
    idx += 1;
  }
  return `${parts.join(" و ")} ${unit}`;
}

function buildFallbackInvoiceFromOrder(order, sellerOverride) {
  const seller = { ...DEFAULT_SELLER, ...(sellerOverride || {}) };
  const rawItems = order?.items || [];
  let grossSum = 0;
  let discSum = 0;
  let finalSum = 0;

  const items = rawItems.map((it, idx) => {
    const qty = Math.max(1, Number(it.quantity || 1));
    const unit = Number(it.unitPrice || it.price || 0);
    const gross = unit * qty;
    const disc = Math.max(0, Number(it.discountAmount || 0));
    const net = Math.max(0, gross - disc);
    grossSum += gross;
    discSum += disc;
    finalSum += net;
    return {
      rowNumber: idx + 1,
      productId: it.productId || it.id || idx + 1,
      sku: it.sku || `DT-${it.productId || it.id || idx + 1}`,
      name: it.name || it.title || "محصول دای‌تک",
      warranty: it.warranty || "",
      quantity: qty,
      unitPrice: unit,
      grossTotal: gross,
      discountAmount: disc,
      netTotal: net,
      taxAmount: 0,
      finalTotal: net,
    };
  });

  const isLegal = Boolean(order?.legalInvoice || order?.buyerType === "legal");
  const shippingCost = Number(order?.shippingFee ?? order?.shippingCost ?? 0);
  const orderDiscount = Number(order?.discount || 0);
  const giftCardDiscount = Number(order?.giftCardAmount ?? order?.giftCardDiscount ?? 0);
  const paymentAdditionalFee = Number(order?.paymentAdditionalFee || 0);
  const grandTotal = Number(order?.total ?? finalSum);

  return {
    orderId: order?.id || 0,
    orderNumber: String(order?.orderNumber || order?.id || "DT-DEMO"),
    shamsiDateTime: toPersianDigits(order?.paymentDateTime || order?.persianDate || "۱۴۰۵-۰۹-۲۲"),
    currencyUnit: "تومان",
    seller,
    buyer: {
      buyerType: isLegal ? "legal" : "individual",
      isLegal,
      buyerTypeLabel: isLegal ? "شخص حقوقی" : "شخص حقیقی",
      displayName: order?.buyerDisplayName || order?.recipientName || "مشتری دای‌تک",
      representativeName: isLegal ? order?.recipientName || "" : "",
      nationalCode: order?.buyerNationalCode || "",
      companyNationalId: order?.companyNationalId || "",
      economicCode: order?.economicCode || "",
      registrationNumber: order?.registrationNumber || "",
      province: "تهران",
      city: "تهران",
      postalCode: order?.postalCode || "",
      phone: order?.recipientPhone || "",
      address: order?.recipientAddressText || "تهران",
    },
    recipient: order?.recipientAddressText
      ? {
          fullName: order?.recipientName || "",
          phone: order?.recipientPhone || "",
          province: "",
          city: "",
          postalCode: "",
          address: order?.recipientAddressText || "",
          isDifferentFromBuyer:
            Boolean(order?.buyerDisplayName) &&
            order?.recipientName &&
            order.buyerDisplayName !== order.recipientName,
        }
      : null,
    payment: {
      methodTitle: order?.paymentGateway || order?.paymentMethod || "درگاه پرداخت آنلاین",
      category: order?.paymentCategory || "online_gateway",
      categoryLabel: order?.paymentCategoryLabel || "پرداخت آنلاین",
      status: order?.paymentStatus || "پرداخت‌شده",
      transactionCode: order?.transactionCode || order?.trackingCode || "",
      installmentCount: Number(order?.installmentCount || 1),
      installmentAmount: Number(order?.installmentAmount || 0),
    },
    shippingMethod: order?.shippingMethod || "ارسال استاندارد",
    items,
    grossItemsTotal: grossSum,
    itemsDiscountTotal: discSum,
    itemsNetTotal: finalSum,
    taxTotal: 0,
    itemsGrandTotal: finalSum,
    orderDiscount,
    clubDiscount: 0,
    giftCardDiscount,
    shippingCost,
    paymentAdditionalFee,
    grandTotal,
    grandTotalInWords: numberToPersianWords(grandTotal, "تومان"),
  };
}

/**
 * Triggers direct download of the server-generated vector PDF official invoice.
 * Returns { ok, error } so callers can show graceful feedback or fall back to preview modal.
 */
export async function downloadOrderInvoicePdf(orderId, orderNumber) {
  if (!orderId) return { ok: false, error: "شناسه سفارش موجود نیست." };
  try {
    const res = await axiosInstance.get(`/orders/${orderId}/invoice/pdf`, {
      responseType: "blob",
    });
    const blob = new Blob([res.data], { type: "application/pdf" });
    if (!blob || blob.size === 0) {
      return { ok: false, error: "فایل فاکتور خالی است." };
    }
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement("a");
    const safeNo = String(orderNumber || orderId).replace(/[^A-Za-z0-9\-_]/g, "") || String(orderId);
    link.href = url;
    link.setAttribute("download", `DaiTech-Invoice-${safeNo}.pdf`);
    document.body.appendChild(link);
    link.click();
    link.remove();
    setTimeout(() => window.URL.revokeObjectURL(url), 1500);
    return { ok: true };
  } catch (err) {
    let serverMsg = "";
    try {
      if (err?.response?.data instanceof Blob) {
        const txt = await err.response.data.text();
        const parsed = JSON.parse(txt);
        serverMsg = parsed?.message || "";
      } else {
        serverMsg = err?.response?.data?.message || "";
      }
    } catch {
      serverMsg = "";
    }
    return {
      ok: false,
      error: serverMsg || "دریافت فایل PDF فاکتور با خطا مواجه شد.",
    };
  }
}

function OrDash(v) {
  return v && String(v).trim() ? String(v).trim() : "—";
}

/**
 * Pixel-faithful DaiTech Official Sales Invoice Preview & Download Modal
 * matching the official attached invoice layout (Seller Info, Buyer Individual/Legal,
 * 10-column Product Table, Payment/Installment Info, Rounded Summary Pills, Signatures).
 */
export default function OrderInvoiceModal({
  open,
  onClose,
  order,
  demoMode = false,
}) {
  const [invoice, setInvoice] = useState(null);
  const [loading, setLoading] = useState(false);
  const [downloading, setDownloading] = useState(false);
  const [errorMsg, setErrorMsg] = useState("");

  useEffect(() => {
    if (!open || !order) return;
    let cancelled = false;

    async function load() {
      setLoading(true);
      setErrorMsg("");
      try {
        if (!demoMode && order.id && typeof order.id === "number") {
          const res = await axiosInstance.get(`/orders/${order.id}/invoice`);
          if (!cancelled && res.data?.invoice) {
            setInvoice(res.data.invoice);
            setLoading(false);
            return;
          }
        }
      } catch {
        // Fallback below fetches live dynamic Seller Info from /api/invoice/seller
      }

      try {
        const sellerRes = await axiosInstance.get("/invoice/seller");
        const liveSeller = sellerRes.data?.seller || DEFAULT_SELLER;
        if (!cancelled) {
          setInvoice(buildFallbackInvoiceFromOrder(order, liveSeller));
        }
      } catch {
        if (!cancelled) {
          setInvoice(buildFallbackInvoiceFromOrder(order, DEFAULT_SELLER));
        }
      } finally {
        if (!cancelled) setLoading(false);
      }
    }

    load();
    return () => {
      cancelled = true;
    };
  }, [open, order, demoMode]);

  if (!open || !order) return null;

  const handleDownloadPdf = async () => {
    if (demoMode || !order?.id || typeof order.id !== "number") {
      if (typeof window !== "undefined") window.print();
      return;
    }
    setDownloading(true);
    setErrorMsg("");
    const result = await downloadOrderInvoicePdf(order.id, order.orderNumber);
    setDownloading(false);
    if (!result.ok) {
      setErrorMsg(result.error || "خطا در دانلود فایل PDF فاکتور");
    }
  };

  const seller = invoice?.seller || DEFAULT_SELLER;
  const buyer = invoice?.buyer || {};
  const recipient = invoice?.recipient || null;
  const payment = invoice?.payment || {};
  const items = invoice?.items || [];
  const unit = invoice?.currencyUnit || "تومان";

  return (
    <div
      className="fixed inset-0 z-[100] bg-black/55 backdrop-blur-[2px] flex items-start justify-center overflow-y-auto p-3 sm:p-6 yekanImp print:static print:inset-auto print:bg-white print:p-0"
      dir="rtl"
      role="dialog"
      aria-modal="true"
      aria-label="صورتحساب فروش کالا"
      onClick={(e) => {
        if (e.target === e.currentTarget) onClose?.();
      }}
    >
      <div className="w-full max-w-[1020px] bg-white rounded-[16px] shadow-2xl border border-[#E6E7EF] overflow-hidden my-2 sm:my-4 print:shadow-none print:border-0 print:rounded-none print:my-0">
        {/* Top Modal Action Bar (hidden on print) */}
        <div className="flex flex-wrap items-center justify-between gap-3 px-4 sm:px-6 py-3.5 bg-[#F9F9FD] border-b border-[#E6E7EF] print:hidden">
          <div className="flex items-center gap-2.5">
            <span className="w-2.5 h-2.5 rounded-full bg-[#F57313]" />
            <h2 className="text-[14px] sm:text-[15px] font-[700] text-[#292A33]">
              صورتحساب رسمی سفارش <span dir="ltr" className="inline-block">{invoice?.orderNumber || order.orderNumber}</span>
            </h2>
          </div>

          <div className="flex flex-wrap items-center gap-2">
            <button
              type="button"
              onClick={handleDownloadPdf}
              disabled={downloading || loading}
              className="h-[38px] px-4 rounded-[9px] bg-[#F57313] hover:bg-[#e0650b] disabled:opacity-60 text-white text-[12.5px] font-[600] inline-flex items-center gap-2 transition-colors cursor-pointer"
            >
              <svg width="16" height="16" viewBox="0 0 24 24" fill="none" aria-hidden="true">
                <path d="M12 4V15M12 15L8 11M12 15L16 11" stroke="currentColor" strokeWidth="1.9" strokeLinecap="round" strokeLinejoin="round" />
                <path d="M5 17.5V18.5C5 19.33 5.67 20 6.5 20H17.5C18.33 20 19 19.33 19 18.5V17.5" stroke="currentColor" strokeWidth="1.9" strokeLinecap="round" />
              </svg>
              <span>{downloading ? "در حال آماده‌سازی PDF..." : "دانلود فایل PDF فاکتور"}</span>
            </button>

            <button
              type="button"
              onClick={() => typeof window !== "undefined" && window.print()}
              className="h-[38px] px-3.5 rounded-[9px] bg-[#292A33] hover:bg-[#1a1b22] text-white text-[12.5px] font-[600] inline-flex items-center gap-1.5 transition-colors cursor-pointer"
            >
              <span>چاپ فاکتور</span>
            </button>

            <button
              type="button"
              onClick={onClose}
              aria-label="بستن پیش‌نمایش فاکتور"
              className="w-[38px] h-[38px] rounded-[9px] border border-[#E6E7EF] bg-white hover:bg-[#F1F1FB] text-[#6F7285] hover:text-[#292A33] flex items-center justify-center transition-colors cursor-pointer"
            >
              <svg width="16" height="16" viewBox="0 0 16 16" fill="none" aria-hidden="true">
                <path d="M4 4L12 12M12 4L4 12" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" />
              </svg>
            </button>
          </div>
        </div>

        {errorMsg && (
          <div className="mx-5 mt-3 px-4 py-2.5 rounded-[10px] bg-red-50 border border-red-200 text-red-700 text-[12.5px] print:hidden">
            {errorMsg}
          </div>
        )}

        {/* Official Invoice Paper Sheet */}
        {loading || !invoice ? (
          <div className="py-20 text-center text-[#6F7285] text-[13.5px]">
            در حال بارگذاری اطلاعات صورتحساب...
          </div>
        ) : (
          <div className="relative bg-white px-4 sm:px-7 py-6 sm:py-8 overflow-hidden">
            {/* Diagonal DaiTech Watermark */}
            {seller.watermarkText && (
              <div
                aria-hidden="true"
                className="pointer-events-none select-none absolute top-[48%] left-1/2 -translate-x-1/2 -translate-y-1/2 -rotate-[32deg] text-[96px] sm:text-[138px] font-[700] text-[#949BA6]/[0.12] tracking-widest whitespace-nowrap z-0"
              >
                {seller.watermarkText}
              </div>
            )}

            <div className="relative z-10 flex flex-col gap-4">
              {/* Top Header Bar */}
              <div className="grid grid-cols-1 sm:grid-cols-3 items-center gap-2 px-1">
                <div className="text-right text-[12.5px] text-[#535863]">
                  شماره سفارش سایت:{" "}
                  <strong dir="ltr" className="inline-block text-[#1F2937] font-[700]">
                    {invoice.orderNumber}
                  </strong>
                </div>
                <h1 className="text-center text-[17px] sm:text-[18px] font-[700] text-[#111827]">
                  {seller.invoiceTitle || "صورتحساب فروش کالا"}
                </h1>
                <div className="text-right sm:text-left text-[12.5px] text-[#535863]">
                  تاریخ:{" "}
                  <strong className="text-[#1F2937] font-[500]">
                    {toPersianDigits(invoice.shamsiDateTime)}
                  </strong>
                </div>
              </div>

              {/* Box 1: Seller Info */}
              <div className="border border-[#C4C7CE] rounded-[10px] overflow-hidden bg-white">
                <div className="bg-[#BFC2C7] text-[#23272F] text-center text-[14px] font-[700] py-2 px-3">
                  مشخصات فروشنده
                </div>
                <div className="p-3.5 sm:px-5 sm:py-4 flex flex-col gap-2.5 text-[12.5px] text-[#252930]">
                  <div className="flex flex-wrap justify-between gap-x-6 gap-y-1.5">
                    <div>
                      <span className="text-[#535863]">نام شخص حقیقی/حقوقی: </span>
                      <strong className="font-[700] text-[#111827]">{seller.sellerName}</strong>
                    </div>
                    <div>
                      <span className="text-[#535863]">شناسه ملی: </span>
                      <span className="font-[500]">{toPersianDigits(OrDash(seller.nationalId))}</span>
                    </div>
                    <div>
                      <span className="text-[#535863]">شماره اقتصادی: </span>
                      <span className="font-[500]">{toPersianDigits(OrDash(seller.economicCode))}</span>
                    </div>
                  </div>

                  <div className="flex flex-wrap justify-between gap-x-6 gap-y-1.5">
                    <div>
                      <span className="text-[#535863]">استان: </span>
                      <span className="font-[500]">{OrDash(seller.province)}</span>
                    </div>
                    <div>
                      <span className="text-[#535863]">شهر: </span>
                      <span className="font-[500]">{OrDash(seller.city)}</span>
                    </div>
                    <div>
                      <span className="text-[#535863]">کد پستی: </span>
                      <span className="font-[500]">{toPersianDigits(OrDash(seller.postalCode))}</span>
                    </div>
                    {seller.registrationNumber && (
                      <div>
                        <span className="text-[#535863]">شماره ثبت: </span>
                        <span className="font-[500]">{toPersianDigits(seller.registrationNumber)}</span>
                      </div>
                    )}
                  </div>

                  <div className="flex flex-wrap justify-between gap-x-6 gap-y-1.5">
                    <div>
                      <span className="text-[#535863]">نشانی: </span>
                      <span>{toPersianDigits(OrDash(seller.address))}</span>
                    </div>
                    <div>
                      <span className="text-[#535863]">تلفن: </span>
                      <span dir="ltr" className="inline-block font-[500]">
                        {toPersianDigits(OrDash(seller.phone))}
                      </span>
                    </div>
                  </div>
                </div>
              </div>

              {/* Box 2: Buyer Info */}
              <div className="border border-[#C4C7CE] rounded-[10px] overflow-hidden bg-white/85">
                <div className="bg-[#BFC2C7] text-[#23272F] text-center text-[14px] font-[700] py-2 px-3">
                  {buyer.isLegal ? "مشخصات خریدار (شخص حقوقی)" : "مشخصات خریدار (شخص حقیقی)"}
                </div>
                <div className="p-3.5 sm:px-5 sm:py-4 flex flex-col gap-2.5 text-[12.5px] text-[#252930]">
                  {buyer.isLegal ? (
                    <>
                      <div className="flex flex-wrap justify-between gap-x-6 gap-y-1.5">
                        <div>
                          <span className="text-[#535863]">نام شخص حقوقی: </span>
                          <strong className="font-[700] text-[#111827]">{OrDash(buyer.displayName)}</strong>
                        </div>
                        <div>
                          <span className="text-[#535863]">شناسه ملی: </span>
                          <span className="font-[500]">{toPersianDigits(OrDash(buyer.companyNationalId))}</span>
                        </div>
                        <div>
                          <span className="text-[#535863]">شماره اقتصادی: </span>
                          <span className="font-[500]">{toPersianDigits(OrDash(buyer.economicCode))}</span>
                        </div>
                      </div>
                      <div className="flex flex-wrap justify-between gap-x-6 gap-y-1.5">
                        <div>
                          <span className="text-[#535863]">شماره ثبت: </span>
                          <span className="font-[500]">{toPersianDigits(OrDash(buyer.registrationNumber))}</span>
                        </div>
                        <div>
                          <span className="text-[#535863]">استان: </span>
                          <span className="font-[500]">{OrDash(buyer.province)}</span>
                        </div>
                        <div>
                          <span className="text-[#535863]">شهر: </span>
                          <span className="font-[500]">{OrDash(buyer.city)}</span>
                        </div>
                        <div>
                          <span className="text-[#535863]">کد پستی: </span>
                          <span className="font-[500]">{toPersianDigits(OrDash(buyer.postalCode))}</span>
                        </div>
                      </div>
                      <div className="flex flex-wrap justify-between gap-x-6 gap-y-1.5">
                        <div>
                          <span className="text-[#535863]">نشانی: </span>
                          <span>{toPersianDigits(OrDash(buyer.address))}</span>
                        </div>
                        <div>
                          <span className="text-[#535863]">تلفن: </span>
                          <span className="font-[500]">{toPersianDigits(OrDash(buyer.phone))}</span>
                        </div>
                      </div>
                      {buyer.representativeName && (
                        <div>
                          <span className="text-[#535863]">نماینده خریدار: </span>
                          <span className="font-[500]">{buyer.representativeName}</span>
                        </div>
                      )}
                    </>
                  ) : (
                    <>
                      <div className="flex flex-wrap justify-between gap-x-6 gap-y-1.5">
                        <div>
                          <span className="text-[#535863]">نام شخص حقیقی/حقوقی: </span>
                          <strong className="font-[700] text-[#111827]">{OrDash(buyer.displayName)}</strong>
                        </div>
                        <div>
                          <span className="text-[#535863]">کد ملی: </span>
                          <span className="font-[500]">{toPersianDigits(OrDash(buyer.nationalCode))}</span>
                        </div>
                        <div>
                          <span className="text-[#535863]">تلفن: </span>
                          <span className="font-[500]">{toPersianDigits(OrDash(buyer.phone))}</span>
                        </div>
                      </div>
                      <div className="flex flex-wrap justify-between gap-x-6 gap-y-1.5">
                        <div>
                          <span className="text-[#535863]">استان: </span>
                          <span className="font-[500]">{OrDash(buyer.province)}</span>
                        </div>
                        <div>
                          <span className="text-[#535863]">شهر: </span>
                          <span className="font-[500]">{OrDash(buyer.city)}</span>
                        </div>
                        <div>
                          <span className="text-[#535863]">کد پستی: </span>
                          <span className="font-[500]">{toPersianDigits(OrDash(buyer.postalCode))}</span>
                        </div>
                      </div>
                      <div>
                        <span className="text-[#535863]">نشانی: </span>
                        <span>{toPersianDigits(OrDash(buyer.address))}</span>
                      </div>
                    </>
                  )}

                  {recipient?.isDifferentFromBuyer && recipient.fullName && (
                    <div className="pt-2 mt-1 border-t border-dashed border-[#D5D8DE] text-[12px] text-[#4B5563]">
                      <strong className="text-[#1F2937]">تحویل‌گیرنده (ارسال به): </strong>
                      {recipient.fullName}
                      {recipient.phone ? ` | تلفن: ${toPersianDigits(recipient.phone)}` : ""}
                      {recipient.address
                        ? ` | نشانی: ${toPersianDigits(
                            [recipient.province, recipient.city, recipient.address]
                              .filter(Boolean)
                              .join("، ")
                          )}`
                        : ""}
                      {recipient.postalCode ? ` | کد پستی: ${toPersianDigits(recipient.postalCode)}` : ""}
                    </div>
                  )}
                </div>
              </div>

              {/* Box 3: Goods Table + Summary */}
              <div className="border border-[#C4C7CE] rounded-[10px] overflow-hidden bg-white/85 shadow-sm print:shadow-none">
                <div className="bg-[#BFC2C7] text-[#23272F] text-center text-[14px] font-[700] py-2 px-3">
                  مشخصات کالا
                </div>

                <div className="overflow-x-auto px-2 sm:px-3 pt-2">
                  <table className="w-full border-collapse text-[10.5px] sm:text-[11px] table-auto">
                    <thead>
                      <tr className="border-b border-[#C9CCD2] text-[#4B5563]">
                        <th className="py-2 px-1 text-center font-[600] whitespace-nowrap">ردیف</th>
                        <th className="py-2 px-1 text-center font-[600] whitespace-nowrap">کد کالا</th>
                        <th className="py-2 px-1.5 text-center font-[600]">نام محصول</th>
                        <th className="py-2 px-1 text-center font-[600] whitespace-nowrap">تعداد</th>
                        <th className="py-2 px-1 text-center font-[600] whitespace-nowrap">فی</th>
                        <th className="py-2 px-1 text-center font-[600] whitespace-nowrap">
                          مبلغ کل
                          <br />({unit})
                        </th>
                        <th className="py-2 px-1 text-center font-[600] whitespace-nowrap">
                          مبلغ
                          <br />
                          تخفیف
                        </th>
                        <th className="py-2 px-1 text-center font-[600] whitespace-nowrap">
                          پس از
                          <br />
                          تخفیف
                        </th>
                        <th className="py-2 px-1 text-center font-[600] whitespace-nowrap">
                          مالیات و
                          <br />
                          عوارض
                        </th>
                        <th className="py-2 px-1 text-center font-[600] whitespace-nowrap">
                          جمع کل
                          <br />
                          ({unit})
                        </th>
                      </tr>
                    </thead>
                    <tbody>
                      {items.map((item) => (
                        <tr key={item.rowNumber} className="border-b border-[#E3E5EA] text-[#1F2937]">
                          <td className="py-2 px-1 text-center">{toPersianDigits(item.rowNumber)}</td>
                          <td className="py-2 px-1 text-center">
                            <span dir="ltr" className="inline-block text-[10px]">
                              {OrDash(item.sku)}
                            </span>
                          </td>
                          <td className="py-2 px-1.5 text-right font-[500] leading-relaxed min-w-[140px]">
                            {item.name}
                            {item.warranty && (
                              <span className="text-[#6B7280] font-[400]"> — {item.warranty}</span>
                            )}
                          </td>
                          <td className="py-2 px-1 text-center">{toPersianDigits(item.quantity)}</td>
                          <td className="py-2 px-1 text-center whitespace-nowrap">{formatPrice(item.unitPrice)}</td>
                          <td className="py-2 px-1 text-center whitespace-nowrap">{formatPrice(item.grossTotal)}</td>
                          <td className="py-2 px-1 text-center whitespace-nowrap">
                            {item.discountAmount > 0 ? formatPrice(item.discountAmount) : "۰"}
                          </td>
                          <td className="py-2 px-1 text-center whitespace-nowrap">{formatPrice(item.netTotal)}</td>
                          <td className="py-2 px-1 text-center whitespace-nowrap">
                            {item.taxAmount > 0 ? formatPrice(item.taxAmount) : "۰"}
                          </td>
                          <td className="py-2 px-1 text-center font-[700] whitespace-nowrap">
                            {formatPrice(item.finalTotal)}
                          </td>
                        </tr>
                      ))}
                      <tr className="font-[700] text-[#111827]">
                        <td colSpan={4} className="py-2" />
                        <td className="py-2 px-1 text-center whitespace-nowrap">جمع کل</td>
                        <td className="py-2 px-1 text-center whitespace-nowrap">
                          {invoice.grossItemsTotal > 0 ? formatPrice(invoice.grossItemsTotal) : "-"}
                        </td>
                        <td className="py-2 px-1 text-center whitespace-nowrap">
                          {invoice.itemsDiscountTotal > 0 ? formatPrice(invoice.itemsDiscountTotal) : "-"}
                        </td>
                        <td className="py-2 px-1 text-center whitespace-nowrap">
                          {invoice.itemsNetTotal > 0 ? formatPrice(invoice.itemsNetTotal) : "-"}
                        </td>
                        <td className="py-2 px-1 text-center whitespace-nowrap">
                          {invoice.taxTotal > 0 ? formatPrice(invoice.taxTotal) : "-"}
                        </td>
                        <td className="py-2 px-1 text-center whitespace-nowrap">{formatPrice(invoice.itemsGrandTotal)}</td>
                      </tr>
                    </tbody>
                  </table>
                </div>

                {/* Bottom Payment Info + Rounded Summary Pills */}
                <div className="flex flex-col md:flex-row items-stretch md:items-start justify-between gap-5 px-4 sm:px-5 pt-4 pb-5">
                  <div className="flex-1 flex flex-col gap-1.5 text-[12.5px] text-[#374151]">
                    <div>
                      <span className="text-[#6B7280]">نحوه پرداخت: </span>
                      <strong className="text-[#1F2937] font-[700]">
                        {payment.categoryLabel}
                        {payment.methodTitle ? ` — ${payment.methodTitle}` : ""}
                      </strong>
                    </div>
                    {payment.category === "installment" && payment.installmentCount > 1 && (
                      <div>
                        <span className="text-[#6B7280]">طرح اقساطی: </span>
                        <strong className="text-[#1F2937] font-[700]">
                          {toPersianDigits(payment.installmentCount)} قسط ماهانه به مبلغ{" "}
                          {formatPrice(payment.installmentAmount)} {unit}
                        </strong>
                      </div>
                    )}
                    <div>
                      <span className="text-[#6B7280]">وضعیت پرداخت: </span>
                      <strong className="text-[#1F2937] font-[700]">{OrDash(payment.status)}</strong>
                      {payment.transactionCode && (
                        <span className="text-[#6B7280] mr-2">
                          | کد پیگیری:{" "}
                          <strong dir="ltr" className="inline-block text-[#1F2937]">
                            {payment.transactionCode}
                          </strong>
                        </span>
                      )}
                    </div>
                    <div>
                      <span className="text-[#6B7280]">روش ارسال: </span>
                      <strong className="text-[#1F2937] font-[600]">{OrDash(invoice.shippingMethod)}</strong>
                    </div>
                    {(() => {
                      const parts = [];
                      if (Number(invoice.itemsDiscountTotal || 0) > 0) {
                        parts.push(`${formatPrice(invoice.itemsDiscountTotal)} ${unit} تخفیف کالا`);
                      }
                      if (Number(invoice.orderDiscount || 0) > 0) {
                        parts.push(`${formatPrice(invoice.orderDiscount)} ${unit} کد تخفیف`);
                      }
                      if (Number(invoice.clubDiscount || 0) > 0) {
                        parts.push(`${formatPrice(invoice.clubDiscount)} ${unit} تخفیف باشگاه مشتریان`);
                      }
                      if (parts.length === 0) return null;
                      return (
                        <div>
                          <span className="text-[#6B7280]">جزئیات تخفیف: </span>
                          <span className="text-[#374151] font-[500]">{parts.join(" + ")}</span>
                        </div>
                      );
                    })()}
                    <div className="pt-2 mt-1 border-t border-dashed border-[#E2E5EA]">
                      <span className="text-[#6B7280]">مبلغ قابل پرداخت به حروف: </span>
                      <strong className="text-[#111827] font-[700]">
                        {invoice.grandTotalInWords}
                      </strong>
                    </div>
                  </div>

                  {/* Rounded Summary Pills (100% mathematically reconciled: Gross - CombinedDiscount - GiftCard + Tax + Shipping + Fee = GrandTotal) */}
                  <div className="flex flex-col gap-2 min-w-[270px] sm:min-w-[295px]">
                    <div className="flex items-center justify-end gap-3">
                      <span className="text-[12.5px] text-[#4B5563]">جمع کل کالاها ({unit}) :</span>
                      <div className="min-w-[144px] text-center py-1.5 px-3 border border-[#C4C7CE] rounded-[10px] bg-white text-[13px] font-[600] text-[#1F2937]">
                        {formatPrice(invoice.grossItemsTotal)}
                      </div>
                    </div>
                    {Number(invoice.itemsDiscountTotal || 0) +
                      Number(invoice.orderDiscount || 0) +
                      Number(invoice.clubDiscount || 0) >
                      0 && (
                      <div className="flex items-center justify-end gap-3">
                        <span className="text-[12.5px] text-[#4B5563]">مجموع کل تخفیف ({unit}) :</span>
                        <div className="min-w-[144px] text-center py-1.5 px-3 border border-[#C4C7CE] rounded-[10px] bg-white text-[13px] font-[600] text-[#1F2937]">
                          {formatPrice(
                            Number(invoice.itemsDiscountTotal || 0) +
                              Number(invoice.orderDiscount || 0) +
                              Number(invoice.clubDiscount || 0)
                          )}
                        </div>
                      </div>
                    )}
                    {Number(invoice.giftCardDiscount || 0) > 0 && (
                      <div className="flex items-center justify-end gap-3">
                        <span className="text-[12.5px] text-[#4B5563]">کارت هدیه ({unit}) :</span>
                        <div className="min-w-[144px] text-center py-1.5 px-3 border border-[#C4C7CE] rounded-[10px] bg-white text-[13px] font-[600] text-[#1F2937]">
                          {formatPrice(invoice.giftCardDiscount)}
                        </div>
                      </div>
                    )}
                    {Number(invoice.taxTotal || 0) > 0 && (
                      <div className="flex items-center justify-end gap-3">
                        <span className="text-[12.5px] text-[#4B5563]">مالیات و عوارض ({unit}) :</span>
                        <div className="min-w-[144px] text-center py-1.5 px-3 border border-[#C4C7CE] rounded-[10px] bg-white text-[13px] font-[600] text-[#1F2937]">
                          {formatPrice(invoice.taxTotal)}
                        </div>
                      </div>
                    )}
                    <div className="flex items-center justify-end gap-3">
                      <span className="text-[12.5px] text-[#4B5563]">هزینه ارسال ({unit}) :</span>
                      <div className="min-w-[144px] text-center py-1.5 px-3 border border-[#C4C7CE] rounded-[10px] bg-white text-[13px] font-[600] text-[#1F2937]">
                        {formatPrice(invoice.shippingCost)}
                      </div>
                    </div>
                    <div className="flex items-center justify-end gap-3">
                      <span className="text-[12.5px] text-[#4B5563]">سربار قیمت ({unit}) :</span>
                      <div className="min-w-[144px] text-center py-1.5 px-3 border border-[#C4C7CE] rounded-[10px] bg-white text-[13px] font-[600] text-[#1F2937]">
                        {formatPrice(invoice.paymentAdditionalFee)}
                      </div>
                    </div>
                    <div className="flex items-center justify-end gap-3">
                      <span className="text-[13.5px] font-[700] text-[#111827]">مبلغ به عدد ({unit}) :</span>
                      <div className="min-w-[144px] text-center py-1.5 px-3 border-[1.4px] border-[#9CA3AF] rounded-[10px] bg-[#F9FAFB] text-[14.5px] font-[700] text-[#111827]">
                        {formatPrice(invoice.grandTotal)}
                      </div>
                    </div>
                  </div>
                </div>
              </div>

              {/* Signatures Footer */}
              <div className="grid grid-cols-2 gap-6 pt-5 pb-2 text-center">
                <div>
                  <div className="text-[13.5px] font-[600] text-[#374151]">مهر و امضا خریدار</div>
                </div>
                <div className="flex flex-col items-center gap-1.5">
                  <div className="text-[13.5px] font-[600] text-[#374151]">مهر و امضا فروشنده</div>
                  <div className="text-[12.5px] font-[700] text-[#4B5563]">
                    {seller.signatureTitle || seller.sellerName}
                  </div>
                  {seller.stampImageUrl && (
                    <img
                      src={seller.stampImageUrl}
                      alt="مهر و امضای فروشنده"
                      className="max-w-[115px] max-h-[75px] object-contain mt-1"
                    />
                  )}
                </div>
              </div>

              {seller.footerNote && (
                <div className="pt-2.5 border-t border-[#ECEEF2] text-center text-[11.5px] text-[#6B7280]">
                  {seller.footerNote}
                </div>
              )}
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
