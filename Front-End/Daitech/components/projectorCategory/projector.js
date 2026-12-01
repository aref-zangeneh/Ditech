"use client";
import Image from "next/image";
import React, { useState } from "react";
import projectorPrice from "@/../../public/images/icon/projector-price.svg";
import projectorResolution from "@/../../public/images/icon/projector-resolution.svg";
import projectorCategory from "@/../../public/images/icon/projector-category.svg";
import projectorApplication from "@/../../public/images/icon/projector-application.svg";
import hoverArrow from "@/../../public/images/icon/hover-arrow.svg";

const Projector = () => {
  const [hoveredIndex, setHoveredIndex] = useState(0);

  const items = [
    {
      icon: projectorApplication,
      label: "پروژکتور براساس کاربرد",
    },
    {
      icon: projectorCategory,
      label: "پروژکتور براساس نوع",
    },
    {
      icon: projectorPrice,
      label: "پروژکتور براساس قیمت",
    },
    {
      icon: projectorResolution,
      label: "پروژکتور براساس رزلوشن",
    },
  ];

  const subItems = [
    "پروژکتورهای مناسب سالن و فضاهای بزرگ",
    "پروژکتورهای مناسب آموزش",
    "پروژکتورهای سینمای خانگی",
    "پروژکتورهای اداری",
    "پروژکتورهای قابل حمل",
  ];

  return (
    <>
      <div className="hidden lg:flex flex-col gap-[30px] mx-[277px]">
        {/* Title */}
        <div className="flex gap-2 justify-start items-center">
          <div className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]"></div>
          <span className="font-[600] text-[18px] text-[#292A33]">
            با توجه به نیازت انتخاب کن!
          </span>
          <span className="border-solid border-r-[2px] w-[12px] h-[12px] border-[#E6E7EF]"></span>
          <span className="font-[400] text-[13px] text-[#6F7285]">
            پروژکتور مناسب‌تو اینجا پیدا کن!
          </span>
        </div>

        <div className="flex flex-col justify-between items-start gap-[40px]">
          {/* Top Boxes */}
          <div className="flex justify-between items-start gap-4 w-full">
            {items.map((item, index) => (
              <div
                key={index}
                onMouseEnter={() => setHoveredIndex(index)}
                onMouseLeave={() => setHoveredIndex(null)}
                className={`relative px-[65px] py-[35px] rounded-[18px] flex flex-col gap-4 justify-center items-center  w-full transition-all duration-200
              ${
                hoveredIndex === index
                  ? "bg-[#F57313] border-[#F57313] border-[1px] border-solid"
                  : "bg-white border-[#E6E7EF] border-[1px] border-solid"
              }`}
              >
                <Image src={item.icon} alt="icon" />
                <p
                  className={`text-base font-[400] ${
                    hoveredIndex === index ? "text-white" : "text-[#292A33]"
                  }`}
                >
                  {item.label}
                </p>

                {/* فلش پایین باکس */}
                {hoveredIndex === index && (
                  <div className="absolute -bottom-[15px]">
                    <Image src={hoverArrow} alt="arrow" />
                  </div>
                )}
              </div>
            ))}
          </div>

          {/* Sub Boxes (پایینی‌ها) */}
          <div
            className={`flex justify-between items-start gap-4 w-full transition-opacity duration-300 ${
              hoveredIndex !== null
                ? "opacity-100 visible"
                : "opacity-0 invisible"
            }`}
          >
            {subItems.map((text, i) => (
              <div
                key={i}
                className="py-[50px] rounded-[16px] bg-[#F1F1FB] w-full"
              >
                <p className="text-[13px] font-[400] text-[#292A33] text-center text-nowrap">
                  {text}
                </p>
              </div>
            ))}
          </div>
        </div>
      </div>
      <div className="lg:hidden flex flex-col gap-[30px] px-4">
        {/* Title */}
        <div className="flex gap-2 justify-start items-center">
          <div className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]"></div>
          <span className="font-[600] text-[16px] text-[#292A33]">
            با توجه به نیازت انتخاب کن!
          </span>
          <span className="border-solid border-r-[2px] w-[12px] h-[12px] border-[#E6E7EF]"></span>
          <span className="font-[400] text-[11px] text-[#6F7285]">
            پروژکتور مناسب‌تو اینجا پیدا کن!
          </span>
        </div>

        <div className="flex flex-col justify-between items-start gap-[40px]">
          {/* Top Boxes */}
          <div className="flex justify-between items-start gap-4 w-full">
            {items.map((item, index) => (
              <div
                key={index}
                onMouseEnter={() => setHoveredIndex(index)}
                onMouseLeave={() => setHoveredIndex(null)}
                className={`relative px-[14px] py-[10px] rounded-[18px] flex flex-col gap-4 justify-center items-center  w-full transition-all duration-200
              ${
                hoveredIndex === index
                  ? "bg-[#F57313] border-[#F57313] border-[1px] border-solid"
                  : "bg-white border-[#E6E7EF] border-[1px] border-solid"
              }`}
              >
                <Image src={item.icon} alt="icon" width={31} height={31} />
                <p
                  className={`text-[11px] font-[400] text-center ${
                    hoveredIndex === index ? "text-white" : "text-[#292A33]"
                  }`}
                >
                  {item.label}
                </p>

                {/* فلش پایین باکس */}
                {hoveredIndex === index && (
                  <div className="absolute -bottom-[15px]">
                    <Image src={hoverArrow} alt="arrow" />
                  </div>
                )}
              </div>
            ))}
          </div>

          <div
            className={`flex flex-col gap-2 justify-between items-start gap-4 w-full transition-opacity duration-300 ${
              hoveredIndex !== null
                ? "opacity-100 visible"
                : "opacity-0 invisible"
            }`}
          >
            {subItems.map((text, i) => (
              <div
                key={i}
                className="py-[10px] px-[14px] rounded-[16px] bg-[#F1F1FB] w-full"
              >
                <p className="text-[13px] font-[400] text-[#292A33] text-center text-nowrap">
                  {text}
                </p>
              </div>
            ))}
          </div>
        </div>
      </div>
    </>
  );
};

export default Projector;
