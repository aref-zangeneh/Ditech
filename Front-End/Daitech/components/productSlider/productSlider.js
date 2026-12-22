"use client";

import React, { useMemo, useState } from "react";
import Link from "next/link";
import Image from "next/image";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation, Mousewheel } from "swiper/modules";

import leftArrow from "../../public/images/icon/left-arrow-orange.svg";
import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";
import ProductCard from "../productCard/productCard";
import { useProducts } from "@/hooks/useProducts";

const ProductSlider = ({
  title = "جدیدترین محصولات",
  href = "/store?sort=latest",
  bannerSrc = "/images/new-product-banner.png",
  bannerAlt = "تازه‌های دای‌تک",
  sliderId = "newest",
  category = "",
  sort = "latest",
}) => {
  const [prevBtn, setPrevBtn] = useState(null);
  const [nextBtn, setNextBtn] = useState(null);

  const {
    data: primaryData,
    isLoading: primaryLoading,
    isError: primaryError,
  } = useProducts({
    page: 1,
    pageSize: 12,
    sort,
    filters: category ? { category: [category] } : {},
  });

  const { data: allData, isLoading: allLoading } = useProducts({
    page: 1,
    pageSize: 12,
    sort: "latest",
    filters: {},
  });

  const primaryProducts = Array.isArray(primaryData?.products)
    ? primaryData.products
    : [];
  const allProducts = Array.isArray(allData?.products) ? allData.products : [];

  // Always keep category's matching products first, then fill up to 8 unique products so every row is full and scrollable
  const products = useMemo(() => {
    if (!category) return primaryProducts;
    if (primaryProducts.length >= 6) return primaryProducts;

    const seen = new Set(primaryProducts.map((p) => p.id));
    const extras = allProducts.filter((p) => !seen.has(p.id));
    return [...primaryProducts, ...extras].slice(0, 8);
  }, [category, primaryProducts, allProducts]);

  const isLoading = primaryLoading || (Boolean(category) && primaryProducts.length < 6 && allLoading);

  if (!isLoading && (primaryError && allProducts.length === 0)) {
    return null;
  }

  if (!isLoading && products.length === 0) {
    return null;
  }

  return (
    <section
      className="w-full max-w-[1340px] mx-auto px-4 yekanImp"
      aria-label={title}
    >
      <div className="flex flex-col gap-5 lg:gap-6">
        {/* Section Header */}
        <div className="flex items-center justify-between gap-3">
          <div className="flex items-center gap-2.5 lg:gap-4">
            <div className="flex items-center gap-2.5">
              <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
              <h2 className="font-[600] text-[16px] lg:text-[18px] text-[#292A33] whitespace-nowrap">
                {title}
              </h2>
            </div>

            <Link
              href={href}
              className="bg-[#FFF3EB] hover:bg-[#FFE6D5] py-[6px] px-[11px] rounded-[130px] flex items-center gap-[5px] transition-colors shrink-0"
            >
              <span className="font-[400] text-[11px] lg:text-[13px] text-[#F57313] whitespace-nowrap">
                مشاهده بیشتر
              </span>
              <Image
                src={leftArrow}
                alt="مشاهده بیشتر"
                width={10}
                height={10}
                className="w-[10px] h-[10px]"
              />
            </Link>
          </div>

          {/* Desktop Slider Controls */}
          <div className="hidden lg:flex items-center gap-1.5">
            <button
              ref={setPrevBtn}
              type="button"
              aria-label={`${title} قبلی`}
              className={`custom-next-${sliderId} w-[40px] h-[40px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors disabled:opacity-40`}
            >
              <Image src={arrowRight} alt="قبلی" />
            </button>
            <button
              ref={setNextBtn}
              type="button"
              aria-label={`${title} بعدی`}
              className={`custom-prev-${sliderId} w-[40px] h-[40px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors disabled:opacity-40`}
            >
              <Image src={arrowLeft} alt="بعدی" />
            </button>
          </div>
        </div>

        {/* Loading Skeleton */}
        {isLoading ? (
          <>
            <div className="hidden lg:flex items-stretch gap-4 h-[360px]">
              <div className="w-[255px] h-[360px] rounded-[20px] bg-[#F1F1FB] animate-pulse shrink-0" />
              <div className="flex-1 grid grid-cols-3 xl:grid-cols-4 gap-4">
                {[0, 1, 2, 3].map((i) => (
                  <div
                    key={i}
                    className={`h-[360px] rounded-[18px] bg-[#F1F1FB] animate-pulse ${
                      i === 3 ? "hidden xl:block" : ""
                    }`}
                  />
                ))}
              </div>
            </div>
            <div className="flex lg:hidden gap-3 overflow-hidden h-[271px]">
              <div className="w-[174px] h-[271px] rounded-[12px] bg-[#F1F1FB] animate-pulse shrink-0" />
              <div className="w-[174px] h-[271px] rounded-[12px] bg-[#F1F1FB] animate-pulse shrink-0" />
              <div className="w-[174px] h-[271px] rounded-[12px] bg-[#F1F1FB] animate-pulse shrink-0 hidden sm:block" />
            </div>
          </>
        ) : (
          <>
            {/* Desktop Layout (lg+) — Fixed Right Banner + Scrollable 3/4-Card Slider */}
            <div className="hidden lg:flex items-start gap-4">
              <Link
                href={href}
                className="block w-[255px] h-[360px] rounded-[20px] overflow-hidden shrink-0 hover:opacity-95 transition-opacity"
                aria-label={`${bannerAlt} — ${title}`}
              >
                <Image
                  src={bannerSrc}
                  alt={bannerAlt}
                  width={255}
                  height={360}
                  className="w-full h-full object-cover"
                />
              </Link>

              <div className="flex-1 min-w-0">
                <Swiper
                  modules={[Navigation, Mousewheel]}
                  mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
                  grabCursor={true}
                  navigation={{
                    prevEl: prevBtn,
                    nextEl: nextBtn,
                  }}
                  slidesPerView={3}
                  spaceBetween={16}
                  grabCursor
                  breakpoints={{
                    1024: { slidesPerView: 3, spaceBetween: 16 },
                    1280: { slidesPerView: 4, spaceBetween: 16 },
                  }}
                  className="productSwiper w-full"
                >
                  {products.map((product) => (
                    <SwiperSlide key={`${sliderId}-${product.id}`}>
                      <ProductCard product={product} />
                    </SwiperSlide>
                  ))}
                </Swiper>
              </div>
            </div>

            {/* Mobile & Tablet Layout (< lg) — Banner as First Slide + Smooth Horizontal Scroll */}
            <div className="block lg:hidden">
              <Swiper
                modules={[Mousewheel]}
                mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
                grabCursor={true}
                slidesPerView="auto"
                spaceBetween={12}
                className="productSwiper w-full"
              >
                <SwiperSlide className="!w-[174px] sm:!w-[190px]">
                  <Link
                    href={href}
                    className="block w-full h-[271px] rounded-[12px] overflow-hidden"
                    aria-label={`${bannerAlt} — ${title}`}
                  >
                    <Image
                      src={bannerSrc}
                      alt={bannerAlt}
                      width={190}
                      height={271}
                      className="!w-full !h-full !object-cover"
                    />
                  </Link>
                </SwiperSlide>

                {products.map((product) => (
                  <SwiperSlide
                    key={`${sliderId}-m-${product.id}`}
                    className="!w-[174px] sm:!w-[195px]"
                  >
                    <ProductCard product={product} />
                  </SwiperSlide>
                ))}
              </Swiper>
            </div>
          </>
        )}
      </div>
    </section>
  );
};

export default ProductSlider;
