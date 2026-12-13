"use client";

import React from "react";
import Image from "next/image";
import basketIcon from "../../public/images/icon/cart/basket.svg";
import mapIcon from "../../public/images/icon/cart/map.svg";
import cardIcon from "../../public/images/icon/cart/card.svg";

const STEPS = [
  { key: "basket", label: "سبد خرید", icon: basketIcon },
  { key: "shipping", label: "اطلاعات ارسال", icon: mapIcon },
  { key: "payment", label: "پرداخت", icon: cardIcon },
];

function StepStatusNode({ state, size = 24 }) {
  if (state === "done") {
    return (
      <span
        style={{ width: size, height: size }}
        className="rounded-full bg-[#14C753] inline-flex items-center justify-center shrink-0"
        aria-hidden="true"
      >
        <svg
          width={Math.round(size * 0.55)}
          height={Math.round(size * 0.55)}
          viewBox="0 0 14 14"
          fill="none"
          xmlns="http://www.w3.org/2000/svg"
        >
          <path
            d="M2.75 7.25L5.5 10L11.25 4.25"
            stroke="#FFFFFF"
            strokeWidth="1.8"
            strokeLinecap="round"
            strokeLinejoin="round"
          />
        </svg>
      </span>
    );
  }

  if (state === "active") {
    const dotSize = Math.round(size * 0.5);
    return (
      <span
        style={{ width: size, height: size }}
        className="rounded-full bg-white border border-[#E6E7EF] inline-flex items-center justify-center shrink-0"
        aria-hidden="true"
      >
        <span
          style={{ width: dotSize, height: dotSize }}
          className="rounded-full bg-[#F57313] block"
        />
      </span>
    );
  }

  return (
    <span
      style={{ width: size, height: size }}
      className="rounded-full bg-white border border-[#E6E7EF] inline-flex items-center justify-center shrink-0"
      aria-hidden="true"
    />
  );
}

/**
 * 3-step checkout stepper matching Figma:
 * - Desktop (621:3822): Three 160x44px pills connected by 36px hairlines on clean background.
 * - Mobile (1040:12881): Three equal vertical stacked cards in a 3-column grid.
 */
export default function CartStepIndicator({
  currentStep = "basket",
  onStepChange,
  canJumpToDone = true,
}) {
  const isAllDone = currentStep === "done" || currentStep === "success" || currentStep === "failed";
  const stepIndex = isAllDone
    ? STEPS.length
    : Math.max(
        0,
        STEPS.findIndex((s) => s.key === currentStep)
      );

  return (
    <nav aria-label="مراحل خرید" className="w-full yekanImp">
      {/* Desktop & Tablet (sm+): Horizontal pills with connecting lines */}
      <div className="hidden sm:flex items-center justify-center">
        {STEPS.map((s, idx) => {
          const state =
            idx < stepIndex ? "done" : idx === stepIndex ? "active" : "pending";
          const isClickable = canJumpToDone && state === "done" && Boolean(onStepChange);

          return (
            <React.Fragment key={s.key}>
              <button
                type="button"
                disabled={!isClickable}
                onClick={() => isClickable && onStepChange(s.key)}
                aria-current={state === "active" ? "step" : undefined}
                className={`w-[160px] h-[44px] rounded-[10px] px-[11px] py-[10px] flex items-center justify-between gap-[8px] transition-colors ${
                  state === "active"
                    ? "bg-white border border-[#E6E7EF]"
                    : "bg-[#F1F1FB] border border-transparent"
                } ${
                  isClickable
                    ? "cursor-pointer hover:border-[#E6E7EF]"
                    : "cursor-default"
                }`}
              >
                <span className="flex items-center gap-[8px] min-w-0">
                  <Image
                    src={s.icon}
                    alt=""
                    width={22}
                    height={22}
                    className="w-[22px] h-[22px] shrink-0 object-contain"
                  />
                  <span className="text-[11px] font-[400] leading-[20px] text-[#292A33] whitespace-nowrap">
                    {s.label}
                  </span>
                </span>
                <StepStatusNode state={state} size={22} />
              </button>

              {idx < STEPS.length - 1 && (
                <div
                  className="w-[36px] h-[1px] bg-[#E6E7EF] shrink-0"
                  aria-hidden="true"
                />
              )}
            </React.Fragment>
          );
        })}
      </div>

      {/* Mobile (< sm): 3-column vertical stepper matching Figma 1040:12881 */}
      <div className="grid grid-cols-3 gap-[10px] sm:hidden">
        {STEPS.map((s, idx) => {
          const state =
            idx < stepIndex ? "done" : idx === stepIndex ? "active" : "pending";
          const isClickable = canJumpToDone && state === "done" && Boolean(onStepChange);

          return (
            <button
              key={s.key}
              type="button"
              disabled={!isClickable}
              onClick={() => isClickable && onStepChange(s.key)}
              aria-current={state === "active" ? "step" : undefined}
              className={`rounded-[10px] py-[10px] px-[8px] flex flex-col items-center justify-between gap-[6px] min-h-[88px] transition-colors ${
                state === "active"
                  ? "bg-white border border-[#E6E7EF]"
                  : "bg-[#F1F1FB] border border-transparent"
              } ${isClickable ? "cursor-pointer" : "cursor-default"}`}
            >
              <Image
                src={s.icon}
                alt=""
                width={22}
                height={22}
                className="w-[22px] h-[22px] shrink-0 object-contain"
              />
              <span className="text-[11px] font-[400] leading-[18px] text-[#292A33] text-center whitespace-nowrap">
                {s.label}
              </span>
              <StepStatusNode state={state} size={20} />
            </button>
          );
        })}
      </div>
    </nav>
  );
}
