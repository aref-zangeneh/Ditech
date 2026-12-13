"use client";

import React, { Suspense, useMemo } from "react";
import { useSearchParams } from "next/navigation";
import OrderResponseView from "../../../components/checkout/OrderResponseView";
import { useOrders } from "@/hooks/useCheckout";
import {
  DEMO_ORDER_SUCCESS,
  DEMO_ORDER_FAILED,
} from "../../../components/checkout/checkoutDemoData";

function OrderResponseContent() {
  const searchParams = useSearchParams();
  const statusParam = searchParams.get("status"); // "success" | "failed"
  const orderIdParam = searchParams.get("orderId");
  const orderNumberParam = searchParams.get("orderNumber");

  const status = statusParam === "failed" ? "failed" : "success";
  const { data: orders = [] } = useOrders();

  const resolvedOrder = useMemo(() => {
    if (orderIdParam && orders.length > 0) {
      const found = orders.find(
        (o) =>
          String(o.id) === String(orderIdParam) ||
          String(o.orderNumber) === String(orderIdParam)
      );
      if (found) {
        return {
          id: found.id,
          orderNumber: found.orderNumber || found.id,
          gatewayName: found.paymentMethod || "درگاه بانکی",
          paidAt: found.paidDate || found.createdAt || DEMO_ORDER_SUCCESS.paidAt,
          shippingCost: found.shippingCost ?? 0,
          total: found.total ?? found.orderTotal ?? 0,
          createdAt: found.createdAt || DEMO_ORDER_SUCCESS.createdAt,
          recipientName:
            found.shippingAddress?.receiver ||
            found.address?.receiver ||
            DEMO_ORDER_SUCCESS.recipientName,
          recipientPhone:
            found.shippingAddress?.phoneNumber ||
            found.address?.phoneNumber ||
            DEMO_ORDER_SUCCESS.recipientPhone,
          shippingMethod:
            found.shippingMethod || DEMO_ORDER_SUCCESS.shippingMethod,
        };
      }
    }

    const base = status === "failed" ? DEMO_ORDER_FAILED : DEMO_ORDER_SUCCESS;
    return orderNumberParam ? { ...base, orderNumber: orderNumberParam } : base;
  }, [orderIdParam, orderNumberParam, orders, status]);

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
