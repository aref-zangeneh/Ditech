"use client";

import React from "react";
import Link from "next/link";
import Image from "next/image";
import Trash from "../../public/images/icon/trash.svg";
import Plus from "../../public/images/icon/plus-counter.svg";
import {
  useCart,
  useUpdateCartItem,
  useRemoveCartItem,
} from "@/hooks/useStorefront";
import { formatPrice, toPersianDigits } from "@/lib/formatPrice";

const FALLBACK_IMG = "/images/portable-projector.png";

/**
 * Desktop Mini-Cart Hover Dropdown matching Figma 732:6775 (w=395px, 45×45 thumbs, stepper, orange 48px CTA).
 */
const CartMenu = ({ setCartHover }) => {
  const { data: cartData, isLoading } = useCart();
  const updateItem = useUpdateCartItem();
  const removeItem = useRemoveCartItem();

  const items = cartData?.items || [];
  const totalItems = cartData?.totalItems || 0;
  const totalPrice = Number(cartData?.totalPrice || 0);

  return (
    <div
      onMouseLeave={() => setCartHover(false)}
      className="w-[395px] z-50 bg-white p-5 rounded-br-[20px] rounded-bl-[20px] flex flex-col gap-[16px] border border-[#E6E7EF] shadow-[0_8px_24px_rgba(41,42,51,0.10)] yekanImp"
      dir="rtl"
    >
      {/* Header Row (Figma Frame 810) */}
      <div className="flex justify-between items-center border-b border-[#E6E7EF] pb-3">
        <span className="text-[16px] font-[600] text-[#292A33]">سبد خرید</span>
        <span className="text-[12px] font-[400] text-[#6F7285] faNum">
          {toPersianDigits(totalItems)} کالا
        </span>
      </div>

      {isLoading ? (
        <p className="text-[12px] text-[#6F7285] text-center py-6">
          در حال بارگذاری...
        </p>
      ) : items.length === 0 ? (
        <div className="py-6 text-center flex flex-col items-center gap-3">
          <Image
            src="/images/empty-cart.png"
            alt="سبد خرید خالی"
            width={72}
            height={72}
            className="w-[72px] h-[72px] object-contain"
          />
          <p className="text-[13px] font-[500] text-[#292A33]">
            سبد خریدت هنوز خالیه!
          </p>
          <Link
            href="/store"
            onClick={() => setCartHover(false)}
            className="inline-block text-[12px] text-[#F57313] hover:underline"
          >
            مشاهده محصولات فروشگاه
          </Link>
        </div>
      ) : (
        <>
          <div className="flex flex-col divide-y divide-[#E6E7EF]/70 max-h-[270px] overflow-y-auto">
            {items.map((item) => (
              <div key={item.id} className="py-3 first:pt-0 flex flex-col gap-2.5">
                {/* Product Thumb (45×45) + 2-line Title */}
                <div className="flex items-start gap-3">
                  <Link
                    href={`/store/${item.productId}`}
                    onClick={() => setCartHover(false)}
                    className="shrink-0"
                  >
                    <img
                      src={item.image || FALLBACK_IMG}
                      alt={item.title}
                      onError={(e) => {
                        e.currentTarget.src = FALLBACK_IMG;
                      }}
                      className="w-[45px] h-[45px] rounded-[8px] object-contain bg-[#F9F9FD] p-1 border border-[#E6E7EF]/60"
                    />
                  </Link>
                  <div className="min-w-0 flex-1 text-right">
                    {item.isGift && (
                      <span className="inline-flex items-center gap-1 bg-[#FFF3EB] text-[#F57313] text-[10px] font-[600] px-2 py-0.5 rounded-full mb-1">
                        هدیه رایگان
                      </span>
                    )}
                    <Link
                      href={`/store/${item.productId}`}
                      onClick={() => setCartHover(false)}
                      className="text-[12px] text-[#292A33] hover:text-[#F57313] font-[500] line-clamp-2 leading-[1.6] block"
                    >
                      {item.title}
                    </Link>
                    {item.variantLabel && (
                      <p className="text-[11px] text-[#6F7285] mt-0.5">
                        {item.variantLabel}
                      </p>
                    )}
                  </div>
                </div>

                {/* Bottom Row: Price on Right + Stepper on Left */}
                <div className="flex items-center justify-between gap-2">
                  {item.isGift ? (
                    <>
                      <span className="text-[12px] text-[#15803D] bg-[#ECFDF3] border border-[#BBF7D0] px-2 py-0.5 rounded-[6px] font-[700]">
                        رایگان (بدون هزینه)
                      </span>
                      <span className="text-[11px] text-[#6F7285] faNum">
                        تعداد: {toPersianDigits(item.quantity)}
                      </span>
                    </>
                  ) : (
                    <>
                      <span className="text-[13px] text-[#F57313] font-[600] faNum">
                        {formatPrice(item.effectivePrice || 0)}{" "}
                        <span className="text-[11px] font-[400]">تومان</span>
                      </span>

                      <div className="flex items-center gap-1.5">
                        <button
                          type="button"
                          disabled={updateItem.isPending || removeItem.isPending}
                          onClick={() =>
                            item.quantity <= 1
                              ? removeItem.mutate(item.id)
                              : updateItem.mutate({
                                  id: item.id,
                                  quantity: item.quantity - 1,
                                })
                          }
                          className="w-[32px] h-[32px] border border-[#E6E7EF] hover:border-red-300 bg-[#F1F1FB] rounded-[8px] flex items-center justify-center cursor-pointer"
                          title={item.quantity <= 1 ? "حذف" : "کاهش تعداد"}
                        >
                          {item.quantity <= 1 ? (
                            <Image src={Trash} alt="حذف" width={15} height={15} />
                          ) : (
                            <span className="text-[#292A33] font-bold text-xs">
                              −
                            </span>
                          )}
                        </button>
                        <span className="min-w-[32px] h-[32px] px-2 border border-[#E6E7EF] rounded-[8px] text-[#292A33] text-[12px] font-[600] flex items-center justify-center faNum">
                          {toPersianDigits(item.quantity)}
                        </span>
                        <button
                          type="button"
                          disabled={updateItem.isPending}
                          onClick={() =>
                            updateItem.mutate({
                              id: item.id,
                              quantity: item.quantity + 1,
                            })
                          }
                          className="w-[32px] h-[32px] border border-[#E6E7EF] hover:border-[#F57313] bg-[#F1F1FB] rounded-[8px] flex items-center justify-center cursor-pointer"
                          title="افزایش تعداد"
                        >
                          <Image src={Plus} alt="افزایش" width={15} height={15} />
                        </button>
                      </div>
                    </>
                  )}
                </div>
              </div>
            ))}
          </div>

          <div className="border-t border-[#E6E7EF] pt-3 flex items-center justify-between text-[13px]">
            <span className="text-[#6F7285]">مبلغ قابل پرداخت:</span>
            <span className="font-[700] text-[#F57313] faNum">
              {formatPrice(totalPrice)} تومان
            </span>
          </div>

          <Link
            href="/cart"
            onClick={() => setCartHover(false)}
            className="w-full h-[48px] bg-[#F57313] hover:bg-[#e2650c] rounded-[10px] flex items-center justify-center text-[13px] font-[600] text-white transition-colors"
          >
            مشاهده سبد
          </Link>
        </>
      )}
    </div>
  );
};

export default CartMenu;
