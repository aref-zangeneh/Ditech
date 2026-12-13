"use client";

import React, { useState, useEffect } from "react";
import { useProducts } from "@/hooks/useProducts";
import { formatPrice, toPersianDigits } from "@/lib/formatPrice";

function StatusBadge({ status, label }) {
  if (status === "out_of_stock") {
    return (
      <span className="text-[13px] font-[500] text-[#9FA2B4]">
        {label || "ناموجود"}
      </span>
    );
  }
  if (status === "sourcing" || status === "coming_soon") {
    return (
      <span className="inline-flex items-center justify-center gap-[6px] text-[12px] font-[500] text-[#6F7285]">
        <svg
          width="18"
          height="18"
          viewBox="0 0 24 24"
          fill="none"
          aria-hidden="true"
        >
          <circle cx="12" cy="13" r="8" stroke="#F57313" strokeWidth="1.6" />
          <path
            d="M12 9V13L14.5 14.5M10 3H14"
            stroke="#F57313"
            strokeWidth="1.6"
            strokeLinecap="round"
            strokeLinejoin="round"
          />
        </svg>
        <span>{label || (status === "coming_soon" ? "به‌زودی" : "درحال تامین")}</span>
      </span>
    );
  }
  return null;
}

/**
 * Pixel-perfect "انتخاب محصول برای مقایسه" modal matching:
 * - Desktop: Figma 1442:10470 (max-w-[1128px], 4-col grid, search bar, + button)
 * - Mobile:  Figma 1447:12479 (full-height sheet, horizontal cards + full-width "انتخاب محصول" button)
 */
