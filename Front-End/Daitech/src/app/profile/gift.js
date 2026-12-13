"use client";

import React, { useMemo, useState } from "react";
import { useValidateGiftCard } from "@/hooks/useCheckout";
import { formatPrice } from "@/lib/formatPrice";
import { DEMO_GIFT_CARDS } from "../../../components/profile/profileDemoData";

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

function GiftCardMiniIcon({ active }) {
  const color = active ? "#F57313" : "#6F7285";
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <rect x="3" y="5.5" width="18" height="13" rx="3" stroke={color} strokeWidth="1.6" />
      <path d="M3 11.5H21M9.5 5.5V18.5" stroke={color} strokeWidth="1.5" />
      <path
        d="M9.5 11.5C8.1 11.5 7 10.5 7 9.4C7 8.4 7.8 7.8 8.7 8.3L9.5 8.8L10.3 8.3C11.2 7.8 12 8.4 12 9.4C12 10.5 10.9 11.5 9.5 11.5Z"
        stroke={color}
        strokeWidth="1.3"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function getGiftStatusBadge(status) {
  if (status === "valid") {
    return {
      label: "معتبر",
      className: "bg-[#14C753]/10 text-[#14C753]",
      isValid: true,
    };
  }
  if (status === "expired") {
    return {
      label: "منقضی شده",
      className: "bg-[#E6E7EF] text-[#6F7285]",
      isValid: false,
    };
  }
  return {
    label: "استفاده شده",
    className: "bg-[#E6E7EF] text-[#6F7285]",
    isValid: false,
  };
}

const GiftCards = ({
  demoMode = false,
  demoState = "filled",
  initialView = "",
  onCreditWallet,
}) => {
  const validateGiftCard = useValidateGiftCard();

  const [cards, setCards] = useState(() =>
    demoMode && demoState === "filled" ? DEMO_GIFT_CARDS : []
  );
  const [code, setCode] = useState("");
  const [error, setError] = useState("");
  const [claimedAmount, setClaimedAmount] = useState(
    initialView === "success" ? 400000 : 0
  );

  const visibleCards = useMemo(() => {
    if (demoMode && demoState === "empty" && cards === DEMO_GIFT_CARDS) {
      return [];
    }
    return cards;
  }, [demoMode, demoState, cards]);

  const handleClaim = async (e) => {
    e.preventDefault();
    setError("");
    const trimmed = code.trim();
    if (!trimmed) {
      setError("لطفاً کد کارت هدیه را وارد کنید.");
      return;
    }

    if (demoMode) {
      const amount = 400000;
      const newCard = {
        id: `gc-${Date.now()}`,
        code: trimmed.toUpperCase(),
        amount,
        status: "valid",
        expiryDate: "۱۲ بهمن ۱۴۰۶",
      };
      setCards((prev) => [newCard, ...prev]);
      setClaimedAmount(amount);
      setCode("");
      onCreditWallet?.(amount, "کارت هدیه");
      return;
    }

    try {
      const res = await validateGiftCard.mutateAsync({
        code: trimmed,
        subtotal: 0,
      });
      if (!res?.valid) {
        setError(res?.message || "کد کارت هدیه معتبر نیست.");
        return;
      }
      const amount = Number(res.amount || res.discountAmount || 400000);
      const newCard = {
        id: `gc-${Date.now()}`,
        code: trimmed.toUpperCase(),
        amount,
        status: "valid",
        expiryDate: "۱۲ بهمن ۱۴۰۶",
      };
      setCards((prev) => [newCard, ...prev]);
      setClaimedAmount(amount);
      setCode("");
      onCreditWallet?.(amount, "کارت هدیه");
    } catch (err) {
      setError(
        err?.response?.data?.message || "کد کارت هدیه نامعتبر یا منقضی شده است."
      );
    }
  };

  const hasCards = visibleCards.length > 0;

  return (
    <div className="w-full flex flex-col gap-[30px] yekanImp" dir="rtl">
      {/* Header Row + Optional Green Success Banner — Figma 698:4097 / 698:4337 */}
      <div className="flex flex-wrap items-center justify-between gap-[16px] w-full">
        <h1 className="text-[18px] font-[600] text-[#292A33] leading-none">
          کارت هدیه
        </h1>

        {claimedAmount > 0 && (
          <div className="inline-flex items-center gap-[9px] text-[#14C753]">
            <GreenCheckCircle />
            <div className="flex flex-wrap items-center gap-[4px] text-right">
              <span className="text-[11px] font-[400] leading-[20px]">مبلغ</span>
              <span className="text-[13px] font-[600] leading-none">
                {formatPrice(claimedAmount)} تومان
              </span>
              <span className="text-[11px] font-[400] leading-[20px]">
                به کیف پول شما اضافه شد!
              </span>
            </div>
          </div>
        )}
      </div>

      {!hasCards ? (
        /* Centered Claim / Empty Screen — Exact Figma 698:4096 */
        <div className="flex-1 min-h-[380px] flex flex-col items-center justify-center gap-[30px] py-6 w-full">
          <div className="flex flex-col items-center gap-[10px] text-center max-w-[460px]">
            <img
              src="/images/profile/gift-box.svg"
              alt="کارت هدیه"
              className="w-[128px] h-[128px] object-contain"
            />
            <p className="text-[13px] font-[600] text-[#292A33] mt-1">
              کارت هدیه داری؟
            </p>
            <p className="text-[13px] font-[400] text-[#6F7285] leading-relaxed">
              کدش رو وارد کن تا برات ثبت بشه و هرزمان خواستی بتونی ازش استفاده کنی!
            </p>
          </div>

          <form
            onSubmit={handleClaim}
            className="w-full max-w-[403px] flex flex-col gap-[8px]"
          >
            <div className="flex items-center gap-[8px] w-full">
              <input
                type="text"
                value={code}
                onChange={(e) => setCode(e.target.value)}
                placeholder="کد کارت هدیه را وارد کنید"
                className="flex-1 min-w-0 h-[44px] rounded-[10px] bg-[#F1F1FB] border border-transparent focus:bg-white focus:border-[#E6E7EF] px-[12px] text-[13px] text-[#292A33] placeholder:text-[#9CA0B3] focus:outline-none transition-colors"
              />
              <button
                type="submit"
                disabled={validateGiftCard.isPending}
                className="h-[44px] px-[16px] rounded-[10px] bg-white border border-[#E6E7EF] hover:border-[#F57313] text-[#F57313] text-[13px] font-[400] transition-colors shrink-0 cursor-pointer"
              >
                {validateGiftCard.isPending ? "..." : "بررسی"}
              </button>
            </div>
            {error && (
              <p className="text-[12px] text-[#F61919] text-right">{error}</p>
            )}
          </form>
        </div>
      ) : (
        /* My Gift Cards List Screen — Exact Figma 1098:7727 */
        <>
          <div className="w-full flex flex-col lg:flex-row items-start lg:items-center gap-[16px]">
            <div className="flex items-center gap-[14px] flex-1 min-w-0">
              <img
                src="/images/profile/gift-box.svg"
                alt="کارت هدیه"
                className="w-[64px] h-[64px] shrink-0 object-contain"
              />
              <div className="flex flex-col gap-[8px] min-w-0">
                <p className="text-[13px] font-[600] text-[#292A33]">
                  کد کارت هدیه‌ات رو اینجا وارد کن!
                </p>
                <p className="text-[13px] font-[400] text-[#6F7285] leading-relaxed">
                  کدش رو وارد کن تا برات ثبت بشه و هرزمان خواستی بتونی ازش استفاده کنی!
                </p>
              </div>
            </div>

            <form
              onSubmit={handleClaim}
              className="w-full lg:w-[403px] shrink-0 flex flex-col gap-[6px]"
            >
              <div className="flex items-center gap-[8px] w-full">
                <input
                  type="text"
                  value={code}
                  onChange={(e) => setCode(e.target.value)}
                  placeholder="کد کارت هدیه را وارد کنید"
                  className="flex-1 min-w-0 h-[44px] rounded-[10px] bg-[#F1F1FB] border border-transparent focus:bg-white focus:border-[#E6E7EF] px-[12px] text-[13px] text-[#292A33] placeholder:text-[#9CA0B3] focus:outline-none transition-colors"
                />
                <button
                  type="submit"
                  disabled={validateGiftCard.isPending}
                  className="h-[44px] px-[16px] rounded-[10px] bg-white border border-[#E6E7EF] hover:border-[#F57313] text-[#F57313] text-[13px] font-[400] transition-colors shrink-0 cursor-pointer"
                >
                  {validateGiftCard.isPending ? "..." : "بررسی"}
                </button>
              </div>
              {error && (
                <p className="text-[12px] text-[#F61919] text-right">{error}</p>
              )}
            </form>
          </div>

          <div className="w-full h-px bg-[#E6E7EF]" />

          <h2 className="text-[18px] font-[600] text-[#292A33] leading-none">
            کارت‌های هدیه من
          </h2>

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-[20px] w-full">
            {visibleCards.map((card) => {
              const badge = getGiftStatusBadge(card.status);

              return (
                <div
                  key={card.id}
                  className={`border border-[#E6E7EF] rounded-[16px] pt-[15px] pr-[15px] pb-[20px] pl-[20px] flex flex-col justify-between gap-[44px] transition-colors ${
                    badge.isValid ? "bg-white" : "bg-[#F9F9FF]"
                  }`}
                >
                  <div className="flex flex-col gap-[8px] w-full">
                    <div className="flex items-center justify-between gap-[8px] w-full">
                      <div className="inline-flex items-center gap-[8px]">
                        <GiftCardMiniIcon active={badge.isValid} />
                        <span className="text-[13px] font-[400] text-[#292A33]">
                          کارت هدیه
                        </span>
                      </div>

                      <span
                        className={`h-[24px] px-[8px] rounded-[8px] inline-flex items-center text-[11px] font-[400] ${badge.className}`}
                      >
                        {badge.label}
                      </span>
                    </div>

                    <p className="text-[11px] leading-[20px] text-[#6F7285]">
                      تاریخ انقضا: {card.expiryDate}
                    </p>
                  </div>

                  <div className="flex items-baseline justify-end gap-[4px] w-full">
                    <span
                      className={`text-[22px] sm:text-[24px] font-[600] leading-none ${
                        badge.isValid ? "text-[#F57313]" : "text-[#6F7285]"
                      }`}
                    >
                      {formatPrice(card.amount)}
                    </span>
                    <span
                      className={`text-[13px] font-[400] ${
                        badge.isValid ? "text-[#F57313]" : "text-[#6F7285]"
                      }`}
                    >
                      تومان
                    </span>
                  </div>
                </div>
              );
            })}
          </div>
        </>
      )}
    </div>
  );
};

export default GiftCards;
