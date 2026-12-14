"use client";

import React from "react";
import { toPersianDigits } from "./profileDemoData";

/**
 * Pixel-faithful Figma profile pagination bar (node 689:10018):
 * RTL order: [ بعدی (orange, 100px) ] [ ۱ ] [ ۲ ] ... [ N ] [ قبلی (outlined, 100px) ]
 */
export default function ProfilePagination({
  currentPage = 1,
  totalPages = 1,
  onPageChange,
}) {
  if (!totalPages || totalPages <= 1) return null;

  const pages = Array.from({ length: totalPages }, (_, i) => i + 1);
  const canNext = currentPage < totalPages;
  const canPrev = currentPage > 1;

  return (
    <div
      className="flex flex-wrap items-center justify-center gap-[8px] w-full pt-2 yekanImp"
      dir="rtl"
    >
      <button
        type="button"
        disabled={!canNext}
        onClick={() => canNext && onPageChange(currentPage + 1)}
        className={`w-[92px] sm:w-[100px] h-[37px] rounded-[10px] text-[13px] font-[400] flex items-center justify-center transition-colors ${
          canNext
            ? "bg-[#F57313] hover:bg-[#e0650a] text-white cursor-pointer"
            : "bg-[#F57313]/50 text-white cursor-not-allowed"
        }`}
      >
        بعدی
      </button>

      {pages.map((page) => {
        const active = page === currentPage;
        return (
          <button
            key={page}
            type="button"
            onClick={() => onPageChange(page)}
            aria-current={active ? "page" : undefined}
            className={`w-[37px] h-[37px] rounded-[10px] border border-[#E6E7EF] text-[13px] font-[400] flex items-center justify-center transition-colors cursor-pointer ${
              active
                ? "bg-[#F1F1FB] text-[#292A33] font-[500]"
                : "bg-white text-[#6F7285] hover:bg-[#F9F9FD]"
            }`}
          >
            {toPersianDigits(page)}
          </button>
        );
      })}

      <button
        type="button"
        disabled={!canPrev}
        onClick={() => canPrev && onPageChange(currentPage - 1)}
        className={`w-[92px] sm:w-[100px] h-[37px] rounded-[10px] border border-[#E6E7EF] text-[13px] font-[400] flex items-center justify-center transition-colors ${
          canPrev
            ? "bg-white text-[#6F7285] hover:bg-[#F9F9FD] cursor-pointer"
            : "bg-white text-[#6F7285]/50 cursor-not-allowed"
        }`}
      >
        قبلی
      </button>
    </div>
  );
}
