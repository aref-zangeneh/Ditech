"use client";

import React, { useMemo, useState } from "react";
import Link from "next/link";
import Image from "next/image";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation, Mousewheel } from "swiper/modules";

import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";
import { useBatchAddToCart } from "@/hooks/useStorefront";
import { formatPrice } from "@/lib/formatPrice";

const FALLBACK_IMAGE = "/images/portable-projector.png";

export default function QuickAccessoriesSection({ products = [] }) {
  const [prevBtn, setPrevBtn] = useState(null);
  const [nextBtn, setNextBtn] = useState(null);
  const [selectedIds, setSelectedIds] = useState(() =>
    products.length > 0 ? [products[0].id] : []
  );
  const [bundleMsg, setBundleMsg] = useState(null);
  const batchAddToCart = useBatchAddToCart();

  const availableProducts = useMemo(
    () => (Array.isArray(products) ? products.filter((p) => p && p.id && !p.isOutOfStock) : []),
    [products]
  );

  if (availableProducts.length === 0) return null;

  const toggleItem = (id) => {
    setBundleMsg(null);
    setSelectedIds((prev) =>
      prev.includes(id) ? prev.filter((x) => x !== id) : [...prev, id]
    );
  };

  const selectedItems = availableProducts.filter((p) => selectedIds.includes(p.id));
  const totalPayable = selectedItems.reduce(
    (sum, p) => sum + Number(p.effectivePrice ?? p.price ?? 0),
    0
  );
  const totalDiscount = selectedItems.reduce((sum, p) => {
    const orig = Number(p.price || 0);
    const eff = Number(p.effectivePrice ?? p.price ?? 0);
    return sum + (orig > eff ? orig - eff : 0);
  }, 0);

  const handleAddSelected = async () => {
    if (selectedItems.length === 0) return;
    setBundleMsg(null);
    try {
      await batchAddToCart.mutateAsync(
        selectedItems.map((item) => ({ productId: item.id, quantity: 1 }))
      );
      setBundleMsg({
        ok: true,
        text: `${selectedItems.length.toLocaleString("fa-IR")} کالا با موفقیت به سبد خرید اضافه شد`,
      });
    } catch (err) {
      setBundleMsg({
        ok: false,
        text: err?.response?.data?.message || "خطا در افزودن کالاها به سبد خرید",
      });
    }
  };

  return (
    <section
      className="max-w-[1340px] mx-auto px-4 mt-10 space-y-5 yekanImp"
      aria-label="خرید سریع لوازم جانبی"
    >
      {/* Section Header — Matches Figma 793:6430 */}
      <div className="flex items-center gap-2.5">
        <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
        <h2 className="text-[16px] lg:text-[18px] font-[600] text-[#292A33]">
          خرید سریع لوازم جانبی
        </h2>
      </div>

      {/* Unified Outer White Card + Flanking Desktop Arrows — Matches Figma 793:6430 */}
      <div className="relative">
        <button
          ref={setPrevBtn}
          type="button"
          aria-label="لوازم جانبی قبلی"
          className="hidden xl:flex absolute -right-[58px] top-[34%] -translate-y-1/2 z-10 w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] justify-center items-center rounded-[10px] cursor-pointer transition-colors disabled:opacity-40"
        >
          <Image src={arrowRight} alt="قبلی" />
        </button>

        <button
          ref={setNextBtn}
          type="button"
          aria-label="لوازم جانبی بعدی"
          className="hidden xl:flex absolute -left-[58px] top-[34%] -translate-y-1/2 z-10 w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] justify-center items-center rounded-[10px] cursor-pointer transition-colors disabled:opacity-40"
        >
          <Image src={arrowLeft} alt="بعدی" />
        </button>

        <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-4 sm:p-6 lg:p-[30px] space-y-6 lg:space-y-7">
          {/* Borderless 4-Column Product Slider */}
          <Swiper
            modules={[Navigation, Mousewheel]}
            mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
            grabCursor={true}
            navigation={{ prevEl: prevBtn, nextEl: nextBtn }}
            slidesPerView={1.35}
            spaceBetween={16}
            grabCursor
            breakpoints={{
              480: { slidesPerView: 2.1, spaceBetween: 16 },
              768: { slidesPerView: 3, spaceBetween: 18 },
              1024: { slidesPerView: 4, spaceBetween: 18 },
            }}
            className="productSwiper w-full"
          >
            {availableProducts.map((item) => {
              const isSelected = selectedIds.includes(item.id);
              const origPrice = Number(item.price || 0);
              const effPrice = Number(item.effectivePrice ?? item.price ?? 0);
              const hasDiscount = origPrice > effPrice && effPrice > 0;
              const offPct =
                Number(item.offPercent) > 0
                  ? Math.round(Number(item.offPercent))
                  : hasDiscount
                  ? Math.round(((origPrice - effPrice) / origPrice) * 100)
                  : 0;

              return (
                <SwiperSlide key={item.id}>
                  <div className="w-full flex flex-col justify-between gap-3.5">
                    <div className="relative flex flex-col items-center gap-3">
                      {hasDiscount && offPct > 0 && (
                        <div className="absolute top-2 left-2 z-10 w-[46px] h-[46px] rounded-[10px] bg-[#F57313] text-white flex flex-col items-center justify-center leading-none">
                          <span className="text-[14px] font-[700]">
                            {offPct.toLocaleString("fa-IR")}٪
                          </span>
                          <span className="text-[9px] mt-0.5">تخفیف</span>
                        </div>
                      )}

                      <Link
                        href={`/store/${item.id}`}
                        className="w-full h-[180px] sm:h-[195px] flex items-center justify-center p-2"
                      >
                        <img
                          src={item.image || FALLBACK_IMAGE}
                          alt={item.title}
                          className="max-h-[168px] max-w-full w-auto h-auto object-contain rounded-[10px] transition-transform duration-200 hover:scale-[1.03]"
                        />
                      </Link>

                      <Link
                        href={`/store/${item.id}`}
                        className="text-[13px] font-[600] text-[#292A33] hover:text-[#F57313] text-center line-clamp-2 min-h-[38px] leading-[19px] px-1 transition-colors"
                      >
                        {item.title}
                      </Link>

                      <div className="flex items-center justify-center gap-2 flex-wrap min-h-[24px]">
                        {hasDiscount && (
                          <>
                            <span className="text-[12px] text-[#8E91A4] line-through">
                              {formatPrice(origPrice)}
                            </span>
                            <span className="w-[1px] h-[14px] bg-[#E6E7EF]" />
                          </>
                        )}
                        <div className="flex items-baseline gap-1 text-[#F57313]">
                          <span className="text-[15px] font-[700]">
                            {formatPrice(effPrice)}
                          </span>
                          <span className="text-[11px]">تومان</span>
                        </div>
                      </div>
                    </div>

                    {/* Select / Deselect Toggle Button — Matches Figma 793:6430 */}
                    <button
                      type="button"
                      onClick={() => toggleItem(item.id)}
                      aria-pressed={isSelected}
                      aria-label={isSelected ? `حذف ${item.title} از انتخاب` : `انتخاب ${item.title}`}
                      className={`w-full h-[44px] rounded-[10px] flex items-center justify-center cursor-pointer transition-colors ${
                        isSelected
                          ? "bg-[#F57313] text-white hover:bg-[#e0650a]"
                          : "bg-[#FFF3EB] text-[#F57313] hover:bg-[#FFE6D5]"
                      }`}
                    >
                      {isSelected ? (
                        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.2" strokeLinecap="round" strokeLinejoin="round">
                          <polyline points="20 6 9 17 4 12" />
                        </svg>
                      ) : (
                        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                          <line x1="12" y1="5" x2="12" y2="19" />
                          <line x1="5" y1="12" x2="19" y2="12" />
                        </svg>
                      )}
                    </button>
                  </div>
                </SwiperSlide>
              );
            })}
          </Swiper>

          {/* Inner Lavender-Gray Bundle Summary Bar — Matches Figma 793:6507 */}
          <div className="bg-[#F1F1FB] rounded-[14px] px-5 py-4 lg:px-7 lg:py-5 flex flex-col md:flex-row items-start md:items-center justify-between gap-4">
            <div className="flex flex-wrap items-center gap-6 sm:gap-10">
              <div className="space-y-1.5">
                <span className="block text-[13px] text-[#292A33]">
                  مجموع {selectedItems.length.toLocaleString("fa-IR")} کالای انتخاب شده:
                </span>
                <div className="flex items-baseline gap-1.5 text-[#F57313]">
                  <span className="text-[20px] lg:text-[22px] font-[700] leading-none">
                    {formatPrice(totalPayable)}
                  </span>
                  <span className="text-[12px]">تومان</span>
                </div>
              </div>

              <span className="hidden sm:block w-[1px] h-[50px] bg-[#DCDCE8]" />

              <div className="space-y-1.5">
                <span className="block text-[13px] text-[#292A33]">مجموع تخفیف:</span>
                <div className="flex items-baseline gap-1.5 text-[#F57313]">
                  <span className="text-[20px] lg:text-[22px] font-[700] leading-none">
                    {formatPrice(totalDiscount)}
                  </span>
                  <span className="text-[12px]">تومان</span>
                </div>
              </div>
            </div>

            <div className="w-full md:w-auto flex flex-col items-stretch md:items-end gap-2">
              <button
                type="button"
                disabled={selectedItems.length === 0 || batchAddToCart.isPending}
                onClick={handleAddSelected}
                className="w-full md:w-auto min-h-[50px] px-4 sm:px-6 lg:w-[336px] rounded-[10px] bg-[#292A33] hover:bg-[#1a1b22] disabled:bg-gray-300 text-white text-[12px] sm:text-[13px] font-[600] inline-flex items-center justify-center gap-2 sm:gap-2.5 text-center cursor-pointer transition-colors"
              >
                <span>
                  {batchAddToCart.isPending
                    ? "در حال افزودن..."
                    : "افزودن کالاهای انتخاب شده به سبد خرید"}
                </span>
                <svg
                  width="20"
                  height="20"
                  viewBox="0 0 24 24"
                  fill="none"
                  stroke="#F57313"
                  strokeWidth="2"
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  className="shrink-0"
                >
                  <circle cx="9" cy="20" r="1.5" />
                  <circle cx="17" cy="20" r="1.5" />
                  <path d="M3 4h2l2.4 11.2a2 2 0 0 0 2 1.6h8.2a2 2 0 0 0 1.95-1.56L21 8H6.2" />
                </svg>
              </button>

              {bundleMsg && (
                <span
                  className={`text-[12px] ${
                    bundleMsg.ok ? "text-green-600" : "text-red-500"
                  }`}
                >
                  {bundleMsg.text}
                </span>
              )}
            </div>
          </div>
        </div>
      </div>
    </section>
  );
}
