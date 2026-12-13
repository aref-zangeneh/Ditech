"use client";

import React from "react";
import { formatPrice } from "@/lib/formatPrice";
import { toPersianDigits } from "./profileDemoData";

function EditUserIcon({ active }) {
  return (
    <svg
      width="24"
      height="24"
      viewBox="0 0 24 24"
      fill="none"
      className="shrink-0"
      aria-hidden="true"
    >
      <circle
        cx="11"
        cy="7"
        r="4"
        stroke={active ? "#F57313" : "#292A33"}
        strokeWidth="1.6"
      />
      <path
        d="M4 19.5C4 16.4624 6.91015 14 10.5 14C11.45 14 12.35 14.17 13.16 14.48"
        stroke={active ? "#F57313" : "#292A33"}
        strokeWidth="1.6"
        strokeLinecap="round"
      />
      <path
        d="M16.5 19.5L20 16L18 14L14.5 17.5V19.5H16.5Z"
        stroke={active ? "#F57313" : "#292A33"}
        strokeWidth="1.5"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function WalletIcon() {
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <path
        d="M19 7H5C3.89543 7 3 7.89543 3 9V18C3 19.1046 3.89543 20 5 20H19C20.1046 20 21 19.1046 21 18V9C21 7.89543 20.1046 7 19 7Z"
        stroke="#292A33"
        strokeWidth="1.6"
        strokeLinejoin="round"
      />
      <path
        d="M16 7V5.5C16 4.67157 15.3284 4 14.5 4H5.5C4.11929 4 3 5.11929 3 6.5V9"
        stroke="#292A33"
        strokeWidth="1.6"
        strokeLinecap="round"
      />
      <circle cx="16.5" cy="13.5" r="1.25" fill="#292A33" />
    </svg>
  );
}

function UserStarIcon() {
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <circle cx="10.5" cy="7" r="3.75" stroke="#292A33" strokeWidth="1.6" />
      <path
        d="M4 19.5C4 16.5 6.8 14.25 10.25 14.25C11.15 14.25 12 14.4 12.75 14.68"
        stroke="#292A33"
        strokeWidth="1.6"
        strokeLinecap="round"
      />
      <path
        d="M17.5 13L18.55 15.13L20.9 15.47L19.2 17.13L19.6 19.47L17.5 18.36L15.4 19.47L15.8 17.13L14.1 15.47L16.45 15.13L17.5 13Z"
        stroke="#292A33"
        strokeWidth="1.4"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function OrdersIcon() {
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <rect x="4" y="4" width="16" height="16" rx="3.5" stroke="#292A33" strokeWidth="1.6" />
      <path d="M8.5 9.5H15.5M8.5 12.5H13.5M8.5 15.5H11.5" stroke="#292A33" strokeWidth="1.6" strokeLinecap="round" />
    </svg>
  );
}

function HeartIcon() {
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <path
        d="M12 20.25C12 20.25 4.25 15.5 4.25 9.75C4.25 7.26 6.21 5.25 8.65 5.25C10.12 5.25 11.42 5.99 12 7.12C12.58 5.99 13.88 5.25 15.35 5.25C17.79 5.25 19.75 7.26 19.75 9.75C19.75 15.5 12 20.25 12 20.25Z"
        stroke="#292A33"
        strokeWidth="1.6"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function LocationStoreIcon() {
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <path
        d="M12 20.5C12 20.5 18 15.3 18 10.2C18 6.89 15.31 4.2 12 4.2C8.69 4.2 6 6.89 6 10.2C6 15.3 12 20.5 12 20.5Z"
        stroke="#292A33"
        strokeWidth="1.6"
        strokeLinejoin="round"
      />
      <circle cx="12" cy="10.2" r="2.2" stroke="#292A33" strokeWidth="1.6" />
    </svg>
  );
}

function GiftCardIcon() {
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <rect x="3" y="5.5" width="18" height="13" rx="3" stroke="#292A33" strokeWidth="1.6" />
      <path d="M3 11.5H21M9.5 5.5V18.5" stroke="#292A33" strokeWidth="1.5" />
      <path
        d="M9.5 11.5C8.1 11.5 7 10.5 7 9.4C7 8.4 7.8 7.8 8.7 8.3L9.5 8.8L10.3 8.3C11.2 7.8 12 8.4 12 9.4C12 10.5 10.9 11.5 9.5 11.5Z"
        stroke="#292A33"
        strokeWidth="1.3"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function AiUserClubIcon() {
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <circle cx="12" cy="7.5" r="3.5" stroke="#292A33" strokeWidth="1.6" />
      <path
        d="M5 19.5C5 16.46 8.13 14 12 14C15.87 14 19 16.46 19 19.5"
        stroke="#292A33"
        strokeWidth="1.6"
        strokeLinecap="round"
      />
      <path d="M18.5 4.5V7.5M17 6H20" stroke="#292A33" strokeWidth="1.5" strokeLinecap="round" />
    </svg>
  );
}

function LogoutIcon() {
  return (
    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <path
        d="M14 5H17C18.6569 5 20 6.34315 20 8V16C20 17.6569 18.6569 19 17 19H14"
        stroke="currentColor"
        strokeWidth="1.6"
        strokeLinecap="round"
      />
      <path
        d="M9 16L5 12L9 8M5 12H15"
        stroke="currentColor"
        strokeWidth="1.6"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function ChevronLeftSvg({ color = "#6F7285" }) {
  return (
    <svg width="12" height="12" viewBox="0 0 12 12" fill="none" className="shrink-0" aria-hidden="true">
      <path
        d="M7.5 2.5L4 6L7.5 9.5"
        stroke={color}
        strokeWidth="1.6"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function PlusOrangeSvg() {
  return (
    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" className="shrink-0" aria-hidden="true">
      <path
        d="M12 5V19M5 12H19"
        stroke="#F57313"
        strokeWidth="2"
        strokeLinecap="round"
      />
    </svg>
  );
}

const NAV_ITEMS = [
  { id: "orders", label: "تاریخچه سفارشات", Icon: OrdersIcon },
  { id: "favorites", label: "علاقه‌مندی‌ها", Icon: HeartIcon },
  { id: "addresses", label: "آدرس‌ها", Icon: LocationStoreIcon },
  { id: "gift", label: "کارت هدیه", Icon: GiftCardIcon },
  { id: "club", label: "باشگاه مشتریان", Icon: AiUserClubIcon },
];

export default function ProfileSidebar({
  activeTab,
  onSelectTab,
  onQuickChargeWallet,
  onLogout,
  user,
  walletBalance = 0,
  tierLabel = "سطح برنزی",
  tierBadge = "/images/profile/tier-bronze.svg",
  tierPillBg = "#FFF1EB",
  tierTextColor = "#DD7E4B",
}) {
  const displayName = user?.fullName || `${user?.firstName || ""} ${user?.lastName || ""}`.trim() || "کاربر دای‌تک";
  const displayPhone = toPersianDigits(user?.phone || user?.email || "");

  const mobileTabs = [
    { id: "info", label: "اطلاعات کاربری" },
    { id: "wallet", label: "کیف پول" },
    { id: "orders", label: "سفارشات" },
    { id: "favorites", label: "علاقه‌مندی‌ها" },
    { id: "addresses", label: "آدرس‌ها" },
    { id: "gift", label: "کارت هدیه" },
    { id: "club", label: "باشگاه مشتریان" },
  ];

  return (
    <>
      {/* Desktop Sidebar — Pixel-for-pixel Figma node 796:11001 (255px wide) */}
      <aside className="hidden lg:flex w-[255px] shrink-0 flex-col gap-[10px] yekanImp" dir="rtl">
        {/* User Info Header Row */}
        <button
          type="button"
          onClick={() => onSelectTab("info")}
          className={`w-full flex items-center gap-[10px] px-[10px] py-[8px] rounded-[8px] transition-colors cursor-pointer ${
            activeTab === "info" ? "bg-white" : "bg-white hover:bg-[#F9F9FD]"
          }`}
        >
          <EditUserIcon active={activeTab === "info"} />
          <div className="flex-1 min-w-0 flex flex-col gap-[6px] text-right">
            <span
              className={`text-[13px] font-[600] truncate leading-none ${
                activeTab === "info" ? "text-[#F57313]" : "text-[#292A33]"
              }`}
            >
              {displayName}
            </span>
            <span className="text-[13px] font-[400] text-[#6F7285] leading-none faNum">
              {displayPhone}
            </span>
          </div>
          <ChevronLeftSvg color={activeTab === "info" ? "#F57313" : "#6F7285"} />
        </button>

        <div className="w-full h-px bg-[#E3E6F8]" />

        {/* Wallet Summary Row with Quick + Charge Button */}
        <div
          className={`w-full h-[56px] flex items-center gap-[10px] px-[10px] rounded-[8px] transition-colors ${
            activeTab === "wallet" ? "bg-[#F1F1FB]" : "bg-white hover:bg-[#F9F9FD]"
          }`}
        >
          <button
            type="button"
            onClick={() => onSelectTab("wallet")}
            className="flex-1 min-w-0 flex items-center gap-[10px] text-right cursor-pointer"
          >
            <WalletIcon />
            <div className="flex-1 min-w-0 flex flex-col gap-[4px]">
              <span className="text-[13px] font-[400] text-[#6F7285] leading-none">
                کیف پول
              </span>
              <span className="text-[11px] font-[400] text-[#292A33] leading-[20px] truncate">
                موجودی: {formatPrice(walletBalance)} تومان
              </span>
            </div>
          </button>
          <button
            type="button"
            onClick={onQuickChargeWallet}
            title="افزایش موجودی کیف پول"
            aria-label="افزایش موجودی کیف پول"
            className="w-[34px] h-[34px] shrink-0 rounded-full bg-[#FFF3EB] hover:bg-[#FFE4D1] flex items-center justify-center transition-colors cursor-pointer"
          >
            <PlusOrangeSvg />
          </button>
        </div>

        <div className="w-full h-px bg-[#E3E6F8]" />

        {/* Customer Club Tier Quick Row */}
        <button
          type="button"
          onClick={() => onSelectTab("club")}
          className="w-full h-[44px] flex items-center gap-[10px] px-[10px] rounded-[8px] bg-white hover:bg-[#F9F9FD] transition-colors cursor-pointer"
        >
          <UserStarIcon />
          <span className="flex-1 text-right text-[13px] font-[400] text-[#292A33] whitespace-nowrap">
            باشگاه مشتریان
          </span>
          <span
            className="h-[30px] px-[8px] rounded-full inline-flex items-center gap-[5px] shrink-0"
            style={{ backgroundColor: tierPillBg }}
          >
            <img
              src={tierBadge}
              alt={tierLabel}
              className="w-[18px] h-[19px] object-contain"
            />
            <span
              className="text-[11px] font-[400] leading-[20px] whitespace-nowrap"
              style={{ color: tierTextColor }}
            >
              {tierLabel}
            </span>
          </span>
        </button>

        <div className="w-full h-px bg-[#E3E6F8]" />

        {/* Main Nav Links */}
        {NAV_ITEMS.map(({ id, label, Icon }) => {
          const isActive = activeTab === id;
          return (
            <button
              key={id}
              type="button"
              onClick={() => onSelectTab(id)}
              className={`w-full h-[44px] flex items-center gap-[10px] px-[10px] rounded-[8px] transition-colors cursor-pointer ${
                isActive
                  ? "bg-[#F1F1FB] text-[#292A33] font-[500]"
                  : "bg-white text-[#292A33] hover:bg-[#F9F9FD] font-[400]"
              }`}
            >
              <Icon />
              <span className="flex-1 text-right text-[13px] leading-none">
                {label}
              </span>
            </button>
          );
        })}

        {/* Logout Row */}
        <button
          type="button"
          onClick={onLogout}
          className="w-full h-[44px] flex items-center gap-[10px] px-[10px] rounded-[8px] bg-white hover:bg-red-50 text-[#6F7285] hover:text-[#F61919] transition-colors cursor-pointer"
        >
          <LogoutIcon />
          <span className="flex-1 text-right text-[13px] font-[400] leading-none">
            خروج از حساب کاربری
          </span>
        </button>
      </aside>

      {/* Mobile / Tablet Compact Profile Header & Scrollable Tab Bar */}
      <div className="lg:hidden w-full flex flex-col gap-3 yekanImp" dir="rtl">
        <div className="bg-white border border-[#E6E7EF] rounded-[16px] p-4 flex flex-col gap-3">
          <div className="flex items-center justify-between gap-3">
            <button
              type="button"
              onClick={() => onSelectTab("info")}
              className="flex items-center gap-2.5 text-right min-w-0 cursor-pointer"
            >
              <EditUserIcon active={activeTab === "info"} />
              <div className="min-w-0">
                <p className="text-[13px] font-[600] text-[#292A33] truncate">
                  {displayName}
                </p>
                <p className="text-[12px] text-[#6F7285] faNum">{displayPhone}</p>
              </div>
            </button>

            <button
              type="button"
              onClick={() => onSelectTab("club")}
              className="h-[30px] px-2.5 rounded-full inline-flex items-center gap-1.5 shrink-0 cursor-pointer"
              style={{ backgroundColor: tierPillBg }}
            >
              <img src={tierBadge} alt={tierLabel} className="w-[16px] h-[17px] object-contain" />
              <span className="text-[11px]" style={{ color: tierTextColor }}>
                {tierLabel}
              </span>
            </button>
          </div>

          <div className="h-px bg-[#E3E6F8] w-full" />

          <div className="flex items-center justify-between gap-2">
            <button
              type="button"
              onClick={() => onSelectTab("wallet")}
              className="flex items-center gap-2 text-right cursor-pointer min-w-0"
            >
              <WalletIcon />
              <span className="text-[12px] text-[#6F7285]">کیف پول:</span>
              <span className="text-[12px] font-[600] text-[#F57313] truncate">
                {formatPrice(walletBalance)} تومان
              </span>
            </button>

            <button
              type="button"
              onClick={onQuickChargeWallet}
              className="h-[30px] px-2.5 rounded-full bg-[#FFF3EB] text-[#F57313] text-[11px] font-[500] inline-flex items-center gap-1 shrink-0 cursor-pointer"
            >
              <PlusOrangeSvg />
              <span>افزایش</span>
            </button>
          </div>
        </div>

        <div className="flex items-center gap-2 overflow-x-auto pb-1 no-scrollbar">
          {mobileTabs.map((t) => {
            const active = activeTab === t.id;
            return (
              <button
                key={t.id}
                type="button"
                onClick={() => onSelectTab(t.id)}
                className={`shrink-0 px-3.5 py-2 rounded-[10px] text-[12px] font-[500] border transition-colors cursor-pointer ${
                  active
                    ? "bg-[#F57313] border-[#F57313] text-white"
                    : "bg-white border-[#E6E7EF] text-[#6F7285]"
                }`}
              >
                {t.label}
              </button>
            );
          })}
          <button
            type="button"
            onClick={onLogout}
            className="shrink-0 px-3 py-2 rounded-[10px] text-[12px] font-[500] border border-[#E6E7EF] bg-white text-[#F61919] cursor-pointer"
          >
            خروج
          </button>
        </div>
      </div>
    </>
  );
}
