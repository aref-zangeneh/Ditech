"use client";
import React from "react";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation } from "swiper/modules";
import Image from "next/image";
import leftArrow from "../../public/images/icon/left-arrow-orange.svg";
("./global.css");
import blog1 from "../../public/images/blog1.png";
import blog2 from "../../public/images/blog2.png";
import blog3 from "../../public/images/blog3.png";
import blog4 from "../../public/images/blog4.png";
import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";

const Blogs = () => {
  return (
    <>
      <div className="relative hidden lg:flex flex-col mx-[277px]">
        <div className="flex gap-[10px] justify-start items-center">
          <div className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]"></div>
          <span className="font-[600] text-[18px] text-[#292A33]">
            مطالب منتخب بلاگ
          </span>
          <div className="bg-[#FFF3EB] py-[6px] px-[11px] rounded-[130px] flex justify-center items-center gap-[5px]">
            <span className="font-[400] text-[13px] text-[#F57313]">
              مشاهده بیشتر
            </span>
            <Image src={leftArrow} alt="left-arrow-orange" />
          </div>
        </div>
        <div className="custom-prev absolute top-1/2 left-[-52px] z-30 transform -translate-y-1/2 w-[44px] h-[44px] bg-[#F1F1FB] flex justify-center items-center rounded-[10px] cursor-pointer">
          <Image src={arrowLeft} alt="prev" />
        </div>
        <div className="custom-next absolute top-1/2 right-[-52px] z-10 transform -translate-y-1/2 w-[44px] h-[44px] bg-[#F1F1FB] flex justify-center items-center rounded-[10px] cursor-pointer">
          <Image src={arrowRight} alt="next" />
        </div>
        <Swiper
          modules={[Navigation]}
          navigation={{
            prevEl: ".custom-next",
            nextEl: ".custom-prev",
          }}
          slidesPerView={4}
          className="blogSwiper"
        >
          <SwiperSlide>
            <div className="flex flex-col justify-center items-center gap-4">
              <div className="w-[320px] h-[210px]">
                <Image src={blog1} alt="blog" width={320} height={210} />
              </div>
              <div className="flex flex-col gap-2 items-start">
                <p className="font-[400] text-base text-[#292A33] text-center">
                  لورم ایپسوم متن ساختگی با تولید سادگی
                  <br /> نامفهوم از صنعت چاپ و از طراحان گرافیک...
                </p>
                <p className="text-[13px] font-[400] text-[#6F7285]">
                  ۲۰ روز پیش
                </p>
              </div>
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="flex flex-col justify-center items-center gap-4">
              <div className="w-[320px] h-[210px]">
                <Image src={blog2} alt="blog" width={320} height={210} />
              </div>
              <div className="flex flex-col gap-2 items-start">
                <p className="font-[400] text-base text-[#292A33] text-center ">
                  لورم ایپسوم متن ساختگی با تولید سادگی
                  <br /> نامفهوم از صنعت چاپ و از طراحان گرافیک...
                </p>
                <p className="text-[13px] font-[400] text-[#6F7285]">
                  ۲۰ روز پیش
                </p>
              </div>
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="flex flex-col justify-center items-center gap-4">
              <div className="w-[320px] h-[210px]">
                <Image src={blog3} alt="blog" width={320} height={210} />
              </div>
              <div className="flex flex-col gap-2 items-start">
                <p className="font-[400] text-base text-[#292A33] text-center">
                  لورم ایپسوم متن ساختگی با تولید سادگی
                  <br /> نامفهوم از صنعت چاپ و از طراحان گرافیک...
                </p>
                <p className="text-[13px] font-[400] text-[#6F7285]">
                  ۲۰ روز پیش
                </p>
              </div>
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="flex flex-col justify-center items-center gap-4">
              <div className="w-[320px] h-[210px]">
                <Image src={blog4} alt="blog" width={320} height={210} />
              </div>
              <div className="flex flex-col gap-2 items-start">
                <p className="font-[400] text-base text-[#292A33] text-center">
                  لورم ایپسوم متن ساختگی با تولید سادگی
                  <br /> نامفهوم از صنعت چاپ و از طراحان گرافیک...
                </p>
                <p className="text-[13px] font-[400] text-[#6F7285]">
                  ۲۰ روز پیش
                </p>
              </div>
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="flex flex-col justify-center items-center gap-4">
              <div className="w-[320px] h-[210px]">
                <Image src={blog4} alt="blog" width={320} height={210} />
              </div>
              <div className="flex flex-col gap-2 items-start">
                <p className="font-[400] text-base text-[#292A33] text-center">
                  لورم ایپسوم متن ساختگی با تولید سادگی
                  <br /> نامفهوم از صنعت چاپ و از طراحان گرافیک...
                </p>
                <p className="text-[13px] font-[400] text-[#6F7285]">
                  ۲۰ روز پیش
                </p>
              </div>
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="flex flex-col justify-center items-center gap-4">
              <div className="w-[320px] h-[210px]">
                <Image src={blog4} alt="blog" width={320} height={210} />
              </div>
              <div className="flex flex-col gap-2 items-start">
                <p className="font-[400] text-base text-[#292A33] text-center">
                  لورم ایپسوم متن ساختگی با تولید سادگی
                  <br /> نامفهوم از صنعت چاپ و از طراحان گرافیک...
                </p>
                <p className="text-[13px] font-[400] text-[#6F7285]">
                  ۲۰ روز پیش
                </p>
              </div>
            </div>
          </SwiperSlide>
        </Swiper>
      </div>
      <div className=" lg:hidden flex flex-col px-4 pt-[60px]">
        <div className="flex gap-[10px] justify-start items-center">
          <div className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]"></div>
          <span className="font-[600] text-[18px] text-[#292A33]">
            مطالب منتخب بلاگ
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
          slidesPerView={1.2}
          spaceBetween={20}
          className="blogSwiper"
        >
          <SwiperSlide>
            <div className="flex flex-col justify-center items-center gap-4">
              <div className="w-[266px] h-[173px]">
                <Image src={blog1} alt="blog" width={266} height={173} />
              </div>
              <div className="flex flex-col gap-2 items-start">
                <p className="font-[600] text-[13px] text-[#292A33] text-center">
                  لورم ایپسوم متن ساختگی با تولید سادگی
                  <br /> نامفهوم از صنعت چاپ و از طراحان گرافیک...
                </p>
                <p className="text-[11px] font-[400] text-[#6F7285]">
                  ۲۰ روز پیش
                </p>
              </div>
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="flex flex-col justify-center items-center gap-4">
              <div className="w-[266px] h-[173px]">
                <Image src={blog2} alt="blog" width={266} height={173} />
              </div>
              <div className="flex flex-col gap-2 items-start">
                <p className="font-[600] text-[13px] text-[#292A33] text-center ">
                  لورم ایپسوم متن ساختگی با تولید سادگی
                  <br /> نامفهوم از صنعت چاپ و از طراحان گرافیک...
                </p>
                <p className="text-[11px] font-[400] text-[#6F7285]">
                  ۲۰ روز پیش
                </p>
              </div>
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="flex flex-col justify-center items-center gap-4">
              <div className="w-[266px] h-[173px]">
                <Image src={blog3} alt="blog" width={266} height={173} />
              </div>
              <div className="flex flex-col gap-2 items-start">
                <p className="font-[600] text-[13px] text-[#292A33] text-center">
                  لورم ایپسوم متن ساختگی با تولید سادگی
                  <br /> نامفهوم از صنعت چاپ و از طراحان گرافیک...
                </p>
                <p className="text-[11px] font-[400] text-[#6F7285]">
                  ۲۰ روز پیش
                </p>
              </div>
            </div>
          </SwiperSlide>
          <SwiperSlide>
            <div className="flex flex-col justify-center items-center gap-4">
              <div className="w-[266px] h-[173px]">
                <Image src={blog4} alt="blog" width={266} height={173} />
              </div>
              <div className="flex flex-col gap-2 items-start">
                <p className="font-[600] text-[13px] text-[#292A33] text-center">
                  لورم ایپسوم متن ساختگی با تولید سادگی
                  <br /> نامفهوم از صنعت چاپ و از طراحان گرافیک...
                </p>
                <p className="text-[11px] font-[400] text-[#6F7285]">
                  ۲۰ روز پیش
                </p>
              </div>
            </div>
          </SwiperSlide>
        </Swiper>
      </div>
    </>
  );
};

export default Blogs;
