"use client";

import React from "react";
import Link from "next/link";
import { formatPrice } from "@/lib/formatPrice";

const FALLBACK_IMAGE = "/images/portable-projector.png";

/**
 * Cross-sell upsell block matching Figma 796:9977:
 * Floating heading ("با افزودن یکی از این کالاها، ۵٪ تخفیف بیشتر بگیر!")
 * followed by up to 3 compact bordered white product cards with peach "+" buttons.
 */
export default function CartUpsellSuggestions({
  upsells = [],
  onQuickAdd,
  busy = false,
}) {
  if (!Array.isArray(upsells) || upsells.length === 0) return null;

  return (
    <div className="flex flex-col gap-[20px] w-full yekanImp">
      <p className="text-[13px] font-[400] text-[#292A33] text-right leading-[24px]">
        با افزودن یکی از این کالاها،{" "}
        <span className="text-[16px] font-[600]">۵٪ تخفیف بیشتر</span> بگیر!
      </p>

      <div className="flex flex-col gap-[10px] w-full">
        {upsells.slice(0, 3).map((u) => {
          const imgSrc =
            u?.image && typeof u.image === "string" && u.image.trim()
              ? u.image.trim()
              : FALLBACK_IMAGE;

          return (
            <div
              key={u.id}
              className="bg-white border border-[#E6E7EF] hover:border-[#F57313]/50 rounded-[10px] px-[14px] py-[13px] flex items-center gap-[10px] transition-colors w-full"
            >
              {/* Right: 40x40 Product Thumbnail */}
              <Link
                href={`/store/${u.id}`}
                className="w-[40px] h-[40px] shrink-0 flex items-center justify-center rounded-[6px] overflow-hidden"
              >
                <img
                  src={imgSrc}
                  alt={u.title}
                  onError={(e) => {
                    e.currentTarget.src = FALLBACK_IMAGE;
                  }}
                  className="max-w-full max-h-full w-auto h-auto object-contain"
                />
              </Link>

              {/* Center: Title + Gray Price */}
              <div className="flex-1 min-w-0 flex flex-col items-start gap-[4px] text-right">
                <Link
                  href={`/store/${u.id}`}
                  className="w-full text-[11px] font-[400] leading-[20px] text-[#292A33] hover:text-[#F57313] truncate block transition-colors"
                >
                  {u.title}
                </Link>
                <div className="inline-flex items-baseline gap-[3px] text-[#6F7285] text-[11px] font-[400] leading-[20px] whitespace-nowrap">
                  <span>{formatPrice(u.price || 0)}</span>
                  <span>تومان</span>
                </div>
              </div>

              {/* Left: 36x36 Peach Quick-Add "+" Button */}
              <button
                type="button"
                disabled={busy}
                onClick={() => onQuickAdd?.(u)}
                title="افزودن به سبد خرید"
                aria-label={`افزودن ${u.title} به سبد خرید`}
                className="w-[36px] h-[36px] rounded-[8px] bg-[#FFF3EB] hover:bg-[#F57313] text-[#F57313] hover:text-white flex items-center justify-center shrink-0 transition-colors cursor-pointer disabled:opacity-45"
              >
                <svg
                  width="22"
                  height="22"
                  viewBox="0 0 24 24"
                  fill="none"
                  xmlns="http://www.w3.org/2000/svg"
                  aria-hidden="true"
                >
                  <path
                    d="M12 5.36719V18.6328M5.36719 12H18.6328"
                    stroke="currentColor"
                    strokeWidth="1.6"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                  />
                </svg>
              </button>
            </div>
          );
        })}
      </div>
    </div>
  );
}
