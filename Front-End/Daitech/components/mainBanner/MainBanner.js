"use client";

import React, { useState } from "react";
import Link from "next/link";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/pagination";
import "swiper/css/navigation";
import { Autoplay, Navigation, Pagination, Mousewheel } from "swiper/modules";
import Image from "next/image";
import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";

const HERO_SLIDES = [
  {
    id: "cinema-4k",
    badge: "جشنواره فروش ویژه دای‌تک",
    title: "سینمای 4K واقعی در خانه با ویدئو پروژکتورهای خانگی",
    subtitle:
      "مجموعه منتخب اپسون، اپتما و سونی با تضمین اصالت کالا و گارانتی ۲۴ ماهه دای‌تک",
    ctaLabel: "مشاهده پروژکتورهای خانگی",
    href: "/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%D8%AE%D8%A7%D9%86%DA%AF%DB%8C",
    image: "/images/projector-category-3.png",
    bgClass: "bg-gradient-to-l from-[#F57313] via-[#EA6209] to-[#C84A04]",
    accentBadge: "bg-white/20 text-white",
    ctaClass: "bg-white text-[#F57313] hover:bg-[#FFF3EB]",
  },
  {
    id: "discounts",
    badge: "تا ۲۳٪ تخفیف شگفت‌انگیز",
    title: "بهترین قیمت ویدئو پروژکتورهای گیمینگ، اداری و سالنی",
    subtitle:
      "ارسال سریع به سراسر کشور همراه با مشاوره تخصصی رایگان پیش از خرید",
    ctaLabel: "مشاهده تخفیف‌های ویژه",
    href: "/store?discounted=true",
    image: "/images/projector-category-2.png",
    bgClass: "bg-gradient-to-l from-[#292A33] via-[#343747] to-[#4A3B36]",
    accentBadge: "bg-[#F57313] text-white",
    ctaClass: "bg-[#F57313] text-white hover:bg-[#e0650a]",
  },
  {
    id: "portable",
    badge: "نسل جدید پرتابل و هوشمند",
    title: "پروژکتورهای جیبی و هوشمند؛ هرجا هستی سینما بساز!",
    subtitle:
      "طراحی کم‌حجم، سیستم‌عامل اندروید داخلی و اتصال بی‌سیم سریع به موبایل و لپ‌تاپ",
    ctaLabel: "مشاهده همه محصولات",
    href: "/store",
    image: "/images/portable-projector.png",
    bgClass: "bg-gradient-to-l from-[#FF852B] via-[#F57313] to-[#292A33]",
    accentBadge: "bg-white/20 text-white",
    ctaClass: "bg-white text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313]",
  },
];

