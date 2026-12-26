"use client";

import React, { Suspense, useEffect, useState } from "react";
import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useQueryClient } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";
import { formatPrice, toRials, toPersianDigits } from "@/lib/formatPrice";
import OrderResponseView from "../../../../components/checkout/OrderResponseView";

function SandboxGatewayContent() {
  const searchParams = useSearchParams();
  const qc = useQueryClient();

  const paymentType = searchParams.get("type") || "order";
  const isWalletCharge = paymentType === "wallet";
  const sessionId = searchParams.get("sessionId");
  const orderId = searchParams.get("orderId");
  const token = searchParams.get("token");

  const [session, setSession] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [submitting, setSubmitting] = useState(false);
  const [result, setResult] = useState(null);

  // Pre-filled test fields for instant 1-click testing (Online IPG & BNPL)
  const [cardNumber, setCardNumber] = useState("6037-9918-0000-1234");
  const [cvv2, setCvv2] = useState("412");
  const [expMonth, setExpMonth] = useState("09");
  const [expYear, setExpYear] = useState("08");
  const [otp, setOtp] = useState("123456");

  useEffect(() => {
    if (isWalletCharge) {
      if (!sessionId || !token) {
        setError("اطلاعات نشست شارژ کیف پول ناقص است.");
        setLoading(false);
        return;
      }

      let cancelled = false;
      (async () => {
        try {
          const res = await axiosInstance.get(`/wallet/charge/session/${encodeURIComponent(sessionId)}`, {
            params: { token },
          });
          if (!cancelled) {
            setSession({
              ...res.data,
              gatewayTitle: "درگاه پرداخت آزمایشی شارژ کیف پول دای‌تک",
              paymentCategory: "online_gateway",
              paymentCategoryLabel: "شارژ کیف پول",
              merchantId: "DAITECH-WALLET-SBX",
              orderNumber: res.data.sessionId,
            });
            if (res.data?.isPaid) {
              setResult({
                success: true,
                isWalletCharge: true,
                chargedAmount: res.data.amount,
                transactionCode: res.data.transactionCode,
              });
            }
          }
        } catch (err) {
          if (!cancelled) {
            setError(
              err?.response?.data?.message ||
                "نشست شارژ کیف پول یافت نشد یا منقضی شده است."
            );
          }
        } finally {
          if (!cancelled) setLoading(false);
        }
      })();
      return () => {
        cancelled = true;
      };
    }

    if (!orderId || !token) {
      setError("اطلاعات نشست درگاه پرداخت ناقص است.");
      setLoading(false);
      return;
    }

    let cancelled = false;
    (async () => {
      try {
        const res = await axiosInstance.get(`/checkout/sandbox/${orderId}`, {
          params: { token },
        });
        if (!cancelled) {
          setSession(res.data);
          if (res.data?.isPaid) {
            setResult({
              success: true,
              orderId: res.data.orderId,
              orderNumber: res.data.orderNumber,
              transactionCode: res.data.transactionCode,
              amount: res.data.amount,
              shippingCost: res.data.shippingCost,
              paymentStatus: res.data.paymentStatus,
              paymentMethod: res.data.gatewayTitle,
              paymentCategory: res.data.paymentCategory,
              paymentCategoryLabel: res.data.paymentCategoryLabel,
              paymentLogoUrl: res.data.logoUrl,
              installmentCount: res.data.installmentCount,
              installmentAmount: res.data.installmentAmount,
            });
          }
        }
      } catch (err) {
        if (!cancelled) {
          setError(
            err?.response?.data?.message ||
              "نشست درگاه پرداخت یافت نشد یا منقضی شده است."
          );
        }
      } finally {
        if (!cancelled) setLoading(false);
      }
    })();

    return () => {
      cancelled = true;
    };
  }, [isWalletCharge, sessionId, orderId, token]);

  const invalidateCommerceQueries = () => {
    qc.invalidateQueries({ queryKey: ["cart"] });
    qc.invalidateQueries({ queryKey: ["orders"] });
    qc.invalidateQueries({ queryKey: ["wallet"] });
    qc.invalidateQueries({ queryKey: ["checkout-extras"] });
    qc.invalidateQueries({ queryKey: ["customer-club"] });
    qc.invalidateQueries({ queryKey: ["auth"] });
    qc.invalidateQueries({ queryKey: ["products"] });
  };

  const handleAction = async (status) => {
    if (submitting || !token) return;
    if (isWalletCharge) {
      if (!sessionId) return;
      setSubmitting(true);
      setError("");
      try {
        const res = await axiosInstance.post("/wallet/charge/verify", {
          sessionId,
          token,
          status,
        });
        invalidateCommerceQueries();
        setResult({
          ...res.data,
          isWalletCharge: true,
        });
      } catch (err) {
        setError(
          err?.response?.data?.message || "خطا در تایید شارژ کیف پول."
        );
      } finally {
        setSubmitting(false);
      }
      return;
    }

    if (!orderId) return;
    setSubmitting(true);
    setError("");
    try {
      const res = await axiosInstance.post("/checkout/sandbox/verify", {
        orderId: Number(orderId),
        token,
        status,
        cardNumber: session?.paymentCategory === "installment" ? "" : cardNumber,
      });
      setResult(res.data);
      invalidateCommerceQueries();
    } catch (err) {
      setError(
        err?.response?.data?.message || "خطا در ارتباط با سرور تایید پرداخت."
      );
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div className="min-h-[70vh] flex items-center justify-center yekanImp">
        <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-8 text-center shadow-xs max-w-md w-full">
          <div className="w-12 h-12 mx-auto rounded-full border-4 border-[#F57313]/30 border-t-[#F57313] animate-spin mb-4" />
          <p className="text-[14px] font-[600] text-[#292A33]">
            در حال اتصال به درگاه پرداخت آزمایشی (سندباکس)...
          </p>
        </div>
      </div>
    );
  }

  if (error && !session) {
    return (
      <div className="min-h-[70vh] flex items-center justify-center px-4 yekanImp">
        <div className="bg-white border border-red-200 rounded-[20px] p-8 text-center shadow-xs max-w-md w-full space-y-4">
          <div className="w-14 h-14 mx-auto rounded-full bg-red-100 text-red-600 flex items-center justify-center text-2xl font-bold">
            !
          </div>
          <h1 className="text-[17px] font-[700] text-[#292A33]">خطا در درگاه پرداخت</h1>
          <p className="text-[13px] text-[#6F7285]">{error}</p>
          <div className="flex flex-wrap items-center justify-center gap-3">
            <Link
              href="/cart"
              className="inline-block px-6 py-2.5 rounded-[12px] bg-[#F57313] text-white text-[13px] font-[600]"
            >
              بازگشت به سبد خرید
            </Link>
            <Link
              href="/profile?tab=orders"
              className="inline-block px-6 py-2.5 rounded-[12px] border border-[#E6E7EF] bg-white text-[#292A33] text-[13px] font-[600]"
            >
              مشاهده سفارش‌های من
            </Link>
          </div>
        </div>
      </div>
    );
  }

  // Wallet Charge Result screen
  if (result && result.isWalletCharge) {
    const chargedAmt = Number(result.chargedAmount ?? session?.amount ?? 0);
    return (
      <div className="min-h-[65vh] flex items-center justify-center px-4 py-10 yekanImp" dir="rtl">
        <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-8 sm:p-10 text-center max-w-md w-full space-y-5">
          <div
            className={`w-16 h-16 mx-auto rounded-full flex items-center justify-center text-3xl font-bold ${
              result.success
                ? "bg-[#ECFDF3] text-[#14C753]"
                : "bg-red-50 text-[#F61919]"
            }`}
          >
            {result.success ? "✓" : "✕"}
          </div>
          <h1 className="text-[18px] font-[700] text-[#292A33]">
            {result.success ? "کیف پول شما با موفقیت شارژ شد" : "تراکنش شارژ کیف پول ناموفق بود"}
          </h1>
          <p className="text-[13px] text-[#6F7285] leading-relaxed">
            {result.message ||
              (result.success
                ? `مبلغ ${formatPrice(chargedAmt)} تومان به موجودی کیف پول شما اضافه شد.`
                : "تراکنش توسط کاربر لغو شد و مبلغی به کیف پول اضافه نشد.")}
          </p>
          {result.transactionCode && (
            <div className="bg-[#F9F9FD] rounded-[12px] py-2.5 px-4 text-[12px] text-[#6F7285]">
              کد پیگیری تراکنش:{" "}
              <strong className="text-[#292A33] font-mono" dir="ltr">
                {result.transactionCode}
              </strong>
            </div>
          )}
          <div className="flex flex-wrap items-center justify-center gap-3 pt-2">
            <Link
              href={
                result.success
                  ? `/profile?tab=wallet&view=success&amount=${encodeURIComponent(chargedAmt)}`
                  : "/profile?tab=wallet"
              }
              className="px-6 py-2.5 rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] text-white text-[13px] font-[600]"
            >
              بازگشت به کیف پول
            </Link>
          </div>
        </div>
      </div>
    );
  }

  // Figma Order Response screen (Success 669:3630 or Failed 672:2709)
  if (result) {
    const nowFormatted = new Intl.DateTimeFormat("fa-IR", {
      year: "numeric",
      month: "2-digit",
      day: "2-digit",
      hour: "2-digit",
      minute: "2-digit",
    }).format(new Date());

    const dateOnlyFormatted = new Intl.DateTimeFormat("fa-IR", {
      year: "numeric",
      month: "long",
      day: "numeric",
    }).format(new Date());

    return (
      <OrderResponseView
        status={result.success ? "success" : "failed"}
        order={{
          id: result.orderId || session?.orderId,
          orderNumber: result.orderNumber || session?.orderNumber,
          gatewayName:
            result.paymentMethod ||
            session?.gatewayTitle ||
            "درگاه بانکی سندباکس",
          paymentCategory: result.paymentCategory || session?.paymentCategory || "online_gateway",
          paymentCategoryLabel:
            result.paymentCategoryLabel ||
            session?.paymentCategoryLabel ||
            "پرداخت آنلاین",
          paymentLogoUrl: result.paymentLogoUrl || session?.logoUrl || "",
          installmentCount: result.installmentCount || session?.installmentCount || 1,
          installmentAmount: result.installmentAmount || session?.installmentAmount || 0,
          paidAt: nowFormatted,
          createdAt: dateOnlyFormatted,
          shippingCost: result.shippingCost ?? session?.shippingCost ?? 0,
          total: result.amount ?? session?.amount ?? 0,
          recipientName: session?.customerName || "مشتری گرامی",
          recipientPhone: session?.customerPhone || "—",
          shippingMethod: session?.shippingMethod || "ارسال استاندارد",
          transactionCode: result.transactionCode || "",
        }}
        onRetry={() => setResult(null)}
        showStepper
      />
    );
  }

  const isBnpl = session?.paymentCategory === "installment";
  const installmentCount = Math.max(2, Number(session?.installmentCount || 4));
  const totalAmount = Number(session?.amount || 0);
  const installmentAmount =
    Number(session?.installmentAmount || 0) ||
    Math.round(totalAmount / installmentCount);

  const installmentSchedule = Array.from({ length: installmentCount }, (_, idx) => {
    const isLast = idx === installmentCount - 1;
    const amt = isLast
      ? Math.max(0, totalAmount - installmentAmount * (installmentCount - 1))
      : installmentAmount;
    return {
      index: idx + 1,
      dueLabel: idx === 0 ? "هم‌اکنون (قسط اول)" : `${toPersianDigits(idx)} ماه آینده`,
      amount: amt,
    };
  });

  return (
    <div className="max-w-[820px] mx-auto px-4 py-10 yekanImp">
      {/* Sandbox Banner */}
      <div className="mb-5 bg-amber-50 border border-amber-300 rounded-[14px] px-5 py-3 flex items-center justify-between flex-wrap gap-2">
        <div className="flex items-center gap-2 text-amber-900 text-[13px] font-[600]">
          <span>
            {isBnpl
              ? "شبیه‌ساز درگاه پرداخت اقساطی (سندباکس BNPL دای‌تک) — هیچ اعتبار واقعی کسر نمی‌شود"
              : "محیط آزمایشی درگاه بانکی (سندباکس IPG دای‌تک) — هیچ وجه واقعی کسر نمی‌شود"}
          </span>
        </div>
        <span className="text-[11px] bg-amber-200/80 text-amber-900 px-2.5 py-0.5 rounded-full font-[600]">
          {isBnpl ? "BNPL SANDBOX" : "IPG SANDBOX"}
        </span>
      </div>

      <div className="bg-white border border-[#E6E7EF] rounded-[22px] overflow-hidden shadow-xs">
        {/* Header */}
        <div
          className={`${
            isBnpl ? "bg-[#292A33]" : "bg-[#1E293B]"
          } text-white px-6 py-5 flex items-center justify-between flex-wrap gap-4`}
        >
          <div className="flex items-center gap-3.5">
            {session?.logoUrl && (
              <div className="bg-white rounded-[10px] px-3 py-1.5 flex items-center justify-center h-[44px]">
                <img
                  src={session.logoUrl}
                  alt={session.gatewayTitle}
                  className="max-h-[30px] max-w-[96px] object-contain"
                />
              </div>
            )}
            <div>
              <p className="text-[11px] text-slate-300">
                {session?.paymentCategoryLabel ||
                  (isBnpl ? "پرداخت اقساطی (BNPL)" : "شبیه‌ساز پرداخت اینترنتی شاپرک")}
              </p>
              <h1 className="text-[18px] font-[700] mt-0.5">
                {session?.gatewayTitle || "درگاه پرداخت آزمایشی (سندباکس)"}
              </h1>
            </div>
          </div>
          <div className="text-left" dir="ltr">
            <p className="text-[11px] text-slate-300">
              {isBnpl ? "BNPL Provider" : "Merchant ID"}
            </p>
            <p className="text-[13px] font-mono text-amber-300">{session?.merchantId}</p>
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-12 gap-6 p-6">
          {/* Left Main Action Column */}
          <div className="md:col-span-7 space-y-4">
            {isBnpl ? (
              <>
                <h2 className="text-[14px] font-[700] text-[#292A33] border-b border-[#E6E7EF] pb-2">
                  جدول بازپرداخت {toPersianDigits(installmentCount)} قسطه ({session?.gatewayTitle})
                </h2>

                <div className="rounded-[14px] border border-[#E6E7EF] overflow-hidden">
                  <div className="bg-[#F9F9FD] px-4 py-2.5 flex items-center justify-between text-[12px] font-[600] text-[#6F7285]">
                    <span>سررسید قسط</span>
                    <span>مبلغ قسط</span>
                  </div>
                  <div className="divide-y divide-[#E6E7EF]">
                    {installmentSchedule.map((row) => (
                      <div
                        key={row.index}
                        className="px-4 py-3 flex items-center justify-between text-[13px]"
                      >
                        <div className="flex items-center gap-2">
                          <span
                            className={`w-6 h-6 rounded-full text-[11px] font-[700] flex items-center justify-center ${
                              row.index === 1
                                ? "bg-[#FFF3EB] text-[#F57313]"
                                : "bg-[#F1F1FB] text-[#6F7285]"
                            }`}
                          >
                            {toPersianDigits(row.index)}
                          </span>
                          <span className="text-[#292A33] font-[500]">{row.dueLabel}</span>
                        </div>
                        <span className="font-[700] text-[#292A33]">
                          {formatPrice(toRials(row.amount))} ریال
                          <span className="text-[11px] font-normal text-[#6F7285] mr-1">
                            ({formatPrice(row.amount)} تومان)
                          </span>
                        </span>
                      </div>
                    ))}
                  </div>
                </div>

                <div>
                  <label className="block text-[12px] text-[#6F7285] mb-1">
                    کد تایید پیامکی اعتبارسنجی (تستی)
                  </label>
                  <input
                    type="text"
                    dir="ltr"
                    value={otp}
                    onChange={(e) => setOtp(e.target.value)}
                    className="w-full h-11 px-3.5 rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] text-[14px] font-mono text-center"
                  />
                </div>
              </>
            ) : (
              <>
                <h2 className="text-[14px] font-[700] text-[#292A33] border-b border-[#E6E7EF] pb-2">
                  اطلاعات کارت بانکی (تستی — پیش‌فرض پر شده)
                </h2>

                <div>
                  <label className="block text-[12px] text-[#6F7285] mb-1">شماره کارت</label>
                  <input
                    type="text"
                    dir="ltr"
                    value={cardNumber}
                    onChange={(e) => setCardNumber(e.target.value)}
                    className="w-full h-11 px-3.5 rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] text-[14px] font-mono text-center tracking-wider"
                  />
                </div>

                <div className="grid grid-cols-3 gap-3">
                  <div>
                    <label className="block text-[12px] text-[#6F7285] mb-1">CVV2</label>
                    <input
                      type="text"
                      dir="ltr"
                      value={cvv2}
                      onChange={(e) => setCvv2(e.target.value)}
                      className="w-full h-11 px-3 rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] text-[14px] font-mono text-center"
                    />
                  </div>
                  <div>
                    <label className="block text-[12px] text-[#6F7285] mb-1">ماه انقضا</label>
                    <input
                      type="text"
                      dir="ltr"
                      value={expMonth}
                      onChange={(e) => setExpMonth(e.target.value)}
                      className="w-full h-11 px-3 rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] text-[14px] font-mono text-center"
                    />
                  </div>
                  <div>
                    <label className="block text-[12px] text-[#6F7285] mb-1">سال انقضا</label>
                    <input
                      type="text"
                      dir="ltr"
                      value={expYear}
                      onChange={(e) => setExpYear(e.target.value)}
                      className="w-full h-11 px-3 rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] text-[14px] font-mono text-center"
                    />
                  </div>
                </div>

                <div>
                  <label className="block text-[12px] text-[#6F7285] mb-1">رمز دوم پویا (تستی)</label>
                  <input
                    type="text"
                    dir="ltr"
                    value={otp}
                    onChange={(e) => setOtp(e.target.value)}
                    className="w-full h-11 px-3.5 rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] text-[14px] font-mono text-center"
                  />
                </div>
              </>
            )}

            {error && (
              <div className="p-3 rounded-[10px] bg-red-50 border border-red-200 text-red-700 text-[12px]">
                {error}
              </div>
            )}

            <div className="flex flex-col sm:flex-row gap-3 pt-2">
              <button
                type="button"
                disabled={submitting}
                onClick={() => handleAction("success")}
                className="flex-1 h-12 rounded-[12px] bg-green-600 hover:bg-green-700 text-white text-[14px] font-[700] cursor-pointer disabled:opacity-60 transition-colors"
              >
                {submitting
                  ? "در حال تایید و تسویه..."
                  : isBnpl
                  ? "تایید و تکمیل پرداخت اقساطی"
                  : "پرداخت موفق (تایید تراکنش)"}
              </button>
              <button
                type="button"
                disabled={submitting}
                onClick={() => handleAction("failed")}
                className="h-12 px-5 rounded-[12px] border border-red-300 bg-red-50 hover:bg-red-100 text-red-700 text-[13px] font-[600] cursor-pointer disabled:opacity-60 transition-colors"
              >
                انصراف / ناموفق
              </button>
            </div>
          </div>

          {/* Merchant & Order Summary */}
          <div className="md:col-span-5 bg-[#F9F9FD] border border-[#E6E7EF] rounded-[16px] p-5 space-y-3.5 text-[13px]">
            <h2 className="text-[14px] font-[700] text-[#292A33] border-b border-[#E6E7EF] pb-2">
              اطلاعات پذیرنده و سفارش
            </h2>
            <div className="flex justify-between gap-2">
              <span className="text-[#6F7285]">نام پذیرنده:</span>
              <span className="font-[600] text-[#292A33]">{session?.merchantName}</span>
            </div>
            <div className="flex justify-between gap-2">
              <span className="text-[#6F7285]">نوع پرداخت:</span>
              <span className="font-[600] text-[#F57313]">
                {session?.paymentCategoryLabel || (isBnpl ? "پرداخت اقساطی" : "پرداخت آنلاین")}
              </span>
            </div>
            <div className="flex justify-between gap-2">
              <span className="text-[#6F7285]">خریدار:</span>
              <span className="font-[600] text-[#292A33]">{session?.customerName}</span>
            </div>
            <div className="flex justify-between gap-2">
              <span className="text-[#6F7285]">شماره سفارش:</span>
              <span className="font-[700] text-[#292A33]" dir="ltr">
                {session?.orderNumber}
              </span>
            </div>
            <div className="flex justify-between gap-2">
              <span className="text-[#6F7285]">تعداد اقلام:</span>
              <span className="font-[600] text-[#292A33]">
                {formatPrice(session?.itemsCount || 0)} عدد
              </span>
            </div>
            {isBnpl && (
              <div className="flex justify-between gap-2 pt-2 border-t border-[#E6E7EF]">
                <span className="text-[#6F7285]">قسط اول (هم‌اکنون):</span>
                <div className="text-left">
                  <div className="font-[700] text-[#14C753]">
                    {formatPrice(toRials(installmentSchedule[0]?.amount || 0))} ریال
                  </div>
                  <div className="text-[11px] text-[#6F7285]">
                    معادل {formatPrice(installmentSchedule[0]?.amount || 0)} تومان
                  </div>
                </div>
              </div>
            )}
            <div className="pt-3 border-t border-[#E6E7EF] flex items-center justify-between">
              <span className="font-[600] text-[#292A33]">مبلغ قابل پرداخت (ریال):</span>
              <div className="text-left">
                <div className="text-[16px] font-[800] text-[#F57313]">
                  {formatPrice(session?.amountInRials ?? toRials(totalAmount))} ریال
                </div>
                <div className="text-[11px] text-[#6F7285]">
                  معادل {formatPrice(totalAmount)} تومان
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default function SandboxPaymentPage() {
  return (
    <Suspense
      fallback={
        <div className="min-h-[60vh] flex items-center justify-center yekanImp text-[14px] text-[#6F7285]">
          در حال بارگذاری درگاه پرداخت...
        </div>
      }
    >
      <SandboxGatewayContent />
    </Suspense>
  );
}
