import React from "react";
import speaker from "../../public/images/speker_product.png";
import Trash from "../../public/images/icon/trash.svg";
import Plus from "../../public/images/icon/plus-counter.svg";

import Image from "next/image";

const CartMenu = ({ setCartHover }) => {
  return (
    <div
      onMouseLeave={() => {
        setCartHover(false);
      }}
      className="w-[395px] z-10 bg-white p-2 rounded-br-[20px] rounded-bl-[20px] flex flex-col justify-start items-start gap-[20px] border border-[#E6E7EF] shadow-[0_1px_3px_rgba(0,0,0,0.08)]"
    >
      <div className="rounded-[8px] p-4 flex flex-col gap-[15px] w-full">
        <div className="flex justify-between items-start">
          <span className="text-[18px] font-[600] text-[#292A33]">
            سبد خرید
          </span>
          <span className="text-[13px] font-[400] text-[#6F7285]"> ۲ کالا</span>
        </div>
        <div className="flex flex-col gap-2 cursor-pointer">
          <div className="flex justify-start items-center gap-2">
            <div className="flex justify-start items-center gap-[11px]">
              <Image src={speaker} alt="speaker" width={45} height={45} />
              <span className="text-[13px] font-[400] text-[#292A33]">
                لورم ایپسوم متن ساخت...
              </span>
            </div>
          </div>
          <div className="flex justify-end items-center gap-2">
            <div className="border-[1px] border-solid border-[#E6E7EF] p-[10px] bg-[#F1F1FB] rounded-[10px]">
              <Image src={Trash} alt="Trash" width={24} height={24} />
            </div>
            <div className="border-[1px] border-solid border-[#E6E7EF] px-[20px] py-[12px]  rounded-[10px]">
              <span className="text-[#6F7285] text-[13px] font-[600]">۱</span>
            </div>
            <div className="border-[1px] border-solid border-[#E6E7EF] p-[10px] bg-[#F1F1FB] rounded-[10px]">
              <Image src={Plus} alt="Plus" width={24} height={24} />
            </div>
          </div>
        </div>
        <div className="border-t border-[#E6E7EF] flex flex-col justify-end items-center w-full px-[10px] relative"></div>
        <div className="flex flex-col gap-2 cursor-pointer">
          <div className="flex justify-start items-center gap-2">
            <div className="flex justify-start items-center gap-[11px]">
              <Image src={speaker} alt="speaker" width={45} height={45} />
              <span className="text-[13px] font-[400] text-[#292A33]">
                لورم ایپسوم متن ساخت...
              </span>
            </div>
          </div>
          <div className="flex justify-end items-center gap-2">
            <div className="border-[1px] border-solid border-[#E6E7EF] p-[10px] bg-[#F1F1FB] rounded-[10px]">
              <Image src={Trash} alt="Trash" width={24} height={24} />
            </div>
            <div className="border-[1px] border-solid border-[#E6E7EF] px-[20px] py-[12px]  rounded-[10px]">
              <span className="text-[#6F7285] text-[13px] font-[600]">۱</span>
            </div>
            <div className="border-[1px] border-solid border-[#E6E7EF] p-[10px] bg-[#F1F1FB] rounded-[10px]">
              <Image src={Plus} alt="Plus" width={24} height={24} />
            </div>
          </div>
        </div>
        <div className="py-[10px] px-[14px] bg-[#F57313] rounded-[10px] text-center">
          <span className="text-[13px] font-[400] text-white">مشاهده سبد </span>
        </div>
      </div>
    </div>
  );
};

export default CartMenu;
