"use client";

import React, { useState, useEffect } from "react";
import { useOffersCampaign } from "@/hooks/useCompareAndSearch";
import { toPersianDigits } from "@/lib/formatPrice";

const DEFAULT_COUNTDOWN_SECONDS = 1 * 86400 + 23 * 3600 + 34 * 60 + 1;

function formatTimer(totalSeconds) {
  const safe = Math.max(0, Math.floor(totalSeconds));
  const d = Math.floor(safe / 86400);
  const h = Math.floor((safe % 86400) / 3600);
  const m = Math.floor((safe % 3600) / 60);
  const s = safe % 60;
  return [d, h, m, s]
    .map((n) => toPersianDigits(String(n).padStart(2, "0")))
    .join(":");
}

/**
 * Pixel-perfect "تخفیف‌های شگفت‌انگیز" hero banner with live dynamic countdown timer matching Figma:
 * - Desktop: 381:1469 (full-width h-[161px] orange hero with decorative edges + title + countdown pill)
 * - Mobile:  1001:8598 (full-width h-[125px] orange hero with decorative edges + title + countdown pill)
 */
export default function OffersHeroBanner() {
  const { data: campaign } = useOffersCampaign();
  const [remainingSeconds, setRemainingSeconds] = useState(
    DEFAULT_COUNTDOWN_SECONDS
  );

  useEffect(() => {
    if (!campaign?.expiresAtUtc) return;
    const targetMs = new Date(campaign.expiresAtUtc).getTime();
    if (!Number.isFinite(targetMs)) return;

    const compute = () => {
      const diff = Math.max(0, Math.floor((targetMs - Date.now()) / 1000));
      setRemainingSeconds(diff > 0 ? diff : DEFAULT_COUNTDOWN_SECONDS);
    };
    compute();
    const timer = setInterval(compute, 1000);
    return () => clearInterval(timer);
  }, [campaign?.expiresAtUtc]);

  useEffect(() => {
    if (campaign?.expiresAtUtc) return;
    const timer = setInterval(() => {
      setRemainingSeconds((prev) => (prev > 0 ? prev - 1 : 0));
    }, 1000);
    return () => clearInterval(timer);
  }, [campaign?.expiresAtUtc]);

  const title = campaign?.title || "تخفیف‌های شگفت‌انگیز";

  return (
    <section
      dir="rtl"
      aria-label="بنر تخفیف‌های شگفت‌انگیز"
      className="relative w-full h-[125px] lg:h-[161px] bg-gradient-to-l from-[#F57313] via-[#FA7D1E] to-[#EC6408] overflow-hidden flex items-center justify-center"
    >
      {/* Decorative translucent discount motifs — Figma Group 500 & 501 */}
      <svg
        className="pointer-events-none select-none absolute right-[-20px] lg:right-[6%] top-1/2 -translate-y-1/2 w-[110px] lg:w-[175px] h-auto opacity-[0.14]"
        viewBox="0 0 160 120"
        fill="none"
        aria-hidden="true"
      >
        <rect
          x="14"
          y="18"
          width="84"
          height="84"
          rx="20"
          transform="rotate(-12 14 18)"
          stroke="white"
          strokeWidth="4"
        />
        <circle cx="48" cy="46" r="9" stroke="white" strokeWidth="4" />
        <circle cx="80" cy="74" r="9" stroke="white" strokeWidth="4" />
        <path
          d="M44 78L84 42"
          stroke="white"
          strokeWidth="4"
          strokeLinecap="round"
        />
      </svg>

      <svg
        className="pointer-events-none select-none absolute left-[-20px] lg:left-[6%] top-1/2 -translate-y-1/2 w-[110px] lg:w-[175px] h-auto opacity-[0.14]"
        viewBox="0 0 160 120"
        fill="none"
        aria-hidden="true"
      >
        <rect
          x="48"
          y="16"
          width="84"
          height="84"
          rx="20"
          transform="rotate(12 48 16)"
          stroke="white"
          strokeWidth="4"
        />
        <circle cx="76" cy="48" r="9" stroke="white" strokeWidth="4" />
        <circle cx="106" cy="76" r="9" stroke="white" strokeWidth="4" />
        <path
          d="M72 78L110 44"
          stroke="white"
          strokeWidth="4"
          strokeLinecap="round"
        />
      </svg>

      {/* Center Content — Figma Frame 555 */}
      <div className="relative z-10 flex flex-col items-center justify-center gap-[10px] lg:gap-[12px] px-[16px] text-center">
        <h1 className="text-[20px] lg:text-[26px] font-[700] text-white leading-[1.3]">
          {title}
        </h1>

        <div
          aria-label="زمان باقی‌مانده کمپین تخفیف"
          className="inline-flex items-center justify-center gap-[8px] h-[34px] px-[14px] rounded-[10px] bg-white/18 backdrop-blur-sm border border-white/25 text-white"
        >
          <span
            dir="ltr"
            suppressHydrationWarning
            className="text-[14px] font-[700] tracking-[0.04em] tabular-nums faNum"
          >
            {formatTimer(remainingSeconds)}
          </span>
          <svg
            width="18"
            height="18"
            viewBox="0 0 24 24"
            fill="none"
            className="shrink-0"
            aria-hidden="true"
          >
            <circle cx="12" cy="12" r="9.5" fill="white" fillOpacity="0.92" />
            <path
              d="M12 7.5V12.5L15.2 14.2"
              stroke="#F57313"
              strokeWidth="2"
              strokeLinecap="round"
              strokeLinejoin="round"
            />
          </svg>
        </div>
      </div>
    </section>
  );
}
