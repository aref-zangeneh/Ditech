'use client';

import React, { useState, useEffect } from "react";
import Link from "next/link";
import Image from "next/image";
import { Card, CardContent, Button } from "@mui/material";
import starIcon from "../../public/images/icon/star.svg";

const FALLBACK_IMAGE = "/images/portable-projector.png";

const formatToman = (val) => {
    const num = Number(val);
    if (!Number.isFinite(num) || num <= 0) return "";
    return Math.round(num).toLocaleString("fa-IR");
};

const ProductCard = ({
    id,
    image,
    title,
    price,
    isOutOfStock,
    callForPrice,
    availableForPreOrder,
    off,
    offPercent,
    point,
}) => {
    const initialImg =
        typeof image === "string" && image.trim() ? image.trim() : FALLBACK_IMAGE;
    const [imgSrc, setImgSrc] = useState(initialImg);

    useEffect(() => {
        setImgSrc(initialImg);
    }, [initialImg]);

    const productHref = id ? `/store/${id}` : "/store";
    const rating = Number(point);
    const showRating = Number.isFinite(rating) && rating > 0;
    const hasDiscount =
        !isOutOfStock &&
        !callForPrice &&
        !availableForPreOrder &&
        Number(off) > 0 &&
        Number(price) > Number(off);

    return (
        <div className="relative h-[360px] w-full min-w-0 rounded-2xl shadow-none! overflow-visible group yekanImp">
            <Card className="w-full h-full rounded-2xl shadow-none! transition-all duration-300">
                <div className="absolute top-0 left-0 w-full h-[360px] border border-[#E6E7EF] group-hover:h-[418px] group-hover:border-[#D7D9E8] group-hover:shadow-[0_6px_0_#F1F1FB]! transition-all duration-300 z-10 group-hover:z-20 bg-white rounded-[18px] overflow-hidden">
                    <div className="h-full w-full flex flex-col">
                        <Link
                            href={productHref}
                            className="flex items-center justify-center h-[224px] shrink-0 border-b border-[#E6E7EF] relative p-4"
                        >
                            {/* Top-Right Discount Badge (Figma 457:1103) */}
                            {hasDiscount && Number(offPercent) > 0 && (
                                <div className="absolute bg-[#F57313] text-white right-[14px] top-[14px] rounded-[8px] flex flex-col justify-center items-center w-[46px] h-[46px] z-[12] leading-none">
                                    <span className="faNumImp text-[15px] font-[600]">
                                        {Math.round(Number(offPercent)).toLocaleString("fa-IR")}٪
                                    </span>
                                    <span className="text-[10px] font-[400] mt-[2px]">
                                        تخفیف
                                    </span>
                                </div>
                            )}

                            {/* Top-Left Rating Badge (Figma 457:1082) */}
                            {showRating && (
                                <div className="absolute left-[14px] top-[14px] z-[12] flex items-center gap-[3px] bg-[#F1F1FB] px-[7px] py-[4px] rounded-full opacity-0 group-hover:opacity-100 transition-opacity duration-200">
                                    <span className="faNumImp text-[#292A33] text-[12px] leading-none pt-[1px]">
                                        {rating.toLocaleString("fa-IR", {
                                            minimumFractionDigits: 1,
                                            maximumFractionDigits: 1,
                                        })}
                                    </span>
                                    <Image
                                        src={starIcon}
                                        alt="امتیاز"
                                        width={14}
                                        height={14}
                                        className="w-[14px] h-[14px]"
                                    />
                                </div>
                            )}

                            <img
                                src={imgSrc}
                                alt={title || "محصول دای‌تک"}
                                loading="lazy"
                                onError={() => {
                                    if (imgSrc !== FALLBACK_IMAGE) setImgSrc(FALLBACK_IMAGE);
                                }}
                                className="max-h-[185px] max-w-full w-auto h-auto object-contain transition-transform duration-300 group-hover:scale-105"
                            />
                        </Link>

                        <CardContent className="text-center !p-4 flex flex-col justify-between w-full flex-1 gap-2">
                            <Link
                                href={productHref}
                                className="w-full flex flex-col justify-between gap-3 flex-1"
                            >
                                <p className="line-clamp-2 text-[13px] font-[400] text-[#292A33] leading-[22px] yekanImp hover:text-[#F57313] transition-colors">
                                    {title}
                                </p>

                                <div className="flex items-center justify-center min-h-[26px]">
                                    {availableForPreOrder ? (
                                        <span className="text-[13px] font-[500] text-[#6F7285]">
                                            به‌زودی
                                        </span>
                                    ) : isOutOfStock ? (
                                        <span className="text-[13px] font-[500] text-[#6F7285]">
                                            ناموجود
                                        </span>
                                    ) : callForPrice ? (
                                        <span className="text-[13px] font-[500] text-[#F57313]">
                                            تماس بگیرید
                                        </span>
                                    ) : hasDiscount ? (
                                        <div className="flex flex-row gap-2 justify-center items-center flex-wrap">
                                            <span className="faNumImp text-[12px] line-through text-[#6F7285]">
                                                {formatToman(price)}
                                            </span>
                                            <div className="h-[13px] w-[1px] bg-[#E6E7EF]" />
                                            <div className="flex items-baseline gap-1 text-[#F57313]">
                                                <span className="faNumImp text-[15px] font-[600]">
                                                    {formatToman(off)}
                                                </span>
                                                <span className="text-[11px]">تومان</span>
                                            </div>
                                        </div>
                                    ) : (
                                        <div className="flex items-baseline gap-1 text-[#F57313]">
                                            <span className="faNumImp text-[16px] font-[600]">
                                                {formatToman(price)}
                                            </span>
                                            <span className="text-[11px]">تومان</span>
                                        </div>
                                    )}
                                </div>
                            </Link>

                            <div className="opacity-0 group-hover:opacity-100 transition-opacity duration-200 w-full pt-1">
                                <Link href={productHref} className="block w-full">
                                    <Button
                                        className="rounded-[10px]! shadow-none! w-full h-[44px] text-[13px]! yekanImp bg-[#F57313]!"
                                        variant="contained"
                                        color="warning"
                                    >
                                        {isOutOfStock ? "مشاهده محصول" : "مشاهده و خرید"}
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
