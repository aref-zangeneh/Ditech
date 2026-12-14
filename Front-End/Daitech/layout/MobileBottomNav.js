"use client";

import React from "react";
import Link from "next/link";
import { usePathname } from "next/navigation";
import { useCurrentUser } from "@/hooks/useAuth";
import { useCart } from "@/hooks/useStorefront";
import { toPersianDigits } from "@/lib/formatPrice";

export function shouldShowMobileBottomNav(pathname = "") {
  if (!pathname) return true;
  if (pathname.startsWith("/login")) return false;
  if (pathname.startsWith("/cart")) return false;
  if (pathname.startsWith("/checkout")) return false;
  if (pathname.startsWith("/payment")) return false;
  if (pathname.startsWith("/order-response")) return false;
  // Product detail pages (/store/123) have their own Sticky Mobile Buy Bar (Figma 1040:12100)
  if (/^\/store\/[^/]+/.test(pathname)) return false;
  return true;
}

/**
 * Mobile Fixed Bottom Navigation Bar matching Figma 1276:8101 (440×84, 4 tabs:
 * دسته‌بندی‌ها | صفحه اصلی | سبد خرید | ثبت‌نام یا ورود / حساب کاربری).
 */
export default function MobileBottomNav() {
  const pathname = usePathname();
  const { data: currentUser } = useCurrentUser();
  const { data: cartData } = useCart();
  const cartCount = Number(cartData?.totalItems || 0);

  if (!shouldShowMobileBottomNav(pathname)) return null;

  const isHome = pathname === "/";
  const isStore = pathname === "/store" || pathname === "/offers" || pathname === "/search";
  const isAccount = pathname?.startsWith("/profile");

  const openCategoriesDrawer = () => {
    if (typeof window !== "undefined") {
      window.dispatchEvent(new CustomEvent("daitech:open-mobile-drawer"));
    }
  };

  return (
    <nav
      dir="rtl"
      aria-label="منوی پایین موبایل"
      className="lg:hidden fixed inset-x-0 bottom-0 z-40 bg-white/96 glass-bar border-t border-[#E6E7EF] shadow-[0_-4px_20px_rgba(41,42,51,0.06)] pb-[env(safe-area-inset-bottom)] yekanImp"
    >
      <div className="grid grid-cols-4 h-[68px] max-w-[540px] mx-auto px-2">
        {/* Categories */}
        <button
          type="button"
          onClick={openCategoriesDrawer}
          className={`flex flex-col items-center justify-center gap-1 cursor-pointer transition-colors ${
            isStore ? "text-[#F57313]" : "text-[#6F7285] hover:text-[#F57313]"
          }`}
        >
          <svg
            width="22"
            height="22"
            viewBox="0 0 24 24"
            fill="none"
            aria-hidden="true"
          >
            <rect
              x="3.5"
              y="3.5"
              width="7"
              height="7"
              rx="2"
              stroke="currentColor"
              strokeWidth="1.7"
            />
            <rect
              x="13.5"
              y="3.5"
              width="7"
              height="7"
              rx="2"
              stroke="currentColor"
              strokeWidth="1.7"
            />
            <rect
              x="3.5"
              y="13.5"
              width="7"
              height="7"
              rx="2"
              stroke="currentColor"
              strokeWidth="1.7"
            />
            <rect
              x="13.5"
              y="13.5"
              width="7"
              height="7"
              rx="2"
              stroke="currentColor"
              strokeWidth="1.7"
            />
          </svg>
          <span className="text-[11px] font-[500] leading-none">
            دسته‌بندی‌ها
          </span>
        </button>

        {/* Home */}
        <Link
          href="/"
          className={`flex flex-col items-center justify-center gap-1 transition-colors ${
            isHome ? "text-[#F57313]" : "text-[#6F7285] hover:text-[#F57313]"
          }`}
        >
          <svg
            width="22"
            height="22"
            viewBox="0 0 24 24"
            fill="none"
            aria-hidden="true"
          >
            <path
              d="M3.5 10.5L12 3.5L20.5 10.5V19C20.5 19.8284 19.8284 20.5 19 20.5H5C4.17157 20.5 3.5 19.8284 3.5 19V10.5Z"
              stroke="currentColor"
              strokeWidth="1.7"
              strokeLinejoin="round"
            />
            <path
              d="M9.5 20.5V14.5H14.5V20.5"
              stroke="currentColor"
              strokeWidth="1.7"
              strokeLinejoin="round"
            />
          </svg>
          <span className="text-[11px] font-[500] leading-none">صفحه اصلی</span>
        </Link>

        {/* Cart */}
        <Link
          href="/cart"
          className="flex flex-col items-center justify-center gap-1 text-[#6F7285] hover:text-[#F57313] transition-colors"
        >
          <span className="relative inline-flex items-center justify-center">
            <svg
              width="22"
              height="22"
              viewBox="0 0 24 24"
              fill="none"
              aria-hidden="true"
            >
              <path
                d="M3 4H5.2L7.4 14.5C7.58 15.37 8.35 16 9.24 16H17.6C18.45 16 19.19 15.42 19.4 14.6L21 8H6"
                stroke="currentColor"
                strokeWidth="1.7"
                strokeLinecap="round"
                strokeLinejoin="round"
              />
              <circle cx="9.5" cy="19.5" r="1.4" fill="currentColor" />
              <circle cx="17" cy="19.5" r="1.4" fill="currentColor" />
            </svg>
            {cartCount > 0 && (
              <span className="absolute -top-1.5 -right-2.5 min-w-[17px] h-[17px] px-1 rounded-full bg-[#F57313] text-white text-[10px] font-[700] flex items-center justify-center faNum">
                {toPersianDigits(cartCount)}
              </span>
            )}
          </span>
          <span className="text-[11px] font-[500] leading-none">سبد خرید</span>
        </Link>

        {/* Account / Login */}
        <Link
          href={currentUser ? "/profile" : "/login"}
          className={`flex flex-col items-center justify-center gap-1 transition-colors ${
            isAccount ? "text-[#F57313]" : "text-[#6F7285] hover:text-[#F57313]"
          }`}
        >
          <svg
            width="22"
            height="22"
            viewBox="0 0 24 24"
            fill="none"
            aria-hidden="true"
          >
            <circle
              cx="12"
              cy="8"
              r="3.8"
              stroke="currentColor"
              strokeWidth="1.7"
            />
            <path
              d="M5 19.5C5.8 16.3 8.6 14.5 12 14.5C15.4 14.5 18.2 16.3 19 19.5"
              stroke="currentColor"
              strokeWidth="1.7"
              strokeLinecap="round"
            />
          </svg>
          <span className="text-[11px] font-[500] leading-none truncate max-w-[82px]">
            {currentUser ? "حساب کاربری" : "ورود / ثبت‌نام"}
          </span>
        </Link>
      </div>
    </nav>
  );
}
