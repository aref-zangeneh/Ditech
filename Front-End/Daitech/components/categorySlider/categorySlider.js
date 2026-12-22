"use client";

import React from "react";
import Link from "next/link";
import Image from "next/image";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation, Mousewheel } from "swiper/modules";
import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";
import { useCategories, flattenCategories } from "@/hooks/useCategories";

const CategorySlider = () => {
  const { data: tree = [], isLoading } = useCategories({ homepageOnly: true });
  const categories = flattenCategories(tree);

  return (
    <section className="w-full max-w-[1340px] mx-auto px-4 yekanImp">
      <div className="flex flex-col gap-5">
        {/* Figma Section Header */}
        <div className="flex flex-wrap items-center gap-2.5">
          <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
          <h2 className="font-[600] text-[16px] lg:text-[18px] text-[#292A33]">
            دنبال چی می‌گردی؟
          </h2>
          <span className="hidden sm:inline-block border-r border-[#E6E7EF] h-[14px]" />
          <span className="font-[400] text-[12px] lg:text-[13px] text-[#6F7285]">
            خرید انواع ویدیو پروژکتور و لوازم جانبی
          </span>
        </div>

        {/* Dynamic Figma Cards Slider */}
        {isLoading ? (
          <div className="grid grid-cols-2 sm:grid-cols-4 lg:grid-cols-7 gap-4">
            {Array.from({ length: 7 }).map((_, i) => (
              <div
                key={i}
                className="h-[210px] rounded-[20px] bg-[#F1F1FB] animate-pulse"
              />
            ))}
          </div>
        ) : categories.length === 0 ? null : (
          <div className="relative">
            {/* Desktop Navigation Arrows (Figma #F1F1FB rounded-[10px]) */}
            <button
              type="button"
              aria-label="دسته قبلی"
              className="custom-next-category hidden lg:flex absolute top-1/2 -right-5 z-20 -translate-y-1/2 w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] border border-[#E6E7EF]/60 justify-center items-center rounded-[10px] cursor-pointer transition-colors"
            >
              <Image src={arrowRight} alt="next" />
            </button>
            <button
              type="button"
              aria-label="دسته بعدی"
              className="custom-prev-category hidden lg:flex absolute top-1/2 -left-5 z-20 -translate-y-1/2 w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] border border-[#E6E7EF]/60 justify-center items-center rounded-[10px] cursor-pointer transition-colors"
            >
              <Image src={arrowLeft} alt="prev" />
            </button>

            <Swiper
              modules={[Navigation, Mousewheel]}
              mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
              grabCursor={true}
              navigation={{
                prevEl: ".custom-next-category",
                nextEl: ".custom-prev-category",
              }}
              spaceBetween={16}
              slidesPerView={Math.min(2.2, categories.length)}
              breakpoints={{
                480: { slidesPerView: Math.min(3, categories.length), spaceBetween: 16 },
                768: { slidesPerView: Math.min(4, categories.length), spaceBetween: 18 },
                1024: { slidesPerView: Math.min(6, categories.length), spaceBetween: 18 },
                1280: { slidesPerView: Math.min(7, categories.length), spaceBetween: 20 },
              }}
              className="categorySwiper"
            >
              {categories.map((cat) => (
                <SwiperSlide key={cat.id}>
                  <Link
                    href={`/store?category=${encodeURIComponent(cat.name)}`}
                    className="w-full group flex flex-col justify-between items-center h-[190px] lg:h-[225px] rounded-[20px] border border-[#E6E7EF] bg-white hover:bg-[#F57313] hover:border-[#F57313] overflow-hidden transition-all duration-300 shadow-[0_1px_2px_rgba(0,0,0,0.03)] hover:shadow-md"
                  >
                    {/* Title — Exact Figma 350:2292 */}
                    <div className="pt-6 lg:pt-8 px-3 text-center z-10">
                      <h3 className="text-[14px] lg:text-[15px] font-[500] text-[#292A33] group-hover:text-white transition-colors truncate max-w-full">
                        {cat.name}
                      </h3>
                    </div>

                    {/* Product Cutout Image at Bottom */}
                    <div className="w-full h-[110px] lg:h-[130px] flex items-end justify-center px-2 pb-1">
                      <img
                        src={cat.image || "/images/categories/khanegi_projector.png"}
                        alt={cat.name}
                        className="max-h-full max-w-full object-contain object-bottom mix-blend-multiply group-hover:scale-105 transition-transform duration-300"
                      />
                    </div>
                  </Link>
                </SwiperSlide>
              ))}
            </Swiper>
          </div>
        )}
      </div>
    </section>
  );
};

export default CategorySlider;
