"use client";

import React, { useState } from "react";
import Image from "next/image";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation, Mousewheel } from "swiper/modules";

import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";
import ProductCard from "../productCard/productCard";

export default function RelatedProductsSlider({ products = [] }) {
  const [prevBtn, setPrevBtn] = useState(null);
  const [nextBtn, setNextBtn] = useState(null);

  if (!Array.isArray(products) || products.length === 0) return null;

  return (
    <section
      className="max-w-[1340px] mx-auto px-4 mt-12 space-y-5 yekanImp"
      aria-label="محصولات مرتبط"
    >
      <div className="flex items-center gap-2.5">
        <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
        <h2 className="text-[16px] lg:text-[18px] font-[600] text-[#292A33]">
          محصولات مرتبط
        </h2>
      </div>

      {/* Desktop (lg+): Flanking 44x44 Arrows + 5-Card Slider */}
      <div className="hidden lg:flex items-center gap-4">
        <button
          ref={setPrevBtn}
          type="button"
          aria-label="محصول مرتبط قبلی"
          className="w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors shrink-0 disabled:opacity-40"
        >
          <Image src={arrowRight} alt="قبلی" />
        </button>

        <div className="flex-1 min-w-0">
          <Swiper
            modules={[Navigation, Mousewheel]}
            mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
            grabCursor={true}
            navigation={{ prevEl: prevBtn, nextEl: nextBtn }}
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
          aria-label="محصول مرتبط بعدی"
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
    </section>
  );
}
