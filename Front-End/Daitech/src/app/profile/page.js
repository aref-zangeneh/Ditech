"use client";
"use client";
import React, { useState, useEffect } from "react";
import { usePathname } from "next/navigation";
import Favorite from "./favorite";
import Info from "./info";
import user from "../../../public/images/icon/user-profile.svg";
import wallet from "../../../public/images/icon/wallet.svg";
import history from "../../../public/images/icon/history.svg";
import favorite from "../../../public/images/icon/favorite.svg";
import store from "../../../public/images/icon/store.svg";
import gift from "../../../public/images/icon/gift.svg";
import aiUser from "../../../public/images/icon/ai-user.svg";
import exit from "../../../public/images/icon/exite.svg";
import plus from "../../../public/images/icon/plus-orange.svg";
import arrowOrange from "../../../public/images/icon/arrow-left-orange.svg";
import arrow from "../../../public/images/icon/arrow-left-swiper.svg";
import Image from "next/image";

const Page = () => {
  const pathname = usePathname();
  const [activeSection, setActiveSection] = useState("info");

  useEffect(() => {
    if (pathname === "/profile") {
      setActiveSection("info");
    }
  }, [pathname]);

  const handleNavigation = (section) => {
    setActiveSection(section);
  };

  return (
    <>
      <div className="hidden lg:grid grid-cols-4 justify-start items-start gap-5 mt-[30px] mb-[70px] mx-[290px]">
        <div className="col-span-1 w-full pt-5">
          <div className="w-full z-10 p-5 flex flex-col justify-start items-start gap-[15px]">
            <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
              <div
                onClick={() => handleNavigation("info")}
                className={`flex gap-[10px] justify-between items-center py-2 px-[10px] text-[#292A33] w-full rounded-[10px] ${
                  activeSection === "info"
                    ? "bg-[#FFF3EB] text-[#F57313]"
                    : "hover:text-[#F57313] hover:bg-[#FFF3EB]"
                }`}
              >
                <div className="flex justify-start items-center gap-[10px]">
                  <Image src={user} alt="user" width={24} height={24} />
                  <div className="flex flex-col gap-[4px]">
                    <span className="text-[13px] font-[400]">کیمیا گودرزی</span>
                    <span className="text-[13px] font-[400] text-[#6F7285]">
                      ۰۹۱۸۷۵۲۹۲۸۶
                    </span>
                  </div>
                </div>
                <div className="flex justify-end items-center">
                  <Image src={arrow} alt="arrow" />
                </div>
              </div>
            </div>
            <div className="border-t border-[#E6E7EF] flex flex-col justify-end items-center w-full px-[10px] relative"></div>
            <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
              <div
                onClick={() => handleNavigation("wallet")}
                className={`flex gap-[10px] justify-between items-center py-2 px-[10px] w-full text-[#292A33] rounded-[10px] ${
                  activeSection === "wallet"
                    ? "bg-[#FFF3EB] text-[#F57313]"
                    : "hover:text-[#F57313] hover:bg-[#FFF3EB]"
                }`}
              >
                <div className="flex justify-start items-center gap-[10px]">
                  <Image src={wallet} alt="wallet" width={24} height={24} />
                  <div className="flex flex-col gap-[4px]">
                    <span className="text-[13px] font-[400]">کیف پول</span>
                    <span className="text-[13px] font-[400] text-[#6F7285]">
                      موجودی: ۷۸۹,۳۰۰,۰۰۰ تومان
                    </span>
                  </div>
                </div>
                <div className="flex justify-end items-center cursor-pointer">
                  <div className="rounded-[130px] bg-[#FFF3EB] p-[6px] w-[34px] h-[34px]">
                    <Image src={plus} alt="plus" />
                  </div>
                </div>
              </div>
            </div>
            <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
              <div
                onClick={() => handleNavigation("history")}
                className={`flex gap-[10px] justify-between items-center py-2 px-[10px] w-full text-[#292A33] rounded-[10px] ${
                  activeSection === "history"
                    ? "bg-[#FFF3EB] text-[#F57313]"
                    : "hover:text-[#F57313] hover:bg-[#FFF3EB]"
                }`}
              >
                <div className="flex justify-start items-center gap-[10px]">
                  <Image src={history} alt="history" width={24} height={24} />
                  <div className="flex flex-col gap-[4px]">
                    <span className="text-[13px] font-[400]">
                      تاریخچه سفارشات
                    </span>
                  </div>
                </div>
              </div>
            </div>
            <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
              <div
                onClick={() => handleNavigation("favorites")}
                className={`flex gap-[10px] justify-between items-center py-2 px-[10px] w-full rounded-[10px] ${
                  activeSection === "favorites"
                    ? "bg-[#FFF3EB] text-[#F57313]"
                    : "text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB]"
                }`}
              >
                <div className="flex justify-start items-center gap-[10px]">
                  <Image src={favorite} alt="favorite" width={24} height={24} />
                  <div className="flex flex-col gap-[4px]">
                    <span className="text-[13px] font-[400]">
                      علاقه‌مندی‌ها
                    </span>
                  </div>
                </div>
              </div>
            </div>
            <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
              <div
                onClick={() => handleNavigation("addresses")}
                className={`flex gap-[10px] justify-between items-center py-2 px-[10px] w-full rounded-[10px] ${
                  activeSection === "addresses"
                    ? "bg-[#FFF3EB] text-[#F57313]"
                    : "text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB]"
                }`}
              >
                <div className="flex justify-start items-center gap-[10px]">
                  <Image src={store} alt="store" width={24} height={24} />
                  <div className="flex flex-col gap-[4px]">
                    <span className="text-[13px] font-[400]">آدرس‌ها</span>
                  </div>
                </div>
                <div className="flex justify-end items-center">
                  <Image src={arrowOrange} alt="arrow" />
                </div>
              </div>
            </div>
            <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
              <div
                onClick={() => handleNavigation("gift")}
                className={`flex gap-[10px] justify-between items-center py-2 px-[10px] w-full rounded-[10px] ${
                  activeSection === "gift"
                    ? "bg-[#FFF3EB] text-[#F57313]"
                    : "text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB]"
                }`}
              >
                <div className="flex justify-start items-center gap-[10px]">
                  <Image src={gift} alt="gift" width={24} height={24} />
                  <div className="flex flex-col gap-[4px]">
                    <span className="text-[13px] font-[400]">کارت هدیه</span>
                  </div>
                </div>
              </div>
            </div>
            <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
              <div
                onClick={() => handleNavigation("club")}
                className={`flex gap-[10px] justify-between items-center py-2 px-[10px] w-full rounded-[10px] ${
                  activeSection === "club"
                    ? "bg-[#FFF3EB] text-[#F57313]"
                    : "text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB]"
                }`}
              >
                <div className="flex justify-start items-center gap-[10px]">
                  <Image src={aiUser} alt="aiUser" width={24} height={24} />
                  <div className="flex flex-col gap-[4px]">
                    <span className="text-[13px] font-[400]">
                      باشگاه مشتریان
                    </span>
                  </div>
                </div>
              </div>
            </div>
            <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
              <div
                onClick={() => handleNavigation("logout")}
                className={`flex gap-[10px] justify-between items-center py-2 px-[10px] w-full rounded-[10px] ${
                  activeSection === "logout"
                    ? "bg-[#FFF3EB] text-[#F57313]"
                    : "text-[#6F7285] hover:text-[#F57313] hover:bg-[#FFF3EB]"
                }`}
              >
                <div className="flex justify-start items-center gap-[10px]">
                  <Image src={exit} alt="exit" width={24} height={24} />
                  <div className="flex flex-col gap-[4px]">
                    <span className="text-[13px] font-[400]">
                      خروج از حساب کاربری
                    </span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
        <div className="col-span-3 w-full">
          {activeSection === "info" ? <Info /> : <Favorite />}
        </div>
      </div>
      <div className="block lg:hidden justify-start items-center gap-5 px-5 py-[60px] w-full">
        <div className=" w-full">
          {activeSection === "info" ? <Info /> : <Favorite />}
        </div>
      </div>
    </>
  );
};

export default Page;
