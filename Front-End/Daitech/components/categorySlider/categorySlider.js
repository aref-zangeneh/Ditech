"use client";
import React from "react";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation } from "swiper/modules";
("./global.css");
import edari from "../../public/images/edari_projector.png";
import salon from "../../public/images/salon_projector.png";
import amozeshi from "../../public/images/amozeshi_projector.png";
import khanegi from "../../public/images/khanegi_projector.png";
import board from "../../public/images/board_hoshmand.png";
import parde from "../../public/images/parde_namayesh.png";
import lavazem from "../../public/images/lavazem_janebi.png";
import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";

import Image from "next/image";

const CategorySlider = () => {
  return (
    <>
      <div className="relative hidden lg:flex flex-col gap-[10px] mx-[267px]">
        <div className="flex gap-2 justify-start items-center">
          <div className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]"></div>
          <span className="font-[600] text-[18px] text-[#292A33]">
            دنبال چی می‌گردی؟
          </span>
          <span className=" border-solid border-r-[2px] w-[12px] h-[12px] border-[#E6E7EF] "></span>
          <span className="font-[400] text-[13px] text-[#6F7285]">
            خرید انواع ویدیو پروژکتور و لوازم جانبی
          </span>
        </div>
        <div className="custom-prev-category absolute top-1/2 left-[-52px] z-30 transform -translate-y-1/2 w-[44px] h-[44px] bg-[#F1F1FB] flex justify-center items-center rounded-[10px] cursor-pointer">
          <Image src={arrowLeft} alt="prev" />
        </div>
        <div className="custom-next-category absolute top-1/2 right-[-52px] z-30 transform -translate-y-1/2 w-[44px] h-[44px] bg-[#F1F1FB] flex justify-center items-center rounded-[10px] cursor-pointer">
          <Image src={arrowRight} alt="next" />
        </div>
        <Swiper
          modules={[Navigation]}
          navigation={{
            prevEl: ".custom-next-category ",
            nextEl: ".custom-prev-category",
          }}
          slidesPerView={7}
          spaceBetween={20}
          className="categorySwiper"
        >
          <SwiperSlide>
            <div className="w-[180px] h-[230px]">
              <Image src={edari} alt="edari" width={180} height={230} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[180px] h-[230px]">
              <Image src={salon} alt="salon" width={180} height={230} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[180px] h-[230px]">
              <Image src={amozeshi} alt="amozeshi" width={180} height={230} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[180px] h-[230px]">
              <Image src={khanegi} alt="khanegi" width={180} height={230} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[180px] h-[230px]">
              <Image src={board} alt="board" width={180} height={230} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[180px] h-[230px]">
              <Image src={parde} alt="parde" width={180} height={230} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[180px] h-[230px]">
              <Image src={lavazem} alt="lavazem" width={180} height={230} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[180px] h-[230px]">
              <Image src={lavazem} alt="lavazem" width={180} height={230} />
            </div>
          </SwiperSlide>
        </Swiper>
      </div>
      <div className="relative lg:hidden flex flex-col gap-[10px] px-4">
        <div className="flex gap-2 justify-start items-center">
          <div className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]"></div>
          <span className="font-[600] text-[16px] text-nowrap text-[#292A33]">
            دنبال چی می‌گردی؟
          </span>
          <span className=" border-solid border-r-[2px] w-[12px] h-[12px] border-[#E6E7EF] "></span>
          <span className="font-[400] text-[11px] text-[#6F7285] text-nowrap">
            خرید انواع ویدیو پروژکتور و لوازم جانبی
          </span>
        </div>
        <Swiper
          modules={[Navigation]}
          slidesPerView={2.5}
          spaceBetween={20}
          className="categorySwiper"
        >
          <SwiperSlide>
            <div className="w-[139px] rounded-xl">
              <Image src={edari} alt="edari" width={222} height={180} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[139px]">
              <Image src={salon} alt="salon" width={222} height={153} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[139px]">
              <Image src={amozeshi} alt="amozeshi" width={222} height={153} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[139px]">
              <Image src={khanegi} alt="khanegi" width={113} height={153} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[139px]">
              <Image src={board} alt="board" width={113} height={153} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[139px]">
              <Image src={parde} alt="parde" width={113} height={153} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[139px]">
              <Image src={lavazem} alt="lavazem" width={113} height={153} />
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="w-[139px]">
              <Image src={lavazem} alt="lavazem" width={113} height={153} />
            </div>
          </SwiperSlide>
        </Swiper>
      </div>
    </>
  );
};

export default CategorySlider;
