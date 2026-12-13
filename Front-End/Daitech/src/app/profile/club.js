"use client";

import React from "react";
import {
  CLUB_TIERS,
  resolveClubProgress,
  toPersianDigits,
} from "../../../components/profile/profileDemoData";

function CircleArrowUpDouble() {
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <circle cx="12" cy="12" r="9.25" stroke="#6F7285" strokeWidth="1.5" />
      <path d="M8.75 11.75L12 8.5L15.25 11.75" stroke="#6F7285" strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" />
      <path d="M8.75 15.25L12 12L15.25 15.25" stroke="#6F7285" strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  );
}

function GoldCoinSmall() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <circle cx="12" cy="12" r="10" fill="#FFD43B" />
      <circle cx="12" cy="12" r="7.5" stroke="#F59F00" strokeWidth="1.4" />
      <path d="M12 8.2L15 12L12 15.8L9 12L12 8.2Z" fill="#FFF3BF" stroke="#F08C00" strokeWidth="1.1" />
    </svg>
  );
}

function OrangeCheckTiny() {
  return (
    <svg width="16" height="16" viewBox="0 0 16 16" fill="none" className="shrink-0 mt-[2px]" aria-hidden="true">
      <circle cx="8" cy="8" r="7" fill="#FFF3EB" stroke="#F57313" strokeWidth="1.2" />
      <path d="M5.2 8.1L7.1 10L10.8 6.2" stroke="#F57313" strokeWidth="1.4" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  );
}

function TierCard({ tier, stretch = false }) {
  return (
    <div
      className={`bg-white border border-[#E6E7EF] rounded-[16px] p-[20px] flex flex-col sm:flex-row items-stretch sm:items-start gap-[18px] w-full ${
        stretch ? "lg:flex-1" : ""
      }`}
    >
      {/* Right Side: Tier Badge + Title + Min Points */}
      <div className="flex items-center gap-[10px] sm:w-[134px] shrink-0">
        <img
          src={tier.badge}
          alt={tier.name}
          className="w-[32px] h-[32px] object-contain shrink-0"
        />
        <div className="flex flex-col items-start">
          <span
            className="text-[11px] font-[400] leading-[20px] whitespace-nowrap"
            style={{ color: tier.color }}
          >
            {tier.name}
          </span>
          <div className="inline-flex items-baseline gap-[3px] text-[#292A33]">
            <span className="text-[24px] font-[600] leading-none">
              {toPersianDigits(tier.minPoints)}
            </span>
            <span className="text-[11px] font-[400] leading-[20px]">امتیاز</span>
          </div>
        </div>
      </div>

      {/* Dashed Vertical Divider on Desktop / Horizontal on Mobile */}
      <div className="w-full h-px sm:w-px sm:h-auto sm:self-stretch border-t sm:border-t-0 sm:border-r border-dashed border-[#E3E6F8] shrink-0" />

      {/* Left Side: Perks Checklist */}
      <div className="flex-1 min-w-0 flex flex-col gap-[12px]">
        {tier.perks.map((perk) => (
          <div key={perk} className="flex items-start gap-[8px] w-full">
            <OrangeCheckTiny />
            <p className="text-[11px] font-[400] leading-[20px] text-[#6F7285] text-right flex-1">
              {perk}
            </p>
          </div>
        ))}
      </div>
    </div>
  );
}

