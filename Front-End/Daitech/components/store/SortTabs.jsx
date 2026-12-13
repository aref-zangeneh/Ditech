"use client";

import React from "react";
import Image from "next/image";
import sortIcon from "../../public/images/icon/sort.svg";

const SORT_OPTIONS = [
  { label: "جدیدترین", value: "latest" },
  { label: "پرفروش‌ترین", value: "bestseller" },
  { label: "ارزان‌ترین", value: "cheap" },
  { label: "گران‌ترین", value: "expensive" },
  { label: "پیشنهاد دای‌تک", value: "recommended" },
];

const SortTabs = ({ current, onChange }) => (
  <div className="flex flex-wrap items-center gap-2 sm:gap-2.5 yekanImp">
    <div className="flex items-center gap-1.5 shrink-0">
      <Image src={sortIcon} alt="مرتب‌سازی" width={20} height={20} className="w-[20px] h-[20px]" />
      <span className="text-[13px] lg:text-[14px] font-[500] text-[#292A33] whitespace-nowrap">
        مرتب‌سازی بر اساس
      </span>
    </div>

    <div className="flex flex-wrap items-center gap-1.5 sm:gap-2">
      {SORT_OPTIONS.map((opt) => {
        const isActive = current === opt.value;
        return (
          <button
            key={opt.value}
            type="button"
            onClick={() => onChange(opt.value)}
            className={`px-3 py-1.5 sm:px-3.5 sm:py-2 rounded-[10px] text-[12px] sm:text-[13px] cursor-pointer transition-all whitespace-nowrap ${
              isActive
                ? "bg-[#F57313] text-white font-[500] border border-[#F57313]"
                : "bg-white text-[#6F7285] font-[400] border border-[#E6E7EF] hover:border-[#F57313] hover:text-[#F57313]"
            }`}
          >
            {opt.label}
          </button>
        );
      })}
    </div>
  </div>
);

export default SortTabs;
