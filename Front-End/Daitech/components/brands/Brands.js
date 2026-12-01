"use client";

import React from "react";
import sony from "../../public/images/sony.png";
import acer from "../../public/images/acer.png";
import panasonic from "../../public/images/panasonic.png";
import xiaomi from "../../public/images/xiaomi.png";
import epson from "../../public/images/epson.png";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation, Autoplay } from "swiper/modules";
import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";
import Image from "next/image";

const Brands = () => {
  return (
    <>
      <div className="lg:flex hidden relative mx-[277px]">
        <div className="custom-prev-brand absolute top-1/2 left-[-22px] z-30 transform -translate-y-1/2 w-[44px] h-[44px] bg-[#F1F1FB] flex justify-center items-center rounded-[10px] cursor-pointer">
          <Image src={arrowLeft} alt="prev" />
        </div>
        <div className="custom-next-brand absolute top-1/2 right-[-22px] z-30 transform -translate-y-1/2 w-[44px] h-[44px] bg-[#F1F1FB] flex justify-center items-center rounded-[10px] cursor-pointer">
          <Image src={arrowRight} alt="next" />
        </div>
        <Swiper
          modules={[Navigation, Autoplay]}
          navigation={{
            prevEl: ".custom-next-brand ",
            nextEl: ".custom-prev-brand",
          }}
          slidesPerView={4}
          autoplay={{ delay: 5000 }}
          className="brandsSwiper"
        >
          {[sony, acer, panasonic, xiaomi, epson, epson].map((brand, i) => (
            <SwiperSlide key={i}>
              <div className="h-[150px] flex justify-center items-center">
                <Image src={brand} alt="brand" width={255} height={150} />
              </div>
            </SwiperSlide>
          ))}
        </Swiper>
      </div>
      <div className="flex lg:hidden px-4">
        <Swiper
          modules={[Navigation, Autoplay]}
          slidesPerView={2.2}
          autoplay={{ delay: 5000 }}
          className="brandsSwiper"
        >
          {[sony, acer, panasonic, xiaomi, epson, epson].map((brand, i) => (
            <SwiperSlide key={i}>
              <div className="h-[88px] flex justify-center items-center">
                <Image src={brand} alt="brand" width={160} height={88} />
              </div>
            </SwiperSlide>
          ))}
        </Swiper>
      </div>
    </>
  );
};

export default Brands;
