"use client";
import React, { useState } from "react";
import productImage from "../../../public/images/portable-projector.png";
import favImage from "../../../public/images/no-favorite.png";
import trash from "../../../public/images/icon/trashcan.svg";
import arrow from "../../../public/images/icon/arrow-right-orange.svg";
import Image from "next/image";
import PaginationPills from "../../../components/store/PaginationPills";
import { useProducts } from "@/hooks/useProducts";

const page = () => {
  const [page, setPage] = useState(1);
  const [havFav, setHaveFav] = useState(true);
  const { data } = useProducts({ page });
  const pagination = data?.pagination || { totalItems: 0, totalPages: 1 };

  return (
    <>
      <div className="lg:block hidden">
        {havFav ? (
          <div className="py-10">
            <div className="flex flex-col justify-center items-start gap-6 rounded-[20px] p-[30px] border-[1px] border-solid border-[#E6E7EF]">
              <span className="text-[18px] font-[600] text-[#292A33] text-right">
                علاقه‌مندی‌ها
              </span>
              <div className="flex justify-between items-center w-full">
                <div className="flex gap-5 justify-center items-center">
                  <Image
                    src={productImage}
                    alt="productImage"
                    width={93}
                    height={93}
                  />
                  <div className="flex flex-col gap-[18px]">
                    <span className="text-[14px] font-[600] text-[#292A33]">
                      پروژکتور اوپتوما مدل Optoma...
                    </span>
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
                  </div>
                </div>
                <Image src={trash} alt="trash" />
              </div>
              <div className="border-b-[1px] border-solid border-[#E6E7EF] w-[98%]"></div>
              <div className="flex justify-between items-center w-full">
                <div className="flex gap-5 justify-center items-center">
                  <Image
                    src={productImage}
                    alt="productImage"
                    width={93}
                    height={93}
                  />
                  <div className="flex flex-col gap-[18px]">
                    <span className="text-[14px] font-[600] text-[#292A33]">
                      پروژکتور اوپتوما مدل Optoma...
                    </span>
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
                  </div>
                </div>
                <Image src={trash} alt="trash" />
              </div>
              <div className="border-b-[1px] border-solid border-[#E6E7EF] w-[98%]"></div>

              <div className="flex justify-between items-center w-full">
                <div className="flex gap-5 justify-center items-center">
                  <Image
                    src={productImage}
                    alt="productImage"
                    width={93}
                    height={93}
                  />
                  <div className="flex flex-col gap-[18px]">
                    <span className="text-[14px] font-[600] text-[#292A33]">
                      پروژکتور اوپتوما مدل Optoma...
                    </span>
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
                  </div>
                </div>
                <Image src={trash} alt="trash" />
              </div>
            </div>
            <PaginationPills
              page={page}
              count={10 || pagination.totalPages}
              onChange={(val) => setPage(val)}
            />
          </div>
        ) : (
          <div className="w-full py-10 flex flex-col justify-center items-center gap-6 rounded-[20px] p-[30px] border-[1px] border-solid border-[#E6E7EF]">
            <Image src={favImage} alt="favImage" width={128} height={128} />
            <span className="text-[13px] font-[400] text-[#292A33] text-center">
              هیچ کالای مورد علاقه‌ای پیدا نشد!
            </span>
          </div>
        )}
      </div>
      <div className="block lg:hidden">
        {havFav ? (
          <div className="py-7">
            <div className="flex flex-col justify-center items-start px-4 gap-6 rounded-[20px]">
              <div className="flex justify-center items-center gap-3">
                <div className="flex justify-center items-center border-[1px] border-solid border-[#E6E7EF] p-[10px] rounded-[10px] w-[44px] h-[44px]">
                  <Image src={arrow} alt="arrow" width={13} height={5} />
                </div>
                <span className="text-[18px] font-[600] text-[#292A33] text-right">
                  علاقه‌مندی‌ها
                </span>
              </div>
              <div className="flex justify-between items-center w-full">
                <div className="flex gap-5 justify-center items-center">
                  <Image
                    src={productImage}
                    alt="productImage"
                    width={93}
                    height={93}
                  />
                  <div className="flex flex-col gap-[18px]">
                    <span className="text-[14px] font-[600] text-[#292A33]">
                      پروژکتور اوپتوما مدل Optoma...
                    </span>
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
                      <Image src={trash} alt="trash" width={37} height={37} />
                    </div>
                  </div>
                </div>
              </div>
              <div className="border-b-[1px] border-solid border-[#E6E7EF] w-[98%]"></div>
              <div className="flex justify-between items-center w-full">
                <div className="flex gap-5 justify-center items-center">
                  <Image
                    src={productImage}
                    alt="productImage"
                    width={93}
                    height={93}
                  />
                  <div className="flex flex-col gap-[18px]">
                    <span className="text-[14px] font-[600] text-[#292A33]">
                      پروژکتور اوپتوما مدل Optoma...
                    </span>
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
                      <Image src={trash} alt="trash" width={37} height={37} />
                    </div>
                  </div>
                </div>
              </div>
              <div className="border-b-[1px] border-solid border-[#E6E7EF] w-[98%]"></div>

              <div className="flex justify-between items-center w-full">
                <div className="flex gap-5 justify-center items-center">
                  <Image
                    src={productImage}
                    alt="productImage"
                    width={93}
                    height={93}
                  />
                  <div className="flex flex-col gap-[18px]">
                    <span className="text-[14px] font-[600] text-[#292A33]">
                      پروژکتور اوپتوما مدل Optoma...
                    </span>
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
                      <Image src={trash} alt="trash" width={37} height={37} />
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        ) : (
          <div className="py-10">
            <div className="flex flex-col justify-center items-center mt-[30px] mb-[70px] mx-[290px] gap-6 rounded-[20px] p-[30px] border-[1px] border-solid border-[#E6E7EF]">
              <Image src={favImage} alt="favImage" width={128} height={128} />
              <span className="text-[13px] font-[400] text-[#292A33] text-center">
                هیچ کالای مورد علاقه‌ای پیدا نشد!
              </span>
            </div>
          </div>
        )}
      </div>
    </>
  );
};

export default page;
