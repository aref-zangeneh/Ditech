"use client";

import React, { useState } from "react";
import { formatPrice } from "@/lib/formatPrice";

const STEP = 1000000;

const PriceRangeSlider = ({ min = 0, max, maxBound = 160000000, onChange }) => {
  const [open, setOpen] = useState(true);

  const safeMaxBound =
    Number.isFinite(Number(maxBound)) && Number(maxBound) > 0
      ? Number(maxBound)
      : 160000000;
  const safeMin = Math.max(0, Math.min(Number(min) || 0, safeMaxBound));
  const safeMax =
    max === undefined || max === null || Number(max) <= 0
      ? safeMaxBound
      : Math.max(safeMin, Math.min(Number(max), safeMaxBound));

  const minPct = (safeMin / safeMaxBound) * 100;
  const maxPct = (safeMax / safeMaxBound) * 100;

  const handleMinChange = (e) => {
    const nextMin = Math.min(Number(e.target.value), safeMax);
    onChange({ min: nextMin, max: safeMax });
  };

  const handleMaxChange = (e) => {
    const nextMax = Math.max(Number(e.target.value), safeMin);
    onChange({ min: safeMin, max: nextMax });
  };

  return (
    <div className="bg-white border border-[#E6E7EF] rounded-[14px] overflow-hidden">
      <button
        type="button"
        onClick={() => setOpen((v) => !v)}
        className="w-full px-4 py-3.5 flex items-center justify-between text-[13px] font-[500] text-[#292A33] cursor-pointer hover:text-[#F57313] transition-colors"
      >
        <span>بازه قیمتی</span>
        <svg
          width="16"
          height="16"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          strokeWidth="2"
          strokeLinecap="round"
          strokeLinejoin="round"
          className={`text-[#6F7285] transition-transform duration-200 ${open ? "rotate-180" : ""}`}
        >
          <path d="m6 9 6 6 6-6" />
        </svg>
      </button>

      {open && (
        <div className="px-4 pb-4 space-y-3">
          {/* Pure Cross-Browser Dual Range Slider (Chrome, Safari, Firefox, Samsung Internet) */}
          <div dir="ltr" className="relative h-[36px] flex items-center select-none">
            {/* Background Pill Rail */}
            <div className="absolute inset-x-0 h-[32px] rounded-full bg-[#F1F1FB]" />

            {/* Active White Track */}
            <div
              className="absolute h-[20px] rounded-full bg-white shadow-[0_2px_8px_rgba(41,42,51,0.08)]"
              style={{
                left: `${minPct}%`,
                width: `${Math.max(0, maxPct - minPct)}%`,
              }}
            />

            {/* Min Range Input */}
            <input
              type="range"
              aria-label="حداقل قیمت"
              min={0}
              max={safeMaxBound}
              step={STEP}
              value={safeMin}
              onChange={handleMinChange}
              className="dual-range-input absolute inset-0 w-full h-full m-0 appearance-none bg-transparent pointer-events-none z-20"
            />

            {/* Max Range Input */}
            <input
              type="range"
              aria-label="حداکثر قیمت"
              min={0}
              max={safeMaxBound}
              step={STEP}
              value={safeMax}
              onChange={handleMaxChange}
              className="dual-range-input absolute inset-0 w-full h-full m-0 appearance-none bg-transparent pointer-events-none z-30"
            />
          </div>

          <div className="divide-y divide-[#E6E7EF] text-[13px]">
            <div className="py-2 flex items-center justify-between">
              <span className="text-[12px] text-[#6F7285]">از</span>
              <span className="font-[600] text-[#292A33]">
                {formatPrice(safeMin)}{" "}
                <span className="text-[11px] font-[400] text-[#6F7285]">تومان</span>
              </span>
            </div>
            <div className="py-2 flex items-center justify-between">
              <span className="text-[12px] text-[#6F7285]">تا</span>
              <span className="font-[600] text-[#292A33]">
                {formatPrice(safeMax)}{" "}
                <span className="text-[11px] font-[400] text-[#6F7285]">تومان</span>
              </span>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default PriceRangeSlider;
