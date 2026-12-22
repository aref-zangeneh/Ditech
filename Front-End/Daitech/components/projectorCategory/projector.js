"use client";

import React, { useState } from "react";
import Link from "next/link";
import Image from "next/image";
import hoverArrow from "@/../../public/images/icon/hover-arrow.svg";

/**
 * Uniform inline SVG icons for all 4 selector cards in "با توجه به نیازت انتخاب کن!"
 * Inactive: soft peach circle (#FFF3EB) + DaiTech orange icon (#F57313)
 * Active / Hover: translucent white circle + crisp white icon (#FFFFFF) on orange (#F57313) card
 */
function TabIcon({ type, isActive }) {
  const circleFill = isActive ? "rgba(255, 255, 255, 0.18)" : "#FFF3EB";
  const strokeColor = isActive ? "#FFFFFF" : "#F57313";

  if (type === "application") {
    return (
      <svg
        width="59"
        height="59"
        viewBox="0 0 59 59"
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
        className="w-[44px] h-[44px] lg:w-[58px] lg:h-[58px] shrink-0 transition-all duration-200"
      >
        <circle cx="29.125" cy="29.5" r="29" fill={circleFill} />
        <path
          d="M38.125 20.5255C40.4545 20.596 41.845 20.8555 42.8065 21.8185C44.125 23.1355 44.125 25.258 44.125 29.5C44.125 33.742 44.125 35.8645 42.8065 37.1815C41.4895 38.5 39.367 38.5 35.125 38.5H23.125C18.883 38.5 16.7605 38.5 15.4435 37.1815C14.125 35.8645 14.125 33.742 14.125 29.5C14.125 25.258 14.125 23.1355 15.4435 21.8185C16.7605 20.5 18.883 20.5 23.125 20.5H26.125"
          stroke={strokeColor}
          strokeWidth="2.25"
        />
        <path
          d="M38.6195 42.003C38.6808 42.1426 38.7699 42.2682 38.8812 42.3723C38.9926 42.4763 39.124 42.5567 39.2673 42.6084C39.4107 42.6602 39.5631 42.6823 39.7152 42.6734C39.8674 42.6644 40.0161 42.6247 40.1525 42.5565C40.2888 42.4884 40.4099 42.3932 40.5083 42.2768C40.6067 42.1605 40.6805 42.0253 40.7251 41.8796C40.7697 41.7338 40.7842 41.5805 40.7678 41.429C40.7514 41.2774 40.7043 41.1308 40.6295 40.998L38.6195 42.003ZM37.1195 39.003L38.6195 42.003L40.6295 40.998L39.1295 37.998L37.1195 39.003ZM19.6295 42.003C19.5681 42.1426 19.4791 42.2682 19.3677 42.3723C19.2564 42.4763 19.125 42.5567 18.9816 42.6084C18.8383 42.6602 18.6859 42.6823 18.5337 42.6734C18.3816 42.6644 18.2328 42.6247 18.0965 42.5565C17.9602 42.4884 17.8391 42.3932 17.7407 42.2768C17.6422 42.1605 17.5685 42.0253 17.5239 41.8796C17.4793 41.7338 17.4647 41.5805 17.4812 41.429C17.4976 41.2774 17.5447 41.1308 17.6195 40.998L19.6295 42.003ZM21.1295 39.003L19.6295 42.003L17.6195 40.998L19.1195 37.998L21.1295 39.003Z"
          fill={strokeColor}
        />
        <path
          d="M32.125 32.5C36.2671 32.5 39.625 29.1421 39.625 25C39.625 20.8579 36.2671 17.5 32.125 17.5C27.9829 17.5 24.625 20.8579 24.625 25C24.625 29.1421 27.9829 32.5 32.125 32.5Z"
          stroke={strokeColor}
          strokeWidth="2.25"
        />
        <path
          d="M29.125 25C29.125 25.5933 29.3009 26.1734 29.6306 26.6667C29.9602 27.1601 30.4288 27.5446 30.977 27.7716C31.5251 27.9987 32.1283 28.0581 32.7103 27.9424C33.2922 27.8266 33.8268 27.5409 34.2463 27.1213C34.6659 26.7018 34.9516 26.1672 35.0674 25.5853C35.1831 25.0033 35.1237 24.4001 34.8966 23.852C34.6696 23.3038 34.2851 22.8352 33.7917 22.5056C33.2984 22.1759 32.7183 22 32.125 22"
          stroke={strokeColor}
          strokeWidth="2.25"
          strokeLinecap="round"
        />
        <path
          d="M19.375 25.75V28"
          stroke={strokeColor}
          strokeWidth="2.25"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
      </svg>
    );
  }

  if (type === "type") {
    return (
      <svg
        width="59"
        height="58"
        viewBox="0 0 59 58"
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
        className="w-[44px] h-[44px] lg:w-[58px] lg:h-[58px] shrink-0 transition-all duration-200"
      >
        <circle cx="29.375" cy="29" r="29" fill={circleFill} />
        <path
          d="M17.168 23.3033V30.245C17.168 35.4126 17.168 37.9972 18.7581 39.602C20.3466 41.2068 22.9036 41.2068 28.0191 41.2068H30.7323C35.8462 41.2068 38.4031 41.2068 39.9933 39.602C41.5818 37.9956 41.5818 35.4126 41.5818 30.245V23.3033M17.168 23.3033H41.5818M17.168 23.3033L18.3415 20.8001C19.2529 18.8568 19.7086 17.8867 20.6298 17.3398C21.5527 16.793 22.7343 16.793 25.1025 16.793H33.6473C36.0138 16.793 37.1971 16.793 38.1199 17.3398C39.0427 17.8867 39.4985 18.8568 40.4083 20.8001L41.5818 23.3033M26.9335 28.1861H31.8163"
          stroke={strokeColor}
          strokeWidth="2.25"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
      </svg>
    );
  }

  if (type === "price") {
    return (
      <svg
        width="59"
        height="58"
        viewBox="0 0 59 58"
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
        className="w-[44px] h-[44px] lg:w-[58px] lg:h-[58px] shrink-0 transition-all duration-200"
      >
        <circle cx="29.625" cy="29" r="29" fill={circleFill} />
        <path
          d="M14.625 29C14.625 23.6945 14.625 21.041 16.2045 19.2695C16.4575 18.9855 16.7345 18.7245 17.0355 18.4865C18.918 17 21.7365 17 27.375 17H31.875C37.5135 17 40.332 17 42.213 18.485C42.515 18.725 42.7925 18.9865 43.0455 19.2695C44.625 21.0395 44.625 23.6945 44.625 29C44.625 34.3055 44.625 36.959 43.0455 38.7305C42.7912 39.0151 42.5126 39.2771 42.213 39.5135C40.332 41 37.515 41 31.875 41H27.375C21.7365 41 18.918 41 17.0355 39.515C16.7363 39.278 16.4583 39.0155 16.2045 38.7305C14.625 36.9605 14.625 34.3055 14.625 29Z"
          stroke={strokeColor}
          strokeWidth="2.25"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
        <path
          d="M19.125 29H20.625M38.625 29H40.125M33.4515 29C33.4515 29.9946 33.0564 30.9484 32.3531 31.6517C31.6499 32.3549 30.6961 32.75 29.7015 32.75C28.7069 32.75 27.7531 32.3549 27.0498 31.6517C26.3466 30.9484 25.9515 29.9946 25.9515 29C25.9515 28.0054 26.3466 27.0516 27.0498 26.3483C27.7531 25.6451 28.7069 25.25 29.7015 25.25C30.6961 25.25 31.6499 25.6451 32.3531 26.3483C33.0564 27.0516 33.4515 28.0054 33.4515 29Z"
          stroke={strokeColor}
          strokeWidth="2.25"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
      </svg>
    );
  }

  return (
    <svg
      width="59"
      height="58"
      viewBox="0 0 59 58"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      className="w-[44px] h-[44px] lg:w-[58px] lg:h-[58px] shrink-0 transition-all duration-200"
    >
      <circle cx="29.875" cy="29" r="29" fill={circleFill} />
      <path
        d="M17.875 27.5V39.5C17.875 39.8978 18.033 40.2794 18.3143 40.5607C18.5956 40.842 18.9772 41 19.375 41H31.375M17.875 20V18.5C17.875 18.1022 18.033 17.7206 18.3143 17.4393C18.5956 17.158 18.9772 17 19.375 17H20.875M28.375 17H31.375M38.875 17H40.375C40.7728 17 41.1544 17.158 41.4357 17.4393C41.717 17.7206 41.875 18.1022 41.875 18.5V20M41.875 27.5V30.5M41.875 38V39.5C41.875 39.8978 41.717 40.2794 41.4357 40.5607C41.1544 40.842 40.7728 41 40.375 41H38.875"
        stroke={strokeColor}
        strokeWidth="2.25"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
      <path
        d="M17.875 29H28.375C28.7728 29 29.1544 29.158 29.4357 29.4393C29.717 29.7206 29.875 30.1022 29.875 30.5V41"
        stroke={strokeColor}
        strokeWidth="2.25"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

const TABS = [
  {
    key: "application",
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
          {/* 4 Top Selector Cards — Uniform Active & Inactive Styling */}
          <div className="grid grid-cols-2 lg:grid-cols-4 gap-3 lg:gap-4 w-full">
            {TABS.map((item, index) => {
              const isActive = activeIndex === index;
              return (
                <button
                  key={item.key}
                  type="button"
                  data-tab-key={item.key}
                  data-active={isActive ? "true" : "false"}
                  onClick={() => setActiveIndex(index)}
                  onMouseEnter={() => setActiveIndex(index)}
                  className={`group relative h-[126px] lg:h-[167px] px-4 rounded-[18px] flex flex-col gap-3 lg:gap-4 justify-center items-center border cursor-pointer transition-all duration-200 ${
                    isActive
                      ? "bg-[#F57313] border-[#F57313] text-white shadow-sm"
                      : "bg-white border-[#E6E7EF] text-[#292A33] hover:bg-[#FFF3EB] hover:border-[#FFF3EB] hover:text-[#F57313]"
                  }`}
                >
                  <TabIcon type={item.key} isActive={isActive} />

                  <span className="text-[12px] lg:text-[15px] font-[500] text-center leading-6">
                    {item.label}
                  </span>

                  {/* Active bottom pointer arrow */}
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

          {/* 5 Sub-Option Filter Links */}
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
