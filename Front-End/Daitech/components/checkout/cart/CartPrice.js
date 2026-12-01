'use client'

const CartPrice = () => {
    return (
        <div className="flex gap-2 text-sm items-center mt-2">
            <span className="text-gray-400 line-through">۹۹۹,۸۰۰,۰۰۰</span>
            <div className={'h-[13px] w-[1px] bg-gray-300'}></div>
            <span className="text-orange-600 font-semibold">۹۹۹,۰۰۰,۰۰۰ تومان</span>
        </div>
    );
};

export default CartPrice;
