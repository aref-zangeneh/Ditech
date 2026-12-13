"use client";

import React, { useState, useEffect } from "react";
import Link from "next/link";
import Image from "next/image";
import leftArrow from "../../public/images/icon/left-arrow-orange.svg";
import { useProducts } from "@/hooks/useProducts";
import { formatPrice } from "@/lib/formatPrice";

const FALLBACK_IMAGE = "/images/portable-projector.png";

function ScenarioProductRow({ product }) {
  const initialImg =
    product && typeof product.image === "string" && product.image.trim()
      ? product.image.trim()
      : FALLBACK_IMAGE;

  const [imgSrc, setImgSrc] = useState(initialImg);

  useEffect(() => {
    setImgSrc(initialImg);
  }, [initialImg]);

  if (!product || !product.id) return null;

  const title = product.title || "محصول دای‌تک";
  const origPrice = Number(product.price || 0);
  const effectivePrice = Number(product.effectivePrice ?? product.price ?? 0);
  const hasDiscount =
    !product.isOutOfStock &&
    !product.callForPrice &&
    origPrice > effectivePrice &&
    effectivePrice > 0;

  const subLabel =
    product.warrantyTitle ||
    product.shortDescription ||
    product.category ||
    "تضمین اصالت دای‌تک";

  return (
    <Link
      href={`/store/${product.id}`}
      className="group flex items-center gap-3 rounded-[14px] bg-[#F9F9FD] hover:bg-[#FFF9F5] border border-[#E6E7EF]/80 hover:border-[#F57313]/50 p-2.5 sm:p-3 transition-all duration-200"
    >
      <div className="w-[62px] h-[54px] sm:w-[72px] sm:h-[56px] rounded-[10px] bg-white border border-[#E6E7EF]/70 flex items-center justify-center p-1.5 shrink-0 overflow-hidden">
        <img
          src={imgSrc}
          alt={title}
          onError={() => {
            if (imgSrc !== FALLBACK_IMAGE) setImgSrc(FALLBACK_IMAGE);
          }}
          className="max-w-full max-h-full w-auto h-auto object-contain rounded-[6px] transition-transform duration-300 group-hover:scale-105"
        />
      </div>

      <div className="min-w-0 flex-1 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-1.5 sm:gap-3">
        <div className="min-w-0 flex-1 space-y-0.5 sm:space-y-1 text-right">
          <h3 className="text-[13px] sm:text-[14px] font-[600] text-[#292A33] group-hover:text-[#F57313] transition-colors line-clamp-2 sm:line-clamp-1 leading-snug">
            {title}
          </h3>
          <p className="text-[11px] font-[400] text-[#6F7285] truncate">
            {subLabel}
          </p>
        </div>

        <div className="shrink-0 flex flex-row sm:flex-col items-baseline sm:items-end justify-start sm:justify-center gap-2 sm:gap-0.5">
          {product.isOutOfStock ? (
            <span className="text-[12px] font-[500] text-[#6F7285]">ناموجود</span>
          ) : product.callForPrice || effectivePrice <= 0 ? (
            <span className="text-[12px] font-[600] text-[#F57313]">
              تماس بگیرید
            </span>
          ) : (
            <>
              <div className="flex items-baseline gap-1 text-[#F57313]">
                <span className="text-[13px] sm:text-[15px] font-[700] whitespace-nowrap">
                  {formatPrice(effectivePrice)}
                </span>
                <span className="text-[10px] font-[400] text-[#F57313]/85">تومان</span>
              </div>
              {hasDiscount && (
                <span className="text-[11px] text-[#8E91A4] line-through leading-none sm:order-first">
                  {formatPrice(origPrice)}
                </span>
              )}
            </>
          )}
        </div>
      </div>
    </Link>
  );
}

