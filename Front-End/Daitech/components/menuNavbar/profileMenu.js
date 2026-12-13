"use client";

import Image from "next/image";
import Link from "next/link";
import { useRouter } from "next/navigation";
import React from "react";
import userIcon from "../../public/images/icon/user-profile.svg";
import wallet from "../../public/images/icon/wallet.svg";
import history from "../../public/images/icon/history.svg";
import favorite from "../../public/images/icon/favorite.svg";
import store from "../../public/images/icon/store.svg";
import gift from "../../public/images/icon/gift.svg";
import aiUser from "../../public/images/icon/ai-user.svg";
import exit from "../../public/images/icon/exite.svg";
import arrow from "../../public/images/icon/arrow-left-swiper.svg";
import { useLogout } from "@/hooks/useAuth";

const ProfileMenu = ({ setProfileHover, user }) => {
  const router = useRouter();
  const logout = useLogout();

  const handleLogout = async () => {
    setProfileHover(false);
    await logout.mutateAsync();
    router.push("/");
  };

  return (
    <div
      onMouseLeave={() => {
        setProfileHover(false);
      }}
      className="w-[320px] z-50 bg-white p-5 rounded-br-[20px] rounded-bl-[20px] flex flex-col justify-start items-start gap-[10px] border border-[#E6E7EF] shadow-[0_4px_12px_rgba(0,0,0,0.08)] yekanImp"
    >
      <Link
        href="/profile?tab=info"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center py-2 px-[10px] text-[#292A33] hover:text-[#F57313] w-full hover:bg-[#FFF3EB] rounded-[10px]"
      >
        <div className="flex justify-start items-center gap-[10px]">
          <Image src={userIcon} alt="user" width={24} height={24} />
          <div className="flex flex-col gap-[2px]">
            <span className="text-[13px] font-[500]">
              {user?.fullName || "کاربر دای‌تک"}
            </span>
            <span className="text-[12px] font-[400] text-[#6F7285] faNum">
              {user?.phone || user?.email || ""}
            </span>
          </div>
        </div>
        <Image src={arrow} alt="arrow" />
      </Link>

      <div className="border-t border-[#E6E7EF] w-full" />

      <Link
        href="/profile?tab=wallet"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center py-2 px-[10px] w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px]"
      >
        <div className="flex justify-start items-center gap-[10px]">
          <Image src={wallet} alt="wallet" width={22} height={22} />
          <span className="text-[13px] font-[400]">کیف پول</span>
        </div>
      </Link>

      <Link
        href="/profile?tab=orders"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center py-2 px-[10px] w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px]"
      >
        <div className="flex justify-start items-center gap-[10px]">
          <Image src={history} alt="orders" width={22} height={22} />
          <span className="text-[13px] font-[400]">تاریخچه سفارشات</span>
        </div>
      </Link>

      <Link
        href="/profile?tab=favorites"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center py-2 px-[10px] w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px]"
      >
        <div className="flex justify-start items-center gap-[10px]">
          <Image src={favorite} alt="favorite" width={22} height={22} />
          <span className="text-[13px] font-[400]">علاقه‌مندی‌ها</span>
        </div>
      </Link>

      <Link
        href="/profile?tab=addresses"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center py-2 px-[10px] w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px]"
      >
        <div className="flex justify-start items-center gap-[10px]">
          <Image src={store} alt="addresses" width={22} height={22} />
          <span className="text-[13px] font-[400]">آدرس‌ها</span>
        </div>
      </Link>

      <Link
        href="/profile?tab=gift"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center py-2 px-[10px] w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px]"
      >
        <div className="flex justify-start items-center gap-[10px]">
          <Image src={gift} alt="gift" width={22} height={22} />
          <span className="text-[13px] font-[400]">کارت هدیه</span>
        </div>
      </Link>

      <Link
        href="/profile?tab=club"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center py-2 px-[10px] w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px]"
      >
        <div className="flex justify-start items-center gap-[10px]">
          <Image src={aiUser} alt="club" width={22} height={22} />
          <span className="text-[13px] font-[400]">باشگاه مشتریان</span>
        </div>
      </Link>

      <div className="border-t border-[#E6E7EF] w-full" />

      <button
        type="button"
        onClick={handleLogout}
        className="flex gap-[10px] justify-start items-center py-2 px-[10px] w-full text-[#6F7285] hover:text-red-600 hover:bg-red-50 rounded-[10px] cursor-pointer"
      >
        <Image src={exit} alt="exit" width={22} height={22} />
        <span className="text-[13px] font-[400]">خروج از حساب کاربری</span>
      </button>
    </div>
  );
};

export default ProfileMenu;
