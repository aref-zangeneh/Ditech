"use client";

import Image from "next/image";
import Link from "next/link";
import React, { useState } from "react";
import speaker from "../../public/images/speker_product.png";
import arrowLeft from "../../public/images/icon/arrow-left-orange.svg";
import { useCategories } from "@/hooks/useCategories";
import { useProducts } from "@/hooks/useProducts";
import { formatPrice } from "@/lib/formatPrice";

const ProductCategory = ({ setIsHovered }) => {
  const [hoveredIndex, setHoveredIndex] = useState(0);
  const { data: categories = [], isLoading } = useCategories({ topMenuOnly: true });

  const activeCategory = categories[hoveredIndex] || categories[0] || null;
  const hasChildren = activeCategory?.children && activeCategory.children.length > 0;

  // When a category has no subcategories, show its real products in the right panel
  const { data: categoryProductsData } = useProducts({
    page: 1,
    sort: "latest",
    filters: activeCategory && !hasChildren ? { category: [activeCategory.name] } : {},
  });

  const categoryProducts =
    activeCategory && !hasChildren ? (categoryProductsData?.products || []).slice(0, 6) : [];

  return (
    <div
      onMouseLeave={() => {
        setIsHovered(false);
        setHoveredIndex(0);
      }}
      className="w-full max-w-[1340px] mx-auto z-50 bg-white p-5 rounded-br-[20px] rounded-bl-[20px] flex flex-col md:flex-row justify-start items-start gap-[25px] border border-[#E6E7EF] shadow-[0_1px_3px_rgba(0,0,0,0.08)]"
    >
      {/* Top-level Categories from Admin -> Catalog -> Categories */}
      <div className="bg-[#F1F1FB] rounded-[8px] p-4 flex flex-col gap-2 w-full md:max-w-[260px]">
        {isLoading ? (
          <div className="py-4 px-2 text-[13px] text-[#6F7285]">در حال بارگذاری دسته‌بندی‌ها...</div>
        ) : categories.length === 0 ? (
          <div className="py-4 px-2 text-[13px] text-[#6F7285]">دسته‌بندی‌ای ثبت نشده است</div>
        ) : (
          categories.map((cat, idx) => {
            const isActive = activeCategory?.id === cat.id;
            return (
              <Link
                key={cat.id}
                href={`/store?category=${encodeURIComponent(cat.name)}`}
                onMouseEnter={() => setHoveredIndex(idx)}
                onClick={() => setIsHovered(false)}
                className={`cursor-pointer py-[12px] px-[10px] rounded-[7px] text-[13px] font-[400] w-full flex items-center justify-between transition-colors ${
                  isActive
                    ? "bg-[#FFFFFF] text-[#F57313]"
                    : "text-[#292A33] hover:bg-[#FFFFFF] hover:text-[#F57313]"
                }`}
              >
                <span className="truncate">{cat.name}</span>
                {isActive && (
                  <Image
                    src={arrowLeft}
                    alt="arrow"
                    width={7}
                    height={3}
                  />
                )}
              </Link>
            );
          })
        )}
      </div>

      {/* Subcategories OR Live Category Products */}
      <div className="flex flex-col gap-4 flex-1 w-full">
        {activeCategory && (
          <div className="flex items-center justify-between border-b border-[#E6E7EF] pb-3">
            <span className="text-[14px] font-[600] text-[#292A33]">
              {activeCategory.name}
            </span>
            <Link
              href={`/store?category=${encodeURIComponent(activeCategory.name)}`}
              onClick={() => setIsHovered(false)}
              className="text-[12px] text-[#F57313] hover:underline flex items-center gap-1"
            >
              <span>مشاهده همه محصولات {activeCategory.name}</span>
              <Image src={arrowLeft} alt="all" width={6} height={6} />
            </Link>
          </div>
        )}

        {hasChildren ? (
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
            {activeCategory.children.map((sub) => (
              <div key={sub.id} className="flex flex-col gap-1">
                <Link
                  href={`/store?category=${encodeURIComponent(sub.name)}`}
                  onClick={() => setIsHovered(false)}
                  className="py-[8px] px-[12px] flex gap-[12px] items-center rounded-[10px] hover:bg-[#FFF3EB] text-[#292A33] hover:text-[#F57313] cursor-pointer transition-colors"
                >
                  <Image src={speaker} width={36} height={36} alt={sub.name} className="rounded object-contain" />
                  <div className="flex flex-col">
                    <span className="text-[13px] font-[500]">{sub.name}</span>
                    {sub.productCount > 0 && (
                      <span className="text-[11px] text-[#6F7285] faNum">
                        {sub.productCount} محصول
                      </span>
                    )}
                  </div>
                </Link>
                {sub.children?.length > 0 && (
                  <div className="pr-12 flex flex-col gap-1">
                    {sub.children.map((grand) => (
                      <Link
                        key={grand.id}
                        href={`/store?category=${encodeURIComponent(grand.name)}`}
                        onClick={() => setIsHovered(false)}
                        className="text-[12px] text-[#6F7285] hover:text-[#F57313] py-0.5"
                      >
                        {grand.name}
                      </Link>
                    ))}
                  </div>
                )}
              </div>
            ))}
          </div>
        ) : (
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
            {categoryProducts.length > 0 ? (
              categoryProducts.map((prod) => (
                <Link
                  key={prod.id}
                  href={`/store/${prod.id}`}
                  onClick={() => setIsHovered(false)}
                  className="py-[8px] px-[12px] flex gap-[12px] items-center rounded-[10px] hover:bg-[#FFF3EB] text-[#292A33] hover:text-[#F57313] cursor-pointer transition-colors"
                >
                  <img
                    src={prod.image || "/images/blog1.png"}
                    alt={prod.title}
                    className="w-[44px] h-[44px] object-contain rounded"
                  />
                  <div className="flex flex-col min-w-0">
                    <span className="text-[13px] font-[400] truncate">{prod.title}</span>
                    <span className="text-[11px] text-[#F57313] faNum">
                      {Number(prod.effectivePrice || prod.price || 0) > 0
                        ? `${formatPrice(prod.effectivePrice || prod.price)} تومان`
                        : "تماس بگیرید"}
                    </span>
                  </div>
                </Link>
              ))
            ) : (
              <div className="text-[13px] text-[#6F7285] py-4">
                هنوز محصولی در این دسته‌بندی ثبت نشده است.
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
};

export default ProductCategory;
