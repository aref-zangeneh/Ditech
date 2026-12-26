"use client";

import React, { useEffect, useState } from "react";

export default function DissatisfactionModal({
  open,
  onClose,
  onSubmit,
  isPending = false,
}) {
  const [reason, setReason] = useState("");
  const [error, setError] = useState("");
  const [submitted, setSubmitted] = useState(false);

  useEffect(() => {
    if (!open) {
      setError("");
      setSubmitted(false);
      return;
    }
    const onKeyDown = (e) => {
      if (e.key === "Escape") onClose?.();
    };
    document.addEventListener("keydown", onKeyDown);
    return () => document.removeEventListener("keydown", onKeyDown);
  }, [open, onClose]);

  useEffect(() => {
    if (!open || !submitted) return;
    const timer = setTimeout(() => {
      onClose?.();
    }, 2000);
    return () => clearTimeout(timer);
  }, [open, submitted, onClose]);

  if (!open) return null;

  const handleSubmit = async (e) => {
    e.preventDefault();
    const text = reason.trim();
    if (!text) {
      setError("لطفاً دلیل نارضایتی خود را بنویسید.");
      return;
    }
    setError("");
    try {
      const ok = await onSubmit?.(text);
      if (ok !== false) {
        setReason("");
        setSubmitted(true);
      } else {
        setError("ثبت بازخورد با خطا مواجه شد. لطفاً مجدداً تلاش کنید.");
      }
    } catch (err) {
      setError(
        err?.response?.data?.message || "ثبت بازخورد با خطا مواجه شد. لطفاً مجدداً تلاش کنید."
      );
    }
  };

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/30 backdrop-blur-[2px] p-4 yekanImp"
      onClick={onClose}
      role="dialog"
      aria-modal="true"
      aria-label="از خریدتان ناراضی هستید؟"
    >
      <div
        className="w-full max-w-[573px] max-h-[90dvh] overflow-y-auto overscroll-contain bg-white border border-[#E6E7EF] rounded-[20px] p-5 sm:p-[30px] shadow-[0_18px_45px_rgba(41,42,51,0.16)] space-y-5 sm:space-y-6"
        onClick={(e) => e.stopPropagation()}
      >
        {/* Header — Exact Figma 793:6184 */}
        <div className="flex items-center gap-3">
          <button
            type="button"
            onClick={onClose}
            aria-label="بستن"
            className="w-[26px] h-[26px] rounded-[7px] border border-[#E6E7EF] hover:border-[#F57313] text-[#F57313] flex items-center justify-center cursor-pointer transition-colors shrink-0"
          >
            <svg
              width="13"
              height="13"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth="2.5"
              strokeLinecap="round"
              strokeLinejoin="round"
            >
              <line x1="18" y1="6" x2="6" y2="18" />
              <line x1="6" y1="6" x2="18" y2="18" />
            </svg>
          </button>
          <h3 className="text-[17px] sm:text-[18px] font-[600] text-[#292A33]">
            از خریدتان ناراضی هستید؟
          </h3>
        </div>

        {submitted ? (
          <div
            className="py-8 flex flex-col items-center justify-center text-center gap-4"
            role="status"
            aria-live="polite"
          >
            <div className="w-[64px] h-[64px] rounded-full bg-[#DCFCE7] text-[#16A34A] flex items-center justify-center">
              <svg
                width="34"
                height="34"
                viewBox="0 0 24 24"
                fill="none"
                stroke="currentColor"
                strokeWidth="2.5"
                strokeLinecap="round"
                strokeLinejoin="round"
                aria-hidden="true"
              >
                <polyline points="20 6 9 17 4 12" />
              </svg>
            </div>
            <div className="space-y-1.5">
              <p className="text-[16px] font-[600] text-[#292A33]">
                پیام شما با موفقیت ثبت شد
              </p>
              <p className="text-[13px] text-[#6F7285] leading-6">
                از ثبت بازخورد شما سپاسگزاریم؛ دیدگاه شما توسط تیم دای‌تک بررسی خواهد شد.
              </p>
            </div>
          </div>
        ) : (
          <form onSubmit={handleSubmit} className="space-y-6">
            <div className="space-y-2.5">
              <label
                htmlFor="dissatisfaction-reason"
                className="block text-[13px] text-[#292A33]"
              >
                دلیل نارضایتی خود از خرید را اینجا بنویسید
              </label>
              <textarea
                id="dissatisfaction-reason"
                value={reason}
                onChange={(e) => {
                  setReason(e.target.value);
                  if (error) setError("");
                }}
                rows={5}
                className="w-full h-[178px] rounded-[12px] bg-[#F1F1FB] border border-transparent focus:border-[#F57313] focus:bg-white p-4 text-[13px] text-[#292A33] focus:outline-none resize-none transition-colors"
              />
              {error && <p className="text-[12px] text-red-500">{error}</p>}
            </div>

            {/* 2 Equal Buttons: انصراف (Right) + ارسال پیام (Left) — Exact Figma 793:6235 */}
            <div className="grid grid-cols-2 gap-4 sm:gap-6">
              <button
                type="button"
                onClick={onClose}
                className="h-[50px] rounded-[10px] bg-white border border-[#E6E7EF] hover:border-[#F57313] text-[#F57313] text-[13px] font-[500] cursor-pointer transition-colors"
              >
                انصراف
              </button>

              <button
                type="submit"
                disabled={isPending}
                className="h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e2650c] disabled:opacity-60 text-white text-[13px] font-[500] cursor-pointer transition-colors"
              >
                {isPending ? "در حال ارسال..." : "ارسال پیام"}
              </button>
            </div>
          </form>
        )}
      </div>
    </div>
  );
}
