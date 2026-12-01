import Image from "next/image";
import React, { useState } from "react";
import speaker from "../../public/images/speker_product.png";
import arrowLeft from "../../public/images/icon/arrow-left-orange.svg";

const ProductCategory = ({ setIsHovered }) => {
  const [hoveredIndex, setHoveredIndex] = useState(null);

  const items = [
    "پروژکتور بر اساس قیمت",
    "پروژکتور بر اساس نوع",
    "پروژکتور بر اساس رزولوشن",
    "لوازم جانبی",
  ];

  return (
    <div
      onMouseLeave={() => {
        setIsHovered(false);
        setHoveredIndex(null);
      }}
      className="w-full max-w-[1340px] mx-[240px] z-10 bg-white p-5 rounded-br-[20px] rounded-bl-[20px] flex flex-col md:flex-row justify-start items-start gap-[25px] border border-[#E6E7EF] shadow-[0_1px_3px_rgba(0,0,0,0.08)]"
    >
      <div className="bg-[#F1F1FB] rounded-[8px] p-4 flex flex-col gap-[30px] w-full md:max-w-[244px]">
        {items.map((item, idx) => (
          <div
            key={idx}
            onMouseEnter={() => setHoveredIndex(idx)}
            onMouseLeave={() => setHoveredIndex(null)}
            className="cursor-pointer py-[16px] px-[8px] rounded-[7px] text-[13px] text-[#292A33] font-[400] hover:bg-[#FFFFFF] hover:text-[#F57313] w-full flex items-center justify-between"
          >
            <span className="w-full">{item}</span>
            {hoveredIndex === idx && (
              <Image
                src={arrowLeft}
                alt="arrow"
                width={7}
                height={3}
                className=""
              />
            )}
          </div>
        ))}
      </div>

      <div className="flex flex-wrap md:flex-nowrap justify-between items-start gap-[30px] flex-1">
        {[1, 2, 3].map((col) => (
          <div key={col} className="flex flex-col gap-5 w-full md:w-1/3">
            {[1, 2, 3, 4].map((item) => (
              <div
                key={item}
                className="py-[6px] px-[15px] flex gap-[15px] items-center rounded-[10px] hover:bg-[#FFF3EB] text-[#292A33] hover:text-[#F57313] cursor-pointer"
              >
                <Image src={speaker} width={45} height={46} alt="speaker" />
                <span className="text-[13px] font-[400]">
                  پروژکتور آموزشی
                </span>
              </div>
            ))}
          </div>
        ))}
      </div>
    </div>
  );
};

export default ProductCategory;
