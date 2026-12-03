"use client";

import React, { useEffect, useState } from "react";
import Link from "next/link";
import Image from "next/image";
import clock from "../../public/images/icon/clock.svg";
import resize from "../../public/images/icon/resize.svg";
import maximize from "../../public/images/icon/maximize.svg";
import lamp from "../../public/images/icon/lamp.svg";
import colors from "../../public/images/icon/hugeicons_colors.svg";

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

  const pad = (n) => String(n).padStart(2, "0");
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
    setCountdown(formatCountdown(offer.endDateUtc));
    const interval = setInterval(() => {
      setCountdown(formatCountdown(offer.endDateUtc));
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
      className="group block w-full bg-white border border-[#E6E7EF] hover:border-[#F57313] rounded-[18px] p-5 lg:p-6 shadow-[0_4px_14px_rgba(241,241,251,0.9)] hover:shadow-md transition-all yekanImp"
    >
      <div className="flex flex-col gap-5">
        {/* Top Row: Image + Badge + Countdown/Info/Price */}
        <div className="flex flex-col sm:flex-row gap-4 items-center sm:items-stretch">
          {/* Product Image + Orange Discount Badge (Figma) */}
          <div className="relative w-full sm:w-[190px] h-[180px] sm:h-[195px] bg-[#F9F9FD] rounded-[14px] flex items-center justify-center p-3 shrink-0">
            {offer.offPercent > 0 && (
              <div className="absolute top-2.5 right-2.5 bg-[#F57313] text-white rounded-[10px] w-[46px] h-[46px] flex flex-col items-center justify-center faNumImp shadow-xs">
                <span className="text-[14px] font-bold leading-none">
                  {offer.offPercent}%
                </span>
                <span className="text-[10px] font-light mt-0.5">تخفیف</span>
              </div>
            )}
            <img
              src={offer.image || "/images/blog1.png"}
              alt={offer.title}
              className="max-h-[155px] w-auto object-contain group-hover:scale-105 transition-transform duration-300"
            />
          </div>

          {/* Info Column */}
          <div className="flex flex-col justify-between gap-3 flex-1 w-full min-w-0">
            {/* Live Countdown Bar */}
            <div className="w-full h-[34px] bg-[#FFF3EB] rounded-[8px] px-3 flex justify-center items-center gap-2">
              <Image src={clock} alt="clock" width={16} height={16} />
              <span
                dir="ltr"
                className="text-[15px] lg:text-[16px] font-[700] text-[#F57313] tracking-wider faNum"
              >
                {countdown || offer.festivalName || "تخفیف شگفت‌انگیز"}
              </span>
            </div>

            {/* Category Pills */}
            <div className="flex flex-wrap gap-2">
              {(offer.categories || []).map((cat, i) => (
                <span
                  key={i}
                  className="bg-[#F1F1FB] rounded-full py-1 px-2.5 text-[11px] text-[#6F7285]"
                >
                  {cat}
                </span>
              ))}
            </div>

            {/* Product Title */}
            <h3 className="text-[14px] font-[500] text-[#292A33] group-hover:text-[#F57313] transition-colors line-clamp-2 min-h-[42px] leading-6">
              {offer.title}
            </h3>

            {/* Price Row */}
            <div className="flex items-center justify-end gap-2.5 flex-wrap pt-1 faNum">
              {hasDiscount && (
                <span className="text-[13px] text-[#6F7285] line-through">
                  {oldPrice.toLocaleString()}
                </span>
              )}
              {hasDiscount && (
                <span className="border-r border-[#E6E7EF] h-[14px]" />
              )}
              <div className="flex items-baseline gap-1 text-[#F57313]">
                <span className="text-[20px] lg:text-[22px] font-[700]">
                  {price.toLocaleString()}
                </span>
                <span className="text-[11px] font-[400]">تومان</span>
              </div>
            </div>
          </div>
        </div>

        {/* Divider */}
        <div className="border-t border-[#E6E7EF]" />

        {/* Bottom 4 Key Specifications Row (Figma) */}
        <div className="grid grid-cols-2 sm:grid-cols-4 divide-x divide-x-reverse divide-[#E6E7EF]/70 gap-y-3">
          {specs.map((spec, idx) => (
            <div
              key={idx}
              className="flex flex-col items-center text-center gap-1 px-2 min-w-0"
            >
              <Image
                src={SPEC_ICONS[idx % SPEC_ICONS.length]}
                alt={spec.name}
                width={18}
                height={18}
              />
              <span className="text-[10px] text-[#6F7285] truncate max-w-full">
                {spec.name}
              </span>
              <span className="text-[12px] font-[500] text-[#292A33] truncate max-w-full faNum">
                {spec.value}
              </span>
            </div>
          ))}
        </div>
      </div>
    </Link>
  );
};

export default DiscountCard;
