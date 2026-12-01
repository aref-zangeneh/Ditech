'use client'
import Image from "next/image";
import coin from "../../../public/images/icon/coin.svg";
import badge from "../../../public/images/icon/badges/badge-third.svg";

const CartRankingBox = () => {
    return (
        <div className="rounded-xl border border-gray-200 p-4 space-y-3 flex flex-col gap-2 text-sm">
            <div className="flex justify-between items-center">
                <span>سطح شما</span>
                <div className={'flex flex-row px-2 py-1 gap-1 items-center rounded-full bg-orange-100'}>
                    <Image src={badge} alt={'coin icon'}/>
                    <span className="text-orange-700 text-xs">
                      سطح برنزی
                    </span>
                </div>

            </div>
            <div className={'w-full bg-gray-100 h-1'}/>
            <div className="flex justify-between">
                <span>امتیاز شما</span>
                <div className={'flex flex-row justify-end items-center gap-1'}>
                    <span>۲۰۰ امتیاز</span>
                    <Image src={coin} alt={'coin icon'}/>
                </div>

            </div>
            <div className={'w-full bg-gray-100 h-1'}/>
            <div className="flex justify-between">
                <span>امتیاز شما از این خرید</span>
                <div className={'flex flex-row justify-end items-center gap-1'}>
                    <span>۶ امتیاز</span>

                    <Image src={coin} alt={'coin icon'}/>
                </div>
            </div>
            <div className={'w-full bg-gray-100 h-1'}/>
            <div className="flex justify-between font-medium">
                <span>تخفیف بر اساس رتبه</span>
                <div className={'flex flex-row justify-end items-center gap-1'}>
                    <span>۵۰,۰۰۰ تومان</span>

                    <Image src={coin} alt={'coin icon'}/>
                </div>
            </div>
        </div>
    )
        ;
};

export default CartRankingBox;
