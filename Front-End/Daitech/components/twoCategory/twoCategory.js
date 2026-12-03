"use client";

import React, { useState, useEffect } from "react";
import Link from "next/link";
import { useProducts } from "@/hooks/useProducts";

const FALLBACK_IMAGE = "/images/portable-projector.png";

const formatToman = (value) => {
  const num = Number(value);
  if (!Number.isFinite(num) || num <= 0) return "";
  return Math.round(num).toLocaleString("fa-IR");
};

function ProductTile({ product }) {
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
  const effectivePrice = Number(product.effectivePrice ?? product.price);
  const priceLabel = formatToman(effectivePrice);

  return (
    <Link
      href={`/store/${product.id}`}
      title={priceLabel ? `${title} — ${priceLabel} تومان` : title}
      aria-label={title}
      className="group relative aspect-square w-full bg-white rounded-[12px] sm:rounded-[14px] border border-[#E6E7EF] hover:border-[#F57313] hover:shadow-[0px_4px_14px_rgba(41,42,51,0.06)] transition-all duration-200 flex items-center justify-center p-2.5 sm:p-4 overflow-hidden"
    >
      <img
        src={imgSrc}
        alt={title}
        loading="lazy"
        onError={() => {
          if (imgSrc !== FALLBACK_IMAGE) setImgSrc(FALLBACK_IMAGE);
        }}
        className="max-w-full max-h-full w-auto h-auto object-contain transition-transform duration-300 group-hover:scale-105"
      />

      {/* Subtle Hover Caption (Desktop) */}
      <div className="hidden sm:flex flex-col items-center justify-center gap-0.5 absolute inset-x-0 bottom-0 bg-white/95 backdrop-blur-xs border-t border-[#E6E7EF] px-2 py-1.5 opacity-0 translate-y-1 group-hover:opacity-100 group-hover:translate-y-0 transition-all duration-200 pointer-events-none">
        <span className="text-[11px] font-[500] text-[#292A33] text-center line-clamp-1 w-full">
          {title}
        </span>
        {priceLabel && !product.isOutOfStock && !product.callForPrice && (
          <span className="faNum text-[11px] font-[600] text-[#F57313] whitespace-nowrap">
            {priceLabel} تومان
          </span>
        )}
      </div>
    </Link>
  );
}

function CuratedGridColumn({
  title,
  subtitleDesktop,
  subtitleMobile,
  tag,
  sort,
  className = "",
}) {
  const {
    data: taggedData,
    isLoading: isTaggedLoading,
    isError: isTaggedError,
  } = useProducts({
    page: 1,
    pageSize: 9,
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
    pageSize: 9,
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
    <div className={`flex flex-col gap-5 sm:gap-7 w-full min-w-0 ${className}`}>
      {/* Column Header — Matches Figma 350:2948 / 350:2925 & Mobile 973:8893 */}
      <div className="flex flex-wrap items-center gap-2 sm:gap-2.5">
        <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
        <Link
          href={storeHref}
          className="font-[600] text-[15px] sm:text-[18px] text-[#292A33] hover:text-[#F57313] transition-colors whitespace-nowrap"
        >
          {title}
        </Link>
        <span className="w-[1.5px] h-[13px] bg-[#E6E7EF] shrink-0" />
        <span className="font-[400] text-[12px] sm:text-[13px] text-[#6F7285] hidden sm:inline">
          {subtitleDesktop}
        </span>
        <span className="font-[400] text-[12px] text-[#6F7285] sm:hidden">
          {subtitleMobile || subtitleDesktop}
        </span>
      </div>

      {/* 3-Column Product Photo Grid */}
      {isLoading ? (
        <div className="grid grid-cols-3 gap-2.5 sm:gap-4">
          {[0, 1, 2, 3, 4, 5].map((i) => (
            <div
              key={i}
              className="aspect-square rounded-[12px] sm:rounded-[14px] bg-[#F1F1FB] animate-pulse"
            />
          ))}
        </div>
      ) : (
        <div className="grid grid-cols-3 gap-2.5 sm:gap-4">
          {products.slice(0, 9).map((product) => (
            <ProductTile key={product.id} product={product} />
          ))}
        </div>
      )}
    </div>
  );
}

const TwoCategory = () => {
  return (
    <section
      className="w-full max-w-[1340px] mx-auto px-4 yekanImp"
      aria-label="ویدیو پروژکتورهای اقتصادی و مناسب فیلم و سریال"
    >
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-10 lg:gap-0 items-start">
        <CuratedGridColumn
          title="ویدیو پروژکتورهای اقتصادی"
          subtitleDesktop="با زیر ۲۰ میلیون تومن پروژکتور خانگی بخر!"
          subtitleMobile="زیر ۲۰ میلیون تومان!"
          tag="اقتصادی"
          sort="cheap"
          className="lg:border-l lg:border-[#E6E7EF] lg:pl-8"
        />

        <CuratedGridColumn
          title="ویدیو پروژکتورهای مناسب فیلم و سریال"
          subtitleDesktop="سینما رو به خونه‌ت ببر!"
          subtitleMobile="سینما رو به خونه‌ت ببر!"
          tag="فیلم و سریال"
          sort="recommended"
          className="lg:pr-8"
        />
      </div>
    </section>
  );
};

export default TwoCategory;
