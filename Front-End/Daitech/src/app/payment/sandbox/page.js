"use client";

import React, { Suspense, useEffect, useState } from "react";
import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useQueryClient } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";
import { formatPrice } from "@/lib/formatPrice";

function SandboxGatewayContent() {
  const searchParams = useSearchParams();
  const qc = useQueryClient();

  const orderId = searchParams.get("orderId");
  const token = searchParams.get("token");

  const [session, setSession] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [submitting, setSubmitting] = useState(false);
  const [result, setResult] = useState(null);

  // Pre-filled test card fields for instant 1-click testing
  const [cardNumber, setCardNumber] = useState("6037-9918-0000-1234");
  const [cvv2, setCvv2] = useState("412");
  const [expMonth, setExpMonth] = useState("09");
  const [expYear, setExpYear] = useState("08");
  const [otp, setOtp] = useState("123456");

  useEffect(() => {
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
              paymentStatus: res.data.paymentStatus,
              paymentMethod: res.data.gatewayTitle,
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
  }, [orderId, token]);

  const handleAction = async (status) => {
    if (!orderId || !token || submitting) return;
    setSubmitting(true);
    setError("");
    try {
      const res = await axiosInstance.post("/checkout/sandbox/verify", {
        orderId: Number(orderId),
        token,
        status,
        cardNumber,
      });
      setResult(res.data);
      qc.invalidateQueries({ queryKey: ["cart"] });
      qc.invalidateQueries({ queryKey: ["orders"] });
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
          <Link
            href="/cart"
            className="inline-block px-6 py-2.5 rounded-[12px] bg-[#F57313] text-white text-[13px] font-[600]"
          >
            بازگشت به سبد خرید
          </Link>
        </div>
      </div>
    );
  }

  // Receipt screen (Success or Failed)
  if (result) {
    return (
      <div className="max-w-[680px] mx-auto px-4 py-12 yekanImp">
        <div
          className={`bg-white border rounded-[22px] p-7 sm:p-9 text-center space-y-5 shadow-xs ${
            result.success ? "border-green-200" : "border-red-200"
          }`}
        >
          <div
            className={`w-16 h-16 mx-auto rounded-full flex items-center justify-center text-3xl font-bold ${
              result.success
                ? "bg-green-100 text-green-600"
                : "bg-red-100 text-red-600"
            }`}
          >
            {result.success ? "✓" : "✕"}
          </div>

          <h1 className="text-[20px] font-[700] text-[#292A33]">
            {result.success
              ? "پرداخت با موفقیت انجام شد!"
              : "پرداخت ناموفق بود یا لغو شد"}
          </h1>

          <p className="text-[13px] text-[#6F7285]">
            {result.success
              ? "تراکنش شما در درگاه سندباکس دای‌تک تایید و سفارش شما در پنل مدیریت ثبت شد."
              : "تراکنش نهایی نشد. می‌توانید مجدداً اقدام به پرداخت کنید."}
          </p>

          <div className="bg-[#F9F9FD] border border-[#E6E7EF] rounded-[16px] p-5 text-right space-y-3 text-[13px]">
            <div className="flex items-center justify-between">
              <span className="text-[#6F7285]">شماره سفارش:</span>
              <span className="font-[700] text-[#292A33]" dir="ltr">
                {result.orderNumber}
              </span>
            </div>
            {result.transactionCode && (
              <div className="flex items-center justify-between">
                <span className="text-[#6F7285]">شماره تراکنش (پیگیری بانکی):</span>
                <span
                  className="font-[700] text-green-700 bg-green-50 border border-green-200 px-3 py-0.5 rounded-[8px]"
                  dir="ltr"
                >
                  {result.transactionCode}
                </span>
              </div>
            )}
            {result.amount != null && (
              <div className="flex items-center justify-between">
                <span className="text-[#6F7285]">مبلغ پرداخت‌شده:</span>
                <span className="font-[700] text-[#292A33]">
                  {formatPrice(result.amount)} تومان
                </span>
              </div>
            )}
            <div className="flex items-center justify-between">
              <span className="text-[#6F7285]">وضعیت پرداخت:</span>
              <span
                className={`font-[600] ${
                  result.success ? "text-green-600" : "text-red-600"
                }`}
              >
                {result.paymentStatus || (result.success ? "پرداخت شده" : "در انتظار پرداخت")}
              </span>
            </div>
          </div>

          <div className="flex flex-wrap items-center justify-center gap-3 pt-2">
            {!result.success && (
              <button
                type="button"
                onClick={() => setResult(null)}
                className="px-6 py-2.5 rounded-[12px] bg-[#F57313] text-white text-[13px] font-[600] cursor-pointer"
              >
                تلاش مجدد برای پرداخت
              </button>
            )}
            <Link
              href="/profile?tab=orders"
              className="px-6 py-2.5 rounded-[12px] bg-[#292A33] text-white text-[13px] font-[600]"
            >
              مشاهده سفارش‌های من
            </Link>
            <Link
              href="/"
              className="px-6 py-2.5 rounded-[12px] border border-[#E6E7EF] bg-white text-[#292A33] text-[13px] font-[600]"
            >
              بازگشت به صفحه اصلی
            </Link>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="max-w-[780px] mx-auto px-4 py-10 yekanImp">
      {/* Sandbox Banner */}
      <div className="mb-5 bg-amber-50 border border-amber-300 rounded-[14px] px-5 py-3 flex items-center justify-between flex-wrap gap-2">
        <div className="flex items-center gap-2 text-amber-900 text-[13px] font-[600]">
          <span>🧪</span>
          <span>محیط آزمایشی درگاه بانکی (سندباکس دای‌تک) — هیچ وجه واقعی کسر نمی‌شود</span>
        </div>
        <span className="text-[11px] bg-amber-200/80 text-amber-900 px-2.5 py-0.5 rounded-full font-[600]">
          SANDBOX MODE
        </span>
      </div>

      <div className="bg-white border border-[#E6E7EF] rounded-[22px] overflow-hidden shadow-xs">
        {/* Shaparak-style Header */}
        <div className="bg-[#1E293B] text-white px-6 py-5 flex items-center justify-between flex-wrap gap-4">
          <div>
            <p className="text-[11px] text-slate-300">شبیه‌ساز پرداخت اینترنتی شاپرک</p>
            <h1 className="text-[18px] font-[700] mt-0.5">
              {session?.gatewayTitle || "درگاه بانکی تست (سندباکس)"}
            </h1>
          </div>
          <div className="text-left" dir="ltr">
            <p className="text-[11px] text-slate-300">Merchant ID</p>
            <p className="text-[13px] font-mono text-amber-300">{session?.merchantId}</p>
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-12 gap-6 p-6">
          {/* Card Form */}
          <div className="md:col-span-7 space-y-4">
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
                {submitting ? "در حال پردازش..." : "پرداخت موفق (تایید تراکنش)"}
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
            <div className="flex justify-between">
              <span className="text-[#6F7285]">نام پذیرنده:</span>
              <span className="font-[600] text-[#292A33]">{session?.merchantName}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-[#6F7285]">خریدار:</span>
              <span className="font-[600] text-[#292A33]">{session?.customerName}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-[#6F7285]">شماره سفارش:</span>
              <span className="font-[700] text-[#292A33]" dir="ltr">
                {session?.orderNumber}
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[#6F7285]">تعداد اقلام:</span>
              <span className="font-[600] text-[#292A33]">{formatPrice(session?.itemsCount || 0)} عدد</span>
            </div>
            <div className="pt-3 border-t border-[#E6E7EF] flex items-center justify-between">
              <span className="font-[600] text-[#292A33]">مبلغ قابل پرداخت:</span>
              <span className="text-[16px] font-[800] text-[#F57313]">
                {formatPrice(session?.amount || 0)} تومان
              </span>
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
