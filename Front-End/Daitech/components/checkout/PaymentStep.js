'use client';

import PaymentMethod from "./payment/PaymentMethod";
import DiscountGiftCardBox from "./payment/DiscountGiftCardBox";
import Image from "next/image";
import category1 from "../../public/images/blog2.png";
import clsx from "clsx";
import {useState} from "react";
import PaymentSummary from "./payment/PaymentSummary";

const CartPaymentStep = () => {
    return (
        <div>
            <div className="space-y-6 gap-4">
                <PaymentMethod/>
                <DiscountGiftCardBox/>
                <PaymentSummary/>
            </div>
        </div>
    );
};

export default CartPaymentStep;
