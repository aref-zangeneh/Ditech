"use client";

import React, { useState, useEffect } from "react";
import Link from "next/link";
import Image from "next/image";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation, Autoplay, Mousewheel } from "swiper/modules";

import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";
import leftArrow from "../../public/images/icon/left-arrow-orange.svg";
import { useBrands } from "@/hooks/useBrands";

function BrandCard({ brand, compact = false }) {
  const initialImg =
    brand && typeof brand.image === "string" && brand.image.trim()
      ? brand.image.trim()
      : "";
  const [imgFailed, setImgFailed] = useState(false);

  useEffect(() => {
    setImgFailed(false);
  }, [initialImg]);

  if (!brand || !brand.name) {
    return null;
  }

  const showImage = Boolean(initialImg) && !imgFailed;
  const tooltip =
    brand.productCount > 0
      ? `${brand.name} (${Number(brand.productCount).toLocaleString("fa-IR")} کالا)`
      : brand.name;

  return (
    <Link
      href={`/store?brand=${encodeURIComponent(brand.name)}`}
      title={tooltip}
      aria-label={tooltip}
      className={`group w-full flex items-center justify-center bg-white border border-[#E6E7EF] hover:border-[#F57313] hover:shadow-[0px_4px_14px_rgba(41,42,51,0.06)] transition-all duration-200 overflow-hidden ${
        compact
          ? "h-[88px] rounded-[12px] px-3.5 py-3"
          : "h-[141px] rounded-[18px] px-5 py-4"
      }`}
    >
      {showImage ? (
        <img
          src={initialImg}
          alt={brand.name}
          loading="lazy"
          onError={() => setImgFailed(true)}
          className={`${
            compact
              ? "max-h-[42px] max-w-[126px]"
              : "max-h-[62px] max-w-[195px]"
          } w-auto h-auto object-contain transition-transform duration-200 group-hover:scale-105`}
        />
      ) : (
        <span
          className={`${
            compact ? "text-[17px]" : "text-[23px]"
          } font-[700] tracking-tight text-[#292A33] group-hover:text-[#F57313] transition-colors text-center leading-none select-none`}
        >
          {brand.name}
        </span>
      )}
    </Link>
  );
}

const Brands = () => {
  const { data, isLoading, isError } = useBrands();
  const brands = Array.isArray(data) ? data : [];

  if (!isLoading && (isError || brands.length === 0)) {
    return null;
  }

  return (
    <section
      className="w-full max-w-[1340px] mx-auto px-4 yekanImp"
      aria-label="برندهای معتبر"
    >
      <div className="flex flex-col gap-5">
        {/* Unified Section Header */}
        <div className="flex items-center justify-between gap-3">
          <div className="flex items-center gap-2.5 lg:gap-4">
            <div className="flex items-center gap-2.5">
              <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
              <h2 className="font-[600] text-[16px] lg:text-[18px] text-[#292A33] whitespace-nowrap">
                برندهای معتبر
              </h2>
            </div>

            <Link
              href="/brands"
              className="bg-[#FFF3EB] hover:bg-[#FFE6D5] py-[6px] px-[11px] rounded-[130px] flex items-center gap-[5px] transition-colors shrink-0"
            >
              <span className="font-[400] text-[11px] lg:text-[13px] text-[#F57313] whitespace-nowrap">
                مشاهده همه
              </span>
              <Image
                src={leftArrow}
                alt="مشاهده همه برندها"
                width={10}
                height={10}
                className="w-[10px] h-[10px]"
              />
            </Link>
          </div>
        </div>

        {/* Loading Skeleton */}
        {isLoading ? (
          <>
            <div className="hidden lg:grid grid-cols-5 gap-4">
              {[0, 1, 2, 3, 4].map((i) => (
                <div
                  key={i}
                  className="h-[141px] rounded-[18px] bg-[#F1F1FB] animate-pulse"
                />
              ))}
            </div>
            <div className="flex lg:hidden gap-2.5 overflow-hidden">
              {[0, 1, 2].map((i) => (
                <div
                  key={i}
                  className="w-[160px] h-[88px] rounded-[12px] bg-[#F1F1FB] animate-pulse shrink-0"
                />
              ))}
            </div>
          </>
        ) : (
          <>
            {/* Desktop (lg+) — Matches Figma 356:4324 (side arrows + 5 wide 141px cards) */}
            <div className="hidden lg:flex items-center gap-4">
              <button
                type="button"
                aria-label="برند قبلی"
                className="custom-next-brand w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors shrink-0"
              >
                <Image src={arrowRight} alt="قبلی" />
              </button>

              <div className="flex-1 min-w-0">
                <Swiper
                  modules={[Navigation, Autoplay, Mousewheel]}
                  mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
                  grabCursor={true}
                  navigation={{
                    prevEl: ".custom-next-brand",
                    nextEl: ".custom-prev-brand",
                  }}
                  spaceBetween={16}
                  slidesPerView={4}
                  breakpoints={{
                    1024: { slidesPerView: 4, spaceBetween: 16 },
                    1280: { slidesPerView: 5, spaceBetween: 20 },
                  }}
                  autoplay={{
                    delay: 4500,
                    disableOnInteraction: false,
                    pauseOnMouseEnter: true,
                  }}
                  className="brandsSwiper w-full"
                >
                  {brands.map((brand) => (
                    <SwiperSlide key={brand.id} className="!flex">
                      <BrandCard brand={brand} />
                    </SwiperSlide>
                  ))}
                </Swiper>
              </div>

              <button
                type="button"
                aria-label="برند بعدی"
                className="custom-prev-brand w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors shrink-0"
              >
                <Image src={arrowLeft} alt="بعدی" />
              </button>
            </div>

            {/* Mobile & Tablet (< lg) — Matches Figma 972:8641 (160x88 horizontal cards) */}
            <div className="block lg:hidden">
              <Swiper
                modules={[Autoplay, Mousewheel]}
                mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
                grabCursor={true}
                spaceBetween={10}
                slidesPerView="auto"
                autoplay={{
                  delay: 4500,
                  disableOnInteraction: false,
                }}
                className="brandsSwiper w-full"
              >
                {brands.map((brand) => (
                  <SwiperSlide
                    key={brand.id}
                    className="!w-[160px] sm:!w-[172px] !flex"
                  >
                    <BrandCard brand={brand} compact />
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

export default Brands;
