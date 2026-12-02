"use client";

import React, { Suspense, useEffect, useState } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import Image from "next/image";
import Favorite from "./favorite";
import Info from "./info";
import Orders from "./orders";
import Addresses from "./addresses";
import userIcon from "../../../public/images/icon/user-profile.svg";
import historyIcon from "../../../public/images/icon/history.svg";
import favorite from "../../../public/images/icon/favorite.svg";
import store from "../../../public/images/icon/store.svg";
import exit from "../../../public/images/icon/exite.svg";
import arrow from "../../../public/images/icon/arrow-left-swiper.svg";
import { useCurrentUser, useLogout } from "@/hooks/useAuth";

function ProfileContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const tabParam = searchParams.get("tab");

  const { data: currentUser, isLoading } = useCurrentUser();
  const logout = useLogout();

  const [activeSection, setActiveSection] = useState(
    ["favorites", "orders", "addresses"].includes(tabParam) ? tabParam : "info"
  );

  useEffect(() => {
    if (["favorites", "orders", "addresses", "info"].includes(tabParam)) {
      setActiveSection(tabParam);
    }
  }, [tabParam]);

  useEffect(() => {
    if (!isLoading && !currentUser) {
      router.replace("/login?redirect=/profile");
    }
  }, [isLoading, currentUser, router]);

  const handleLogout = async () => {
    await logout.mutateAsync();
    router.push("/login");
  };

  if (isLoading || !currentUser) {
    return (
      <div className="max-w-[1200px] mx-auto px-4 py-24 text-center text-[#6F7285] yekanImp">
        در حال بارگذاری حساب کاربری...
      </div>
    );
  }

  return (
    <div className="max-w-[1280px] mx-auto px-4 py-8 yekanImp">
      <div className="grid grid-cols-1 lg:grid-cols-4 items-start gap-6">
        {/* Sidebar */}
        <aside className="lg:col-span-1 w-full bg-white border border-[#E6E7EF] rounded-[20px] p-5 space-y-3">
          <div
            onClick={() => setActiveSection("info")}
            className={`flex gap-3 justify-between items-center py-2.5 px-3 rounded-[12px] cursor-pointer transition-colors ${
              activeSection === "info"
                ? "bg-[#FFF3EB] text-[#F57313]"
                : "text-[#292A33] hover:text-[#F57313] hover:bg-[#FFF3EB]"
            }`}
          >
            <div className="flex items-center gap-3 min-w-0">
              <Image src={userIcon} alt="user" width={24} height={24} />
              <div className="flex flex-col gap-0.5 min-w-0">
                <span className="text-[13px] font-[600] truncate">
                  {currentUser.fullName || "کاربر دای‌تک"}
                </span>
                <span className="text-[12px] text-[#6F7285] faNum truncate">
                  {currentUser.phone || currentUser.email}
                </span>
              </div>
            </div>
            <Image src={arrow} alt="arrow" />
          </div>

          <div className="border-t border-[#E6E7EF]" />

          <button
            type="button"
            onClick={() => setActiveSection("info")}
            className={`w-full flex items-center gap-3 py-2.5 px-3 rounded-[10px] text-[13px] cursor-pointer transition-colors ${
              activeSection === "info"
                ? "bg-[#FFF3EB] text-[#F57313] font-[500]"
                : "text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313]"
            }`}
          >
            <Image src={userIcon} alt="info" width={20} height={20} />
            <span>اطلاعات کاربری</span>
          </button>

          <button
            type="button"
            onClick={() => setActiveSection("orders")}
            className={`w-full flex items-center gap-3 py-2.5 px-3 rounded-[10px] text-[13px] cursor-pointer transition-colors ${
              activeSection === "orders"
                ? "bg-[#FFF3EB] text-[#F57313] font-[500]"
                : "text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313]"
            }`}
          >
            <Image src={historyIcon} alt="orders" width={20} height={20} />
            <span>تاریخچه سفارشات</span>
          </button>

          <button
            type="button"
            onClick={() => setActiveSection("addresses")}
            className={`w-full flex items-center gap-3 py-2.5 px-3 rounded-[10px] text-[13px] cursor-pointer transition-colors ${
              activeSection === "addresses"
                ? "bg-[#FFF3EB] text-[#F57313] font-[500]"
                : "text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313]"
            }`}
          >
            <Image src={store} alt="addresses" width={20} height={20} />
            <span>آدرس‌ها</span>
          </button>

          <button
            type="button"
            onClick={() => setActiveSection("favorites")}
            className={`w-full flex items-center gap-3 py-2.5 px-3 rounded-[10px] text-[13px] cursor-pointer transition-colors ${
              activeSection === "favorites"
                ? "bg-[#FFF3EB] text-[#F57313] font-[500]"
                : "text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313]"
            }`}
          >
            <Image src={favorite} alt="favorite" width={20} height={20} />
            <span>علاقه‌مندی‌ها</span>
          </button>

          <button
            type="button"
            onClick={() => router.push("/cart")}
            className="w-full flex items-center gap-3 py-2.5 px-3 rounded-[10px] text-[13px] text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313] cursor-pointer transition-colors"
          >
            <Image src={store} alt="cart" width={20} height={20} />
            <span>سبد خرید</span>
          </button>

          <div className="border-t border-[#E6E7EF]" />

          <button
            type="button"
            onClick={handleLogout}
            disabled={logout.isPending}
            className="w-full flex items-center gap-3 py-2.5 px-3 rounded-[10px] text-[13px] text-[#6F7285] hover:bg-red-50 hover:text-red-600 cursor-pointer transition-colors"
          >
            <Image src={exit} alt="exit" width={20} height={20} />
            <span>{logout.isPending ? "در حال خروج..." : "خروج از حساب کاربری"}</span>
          </button>
        </aside>

        {/* Main Content */}
        <section className="lg:col-span-3 w-full">
          {activeSection === "favorites" ? (
            <Favorite />
          ) : activeSection === "orders" ? (
            <Orders />
          ) : activeSection === "addresses" ? (
            <Addresses user={currentUser} />
          ) : (
            <Info user={currentUser} />
          )}
        </section>
      </div>
    </div>
  );
}

export default function ProfilePage() {
  return (
    <Suspense
      fallback={
        <div className="py-24 text-center text-[#6F7285] yekanImp">
          در حال بارگذاری پروفایل...
        </div>
      }
    >
      <ProfileContent />
    </Suspense>
  );
}
