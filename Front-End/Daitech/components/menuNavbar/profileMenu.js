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
import { formatPrice, toPersianDigits } from "@/lib/formatPrice";

/**
 * Desktop Profile Dropdown matching Figma 732:7209 (w=341px, user row + wallet balance card with quick '+' charge + tabs).
 */
const ProfileMenu = ({ setProfileHover, user }) => {
  const router = useRouter();
  const logout = useLogout();

  const walletBalance = Number(user?.walletBalance ?? user?.balance ?? 0);
  const displayName =
    user?.fullName ||
    `${user?.firstName || ""} ${user?.lastName || ""}`.trim() ||
    "کاربر دای‌تک";
  const displayPhone = toPersianDigits(user?.phone || user?.email || "");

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
      className="w-[340px] z-50 bg-white p-5 rounded-br-[20px] rounded-bl-[20px] flex flex-col justify-start items-start gap-[10px] border border-[#E6E7EF] shadow-[0_8px_24px_rgba(41,42,51,0.10)] yekanImp"
      dir="rtl"
    >
      {/* User Identity Row (Figma Frame 758 — h=56px) */}
      <Link
        href="/profile?tab=info"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center py-2 px-[10px] text-[#292A33] hover:text-[#F57313] w-full hover:bg-[#FFF3EB] rounded-[10px] transition-colors"
      >
        <div className="flex justify-start items-center gap-[10px] min-w-0">
          <Image
            src={userIcon}
            alt="پروفایل"
            width={24}
            height={24}
            className="shrink-0"
          />
          <div className="flex flex-col gap-[3px] min-w-0 text-right">
            <span className="text-[13px] font-[600] truncate">
              {displayName}
            </span>
            <span className="text-[12px] font-[400] text-[#6F7285] faNum truncate">
              {displayPhone}
            </span>
          </div>
        </div>
        <Image src={arrow} alt="" className="shrink-0" />
      </Link>

      <div className="border-t border-[#E6E7EF] w-full" />

      {/* Wallet Balance Highlight Card with Quick Charge '+' Button (Figma Frame 760 — h=56px) */}
      <div className="w-full h-[56px] flex items-center justify-between gap-[10px] px-[10px] rounded-[10px] bg-[#F9F9FD] hover:bg-[#FFF3EB]/60 transition-colors">
        <Link
          href="/profile?tab=wallet"
          onClick={() => setProfileHover(false)}
          className="flex-1 min-w-0 flex items-center gap-[10px] text-right"
        >
          <Image
            src={wallet}
            alt="کیف پول"
            width={24}
            height={24}
            className="shrink-0"
          />
          <div className="flex-1 min-w-0 flex flex-col gap-[3px]">
            <span className="text-[13px] font-[500] text-[#292A33] leading-none">
              کیف پول
            </span>
            <span className="text-[11px] font-[400] text-[#6F7285] leading-tight truncate faNum">
              موجودی:{" "}
              <strong className="font-[600] text-[#F57313]">
                {formatPrice(walletBalance)}
              </strong>{" "}
              تومان
            </span>
          </div>
        </Link>
        <Link
          href="/profile?tab=wallet&view=add"
          onClick={() => setProfileHover(false)}
          title="افزایش موجودی کیف پول"
          aria-label="افزایش موجودی کیف پول"
          className="w-[34px] h-[34px] shrink-0 rounded-full bg-[#FFF3EB] hover:bg-[#F57313] text-[#F57313] hover:text-white flex items-center justify-center transition-colors"
        >
          <svg
            width="16"
            height="16"
            viewBox="0 0 24 24"
            fill="none"
            aria-hidden="true"
          >
            <path
              d="M12 5V19M5 12H19"
              stroke="currentColor"
              strokeWidth="2"
              strokeLinecap="round"
            />
          </svg>
        </Link>
      </div>

      <Link
        href="/profile?tab=orders"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center h-[44px] px-[10px] w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px] transition-colors"
      >
        <div className="flex justify-start items-center gap-[10px]">
          <Image src={history} alt="سفارشات" width={22} height={22} />
          <span className="text-[13px] font-[400]">تاریخچه سفارشات</span>
        </div>
      </Link>

      <Link
        href="/profile?tab=favorites"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center h-[44px] px-[10px] w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px] transition-colors"
      >
        <div className="flex justify-start items-center gap-[10px]">
          <Image src={favorite} alt="علاقه‌مندی‌ها" width={22} height={22} />
          <span className="text-[13px] font-[400]">علاقه‌مندی‌ها</span>
        </div>
      </Link>

      <Link
        href="/profile?tab=addresses"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center h-[44px] px-[10px] w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px] transition-colors"
      >
        <div className="flex justify-start items-center gap-[10px]">
          <Image src={store} alt="آدرس‌ها" width={22} height={22} />
          <span className="text-[13px] font-[400]">آدرس‌ها</span>
        </div>
      </Link>

      <Link
        href="/profile?tab=gift"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center h-[44px] px-[10px] w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px] transition-colors"
      >
        <div className="flex justify-start items-center gap-[10px]">
          <Image src={gift} alt="کارت هدیه" width={22} height={22} />
          <span className="text-[13px] font-[400]">کارت هدیه</span>
        </div>
      </Link>

      <Link
        href="/profile?tab=club"
        onClick={() => setProfileHover(false)}
        className="flex gap-[10px] justify-between items-center h-[44px] px-[10px] w-full text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB] rounded-[10px] transition-colors"
      >
        <div className="flex justify-start items-center gap-[10px]">
          <Image src={aiUser} alt="باشگاه مشتریان" width={22} height={22} />
          <span className="text-[13px] font-[400]">باشگاه مشتریان</span>
        </div>
      </Link>

      <div className="border-t border-[#E6E7EF] w-full" />

      <button
        type="button"
        onClick={handleLogout}
        className="flex gap-[10px] justify-start items-center h-[44px] px-[10px] w-full text-[#6F7285] hover:text-red-600 hover:bg-red-50 rounded-[10px] cursor-pointer transition-colors"
      >
        <Image src={exit} alt="خروج" width={22} height={22} />
        <span className="text-[13px] font-[400]">خروج از حساب کاربری</span>
      </button>
    </div>
  );
};

export default ProfileMenu;
