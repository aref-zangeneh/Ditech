'use client'

import guaranty from '../../../public/images/icon/guaranty-orange.svg';
import warhouse from '../../../public/images/icon/warehouse.svg';
import Image from "next/image";

const CartBadges = () => {
    return (
        <div className="flex flex-col gap-2 text-xs items-start text-gray-500">
            <div className={'flex flex-row items-center gap-1'}>
                <Image src={guaranty} alt={'guaranty icon'}/>
                <span>گارانتی ۲۴ ماهه دایتک</span>
            </div>
            <div className={'flex flex-row items-center gap-1'}>
                <Image src={warhouse} alt={'guaranty icon'}/>
                <span>موجود در انبار فروشگاه</span>
            </div>
        </div>
    );
};

export default CartBadges;
