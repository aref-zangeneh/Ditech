
import solarDelivery from "../../../public/images/icon/solar-delivery.svg";
import Image from "next/image";

const CartSummary = () => {
    return (
        <div className="rounded-xl border border-gray-200 p-4 space-y-3 text-sm">
            <div className="flex justify-between">
                <span>سبد خرید ۲ محصول</span>
            </div>
            <div className="flex justify-between text-gray-500">
                <span>جمع تخفیف‌ها</span>
                <span>۹۹۹,۰۰۰,۰۰۰ تومان</span>
            </div>
            <hr />
            <div className="flex justify-between text-orange-600 font-bold">
                <span>جمع سبد خرید</span>
                <span>۹۹۹,۰۰۰,۰۰۰ تومان</span>
            </div>
            <button className="bg-orange-500 hover:bg-orange-600 transition text-white rounded-lg w-full py-2 font-semibold">
                مرحله بعدی سفارش
            </button>
            <div className={"flex flex-row justify-start items-center px-8 gap-2"}>
                <Image src={solarDelivery} alt={'solar-delivery'}/>
            <p className="text-xs text-gray-500 text-start">
                هزینه‌ی ارسال پس از انتخاب نحوه‌ی ارسال، به مبلغ کل اضافه می‌شود.
            </p>
            </div>
        </div>
    );
};

export default CartSummary;
