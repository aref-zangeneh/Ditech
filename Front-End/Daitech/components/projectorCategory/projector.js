"use client";

import React, { useState } from "react";
import Link from "next/link";
import Image from "next/image";
import projectorPrice from "@/../../public/images/icon/projector-price.svg";
import projectorResolution from "@/../../public/images/icon/projector-resolution.svg";
import projectorCategory from "@/../../public/images/icon/projector-category.svg";
import projectorApplication from "@/../../public/images/icon/projector-application.svg";
import hoverArrow from "@/../../public/images/icon/hover-arrow.svg";

const TABS = [
  {
    key: "application",
    icon: projectorApplication,
    label: "پروژکتور براساس کاربرد",
    subItems: [
      {
        title: "پروژکتورهای مناسب سالن و فضاهای بزرگ",
        href: "/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%D8%B3%D8%A7%D9%84%D9%86%DB%8C",
      },
      {
        title: "پروژکتورهای مناسب آموزش",
        href: "/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%D8%A2%D9%85%D9%88%D8%B2%D8%B4%DB%8C",
      },
      {
        title: "پروژکتورهای سینمای خانگی",
        href: "/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%D8%AE%D8%A7%D9%86%DA%AF%DB%8C",
      },
      {
        title: "پروژکتورهای اداری",
        href: "/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%D8%A7%D8%AF%D8%A7%D8%B1%DB%8C",
      },
      {
        title: "پروژکتورهای گیمینگ و قابل حمل",
        href: "/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%DA%AF%DB%8C%D9%85%DB%8C%D9%86%DA%AF",
      },
    ],
  },
  {
    key: "type",
    icon: projectorCategory,
    label: "پروژکتور براساس نوع",
    subItems: [
      {
        title: "پروژکتور لیزری 3LCD",
        href: "/store?q=3LCD",
      },
      {
        title: "پروژکتور جیبی و پرتابل",
        href: "/store?q=%D8%AC%DB%8C%D8%A8%DB%8C",
      },
      {
        title: "پروژکتور سینمایی حرفه‌ای",
        href: "/store?q=%D8%B3%DB%8C%D9%86%D9%85%D8%A7%DB%8C%DB%8C",
      },
      {
        title: "پروژکتور سالنی پرنور",
        href: "/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%D8%B3%D8%A7%D9%84%D9%86%DB%8C",
      },
      {
        title: "پرده نمایش و لوازم جانبی",
        href: "/store?category=%D9%BE%D8%B1%D8%AF%D9%87%20%D9%86%D9%85%D8%A7%DB%8C%D8%B4",
      },
    ],
  },
  {
    key: "price",
    icon: projectorPrice,
    label: "پروژکتور براساس قیمت",
    subItems: [
      {
        title: "اقتصادی (تا ۴۰ میلیون تومان)",
        href: "/store?min_price=0&max_price=40000000",
      },
      {
        title: "میان‌رده (۴۰ تا ۷۰ میلیون تومان)",
        href: "/store?min_price=40000000&max_price=70000000",
      },
      {
        title: "حرفه‌ای (۷۰ تا ۱۱۰ میلیون تومان)",
        href: "/store?min_price=70000000&max_price=110000000",
      },
      {
        title: "بالارده و 4K (بالای ۱۱۰ میلیون)",
        href: "/store?min_price=110000000&max_price=200000000",
      },
      {
        title: "پروژکتورهای دارای تخفیف شگفت‌انگیز",
        href: "/store?discounted=true",
      },
    ],
  },
  {
    key: "resolution",
    icon: projectorResolution,
    label: "پروژکتور براساس رزلوشن",
    subItems: [
      {
        title: "پروژکتور 4K UHD (3840×2160)",
        href: "/store?q=4K",
      },
      {
        title: "پروژکتور Full HD (1080p)",
        href: "/store?q=HD",
      },
      {
        title: "پروژکتورهای برند اپسون",
        href: "/store?brand=%D8%A7%D9%BE%D8%B3%D9%88%D9%86",
      },
      {
        title: "پروژکتورهای برند اپتما",
        href: "/store?brand=%D8%A7%D9%BE%D8%AA%D9%85%D8%A7",
      },
      {
        title: "پروژکتورهای برند سونی و بنکیو",
        href: "/store?brand=%D8%B3%D9%88%D9%86%DB%8C",
      },
    ],
  },
];

