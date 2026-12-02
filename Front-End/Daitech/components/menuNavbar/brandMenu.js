"use client";

import React from "react";
import Link from "next/link";
import Image from "next/image";
import arrowOrange from "../../public/images/icon/arrow-left-orange.svg";
import { useBrands } from "@/hooks/useBrands";

const BrandMenu = ({ setBrandHover }) => {
  const { data: brands = [], isLoading } = useBrands();

  return (
    <div
      onMouseLeave={() => setBrandHover(false)}
      className="w-[520px] z-50 bg-white p-5 rounded-br-[20px] rounded-bl-[20px] border border-[#E6E7EF] shadow-[0_6px_18px_rgba(0,0,0,0.08)] space-y-4 yekanImp"
    >
      <div className="flex items-center justify-between border-b border-[#E6E7EF] pb-3">
        <span className="text-[14px] font-[600] text-[#292A33]">
          برندهای منتخب دای‌تک
        </span>
        <Link
          href="/brands"
          onClick={() => setBrandHover(false)}
          className="flex items-center gap-1.5 text-[12px] text-[#F57313] hover:underline"
        >
          <span>مشاهده همه برندها</span>
          <Image src={arrowOrange} alt="arrow" width={6} height={10} />
        </Link>
      </div>

      {isLoading ? (
        <div className="py-6 text-center text-[12px] text-[#6F7285]">
          در حال بارگذاری برندها...
        </div>
      ) : brands.length === 0 ? (
        <div className="py-6 text-center text-[12px] text-[#6F7285]">
          هنوز برندی ثبت نشده است.
        </div>
      ) : (
        <div className="grid grid-cols-2 gap-2.5 max-h-[320px] overflow-y-auto">
          {brands.map((brand) => (
            <Link
              key={brand.id}
              href={`/store?brand=${encodeURIComponent(brand.name)}`}
              onClick={() => setBrandHover(false)}
              className="flex items-center justify-between gap-3 p-2.5 rounded-[12px] border border-[#E6E7EF]/70 bg-[#F9F9FD] hover:border-[#F57313] hover:bg-[#FFF3EB] transition-all group"
            >
              <div className="flex items-center gap-2.5 min-w-0">
                {brand.image ? (
                  <img
                    src={brand.image}
                    alt={brand.name}
                    className="w-10 h-10 object-contain rounded-[8px] bg-white p-1 border border-[#E6E7EF]/60 shrink-0"
                  />
                ) : (
                  <div className="w-10 h-10 rounded-[8px] bg-white border border-[#E6E7EF] flex items-center justify-center text-[13px] font-[700] text-[#F57313] shrink-0">
                    {brand.name.slice(0, 2)}
                  </div>
                )}
                <div className="min-w-0">
                  <p className="text-[13px] font-[500] text-[#292A33] group-hover:text-[#F57313] truncate">
                    {brand.name}
                  </p>
                  <p className="text-[11px] text-[#6F7285] faNum">
                    {brand.productCount} محصول
                  </p>
                </div>
              </div>
            </Link>
          ))}
        </div>
      )}
    </div>
  );
};

export default BrandMenu;
