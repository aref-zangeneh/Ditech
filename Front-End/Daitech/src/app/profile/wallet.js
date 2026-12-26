"use client";

import React, { useMemo, useState } from "react";
import { formatPrice } from "@/lib/formatPrice";
import ProfilePagination from "../../../components/profile/ProfilePagination";
import {
  WALLET_PRESET_AMOUNTS,
  numberToPersianTomanWords,
} from "../../../components/profile/profileDemoData";

function WalletOrangeIcon() {
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path
        d="M19 7H5C3.89543 7 3 7.89543 3 9V18C3 19.1046 3.89543 20 5 20H19C20.1046 20 21 19.1046 21 18V9C21 7.89543 20.1046 7 19 7Z"
        stroke="#F57313"
        strokeWidth="1.6"
        strokeLinejoin="round"
      />
      <path
        d="M16 7V5.5C16 4.67157 15.3284 4 14.5 4H5.5C4.11929 4 3 5.11929 3 6.5V9"
        stroke="#F57313"
        strokeWidth="1.6"
        strokeLinecap="round"
      />
      <circle cx="16.5" cy="13.5" r="1.25" fill="#F57313" />
    </svg>
  );
}

function PlusOrangeIcon() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M12 5V19M5 12H19" stroke="#F57313" strokeWidth="1.8" strokeLinecap="round" />
    </svg>
  );
}