export default function SelectCompareProductModal({
  isOpen,
  onClose,
  selectedIds = [],
  onSelectProduct,
}) {
  const [searchTerm, setSearchTerm] = useState("");
  const [debounced, setDebounced] = useState("");

  useEffect(() => {
    const t = setTimeout(() => setDebounced(searchTerm.trim()), 250);
    return () => clearTimeout(t);
  }, [searchTerm]);

  useEffect(() => {
    if (!isOpen) return;
    const onKey = (e) => {
      if (e.key === "Escape") onClose?.();
    };
    document.addEventListener("keydown", onKey);
    const prevOverflow = document.body.style.overflow;
    document.body.style.overflow = "hidden";
    return () => {
      document.removeEventListener("keydown", onKey);
      document.body.style.overflow = prevOverflow;
    };
  }, [isOpen, onClose]);

  const { data, isLoading } = useProducts({
    page: 1,
    pageSize: 24,
    sort: "bestseller",
    filters: { search: debounced || "" },
  });

  if (!isOpen) return null;

  const products = (data?.products || []).filter(
    (p) => !selectedIds.includes(Number(p.id))
  );

  return (
    <div
      dir="rtl"
      role="dialog"
      aria-modal="true"
      aria-label="انتخاب محصول برای مقایسه"
      className="fixed inset-0 z-[100] flex items-end sm:items-center justify-center bg-[#292A33]/55 backdrop-blur-[2px] p-0 sm:p-[20px]"
      onClick={onClose}
    >
      <div
        className="w-full sm:max-w-[1128px] max-h-[92vh] max-h-[92dvh] sm:max-h-[88vh] sm:max-h-[88dvh] bg-white rounded-t-[20px] sm:rounded-[20px] border border-[#E6E7EF] shadow-2xl flex flex-col overflow-hidden pb-[env(safe-area-inset-bottom)] sm:pb-0"
        onClick={(e) => e.stopPropagation()}
      >
        {/* Modal Header — Figma 1442:10747 */}
        <div className="px-[20px] sm:px-[30px] pt-[20px] sm:pt-[28px] pb-[16px] flex items-center justify-between gap-3 border-b border-[#F1F2F7] shrink-0">
          <div className="flex items-center gap-[10px]">
            <svg
              width="24"
              height="24"
              viewBox="0 0 24 24"
              fill="none"
              aria-hidden="true"
              className="shrink-0"
            >
              <rect
                x="3"
                y="3"
                width="18"
                height="18"
                rx="4"
                stroke="#F57313"
                strokeWidth="1.6"
              />
              <path
                d="M12 8V16M8 12H16"
                stroke="#F57313"
                strokeWidth="1.6"
                strokeLinecap="round"
              />
            </svg>
            <h2 className="text-[16px] sm:text-[18px] font-[700] text-[#292A33]">
              انتخاب محصول برای مقایسه
            </h2>
          </div>

          <button
            type="button"
            onClick={onClose}
            aria-label="بستن"
            className="w-[36px] h-[36px] rounded-[10px] border border-[#E6E7EF] hover:border-[#F57313] hover:text-[#F57313] text-[#6F7285] flex items-center justify-center transition-colors cursor-pointer shrink-0"
          >
            <svg width="16" height="16" viewBox="0 0 24 24" fill="none">
              <path
                d="M18 6L6 18M6 6L18 18"
                stroke="currentColor"
                strokeWidth="1.8"
                strokeLinecap="round"
              />
            </svg>
          </button>
        </div>

        {/* Search Bar — Figma 1442:10753 (h-[44px]) */}
        <div className="px-[20px] sm:px-[30px] py-[16px] shrink-0">
          <div className="relative flex items-center w-full h-[44px] bg-[#F4F5FA] rounded-[10px] border border-transparent focus-within:border-[#F57313] focus-within:bg-white transition-colors px-[14px] gap-[10px]">
            <svg
              width="20"
              height="20"
              viewBox="0 0 24 24"
              fill="none"
              className="shrink-0 text-[#6F7285]"
              aria-hidden="true"
            >
              <circle cx="11.5" cy="11.5" r="8" stroke="currentColor" strokeWidth="1.6" />
              <path
                d="M18 18L21.5 21.5"
                stroke="currentColor"
                strokeWidth="1.6"
                strokeLinecap="round"
              />
            </svg>
            <input
              type="text"
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              placeholder="جستجو در نام محصول، برند یا کد کالا..."
              className="w-full h-full bg-transparent text-[13px] text-[#292A33] placeholder:text-[#9FA2B4] outline-none"
            />
            {searchTerm && (
              <button
                type="button"
                onClick={() => setSearchTerm("")}
                className="text-[12px] text-[#6F7285] hover:text-[#F57313] px-1 cursor-pointer"
              >
                ✕
              </button>
            )}
          </div>
        </div>

        {/* Product List / Grid — Scrollable */}
        <div className="flex-1 overflow-y-auto overscroll-contain px-[20px] sm:px-[30px] pb-[24px]">
          {isLoading ? (
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-[16px]">
              {Array.from({ length: 8 }).map((_, idx) => (
                <div
                  key={idx}
                  className="h-[180px] sm:h-[340px] rounded-[18px] bg-[#F4F5FA] animate-pulse"
                />
              ))}
            </div>
          ) : products.length === 0 ? (
            <div className="py-[56px] text-center text-[13px] text-[#6F7285]">
              محصول جدیدی برای افزودن به مقایسه یافت نشد.
            </div>
          ) : (
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-[14px] sm:gap-[16px]">
              {products.map((product) => {
                const effectivePrice = Number(
                  product.effectivePrice || product.off || product.price || 0
                );
                const originalPrice = Number(product.price || 0);
                const hasDiscount =
                  product.off != null && originalPrice > effectivePrice;
                const status = product.availabilityStatus || (product.isOutOfStock ? "out_of_stock" : "in_stock");
                const isUnavailable = status !== "in_stock";

                return (
                  <div
                    key={product.id}
                    className="group bg-white border border-[#E6E7EF] hover:border-[#F57313]/60 rounded-[18px] p-[14px] sm:p-[16px] flex flex-col justify-between transition-all"
                  >
                    {/* Mobile horizontal row / Desktop vertical stack */}
                    <div className="flex flex-row sm:flex-col gap-[12px] sm:gap-0 items-center sm:items-stretch">
                      {/* Image Box */}
                      <div className="relative w-[104px] h-[104px] sm:w-full sm:h-[175px] shrink-0 rounded-[12px] bg-[#FAFAFD] flex items-center justify-center p-[8px] overflow-hidden">
                        {product.point > 0 && (
                          <span className="absolute top-[8px] left-[8px] z-10 inline-flex items-center gap-[3px] px-[6px] py-[2px] rounded-[8px] bg-white/95 border border-[#E6E7EF] text-[11px] font-[500] text-[#292A33] faNum">
                            <svg
                              width="12"
                              height="12"
                              viewBox="0 0 24 24"
                              fill="#F5A623"
                              aria-hidden="true"
                            >
                              <path d="M12 2l2.9 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l7.1-1.01L12 2z" />
                            </svg>
                            {toPersianDigits(Number(product.point).toFixed(1))}
                          </span>
                        )}
                        {product.offPercent > 0 && (
                          <span className="absolute top-[8px] right-[8px] z-10 px-[6px] py-[2px] rounded-[8px] bg-[#F57313] text-white text-[10px] font-[600] faNum">
                            {toPersianDigits(product.offPercent)}٪
                          </span>
                        )}
                        <img
                          src={product.image || "/images/blog1.png"}
                          alt={product.title}
                          className="max-w-full max-h-full object-contain group-hover:scale-105 transition-transform duration-300"
                        />
                      </div>

                      <div className="hidden sm:block w-full h-[1px] bg-[#F1F2F7] my-[12px]" />

                      {/* Details */}
                      <div className="flex-1 min-w-0 flex flex-col justify-between gap-[10px] text-right sm:text-center">
                        <h3 className="text-[13px] font-[600] text-[#292A33] leading-[22px] line-clamp-2 min-h-[44px]">
                          {product.title}
                        </h3>

                        <div className="min-h-[26px] flex items-center justify-start sm:justify-center">
                          {isUnavailable ? (
                            <StatusBadge
                              status={status}
                              label={product.availabilityLabel}
                            />
                          ) : (
                            <div className="flex flex-wrap items-center gap-[6px]">
                              <span className="text-[14px] font-[700] text-[#292A33] faNum">
                                {formatPrice(effectivePrice)}
                              </span>
                              <span className="text-[11px] font-[400] text-[#6F7285]">
                                تومان
                              </span>
                              {hasDiscount && (
                                <span className="text-[11px] text-[#9FA2B4] line-through faNum">
                                  {formatPrice(originalPrice)}
                                </span>
                              )}
                            </div>
                          )}
                        </div>
                      </div>
                    </div>

                    {/* Add Button — Figma Desktop '+' h-[44px] / Mobile '+ انتخاب محصول' */}
                    <button
                      type="button"
                      onClick={() => onSelectProduct?.(product.id)}
                      className="mt-[14px] w-full h-[44px] rounded-[10px] bg-[#FEF1E7] hover:bg-[#F57313] text-[#F57313] hover:text-white text-[13px] font-[600] flex items-center justify-center gap-[6px] transition-colors cursor-pointer"
                    >
                      <svg
                        width="20"
                        height="20"
                        viewBox="0 0 24 24"
                        fill="none"
                        aria-hidden="true"
                      >
                        <path
                          d="M12 5V19M5 12H19"
                          stroke="currentColor"
                          strokeWidth="1.8"
                          strokeLinecap="round"
                        />
                      </svg>
                      <span className="sm:hidden">انتخاب محصول</span>
                      <span className="hidden sm:inline">افزودن به مقایسه</span>
                    </button>
                  </div>
                );
              })}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
