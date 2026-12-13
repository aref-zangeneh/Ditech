"use client";

import React, { useEffect, useRef } from "react";

/**
 * Pixel-perfect Product Gallery Lightbox matching Figma:
 * - Desktop: 681:4182 (860x730 modal: header with Prev/Next arrows + "تصاویر محصول" + close, 800x521 main canvas, 56x56 thumbnails strip)
 * - Mobile:  1033:10674 (full-screen sheet: close + product title header, square main image with touch swipe, 44x44 thumbnail strip)
 */
export default function ProductGalleryLightbox({
  isOpen,
  onClose,
  images = [],
  activeIndex = 0,
  onSelectIndex,
  productTitle = "",
}) {
  const touchStartX = useRef(null);

  const safeImages = Array.isArray(images) && images.length > 0 ? images : [];
  const total = safeImages.length;
  const currentIdx = total > 0 ? ((activeIndex % total) + total) % total : 0;

  const goPrev = () => {
    if (total <= 1) return;
    onSelectIndex?.((currentIdx - 1 + total) % total);
  };

  const goNext = () => {
    if (total <= 1) return;
    onSelectIndex?.((currentIdx + 1) % total);
  };

  useEffect(() => {
    if (!isOpen) return;
    const handleKeyDown = (e) => {
      if (e.key === "Escape") onClose?.();
      else if (e.key === "ArrowLeft") goNext();
      else if (e.key === "ArrowRight") goPrev();
    };
    document.addEventListener("keydown", handleKeyDown);
    const prevOverflow = document.body.style.overflow;
    document.body.style.overflow = "hidden";
    return () => {
      document.removeEventListener("keydown", handleKeyDown);
      document.body.style.overflow = prevOverflow;
    };
  }, [isOpen, currentIdx, total]);

  if (!isOpen || total === 0) return null;

  const handleTouchStart = (e) => {
    touchStartX.current = e.touches?.[0]?.clientX ?? null;
  };

  const handleTouchEnd = (e) => {
    if (touchStartX.current == null) return;
    const endX = e.changedTouches?.[0]?.clientX ?? touchStartX.current;
    const delta = endX - touchStartX.current;
    touchStartX.current = null;
    if (Math.abs(delta) < 40) return;
    // In RTL, swipe left advances, swipe right goes previous
    if (delta < 0) goNext();
    else goPrev();
  };

  return (
    <div
      dir="rtl"
      role="dialog"
      aria-modal="true"
      aria-label="تصاویر محصول"
      className="fixed inset-0 z-[110] flex items-center justify-center bg-[#292A33]/70 backdrop-blur-[3px] p-0 sm:p-[24px]"
      onClick={onClose}
    >
      <div
        className="w-full h-[100vh] h-[100dvh] sm:h-auto sm:max-w-[860px] sm:max-h-[90vh] sm:max-h-[90dvh] bg-white sm:rounded-[20px] sm:border sm:border-[#E6E7EF] shadow-2xl flex flex-col justify-between p-[16px] pb-[calc(16px+env(safe-area-inset-bottom))] sm:p-[30px] gap-[18px] sm:gap-[24px] overflow-hidden"
        onClick={(e) => e.stopPropagation()}
      >
        {/* Header — Desktop 681:4325 ("تصاویر محصول" + Prev/Next + Close) / Mobile 1033:10676 (Title + Close) */}
        <div className="flex items-center justify-between gap-3 shrink-0">
          <div className="flex items-center gap-[10px] min-w-0">
            <h2 className="hidden sm:block text-[18px] font-[700] text-[#292A33]">
              تصاویر محصول
            </h2>
            <h2 className="sm:hidden text-[14px] font-[600] text-[#292A33] truncate">
              {productTitle || "تصاویر محصول"}
            </h2>
            {total > 1 && (
              <span className="text-[12px] text-[#6F7285] bg-[#F4F5FA] px-[8px] py-[2px] rounded-[8px] faNum shrink-0">
                {Number(currentIdx + 1).toLocaleString("fa-IR")} /{" "}
                {Number(total).toLocaleString("fa-IR")}
              </span>
            )}
          </div>

          <div className="flex items-center gap-[10px] shrink-0">
            {/* Desktop Prev / Next pill — Figma 682:4561 */}
            {total > 1 && (
              <div className="hidden sm:inline-flex items-center h-[40px] rounded-[10px] border border-[#E6E7EF] bg-[#FAFAFD] overflow-hidden">
                <button
                  type="button"
                  onClick={goPrev}
                  aria-label="تصویر قبلی"
                  className="w-[40px] h-full flex items-center justify-center text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] transition-colors cursor-pointer"
                >
                  <svg width="18" height="18" viewBox="0 0 24 24" fill="none">
                    <path
                      d="M9 6L15 12L9 18"
                      stroke="currentColor"
                      strokeWidth="1.8"
                      strokeLinecap="round"
                      strokeLinejoin="round"
                    />
                  </svg>
                </button>
                <span className="w-[1px] h-[16px] bg-[#E6E7EF]" />
                <button
                  type="button"
                  onClick={goNext}
                  aria-label="تصویر بعدی"
                  className="w-[40px] h-full flex items-center justify-center text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] transition-colors cursor-pointer"
                >
                  <svg width="18" height="18" viewBox="0 0 24 24" fill="none">
                    <path
                      d="M15 6L9 12L15 18"
                      stroke="currentColor"
                      strokeWidth="1.8"
                      strokeLinecap="round"
                      strokeLinejoin="round"
                    />
                  </svg>
                </button>
              </div>
            )}

            <button
              type="button"
              onClick={onClose}
              aria-label="بستن گالری تصاویر"
              className="w-[40px] h-[40px] rounded-[10px] border border-[#E6E7EF] hover:border-[#F57313] hover:text-[#F57313] text-[#292A33] flex items-center justify-center transition-colors cursor-pointer"
            >
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none">
                <path
                  d="M18 6L6 18M6 6L18 18"
                  stroke="currentColor"
                  strokeWidth="1.8"
                  strokeLinecap="round"
                />
              </svg>
            </button>
          </div>
        </div>

        {/* Main Image Stage — Figma 681:4335 (800x521) & 1033:10695 */}
        <div
          className="relative flex-1 min-h-0 flex items-center justify-center rounded-[16px] bg-[#FAFAFD] p-[16px] sm:p-[24px] overflow-hidden select-none"
          onTouchStart={handleTouchStart}
          onTouchEnd={handleTouchEnd}
        >
          {total > 1 && (
            <>
              <button
                type="button"
                onClick={goPrev}
                aria-label="تصویر قبلی"
                className="sm:hidden absolute right-[10px] top-1/2 -translate-y-1/2 z-10 w-[36px] h-[36px] rounded-full bg-white/90 border border-[#E6E7EF] text-[#292A33] flex items-center justify-center shadow-sm"
              >
                <svg width="16" height="16" viewBox="0 0 24 24" fill="none">
                  <path
                    d="M9 6L15 12L9 18"
                    stroke="currentColor"
                    strokeWidth="2"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                  />
                </svg>
              </button>
              <button
                type="button"
                onClick={goNext}
                aria-label="تصویر بعدی"
                className="sm:hidden absolute left-[10px] top-1/2 -translate-y-1/2 z-10 w-[36px] h-[36px] rounded-full bg-white/90 border border-[#E6E7EF] text-[#292A33] flex items-center justify-center shadow-sm"
              >
                <svg width="16" height="16" viewBox="0 0 24 24" fill="none">
                  <path
                    d="M15 6L9 12L15 18"
                    stroke="currentColor"
                    strokeWidth="2"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                  />
                </svg>
              </button>
            </>
          )}

          <img
            src={safeImages[currentIdx]}
            alt={productTitle || "تصویر محصول"}
            className="max-w-full max-h-[62dvh] sm:max-h-[480px] w-auto h-auto object-contain rounded-[12px]"
          />
        </div>

        {/* Thumbnail Strip — Figma 681:4336 (56x56 desktop) & 1033:10696 (44x44 mobile) */}
        <div
          className="flex items-center justify-center gap-[10px] sm:gap-[14px] overflow-x-auto py-[4px] shrink-0"
          style={{ paddingBottom: "max(4px, env(safe-area-inset-bottom))" }}
        >
          {safeImages.map((imgUrl, idx) => {
            const isCurrent = idx === currentIdx;
            return (
              <button
                key={`${imgUrl}-${idx}`}
                type="button"
                onClick={() => onSelectIndex?.(idx)}
                aria-label={`انتخاب تصویر ${Number(idx + 1).toLocaleString("fa-IR")}`}
                className={`w-[48px] h-[48px] sm:w-[58px] sm:h-[58px] shrink-0 rounded-[10px] border p-[4px] flex items-center justify-center overflow-hidden transition-all cursor-pointer ${
                  isCurrent
                    ? "bg-white border-[#F57313] ring-2 ring-[#F57313]/25"
                    : "bg-[#F4F5FA] border-transparent hover:border-[#F57313]/50 opacity-75 hover:opacity-100"
                }`}
              >
                <img
                  src={imgUrl}
                  alt=""
                  className="w-full h-full object-contain rounded-[6px]"
                />
              </button>
            );
          })}
        </div>
      </div>
    </div>
  );
}
