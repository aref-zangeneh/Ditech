import Image from "next/image";
import React from "react";
import arrow from "../../../public/images/icon/arrow-right-orange.svg";

const page = () => {
  return (
    <>
      <div className="lg:block hidden py-10">
        <div className="flex flex-col justify-center items-start gap-6 rounded-[20px] p-[30px] border-[1px] border-solid border-[#E6E7EF]">
          <span className="text-[18px] font-[600] text-[#292A33] text-right">
            اطلاعات کاربری
          </span>
          <div className="flex gap-[12px] justify-start items-center">
            <div className="rounded-[10px] p-[10px] bg-[#F57313]">
              <span className="text-[13px] text-[#FFFFFF] font-[400]">
                خریدار حقیقی
              </span>
            </div>
            <div className="rounded-[10px] p-[10px] bg-[#E6E7EF]">
              <span className="text-[13px] text-[#6F7285] font-[400]">
                خریدار حقوقی
              </span>
            </div>
          </div>
          <div className="grid grid-cols-4 w-full justify-center items-center gap-6">
            <div className="col-span-2">
              <div className="flex flex-col gap-6">
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    نام
                  </label>
                  <input
                    type="text"
                    defaultValue="کیمیا"
                    class="w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    شماره تلفن
                  </label>
                  <input
                    type="text"
                    defaultValue="0912345678"
                    class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    ایمیل
                  </label>
                  <input
                    type="text"
                    defaultValue="Kimiaa@gmail.com"
                    class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    شماره شبا
                  </label>
                  <input
                    type="text"
                    defaultValue="0912345678"
                    class=" bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
              </div>
            </div>
            <div className="col-span-2">
              <div className="flex flex-col gap-6">
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    نام خانوادگی
                  </label>
                  <input
                    type="text"
                    defaultValue="گودرزی"
                    class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    کدملی
                  </label>
                  <input
                    type="text"
                    defaultValue="00250876543"
                    class=" bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    جنسیت
                  </label>
                  <select class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400">
                    <option value="زن">زن</option>
                    <option value="مرد">مرد</option>
                  </select>
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    تاریخ تولد
                  </label>
                  <input
                    type="text"
                    defaultValue="9 مرداد 81"
                    class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
              </div>
            </div>
          </div>
          <div className="flex gap-[12px] justify-start items-center">
            <div className="rounded-[10px] p-[10px] bg-[#E6E7EF]">
              <span className="text-[13px] text-[#6F7285] font-[400]">
                خریدار حقیقی
              </span>
            </div>
            <div className="rounded-[10px] p-[10px] bg-[#F57313]">
              <span className="text-[13px] text-[#FFFFFF] font-[400]">
                خریدار حقوقی
              </span>
            </div>
          </div>
          <div className="grid grid-cols-4 w-full justify-center items-center gap-6">
            <div className="col-span-2">
              <div className="flex flex-col gap-6">
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    نام
                  </label>
                  <input
                    type="text"
                    defaultValue="کیمیا"
                    class="w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    نام شرکت
                  </label>
                  <input
                    type="text"
                    defaultValue="0912345678"
                    class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    شماره تلفن
                  </label>
                  <input
                    type="text"
                    defaultValue="Kimiaa@gmail.com"
                    class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    ایمیل{" "}
                  </label>
                  <input
                    type="text"
                    defaultValue="Kimiaa@gmail.com"
                    class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    شماره شبا
                  </label>
                  <input
                    type="text"
                    defaultValue="0912345678"
                    class=" bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
              </div>
            </div>
            <div className="col-span-2">
              <div className="flex flex-col gap-6">
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    نام خانوادگی
                  </label>
                  <input
                    type="text"
                    defaultValue="گودرزی"
                    class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    کد اقتصادی
                  </label>
                  <input
                    type="text"
                    defaultValue="00250876543"
                    class=" bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    کدملی
                  </label>
                  <input
                    type="text"
                    defaultValue="00250876543"
                    class=" bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    جنسیت
                  </label>
                  <select class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400">
                    <option value="زن">زن</option>
                    <option value="مرد">مرد</option>
                  </select>
                </div>
                <div class="space-y-1">
                  <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                    تاریخ تولد
                  </label>
                  <input
                    type="text"
                    defaultValue="9 مرداد 81"
                    class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                  />
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div className="lg:hidden block ">
        <div className="flex flex-col justify-start items-start gap-6 px-4 rounded-[20px] py-10 border-[1px] border-solid border-[#E6E7EF]">
          <div className="flex justify-center items-center gap-3">
            <div className="flex justify-center items-center border-[1px] border-solid border-[#E6E7EF] p-[10px] rounded-[10px] w-[44px] h-[44px]">
              <Image src={arrow} alt="arrow" width={13} height={5} />
            </div>
            <span className="text-[18px] font-[600] text-[#292A33] text-right">
              اطلاعات کاربری
            </span>
          </div>
          <div className="flex gap-[12px] justify-start items-center">
            <div className="rounded-[10px] p-[10px] bg-[#F57313]">
              <span className="text-[13px] text-[#FFFFFF] font-[400]">
                خریدار حقیقی
              </span>
            </div>
            <div className="rounded-[10px] p-[10px] bg-[#E6E7EF]">
              <span className="text-[13px] text-[#6F7285] font-[400]">
                خریدار حقوقی
              </span>
            </div>
          </div>
          <div className="flex flex-col w-full justify-start items-start gap-6">
            <div className="flex flex-col gap-6 w-full">
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  نام
                </label>
                <input
                  type="text"
                  defaultValue={"کیمیا"}
                  class="w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  شماره تلفن
                </label>
                <input
                  type="text"
                  defaultValue="0912345678"
                  class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  ایمیل
                </label>
                <input
                  type="text"
                  defaultValue="Kimiaa@gmail.com"
                  class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  شماره شبا
                </label>
                <input
                  type="text"
                  defaultValue="0912345678"
                  class=" bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
            </div>

            <div className="flex flex-col gap-6 w-full">
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  نام خانوادگی
                </label>
                <input
                  type="text"
                  defaultValue="گودرزی"
                  class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  کدملی
                </label>
                <input
                  type="text"
                  defaultValue="00250876543"
                  class=" bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  جنسیت
                </label>
                <select class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400">
                  <option value="زن">زن</option>
                  <option value="مرد">مرد</option>
                </select>
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  تاریخ تولد
                </label>
                <input
                  type="text"
                  defaultValue="9 مرداد 81"
                  class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
            </div>
          </div>
          <div className="flex gap-[12px] justify-start items-center">
            <div className="rounded-[10px] p-[10px] bg-[#E6E7EF]">
              <span className="text-[13px] text-[#6F7285] font-[400]">
                خریدار حقیقی
              </span>
            </div>
            <div className="rounded-[10px] p-[10px] bg-[#F57313]">
              <span className="text-[13px] text-[#FFFFFF] font-[400]">
                خریدار حقوقی
              </span>
            </div>
          </div>
          <div className="flex flex-col w-full justify-start items-start gap-6">
            <div className="flex flex-col gap-6 w-full">
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  نام
                </label>
                <input
                  type="text"
                  defaultValue="کیمیا"
                  class="w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  نام شرکت
                </label>
                <input
                  type="text"
                  defaultValue="0912345678"
                  class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  شماره تلفن
                </label>
                <input
                  type="text"
                  defaultValue="Kimiaa@gmail.com"
                  class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  ایمیل{" "}
                </label>
                <input
                  type="text"
                  defaultValue="Kimiaa@gmail.com"
                  class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  شماره شبا
                </label>
                <input
                  type="text"
                  defaultValue="0912345678"
                  class=" bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
            </div>
            <div className="flex flex-col gap-6 w-full">
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  نام خانوادگی
                </label>
                <input
                  type="text"
                  defaultValue="گودرزی"
                  class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  کد اقتصادی
                </label>
                <input
                  type="text"
                  defaultValue="00250876543"
                  class=" bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  کدملی
                </label>
                <input
                  type="text"
                  defaultValue="00250876543"
                  class=" bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  جنسیت
                </label>
                <select class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400">
                  <option value="زن">زن</option>
                  <option value="مرد">مرد</option>
                </select>
              </div>
              <div class="space-y-1">
                <label class="block text-[#292A33] text-right font-[400] text-[13px]">
                  تاریخ تولد
                </label>
                <input
                  type="text"
                  defaultValue="9 مرداد 81"
                  class="bg-[#F1F1FB] w-full border border-[#E6E7EF] rounded-[10px] px-[11px] py-[10px] text-right text-[#6F7285] focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
              </div>
            </div>
          </div>
        </div>
      </div>
    </>
  );
};

export default page;
