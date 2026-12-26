"use client";

import React, { useMemo, useState } from "react";
import Link from "next/link";
import { useToggleWishlist, useWishlist } from "@/hooks/useStorefront";
import { formatPrice } from "@/lib/formatPrice";
import ProfilePagination from "../../../components/profile/ProfilePagination";
import { DEMO_FAVORITES } from "../../../components/profile/profileDemoData";

function TrashIcon() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path
        d="M4 7H20M9 7V5C9 4.45 9.45 4 10 4H14C14.55 4 15 4.45 15 5V7M6 7L7 19C7.05 19.55 7.5 20 8.05 20H15.95C16.5 20 16.95 19.55 17 19L18 7"
        stroke="#6F7285"
        strokeWidth="1.6"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

const PAGE_SIZE = 3;

const Favorite = ({ demoMode = false, demoState = "filled" }) => {
  const { data: wishlistData, isLoading } = useWishlist();
  const toggleWishlist = useToggleWishlist();

  const [demoItems, setDemoItems] = useState(() =>
    demoState === "empty" ? [] : DEMO_FAVORITES
  );
  const [currentPage, setCurrentPage] = useState(1);

  const items = useMemo(() => {
    if (demoMode) {
      return demoState === "empty" && demoItems === DEMO_FAVORITES
        ? []
        : demoItems;
    }
    return wishlistData?.items || [];
  }, [demoMode, demoState, demoItems, wishlistData]);

  const totalPages = Math.max(1, Math.ceil(items.length / PAGE_SIZE));
  const safePage = Math.min(currentPage, totalPages);
  const visibleItems = items.slice(
    (safePage - 1) * PAGE_SIZE,
    safePage * PAGE_SIZE
  );

  const handleRemove = (id) => {
    if (demoMode) {
      setDemoItems((prev) => prev.filter((item) => item.id !== id));
      return;
    }
    toggleWishlist.mutate(id);
  };

  return (
    <div className="w-full flex flex-col gap-[24px] yekanImp" dir="rtl">
      <div className="flex items-center justify-between w-full">
        <h1 className="text-[18px] font-[600] text-[#292A33] leading-none">
          علاقه‌مندی‌ها
        </h1>
      </div>

      {!demoMode && isLoading ? (
        <div className="py-16 text-center text-[#6F7285] text-[13px]">
          در حال دریافت علاقه‌مندی‌ها...
        </div>
      ) : items.length === 0 ? (
        /* Empty State — Exact Figma 739:5252 */
        <div className="flex-1 min-h-[380px] flex flex-col items-center justify-center gap-[24px] py-10">
          <img
            src="/images/profile/empty-favorites.svg"
            alt="هیچ کالای مورد علاقه‌ای پیدا نشد"
            className="w-[128px] h-[128px] object-contain"
          />
          <p className="text-[13px] font-[400] text-[#292A33] text-center">
            هیچ کالای مورد علاقه‌ای پیدا نشد!
          </p>
        </div>
      ) : (
        /* Filled Favorites List — Exact Figma 688:9387 */
        <div className="flex flex-col gap-[24px] w-full">
          {visibleItems.map((item, idx) => {
            const imgSrc =
              item.image ||
              item.pictures?.[0] ||
              "/images/khanegi_projector.png";
            const itemTitle = item.title || item.name || "محصول دای‌تک";
            const effectivePrice = Number(item.effectivePrice ?? item.price ?? 0);
            const oldPrice =
              Number(item.off) > 0
                ? Number(item.price || 0)
                : Number(item.oldPrice || 0);
            const hasDiscount = oldPrice > effectivePrice;

            return (
              <React.Fragment key={item.id}>
                <div className="flex items-center gap-[16px] sm:gap-[20px] w-full">
                  <Link
                    href={`/store/${item.id}`}
                    className="w-[82px] h-[82px] sm:w-[93px] sm:h-[93px] shrink-0 rounded-[12px] bg-[#F9F9FD] flex items-center justify-center p-2 overflow-hidden"
                  >
                    <img
                      src={imgSrc}
                      alt={itemTitle}
                      className="w-full h-full object-contain"
                    />
                  </Link>

                  <div className="flex-1 min-w-0 flex flex-col gap-[16px] sm:gap-[18px]">
                    <Link
                      href={`/store/${item.id}`}
                      className="text-[14px] font-[600] text-[#292A33] hover:text-[#F57313] leading-snug line-clamp-2 transition-colors"
                    >
                      {itemTitle}
                    </Link>

                    <div className="flex flex-wrap items-center justify-between gap-[14px] w-full">
                      <div className="flex items-center gap-[8px] flex-wrap">
                        {hasDiscount && (
                          <>
                            <span className="text-[13px] font-[400] text-[#6F7285] line-through">
                              {formatPrice(oldPrice)}
                            </span>
                            <span className="w-px h-[18px] bg-[#E3E6F8]" />
                          </>
                        )}
                        <div className="inline-flex items-baseline gap-[3px] text-[#F57313]">
                          <span className="text-[16px] font-[600] leading-none">
                            {formatPrice(effectivePrice)}
                          </span>
                          <span className="text-[11px] font-[400] leading-[20px]">
                            تومان
                          </span>
                        </div>
                      </div>

                      <button
                        type="button"
                        onClick={() => handleRemove(item.id)}
                        disabled={toggleWishlist.isPending}
                        aria-label="حذف از علاقه‌مندی‌ها"
                        title="حذف از علاقه‌مندی‌ها"
                        className="w-[37px] h-[37px] shrink-0 rounded-[10px] bg-[#F1F1FB] border border-[#E6E7EF] hover:bg-red-50 hover:border-red-200 flex items-center justify-center transition-colors cursor-pointer"
                      >
                        <TrashIcon />
                      </button>
                    </div>
                  </div>
                </div>

                {idx < visibleItems.length - 1 && (
                  <div className="w-full h-px bg-[#E6E7EF]" />
                )}
              </React.Fragment>
            );
          })}

          <ProfilePagination
            currentPage={safePage}
            totalPages={totalPages}
            onPageChange={setCurrentPage}
          />
        </div>
      )}
    </div>
  );
};

export default Favorite;
