'use client';

import Link from "next/link";
import {Card, CardMedia, CardContent, Button} from "@mui/material";
("./global.css");

const ProductCard = ({id, image, title, price, badge, isOutOfStock, off, offPercent, point}) => {
    const productHref = id ? `/store/${id}` : "/store";
    return (
        // Wrapper must allow overflow
        <div className="relative h-[360px] w-full min-w-0 rounded-2xl shadow-none! overflow-visible group yekanImp">
            {/* Fixed card that does NOT grow */}
            <Card className="w-full h-full rounded-2xl shadow-none! transition-all duration-300">
                {/* Absolute expanding container (floats on top) */}
                <div
                    className="absolute top-0 left-0 w-full h-[360px] border border-gray-200 group-hover:h-[420px] shadow-none! group-hover:shadow-[0_10px_0_#F1F1FB90]! transition-all duration-300 z-10 hover:z-11 bg-white rounded-2xl overflow-hidden shadow-lg">
                    <div className={'h-full w-full'}>
                        <Link href={productHref} className="block h-[224px] border-b-1 border-gray-200 relative">
                            { offPercent &&
                                <div className={'absolute bg-orange-500 text-white right-[20px] top-[20px] rounded-lg yekanImp flex flex-col justify-center items-center w-[48px] h-[48px] z-[12]'}>
                                    <div className={'faNumImp h-[20px] '}>
                                       {offPercent}%
                                    </div>
                                    <div className={'faNumImp text-[12px] h-[16px] font-thin'}>
                                        تخفیف
                                    </div>
                                </div>
                            }
                            <CardMedia
                                component="img"
                                image={image}
                                alt={title}
                                className="h-full object-contain mx-auto relative"
                            />
                        </Link>
                        <CardContent
                            className="text-center pt-0 space-y-2 flex flex-1-1 flex-col justify-between w-full h-[196px]">
                            <Link href={productHref} className={'w-full h-fit flex-1 flex flex-col justify-between'}>
                                <div className={'flex flex-col w-full justify-between h-auto flex-1'}>
                                    <p  className="line-clamp-2 text-sm text-gray-800 text-[16px]  yekanImp hover:text-orange-600 transition-colors ">
                                        {title}
                                    </p>
                                </div>

                                <div  className="text-orange-600 line-clamp-2 text-[16px] yekanImp ">
                                    {!off ?
                                        `${Number(price).toLocaleString()} تومان` :
                                        <div className={'flex flex-row gap-1 justify-center items-center'}>
                                            <span className={'text-[12px] line-through text-gray-500'}>{`${Number(price).toLocaleString()}`}</span>
                                            <div className={'h-[13px] w-[1px] bg-gray-300'}></div>
                                            <span className={'faNum'}>{`${Number(off).toLocaleString()} تومان`}</span>
                                        </div>
                                    }
                                </div>
                            </Link>
                            <div className={'opacity-[0] group-hover:opacity-[100%] transition-opacity w-full h-fit'}>
                                <Link href={productHref} className="block w-full">
                                    <Button
                                        className={'rounded-2xl! shadow-none! w-full h-[46px] text-[13px]! yekanImp'}
                                        variant="contained"
                                        color="warning"
                                    >
                                        {isOutOfStock ? "ناموجود (مشاهده)" : "مشاهده محصول"}
                                    </Button>
                                </Link>
                            </div>
                        </CardContent>
                    </div>
                </div>
            </Card>
        </div>
    );
};

export default ProductCard;
