import Image from "next/image";
import React from "react";
import user from "../../public/images/icon/user-profile.svg";
import wallet from "../../public/images/icon/wallet.svg";
import history from "../../public/images/icon/history.svg";
import favorite from "../../public/images/icon/favorite.svg";
import store from "../../public/images/icon/store.svg";
import gift from "../../public/images/icon/gift.svg";
import aiUser from "../../public/images/icon/ai-user.svg";
import exit from "../../public/images/icon/exite.svg";
import plus from "../../public/images/icon/plus-orange.svg";
import arrowOrange from "../../public/images/icon/arrow-left-orange.svg";
import arrow from "../../public/images/icon/arrow-left-swiper.svg";

const ProfileMenu = ({ setProfileHover }) => {
  return (
    <div
      onMouseLeave={() => {
        setProfileHover(false);
      }}
      className="w-[341px] z-10 bg-white p-5 rounded-br-[20px] rounded-bl-[20px] flex flex-col justify-start items-start gap-[15px] border border-[#E6E7EF] shadow-[0_1px_3px_rgba(0,0,0,0.08)]"
    >
      <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
        <div className="flex gap-[10px] justify-between items-center py-2 px-[10px]  text-[#292A33] hover:text-[#F57313] w-full hover:bg-[#FFF3EB] rounded-[10px]">
          <div className="flex justify-start items-center gap-[10px] ">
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
        <div className="flex gap-[10px] justify-between items-center py-2 px-[10px] w-full  text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px]">
          <div className="flex justify-start items-center gap-[10px] ">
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
        <div className="flex gap-[10px] justify-between items-center py-2 px-[10px]  w-full  text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px]">
          <div className="flex justify-start items-center gap-[10px] ">
            <Image src={history} alt="history" width={24} height={24} />
            <div className="flex flex-col gap-[4px]">
              <span className="text-[13px] font-[400]">تاریخچه سفارشات</span>
            </div>
          </div>
        </div>
      </div>
      <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
        <div className="flex gap-[10px] justify-between items-center py-2 px-[10px] rounded-2 w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px]">
          <div className="flex justify-start items-center gap-[10px] ">
            <Image src={favorite} alt="favorite" width={24} height={24} />
            <div className="flex flex-col gap-[4px]">
              <span className="text-[13px] font-[400]">علاقه‌مند‌ی‌ها</span>
            </div>
          </div>
        </div>
      </div>
      <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
        <div className="flex gap-[10px] justify-between items-center py-2 px-[10px]  w-full hover:bg-[#FFF3EB] text-[#292A33] hover:text-[#F57313] rounded-[10px]">
          <div className="flex justify-start items-center gap-[10px] ">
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
        <div className="flex gap-[10px] justify-between items-center py-2 px-[10px] rounded-2 w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px]">
          <div className="flex justify-start items-center gap-[10px] ">
            <Image src={gift} alt="gift" width={24} height={24} />
            <div className="flex flex-col gap-[4px]">
              <span className="text-[13px] font-[400]">کارت هدیه</span>
            </div>
          </div>
        </div>
      </div>
      <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
        <div className="flex gap-[10px] justify-between items-center py-2 px-[10px] rounded-2 w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px]">
          <div className="flex justify-start items-center gap-[10px] ">
            <Image src={aiUser} alt="aiUser" width={24} height={24} />
            <div className="flex flex-col gap-[4px]">
              <span className="text-[13px] font-[400]">باشگاه مشتریان</span>
            </div>
          </div>
        </div>
      </div>
      <div className="flex flex-col gap-4 justify-between items-start w-full cursor-pointer">
        <div className="flex gap-[10px] justify-between items-center py-2 px-[10px] rounded-2 w-full text-[#6F7285] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px]">
          <div className="flex justify-start items-center gap-[10px] ">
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
  );
};

export default ProfileMenu;
