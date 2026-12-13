"use client";

import React from "react";
import Link from "next/link";
import { useOrders } from "@/hooks/useCheckout";
import { formatPrice } from "@/lib/formatPrice";

function formatPersianDate(iso) {
  if (!iso) return "";
  try {
    return new Intl.DateTimeFormat("fa-IR", {
      year: "numeric",
      month: "long",
      day: "numeric",
    }).format(new Date(iso));
  } catch {
    return "";
  }
}

export default function ProfileOrders() {
  const { data: orders = [], isLoading, isError } = useOrders();

  return (
    <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 sm:p-[30px] space-y-5 yekanImp">
      <div className="flex items-center justify-between border-b border-[#E6E7EF] pb-4">
        <h1 className="text-[18px] font-[600] text-[#292A33]">تاریخچه سفارشات</h1>
        <span className="text-[12px] text-[#6F7285] faNum">{orders.length} سفارش</span>
      </div>

      {isLoading ? (
        <div className="py-12 text-center text-[#6F7285] text-[13px]">
          در حال بارگذاری سفارش‌ها...
        </div>
      ) : isError ? (
        <div className="py-12 text-center text-red-500 text-[13px]">
          خطا در دریافت لیست سفارش‌ها
        </div>
      ) : orders.length === 0 ? (
        <div className="py-14 text-center space-y-3">
          <p className="text-[14px] text-[#6F7285]">
            هنوز سفارشی در حساب کاربری شما ثبت نشده است.
          </p>
          <Link
            href="/store"
            className="inline-block px-5 py-2.5 rounded-[10px] bg-[#F57313] text-white text-[13px] font-[500]"
          >
            مشاهده محصولات فروشگاه
          </Link>
        </div>
      ) : (
        <div className="space-y-4">
          {orders.map((order) => (
            <div
              key={order.id}
              className="border border-[#E6E7EF] rounded-[16px] p-5 bg-[#F9F9FD] space-y-4"
            >
              <div className="flex flex-wrap items-center justify-between gap-3 border-b border-[#E6E7EF] pb-3 text-[13px] faNum">
                <div className="flex flex-wrap items-center gap-3">
                  <span className="font-[700] text-[#F57313]">{order.orderNumber}</span>
                  <span className="text-[#6F7285] text-[12px]">
                    {formatPersianDate(order.createdOnUtc)}
                  </span>
                </div>
                <div className="flex flex-wrap items-center gap-2 text-[11px]">
                  <span className="px-2.5 py-1 rounded-full bg-white border border-[#E6E7EF] text-[#292A33] font-[500]">
                    {order.orderStatus}
                  </span>
                  <span
                    className={`px-2.5 py-1 rounded-full font-[500] ${
                      order.paymentStatusId === 30
                        ? "bg-green-100 text-green-700"
                        : "bg-amber-100 text-amber-700"
                    }`}
                  >
                    {order.paymentStatus}
                  </span>
                </div>
              </div>

              <div className="divide-y divide-[#E6E7EF]/60">
                {(order.items || []).map((item) => (
                  <div
                    key={item.id}
                    className="py-2.5 flex items-center justify-between gap-3"
                  >
                    <div className="flex items-center gap-3 min-w-0">
                      <Link href={`/store/${item.productId}`} className="shrink-0">
                        <img
                          src={item.image || "/images/blog1.png"}
                          alt={item.title}
                          className="w-12 h-12 rounded-[8px] object-contain bg-white p-1 border border-[#E6E7EF]/60"
                        />
                      </Link>
                      <div className="min-w-0">
                        <Link
                          href={`/store/${item.productId}`}
                          className="text-[13px] font-[500] text-[#292A33] hover:text-[#F57313] truncate block"
                        >
                          {item.title}
                        </Link>
                        <p className="text-[11px] text-[#6F7285] faNum">
                          تعداد: {item.quantity}
                          {item.variantLabel ? ` • ${item.variantLabel}` : ""}
                        </p>
                      </div>
                    </div>
                    <span className="text-[13px] font-[600] text-[#292A33] faNum shrink-0">
                      {formatPrice(item.lineTotal || 0)} تومان
                    </span>
                  </div>
                ))}
              </div>

              {(order.shippingAddress || order.billingAddress) && (
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-[11px] pt-1">
                  {order.shippingAddress && (
                    <div className="bg-white border border-[#E6E7EF]/70 rounded-[10px] p-3 space-y-0.5">
                      <span className="text-[#F57313] font-[600] block">
                        تحویل‌گیرنده (Ship To)
                      </span>
                      <p className="text-[#292A33] font-[500]">
                        {order.shippingAddress.receiver} —{" "}
                        <span className="faNum">{order.shippingAddress.phoneNumber}</span>
                      </p>
                      <p className="text-[#6F7285]">
                        {order.shippingAddress.city}، {order.shippingAddress.address1}
                      </p>
                    </div>
                  )}
                  {order.billingAddress && (
                    <div className="bg-white border border-[#E6E7EF]/70 rounded-[10px] p-3 space-y-0.5">
                      <span className="text-[#292A33] font-[600] block">
                        صورت‌حساب (Bill To)
                      </span>
                      <p className="text-[#292A33] font-[500]">
                        {order.billingAddress.receiver} —{" "}
                        <span className="faNum">{order.billingAddress.phoneNumber}</span>
                      </p>
                      <p className="text-[#6F7285]">
                        {order.billingAddress.city}، {order.billingAddress.address1}
                      </p>
                    </div>
                  )}
                </div>
              )}

              <div className="flex flex-wrap items-center justify-between gap-2 pt-2 border-t border-[#E6E7EF] text-[12px] text-[#6F7285] faNum">
                <span>
                  {order.shippingMethod} • {order.paymentMethod}
                </span>
                <span className="text-[14px] font-[700] text-[#F57313]">
                  جمع کل: {formatPrice(order.total || 0)} تومان
                </span>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
