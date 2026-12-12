"use client";

import React from "react";
import Image from "next/image";
import RecommendedProductsSlider from "./RecommendedProductsSlider";

/**
 * Empty cart page view matching Figma 603:1882 (Desktop) & 1040:13529 (Mobile).
 */
export default function EmptyCartView() {
  return (
    <div className="space-y-12 lg:space-y-[70px] yekanImp">
      {/* Empty Cart Section */}
      <section className="space-y-[20px]" aria-label="سبد خرید خالی">
        <div className="flex items-center gap-[10px]">
          <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
          <h1 className="text-[16px] lg:text-[18px] font-[600] text-[#292A33]">
            سبد خرید
          </h1>
        </div>

        <div className="w-full bg-white border border-[#E6E7EF] rounded-[20px] min-h-[250px] sm:min-h-[278px] py-[44px] sm:py-[52px] px-[24px] flex flex-col items-center justify-center gap-[20px] text-center">
          <Image
            src="/images/empty-cart.png"
            alt="سبد خرید خالی"
            width={128}
            height={128}
            priority
            className="w-[104px] h-[104px] sm:w-[128px] sm:h-[128px] object-contain"
          />
          <p className="text-[14px] sm:text-[16px] font-[500] text-[#292A33]">
            سبد خریدت هنوز خالیه!
          </p>
        </div>
      </section>

      {/* Recommended Products Slider */}
      <RecommendedProductsSlider />
    </div>
  );
}
