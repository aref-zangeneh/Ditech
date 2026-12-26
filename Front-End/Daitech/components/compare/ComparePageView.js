"use client";

import React, { useState, useEffect, useCallback } from "react";
import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useCompareProducts } from "@/hooks/useCompareAndSearch";
import { useAddToCart } from "@/hooks/useStorefront";
import { formatPrice, toPersianDigits } from "@/lib/formatPrice";
import SelectCompareProductModal from "./SelectCompareProductModal";

const STORAGE_KEY = "daitech_compare_ids";
const MAX_SLOTS = 4;

function parseIds(raw) {
  if (!raw) return [];
  return String(raw)
    .split(",")
    .map((s) => Number(s.trim()))
    .filter((n) => Number.isInteger(n) && n > 0)
    .filter((v, idx, arr) => arr.indexOf(v) === idx)
    .slice(0, MAX_SLOTS);
}

/**
 * Pixel-perfect Product Comparison page matching Figma:
 * - Desktop 4-product filled:     1442:8522
 * - Desktop 2-product + add slot: 1442:9798
 * - Desktop Select Product modal: 1442:10470
 * - Mobile Compare:               1447:11576
 * - Mobile Select Product modal:  1447:12479
 */
export default function ComparePageView() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const addToCart = useAddToCart();

  const urlIdsRaw = searchParams?.get("ids") || "";
  const [selectedIds, setSelectedIds] = useState(() => parseIds(urlIdsRaw));
  const [hydrated, setHydrated] = useState(false);
  const [modalOpen, setModalOpen] = useState(false);
  const [onlyDifferences, setOnlyDifferences] = useState(false);
  const [addingId, setAddingId] = useState(null);
  const [addedFeedbackId, setAddedFeedbackId] = useState(null);
  const [seoExpanded, setSeoExpanded] = useState(false);

  // Sync URL ?ids= or fall back to localStorage on mount
  useEffect(() => {
    const fromUrl = parseIds(urlIdsRaw);
    if (fromUrl.length > 0) {
      setSelectedIds(fromUrl);
      try {
        localStorage.setItem(STORAGE_KEY, JSON.stringify(fromUrl));
      } catch {
        // ignore storage errors
      }
    } else if (!hydrated) {
      try {
        const stored = JSON.parse(localStorage.getItem(STORAGE_KEY) || "[]");
        if (Array.isArray(stored) && stored.length > 0) {
          const valid = stored
            .map(Number)
            .filter((n) => Number.isInteger(n) && n > 0)
            .slice(0, MAX_SLOTS);
          if (valid.length > 0) {
            setSelectedIds(valid);
          }
        }
      } catch {
        // ignore
      }
    }
    setHydrated(true);
  }, [urlIdsRaw, hydrated]);

  const commitIds = useCallback(
    (nextIds) => {
      const clean = nextIds
        .map(Number)
        .filter((n) => Number.isInteger(n) && n > 0)
        .filter((v, idx, arr) => arr.indexOf(v) === idx)
        .slice(0, MAX_SLOTS);
      setSelectedIds(clean);
      try {
        localStorage.setItem(STORAGE_KEY, JSON.stringify(clean));
      } catch {
        // ignore
      }
      const nextUrl = clean.length > 0 ? `/compare?ids=${clean.join(",")}` : "/compare";
      router.replace(nextUrl, { scroll: false });
    },
    [router]
  );

  const handleAddProduct = (productId) => {
    commitIds([...selectedIds, Number(productId)]);
    setModalOpen(false);
  };

  const handleRemoveProduct = (productId) => {
    commitIds(selectedIds.filter((id) => id !== Number(productId)));
  };

  const [cartErrorMsg, setCartErrorMsg] = useState("");

  const handleAddToCart = async (productId) => {
    setAddingId(productId);
    setCartErrorMsg("");
    try {
      await addToCart.mutateAsync({ productId, quantity: 1 });
      setAddedFeedbackId(productId);
      setTimeout(() => setAddedFeedbackId(null), 1800);
    } catch (err) {
      setCartErrorMsg(
        err?.response?.data?.message || "خطا در افزودن محصول به سبد خرید."
      );
      setTimeout(() => setCartErrorMsg(""), 3500);
    } finally {
      setAddingId(null);
    }
  };

  const { data, isLoading } = useCompareProducts(selectedIds);
  const products = data?.products || [];
  const specGroups = data?.specGroups || [];
  const relatedProducts = data?.relatedProducts || [];

  const emptySlotsCount = Math.max(0, MAX_SLOTS - products.length);
  const desktopSlots = [
    ...products.map((p) => ({ type: "product", product: p })),
    ...Array.from({ length: emptySlotsCount }).map((_, idx) => ({
      type: "empty",
      key: `empty-${idx}`,
    })),
  ];

  // Mobile displays filled products + 1 add slot (up to 4) side-by-side inside a horizontal scroll container
  const mobileSlots =
    products.length < MAX_SLOTS
      ? [...products.map((p) => ({ type: "product", product: p })), { type: "empty", key: "mobile-add" }]
      : products.map((p) => ({ type: "product", product: p }));

  return (
    <main
      dir="rtl"
      className="w-full max-w-[1340px] mx-auto px-[16px] xl:px-0 pt-[20px] lg:pt-[36px] pb-[60px] lg:pb-[80px] flex flex-col gap-[32px] lg:gap-[48px]"
    >
      {/* Breadcrumb & Top Bar */}
      {cartErrorMsg && (
        <div className="bg-red-50 border border-red-200 text-red-600 rounded-[12px] px-4 py-3 text-[13px]">
          {cartErrorMsg}
        </div>
      )}
      <div className="flex flex-wrap items-center justify-between gap-3">
        <nav
          aria-label="مسیر صفحه"
          className="inline-flex items-center gap-[8px] px-[14px] h-[40px] rounded-[12px] bg-[#F7F7FC] text-[12px] text-[#6F7285]"
        >
          <Link href="/" className="hover:text-[#F57313] transition-colors">
            صفحه اصلی
          </Link>
          <svg
            width="12"
            height="12"
            viewBox="0 0 24 24"
            fill="none"
            className="text-[#9FA2B4] shrink-0"
            aria-hidden="true"
          >
            <path
              d="M15 6L9 12L15 18"
              stroke="currentColor"
              strokeWidth="1.8"
              strokeLinecap="round"
              strokeLinejoin="round"
            />
          </svg>
          <span className="text-[#292A33] font-[500]">مقایسه محصولات</span>
        </nav>

        <div className="flex flex-wrap items-center gap-[10px] sm:gap-[12px]">
          {products.length > 0 && products.length < MAX_SLOTS && (
            <button
              type="button"
              onClick={() => setModalOpen(true)}
              className="lg:hidden h-[36px] px-[12px] rounded-[10px] bg-[#FEF1E7] hover:bg-[#F57313] text-[#F57313] hover:text-white text-[12px] font-[600] inline-flex items-center gap-[4px] transition-colors cursor-pointer"
            >
              <span>+ افزودن کالا</span>
            </button>
          )}
          {products.length >= 2 && (
            <label className="inline-flex items-center gap-[8px] cursor-pointer select-none text-[12px] sm:text-[13px] text-[#292A33]">
              <input
                type="checkbox"
                checked={onlyDifferences}
                onChange={(e) => setOnlyDifferences(e.target.checked)}
                className="w-[16px] h-[16px] accent-[#F57313] cursor-pointer"
              />
              <span>فقط نمایش تفاوت‌ها</span>
            </label>
          )}

          {products.length > 0 && (
            <button
              type="button"
              onClick={() => commitIds([])}
              className="text-[12px] text-[#6F7285] hover:text-red-500 px-[12px] h-[36px] rounded-[10px] border border-[#E6E7EF] hover:border-red-200 transition-colors cursor-pointer"
            >
              پاک کردن لیست مقایسه
            </button>
          )}
        </div>
      </div>

      {/* DESKTOP & MOBILE COMPARISON TABLE */}
      <section className="w-full flex flex-col gap-[28px] lg:gap-[36px]">
        {/* TOP PRODUCT CARDS HEADER — Figma 1442:9610 (Desktop 4-col sticky) & 1447:11846 (Mobile horizontal scroll) */}
        <div className="w-full bg-white border border-[#E6E7EF] rounded-[20px] overflow-hidden lg:sticky lg:top-[12px] lg:z-20 lg:shadow-[0_6px_24px_rgba(41,42,51,0.05)]">
          {/* Desktop 4-column grid */}
          <div className="hidden lg:grid lg:grid-cols-4 divide-x divide-x-reverse divide-[#E6E7EF]">
            {desktopSlots.map((slot) => {
              if (slot.type === "empty") {
                return (
                  <div
                    key={slot.key}
                    className="p-[24px] min-h-[345px] flex flex-col items-center justify-center gap-[16px] bg-[#FCFCFF]"
                  >
                    <div className="w-[72px] h-[72px] rounded-[18px] bg-[#F4F5FA] border border-dashed border-[#D3D5E2] flex items-center justify-center text-[#9FA2B4]">
                      <svg width="28" height="28" viewBox="0 0 24 24" fill="none">
                        <path
                          d="M12 5V19M5 12H19"
                          stroke="currentColor"
                          strokeWidth="1.6"
                          strokeLinecap="round"
                        />
                      </svg>
                    </div>
                    <p className="text-[12px] text-[#6F7285] text-center">
                      محصول دیگری برای مقایسه اضافه کنید
                    </p>
                    <button
                      type="button"
                      onClick={() => setModalOpen(true)}
                      className="w-full h-[44px] rounded-[10px] bg-[#FEF1E7] hover:bg-[#F57313] text-[#F57313] hover:text-white text-[13px] font-[600] flex items-center justify-center gap-[8px] transition-colors cursor-pointer"
                    >
                      <svg width="20" height="20" viewBox="0 0 24 24" fill="none">
                        <path
                          d="M12 5V19M5 12H19"
                          stroke="currentColor"
                          strokeWidth="1.8"
                          strokeLinecap="round"
                        />
                      </svg>
                      <span>انتخاب محصول</span>
                    </button>
                  </div>
                );
              }

              const p = slot.product;
              const effectivePrice = Number(p.effectivePrice || p.off || p.price || 0);
              const originalPrice = Number(p.price || 0);
              const hasDiscount = p.off != null && originalPrice > effectivePrice;
              const isUnavailable =
                p.isOutOfStock ||
                (p.availabilityStatus && p.availabilityStatus !== "in_stock");

              return (
                <div
                  key={p.id}
                  className="relative p-[24px] flex flex-col justify-between gap-[16px]"
                >
                  {/* Remove button top-left — Figma Frame 63 (37x37) */}
                  <button
                    type="button"
                    onClick={() => handleRemoveProduct(p.id)}
                    aria-label={`حذف ${p.title} از مقایسه`}
                    className="absolute top-[16px] left-[16px] z-10 w-[34px] h-[34px] rounded-[10px] bg-[#F7F7FC] hover:bg-red-50 text-[#6F7285] hover:text-red-500 flex items-center justify-center transition-colors cursor-pointer"
                  >
                    <svg width="14" height="14" viewBox="0 0 24 24" fill="none">
                      <path
                        d="M18 6L6 18M6 6L18 18"
                        stroke="currentColor"
                        strokeWidth="2"
                        strokeLinecap="round"
                      />
                    </svg>
                  </button>

                  {/* Rating Pill top-right — Figma Frame 49 */}
                  {p.point > 0 && (
                    <span className="absolute top-[16px] right-[16px] z-10 inline-flex items-center gap-[4px] px-[8px] h-[24px] rounded-[8px] bg-[#F7F7FC] text-[11px] font-[600] text-[#292A33] faNum">
                      <svg width="13" height="13" viewBox="0 0 24 24" fill="#F5A623">
                        <path d="M12 2l2.9 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l7.1-1.01L12 2z" />
                      </svg>
                      {toPersianDigits(Number(p.point).toFixed(1))}
                    </span>
                  )}

                  {/* Image */}
                  <Link
                    href={`/store/${p.id}`}
                    className="w-full h-[165px] rounded-[14px] bg-[#FAFAFD] flex items-center justify-center p-[12px] overflow-hidden"
                  >
                    <img
                      src={p.image || "/images/blog1.png"}
                      alt={p.title}
                      className="max-w-full max-h-full object-contain hover:scale-105 transition-transform duration-300"
                    />
                  </Link>

                  {/* Title & Price */}
                  <div className="flex flex-col gap-[10px] text-center">
                    <Link
                      href={`/store/${p.id}`}
                      className="text-[13px] font-[600] text-[#292A33] hover:text-[#F57313] leading-[22px] line-clamp-2 min-h-[44px] transition-colors"
                    >
                      {p.title}
                    </Link>

                    <div className="min-h-[26px] flex items-center justify-center gap-[8px]">
                      {isUnavailable ? (
                        <span className="text-[13px] font-[500] text-[#6F7285]">
                          {p.availabilityLabel || "ناموجود"}
                        </span>
                      ) : (
                        <>
                          <div className="flex items-center gap-[4px]">
                            <span className="text-[15px] font-[700] text-[#F57313] faNum">
                              {formatPrice(effectivePrice)}
                            </span>
                            <span className="text-[11px] text-[#6F7285]">تومان</span>
                          </div>
                          {hasDiscount && (
                            <>
                              <span className="w-[1px] h-[12px] bg-[#E6E7EF]" />
                              <span className="text-[12px] text-[#9FA2B4] line-through faNum">
                                {formatPrice(originalPrice)}
                              </span>
                            </>
                          )}
                        </>
                      )}
                    </div>
                  </div>

                  {/* Add to cart CTA — Figma Frame 8 (h-[48px]) */}
                  {isUnavailable ? (
                    <Link
                      href={`/store/${p.id}`}
                      className="w-full h-[46px] rounded-[10px] bg-[#F4F5FA] hover:bg-[#E6E7EF] text-[#292A33] text-[13px] font-[500] flex items-center justify-center transition-colors"
                    >
                      مشاهده جزئیات
                    </Link>
                  ) : (
                    <button
                      type="button"
                      disabled={addingId === p.id}
                      onClick={() => handleAddToCart(p.id)}
                      className="w-full h-[46px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] disabled:opacity-60 text-white text-[13px] font-[500] flex items-center justify-center gap-[8px] transition-colors cursor-pointer"
                    >
                      <svg
                        width="20"
                        height="20"
                        viewBox="0 0 24 24"
                        fill="none"
                        aria-hidden="true"
                      >
                        <path
                          d="M3 4H5.2L7.4 14.5C7.6 15.4 8.4 16 9.3 16H17.5C18.4 16 19.2 15.4 19.4 14.5L21 7.5H6.5"
                          stroke="currentColor"
                          strokeWidth="1.6"
                          strokeLinecap="round"
                          strokeLinejoin="round"
                        />
                        <circle cx="9.5" cy="19.5" r="1.25" fill="currentColor" />
                        <circle cx="17" cy="19.5" r="1.25" fill="currentColor" />
                      </svg>
                      <span>
                        {addedFeedbackId === p.id
                          ? "به سبد اضافه شد"
                          : addingId === p.id
                          ? "در حال افزودن..."
                          : "افزودن به سبد خرید"}
                      </span>
                    </button>
                  )}
                </div>
              );
            })}
          </div>

          {/* Mobile horizontal side-by-side compare strip — Figma 1447:11846 (Zero body overflow!) */}
          <div className="lg:hidden overflow-x-auto overscroll-x-contain">
            <div
              className="grid divide-x divide-x-reverse divide-[#E6E7EF]"
              style={{
                gridTemplateColumns: `repeat(${mobileSlots.length}, minmax(154px, 1fr))`,
                minWidth: mobileSlots.length > 2 ? `${mobileSlots.length * 160}px` : "100%",
              }}
            >
              {mobileSlots.map((slot) => {
                if (slot.type === "empty") {
                  return (
                    <div
                      key={slot.key}
                      className="p-[14px] min-h-[250px] flex flex-col items-center justify-center gap-[12px] bg-[#FCFCFF]"
                    >
                      <div className="w-[52px] h-[52px] rounded-[14px] bg-[#F4F5FA] border border-dashed border-[#D3D5E2] flex items-center justify-center text-[#9FA2B4]">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none">
                          <path
                            d="M12 5V19M5 12H19"
                            stroke="currentColor"
                            strokeWidth="1.6"
                            strokeLinecap="round"
                          />
                        </svg>
                      </div>
                      <button
                        type="button"
                        onClick={() => setModalOpen(true)}
                        className="w-full h-[40px] rounded-[10px] bg-[#FEF1E7] text-[#F57313] text-[12px] font-[600] flex items-center justify-center gap-[6px] cursor-pointer"
                      >
                        <svg width="16" height="16" viewBox="0 0 24 24" fill="none">
                          <path
                            d="M12 5V19M5 12H19"
                            stroke="currentColor"
                            strokeWidth="1.8"
                            strokeLinecap="round"
                          />
                        </svg>
                        <span>انتخاب محصول</span>
                      </button>
                    </div>
                  );
                }

                const p = slot.product;
                const effectivePrice = Number(p.effectivePrice || p.off || p.price || 0);
                const isUnavailable =
                  p.isOutOfStock ||
                  (p.availabilityStatus && p.availabilityStatus !== "in_stock");

                return (
                  <div
                    key={p.id}
                    className="relative p-[12px] flex flex-col justify-between gap-[10px]"
                  >
                    <button
                      type="button"
                      onClick={() => handleRemoveProduct(p.id)}
                      aria-label={`حذف ${p.title}`}
                      className="absolute top-[10px] left-[10px] z-10 w-[26px] h-[26px] rounded-[8px] bg-[#F4F5FA] text-[#6F7285] flex items-center justify-center cursor-pointer"
                    >
                      ✕
                    </button>

                    <Link
                      href={`/store/${p.id}`}
                      className="w-full h-[96px] rounded-[10px] bg-[#FAFAFD] flex items-center justify-center p-[6px]"
                    >
                      <img
                        src={p.image || "/images/blog1.png"}
                        alt={p.title}
                        className="max-w-full max-h-full object-contain"
                      />
                    </Link>

                    <Link
                      href={`/store/${p.id}`}
                      className="text-[12px] font-[600] text-[#292A33] leading-[19px] line-clamp-2 min-h-[38px] text-center"
                    >
                      {p.title}
                    </Link>

                    <div className="text-center min-h-[22px]">
                      {isUnavailable ? (
                        <span className="text-[11px] text-[#6F7285]">
                          {p.availabilityLabel || "ناموجود"}
                        </span>
                      ) : (
                        <span className="text-[12px] font-[700] text-[#F57313] faNum">
                          {formatPrice(effectivePrice)}{" "}
                          <span className="text-[10px] font-[400] text-[#6F7285]">
                            تومان
                          </span>
                        </span>
                      )}
                    </div>

                    {isUnavailable ? (
                      <Link
                        href={`/store/${p.id}`}
                        className="w-full h-[38px] rounded-[9px] bg-[#F4F5FA] text-[#292A33] text-[11px] font-[500] flex items-center justify-center"
                      >
                        مشاهده
                      </Link>
                    ) : (
                      <button
                        type="button"
                        disabled={addingId === p.id}
                        onClick={() => handleAddToCart(p.id)}
                        className="w-full h-[38px] rounded-[9px] bg-[#F57313] text-white text-[11px] font-[500] flex items-center justify-center cursor-pointer"
                      >
                        {addedFeedbackId === p.id ? "اضافه شد ✓" : "افزودن به سبد"}
                      </button>
                    )}
                  </div>
                );
              })}
            </div>
          </div>
        </div>

        {/* SPECIFICATION COMPARISON GROUPS — Figma 1442:9659 & 1442:9741 */}
        {isLoading && selectedIds.length > 0 ? (
          <div className="w-full h-[320px] rounded-[20px] bg-[#F4F5FA] animate-pulse" />
        ) : products.length === 0 ? (
          <div className="bg-white border border-[#E6E7EF] rounded-[20px] py-[48px] px-[20px] text-center flex flex-col items-center gap-[14px]">
            <h1 className="text-[18px] font-[700] text-[#292A33]">
              مقایسه تخصصی محصولات دای‌تک
            </h1>
            <p className="text-[13px] text-[#6F7285] max-w-[520px] leading-[26px]">
              تا ۴ محصول را به‌صورت هم‌زمان انتخاب کنید و مشخصات فنی، روشنایی، رزولوشن، گارانتی و قیمت آن‌ها را کنار هم مقایسه نمایید.
            </p>
            <button
              type="button"
              onClick={() => setModalOpen(true)}
              className="mt-[6px] px-[24px] h-[46px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] text-white text-[13px] font-[600] inline-flex items-center gap-[8px] cursor-pointer transition-colors"
            >
              <span>انتخاب اولین محصول برای مقایسه</span>
            </button>
          </div>
        ) : (
          specGroups.map((group) => {
            const visibleRows = onlyDifferences
              ? (group.rows || []).filter((r) => r.hasDifference)
              : group.rows || [];

            if (visibleRows.length === 0) return null;

            return (
              <div key={group.groupName} className="flex flex-col gap-[16px]">
                <div className="flex items-center gap-[10px]">
                  <span className="w-[10px] h-[10px] rounded-[3px] bg-[#F57313] shrink-0" />
                  <h2 className="text-[16px] lg:text-[18px] font-[700] text-[#292A33]">
                    {group.groupName}
                  </h2>
                </div>

                <div className="bg-white border border-[#E6E7EF] rounded-[20px] overflow-x-auto overscroll-x-contain">
                  <div
                    className="divide-y divide-[#F1F2F7] px-[16px] lg:px-[30px]"
                    style={{
                      minWidth:
                        products.length > 2 ? `${products.length * 176}px` : "100%",
                    }}
                  >
                    {visibleRows.map((row) => (
                      <div key={row.name} className="py-[18px] lg:py-[22px]">
                        <div className="flex items-center gap-[8px] mb-[12px]">
                          <span className="text-[12px] lg:text-[13px] font-[600] text-[#6F7285]">
                            {row.name}
                          </span>
                          {row.hasDifference && products.length >= 2 && (
                            <span
                              className="inline-block w-[6px] h-[6px] rounded-full bg-[#F57313]"
                              title="دارای تفاوت بین محصولات"
                            />
                          )}
                        </div>

                        {/* Desktop 4-col grid aligned with top product cards; Mobile side-by-side columns */}
                        <div
                          className={`grid gap-[14px] lg:grid-cols-4 lg:gap-[24px] ${
                            products.length === 1
                              ? "grid-cols-1"
                              : products.length === 2
                              ? "grid-cols-2"
                              : products.length === 3
                              ? "grid-cols-3"
                              : "grid-cols-4"
                          }`}
                        >
                          {desktopSlots.map((slot, idx) => {
                            if (slot.type === "empty") {
                              return (
                                <div
                                  key={`empty-cell-${idx}`}
                                  className="hidden lg:block text-[13px] text-[#C8CAD6]"
                                >
                                  —
                                </div>
                              );
                            }
                            const cellVal = row.values?.[idx] || "—";
                            return (
                              <div
                                key={`${row.name}-${slot.product.id}`}
                                className="text-[12px] lg:text-[13px] font-[500] text-[#292A33] leading-[24px] break-words"
                              >
                                <span className="lg:hidden block text-[10px] text-[#9FA2B4] mb-[2px] truncate">
                                  {slot.product.title}
                                </span>
                                {cellVal}
                              </div>
                            );
                          })}
                        </div>
                      </div>
                    ))}
                  </div>
                </div>
              </div>
            );
          })
        )}
      </section>

      {/* RELATED PRODUCTS SLIDER — Figma 1442:9052 */}
      {relatedProducts.length > 0 && (
        <section className="flex flex-col gap-[20px]">
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-[10px]">
              <span className="w-[10px] h-[10px] rounded-[3px] bg-[#F57313] shrink-0" />
              <h2 className="text-[16px] lg:text-[18px] font-[700] text-[#292A33]">
                محصولات مرتبط
              </h2>
            </div>
            <Link
              href="/store"
              className="text-[12px] font-[500] text-[#F57313] hover:underline"
            >
              مشاهده همه محصولات
            </Link>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-[16px]">
            {relatedProducts.slice(0, 4).map((rp) => {
              const effPrice = Number(rp.effectivePrice || rp.off || rp.price || 0);
              return (
                <div
                  key={rp.id}
                  className="bg-white border border-[#E6E7EF] hover:border-[#F57313]/50 rounded-[18px] p-[16px] flex flex-col justify-between gap-[12px] transition-all"
                >
                  <Link
                    href={`/store/${rp.id}`}
                    className="w-full h-[170px] rounded-[12px] bg-[#FAFAFD] flex items-center justify-center p-[10px]"
                  >
                    <img
                      src={rp.image || "/images/blog1.png"}
                      alt={rp.title}
                      className="max-w-full max-h-full object-contain"
                    />
                  </Link>
                  <Link
                    href={`/store/${rp.id}`}
                    className="text-[13px] font-[600] text-[#292A33] hover:text-[#F57313] leading-[22px] line-clamp-2 min-h-[44px] text-center"
                  >
                    {rp.title}
                  </Link>
                  <div className="text-center">
                    <span className="text-[14px] font-[700] text-[#292A33] faNum">
                      {formatPrice(effPrice)}{" "}
                      <span className="text-[11px] font-[400] text-[#6F7285]">تومان</span>
                    </span>
                  </div>
                  <div className="flex items-center gap-[8px]">
                    <Link
                      href={`/store/${rp.id}`}
                      className="flex-1 h-[40px] rounded-[10px] bg-[#F4F5FA] hover:bg-[#E6E7EF] text-[#292A33] text-[12px] font-[500] flex items-center justify-center transition-colors"
                    >
                      مشاهده و خرید
                    </Link>
                    {products.length < MAX_SLOTS && (
                      <button
                        type="button"
                        onClick={() => handleAddProduct(rp.id)}
                        className="px-[12px] h-[40px] rounded-[10px] bg-[#FEF1E7] hover:bg-[#F57313] text-[#F57313] hover:text-white text-[12px] font-[600] transition-colors cursor-pointer whitespace-nowrap"
                      >
                        + مقایسه
                      </button>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        </section>
      )}

      {/* SEO EXPANDABLE COPY — Figma 1442:9138 */}
      <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-[20px] lg:p-[28px] text-right">
        <p
          className={`text-[13px] text-[#6F7285] leading-[28px] ${
            seoExpanded ? "" : "line-clamp-3"
          }`}
        >
          مقایسه دقیق مشخصات فنی ویدئو پروژکتورها و تجهیزات نمایشی پیش از خرید به شما کمک می‌کند بهترین دستگاه را متناسب با متراژ فضا، شدت روشنایی محیط، رزولوشن تصویر و بودجه خود انتخاب کنید. در صفحه مقایسه دای‌تک می‌توانید تا چهار محصول مختلف را در کنار هم قرار دهید، تفاوت‌های کلیدی مانند تکنولوژی نمایش (3LCD یا DLP)، کنتراست، شدت روشنایی بر حسب انسی لومن، نوع منبع نور و شرایط گارانتی را بررسی کرده و با اطمینان کامل سفارش خود را ثبت نمایید.
        </p>
        <button
          type="button"
          onClick={() => setSeoExpanded((v) => !v)}
          className="mt-[12px] inline-flex items-center gap-[6px] text-[13px] font-[600] text-[#F57313] hover:opacity-80 cursor-pointer"
        >
          <span>{seoExpanded ? "نمایش کمتر" : "بیشتر بخوانید"}</span>
          <svg
            width="14"
            height="14"
            viewBox="0 0 24 24"
            fill="none"
            className={`transition-transform ${seoExpanded ? "rotate-180" : ""}`}
          >
            <path
              d="M6 9L12 15L18 9"
              stroke="currentColor"
              strokeWidth="1.8"
              strokeLinecap="round"
              strokeLinejoin="round"
            />
          </svg>
        </button>
      </section>

      {/* SELECT PRODUCT FOR COMPARE MODAL */}
      <SelectCompareProductModal
        isOpen={modalOpen}
        onClose={() => setModalOpen(false)}
        selectedIds={selectedIds}
        onSelectProduct={handleAddProduct}
      />
    </main>
  );
}
