"use client";

import React, { useState } from "react";
import SearchInput from "./SearchInput";
import { useCategories, flattenCategories } from "@/hooks/useCategories";

const CategoryFilterAccordion = ({ selected = [], onChange }) => {
  const [open, setOpen] = useState(true);
  const [search, setSearch] = useState("");
  const { data: categoryTree = [], isLoading } = useCategories();
  const allCategories = flattenCategories(categoryTree);

  const visibleCategories = search.trim()
    ? allCategories.filter((c) => c.name.includes(search.trim()))
    : allCategories;

  const toggle = (catName) => {
    const updated = selected.includes(catName)
      ? selected.filter((c) => c !== catName)
      : [...selected, catName];
    onChange(updated);
  };

  return (
    <div className="bg-white border border-[#E6E7EF] rounded-[14px] overflow-hidden">
      <button
        type="button"
        onClick={() => setOpen((v) => !v)}
        className="w-full px-4 py-3.5 flex items-center justify-between text-[13px] font-[500] text-[#292A33] cursor-pointer hover:text-[#F57313] transition-colors"
      >
        <span>دسته‌بندی‌ها</span>
        <svg
          width="16"
          height="16"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          strokeWidth="2"
          strokeLinecap="round"
          strokeLinejoin="round"
          className={`text-[#6F7285] transition-transform duration-200 ${open ? "rotate-180" : ""}`}
        >
          <path d="m6 9 6 6 6-6" />
        </svg>
      </button>

      {open && (
        <div className="px-4 pb-4 space-y-3">
          <SearchInput
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="جستجو..."
          />

          {isLoading ? (
            <div className="text-[12px] text-[#8E91A4] py-2">در حال بارگذاری...</div>
          ) : visibleCategories.length === 0 ? (
            <div className="text-[12px] text-[#8E91A4] py-2">دسته‌بندی‌ای یافت نشد</div>
          ) : (
            <div className="space-y-2 max-h-[210px] overflow-y-auto">
              {visibleCategories.map((cat) => {
                const checked = selected.includes(cat.name);
                return (
                  <button
                    key={cat.id}
                    type="button"
                    onClick={() => toggle(cat.name)}
                    className="w-full flex items-center justify-between gap-2.5 py-1 text-right cursor-pointer group"
                    style={{ paddingRight: `${cat.depth * 12}px` }}
                  >
                    <span className="flex items-center gap-2.5 min-w-0">
                      <span
                        className={`w-[18px] h-[18px] rounded-[5px] flex items-center justify-center shrink-0 transition-colors ${
                          checked
                            ? "bg-[#F57313] text-white"
                            : "bg-[#F1F1FB] border border-[#E6E7EF] group-hover:border-[#F57313]"
                        }`}
                      >
                        {checked && (
                          <svg width="11" height="11" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="3" strokeLinecap="round" strokeLinejoin="round">
                            <polyline points="20 6 9 17 4 12" />
                          </svg>
                        )}
                      </span>
                      <span
                        className={`text-[13px] truncate transition-colors ${
                          checked ? "text-[#F57313] font-[500]" : "text-[#292A33] group-hover:text-[#F57313]"
                        }`}
                      >
                        {cat.name}
                      </span>
                    </span>
                  </button>
                );
              })}
            </div>
          )}
        </div>
      )}
    </div>
  );
};

export default CategoryFilterAccordion;
