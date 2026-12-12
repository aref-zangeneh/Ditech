"use client";

import React, { useState, useEffect } from "react";
import Link from "next/link";
import Image from "next/image";
import starIcon from "../../public/images/icon/star.svg";

const FALLBACK_IMAGE = "/images/portable-projector.png";

const formatToman = (value) => {
  const num = Number(value);
  if (!Number.isFinite(num) || num <= 0) return "";
  return Math.round(num).toLocaleString("fa-IR");
};

const formatRating = (value) => {
  const num = Number(value);
  if (!Number.isFinite(num) || num <= 0) return null;
  return num.toLocaleString("fa-IR", {
    minimumFractionDigits: 1,
    maximumFractionDigits: 1,
  });
};

const ProductCard = ({ product }) => {
  const initialImg =
    product && typeof product.image === "string" && product.image.trim()
      ? product.image.trim()
      : FALLBACK_IMAGE;

  const [imgSrc, setImgSrc] = useState(initialImg);

  useEffect(() => {
    setImgSrc(initialImg);
  }, [initialImg]);

  if (!product || !product.id) {
    return null;
  }

  const title = product.title || "محصول دای‌تک";
  const origPrice = Number(product.price);
  const offPrice = Number(product.off);
  const effectivePrice = Number(
    product.effectivePrice ?? (offPrice > 0 ? offPrice : origPrice)
  );

  const hasDiscount =
    Number.isFinite(offPrice) &&
    offPrice > 0 &&
    Number.isFinite(origPrice) &&
    origPrice > offPrice;

  const computedPercent = hasDiscount
    ? Math.round(((origPrice - offPrice) / origPrice) * 100)
    : 0;
  const discountPercent =
    hasDiscount && Number(product.offPercent) > 0
      ? Math.round(Number(product.offPercent))
      : computedPercent;

  const ratingLabel = formatRating(product.point);
  const isOutOfStock = Boolean(product.isOutOfStock);
  const callForPrice = Boolean(product.callForPrice);
  const href = `/store/${product.id}`;

  return (
    <Link
      href={href}
      className="group block w-full h-full focus:outline-none focus-visible:ring-2 focus-visible:ring-[#F57313] rounded-[12px] lg:rounded-[18px]"
      aria-label={title}
    >
      {/* Desktop Card (lg+) — Matches Figma 350:2459 */}
      <article className="hidden lg:flex flex-col justify-between items-center w-full h-[360px] bg-white border border-[#E6E7EF] hover:border-[#D7D9E8] hover:shadow-[0px_6px_0px_#F1F1FB] rounded-[18px] transition-all duration-300 relative overflow-hidden">
        {/* Top-Right Discount Badge (Figma 381:160) */}
        {hasDiscount && discountPercent > 0 && !isOutOfStock && (
          <div className="absolute top-[15px] right-[15px] z-20 w-[48px] h-[48px] rounded-[8px] bg-[#F57313] text-white flex flex-col items-center justify-center leading-none select-none shadow-sm pointer-events-none">
            <span className="faNum text-[16px] font-[600]">
              {discountPercent.toLocaleString("fa-IR")}٪
            </span>
            <span className="text-[10px] font-[400] mt-[2px]">تخفیف</span>
          </div>
        )}

        {/* Top-Left Rating Pill (Figma 350:2481 — revealed on hover) */}
        {ratingLabel && (
          <div className="absolute top-[18px] left-[16px] z-20 flex items-center gap-[3px] bg-[#F1F1FB] px-[7px] py-[4px] rounded-full opacity-0 group-hover:opacity-100 transition-opacity duration-200 pointer-events-none">
            <span className="faNum text-[#292A33] text-[12px] font-[400] leading-none pt-[1px]">
              {ratingLabel}
            </span>
            <Image
              src={starIcon}
              alt="امتیاز"
              width={14}
              height={14}
              className="!w-[14px] !h-[14px] shrink-0"
            />
          </div>
        )}

        {/* Product Image Area */}
        <div className="relative z-0 w-full h-[228px] flex items-center justify-center px-5 pt-6 pb-3 shrink-0 overflow-hidden">
          <img
            src={imgSrc}
            alt={title}
            onError={() => {
              if (imgSrc !== FALLBACK_IMAGE) setImgSrc(FALLBACK_IMAGE);
            }}
            className="relative z-0 max-h-[185px] max-w-full w-auto h-auto object-contain rounded-[10px] transition-transform duration-300 group-hover:scale-105"
          />
        </div>

        {/* Bottom Info & Hover CTA */}
        <div className="w-full flex-1 border-t border-[#E6E7EF] px-4 py-3 flex flex-col items-center justify-between relative bg-white">
          <h3 className="text-[13px] font-[600] text-[#292A33] text-center line-clamp-2 w-full leading-[21px]">
            {title}
          </h3>

          {/* Price Row (fades out softly on hover when CTA slides in) */}
          <div className="w-full flex items-center justify-center min-h-[38px] transition-opacity duration-200 group-hover:opacity-0">
            {isOutOfStock ? (
              <span className="text-[13px] font-[500] text-[#6F7285]">
                ناموجود
              </span>
            ) : callForPrice || !Number.isFinite(effectivePrice) || effectivePrice <= 0 ? (
              <span className="text-[13px] font-[500] text-[#F57313]">
                تماس بگیرید
              </span>
            ) : hasDiscount ? (
              <div className="flex items-center justify-center gap-2 flex-wrap">
                <span className="faNum text-[12px] font-[400] text-[#6F7285] line-through">
                  {formatToman(origPrice)}
                </span>
                <span className="w-[1px] h-[14px] bg-[#E6E7EF]" />
                <div className="flex items-baseline gap-[3px]">
                  <span className="faNum text-[15px] font-[600] text-[#F57313]">
                    {formatToman(effectivePrice)}
                  </span>
                  <span className="text-[11px] font-[400] text-[#F57313]">
                    تومان
                  </span>
                </div>
              </div>
            ) : (
              <div className="flex items-baseline justify-center gap-[3px]">
                <span className="faNum text-[16px] font-[600] text-[#F57313]">
                  {formatToman(effectivePrice)}
                </span>
                <span className="text-[11px] font-[400] text-[#F57313]">
                  تومان
                </span>
              </div>
            )}
          </div>

          {/* Hover CTA Button (Figma 350:2479) */}
          <div className="absolute inset-x-4 bottom-3 opacity-0 translate-y-2 group-hover:opacity-100 group-hover:translate-y-0 transition-all duration-250 pointer-events-none">
            <div className="w-full h-[42px] bg-[#F57313] hover:bg-[#e0650a] rounded-[10px] flex items-center justify-center">
              <span className="text-[13px] font-[500] text-white">
                {isOutOfStock ? "مشاهده محصول" : "مشاهده و خرید"}
              </span>
            </div>
          </div>
        </div>
      </article>

      {/* Mobile & Tablet Card (< lg) — Matches Figma 972:8284 */}
      <article className="flex lg:hidden flex-col justify-between items-center w-full h-[271px] bg-white border border-[#E6E7EF] rounded-[12px] relative overflow-hidden">
        {/* Top-Right Discount Badge (Figma 972:8531 — 36x36) */}
        {hasDiscount && discountPercent > 0 && !isOutOfStock && (
          <div className="absolute top-[8px] right-[8px] z-10 w-[36px] h-[36px] rounded-[6px] bg-[#F57313] text-white flex flex-col items-center justify-center leading-none select-none">
            <span className="faNum text-[12px] font-[600]">
              {discountPercent.toLocaleString("fa-IR")}٪
            </span>
            <span className="text-[8px] font-[400] mt-[2px]">تخفیف</span>
          </div>
        )}

        {/* Top-Left Subtle Rating Pill */}
        {ratingLabel && (
          <div className="absolute top-[8px] left-[8px] z-10 flex items-center gap-[2px] bg-[#F1F1FB] px-[5px] py-[2px] rounded-full">
            <span className="faNum text-[#292A33] text-[10px] font-[400] leading-none pt-[1px]">
              {ratingLabel}
            </span>
            <Image
              src={starIcon}
              alt="امتیاز"
              width={11}
              height={11}
              className="!w-[11px] !h-[11px] shrink-0"
            />
          </div>
        )}

        {/* Product Image Area (154px) */}
        <div className="w-full h-[154px] flex items-center justify-center p-3 shrink-0">
          <img
            src={imgSrc}
            alt={title}
            onError={() => {
              if (imgSrc !== FALLBACK_IMAGE) setImgSrc(FALLBACK_IMAGE);
            }}
            className="max-h-[130px] max-w-full w-auto h-auto object-contain rounded-[8px]"
          />
        </div>

        {/* Bottom Info Area (117px) */}
        <div className="w-full flex-1 border-t border-[#E6E7EF] px-2.5 py-2 flex flex-col items-center justify-between">
          <h3 className="text-[11px] font-[600] text-[#292A33] text-center line-clamp-2 leading-[18px] w-full">
            {title}
          </h3>

          <div className="w-full flex flex-col items-center justify-end min-h-[38px]">
            {isOutOfStock ? (
              <span className="text-[12px] font-[500] text-[#6F7285]">
                ناموجود
              </span>
            ) : callForPrice || !Number.isFinite(effectivePrice) || effectivePrice <= 0 ? (
              <span className="text-[12px] font-[500] text-[#F57313]">
                تماس بگیرید
              </span>
            ) : hasDiscount ? (
              <>
                <span className="faNum text-[11px] font-[400] text-[#6F7285] line-through leading-[16px]">
                  {formatToman(origPrice)}
                </span>
                <div className="flex items-baseline justify-center gap-[3px]">
                  <span className="faNum text-[13px] font-[600] text-[#F57313]">
                    {formatToman(effectivePrice)}
                  </span>
                  <span className="text-[10px] font-[400] text-[#F57313]">
                    تومان
                  </span>
                </div>
              </>
            ) : (
              <div className="flex items-baseline justify-center gap-[3px]">
                <span className="faNum text-[13px] font-[600] text-[#F57313]">
                  {formatToman(effectivePrice)}
                </span>
                <span className="text-[10px] font-[400] text-[#F57313]">
                  تومان
                </span>
              </div>
            )}
          </div>
        </div>
      </article>
    </Link>
  );
};

export default ProductCard;
