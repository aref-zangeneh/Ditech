import React, { useState } from "react";
import Image from "next/image";
import arrowLeft from "../../public/images/icon/arrow-left-orange.svg";

const MoreMenu = ({ setMoreHover }) => {
  const [hoveredIndex, setHoveredIndex] = useState(null);

  const items = [
    "پروژکتور آموزشی ",
    "پروژکتور آموزشی ",
    "پروژکتور آموزشی ",
    "پروژکتور آموزشی ",
    "پروژکتور آموزشی "
  ];

  return (
    <div
      onMouseLeave={() => {
        setMoreHover(false);
        setHoveredIndex(null);
      }}
      className="w-[303px] z-10 bg-white p-2 rounded-br-[20px] rounded-bl-[20px] flex flex-col justify-start items-start gap-[10px] border border-[#E6E7EF] shadow-[0_1px_3px_rgba(0,0,0,0.08)]"
    >
      <div className="rounded-[8px] p-4 flex flex-col gap-[30px] w-full">
        {items.map((item, idx) => (
          <div
            key={idx}
            onMouseEnter={() => setHoveredIndex(idx)}
            onMouseLeave={() => setHoveredIndex(null)}
            className="w-full flex items-center justify-between cursor-pointer py-[13px] px-[16px] rounded-[7px] text-[13px] text-[#292A33] font-[400] hover:text-[#F57313] hover:bg-[#FFF3EB]"
          >
            <span className="w-full">{item}</span>
            {hoveredIndex === idx && (
              <Image src={arrowLeft} alt="arrow" width={7} height={3} />
            )}
          </div>
        ))}
      </div>
    </div>
  );
};

export default MoreMenu;
