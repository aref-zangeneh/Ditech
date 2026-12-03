"use client";

import React from "react";
import Link from "next/link";
import Image from "next/image";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation } from "swiper/modules";

import leftArrow from "../../public/images/icon/left-arrow-orange.svg";
import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";
import banner from "../../public/images/new-product-banner.png";
import ProductCard from "../productCard/productCard";
import { useProducts } from "@/hooks/useProducts";

const ProductSlider = () => {
  const { data, isLoading, isError } = useProducts({
    page: 1,
    pageSize: 10,
    sort: "latest",
    filters: {},
  });

  const products = Array.isArray(data?.products) ? data.products : [];

  if (!isLoading && (isError || products.length === 0)) {
    return null;
  }

  return (
    <section
      className="w-full max-w-[1340px] mx-auto px-4 yekanImp"
      aria-label="جدیدترین محصولات"
    >
      <div className="flex flex-col gap-5 lg:gap-6">
        {/* Section Header (Matches Figma 350:2460 & 972:8285) */}
        <div className="flex items-center justify-between gap-3">
          <div className="flex items-center gap-2.5 lg:gap-4">
            <div className="flex items-center gap-2.5">
              <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
              <h2 className="font-[600] text-[16px] lg:text-[18px] text-[#292A33] whitespace-nowrap">
                جدیدترین محصولات
              </h2>
            </div>

            <Link
              href="/store?sort=latest"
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
              type="button"
              aria-label="محصول جدید قبلی"
              className="custom-next-newest w-[40px] h-[40px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors"
            >
              <Image src={arrowRight} alt="قبلی" />
            </button>
            <button
              type="button"
              aria-label="محصول جدید بعدی"
              className="custom-prev-newest w-[40px] h-[40px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors"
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
            {/* Desktop Layout (lg+) — Fixed Right Banner + 3/4-Card Slider */}
            <div className="hidden lg:flex items-start gap-4">
              <Link
                href="/store?sort=latest"
                className="block w-[255px] h-[360px] rounded-[20px] overflow-hidden shrink-0 hover:opacity-95 transition-opacity"
                aria-label="تازه‌های دای‌تک — مشاهده جدیدترین محصولات"
              >
                <Image
                  src={banner}
                  alt="تازه‌های دای‌تک"
                  width={255}
                  height={360}
                  className="w-full h-full object-cover"
                />
              </Link>

              <div className="flex-1 min-w-0">
                <Swiper
                  modules={[Navigation]}
                  navigation={{
                    nextEl: ".custom-prev-newest",
                    prevEl: ".custom-next-newest",
                  }}
                  slidesPerView={3}
                  spaceBetween={16}
                  breakpoints={{
                    1024: { slidesPerView: 3, spaceBetween: 16 },
                    1280: { slidesPerView: 4, spaceBetween: 16 },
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
            </div>

            {/* Mobile & Tablet Layout (< lg) — Banner as First Slide + Smooth Horizontal Scroll (Matches Figma 972:8284) */}
            <div className="block lg:hidden">
              <Swiper
                slidesPerView="auto"
                spaceBetween={12}
                className="productSwiper w-full"
              >
                <SwiperSlide className="!w-[174px] sm:!w-[190px]">
                  <Link
                    href="/store?sort=latest"
                    className="block w-full h-[271px] rounded-[12px] overflow-hidden"
                    aria-label="تازه‌های دای‌تک — مشاهده جدیدترین محصولات"
                  >
                    <Image
                      src={banner}
                      alt="تازه‌های دای‌تک"
                      width={190}
                      height={271}
                      className="!w-full !h-full !object-cover"
                    />
                  </Link>
                </SwiperSlide>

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
      </div>
    </section>
  );
};

export default ProductSlider;