const CustomerClub = ({ points = 23, clubData = null }) => {
  const fallbackProgress = resolveClubProgress(points);
  const tiersList =
    Array.isArray(clubData?.tiers) && clubData.tiers.length > 0
      ? clubData.tiers.map((t, idx) => ({
          ...t,
          key: t.id || `tier-${idx}`,
          pillBg: t.pillBg || "#FFF1EB",
        }))
      : CLUB_TIERS;

  const progress = clubData?.currentTier
    ? {
        currentTier: {
          ...clubData.currentTier,
          heroBadge:
            clubData.currentTier.heroBadge ||
            clubData.currentTier.badge ||
            "/images/profile/tier-bronze.svg",
        },
        nextTier: clubData.nextTier
          ? {
              ...clubData.nextTier,
              pillBg: clubData.nextTier.pillBg || "#F1F1FB",
            }
          : null,
        floorPoints: clubData.floorPoints ?? 0,
        targetPoints: clubData.targetPoints ?? 0,
        remaining: clubData.remaining ?? 0,
        progressPct: clubData.progressPercent ?? 0,
      }
    : fallbackProgress;

  const rightColumnTiers = tiersList.filter((t) => t.column === "right");
  const leftColumnTiers = tiersList.filter((t) => t.column === "left");

  return (
    <div className="w-full flex flex-col gap-[30px] yekanImp" dir="rtl">
      {/* Header + Subtitle — Figma 796:10026 */}
      <div className="flex flex-col gap-[10px] w-full">
        <h1 className="text-[18px] font-[600] text-[#292A33] leading-none">
          باشگاه مشتریان
        </h1>
        <p className="text-[13px] font-[400] text-[#6F7285] leading-relaxed">
          با هر خرید امتیاز بگیر و با رسیدن به سطوح بالاتر، از مزایایی مثل ارسال رایگان و تخفیف پلکانی لذت ببر!
        </p>
      </div>

      {/* Current Tier & Progress Card — Exact Figma 795:6849 */}
      <div className="bg-white border border-[#E6E7EF] rounded-[16px] p-[20px] flex flex-col md:flex-row items-stretch md:items-center gap-[20px] w-full">
        {/* Right Emblem Column */}
        <div className="flex md:flex-col items-center justify-center gap-[8px] md:gap-[6px] shrink-0 md:px-2">
          <img
            src={progress.currentTier.heroBadge}
            alt={progress.currentTier.name}
            className="w-[56px] h-[56px] object-contain"
          />
          <span className="text-[11px] font-[400] leading-[20px] text-[#6F7285] whitespace-nowrap">
            {progress.currentTier.name}
          </span>
        </div>

        {/* Vertical Divider */}
        <div className="hidden md:block w-px self-stretch bg-[#E3E6F8] shrink-0" />
        <div className="md:hidden w-full h-px bg-[#E3E6F8]" />

        {/* Left Progress Area */}
        <div className="flex-1 min-w-0 flex flex-col gap-[14px]">
          <div className="flex flex-wrap items-center justify-between gap-[12px] w-full">
            <div className="flex flex-col items-start">
              <span className="text-[11px] font-[400] leading-[20px] text-[#6F7285]">
                امتیاز شما
              </span>
              <div className="inline-flex items-baseline gap-[4px] text-[#292A33]">
                <span className="text-[24px] font-[600] leading-none">
                  {toPersianDigits(points)}
                </span>
                <span className="text-[11px] font-[400] leading-[20px]">
                  امتیاز
                </span>
              </div>
            </div>

            {progress.nextTier ? (
              <div className="inline-flex items-center gap-[8px] text-[#6F7285]">
                <CircleArrowUpDouble />
                <span className="text-[11px] font-[400] leading-[20px]">
                  فاصله شما تا سطح بعدی: {toPersianDigits(progress.remaining)} امتیاز
                </span>
              </div>
            ) : (
              <span className="text-[12px] font-[500] text-[#14C753]">
                شما به بالاترین سطح باشگاه مشتریان رسیده‌اید!
              </span>
            )}
          </div>

          {/* Horizontal Progress Stepper — Exact Figma 795:7610 */}
          <div className="flex flex-wrap sm:flex-nowrap items-center gap-[10px] w-full">
            <div className="inline-flex items-baseline gap-[3px] text-[#6F7285] shrink-0">
              <span className="text-[16px] font-[600] leading-none">
                {toPersianDigits(progress.floorPoints)}
              </span>
              <span className="text-[11px]">امتیاز</span>
            </div>

            {/* Track with Floating Gold Coin Pill */}
            <div className="flex-1 min-w-[140px] flex items-center gap-[6px]">
              <div
                className="h-[3px] rounded-full bg-[#F57313] transition-all"
                style={{ width: `${Math.max(12, progress.progressPct)}%` }}
              />

              <div className="bg-white border border-[#E6E7EF] shadow-xs h-[35px] px-[10px] rounded-full inline-flex items-center gap-[6px] shrink-0">
                <GoldCoinSmall />
                <span className="text-[15px] font-[600] text-[#292A33] leading-none">
                  {toPersianDigits(points)}
                </span>
                <span className="text-[11px] text-[#292A33]">امتیاز</span>
              </div>

              <div className="flex-1 h-[3px] rounded-full bg-[#E3E6F8]" />
            </div>

            <div className="inline-flex items-baseline gap-[3px] text-[#6F7285] shrink-0">
              <span className="text-[16px] font-[600] leading-none">
                {toPersianDigits(progress.targetPoints)}
              </span>
              <span className="text-[11px]">امتیاز</span>
            </div>

            {progress.nextTier && (
              <div
                className="h-[30px] px-[8px] rounded-full inline-flex items-center gap-[6px] shrink-0"
                style={{ backgroundColor: progress.nextTier.pillBg }}
              >
                <img
                  src={progress.nextTier.badge}
                  alt={progress.nextTier.name}
                  className="w-[18px] h-[19px] object-contain"
                />
                <span
                  className="text-[11px] font-[400] whitespace-nowrap"
                  style={{ color: progress.nextTier.color }}
                >
                  {progress.nextTier.name}
                </span>
              </div>
            )}
          </div>
        </div>
      </div>

      {/* Levels Title */}
      <h2 className="text-[18px] font-[600] text-[#292A33] leading-none">
        امتیازات سطوح کاربری
      </h2>

      {/* Exact Figma 2-Column Tiers Grid (Right: 3 tiers, Left: 2 tiers) */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-[20px] items-stretch w-full">
        <div className="flex flex-col gap-[20px] w-full">
          {rightColumnTiers.map((tier) => (
            <TierCard key={tier.key} tier={tier} />
          ))}
        </div>

        <div className="flex flex-col gap-[20px] w-full">
          {leftColumnTiers.map((tier, idx) => (
            <TierCard
              key={tier.key}
              tier={tier}
              stretch={idx === leftColumnTiers.length - 1}
            />
          ))}
        </div>
      </div>
    </div>
  );
};

export default CustomerClub;
