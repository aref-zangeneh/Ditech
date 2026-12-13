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
import { formatPrice } from "@/lib/formatPrice";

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
      className="w-[395px] z-50 bg-white p-3 rounded-br-[20px] rounded-bl-[20px] flex flex-col border border-[#E6E7EF] shadow-[0_6px_18px_rgba(0,0,0,0.08)] yekanImp"
    >
      <div className="rounded-[8px] p-3 flex flex-col gap-[14px] w-full">
        <div className="flex justify-between items-center border-b border-[#E6E7EF] pb-3">
          <span className="text-[16px] font-[600] text-[#292A33]">سبد خرید</span>
          <span className="text-[12px] font-[400] text-[#6F7285] faNum">
            {totalItems} کالا
          </span>
        </div>

        {isLoading ? (
          <p className="text-[12px] text-[#6F7285] text-center py-4">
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
            <p className="text-[13px] font-[500] text-[#292A33]">سبد خریدت هنوز خالیه!</p>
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
            <div className="flex flex-col divide-y divide-[#F1F1FB] max-h-[270px] overflow-y-auto">
              {items.map((item) => (
                <div key={item.id} className="py-2.5 flex flex-col gap-2">
                  <div className="flex items-center gap-3">
                    <Link
                      href={`/store/${item.productId}`}
                      onClick={() => setCartHover(false)}
                      className="shrink-0"
                    >
                      <img
                        src={item.image || "/images/blog1.png"}
                        alt={item.title}
                        className="w-12 h-12 rounded-[8px] object-contain bg-[#F9F9FD] p-1 border border-[#E6E7EF]/60"
                      />
                    </Link>
                    <div className="min-w-0 flex-1 text-right">
                      <Link
                        href={`/store/${item.productId}`}
                        onClick={() => setCartHover(false)}
                        className="text-[12px] text-[#292A33] hover:text-[#F57313] font-[500] line-clamp-1"
                      >
                        {item.title}
                      </Link>
                      {item.variantLabel && (
                        <p className="text-[11px] text-[#6F7285]">{item.variantLabel}</p>
                      )}
                      <p className="text-[12px] text-[#F57313] font-[600] faNum mt-0.5">
                        {formatPrice(item.effectivePrice || 0)} تومان
                      </p>
                    </div>
                  </div>

                  <div className="flex justify-end items-center gap-1.5">
                    <button
                      type="button"
                      disabled={updateItem.isPending || removeItem.isPending}
                      onClick={() =>
                        item.quantity <= 1
                          ? removeItem.mutate(item.id)
                          : updateItem.mutate({ id: item.id, quantity: item.quantity - 1 })
                      }
                      className="border border-[#E6E7EF] hover:border-red-300 p-1.5 bg-[#F1F1FB] rounded-[8px] cursor-pointer"
                      title={item.quantity <= 1 ? "حذف" : "کاهش تعداد"}
                    >
                      {item.quantity <= 1 ? (
                        <Image src={Trash} alt="حذف" width={16} height={16} />
                      ) : (
                        <span className="w-4 h-4 flex items-center justify-center text-[#292A33] font-bold text-xs">
                          −
                        </span>
                      )}
                    </button>
                    <span className="border border-[#E6E7EF] px-3 py-1 rounded-[8px] text-[#292A33] text-[12px] font-[600] faNum">
                      {item.quantity}
                    </span>
                    <button
                      type="button"
                      disabled={updateItem.isPending}
                      onClick={() =>
                        updateItem.mutate({ id: item.id, quantity: item.quantity + 1 })
                      }
                      className="border border-[#E6E7EF] hover:border-[#F57313] p-1.5 bg-[#F1F1FB] rounded-[8px] cursor-pointer"
                      title="افزایش تعداد"
                    >
                      <Image src={Plus} alt="افزایش" width={16} height={16} />
                    </button>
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
              className="py-[10px] px-[14px] bg-[#F57313] hover:bg-[#e2650c] rounded-[10px] text-center text-[13px] font-[500] text-white transition-colors"
            >
              مشاهده سبد و تکمیل خرید
            </Link>
          </>
        )}
      </div>
    </div>
  );
};

export default CartMenu;
