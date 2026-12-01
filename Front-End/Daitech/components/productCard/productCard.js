import Image from "next/image";
import React, { useState } from "react";
import productImage from "../../public/images/portable-projector.png";
import start from "../../public/images/icon/star.svg";

const ProductCard = ({ haveDiscount, image, price }) => {
  const [isHovered, setIsHovered] = useState(false);

  return (
    <>
      <div className="hidden lg:flex">
        <div
          className={` border border-[#E6E7EF] rounded-[18px] transition-all duration-300 relative w-full flex flex-col justify-between items-center ${
            isHovered ? "h-[360px]" : "h-[360px]"
          }`}
          onMouseEnter={() => setIsHovered(true)}
          onMouseLeave={() => setIsHovered(false)}
        >
          {isHovered && (
            <div className="absolute top-3 left-3 flex items-center gap-[2px] bg-[#F1F1FB] px-[6px] py-1 rounded-[130px] z-10">
              <span className="text-[#292A33] text-[13px] font-[400] text-center">
                ۴.۱
              </span>
              <Image src={start} alt="start" />
            </div>
          )}

          <div className="flex justify-center items-center py-[10px] px-5 h-[295px]">
            <Image
              src={productImage}
              alt="productImage"
              width={215}
              height={185}
            />
          </div>

          <div className="border-t border-[#E6E7EF] flex flex-col gap-[15px] justify-end  items-center w-full px-[20px] py-[20px] relative">
            <p className="text-[13px] font-[400] text-[#292A33] text-center">
              پروژکتور اوپتوما مدل Optoma HD28E
            </p>

            {haveDiscount ? (
              <div className="flex justify-center items-center">
                <span className="text-[13px] font-[400] text-[#6F7285] line-through px-2">
                  ۹۹۹,۸۰۰,۰۰۰
                </span>
                <div className="flex justify-center items-center gap-[3px] px-2 border-r h-[12px] border-[#E6E7EF]">
                  <span className="text-[16px] font-[600] text-[#F57313]">
                    ۹۹۹,۰۰۰,۰۰۰
                  </span>
                  <span className="text-[11px] font-[400] text-[#F57313]">
                    تومان
                  </span>
                </div>
              </div>
            ) : (
              <div className="flex justify-center items-center">
                <div className="flex justify-center items-center gap-[3px] px-2">
                  <span className="text-[16px] font-[600] text-[#F57313]">
                    ۹۹۹,۰۰۰,۰۰۰
                  </span>
                  <span className="text-[11px] font-[400] text-[#F57313]">
                    تومان
                  </span>
                </div>
              </div>
            )}

            <div
              className={`absolute bottom-[10px] left-0 w-full px-[20px] transition-all duration-300 ${
                isHovered
                  ? "opacity-100 translate-y-0"
                  : "opacity-0 translate-y-3"
              }`}
            >
              <div className="py-[10px] px-[14px] bg-[#F57313] rounded-[10px]">
                <span className="text-[13px] font-[400] text-white">
                  مشاهده و خرید
                </span>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div className="flex lg:hidden">
        <div
          className={` border border-[#E6E7EF] rounded-[18px] transition-all duration-300 relative w-full flex flex-col justify-between items-center`}
          onMouseEnter={() => setIsHovered(true)}
          onMouseLeave={() => setIsHovered(false)}
        >
          {isHovered && (
            <div className="absolute top-3 left-3 flex items-center gap-[2px] bg-[#F1F1FB] px-[6px] py-1 rounded-[130px] z-10">
              <span className="text-[#292A33] text-[13px] font-[400] text-center">
                ۴.۱
              </span>
              <Image src={start} alt="start" />
            </div>
          )}

          <div className="flex justify-center items-center  px-5 h-[154px]">
            <Image
              src={productImage}
              alt="productImage"
              width={154}
              height={154}
            />
          </div>

          <div className="border-t border-[#E6E7EF] flex flex-col gap-[15px] justify-end  items-center w-full px-[20px] py-[20px] relative">
            <p className="text-[11px] font-[400] text-[#292A33] text-center">
              پروژکتور اوپتوما مدل Optoma HD28E
            </p>

            {haveDiscount ? (
              <div className="flex flex-col justify-center items-center">
                <span className="text-[11px] font-[400] text-[#6F7285] line-through px-2">
                  ۹۹۹,۸۰۰,۰۰۰
                </span>
                <div className="flex justify-center items-center gap-[3px] px-2 ">
                  <span className="text-[13px] font-[600] text-[#F57313]">
                    ۹۹۹,۰۰۰,۰۰۰
                  </span>
                  <span className="text-[11px] font-[400] text-[#F57313]">
                    تومان
                  </span>
                </div>
              </div>
            ) : (
              <div className="flex justify-center items-center">
                <div className="flex justify-center items-center gap-[3px] px-2">
                  <span className="text-[13px] font-[600] text-[#F57313]">
                    ۹۹۹,۰۰۰,۰۰۰
                  </span>
                  <span className="text-[11px] font-[400] text-[#F57313]">
                    تومان
                  </span>
                </div>
              </div>
            )}

            <div
              className={`absolute bottom-[10px] left-0 w-full px-[20px] transition-all duration-300 ${
                isHovered
                  ? "opacity-100 translate-y-0"
                  : "opacity-0 translate-y-3"
              }`}
            >
              <div className="py-[10px] px-[14px] bg-[#F57313] rounded-[10px]">
                <span className="text-[13px] font-[400] text-white">
                  مشاهده و خرید
                </span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </>
  );
};

export default ProductCard;
