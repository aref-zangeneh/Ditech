import React from "react";
import sharif from "../../public/images/sharif.png";
import irankhodro from "../../public/images/irankhodro.png";
import parvaresh from "../../public/images/parvaresh.png";
import melat from "../../public/images/melat.png";
import meli from "../../public/images/meli.png";
import shahid from "../../public/images/shahid.png";
import Image from "next/image";

const Collaboration = () => {
  return (
    <>
      <div className="hidden lg:flex flex-col gap-[10px] mx-[277px]">
        <div className="flex gap-2 justify-start items-center">
          <div className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]"></div>
          <span className="font-[600] text-[18px] text-[#292A33]">
            بهمون اعتماد کردن!
          </span>
        </div>

        <div className="flex justify-between items-center gap-4">
          <Image src={sharif} alt="sharif" width={210} height={153} />
          <Image src={irankhodro} alt="irankhodro" width={210} height={153} />
          <Image src={shahid} alt="shahid" width={210} height={153} />
          <Image src={parvaresh} alt="parvaresh" width={210} height={153} />
          <Image src={melat} alt="melat" width={210} height={153} />
          <Image src={meli} alt="meli" width={210} height={153} />
        </div>
      </div>
      <div className="flex lg:hidden flex-col gap-[10px] px-4 pt-[60px]">
        <div className="flex gap-2 justify-start items-center">
          <div className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]"></div>
          <span className="font-[600] text-[18px] text-[#292A33]">
            بهمون اعتماد کردن!
          </span>
        </div>
        <div className="flex flex-col gap-[14px] justify-center items-center">
          <div className="flex items-center gap-[11px]">
            <Image src={sharif} alt="sharif" width={160} height={106} />
            <Image src={irankhodro} alt="irankhodro" width={160} height={106} />
          </div>
          <div className="flex items-center gap-[11px]">
            <Image src={shahid} alt="shahid" width={160} height={106} />
            <Image src={parvaresh} alt="parvaresh" width={160} height={106} />
          </div>
          <div className="flex items-center gap-[11px]">
            <Image src={melat} alt="melat" width={160} height={106} />
            <Image src={meli} alt="meli" width={160} height={106} />
          </div>
        </div>
      </div>
    </>
  );
};

export default Collaboration;
