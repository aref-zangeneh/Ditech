"use client";
import React from "react";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/pagination";
import "swiper/css/navigation";
import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";

("./global.css");
import { Navigation, Pagination } from "swiper/modules";
import Image from "next/image";

const MainBanner = () => {
  return (
    <>
      <div className="relative lg:flex hidden">
        <Swiper
          modules={[Pagination, Navigation]}
          navigation={{
            prevEl: ".custom-next-banner ",
            nextEl: ".custom-prev-banner",
          }}
          spaceBetween={20}
          className="mySwiper"
        >
          <SwiperSlide></SwiperSlide>
          <SwiperSlide></SwiperSlide>
          <SwiperSlide></SwiperSlide>
        </Swiper>
        <div className="absolute bottom-[10px] flex justify-start gap-1 mx-[277px] ">
          <div className="custom-next-banner w-[44px] h-[44px] bg-[#F1F1FB] flex justify-center items-center rounded-[10px] cursor-pointer">
            <Image src={arrowRight} alt="next" />
          </div>
          <div className="custom-prev-banner w-[44px] h-[44px] bg-[#F1F1FB] flex justify-center items-center rounded-[10px] cursor-pointer">
            <Image src={arrowLeft} alt="prev" />
          </div>
        </div>
      </div>
      <div className="relative flex lg:hidden ">
        <Swiper
          modules={[Pagination, Navigation]}
          spaceBetween={20}
          className="swiperMobile"
        >
          <SwiperSlide className=""></SwiperSlide>
          <SwiperSlide></SwiperSlide>
          <SwiperSlide></SwiperSlide>
        </Swiper>
      </div>
    </>
  );
};

export default MainBanner;