const MainBanner = () => {
  const [prevBtn, setPrevBtn] = useState(null);
  const [nextBtn, setNextBtn] = useState(null);
  const [paginationEl, setPaginationEl] = useState(null);
  const [mobilePaginationEl, setMobilePaginationEl] = useState(null);

  return (
    <section className="w-full pt-5 lg:pt-7 overflow-hidden yekanImp" aria-label="بنر اصلی">
      {/* Desktop Hero Slider */}
      <div className="hidden lg:block w-full max-w-[1340px] mx-auto px-4">
        <Swiper
          modules={[Pagination, Navigation, Autoplay, Mousewheel]}
          mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
          grabCursor={true}
          navigation={{
            prevEl: prevBtn,
            nextEl: nextBtn,
          }}
          pagination={{
            el: paginationEl,
            clickable: true,
          }}
          autoplay={{
            delay: 5500,
            disableOnInteraction: false,
            pauseOnMouseEnter: true,
          }}
          spaceBetween={20}
          slidesPerView={1}
          loop
          className="heroSwiper"
        >
          {HERO_SLIDES.map((slide) => (
            <SwiperSlide key={slide.id} className="!h-[402px] rounded-[20px] overflow-hidden">
              <div
                className={`relative w-full h-full ${slide.bgClass} px-12 xl:px-16 flex items-center justify-between gap-8 text-right overflow-hidden`}
              >
                {/* Decorative soft circles */}
                <div className="pointer-events-none absolute -top-24 -left-24 w-72 h-72 rounded-full bg-white/10 blur-3xl" />
                <div className="pointer-events-none absolute -bottom-24 right-1/3 w-64 h-64 rounded-full bg-black/10 blur-3xl" />

                {/* Text Column */}
                <div className="relative z-10 max-w-[580px] flex flex-col items-start gap-4">
                  <span
                    className={`inline-flex items-center px-3.5 py-1.5 rounded-full text-[12px] font-[600] backdrop-blur-xs ${slide.accentBadge}`}
                  >
                    {slide.badge}
                  </span>
                  <h1 className="text-[28px] xl:text-[34px] font-[700] text-white leading-[1.4]">
                    {slide.title}
                  </h1>
                  <p className="text-[14px] xl:text-[15px] font-[400] text-white/85 leading-[26px]">
                    {slide.subtitle}
                  </p>
                  <div className="pt-2 flex items-center gap-3">
                    <Link
                      href={slide.href}
                      className={`inline-flex items-center gap-2 px-6 py-3 rounded-full text-[13px] font-[600] shadow-sm transition-all ${slide.ctaClass}`}
                    >
                      <span>{slide.ctaLabel}</span>
                      <span aria-hidden="true">←</span>
                    </Link>
                    <a
                      href="tel:02191314014"
                      className="inline-flex items-center gap-1.5 px-5 py-3 rounded-full text-[13px] font-[500] text-white border border-white/30 hover:bg-white/15 transition-colors"
                    >
                      <span>مشاوره رایگان: ۰۲۱-۹۱۳۱۴۰۱۴</span>
                    </a>
                  </div>
                </div>

                {/* Product Visual */}
                <div className="relative z-10 w-[390px] xl:w-[440px] h-[310px] flex items-center justify-center shrink-0">
                  <img
                    src={slide.image}
                    alt={slide.title}
                    className="!w-auto !h-auto max-w-full max-h-full !object-contain drop-shadow-[0_20px_35px_rgba(0,0,0,0.3)]"
                  />
                </div>
              </div>
            </SwiperSlide>
          ))}
        </Swiper>

        {/* Bottom Controls Bar: Arrows (Right) + Pagination Dots (Left) */}
        <div className="mt-4 flex items-center justify-between">
          <div className="flex items-center gap-1.5">
            <button
              ref={setPrevBtn}
              type="button"
              aria-label="بنر قبلی"
              className="w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors"
            >
              <Image src={arrowRight} alt="next" />
            </button>
            <button
              ref={setNextBtn}
              type="button"
              aria-label="بنر بعدی"
              className="w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors"
            >
              <Image src={arrowLeft} alt="prev" />
            </button>
          </div>

          <div ref={setPaginationEl} className="hero-pagination" />
        </div>
      </div>

      {/* Mobile Hero Slider */}
      <div className="block lg:hidden w-full px-4">
        <Swiper
          modules={[Pagination, Autoplay, Mousewheel]}
          mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
          grabCursor={true}
          pagination={{
            el: mobilePaginationEl,
            clickable: true,
          }}
          autoplay={{ delay: 5000, disableOnInteraction: false }}
          spaceBetween={12}
          slidesPerView={1}
          loop
          className="w-full rounded-[16px] overflow-hidden"
        >
          {HERO_SLIDES.map((slide) => (
            <SwiperSlide key={slide.id} className="rounded-[16px] overflow-hidden">
              <Link
                href={slide.href}
                className={`w-full min-h-[176px] sm:min-h-[200px] ${slide.bgClass} px-3.5 py-4 sm:px-5 flex items-center justify-between gap-2.5 sm:gap-4 text-right`}
              >
                <div className="flex-1 min-w-0 flex flex-col items-start gap-2">
                  <span
                    className={`inline-block px-2.5 py-0.5 rounded-full text-[10px] font-[600] whitespace-nowrap ${slide.accentBadge}`}
                  >
                    {slide.badge}
                  </span>
                  <h2 className="text-[13px] sm:text-[15px] font-[700] text-white leading-snug line-clamp-2">
                    {slide.title}
                  </h2>
                  <span
                    className={`inline-flex items-center gap-1 px-3 py-1.5 rounded-full text-[11px] font-[600] whitespace-nowrap ${slide.ctaClass}`}
                  >
                    {slide.ctaLabel} ←
                  </span>
                </div>
                <div className="w-[82px] h-[82px] sm:w-[120px] sm:h-[120px] flex items-center justify-center shrink-0">
                  <img
                    src={slide.image}
                    alt={slide.title}
                    className="max-w-full max-h-full w-auto h-auto object-contain drop-shadow-md"
                  />
                </div>
              </Link>
            </SwiperSlide>
          ))}
        </Swiper>
        <div
          ref={setMobilePaginationEl}
          className="hero-pagination justify-center mt-3"
        />
      </div>
    </section>
  );
};

export default MainBanner;
