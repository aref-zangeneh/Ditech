"use client";
import React from "react";
import Image from "next/image";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation } from "swiper/modules";
import leftArrow from "../../public/images/icon/left-arrow-orange.svg";
("./global.css");
import banner from "../../public/images/new-product-banner.png";
import ProductCard from "../productCard/productCard";

const ProductSlider = () => {
  return (
    <>
      <div className="lg:flex hidden flex-col gap-[30px] mx-[277px]">
        <div className="flex gap-[10px] justify-start items-center">
          <div className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]"></div>
          <span className="font-[600] text-[18px] text-[#292A33]">
            جدیدترین محصولات
          </span>
          <div className="bg-[#FFF3EB] py-[6px] px-[11px] rounded-[130px] flex justify-center items-center gap-[5px]">
            <span className="font-[400] text-[13px] text-[#F57313]">
              مشاهده بیشتر
            </span>
            <Image src={leftArrow} alt="left-arrow-orange" />
          </div>
        </div>
        <div className="flex gap-4 items-center justify-center h-[360px]">
          <Image src={banner} alt="banner" width={255} height={360} />
          <Swiper
            modules={[Navigation]}
            slidesPerView={4}
            spaceBetween={10}
            className="productSwiper"
          >
            {[...Array(5)].map((_, index) => (
              <SwiperSlide key={index}>
                <ProductCard haveDiscount={index === 0} />
              </SwiperSlide>
            ))}
          </Swiper>
        </div>
      </div>
      <div className="lg:hidden flex flex-col gap-[30px] px-4">
        <div className="flex gap-[10px] justify-start items-center">
          <div className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]"></div>
          <span className="font-[600] text-[18px] text-[#292A33]">
            جدیدترین محصولات
          </span>
          <div className="bg-[#FFF3EB] py-[6px] px-[11px] rounded-[130px] flex justify-center items-center gap-[5px]">
            <span className="font-[400] text-[13px] text-[#F57313]">
              مشاهده بیشتر
            </span>
            <Image src={leftArrow} alt="left-arrow-orange" />
          </div>
        </div>
        <div className="flex gap-2 items-center justify-center h-[291px]">
          <Image src={banner} alt="banner" width={174} height={291} />
          <Swiper
            modules={[Navigation]}
            slidesPerView={1}
            spaceBetween={10}
            className="productSwiper"
          >
            {[...Array(5)].map((_, index) => (
              <SwiperSlide key={index}>
                <ProductCard haveDiscount={index === 0} />
              </SwiperSlide>
            ))}
          </Swiper>
        </div>
      </div>
    </>
  );
};

export default ProductSlider;
