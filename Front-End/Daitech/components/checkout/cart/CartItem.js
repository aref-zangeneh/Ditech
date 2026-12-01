'use client'
import Image from "next/image";
import CartItemQuantity from "./CartItemQuantity";
import CartBadges from "./CartBadges";
import CartPrice from "./CartPrice";
import CartLike from "./CartLike";

const CartItem = ({
                      id,
                      title,
                      image,
                      price,
                      oldPrice,
                      quantity,
                      warranty,
                      inStock,
                      onUpdateQuantity,
                      onRemove
                  }) => {
    return (
        <div className="rounded-xl border border-gray-200 p-[30px] gap-4 flex items-stretch h-[275px] justify-between">
            <div className={'flex flex-col justify-center '}>
                <Image src={image}
                       className="object-cover w-[215px] h-[215px] min-w-[215px] rounded-2xl min-h-[215px] object-contain"
                       alt={title}/>
            </div>
            <div className={'flex-1 flex flex-row justify-between h-full'}>
                <div className="flex-1 flex flex-col it justify-between h-full">
                    <div className={'flex flex-col justify-between gap-4'}>
                        <div className="text-sm text-gray-800 font-medium">{title}</div>
                        <CartBadges warranty={warranty} inStock={inStock}/>
                    </div>
                    <CartItemQuantity
                        quantity={quantity}
                        onChange={onUpdateQuantity}
                        onRemove={onRemove}
                    />
                </div>
                <div className="flex flex-col h-full items-end justify-between gap-4">
                    <CartLike/>
                    <CartPrice price={price} oldPrice={oldPrice}/>
                </div>
            </div>
        </div>
    );
};

export default CartItem;
