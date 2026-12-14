"use client";

import React, { useState, useEffect } from "react";
import Image from "next/image";
import Link from "next/link";
import { useRouter } from "next/navigation";
import starIcon from "../../public/images/icon/star.svg";
import { formatPrice } from "@/lib/formatPrice";

const FALLBACK_IMAGE = "/images/portable-projector.png";
const COMPARE_STORAGE_KEY = "daitech_compare_ids";

function StopwatchIcon() {
  return (
    <svg
      width="17"
      height="17"
      viewBox="0 0 24 24"
      fill="none"
      className="shrink-0"
      aria-hidden="true"
    >
      <circle cx="12" cy="13" r="8" stroke="#F57313" strokeWidth="1.7" />
      <path
        d="M12 9.5V13L14.5 14.5M9.5 2.5H14.5M12 2.5V5"
        stroke="#F57313"
        strokeWidth="1.7"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function CompareIcon() {
  return (
    <svg
      width="15"
      height="15"
      viewBox="0 0 24 24"
      fill="none"
      className="shrink-0"
      aria-hidden="true"
    >
      <path
        d="M7 16V4M7 4L3.5 7.5M7 4L10.5 7.5M17 8V20M17 20L13.5 16.5M17 20L20.5 16.5"
        stroke="currentColor"
        strokeWidth="1.8"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

export default function ProductCard({
  id,
  image,
  title,
  price,
  off,
  offPercent,
  point,
  isOutOfStock,
  callForPrice,
  availableForPreOrder,
  availabilityStatus,
  availabilityLabel,
  isBundle,
}) {
  const router = useRouter();
  const initialImg =
    typeof image === "string" && image.trim() ? image.trim() : FALLBACK_IMAGE;
  const [imgSrc, setImgSrc] = useState(initialImg);

  useEffect(() => {
    setImgSrc(initialImg);
  }, [initialImg]);

  const productHref = id ? `/store/${id}` : "/store";
  const rating = Number(point);
  const showRating = Number.isFinite(rating) && rating > 0;

  // Resolve availability status matching Figma 1442:7335 (درحال تامین), 1442:7351 (به‌زودی), 1442:7367 (ناموجود)
  const resolvedStatus =
    availabilityStatus ||
    (availableForPreOrder
      ? "coming_soon"
      : isOutOfStock
      ? "out_of_stock"
      : "in_stock");

  const isUnavailable =
    resolvedStatus === "out_of_stock" ||
    resolvedStatus === "sourcing" ||
    resolvedStatus === "coming_soon";

  const hasDiscount =
    !isUnavailable &&
    !callForPrice &&
    Number(off) > 0 &&
    Number(price) > Number(off);

  const computedOffPercent =
    Number(offPercent) > 0
      ? Math.round(Number(offPercent))
      : hasDiscount
      ? Math.round(((Number(price) - Number(off)) / Number(price)) * 100)
      : 0;

  const handleQuickCompare = (e) => {
    e.preventDefault();
    e.stopPropagation();
    if (!id) return;
    let existing = [];
    try {
      const parsed = JSON.parse(
        window.localStorage.getItem(COMPARE_STORAGE_KEY) || "[]"
      );
      if (Array.isArray(parsed)) {
        existing = parsed
          .map((x) => Number(x))
          .filter((n) => Number.isInteger(n) && n > 0);
      }
    } catch {
      existing = [];
    }
    const numId = Number(id);
    const next = existing.includes(numId)
      ? existing
      : [...existing, numId].slice(-4);
    try {
      window.localStorage.setItem(COMPARE_STORAGE_KEY, JSON.stringify(next));
    } catch {
      // ignore storage errors
    }
    router.push(`/compare?ids=${next.join(",")}`);
  };

  return (
    <Link
      href={productHref}
      aria-label={title || "محصول دای‌تک"}
      className="group relative flex flex-col justify-between w-full h-[296px] sm:h-[360px] bg-white border border-[#E6E7EF] hover:border-[#D7D9E8] hover:shadow-[0px_6px_0px_#F1F1FB] rounded-[14px] sm:rounded-[18px] transition-all duration-300 overflow-hidden yekanImp"
    >
      {/* Top-Right Discount Badge (Figma 457:1103 / 1442:7298) */}
      {hasDiscount && computedOffPercent > 0 && (
        <div className="absolute right-[10px] top-[10px] sm:right-[14px] sm:top-[14px] z-20 w-[38px] h-[38px] sm:w-[46px] sm:h-[46px] rounded-[8px] bg-[#F57313] text-white flex flex-col items-center justify-center leading-none pointer-events-none shadow-xs">
          <span className="text-[12px] sm:text-[15px] font-[600]">
            {computedOffPercent.toLocaleString("fa-IR")}٪
          </span>
          <span className="text-[8px] sm:text-[10px] font-[400] mt-[2px]">تخفیف</span>
        </div>
      )}

      {/* Bundle Tag Badge */}
      {isBundle && (
        <div className="absolute left-[10px] top-[10px] sm:left-[14px] sm:top-[14px] z-20 bg-[#FFF3EB] border border-[#F57313]/30 text-[#F57313] text-[10px] sm:text-[11px] font-[600] px-2.5 py-1 rounded-full pointer-events-none">
          باندل ویژه
        </div>
      )}

      {/* Top-Left Rating Badge (Figma 457:1082 — revealed on hover on desktop) */}
      {showRating && !isBundle && (
        <div className="absolute left-[10px] top-[10px] sm:left-[14px] sm:top-[14px] z-20 flex items-center gap-[3px] bg-[#F1F1FB] px-[6px] py-[3px] sm:px-[7px] sm:py-[4px] rounded-full sm:opacity-0 sm:group-hover:opacity-100 transition-opacity duration-200 pointer-events-none">
          <span className="text-[#292A33] text-[10px] sm:text-[12px] leading-none pt-[1px]">
            {rating.toLocaleString("fa-IR", {
              minimumFractionDigits: 1,
              maximumFractionDigits: 1,
            })}
          </span>
          <Image
            src={starIcon}
            alt="امتیاز"
            width={13}
            height={13}
            className="w-[11px] h-[11px] sm:w-[13px] sm:h-[13px]"
          />
        </div>
      )}

      {/* Image Area */}
      <div className="relative z-0 w-full h-[156px] sm:h-[224px] flex items-center justify-center p-3 sm:p-5 shrink-0 overflow-hidden">
        <img
          src={imgSrc}
          alt={title || "محصول دای‌تک"}
          onError={() => {
            if (imgSrc !== FALLBACK_IMAGE) setImgSrc(FALLBACK_IMAGE);
          }}
          className="relative z-0 max-h-[130px] sm:max-h-[185px] max-w-full w-auto h-auto object-contain rounded-[10px] transition-transform duration-300 group-hover:scale-105"
        />

        {/* Quick Compare Trigger (Desktop hover pill — unobtrusive bottom-left of photo area) */}
        {id && (
          <button
            type="button"
            onClick={handleQuickCompare}
            title="مقایسه این محصول"
            aria-label={`افزودن ${title || "محصول"} به مقایسه`}
            className="hidden sm:inline-flex items-center gap-1 absolute left-[12px] bottom-[10px] z-20 h-[28px] px-2.5 rounded-full bg-white/95 border border-[#E6E7EF] text-[#6F7285] hover:text-[#F57313] hover:border-[#F57313] hover:bg-[#FFF3EB] text-[11px] font-[500] opacity-0 group-hover:opacity-100 transition-all duration-200 shadow-xs cursor-pointer"
          >
            <CompareIcon />
            <span>مقایسه</span>
          </button>
        )}
      </div>

      {/* Bottom Info + Hover CTA */}
      <div className="w-full flex-1 border-t border-[#E6E7EF] px-2.5 py-2.5 sm:px-4 sm:py-3 flex flex-col items-center justify-between relative bg-white min-w-0">
        <h3 className="text-[12px] sm:text-[13px] font-[600] text-[#292A33] group-hover:text-[#F57313] text-center line-clamp-2 leading-[19px] sm:leading-[21px] w-full transition-colors">
          {title}
        </h3>

        {/* Price or Availability Status Row (Matches Figma 1442:7219 states) */}
        <div className="w-full flex items-center justify-center min-h-[34px] sm:min-h-[38px] transition-opacity duration-200 sm:group-hover:opacity-0">
          {resolvedStatus === "sourcing" ? (
            <div className="inline-flex items-center justify-center gap-[5px] text-[#292A33]">
              <StopwatchIcon />
              <span className="text-[12px] sm:text-[13px] font-[500]">
                {availabilityLabel || "درحال تامین"}
              </span>
            </div>
          ) : resolvedStatus === "coming_soon" ? (
            <div className="inline-flex items-center justify-center gap-[5px] text-[#292A33]">
              <StopwatchIcon />
              <span className="text-[12px] sm:text-[13px] font-[500]">
                {availabilityLabel || "به‌زودی"}
              </span>
            </div>
          ) : resolvedStatus === "out_of_stock" ? (
            <span className="text-[12px] sm:text-[13px] font-[500] text-[#6F7285]">
              {availabilityLabel || "ناموجود"}
            </span>
          ) : callForPrice || !Number(price) ? (
            <span className="text-[12px] sm:text-[13px] font-[500] text-[#F57313]">
              تماس بگیرید
            </span>
          ) : hasDiscount ? (
            <div className="flex flex-col sm:flex-row items-center justify-center gap-0.5 sm:gap-2 flex-wrap">
              <span className="text-[10px] sm:text-[12px] font-[400] text-[#6F7285] line-through leading-none">
                {formatPrice(price)}
              </span>
              <span className="hidden sm:inline-block w-[1px] h-[13px] bg-[#E6E7EF]" />
              <div className="flex items-baseline gap-[3px] text-[#F57313]">
                <span className="text-[12px] sm:text-[15px] font-[600]">
                  {formatPrice(off)}
                </span>
                <span className="text-[10px] sm:text-[11px] font-[400]">تومان</span>
              </div>
            </div>
          ) : (
            <div className="flex items-baseline justify-center gap-[3px] text-[#F57313]">
              <span className="text-[12px] sm:text-[16px] font-[600]">
                {formatPrice(price)}
              </span>
              <span className="text-[10px] sm:text-[11px] font-[400]">تومان</span>
            </div>
          )}
        </div>

        {/* Desktop Hover CTA Button (Matches Figma 457:1024 / 1442:7275) */}
        <div className="hidden sm:block absolute inset-x-4 bottom-3 opacity-0 translate-y-2 group-hover:opacity-100 group-hover:translate-y-0 transition-all duration-200 pointer-events-none">
          <div className="w-full h-[40px] bg-[#F57313] rounded-[10px] flex items-center justify-center">
            <span className="text-[13px] font-[500] text-white">
              {isUnavailable ? "مشاهده محصول" : "مشاهده و خرید"}
            </span>
          </div>
        </div>
      </div>
    </Link>
  );
}
