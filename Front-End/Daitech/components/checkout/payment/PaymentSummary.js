'use client';
import Image from "next/image";
import category1 from "../../../public/images/blog2.png";
import clsx from "clsx";
import {useState} from "react";

const PaymentSummary = () => {
    const [list, setList] = useState([1, 2, 3]);
    return (
        <section className="bg-white p-4 rounded-xl shadow border border-gray-200 space-y-4">
            <h3 className="text-gray-700 font-medium">خلاصه سفارش</h3>
            <div className="space-y-3 text-sm gap-0">
                {list.map((i, idx) =>
                    (<div
                        className={clsx("flex justify-between items-center py-3", idx !== list?.length - 1 ? 'border-b border-gray-200' : '')}>
                        <div className={'flex-1 flex flex-row items-center gap-2'}>
                            <Image src={category1} alt={'product image'}
                                   className={'w-[40px] h-[40px] rounded object-cover'}/>
                            <span className={'text-nowrap'}>پروژکتور اپتوما مدل HD29</span>
                        </div>
                        <div className={'flex flex-row items-center justify-end w-full gap-3'}>
                            <div
                                className={'rounded-full bg-orange-100 px-2 py-1 text-orange-500 text-sm yekanImp'}>
                                    <span className={'faNumImp'}>
                                        {i}
                                    </span>
                                عدد
                            </div>
                            <span className="text-gray-400 faNumImp">۹۹۹,۰۰۰,۰۰۰ تومان</span>
                        </div>
                    </div>))}
            </div>
        </section>
    );
};

export default PaymentSummary;
