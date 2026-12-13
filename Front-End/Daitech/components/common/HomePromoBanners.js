"use client";

import React from "react";
import Link from "next/link";
import { useHomeConfig } from "@/hooks/useStorefront";

const DEFAULT_PROMO_BANNERS = [
  {
    id: "screens-accessories",
    badge: "پرده نمایش و لوازم جانبی",
    title: "کیفیت تصویرت رو دو برابر کن!",
    subtitle: "انواع پرده نمایش برقی، دستی و پایه سقفی اورجینال",
    image: "/images/parde_namayesh.png",
    href: "/store",
    theme: "light",
  },
  {
    id: "corporate-sales",
    badge: "فروش سازمانی و دانشگاهی",
    title: "تجهیز حرفه‌ای سالن کنفرانس و کلاس درس",
    subtitle: "فاکتور رسمی، مشاوره نصب و شرایط ویژه سازمان‌ها",
    image: "/images/salon_projector.png",
    href: "/page/CorporateSales",
    theme: "dark",
  },
];

const DEFAULT_FULL_BANNER = {
  badge: "تضمین اصالت + گارانتی ۲۴ ماهه دای‌تک",
  title: "پیشنهادهای شگفت‌انگیز ویدئو پروژکتور با ارسال سریع به سراسر ایران",
  ctaLabel: "مشاهده تخفیف‌ها",
  image: "/images/khanegi_projector.png",
  href: "/store?discounted=true",
};

export function HomeDualPromoBanners() {
  const { data } = useHomeConfig();
  const banners =
    Array.isArray(data?.promoBanners) && data.promoBanners.length >= 2
      ? data.promoBanners.slice(0, 2)
      : DEFAULT_PROMO_BANNERS;

  return (
    <section
      className="w-full max-w-[1340px] mx-auto px-4 yekanImp"
      aria-label="بنرهای تبلیغاتی"
    >
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
        {banners.map((b, idx) => {
          const isDark = b.theme === "dark" || idx === 1;
          return (
            <Link
              key={b.id || idx}
              href={b.href || "/store"}
              className={
                isDark
                  ? "group relative overflow-hidden rounded-[20px] bg-gradient-to-l from-[#292A33] via-[#343644] to-[#424556] px-4 py-4 sm:px-6 lg:px-8 min-h-[118px] lg:h-[136px] flex items-center justify-between gap-3 transition-all shadow-[0_4px_16px_rgba(41,42,51,0.12)]"
                  : "group relative overflow-hidden rounded-[20px] bg-gradient-to-l from-[#FFF3EB] via-[#FFF9F5] to-white border border-[#F57313]/20 hover:border-[#F57313]/60 px-4 py-4 sm:px-6 lg:px-8 min-h-[118px] lg:h-[136px] flex items-center justify-between gap-3 transition-all shadow-[0_2px_10px_rgba(245,115,19,0.06)]"
              }
            >
              <div className="flex flex-col items-start gap-1.5 z-10 min-w-0">
                <span
                  className={
                    isDark
                      ? "text-[10px] sm:text-[11px] font-[600] text-white bg-[#F57313] px-2.5 py-0.5 rounded-full whitespace-nowrap"
                      : "text-[10px] sm:text-[11px] font-[600] text-[#F57313] bg-white border border-[#F57313]/20 px-2.5 py-0.5 rounded-full whitespace-nowrap"
                  }
                >
                  {b.badge}
                </span>
                <h3
                  className={
                    isDark
                      ? "text-[14px] sm:text-[15px] lg:text-[18px] font-[700] text-white group-hover:text-[#FDBA74] transition-colors leading-snug"
                      : "text-[14px] sm:text-[15px] lg:text-[18px] font-[700] text-[#292A33] group-hover:text-[#F57313] transition-colors leading-snug"
                  }
                >
                  {b.title}
                </h3>
                {b.subtitle && (
                  <p
                    className={
                      isDark
                        ? "text-[12px] text-white/75 hidden sm:block"
                        : "text-[12px] text-[#6F7285] hidden sm:block"
                    }
                  >
                    {b.subtitle}
                  </p>
                )}
              </div>
              <div className="w-[82px] sm:w-[108px] lg:w-[128px] h-[85px] sm:h-[105px] flex items-center justify-center shrink-0 z-10">
                <img
                  src={b.image || "/images/parde_namayesh.png"}
                  alt={b.title}
                  className={`max-w-full max-h-full object-contain group-hover:scale-105 transition-transform duration-300 ${
                    isDark ? "rounded-[10px]" : "mix-blend-multiply"
                  }`}
                />
              </div>
            </Link>
          );
        })}
      </div>
    </section>
  );
}

export function HomeFullWidthPromoBanner() {
  const { data } = useHomeConfig();
  const banner = data?.fullWidthBanner?.title
    ? data.fullWidthBanner
    : DEFAULT_FULL_BANNER;

  return (
    <section
      className="w-full max-w-[1340px] mx-auto px-4 yekanImp"
      aria-label="بنر تبلیغاتی تمام عرض"
    >
      <Link
        href={banner.href || "/store?discounted=true"}
        className="group relative overflow-hidden rounded-[20px] bg-gradient-to-l from-[#F57313] via-[#ED670B] to-[#292A33] px-6 py-5 lg:px-10 min-h-[120px] lg:h-[136px] flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 transition-all shadow-[0_6px_20px_rgba(245,115,19,0.16)]"
      >
        <div className="flex items-center gap-4 lg:gap-6 z-10">
          <div className="hidden md:flex w-[110px] h-[90px] rounded-[14px] bg-white/95 p-2 items-center justify-center shrink-0 shadow-xs">
            <img
              src={banner.image || "/images/khanegi_projector.png"}
              alt={banner.title}
              className="max-w-full max-h-full object-contain group-hover:scale-105 transition-transform duration-300"
            />
          </div>
          <div className="flex flex-col items-start gap-1.5">
            <span className="text-[11px] font-[600] text-white bg-white/20 px-3 py-0.5 rounded-full">
              {banner.badge}
            </span>
            <h3 className="text-[16px] lg:text-[20px] font-[700] text-white">
              {banner.title}
            </h3>
          </div>
        </div>

        <span className="z-10 shrink-0 inline-flex items-center gap-2 bg-white text-[#F57313] group-hover:bg-[#FFF3EB] px-5 py-2.5 rounded-full text-[13px] font-[600] transition-colors">
          <span>{banner.ctaLabel || "مشاهده تخفیف‌ها"}</span>
          <span aria-hidden="true">←</span>
        </span>
      </Link>
    </section>
  );
}
