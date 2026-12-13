"use client";

import React from "react";

const AvailabilityToggle = ({ value, onChange }) => (
  <button
    type="button"
    role="switch"
    aria-checked={Boolean(value)}
    onClick={() => onChange(!value)}
    className="w-full flex justify-between items-center px-4 py-3.5 bg-white rounded-[14px] border border-[#E6E7EF] hover:border-[#F57313]/50 cursor-pointer transition-colors"
  >
    <span className="text-[13px] font-[400] text-[#292A33]">فقط محصولات موجود</span>
    <span
      className={`w-[42px] h-[24px] rounded-full p-[3px] flex items-center transition-colors shrink-0 ${
        value ? "bg-[#F57313] justify-start" : "bg-[#F1F1FB] border border-[#E6E7EF] justify-end"
      }`}
    >
      <span className="w-[18px] h-[18px] rounded-full bg-white shadow-xs transition-all" />
    </span>
  </button>
);

export default AvailabilityToggle;
