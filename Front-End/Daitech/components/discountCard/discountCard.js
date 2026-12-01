import React from "react";
import speaker from "../../public/images/speker_product.png";
import clock from "../../public/images/icon/clock.svg";
import resize from "../../public/images/icon/resize.svg";
import maximize from "../../public/images/icon/maximize.svg";
import lamp from "../../public/images/icon/lamp.svg";
import colors from "../../public/images/icon/hugeicons_colors.svg";

import Image from "next/image";

const DiscountCard = () => {
  return (
    <>
      <div className="lg:flex hidden w-full">
        <div className="border-solid border-[1px] border-[#E6E7EF] py-[30px] px-[24px] rounded-[18px] h-[366px] shadow-[0_4px_10px_rgba(241,241,251,1)]">
          <div className="flex flex-col gap-[20px] justify-center w-full">
            <div className="flex gap-[10px] justify-center">
              <div className="w-[200px] h-[200px]">
                <Image src={speaker} alt="speaker" />
              </div>
              <div className="flex flex-col gap-[12px] w-full">
                <div className="w-full h-[29px] bg-[#FFF3EB] rounded-[8px] py-[4px] px-[80px] flex justify-center items-center gap-[2px]">
                  <div>
                    <Image src={clock} alt="clock" />
                  </div>

                  <span className="text-[18px] font-[600] text-[#F57313]">
                    ۰۱:۲۳:۳۴:۰۱
                  </span>
                </div>
                <div className="flex gap-[10px]">
                  <div className="bg-[#F1F1FB] rounded-[130px] py-[6px] px-[7px]">
                    <span className="font-[400] text-[11px] text-[#6F7285]">
                      پروژکتور سالنی
                    </span>
                  </div>
                  <div className="bg-[#F1F1FB] rounded-[130px] py-[6px] px-[7px]">
                    <span className="font-[400] text-[11px] text-[#6F7285]">
                      پروژکتور اداری
                    </span>
                  </div>
                </div>
                <div className="h-[71px] flex justify-start items-start">
                  <span className="text-[13px] font-[400] text-[#292A33]">
                    پروژکتور اوپتوما مدل Optoma HD28E
                  </span>
                </div>
                <div className="flex justify-end items-center ">
                  <span className="text-base font-[400] text-[#6F7285] px-2">
                    ۹۹۹,۸۰۰,۰۰۰
                  </span>
                  <div className="flex justify-center items-center gap-[3px] px-2 border-r-[1px] h-[12px] border-solid border-[#E6E7EF] ">
                    <span className="text-[24px] font-[600] text-[#F57313]">
                      ۹۹۹,۰۰۰,۰۰۰
                    </span>
                    <span className="text-[11px] font-[400] text-[#F57313]">
                      تومان
                    </span>
                  </div>
                </div>
              </div>
            </div>
            <div className="border-[1px] border-solid border-[#E6E7EF] p-0"></div>
            <div className="flex justify-around items-center gap-[10px]">
              <div className="flex flex-col justify-center items-center gap-[3px]">
                <div>
                  <Image src={resize} alt="resize" width={20} height={20} />
                </div>
                <span className="font-[400] text-[11px] text-[#6F7285]">
                  تکنولوژی نمایش
                </span>
                <span className="font-[400] text-[13px] text-[#292A33]">
                  3LCD با منبع نور لیزری
                </span>
              </div>
              <div className="flex justify-center items-center gap-[3px] px-2 border-r-[1px] h-[22px] border-solid border-[#E6E7EF] "></div>
              <div className="flex flex-col justify-center items-center gap-[3px]">
                <div>
                  <Image src={maximize} alt="maximize" width={20} height={20} />
                </div>
                <span className="font-[400] text-[11px] text-[#6F7285]">
                  رزولوشن
                </span>
                <span className="font-[400] text-[13px] text-[#292A33]">
                  3840 × 2160
                </span>
              </div>
              <div className="flex justify-center items-center gap-[3px] px-2 border-r-[1px] h-[22px] border-solid border-[#E6E7EF] "></div>

              <div className="flex flex-col justify-center items-center gap-[3px]">
                <div>
                  <Image src={lamp} alt="lamp" width={20} height={20} />
                </div>
                <span className="font-[400] text-[11px] text-[#6F7285]">
                  شدت روشنایی
                </span>
                <span className="font-[400] text-[13px] text-[#292A33]">
                  ۲۵۰۰ لومن
                </span>
              </div>
              <div className="flex justify-center items-center gap-[3px] px-2 border-r-[1px] h-[22px] border-solid border-[#E6E7EF] "></div>

              <div className="flex flex-col justify-center items-center gap-[3px]">
                <div>
                  <Image src={colors} alt="colors" width={20} height={20} />
                </div>
                <span className="font-[400] text-[11px] text-[#6F7285]">
                  کنتراست دینامیک
                </span>
                <span className="font-[400] text-[13px] text-[#292A33]">
                  یش از 1,200,000:1
                </span>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div className="flex lg:hidden">
        <div className="border-solid border-[1px] border-[#E6E7EF] py-[17px] px-[14px] rounded-[18px] h-full shadow-[0_4px_10px_rgba(241,241,251,1)]">
          <div className="flex flex-col gap-[11px] justify-center w-full">
            <div className=" flex justify-start items-start">
              <span className="text-[13px] font-[400] text-[#292A33]">
                پروژکتور اوپتوما مدل Optoma HD28E
              </span>
            </div>
            <div className="flex gap-[10px] justify-between items-end">
              <div className="w-[110px] h-[110px] flex justify-start items-start">
                <Image src={speaker} alt="speaker" />
              </div>
              <div className="flex flex-col gap justify-end items-end ">
                <div className="flex justify-center items-center gap-[3px] px-2">
                  <span className="text-[24px] font-[600] text-[#F57313]">
                    ۹۹۹,۰۰۰,۰۰۰
                  </span>
                  <span className="text-[11px] font-[400] text-[#F57313]">
                    تومان
                  </span>
                </div>
                <span className="text-base font-[400] text-[#6F7285] px-2">
                  ۹۹۹,۸۰۰,۰۰۰
                </span>
              </div>
            </div>
            <div className="flex flex-col gap-[12px] w-full">
              <div className="w-full h-[29px] bg-[#FFF3EB] rounded-[8px] py-[4px] px-[80px] flex justify-center items-center gap-[2px]">
                <div>
                  <Image src={clock} alt="clock" />
                </div>
                <span className="text-[18px] font-[600] text-[#F57313]">
                  ۰۱:۲۳:۳۴:۰۱
                </span>
              </div>
            </div>

            <div className="border-[1px] border-solid border-[#E6E7EF] p-0"></div>

            <div className="flex flex-col justify-between gap-4">
              <div className="flex justify-between items-center gap-[10px]">
                <div className="flex flex-col justify-center items-center gap-[3px] px-2 text-nowrap">
                  <div>
                    <Image src={resize} alt="resize" width={20} height={20} />
                  </div>
                  <span className="font-[400] text-[11px] text-[#6F7285]">
                    تکنولوژی نمایش
                  </span>
                  <span className="font-[400] text-[13px] text-[#292A33]">
                    3LCD با منبع نور لیزری
                  </span>
                </div>
                <div className="flex justify-center items-center gap-[3px] px-2 border-r-[1px] h-[22px] border-solid border-[#E6E7EF] "></div>
                <div className="flex flex-col justify-center items-center gap-[3px] px-7 text-nowrap">
                  <div>
                    <Image
                      src={maximize}
                      alt="maximize"
                      width={20}
                      height={20}
                    />
                  </div>
                  <span className="font-[400] text-[11px] text-[#6F7285]">
                    رزولوشن
                  </span>
                  <span className="font-[400] text-[13px] text-[#292A33]">
                    3840 × 2160
                  </span>
                </div>
              </div>

              <div className="flex justify-between items-center  gap-[10px]">
                <div className="flex flex-col justify-center items-center gap-[3px] px-7 text-nowrap">
                  <div>
                    <Image src={lamp} alt="lamp" width={20} height={20} />
                  </div>
                  <span className="font-[400] text-[11px] text-[#6F7285]">
                    شدت روشنایی
                  </span>
                  <span className="font-[400] text-[13px] text-[#292A33]">
                    ۲۵۰۰ لومن
                  </span>
                </div>

                <div className="flex justify-center items-center  gap-[3px] px-2 border-r-[1px] h-[22px] border-solid border-[#E6E7EF] "></div>

                <div className="flex flex-col justify-center items-center gap-[3px] px-3 text-nowrap">
                  <div>
                    <Image src={colors} alt="colors" width={20} height={20} />
                  </div>
                  <span className="font-[400] text-[11px] text-[#6F7285]">
                    کنتراست دینامیک
                  </span>
                  <span className="font-[400] text-[13px] text-[#292A33]">
                    یش از 1,200,000:1
                  </span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </>
  );
};

export default DiscountCard;
