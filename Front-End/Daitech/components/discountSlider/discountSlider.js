"use client";

import React from "react";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation } from "swiper/modules";
import Image from "next/image";

import discount from "../../public/images/icon/discount.svg";
import leftArrow from "../../public/images/icon/left-arrow-orange.svg";
import DiscountCard from "../discountCard/discountCard";
import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";

const DiscountSlider = () => {
  return (
    <>
      <div className="relative lg:flex hidden flex-col mx-[17px]">
        <div className="flex gap-[10px] justify-start items-center mx-[277px]">
          <Image src={discount} alt="discount" />
          <span className="font-[600] text-[18px] text-[#292A33]">
            از تخفیف‌ها جا نمون!
          </span>
          <div className="bg-[#FFF3EB] py-[6px] px-[11px] rounded-[130px] flex justify-center items-center gap-[5px]">
            <span className="font-[400] text-[13px] text-[#F57313]">
              مشاهده بیشتر
            </span>
            <Image src={leftArrow} alt="left-arrow-orange" />
          </div>
        </div>

        <Swiper
          modules={[Navigation]}
          navigation={{
            nextEl: ".custom-prev-discount",
            prevEl: ".custom-next-discount",
          }}
          slidesPerView={3.5}
          spaceBetween={20}
          className="discountSwiper h-[100%]"
        >
          {[...Array(5)].map((_, index) => (
            <SwiperSlide key={index} className=" bg-red-700 h-[100%]">
              <DiscountCard />
            </SwiperSlide>
          ))}
          <div className="flex justify-start gap-1 mx-[277px] my-3">
            <div className="custom-next-discount w-[44px] h-[44px] bg-[#F1F1FB] flex justify-center items-center rounded-[10px] cursor-pointer">
              <Image src={arrowRight} alt="next" />
            </div>
            <div className="custom-prev-discount w-[44px] h-[44px] bg-[#F1F1FB] flex justify-center items-center rounded-[10px] cursor-pointer">
              <Image src={arrowLeft} alt="prev" />
            </div>
          </div>
        </Swiper>
      </div>


      {/* <div className=" flex lg:hidden flex-col px-4 pt-[30px]">
        <div className="flex gap-[10px] justify-start items-center">
          <Image src={discount} alt="discount" />
          <span className="font-[600] text-[18px] text-[#292A33]">
            از تخفیف‌ها جا نمون!
          </span>
          <div className="bg-[#FFF3EB] py-[6px] px-[11px] rounded-[130px] flex justify-center items-center gap-[5px]">
            <span className="font-[400] text-[13px] text-[#F57313]">
              مشاهده بیشتر
            </span>
            <Image src={leftArrow} alt="left-arrow-orange" />
          </div>
        </div>

        <Swiper
          modules={[Navigation]}
          slidesPerView={1.19}
          spaceBetween={20}
          className="discountSwiper h-[100%]"
        >
          {[...Array(5)].map((_, index) => (
            <SwiperSlide key={index} className="h-[100%]">
              <DiscountCard />
            </SwiperSlide>
          ))}
        </Swiper>
      </div> */}
    </>
  );
};

export default DiscountSlider;