function GreenCheckCircle() {
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <circle cx="12" cy="12" r="10" fill="#14C753" />
      <path
        d="M8.5 12.2L10.8 14.5L15.8 9.5"
        stroke="#FFFFFF"
        strokeWidth="2"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function ChevronRightDark() {
  return (
    <svg width="14" height="14" viewBox="0 0 14 14" fill="none" aria-hidden="true">
      <path d="M5.25 3L9.25 7L5.25 11" stroke="#292A33" strokeWidth="1.6" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  );
}

function ChevronLeftOrange() {
  return (
    <svg width="12" height="12" viewBox="0 0 12 12" fill="none" aria-hidden="true">
      <path d="M7.5 2.5L4 6L7.5 9.5" stroke="#F57313" strokeWidth="1.6" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  );
}

function TransactionIcon({ type }) {
  if (type === "debit") {
    return (
      <svg width="22" height="22" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
        <rect x="3" y="6" width="18" height="12" rx="3" stroke="#F61919" strokeWidth="1.5" />
        <circle cx="12" cy="12" r="2.2" stroke="#F61919" strokeWidth="1.5" />
        <path d="M18 3.5L21 6.5M21 3.5V6.5H18" stroke="#F61919" strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" />
      </svg>
    );
  }
  if (type === "refund") {
    return (
      <svg width="22" height="22" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
        <rect x="3" y="6" width="18" height="12" rx="3" stroke="#14C753" strokeWidth="1.5" />
        <circle cx="12" cy="12" r="2.2" stroke="#14C753" strokeWidth="1.5" />
        <path d="M21 3.5L18 6.5M18 3.5V6.5H21" stroke="#14C753" strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" />
      </svg>
    );
  }
  return (
    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <rect x="3" y="6" width="18" height="12" rx="3" stroke="#14C753" strokeWidth="1.5" />
      <circle cx="12" cy="12" r="2.2" stroke="#14C753" strokeWidth="1.5" />
      <path d="M19.5 3V7M17.5 5H21.5" stroke="#14C753" strokeWidth="1.5" strokeLinecap="round" />
    </svg>
  );
}

const PAGE_SIZE = 4;

const Wallet = ({
  balance = 0,
  transactions = [],
  view = "main", // main | add | success
  lastChargedAmount = 0,
  isSubmitting = false,
  chargeError = "",
  onChangeView,
  onChargeSuccess,
  onOpenOrder,
}) => {
  const [customAmount, setCustomAmount] = useState("250000");
  const [amountError, setAmountError] = useState("");
  const [currentPage, setCurrentPage] = useState(1);

  const normalizeDigits = (val) =>
    String(val || "")
      .replace(/[۰-۹]/g, (d) => String("۰۱۲۳۴۵۶۷۸۹".indexOf(d)))
      .replace(/[٠-٩]/g, (d) => String("٠١٢٣٤٥٦٧٨٩".indexOf(d)))
      .replace(/[^\d]/g, "");

  const numericAmount = useMemo(() => {
    return Number(normalizeDigits(customAmount) || 0);
  }, [customAmount]);

  const wordsInToman = useMemo(
    () => numberToPersianTomanWords(numericAmount),
    [numericAmount]
  );

  const handleCustomInputChange = (e) => {
    setAmountError("");
    setCustomAmount(normalizeDigits(e.target.value));
  };

  const handlePay = (e) => {
    e.preventDefault();
    if (isSubmitting) return;
    if (!numericAmount || numericAmount < 10000) {
      setAmountError("حداقل مبلغ شارژ کیف پول ۱۰,۰۰۰ تومان است.");
      return;
    }
    onChargeSuccess?.(numericAmount);
  };

  /* Sub-View: Add Credit / Charge Wallet — Exact Figma 708:3993 */
  if (view === "add") {
    return (
      <div className="w-full flex flex-col gap-[30px] pb-[24px] yekanImp" dir="rtl">
        <div className="flex items-center gap-[10px] w-full">
          <button
            type="button"
            onClick={() => onChangeView?.("main")}
            aria-label="بازگشت به کیف پول"
            className="w-[44px] h-[44px] rounded-[10px] border border-[#E6E7EF] bg-white hover:bg-[#F9F9FD] flex items-center justify-center transition-colors cursor-pointer"
          >
            <ChevronRightDark />
          </button>
          <h1 className="text-[18px] font-[600] text-[#292A33] leading-none">
            افزایش موجودی
          </h1>
        </div>

        <form
          onSubmit={handlePay}
          className="w-full max-w-[403px] mx-auto flex flex-col items-center gap-[30px]"
        >
          {/* Custom Amount Block */}
          <div className="w-full flex flex-col items-center gap-[20px]">
            <p className="text-[13px] font-[600] text-[#292A33] text-center">
              افزایش موجودی با مبلغ دلخواه
            </p>

            <div className="w-full flex flex-col items-center gap-[10px]">
              <div className="w-full h-[44px] rounded-[10px] bg-[#F1F1FB] border border-transparent focus-within:bg-white focus-within:border-[#F57313] px-[12px] flex items-center justify-between gap-[8px] transition-colors">
                <input
                  type="text"
                  inputMode="numeric"
                  value={numericAmount > 0 ? formatPrice(numericAmount) : ""}
                  onChange={handleCustomInputChange}
                  placeholder="مبلغ را وارد کنید"
                  aria-label="مبلغ دلخواه به تومان"
                  className="flex-1 min-w-0 bg-transparent text-[14px] font-[600] text-[#292A33] placeholder:text-[#9CA0B3] placeholder:font-[400] focus:outline-none text-right"
                />
                <span className="text-[13px] font-[400] text-[#6F7285] shrink-0">
                  تومان
                </span>
              </div>

              {wordsInToman && (
                <p className="text-[13px] font-[400] text-[#6F7285] text-center">
                  {wordsInToman}
                </p>
              )}

              {(amountError || chargeError) && (
                <p className="text-[12px] text-[#F61919] text-center">
                  {amountError || chargeError}
                </p>
              )}
            </div>
          </div>

          {/* Preset Amounts Grid (2 rows × 3 cols) */}
          <div className="w-full flex flex-col items-center gap-[20px]">
            <p className="text-[13px] font-[600] text-[#292A33] text-center">
              افزایش موجودی با مقادیر پیشنهادی
            </p>

            <div className="grid grid-cols-2 sm:grid-cols-3 gap-[8px] w-full">
              {WALLET_PRESET_AMOUNTS.map((preset) => {
                const selected = numericAmount === preset;
                return (
                  <button
                    key={preset}
                    type="button"
                    onClick={() => {
                      setAmountError("");
                      setCustomAmount(String(preset));
                    }}
                    className={`h-[44px] rounded-[10px] px-[8px] flex items-center justify-center transition-colors cursor-pointer ${
                      selected
                        ? "bg-white border-2 border-[#F57313] text-[#F57313]"
                        : "bg-[#F1F1FB] border-2 border-transparent text-[#292A33] hover:border-[#E6E7EF]"
                    }`}
                  >
                    <span className="inline-flex items-baseline gap-[3px]">
                      <span className="text-[15px] font-[600] leading-none">
                        {formatPrice(preset)}
                      </span>
                      <span className="text-[11px] font-[400] leading-none">
                        تومان
                      </span>
                    </span>
                  </button>
                );
              })}
            </div>
          </div>

          {/* Gateway CTA */}
          <button
            type="submit"
            disabled={isSubmitting}
            className="w-full h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650a] disabled:opacity-60 disabled:cursor-not-allowed text-white text-[13px] font-[600] transition-colors cursor-pointer"
          >
            {isSubmitting ? "در حال انتقال به درگاه پرداخت..." : "پرداخت از طریق درگاه"}
          </button>
        </form>
      </div>
    );
  }

  /* Main Wallet View (Filled 705:4452, Empty 707:5124, Success Response 708:4819) */
  const showSuccessBanner = (view === "success" || lastChargedAmount > 0) && lastChargedAmount > 0;
  const bannerAmount = lastChargedAmount;

  const totalPages = Math.max(1, Math.ceil(transactions.length / PAGE_SIZE));
  const safePage = Math.min(currentPage, totalPages);
  const visibleTransactions = transactions.slice(
    (safePage - 1) * PAGE_SIZE,
    safePage * PAGE_SIZE
  );

  return (
    <div className="w-full flex flex-col gap-[30px] yekanImp" dir="rtl">
      {/* Header Row + Optional Green Success Banner (Figma 708:4819) */}
      <div className="flex flex-wrap items-center justify-between gap-[16px] w-full">
        <h1 className="text-[18px] font-[600] text-[#292A33] leading-none">
          کیف پول
        </h1>

        {showSuccessBanner && (
          <div className="inline-flex items-center gap-[9px] text-[#14C753]">
            <GreenCheckCircle />
            <div className="flex flex-wrap items-center gap-[4px] text-right">
              <span className="text-[11px] font-[400] leading-[20px]">مبلغ</span>
              <span className="text-[13px] font-[600] leading-none">
                {formatPrice(bannerAmount)} تومان
              </span>
              <span className="text-[11px] font-[400] leading-[20px]">
                به کیف پول شما اضافه شد!
              </span>
            </div>
          </div>
        )}
      </div>

      {/* Balance Card + Policy Disclaimer — Figma 706:4816 */}
      <div className="flex flex-col gap-[16px] w-full">
        <div className="bg-white border border-[#E6E7EF] rounded-[16px] p-[20px] sm:p-[30px] flex flex-wrap items-center justify-between gap-[16px] w-full">
          <div className="flex items-center gap-[16px]">
            <div className="w-[56px] h-[56px] rounded-full bg-[#FFF3EB] flex items-center justify-center shrink-0">
              <WalletOrangeIcon />
            </div>
            <div className="flex flex-col gap-[8px]">
              <span className="text-[13px] font-[400] text-[#292A33]">
                موجودی کیف پول
              </span>
              <div className="inline-flex items-baseline gap-[4px] text-[#F57313]">
                <span className="text-[22px] sm:text-[24px] font-[600] leading-none">
                  {formatPrice(balance)}
                </span>
                <span className="text-[13px] font-[400]">تومان</span>
              </div>
            </div>
          </div>

          <button
            type="button"
            onClick={() => onChangeView?.("add")}
            className="bg-[#FFF3EB] hover:bg-[#FFE4D1] text-[#F57313] rounded-full px-[12px] py-[6px] inline-flex items-center gap-[5px] text-[13px] font-[400] transition-colors cursor-pointer"
          >
            <PlusOrangeIcon />
            <span>افزایش موجودی</span>
          </button>
        </div>

        <p className="text-[11px] leading-[20px] text-[#6F7285] text-right">
          امکان برداشت وجه یا انتقال موجودی به حساب بانکی وجود ندارد و در صورت لغو خرید، مبلغ پرداخت‌شده (در صورت واجد شرایط بودن) به کیف پول شما بازگردانده می‌شود.
        </p>
      </div>

      {/* Transactions Table — Exact Figma 707:4821 / 707:5147 */}
      <div className="flex flex-col gap-[20px] w-full">
        <div className="bg-white border border-[#E6E7EF] rounded-[16px] overflow-hidden w-full">
          <div className="overflow-x-auto">
            <div className="min-w-[600px]">
              {/* Table Header */}
              <div className="bg-[#F1F1FB] border-b border-[#E6E7EF] h-[40px] px-[20px] grid grid-cols-4 items-center gap-[10px] text-[13px] font-[400] text-[#373D3F]">
                <div className="text-right">نوع تراکنش</div>
                <div className="text-right">مبلغ</div>
                <div className="text-right">تاریخ تراکنش</div>
                <div className="text-right">توضیحات</div>
              </div>

              {/* Empty Table Body — Exact Figma 707:5124 */}
              {transactions.length === 0 ? (
                <div className="min-h-[260px] flex flex-col items-center justify-center gap-[12px] px-[20px] py-8">
                  <img
                    src="/images/profile/empty-wallet.svg"
                    alt="تراکنشی ثبت نشده"
                    className="w-[64px] h-[64px] object-contain"
                  />
                  <p className="text-[13px] font-[400] text-[#292A33] text-center">
                    با اولین خرید یا دریافت اعتبار، جزئیات تراکنش‌ها اینجا نمایش داده می‌شن.
                  </p>
                </div>
              ) : (
                /* Transaction Rows — Exact Figma 705:4452 */
                <div className="divide-y divide-[#DEDEF2]">
                  {visibleTransactions.map((tx) => {
                    const isDebit = tx.type === "debit";
                    return (
                      <div
                        key={tx.id}
                        className="min-h-[54px] px-[20px] py-[10px] grid grid-cols-4 items-center gap-[10px] bg-white"
                      >
                        <div className="inline-flex items-center gap-[10px]">
                          <TransactionIcon type={tx.type} />
                          <span
                            className={`text-[13px] font-[400] ${
                              isDebit ? "text-[#F61919]" : "text-[#292A33]"
                            }`}
                          >
                            {tx.label}
                          </span>
                        </div>

                        <div className="inline-flex items-baseline gap-[3px] text-[#292A33]">
                          <span className="text-[16px] font-[600] leading-none">
                            {formatPrice(tx.amount)}
                          </span>
                          <span className="text-[11px] font-[400]">تومان</span>
                        </div>

                        <div className="text-[13px] text-[#292A33]">
                          {tx.dateTime}
                        </div>

                        <div className="flex items-center justify-between gap-[10px]">
                          <span className="text-[13px] text-[#292A33] truncate">
                            {tx.description}
                          </span>
                          {tx.orderId && (
                            <button
                              type="button"
                              onClick={() => onOpenOrder?.(tx.orderId)}
                              className="inline-flex items-center gap-[4px] text-[#F57313] hover:text-[#d9610b] text-[13px] shrink-0 cursor-pointer"
                            >
                              <span>جزئیات</span>
                              <ChevronLeftOrange />
                            </button>
                          )}
                        </div>
                      </div>
                    );
                  })}
                </div>
              )}
            </div>
          </div>
        </div>

        <ProfilePagination
          currentPage={safePage}
          totalPages={totalPages}
          onPageChange={setCurrentPage}
        />
      </div>
    </div>
  );
};

export default Wallet;
