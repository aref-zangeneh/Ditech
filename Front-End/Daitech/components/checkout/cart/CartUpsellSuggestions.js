'use client'
import Image from "next/image";
import category1 from "../../../public/images/blog2.png";

const CartUpsellSuggestions = () => {
    return (
        <div className="space-y-2">
            <p className="text-sm text-gray-700 font-medium">
                با افزودن یکی از این کالاها،
                <span className={'font-bold'}>
                {' ۵٪ تخفیف بیشتر '}
                </span>
                بگیرید!
            </p>
            {[1, 2, 3].map((item) => (
                <div key={item} className="rounded-xl border border-gray-200 p-2 flex items-center justify-between gap-2">
                    <div className={'flex flex-row justify-start items-center gap-3'}>
                    <Image src={category1} alt={'product image'} className={'w-[40px] h-[40px] rounded object-cover'}/>
                    <div className={'flex flex-col items-start gap-1'}>
                        <div className="flex-1 text-sm text-gray-600">پروژکتور Optoma مدل ...</div>
                        <div className="text-gray-400 text-sm font-medium">۹۹۹,۰۰۰,۰۰۰ تومان</div>
                    </div>
                    </div>
                    <button className="text-orange-500 text-xl px-3 cursor-pointer bg-orange-100 w-[36] h-[36] rounded">+</button>

                </div>
            ))}
        </div>
    );
};

export default CartUpsellSuggestions;
