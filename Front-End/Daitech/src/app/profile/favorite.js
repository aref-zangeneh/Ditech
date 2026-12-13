"use client";

import React from "react";
import Image from "next/image";
import Link from "next/link";
import noFav from "../../../public/images/no-favorite.png";
import { useWishlist, useToggleWishlist } from "@/hooks/useStorefront";
import { formatPrice } from "@/lib/formatPrice";

export default function Favorite() {
  const { data, isLoading } = useWishlist();
  const toggleWishlist = useToggleWishlist();
  const items = data?.items || [];

  return (
    <div className="rounded-[20px] border border-[#E6E7EF] px-5 pt-4 pb-8 yekanImp">
      <div className="flex items-center justify-between border-b border-[#E6E7EF] pb-3">
        <span className="text-[15px] font-[600] text-[#292A33]">علاقه‌مندی‌ها</span>
        <span className="text-[12px] text-[#6F7285] faNum">{items.length} محصول</span>
      </div>

      {isLoading ? (
        <div className="text-center py-16 text-sm text-[#6F7285]">در حال بارگذاری...</div>
      ) : items.length === 0 ? (
        <div className="flex flex-col items-center justify-center py-12 gap-4">
          <Image src={noFav} alt="no favorite" />
          <p className="text-sm text-[#6F7285]">هنوز محصولی به لیست علاقه‌مندی‌ها اضافه نکرده‌اید.</p>
          <Link
            href="/store"
            className="px-5 py-2.5 rounded-[10px] bg-[#F57313] text-white text-xs font-medium"
          >
            مشاهده محصولات فروشگاه
          </Link>
        </div>
      ) : (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-5 pt-6">
          {items.map((item) => (
            <div
              key={item.id}
              className="rounded-2xl border border-[#E6E7EF] p-4 flex flex-col justify-between gap-3 bg-white"
            >
              <Link href={`/store/${item.id}`} className="flex flex-col items-center gap-3">
                <img
                  src={item.image || "/images/blog1.png"}
                  alt={item.title}
                  className="h-[160px] object-contain"
                />
                <p className="text-sm font-[500] text-[#292A33] text-center line-clamp-2 hover:text-[#F57313]">
                  {item.title}
                </p>
              </Link>

              <div className="text-center text-[#F57313] font-[600] text-sm faNum">
                {formatPrice(item.effectivePrice || item.price)} تومان
              </div>

              <div className="flex items-center gap-2 pt-2">
                <Link
                  href={`/store/${item.id}`}
                  className="flex-1 text-center py-2 rounded-xl bg-[#FFF3EB] text-[#F57313] text-xs font-medium hover:bg-[#F57313] hover:text-white transition-colors"
                >
                  مشاهده محصول
                </Link>
                <button
                  type="button"
                  onClick={() => toggleWishlist.mutate(item.id)}
                  className="px-3 py-2 rounded-xl border border-[#E6E7EF] text-xs text-red-500 hover:bg-red-50 cursor-pointer"
                >
                  حذف
                </button>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
