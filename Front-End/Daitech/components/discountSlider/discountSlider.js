"use client";

import React, { useState } from "react";
import Link from "next/link";
import Image from "next/image";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import "swiper/css/pagination";
import { Navigation, Pagination, Mousewheel } from "swiper/modules";

import discount from "../../public/images/icon/discount.svg";
import leftArrow from "../../public/images/icon/left-arrow-orange.svg";
import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";
import DiscountCard from "../discountCard/discountCard";
import { useOffers } from "@/hooks/useOffers";

const DiscountSlider = () => {
  const { data: offers = [], isLoading } = useOffers();
  const [paginationEl, setPaginationEl] = useState(null);

  if (!isLoading && offers.length === 0) {
    return null;
  }

  return (
    <section className="w-full max-w-[1340px] mx-auto px-4 yekanImp">
      <div className="flex flex-col gap-5">
        {/* Figma Section Header */}
        <div className="flex items-center justify-between gap-3">
          <div className="flex flex-wrap items-center gap-2 sm:gap-2.5">
            <Image src={discount} alt="discount" width={24} height={24} className="shrink-0" />
            <h2 className="font-[600] text-[15px] sm:text-[16px] lg:text-[18px] text-[#292A33] whitespace-nowrap">
              از تخفیف‌ها جا نمون!
            </h2>
            <Link
              href="/offers"
              className="bg-[#FFF3EB] hover:bg-[#FFE6D5] py-[5px] px-[11px] rounded-full flex items-center gap-1.5 transition-colors shrink-0"
            >
              <span className="font-[500] text-[11px] sm:text-[12px] lg:text-[13px] text-[#F57313] whitespace-nowrap">
                مشاهده بیشتر
              </span>
              <Image src={leftArrow} alt="more" width={10} height={10} />
            </Link>
          </div>
        </div>

        {/* Dynamic Discount Cards Slider */}
        {isLoading ? (
          <div className="grid grid-cols-1 lg:grid-cols-2 gap-5">
            <div className="h-[340px] rounded-[18px] bg-[#F1F1FB] animate-pulse" />
            <div className="h-[340px] rounded-[18px] bg-[#F1F1FB] animate-pulse hidden lg:block" />
          </div>
        ) : (
          <div>
            <Swiper
              modules={[Navigation, Pagination, Mousewheel]}
              mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
              grabCursor={true}
              navigation={{
                nextEl: ".custom-prev-discount",
                prevEl: ".custom-next-discount",
              }}
              pagination={{
                el: paginationEl,
                clickable: true,
              }}
              spaceBetween={20}
              slidesPerView={1.08}
              breakpoints={{
                768: { slidesPerView: 1.4, spaceBetween: 20 },
                1024: { slidesPerView: 2, spaceBetween: 20 },
                1280: { slidesPerView: 2.1, spaceBetween: 22 },
              }}
              className="discountSwiper w-full !pb-2"
            >
              {offers.map((offer) => (
                <SwiperSlide key={offer.id} className="h-auto pb-2">
                  <DiscountCard offer={offer} />
                </SwiperSlide>
              ))}
            </Swiper>

            {/* Bottom Controls Bar: Arrows (Right) + Pagination Dots (Left) — Matches Figma 369:2718 */}
            <div className="mt-4 flex items-center justify-between">
              <div className="hidden lg:flex items-center gap-1.5">
                <button
                  type="button"
                  aria-label="تخفیف قبلی"
                  className="custom-next-discount w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors"
                >
                  <Image src={arrowRight} alt="next" />
                </button>
                <button
                  type="button"
                  aria-label="تخفیف بعدی"
                  className="custom-prev-discount w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors"
                >
                  <Image src={arrowLeft} alt="prev" />
                </button>
              </div>

              <div ref={setPaginationEl} className="discount-pagination mx-auto lg:mx-0" />
            </div>
          </div>
        )}
      </div>
    </section>
  );
};

export default DiscountSlider;
