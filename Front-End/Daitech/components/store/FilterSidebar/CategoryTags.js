"use client";

import React, { useState } from "react";
import { useCategories, flattenCategories } from "@/hooks/useCategories";

const CategoryTagsFilter = ({ selected = "", onChange }) => {
  const [open, setOpen] = useState(true);
  const { data: categoryTree = [] } = useCategories();
  const categories = flattenCategories(categoryTree);

  const handleSelect = (tag) => {
    onChange(tag === selected ? "" : tag);
  };

  if (categories.length === 0) return null;

  return (
    <div className="bg-white border border-[#E6E7EF] rounded-[14px] overflow-hidden">
      <button
        type="button"
        onClick={() => setOpen((v) => !v)}
        className="w-full px-4 py-3.5 flex items-center justify-between text-[13px] font-[500] text-[#292A33] cursor-pointer hover:text-[#F57313] transition-colors"
      >
        <span>تگ‌های دسته‌بندی</span>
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
        <div className="px-4 pb-4 flex flex-wrap gap-2">
          {categories.map((cat) => {
            const active = selected === cat.name;
            return (
              <button
                key={cat.id}
                type="button"
                onClick={() => handleSelect(cat.name)}
                className={`px-3 py-1.5 rounded-[8px] text-[12px] border cursor-pointer transition-all ${
                  active
                    ? "bg-[#F57313] border-[#F57313] text-white font-[500]"
                    : "bg-white border-[#E6E7EF] text-[#6F7285] hover:border-[#F57313] hover:text-[#F57313]"
                }`}
              >
                {cat.name}
              </button>
            );
          })}
        </div>
      )}
    </div>
  );
};

export default CategoryTagsFilter;
