"use client";

import React, { useState, useMemo } from "react";
import Image from "next/image";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation, Mousewheel } from "swiper/modules";

import arrowLeft from "../../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../../public/images/icon/arrow-right-swiper.svg";
import ProductCard from "../../productCard/productCard";
import { useProducts } from "@/hooks/useProducts";

/**
 * Shared "محصولات پیشنهادی" 5-card slider matching Figma 555:3981 (Populated Cart)
 * and 603:1989 (Empty Cart) across Desktop & Mobile.
 */
export default function RecommendedProductsSlider({
  title = "محصولات پیشنهادی",
  excludeProductIds = [],
}) {
  const [prevBtn, setPrevBtn] = useState(null);
  const [nextBtn, setNextBtn] = useState(null);

  const { data, isLoading } = useProducts({
    page: 1,
    pageSize: 12,
    sort: "latest",
    filters: {},
  });

  const products = useMemo(() => {
    const all = Array.isArray(data?.products) ? data.products : [];
    if (!excludeProductIds || excludeProductIds.length === 0) return all;
    const excluded = new Set(excludeProductIds.map((id) => Number(id)));
    const filtered = all.filter((p) => !excluded.has(Number(p.id)));
    return filtered.length >= 5 ? filtered : all;
  }, [data, excludeProductIds]);

  return (
    <section className="space-y-5 lg:space-y-6 yekanImp" aria-label={title}>
      <div className="flex items-center gap-[10px]">
        <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
        <h2 className="text-[16px] lg:text-[18px] font-[600] text-[#292A33]">
          {title}
        </h2>
      </div>

      {isLoading ? (
        <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-4">
          {[0, 1, 2, 3, 4].map((i) => (
            <div
              key={i}
              className={`h-[271px] lg:h-[360px] rounded-[14px] lg:rounded-[18px] bg-[#F1F1FB] animate-pulse ${
                i >= 2 ? "hidden sm:block" : ""
              } ${i >= 3 ? "sm:hidden lg:block" : ""}`}
            />
          ))}
        </div>
      ) : products.length === 0 ? null : (
        <>
          {/* Desktop (lg+): Flanking 44x44 Arrows + 5-Card Slider */}
          <div className="hidden lg:flex items-center gap-4">
            <button
              ref={setPrevBtn}
              type="button"
              aria-label="محصول پیشنهادی قبلی"
              className="w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors shrink-0 disabled:opacity-40"
            >
              <Image src={arrowRight} alt="قبلی" />
            </button>

            <div className="flex-1 min-w-0">
              <Swiper
                modules={[Navigation, Mousewheel]}
                mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
                grabCursor={true}
                navigation={{
                  prevEl: prevBtn,
                  nextEl: nextBtn,
                }}
                slidesPerView={4}
                spaceBetween={16}
                grabCursor
                breakpoints={{
                  1024: { slidesPerView: 4, spaceBetween: 16 },
                  1280: { slidesPerView: 5, spaceBetween: 16 },
                }}
                className="productSwiper w-full"
              >
                {products.map((product) => (
                  <SwiperSlide key={product.id}>
                    <ProductCard product={product} />
                  </SwiperSlide>
                ))}
              </Swiper>
            </div>

            <button
              ref={setNextBtn}
              type="button"
              aria-label="محصول پیشنهادی بعدی"
              className="w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors shrink-0 disabled:opacity-40"
            >
              <Image src={arrowLeft} alt="بعدی" />
            </button>
          </div>

          {/* Mobile & Tablet (< lg): Smooth Horizontal Cards */}
          <div className="block lg:hidden">
            <Swiper
              modules={[Mousewheel]}
              mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
              grabCursor={true}
              slidesPerView="auto"
              spaceBetween={12}
              className="productSwiper w-full"
            >
              {products.map((product) => (
                <SwiperSlide
                  key={product.id}
                  className="!w-[174px] sm:!w-[195px]"
                >
                  <ProductCard product={product} />
                </SwiperSlide>
              ))}
            </Swiper>
          </div>
        </>
      )}
    </section>
  );
}
