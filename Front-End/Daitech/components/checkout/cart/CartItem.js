"use client";

import React, { useState, useEffect } from "react";
import Link from "next/link";
import Image from "next/image";
import guarantyIcon from "../../../public/images/icon/guaranty-orange.svg";
import warehouseIcon from "../../../public/images/icon/warehouse.svg";
import { formatPrice } from "@/lib/formatPrice";

const FALLBACK_IMAGE = "/images/portable-projector.png";

function HeartSvg({ filled }) {
  return (
    <svg
      width="18"
      height="18"
      viewBox="0 0 24 24"
      fill={filled ? "#F57313" : "none"}
      stroke={filled ? "#F57313" : "#292A33"}
      strokeWidth="1.7"
      strokeLinecap="round"
      strokeLinejoin="round"
      className="shrink-0 transition-all duration-200"
      aria-hidden="true"
    >
      <path d="M18.2822 13.7949C19.6194 12.4846 20.9746 10.9141 20.9746 8.85889C20.9746 7.54977 20.4546 6.29427 19.5289 5.36858C18.6032 4.4429 17.3477 3.92285 16.0386 3.92285C14.459 3.92285 13.3462 4.37158 12 5.71777C10.6538 4.37158 9.54096 3.92285 7.96143 3.92285C6.65231 3.92285 5.39681 4.4429 4.47112 5.36858C3.54544 6.29427 3.02539 7.54977 3.02539 8.85889C3.02539 10.923 4.37158 12.4936 5.71777 13.7949L12 20.0771L18.2822 13.7949Z" />
    </svg>
  );
}

