"use client";

import React, { useEffect, useState } from "react";
import Link from "next/link";
import Image from "next/image";
import clock from "../../public/images/icon/clock.svg";
import resize from "../../public/images/icon/resize.svg";
import maximize from "../../public/images/icon/maximize.svg";
import lamp from "../../public/images/icon/lamp.svg";
import colors from "../../public/images/icon/hugeicons_colors.svg";
import { formatPrice, toPersianDigits } from "@/lib/formatPrice";

const SPEC_ICONS = [resize, maximize, lamp, colors];

function formatCountdown(endDateUtc) {
  if (!endDateUtc) return null;
  const diff = new Date(endDateUtc).getTime() - Date.now();
  if (diff <= 0) return "۰۰:۰۰:۰۰:۰۰";

  const totalSeconds = Math.floor(diff / 1000);
  const days = Math.floor(totalSeconds / 86400);
  const hours = Math.floor((totalSeconds % 86400) / 3600);
  const minutes = Math.floor((totalSeconds % 3600) / 60);
  const seconds = totalSeconds % 60;

  const pad = (n) => toPersianDigits(String(n).padStart(2, "0"));
  return `${pad(days)}:${pad(hours)}:${pad(minutes)}:${pad(seconds)}`;
}

const DiscountCard = ({ offer }) => {
  const [countdown, setCountdown] = useState(() =>
    formatCountdown(offer?.endDateUtc)
  );

  useEffect(() => {
    if (!offer?.endDateUtc) {
      setCountdown(null);
      return;
    }
    const tick = () => {
      const formatted = formatCountdown(offer.endDateUtc);
      setCountdown(formatted);
      return formatted === "۰۰:۰۰:۰۰:۰۰";
    };
    if (tick()) return;
    const interval = setInterval(() => {
      if (tick()) clearInterval(interval);
    }, 1000);
    return () => clearInterval(interval);
  }, [offer?.endDateUtc]);

  if (!offer) return null;

  const price = Number(offer.price || 0);
  const oldPrice = Number(offer.oldPrice || 0);
  const hasDiscount = oldPrice > price && price > 0;
  const specs = (offer.specifications || []).slice(0, 4);

  return (
    <Link
      href={`/store/${offer.id}`}
      className="group block w-full bg-white border border-[#E6E7EF] hover:border-[#F57313] rounded-[18px] px-6 py-6 shadow-[0_4px_12px_rgba(241,241,251,0.9)] transition-all yekanImp"
    >
      <div className="flex flex-col gap-5">
        {/* Top Row: Image (Right) + Timer, Tags, Title, Price (Left) — Exact Figma 369:2717 */}
        <div className="flex flex-col sm:flex-row gap-5 items-center sm:items-stretch">
          {/* Product Image + Orange % Badge */}
          <div className="relative w-full sm:w-[170px] h-[165px] flex items-center justify-center shrink-0 overflow-hidden">
            {offer.offPercent > 0 && (
              <div className="absolute top-0 right-0 z-20 bg-[#F57313] text-white rounded-[10px] w-[42px] h-[42px] flex flex-col items-center justify-center faNumImp pointer-events-none">
                <span className="text-[13px] font-bold leading-none">
                  {toPersianDigits(offer.offPercent)}٪
                </span>
                <span className="text-[10px] font-light mt-0.5">تخفیف</span>
              </div>
            )}
            <img
              src={offer.image || "/images/blog1.png"}
              alt={offer.title}
              className="relative z-0 !max-h-[150px] !max-w-[150px] !w-auto !h-auto object-contain rounded-[10px] group-hover:scale-105 transition-transform duration-300"
            />
          </div>

          {/* Info Column */}
          <div className="flex flex-col justify-between gap-2.5 flex-1 w-full min-w-0">
            {/* Compact Countdown Bar */}
            <div className="w-full h-[30px] bg-[#FFF3EB] rounded-[8px] px-3 flex justify-center items-center gap-1.5">
              <Image
                src={clock}
                alt="clock"
                width={15}
                height={15}
                className="!w-[15px] !h-[15px] shrink-0"
              />
              <span
                dir="ltr"
                className="text-[15px] font-[600] text-[#F57313] tracking-wider faNum"
              >
                {countdown || offer.festivalName || "تخفیف شگفت‌انگیز"}
              </span>
            </div>

            {/* Category Pills */}
            <div className="flex flex-wrap gap-1.5">
              {(offer.categories || []).map((cat, i) => (
                <span
                  key={i}
                  className="bg-[#F1F1FB] rounded-full py-1 px-2.5 text-[11px] text-[#6F7285]"
                >
                  {cat}
                </span>
              ))}
            </div>

            {/* Title */}
            <h3 className="text-[13px] font-[600] text-[#292A33] group-hover:text-[#F57313] transition-colors line-clamp-2 min-h-[38px] leading-[20px]">
              {offer.title}
            </h3>

            {/* Price Row */}
            <div className="flex items-center justify-end gap-2.5 flex-wrap faNum">
              {hasDiscount && (
                <span className="text-[13px] text-[#6F7285] line-through">
                  {formatPrice(oldPrice)}
                </span>
              )}
              {hasDiscount && (
                <span className="border-r border-[#E6E7EF] h-[12px]" />
              )}
              <div className="flex items-baseline gap-1 text-[#F57313]">
                <span className="text-[20px] font-[600]">
                  {formatPrice(price)}
                </span>
                <span className="text-[11px] font-[400]">تومان</span>
              </div>
            </div>
          </div>
        </div>

        {/* Thin Divider */}
        <div className="border-t border-[#E6E7EF]" />

        {/* Bottom 4 Specs Row — Exact Figma 20px icons & sleek spacing */}
        <div className="grid grid-cols-2 sm:grid-cols-4 divide-x divide-x-reverse divide-[#E6E7EF]/70 gap-y-2.5">
          {specs.map((spec, idx) => (
            <div
              key={idx}
              className="flex flex-col items-center text-center gap-1 px-2 min-w-0"
            >
              <Image
                src={SPEC_ICONS[idx % SPEC_ICONS.length]}
                alt={spec.name}
                width={20}
                height={20}
                className="!w-[20px] !h-[20px] shrink-0"
              />
              <span className="text-[10px] text-[#6F7285] truncate max-w-full">
                {spec.name}
              </span>
              <span className="text-[12px] font-[500] text-[#292A33] truncate max-w-full">
                {spec.name === "وضعیت انبار" && typeof spec.value === "string" && spec.value.startsWith("موجود")
                  ? "موجود در انبار"
                  : spec.value}
              </span>
            </div>
          ))}
        </div>
      </div>
    </Link>
  );
};

export default DiscountCard;
