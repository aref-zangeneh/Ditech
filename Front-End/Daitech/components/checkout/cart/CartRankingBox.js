"use client";

import React from "react";
import Image from "next/image";
import coinIcon from "../../../public/images/icon/coin.svg";
import bronzeBadgeIcon from "../../../public/images/icon/badges/badge-third.svg";
import { formatPrice } from "@/lib/formatPrice";

function resolveTierBadgeStyle(tierName = "") {
  const name = String(tierName || "");
  if (name.includes("طلا")) {
    return {
      bg: "#FFF7E6",
      color: "#D97706",
      badge: "/images/profile/tier-gold.svg",
    };
  }
  if (name.includes("پلاتین")) {
    return {
      bg: "#F5EEFF",
      color: "#8B5CF6",
      badge: "/images/profile/tier-platinum.svg",
    };
  }
  if (name.includes("نقره")) {
    return {
      bg: "#F1F1FB",
      color: "#64748B",
      badge: "/images/profile/tier-silver.svg",
    };
  }
  if (name.includes("برنز")) {
    return {
      bg: "#FFF1EB",
      color: "#DD7E4B",
      badge: "/images/profile/tier-bronze.svg",
    };
  }
  return {
    bg: "#F4F5FA",
    color: "#6F7285",
    badge: "/images/profile/tier-normal.svg",
  };
}

/**
 * Customer Club / Loyalty Card matching Figma 796:9936 (Desktop) & 1040:13350 (Mobile).
 */
export default function CartRankingBox({
  tierName = "عضو عادی",
  pointsBalance = 0,
  estimatedPoints = 0,
  tierDiscount = 0,
}) {
  const tierStyle = resolveTierBadgeStyle(tierName);
  return (
    <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-[22px] sm:p-[25px] flex flex-col gap-[20px] yekanImp">
      {/* Row 1: سطح شما — Figma 796:9938 */}
      <div className="flex items-center justify-between gap-[10px] w-full">
        <span className="text-[13px] font-[400] text-[#292A33]">سطح شما</span>
        <span
          className="h-[30px] px-[8px] py-[5px] rounded-full inline-flex items-center gap-[7px] shrink-0"
          style={{ backgroundColor: tierStyle.bg }}
        >
          <img
            src={tierStyle.badge}
            alt=""
            width={19}
            height={21}
            className="w-[19px] h-[21px] shrink-0 object-contain"
          />
          <span
            className="text-[11px] font-[400] leading-[20px] whitespace-nowrap"
            style={{ color: tierStyle.color }}
          >
            {tierName}
          </span>
        </span>
      </div>

      <div className="w-full h-[1px] bg-[#E3E6F8]" aria-hidden="true" />

      {/* Row 2: امتیاز شما — Figma 796:9949 */}
      <div className="flex items-center justify-between gap-[10px] w-full">
        <span className="text-[13px] font-[400] text-[#292A33]">
          امتیاز شما
        </span>
        <div className="inline-flex items-center gap-[8px] shrink-0">
          <div className="inline-flex items-baseline gap-[3px] text-[#292A33] whitespace-nowrap">
            <span className="text-[16px] font-[600] leading-none">
              {formatPrice(pointsBalance)}
            </span>
            <span className="text-[13px] font-[400]">امتیاز</span>
          </div>
          <Image
            src={coinIcon}
            alt=""
            width={20}
            height={20}
            className="w-[20px] h-[20px] shrink-0"
          />
        </div>
      </div>

      <div className="w-full h-[1px] bg-[#E3E6F8]" aria-hidden="true" />

      {/* Row 3: امتیاز شما از این خرید — Figma 796:9960 */}
      <div className="flex items-center justify-between gap-[10px] w-full">
        <span className="text-[13px] font-[400] text-[#292A33]">
          امتیاز شما از این خرید
        </span>
        <div className="inline-flex items-center gap-[8px] shrink-0">
          <div className="inline-flex items-baseline gap-[3px] text-[#292A33] whitespace-nowrap">
            <span className="text-[16px] font-[600] leading-none">
              {formatPrice(estimatedPoints)}
            </span>
            <span className="text-[13px] font-[400]">امتیاز</span>
          </div>
          <Image
            src={coinIcon}
            alt=""
            width={20}
            height={20}
            className="w-[20px] h-[20px] shrink-0"
          />
        </div>
      </div>

      <div className="w-full h-[1px] bg-[#E3E6F8]" aria-hidden="true" />

      {/* Row 4: تخفیف بر اساس رتبه — Figma 796:9971 */}
      <div className="flex items-center justify-between gap-[10px] w-full">
        <span className="text-[13px] font-[400] text-[#292A33]">
          تخفیف بر اساس رتبه
        </span>
        <div className="inline-flex items-baseline gap-[3px] text-[#292A33] whitespace-nowrap shrink-0">
          <span className="text-[16px] font-[600] leading-none">
            {formatPrice(tierDiscount)}
          </span>
          <span className="text-[13px] font-[400]">تومان</span>
        </div>
      </div>
    </div>
  );
}
