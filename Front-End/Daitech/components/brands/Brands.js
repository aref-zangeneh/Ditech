"use client";

import React from "react";
import Link from "next/link";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation, Autoplay } from "swiper/modules";
import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";
import Image from "next/image";
import { useBrands } from "@/hooks/useBrands";

function BrandCard({ brand, compact = false }) {
  return (
    <Link
      href={`/store?brand=${encodeURIComponent(brand.name)}`}
      className={`group flex flex-col items-center justify-center bg-white border border-[#E6E7EF] hover:border-[#F57313] hover:shadow-sm rounded-[16px] transition-all px-4 ${
        compact ? "h-[96px] gap-1" : "h-[146px] gap-2"
      }`}
    >
      {brand.image ? (
        <img
          src={brand.image}
          alt={brand.name}
          className={`${
            compact ? "max-h-[42px]" : "max-h-[68px]"
          } w-auto object-contain transition-transform group-hover:scale-105`}
        />
      ) : (
        <span
          className={`${
            compact ? "text-[16px]" : "text-[20px]"
          } font-[700] text-[#292A33] group-hover:text-[#F57313] transition-colors`}
        >
          {brand.name}
        </span>
      )}
      <div className="flex items-center gap-1.5 text-[11px] text-[#6F7285] group-hover:text-[#F57313] faNum">
        <span className="font-[500]">{brand.name}</span>
        {brand.productCount > 0 && (
          <span className="bg-[#F1F1FB] group-hover:bg-[#FFF3EB] px-2 py-0.5 rounded-full text-[10px]">
            {brand.productCount} کالا
          </span>
        )}
      </div>
    </Link>
  );
}

const Brands = () => {
  const { data: brands = [], isLoading } = useBrands();

  if (isLoading || brands.length === 0) {
    return null;
  }

  return (
    <section className="yekanImp">
      <div className="lg:flex hidden flex-col relative max-w-[1340px] mx-auto px-4 gap-4 w-full">
        <div className="flex items-center justify-between">
          <h2 className="text-[18px] font-[600] text-[#292A33]">
            برندهای معتبر فروشگاه
          </h2>
          <Link
            href="/brands"
            className="text-[13px] text-[#F57313] hover:underline font-[500]"
          >
            مشاهده همه برندها ‹
          </Link>
        </div>

        <div className="relative">
          <div className="custom-prev-brand absolute top-1/2 left-[-22px] z-30 transform -translate-y-1/2 w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer">
            <Image src={arrowLeft} alt="prev" />
          </div>
          <div className="custom-next-brand absolute top-1/2 right-[-22px] z-30 transform -translate-y-1/2 w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer">
            <Image src={arrowRight} alt="next" />
          </div>
          <Swiper
            modules={[Navigation, Autoplay]}
            navigation={{
              prevEl: ".custom-next-brand",
              nextEl: ".custom-prev-brand",
            }}
            spaceBetween={16}
            slidesPerView={Math.min(5, brands.length)}
            autoplay={{ delay: 4500, disableOnInteraction: false }}
            className="brandsSwiper"
          >
            {brands.map((brand) => (
              <SwiperSlide key={brand.id}>
                <BrandCard brand={brand} />
              </SwiperSlide>
            ))}
          </Swiper>
        </div>
      </div>

      <div className="flex lg:hidden flex-col px-4 gap-3">
        <div className="flex items-center justify-between">
          <h2 className="text-[15px] font-[600] text-[#292A33]">برندهای معتبر</h2>
          <Link href="/brands" className="text-[12px] text-[#F57313]">
            همه برندها ‹
          </Link>
        </div>
        <Swiper
          modules={[Navigation, Autoplay]}
          spaceBetween={12}
          slidesPerView={2.3}
          breakpoints={{
            540: { slidesPerView: 3.2, spaceBetween: 12 },
            768: { slidesPerView: 4.5, spaceBetween: 14 },
          }}
          autoplay={{ delay: 4500 }}
          className="brandsSwiper w-full"
        >
          {brands.map((brand) => (
            <SwiperSlide key={brand.id}>
              <BrandCard brand={brand} compact />
            </SwiperSlide>
          ))}
        </Swiper>
      </div>
    </section>
  );
};

export default Brands;