function TrashSvg({ className = "" }) {
  return (
    <svg
      width="20"
      height="20"
      viewBox="0 0 25 25"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      className={className}
      aria-hidden="true"
    >
      <path
        d="M20 6L19.38 16.025C19.222 18.586 19.143 19.867 18.5 20.788C18.1826 21.2432 17.7739 21.6273 17.3 21.916C16.343 22.5 15.06 22.5 12.494 22.5C9.924 22.5 8.639 22.5 7.68 21.915C7.20589 21.6257 6.79721 21.2409 6.48 20.785C5.838 19.863 5.76 18.58 5.606 16.015L5 6M3.5 6H21.5M16.556 6L15.873 4.592C15.42 3.656 15.193 3.189 14.802 2.897C14.7151 2.83232 14.6232 2.77479 14.527 2.725C14.094 2.5 13.574 2.5 12.535 2.5C11.469 2.5 10.936 2.5 10.495 2.734C10.3975 2.78621 10.3045 2.84642 10.217 2.914C9.822 3.217 9.601 3.702 9.159 4.671L8.553 6"
        stroke="currentColor"
        strokeWidth="1.5"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function PlusSvg() {
  return (
    <svg
      width="20"
      height="20"
      viewBox="0 0 25 25"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      aria-hidden="true"
    >
      <path
        d="M12.5 6.875V18.125M18.125 12.5H6.875"
        stroke="currentColor"
        strokeWidth="1.5"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function MinusSvg() {
  return (
    <svg
      width="18"
      height="18"
      viewBox="0 0 24 24"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      aria-hidden="true"
    >
      <path
        d="M6 12H18"
        stroke="currentColor"
        strokeWidth="1.7"
        strokeLinecap="round"
      />
    </svg>
  );
}

function QuantityControls({
  quantity,
  canIncrement,
  busy,
  onDecrementOrRemove,
  onIncrement,
}) {
  return (
    <div className="inline-flex items-center gap-[8px]" role="group" aria-label="تعداد کالا">
      {/* Rightmost in RTL: Trash (qty=1) or Minus (qty>1) — matches Figma 592:1712 */}
      <button
        type="button"
        disabled={busy}
        onClick={onDecrementOrRemove}
        aria-label={quantity <= 1 ? "حذف از سبد خرید" : "کاهش تعداد"}
        className="w-[37px] h-[37px] rounded-[10px] bg-[#F1F1FB] hover:bg-[#FFF3EB] border border-[#E6E7EF] hover:border-[#F57313]/40 text-[#6F7285] hover:text-[#F57313] flex items-center justify-center transition-colors cursor-pointer disabled:opacity-45 shrink-0"
      >
        {quantity <= 1 ? <TrashSvg /> : <MinusSvg />}
      </button>

      {/* Center: Quantity number — matches Figma 592:1700 */}
      <div className="w-[37px] h-[37px] rounded-[10px] bg-white border border-[#E6E7EF] flex items-center justify-center text-[13px] font-[600] text-[#6F7285] select-none shrink-0">
        {formatPrice(quantity)}
      </div>

      {/* Leftmost in RTL: Plus — matches Figma 592:1698 */}
      <button
        type="button"
        disabled={busy || !canIncrement}
        onClick={onIncrement}
        aria-label="افزایش تعداد"
        className="w-[37px] h-[37px] rounded-[10px] bg-[#F1F1FB] hover:bg-[#FFF3EB] border border-[#E6E7EF] hover:border-[#F57313]/40 text-[#6F7285] hover:text-[#F57313] flex items-center justify-center transition-colors cursor-pointer disabled:opacity-40 shrink-0"
      >
        <PlusSvg />
      </button>
    </div>
  );
}

function PriceBlock({ hasOff, oldLineTotal, lineTotal }) {
  return (
    <div className="flex items-center justify-end gap-[8px] flex-wrap whitespace-nowrap">
      {hasOff && (
        <>
          <span className="text-[13px] font-[400] text-[#6F7285] line-through decoration-[#6F7285]">
            {formatPrice(oldLineTotal)}
          </span>
          <span className="w-[1px] h-[18px] bg-[#E6E7EF] shrink-0" aria-hidden="true" />
        </>
      )}
      <div className="inline-flex items-baseline gap-[3px] text-[#F57313]">
        <span className="text-[16px] font-[600] leading-none">
          {formatPrice(lineTotal)}
        </span>
        <span className="text-[11px] font-[400] leading-[20px]">تومان</span>
      </div>
    </div>
  );
}

/**
 * Single Cart Item Card matching:
 * - Desktop Figma 555:3910 (individual 20px-radius white card, 215x215 image right, info + stepper center, wishlist + price left)
 * - Mobile Figma 1040:13140 (image right + info left, stepper + square heart middle, price bottom-left)
 */
export default function CartItem({
  item,
  isFav = false,
  busy = false,
  wishlistBusy = false,
  onIncrement,
  onDecrementOrRemove,
  onToggleWishlist,
}) {
  const initialImg =
    item?.image && typeof item.image === "string" && item.image.trim()
      ? item.image.trim()
      : FALLBACK_IMAGE;

  const [imgSrc, setImgSrc] = useState(initialImg);

  useEffect(() => {
    setImgSrc(initialImg);
  }, [initialImg]);

  const isGift = Boolean(item?.isGift);
  const quantity = Math.max(1, Number(item.quantity || 1));
  const unitOriginal = Number(item.price || 0);
  const unitEffective = isGift ? 0 : Number(item.effectivePrice ?? unitOriginal);
  const lineTotal = isGift ? 0 : Number(item.lineTotal ?? unitEffective * quantity);
  const oldLineTotal = unitOriginal * quantity;
  const hasOff = !isGift && unitOriginal > unitEffective && oldLineTotal > lineTotal;
  const canIncrement =
    item.stockQuantity !== undefined && item.stockQuantity !== null
      ? Number(item.stockQuantity) > 0 && quantity < Number(item.stockQuantity)
      : true;

  const productHref = `/store/${item.productId}`;
  const warrantyText = item.warrantyTitle || "گارانتی خدمات ۲۴ ماهه دای‌تک";

  if (isGift) {
    return (
      <article
        data-testid="cart-gift-item"
        className="bg-[#FAFDFB] border border-[#BBF7D0] rounded-[20px] p-[16px] md:p-[20px] lg:p-[24px] yekanImp transition-colors"
      >
        <div className="flex flex-col md:flex-row items-stretch md:items-center gap-[16px] md:gap-[20px]">
          {/* Right: Compact Gift Product Image */}
          <Link
            href={productHref}
            className="w-[96px] h-[96px] md:w-[120px] md:h-[120px] shrink-0 self-start md:self-center flex items-center justify-center rounded-[12px] bg-white border border-[#E6E7EF] p-2 overflow-hidden"
          >
            <img
              src={imgSrc}
              alt={item.title}
              onError={() => {
                if (imgSrc !== FALLBACK_IMAGE) setImgSrc(FALLBACK_IMAGE);
              }}
              className="max-w-full max-h-full w-auto h-auto object-contain"
            />
          </Link>

          {/* Center: Gift Badge + Title + Linked Main Product + Quantity */}
          <div className="flex-1 min-w-0 flex flex-col gap-[10px]">
            <div className="flex flex-wrap items-center gap-2">
              <span className="inline-flex items-center gap-1.5 bg-[#FFF3EB] border border-[#F57313]/30 text-[#F57313] px-2.5 py-1 rounded-full text-[11px] font-[600]">
                <img src="/images/icon/gift.svg" alt="" className="w-3.5 h-3.5 shrink-0" />
                <span>هدیه رایگان</span>
              </span>
              <span className="inline-flex items-center bg-[#ECFDF3] border border-[#BBF7D0] text-[#15803D] px-2.5 py-1 rounded-full text-[11px] font-[600]">
                تعداد: {formatPrice(quantity)} عدد
              </span>
            </div>

            <Link
              href={productHref}
              className="text-[14px] font-[600] text-[#292A33] hover:text-[#F57313] leading-[24px] line-clamp-2 transition-colors"
            >
              {item.title}
            </Link>

            {item.giftForTitle && (
              <p className="text-[12px] text-[#6F7285] leading-[20px]">
                هدیه همراه با خرید:{" "}
                <span className="font-[500] text-[#292A33]">{item.giftForTitle}</span>
              </p>
            )}
          </div>

          {/* Left: Crossed-out Original Value + Bold Free Badge */}
          <div className="flex md:flex-col items-center md:items-end justify-between md:justify-center gap-2 shrink-0 pt-2 md:pt-0 border-t md:border-t-0 border-[#E6E7EF]">
            {oldLineTotal > 0 && (
              <span className="text-[12px] font-[400] text-[#6F7285] line-through decoration-[#6F7285] whitespace-nowrap">
                {formatPrice(oldLineTotal)} تومان
              </span>
            )}
            <div className="inline-flex items-center gap-1.5 rounded-[10px] bg-[#ECFDF3] border border-[#BBF7D0] px-3.5 py-2 text-[#15803D] whitespace-nowrap">
              <svg
                width="16"
                height="16"
                viewBox="0 0 24 24"
                fill="none"
                stroke="currentColor"
                strokeWidth="2.4"
                strokeLinecap="round"
                strokeLinejoin="round"
                className="shrink-0"
                aria-hidden="true"
              >
                <path d="M20 6 9 17l-5-5" />
              </svg>
              <span className="text-[14px] font-[700]">رایگان</span>
              <span className="text-[11px] font-[500] text-[#15803D]/80">(بدون هزینه)</span>
            </div>
          </div>
        </div>
      </article>
    );
  }

  return (
    <article className="bg-white border border-[#E6E7EF] rounded-[20px] p-[16px] md:p-[24px] lg:p-[30px] yekanImp transition-colors">
      {/* Desktop & Tablet (md+): 3-zone horizontal layout — Figma 555:3910 */}
      <div className="hidden md:flex items-stretch gap-[20px] min-h-[215px]">
        {/* Right: Clean 215x215 Product Image */}
        <Link
          href={productHref}
          className="w-[175px] h-[175px] lg:w-[215px] lg:h-[215px] shrink-0 self-center flex items-center justify-center rounded-[12px] overflow-hidden"
        >
          <img
            src={imgSrc}
            alt={item.title}
            onError={() => {
              if (imgSrc !== FALLBACK_IMAGE) setImgSrc(FALLBACK_IMAGE);
            }}
            className="max-w-full max-h-full w-auto h-auto object-contain transition-transform duration-300 hover:scale-[1.03]"
          />
        </Link>

        {/* Center: Title, Warranty, Stock, Quantity Stepper */}
        <div className="flex-1 min-w-0 flex flex-col justify-between gap-[18px] py-[2px]">
          <div className="flex flex-col gap-[16px]">
            <Link
              href={productHref}
              className="text-[14px] font-[600] text-[#292A33] hover:text-[#F57313] leading-[24px] line-clamp-2 transition-colors"
            >
              {item.title}
            </Link>

            {item.variantLabel && (
              <span className="bg-[#FFF3EB] text-[#F57313] px-2.5 py-0.5 rounded-full text-[11px] font-[500] w-fit">
                تنوع: {item.variantLabel}
              </span>
            )}

            <div className="flex flex-col gap-[8px]">
              <div className="flex items-center gap-[10px]">
                <Image
                  src={guarantyIcon}
                  alt=""
                  width={20}
                  height={20}
                  className="w-[20px] h-[20px] shrink-0"
                />
                <span className="text-[11px] font-[400] leading-[20px] text-[#292A33]">
                  {warrantyText}
                </span>
              </div>

              <div className="flex items-center gap-[10px]">
                <Image
                  src={warehouseIcon}
                  alt=""
                  width={20}
                  height={20}
                  className="w-[20px] h-[20px] shrink-0"
                />
                <span className="text-[11px] font-[400] leading-[20px] text-[#292A33]">
                  موجود در انبار فروشگاه
                </span>
              </div>
            </div>
          </div>

          <div>
            <QuantityControls
              quantity={quantity}
              canIncrement={canIncrement}
              busy={busy}
              onDecrementOrRemove={onDecrementOrRemove}
              onIncrement={onIncrement}
            />
          </div>
        </div>

        {/* Left: Wishlist Pill (top) + Price Row (bottom) — Figma 931:7055 */}
        <div className="flex flex-col justify-between items-end shrink-0 gap-[20px] py-[2px]">
          <button
            type="button"
            disabled={wishlistBusy}
            onClick={onToggleWishlist}
            aria-pressed={isFav}
            className={`h-[37px] px-[10px] rounded-[10px] border inline-flex items-center gap-[8px] text-[11px] leading-[20px] whitespace-nowrap cursor-pointer transition-colors ${
              isFav
                ? "bg-[#FFF3EB] border-[#F57313] text-[#F57313] font-[500]"
                : "bg-white border-[#E6E7EF] text-[#292A33] hover:border-[#F57313]/60"
            }`}
          >
            <span>{isFav ? "در علاقه‌مندی‌ها" : "اضافه به موردعلاقه"}</span>
            <HeartSvg filled={isFav} />
          </button>

          <PriceBlock
            hasOff={hasOff}
            oldLineTotal={oldLineTotal}
            lineTotal={lineTotal}
          />
        </div>
      </div>

      {/* Mobile (< md): Compact Figma 1040:13140 Layout */}
      <div className="flex flex-col gap-[16px] md:hidden">
        {/* Top Row: Image (Right) + Title & Badges (Left) */}
        <div className="flex items-start gap-[14px]">
          <Link
            href={productHref}
            className="w-[106px] h-[106px] sm:w-[132px] sm:h-[132px] shrink-0 flex items-center justify-center rounded-[12px] overflow-hidden"
          >
            <img
              src={imgSrc}
              alt={item.title}
              onError={() => {
                if (imgSrc !== FALLBACK_IMAGE) setImgSrc(FALLBACK_IMAGE);
              }}
              className="max-w-full max-h-full w-auto h-auto object-contain"
            />
          </Link>

          <div className="flex-1 min-w-0 flex flex-col gap-[10px]">
            <Link
              href={productHref}
              className="text-[13px] sm:text-[14px] font-[600] text-[#292A33] hover:text-[#F57313] leading-[22px] line-clamp-2"
            >
              {item.title}
            </Link>

            {item.variantLabel && (
              <span className="bg-[#FFF3EB] text-[#F57313] px-2 py-0.5 rounded-full text-[10px] font-[500] w-fit">
                تنوع: {item.variantLabel}
              </span>
            )}

            <div className="flex flex-col gap-[6px]">
              <div className="flex items-center gap-[8px]">
                <Image
                  src={guarantyIcon}
                  alt=""
                  width={18}
                  height={18}
                  className="w-[18px] h-[18px] shrink-0"
                />
                <span className="text-[11px] font-[400] leading-[18px] text-[#292A33]">
                  {warrantyText}
                </span>
              </div>
              <div className="flex items-center gap-[8px]">
                <Image
                  src={warehouseIcon}
                  alt=""
                  width={18}
                  height={18}
                  className="w-[18px] h-[18px] shrink-0"
                />
                <span className="text-[11px] font-[400] leading-[18px] text-[#292A33]">
                  موجود در انبار فروشگاه
                </span>
              </div>
            </div>
          </div>
        </div>

        {/* Middle Row: Stepper (Right) + Icon-only Heart Button (Left) */}
        <div className="flex items-center justify-between gap-2">
          <QuantityControls
            quantity={quantity}
            canIncrement={canIncrement}
            busy={busy}
            onDecrementOrRemove={onDecrementOrRemove}
            onIncrement={onIncrement}
          />

          <button
            type="button"
            disabled={wishlistBusy}
            onClick={onToggleWishlist}
            aria-pressed={isFav}
            aria-label={isFav ? "حذف از علاقه‌مندی‌ها" : "اضافه به موردعلاقه"}
            className={`w-[37px] h-[37px] rounded-[10px] border flex items-center justify-center cursor-pointer transition-colors shrink-0 ${
              isFav
                ? "bg-[#FFF3EB] border-[#F57313]"
                : "bg-white border-[#E6E7EF] hover:border-[#F57313]/60"
            }`}
          >
            <HeartSvg filled={isFav} />
          </button>
        </div>

        {/* Bottom Row: Price flush to left */}
        <div className="pt-[2px]">
          <PriceBlock
            hasOff={hasOff}
            oldLineTotal={oldLineTotal}
            lineTotal={lineTotal}
          />
        </div>
      </div>
    </article>
  );
}
