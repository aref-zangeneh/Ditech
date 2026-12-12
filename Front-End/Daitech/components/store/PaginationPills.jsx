"use client";

import React from "react";

const PaginationPills = ({ page = 1, count = 1, onChange }) => {
  if (!count || count <= 1) return null;

  const pages = Array.from({ length: count }, (_, i) => i + 1);
  const canPrev = page > 1;
  const canNext = page < count;

  return (
    <nav
      aria-label="صفحه‌بندی محصولات"
      className="flex flex-wrap items-center justify-center gap-2 pt-8 yekanImp"
    >
      {/* Next Button (Orange Filled — Matches Figma 457:1024) */}
      <button
        type="button"
        disabled={!canNext}
        onClick={() => canNext && onChange(page + 1)}
        className={`h-[40px] px-5 rounded-[10px] text-[13px] font-[500] transition-colors ${
          canNext
            ? "bg-[#F57313] hover:bg-[#e0650a] text-white cursor-pointer"
            : "bg-[#F1F1FB] text-[#9CA0B5] cursor-not-allowed"
        }`}
      >
        بعدی
      </button>

      {/* Numbered Page Pills */}
      {pages.map((p) => {
        const isCurrent = p === page;
        return (
          <button
            key={p}
            type="button"
            onClick={() => onChange(p)}
            aria-current={isCurrent ? "page" : undefined}
            className={`w-[40px] h-[40px] rounded-[10px] border text-[13px] transition-colors cursor-pointer ${
              isCurrent
                ? "bg-[#FFF3EB] border-[#F57313] text-[#F57313] font-[700]"
                : "bg-white border-[#E6E7EF] text-[#292A33] hover:border-[#F57313] hover:text-[#F57313] font-[500]"
            }`}
          >
            {p.toLocaleString("fa-IR")}
          </button>
        );
      })}

      {/* Previous Button (White Outlined — Matches Figma 457:1024) */}
      <button
        type="button"
        disabled={!canPrev}
        onClick={() => canPrev && onChange(page - 1)}
        className={`h-[40px] px-5 rounded-[10px] border text-[13px] font-[500] transition-colors ${
          canPrev
            ? "bg-white border-[#E6E7EF] hover:border-[#F57313] text-[#292A33] hover:text-[#F57313] cursor-pointer"
            : "bg-[#F9F9FD] border-[#E6E7EF] text-[#9CA0B5] cursor-not-allowed"
        }`}
      >
        قبلی
      </button>
    </nav>
  );
};

export default PaginationPills;