function ScenarioShowcaseCard({
  badge,
  title,
  subtitle,
  ctaLabel,
  tag,
  sort,
}) {
  const {
    data: taggedData,
    isLoading: isTaggedLoading,
    isError: isTaggedError,
  } = useProducts({
    page: 1,
    pageSize: 4,
    sort,
    filters: { tag },
  });

  const taggedProducts = Array.isArray(taggedData?.products)
    ? taggedData.products
    : [];

  const needFallback =
    !isTaggedLoading && (isTaggedError || taggedProducts.length === 0);

  const { data: fallbackData, isLoading: isFallbackLoading } = useProducts({
    page: 1,
    pageSize: 4,
    sort,
    filters: {},
  });

  const fallbackProducts = Array.isArray(fallbackData?.products)
    ? fallbackData.products
    : [];

  const isLoading = isTaggedLoading || (needFallback && isFallbackLoading);
  const products = needFallback ? fallbackProducts : taggedProducts;

  const storeHref = !needFallback
    ? `/store?tag=${encodeURIComponent(tag)}&sort=${sort}`
    : `/store?sort=${sort}`;

  if (!isLoading && products.length === 0) {
    return null;
  }

  return (
    <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-5 sm:p-6 flex flex-col justify-between gap-5 shadow-[0_2px_10px_rgba(41,42,51,0.03)]">
      {/* Minimalist DaiTech Header */}
      <div className="flex flex-wrap items-start justify-between gap-3 pb-4 border-b border-[#E6E7EF]/80">
        <div className="space-y-1.5">
          <div className="flex items-center gap-2">
            <span className="w-[10px] h-[10px] rounded-[3px] bg-[#F57313] shrink-0" />
            <h2 className="text-[16px] sm:text-[18px] font-[700] text-[#292A33] leading-snug">
              {title}
            </h2>
            {badge && (
              <span className="hidden sm:inline-block text-[11px] font-[500] bg-[#F1F1FB] text-[#6F7285] px-2.5 py-0.5 rounded-full">
                {badge}
              </span>
            )}
          </div>
          <p className="text-[12px] font-[400] text-[#6F7285] pr-[18px]">
            {subtitle}
          </p>
        </div>

        <Link
          href={storeHref}
          className="shrink-0 inline-flex items-center gap-1.5 text-[12px] font-[500] bg-[#FFF3EB] hover:bg-[#FFE6D5] text-[#F57313] px-3.5 py-1.5 rounded-full transition-colors"
        >
          <span>{ctaLabel}</span>
          <Image src={leftArrow} alt="" width={10} height={10} className="w-[10px] h-[10px]" />
        </Link>
      </div>

      {/* Product Rows */}
      <div className="flex flex-col gap-2.5">
        {isLoading
          ? [0, 1, 2, 3].map((i) => (
              <div
                key={i}
                className="h-[72px] rounded-[14px] bg-[#F1F1FB] animate-pulse"
              />
            ))
          : products.slice(0, 4).map((product) => (
              <ScenarioProductRow key={product.id} product={product} />
            ))}
      </div>
    </div>
  );
}

const TwoCategory = () => {
  return (
    <section
      className="w-full max-w-[1340px] mx-auto px-4 yekanImp"
      aria-label="ویدیو پروژکتورهای اقتصادی و مناسب فیلم و سریال"
    >
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-5 lg:gap-6 items-stretch">
        <ScenarioShowcaseCard
          badge="ارزش خرید بالا"
          title="ویدیو پروژکتورهای اقتصادی"
          subtitle="شروع تجربه تصویر بزرگ با بودجه هوشمندانه"
          ctaLabel="مشاهده بیشتر"
          tag="اقتصادی"
          sort="cheap"
        />

        <ScenarioShowcaseCard
          badge="سینمای خانگی"
          title="ویدیو پروژکتورهای مناسب فیلم و سریال"
          subtitle="سینما را با رنگ‌های زنده و کنتراست عمیق به خانه ببرید"
          ctaLabel="مشاهده بیشتر"
          tag="فیلم و سریال"
          sort="recommended"
        />
      </div>
    </section>
  );
};

export default TwoCategory;
