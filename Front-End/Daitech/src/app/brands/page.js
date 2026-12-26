"use client";

import React, { useState } from "react";
import Link from "next/link";
import { useBrands } from "@/hooks/useBrands";
import { toPersianDigits } from "@/lib/formatPrice";
import sanitizeHtml from "@/utils/sanitizeHtml";

export default function BrandsPage() {
  const { data: brands = [], isLoading, isError } = useBrands();
  const [query, setQuery] = useState("");

  const filtered = query.trim()
    ? brands.filter(
        (b) =>
          b.name.toLowerCase().includes(query.trim().toLowerCase()) ||
          (b.description || "").toLowerCase().includes(query.trim().toLowerCase())
      )
    : brands;

  return (
    <div className="max-w-[1340px] mx-auto px-4 py-8 space-y-6 yekanImp">
      {/* Breadcrumb */}
      <nav className="bg-white border border-[#E6E7EF] rounded-[10px] px-4 py-2.5 flex items-center gap-2 text-[13px] w-fit">
        <Link href="/" className="text-[#292A33] hover:text-[#F57313]">
          صفحه اصلی
        </Link>
        <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" className="text-[#9CA0B5] shrink-0" aria-hidden="true"><path d="m15 18-6-6 6-6" /></svg>
        <span className="text-[#6F7285]">برندها</span>
      </nav>

      {/* Header & Search */}
      <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4">
        <div className="space-y-1">
          <h1 className="text-[20px] font-[700] text-[#292A33]">
            برندهای محصولات دای‌تک
          </h1>
          <p className="text-[13px] text-[#6F7285] faNum">
            مشاهده و انتخاب از میان {toPersianDigits(brands.length)} برند معتبر و اورجینال با گارانتی رسمی
          </p>
        </div>

        <input
          type="text"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          placeholder="جستجوی نام برند..."
          className="w-full sm:w-[280px] h-[44px] bg-[#F1F1FB] focus:bg-white border border-[#E6E7EF] focus:border-[#F57313] rounded-[10px] px-4 text-[13px] text-[#292A33] focus:outline-none"
        />
      </div>

      {/* Brands Grid */}
      {isLoading ? (
        <div className="py-20 text-center text-[#6F7285]">
          در حال بارگذاری لیست برندها...
        </div>
      ) : isError ? (
        <div className="py-20 text-center text-red-500">
          خطا در دریافت لیست برندها از سرور
        </div>
      ) : filtered.length === 0 ? (
        <div className="py-20 text-center text-[#6F7285]">
          برندی با عبارت «{query}» یافت نشد.
        </div>
      ) : (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-5">
          {filtered.map((brand) => (
            <Link
              key={brand.id}
              href={`/store?brand=${encodeURIComponent(brand.name)}`}
              className="group bg-white border border-[#E6E7EF] hover:border-[#F57313] hover:shadow-md rounded-[20px] p-6 flex flex-col justify-between gap-5 transition-all"
            >
              <div className="flex items-center gap-4">
                {brand.image ? (
                  <div className="w-[88px] h-[64px] rounded-[14px] bg-[#F9F9FD] border border-[#E6E7EF]/70 flex items-center justify-center p-2 shrink-0">
                    <img
                      src={brand.image}
                      alt={brand.name}
                      className="max-h-full max-w-full object-contain group-hover:scale-105 transition-transform"
                    />
                  </div>
                ) : (
                  <div className="w-[88px] h-[64px] rounded-[14px] bg-[#FFF3EB] border border-[#F57313]/20 flex items-center justify-center text-[18px] font-[700] text-[#F57313] shrink-0">
                    {brand.name}
                  </div>
                )}

                <div className="min-w-0 space-y-1">
                  <h2 className="text-[16px] font-[600] text-[#292A33] group-hover:text-[#F57313] transition-colors truncate">
                    {brand.name}
                  </h2>
                  <span className="inline-block text-[11px] bg-[#F1F1FB] text-[#6F7285] px-2.5 py-0.5 rounded-full faNum">
                    {toPersianDigits(brand.productCount)} محصول موجود
                  </span>
                </div>
              </div>

              {brand.description && (
                <div
                  className="text-[12px] text-[#6F7285] leading-6 line-clamp-2"
                  dangerouslySetInnerHTML={{ __html: sanitizeHtml(brand.description) }}
                />
              )}

              <div className="flex items-center justify-between pt-3 border-t border-[#E6E7EF]/70 text-[12px] text-[#F57313] font-[500]">
                <span>مشاهده محصولات {brand.name}</span>
                <svg
                  width="14"
                  height="14"
                  viewBox="0 0 24 24"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="2"
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  aria-hidden="true"
                >
                  <path d="m15 18-6-6 6-6" />
                </svg>
              </div>
            </Link>
          ))}
        </div>
      )}
    </div>
  );
}
