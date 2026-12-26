"use client";

import React, { Suspense, useMemo } from "react";
import Link from "next/link";
import { useSearchParams } from "next/navigation";
import OrderResponseView from "../../../components/checkout/OrderResponseView";
import { useOrders } from "@/hooks/useCheckout";

function OrderResponseContent() {
  const searchParams = useSearchParams();
  const statusParam = searchParams.get("status"); // "success" | "failed"
  const orderIdParam = searchParams.get("orderId");
  const orderNumberParam = searchParams.get("orderNumber");

  const status = statusParam === "failed" ? "failed" : "success";
  const { data: orders = [], isLoading, isError } = useOrders();

  const resolvedOrder = useMemo(() => {
    if (orders.length > 0 && (orderIdParam || orderNumberParam)) {
      const found = orders.find(
        (o) =>
          (orderIdParam &&
            (String(o.id) === String(orderIdParam) ||
              String(o.orderNumber) === String(orderIdParam))) ||
          (orderNumberParam &&
            String(o.orderNumber) === String(orderNumberParam))
      );
      if (found) {
        return {
          id: found.id,
          orderNumber: found.orderNumber || found.id,
          gatewayName: found.paymentMethod || "درگاه بانکی",
          paidAt: found.paidDate || found.createdAt || "—",
          shippingCost: found.shippingCost ?? 0,
          total: found.total ?? found.orderTotal ?? 0,
          createdAt: found.createdAt || "—",
          recipientName:
            found.shippingAddress?.receiver ||
            found.address?.receiver ||
            "—",
          recipientPhone:
            found.shippingAddress?.phoneNumber ||
            found.address?.phoneNumber ||
            "—",
          shippingMethod: found.shippingMethod || "ارسال استاندارد",
        };
      }
    }

    if (orderNumberParam || orderIdParam) {
      return {
        id: orderIdParam ? Number(orderIdParam) || undefined : undefined,
        orderNumber: orderNumberParam || orderIdParam,
        gatewayName: "درگاه بانکی",
        paidAt: "—",
        shippingCost: 0,
        total: 0,
        createdAt: "—",
        recipientName: "—",
        recipientPhone: "—",
        shippingMethod: "—",
      };
    }

    return null;
  }, [orderIdParam, orderNumberParam, orders]);

  if (isLoading) {
    return (
      <div className="max-w-[1340px] mx-auto px-4 py-12 yekanImp">
        <div className="bg-white border border-[#E6E7EF] rounded-[20px] py-20 text-center text-[#6F7285] text-[14px]">
          در حال دریافت اطلاعات سفارش از سرور...
        </div>
      </div>
    );
  }

  if (!resolvedOrder || (isError && !orderNumberParam && !orderIdParam)) {
    return (
      <div className="max-w-[1340px] mx-auto px-4 py-12 yekanImp" dir="rtl">
        <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-10 text-center flex flex-col items-center gap-4">
          <h1 className="text-[18px] font-[700] text-[#292A33]">
            اطلاعات سفارش یافت نشد
          </h1>
          <p className="text-[13px] text-[#6F7285] max-w-[460px]">
            شناسه سفارش معتبری برای نمایش وجود ندارد یا دسترسی به جزئیات این سفارش نیازمند ورود به حساب کاربری است.
          </p>
          <div className="flex flex-wrap items-center justify-center gap-3 mt-2">
            <Link
              href="/profile?tab=orders"
              className="px-6 py-2.5 rounded-[10px] bg-[#F57313] text-white text-[13px] font-[600]"
            >
              مشاهده سفارش‌های من
            </Link>
            <Link
              href="/store"
              className="px-6 py-2.5 rounded-[10px] border border-[#E6E7EF] text-[#292A33] text-[13px] font-[600]"
            >
              بازگشت به فروشگاه
            </Link>
          </div>
        </div>
      </div>
    );
  }

  return <OrderResponseView status={status} order={resolvedOrder} showStepper />;
}

export default function OrderResponsePage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-[1340px] mx-auto px-4 py-12 yekanImp">
          <div className="bg-white border border-[#E6E7EF] rounded-[20px] py-20 text-center text-[#6F7285] text-[14px]">
            در حال بارگذاری وضعیت سفارش...
          </div>
        </div>
      }
    >
      <OrderResponseContent />
    </Suspense>
  );
}