const Projector = () => {
  const [activeIndex, setActiveIndex] = useState(0);
  const currentTab = TABS[activeIndex] || TABS[0];

  return (
    <section className="w-full max-w-[1340px] mx-auto px-4 yekanImp">
      <div className="flex flex-col gap-6 lg:gap-[30px]">
        {/* Figma Header */}
        <div className="flex flex-wrap items-center gap-2.5">
          <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
          <h2 className="font-[600] text-[16px] lg:text-[18px] text-[#292A33]">
            با توجه به نیازت انتخاب کن!
          </h2>
          <span className="hidden sm:inline-block border-r border-[#E6E7EF] h-[14px]" />
          <span className="font-[400] text-[12px] lg:text-[13px] text-[#6F7285]">
            پروژکتور مناسب‌تو اینجا پیدا کن!
          </span>
        </div>

        <div className="flex flex-col gap-6 lg:gap-[34px]">
          {/* 4 Top Selector Cards — Exact Figma 361:171 */}
          <div className="grid grid-cols-2 lg:grid-cols-4 gap-3 lg:gap-4 w-full">
            {TABS.map((item, index) => {
              const isActive = activeIndex === index;
              return (
                <button
                  key={item.key}
                  type="button"
                  onClick={() => setActiveIndex(index)}
                  onMouseEnter={() => setActiveIndex(index)}
                  className={`group relative h-[126px] lg:h-[167px] px-4 rounded-[18px] flex flex-col gap-3 lg:gap-4 justify-center items-center border cursor-pointer transition-all duration-200 ${
                    isActive
                      ? "bg-[#F57313] border-[#F57313] text-white shadow-sm"
                      : "bg-white border-[#E6E7EF] text-[#292A33] hover:bg-[#FFF3EB] hover:border-[#FFF3EB] hover:text-[#F57313]"
                  }`}
                >
                  <div
                    className={`w-[44px] h-[44px] lg:w-[58px] lg:h-[58px] rounded-full flex items-center justify-center transition-colors ${
                      isActive
                        ? "bg-white/15"
                        : "bg-[#FFF3EB] group-hover:bg-white/70"
                    }`}
                  >
                    <Image
                      src={item.icon}
                      alt={item.label}
                      width={30}
                      height={30}
                      className={`!w-[24px] !h-[24px] lg:!w-[30px] lg:!h-[30px] transition-all ${
                        isActive ? "brightness-0 invert" : ""
                      }`}
                    />
                  </div>

                  <span className="text-[12px] lg:text-[15px] font-[500] text-center leading-6">
                    {item.label}
                  </span>

                  {/* Active bottom pointer arrow (Figma Vector 4) */}
                  {isActive && (
                    <div className="hidden lg:block absolute -bottom-[14px] left-1/2 -translate-x-1/2 pointer-events-none">
                      <Image
                        src={hoverArrow}
                        alt=""
                        width={60}
                        height={15}
                        className="!w-auto !h-[15px]"
                      />
                    </div>
                  )}
                </button>
              );
            })}
          </div>

          {/* 5 Sub-Option Filter Links — Exact Figma 361:171 */}
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-3 lg:gap-4 w-full">
            {currentTab.subItems.map((sub, i) => (
              <Link
                key={`${currentTab.key}-${i}`}
                href={sub.href}
                className="flex items-center justify-center min-h-[64px] lg:min-h-[118px] px-4 py-4 rounded-[16px] bg-[#F1F1FB] border border-transparent hover:bg-white hover:border-[#E6E7EF] hover:shadow-[0_4px_14px_rgba(241,241,251,1)] text-[#292A33] hover:text-[#F57313] text-[13px] font-[400] hover:font-[500] text-center leading-6 transition-all duration-200 faNum"
              >
                {sub.title}
              </Link>
            ))}
          </div>
        </div>
      </div>
    </section>
  );
};

export default Projector;
