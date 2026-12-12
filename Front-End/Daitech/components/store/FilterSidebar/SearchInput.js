"use client";

import React from "react";

const SearchInput = ({ value, onChange, placeholder = "جستجو از میان نتایج..." }) => {
  return (
    <div className="relative w-full">
      <input
        type="text"
        value={value}
        onChange={onChange}
        placeholder={placeholder}
        className="w-full h-[42px] pr-3.5 pl-10 rounded-[10px] bg-[#F1F1FB] border border-transparent text-[12px] text-[#292A33] placeholder:text-[#8E91A4] focus:bg-white focus:border-[#F57313] focus:outline-none transition-all"
      />
      <svg
        width="16"
        height="16"
        viewBox="0 0 24 24"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        strokeLinecap="round"
        strokeLinejoin="round"
        className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-[#6F7285]"
      >
        <circle cx="11" cy="11" r="8" />
        <path d="m21 21-4.3-4.3" />
      </svg>
    </div>
  );
};

export default SearchInput;
