"use client";

import React, { useState } from "react";
import Link from "next/link";
import Image from "next/image";
import arrowLeft from "../../public/images/icon/arrow-left-orange.svg";

const MORE_ITEMS = [
  { title: "مقایسه محصولات", href: "/compare" },
  { title: "درخواست محصول", href: "/product-request" },
  { title: "بلاگ دای‌تک", href: "/blog" },
  { title: "درباره ما", href: "/aboutUs" },
  { title: "تماس با ما", href: "/contact" },
  { title: "سوالات متداول", href: "/page/Faq" },
  { title: "قوانین و مقررات", href: "/rules" },
];

const MoreMenu = ({ setMoreHover }) => {
  const [hoveredIndex, setHoveredIndex] = useState(null);

  return (
    <div
      onMouseLeave={() => {
        setMoreHover(false);
        setHoveredIndex(null);
      }}
      className="w-[240px] z-50 bg-white p-2.5 rounded-br-[20px] rounded-bl-[20px] flex flex-col border border-[#E6E7EF] shadow-[0_6px_18px_rgba(0,0,0,0.08)] yekanImp"
    >
      <div className="flex flex-col gap-1 w-full">
        {MORE_ITEMS.map((item, idx) => (
          <Link
            key={item.href}
            href={item.href}
            onClick={() => setMoreHover(false)}
            onMouseEnter={() => setHoveredIndex(idx)}
            onMouseLeave={() => setHoveredIndex(null)}
            className="w-full flex items-center justify-between cursor-pointer py-2.5 px-3.5 rounded-[10px] text-[13px] text-[#292A33] font-[400] hover:text-[#F57313] hover:bg-[#FFF3EB] transition-colors"
          >
            <span>{item.title}</span>
            {hoveredIndex === idx && (
              <Image src={arrowLeft} alt="arrow" width={6} height={10} />
            )}
          </Link>
        ))}
      </div>
    </div>
  );
};

export default MoreMenu;
