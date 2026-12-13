"use client";
import Image from "next/image";
import Link from "next/link";
import { useRouter } from "next/navigation";
import React, { useEffect, useRef, useState } from "react";
import axiosInstance from "@/lib/axios";
import { useCurrentUser } from "@/hooks/useAuth";
import { useCart } from "@/hooks/useStorefront";
import { useCategories, flattenCategories } from "@/hooks/useCategories";
import { formatPrice } from "@/lib/formatPrice";
import logo from "../public/images/daitech_logo.png";
import login from "../public/images/icon/login.svg";
import cart from "../public/images/icon/cart.svg";
import projector from "../public/images/icon/solar_projector.svg";
import arrowDown from "../public/images/icon/arrow-down-simple.svg";
import widget2 from "../public/images/icon/widget-2-linear.svg";
import ticket from "../public/images/icon/ticket-sale.svg";
import dot from "../public/images/icon/Frame-dot.svg";
import headphones from "../public/images/icon/headphones.svg";
import { Button, OutlinedInput, TextField } from "@mui/material";
import ProductCategory from "../components/menuNavbar/productCategory";
import BrandMenu from "../components/menuNavbar/brandMenu";
import MoreMenu from "../components/menuNavbar/moreMenu";
import CartMenu from "../components/menuNavbar/cartMenu";
import ProfileMenu from "../components/menuNavbar/profileMenu";
import arrowOrange from "../public/images/icon/arrow-left-orange.svg";
import sideBar from "../public/images/icon/sideBar.svg";
import search from "../public/images/icon/search.svg";
import user from "../public/images/icon/user-icon.svg";
import daitech from "../public/images/daitech-naav.png";

const POPULAR_SEARCHES = [
  "پروژکتور خانگی",
  "پروژکتور اداری",
  "پروژکتور سینمایی",
  "اپسون",
  "4K",
  "لیزری",
];

const Navbar = () => {
  const router = useRouter();
  const { data: currentUser } = useCurrentUser();
  const { data: cartData } = useCart();
  const { data: catTree = [] } = useCategories({ topMenuOnly: true });
  const mobileCategories = flattenCategories(catTree);
  const cartCount = cartData?.totalItems || 0;
  const [activeMenu, setActiveMenu] = useState(null);
  const [focused, setFocused] = useState(false);
  const [sideBarMenu, setSideBarMenu] = useState(false);
  const [mobileSearchOpen, setMobileSearchOpen] = useState(false);

  const [searchQuery, setSearchQuery] = useState("");
  const [searchResults, setSearchResults] = useState([]);
  const [searchTotal, setSearchTotal] = useState(0);
  const [isSearching, setIsSearching] = useState(false);

  const searchBoxRef = useRef(null);
  const searchInputRef = useRef(null);

  // Close desktop search dropdown when clicking outside
  useEffect(() => {
    const handleOutsideClick = (e) => {
      if (searchBoxRef.current && !searchBoxRef.current.contains(e.target)) {
        setFocused(false);
      }
    };
    document.addEventListener("mousedown", handleOutsideClick);
    return () => document.removeEventListener("mousedown", handleOutsideClick);
  }, []);

  // Auto-focus expanded input when opening dropdown
  useEffect(() => {
    if (focused && searchInputRef.current) {
      searchInputRef.current.focus();
    }
  }, [focused]);

  // Debounced live search against /api/products
  useEffect(() => {
    if (!focused && !mobileSearchOpen) return;

    const controller = new AbortController();
    let cancelled = false;
    setIsSearching(true);
    const timer = setTimeout(async () => {
      try {
        const res = await axiosInstance.get("/products", {
          params: {
            q: searchQuery.trim() || undefined,
            page: 1,
            pageSize: 6,
          },
          signal: controller.signal,
        });
        if (!cancelled) {
          setSearchResults(res.data?.products || []);
          setSearchTotal(res.data?.pagination?.totalItems || 0);
        }
      } catch (err) {
        if (!cancelled && err?.name !== "CanceledError" && err?.code !== "ERR_CANCELED") {
          setSearchResults([]);
          setSearchTotal(0);
        }
      } finally {
        if (!cancelled) setIsSearching(false);
      }
    }, 200);

    return () => {
      cancelled = true;
      controller.abort();
      clearTimeout(timer);
    };
  }, [searchQuery, focused, mobileSearchOpen]);

  const navigateToSearch = (term) => {
    const q = (term ?? searchQuery).trim();
    setFocused(false);
    setMobileSearchOpen(false);
    if (q) {
      setSearchQuery(q);
      router.push(`/store?q=${encodeURIComponent(q)}`);
    } else {
      router.push("/store");
    }
  };

  const handleSearchKeyDown = (e) => {
    if (e.key === "Enter") {
      e.preventDefault();
      navigateToSearch(searchQuery);
    } else if (e.key === "Escape") {
      setFocused(false);
      setMobileSearchOpen(false);
    }
  };

  return (
    <>
      <div
        className="relative lg:block hidden border-b border-[#E6E7EF]/70 bg-white z-40"
        onMouseLeave={() => setActiveMenu(null)}
      >
        <nav className="relative max-w-[1340px] flex flex-col gap-[10px] mx-auto px-4 pt-5 pb-1">
          <div className="flex items-center justify-between gap-6 w-full">
            <div className="flex gap-[24px] items-center relative flex-1 min-w-0">
              <Link href="/" className="shrink-0">
                <Image src={logo} alt="logo" width={175} height={38} />
              </Link>
              <div ref={searchBoxRef} className="relative flex-1 max-w-[560px]">
                {!focused && (
                  <OutlinedInput
                    value={searchQuery}
                    onChange={(e) => setSearchQuery(e.target.value)}
                    onFocus={() => setFocused(true)}
                    onKeyDown={handleSearchKeyDown}
                    placeholder="جستجو در نام، برند، کد کالا، رنگ یا مشخصات فنی..."
                    sx={{
                      fontFamily: "Yekan Bakh",
                      fontSize: "13px",
                      borderRadius: "10px",
                      backgroundColor: "#F1F1FB",
                      color: "#292A33",
                      width: "100%",
                      height: "44px",
                      "& .MuiOutlinedInput-notchedOutline": {
                        borderColor: "#F1F1FB",
                      },
                      "&:hover .MuiOutlinedInput-notchedOutline": {
                        borderColor: "#E6E7EF",
                      },
                      "&.Mui-focused .MuiOutlinedInput-notchedOutline": {
                        borderColor: "#F57313",
                      },
                    }}
                  />
                )}

                {focused && (
                  <div>
                    <div className="flex flex-col gap-[10px] absolute top-[-20px] left-0 right-0 bg-white border border-[#E6E7EF] rounded-[16px] shadow-lg px-6 py-4 z-50">
                      <div className="flex items-center gap-2">
                        <TextField
                          inputRef={searchInputRef}
                          variant="standard"
                          value={searchQuery}
                          onChange={(e) => setSearchQuery(e.target.value)}
                          onKeyDown={handleSearchKeyDown}
                          placeholder="جستجو در نام، برند، کد کالا، رنگ یا مشخصات فنی..."
                          InputProps={{
                            disableUnderline: true,
                            sx: {
                              fontFamily: "Yekan Bakh",
                              fontSize: "13px",
                              backgroundColor: "#FFFFFF",
                              borderRadius: "10px",
                              color: "#292A33",
                              height: "32px",
                            },
                          }}
                          sx={{
                            width: "100%",
                          }}
                        />
                        {searchQuery && (
                          <button
                            type="button"
                            onClick={() => {
                              setSearchQuery("");
                              searchInputRef.current?.focus();
                            }}
                            className="text-xs text-[#6F7285] hover:text-[#F57313] px-2 py-1 cursor-pointer"
                            title="پاک کردن"
                          >
                            ✕
                          </button>
                        )}
                      </div>

                      <div className="border-t border-[#E6E7EF] w-full" />

                      <div className="flex justify-between items-center">
                        <p className="text-[13px] text-[#6F7285] font-[400]">
                          جستجوهای پرطرفدار
                        </p>
                        <button
                          type="button"
                          onClick={() => navigateToSearch(searchQuery)}
                          className="flex gap-[7px] justify-end items-center cursor-pointer hover:opacity-80"
                        >
                          <span className="text-[13px] text-[#F57313] font-[500]">
                            {searchQuery.trim()
                              ? isSearching
                                ? "در حال جستجو..."
                                : `مشاهده همه نتایج (${Number(searchTotal).toLocaleString("fa-IR")})`
                              : "مشاهده فروشگاه"}
                          </span>
                          <Image src={arrowOrange} alt="arrowOrange" />
                        </button>
                      </div>

                      <div className="flex flex-wrap gap-2 py-[6px]">
                        {POPULAR_SEARCHES.map((item, index) => (
                          <button
                            key={index}
                            type="button"
                            onClick={() => navigateToSearch(item)}
                            className="px-3 py-1 bg-[#F1F1FB] hover:bg-[#FFF3EB] hover:text-[#F57313] rounded-full text-[12px] font-[400] text-[#6F7285] cursor-pointer transition-colors"
                          >
                            {item}
                          </button>
                        ))}
                      </div>

                      <div className="border-t border-[#E6E7EF] w-full" />

                      <div className="flex flex-col gap-2 w-full">
                        <span className="text-[13px] text-[#6F7285] font-[400] text-right">
                          {searchQuery.trim() ? "محصولات مرتبط" : "محصولات پیشنهادی"}
                        </span>

                        {isSearching ? (
                          <div className="py-4 text-center text-[12px] text-[#6F7285]">
                            در حال جستجو...
                          </div>
                        ) : searchResults.length === 0 ? (
                          <div className="py-4 text-center text-[12px] text-[#6F7285]">
                            محصولی با عبارت «{searchQuery}» یافت نشد.
                          </div>
                        ) : (
                          <div className="flex flex-col divide-y divide-[#F1F1FB] max-h-[280px] overflow-y-auto">
                            {searchResults.map((p) => {
                              const price = Number(p.effectivePrice || p.off || p.price || 0);
                              return (
                                <Link
                                  key={p.id}
                                  href={`/store/${p.id}`}
                                  onClick={() => setFocused(false)}
                                  className="flex items-center justify-between gap-3 py-2 px-2 rounded-[10px] hover:bg-[#F9F9FD] transition-colors"
                                >
                                  <div className="flex items-center gap-3 min-w-0">
                                    <img
                                      src={p.image || "/images/blog1.png"}
                                      alt={p.title}
                                      className="w-11 h-11 rounded-[8px] object-contain bg-[#F1F1FB] p-1 shrink-0"
                                    />
                                    <div className="min-w-0 text-right">
                                      <p className="text-[13px] text-[#292A33] font-[500] truncate">
                                        {p.title}
                                      </p>
                                      <p className="text-[11px] text-[#6F7285] truncate">
                                        {p.brand} • {p.category}
                                      </p>
                                    </div>
                                  </div>
                                  <span className="text-[12px] font-[600] text-[#F57313] whitespace-nowrap faNum shrink-0">
                                    {price > 0 ? `${formatPrice(price)} تومان` : "تماس بگیرید"}
                                  </span>
                                </Link>
                              );
                            })}
                          </div>
                        )}
                      </div>
                    </div>
                  </div>
                )}
              </div>
            </div>
            <div className="flex gap-3 items-center justify-end shrink-0">
              <div
                className="relative"
                onMouseEnter={() => setActiveMenu("cart")}
                onMouseLeave={() => setActiveMenu(null)}
              >
                <Link
                  href="/cart"
                  className="relative inline-flex text-[#292A33] border-[1px] border-solid hover:bg-[#F1F1FB] border-[#E6E7EF] py-[10px] px-[12px] rounded-[10px] cursor-pointer"
                >
                  <Image src={cart} alt="cart" />
                  {cartCount > 0 && (
                    <span className="absolute -top-2 -right-2 min-w-[20px] h-[20px] px-1 rounded-full bg-[#F57313] text-white text-[11px] font-[700] flex items-center justify-center faNum">
                      {cartCount}
                    </span>
                  )}
                </Link>
                {activeMenu === "cart" && (
                  <div className="absolute top-full left-0 pt-2 z-50">
                    <CartMenu setCartHover={(v) => setActiveMenu(v ? "cart" : null)} />
                  </div>
                )}
              </div>
              {currentUser ? (
                <div
                  className="relative"
                  onMouseEnter={() => setActiveMenu("profile")}
                  onMouseLeave={() => setActiveMenu(null)}
                >
                  <Link href="/profile">
                    <Button
                      variant="outlined"
                      startIcon={<Image src={user} alt="user" width={16} height={16} className="ml-2" />}
                      sx={{
                        color: "#F57313",
                        fontFamily: "Yekan Bakh",
                        border: "1px solid #F57313",
                        backgroundColor: "#FFF3EB",
                        padding: "10px 14px",
                        borderRadius: "10px",
                        whiteSpace: "nowrap",
                        "&:hover": {
                          border: "1px solid #F57313",
                          backgroundColor: "#FFE6D5",
                        },
                      }}
                    >
                      {currentUser.fullName || currentUser.phone || currentUser.email || "پروفایل من"}
                    </Button>
                  </Link>
                  {activeMenu === "profile" && (
                    <div className="absolute top-full left-0 pt-2 z-50">
                      <ProfileMenu
                        setProfileHover={(v) => setActiveMenu(v ? "profile" : null)}
                        user={currentUser}
                      />
                    </div>
                  )}
                </div>
              ) : (
                <Link href="/login">
                  <Button
                    variant="outlined"
                    startIcon={<Image src={login} alt="login" className="ml-2" />}
                    sx={{
                      color: "#292A33",
                      fontFamily: "Yekan Bakh",
                      border: "1px solid #E6E7EF",
                      padding: "10px 12px",
                      borderRadius: "10px",
                      whiteSpace: "nowrap",
                    }}
                  >
                    ورود یا ثبت‌نام
                  </Button>
                </Link>
              )}
            </div>
          </div>
          <div className="flex justify-between items-center gap-4 w-full">
            <div className="flex items-center gap-[22px] whitespace-nowrap">
              <Link
                href="/store"
                className={`flex items-center gap-[7px] py-[12px] cursor-pointer transition-colors ${
                  activeMenu === "category" ? "text-[#F57313]" : "text-[#292A33] hover:text-[#F57313]"
                }`}
                onMouseEnter={() => setActiveMenu("category")}
              >
                <Image src={projector} alt="projector" width={24} height={24} />
                <span className="text-[13px] font-[500]">
                  دسته‌بندی محصولات
                </span>
                <Image src={arrowDown} alt="arrowDown" />
              </Link>
              <span className="border-solid border-r-[2px] h-[14px] border-[#E6E7EF]" />
              <div
                className="relative"
                onMouseEnter={() => setActiveMenu("brand")}
                onMouseLeave={() => setActiveMenu(null)}
              >
                <Link
                  href="/brands"
                  className={`flex items-center gap-[5px] py-[12px] cursor-pointer transition-colors ${
                    activeMenu === "brand" ? "text-[#F57313]" : "text-[#292A33] hover:text-[#F57313]"
                  }`}
                >
                  <Image src={widget2} alt="widget2" width={24} height={24} />
                  <span className="text-[13px] font-[400]">
                    برندها
                  </span>
                  <Image src={arrowDown} alt="arrowDown" />
                </Link>
                {activeMenu === "brand" && (
                  <div className="absolute top-full right-0 pt-0 z-50">
                    <BrandMenu setBrandHover={(v) => setActiveMenu(v ? "brand" : null)} />
                  </div>
                )}
              </div>
              <Link
                href="/store?discounted=true"
                onMouseEnter={() => setActiveMenu(null)}
                className="flex items-center gap-[5px] py-[12px] cursor-pointer text-[#292A33] hover:text-[#F57313] transition-colors"
              >
                <Image src={ticket} alt="ticket" width={24} height={24} />
                <span className="text-[13px] font-[400]">
                  تخفیف‌های شگفت‌انگیز
                </span>
              </Link>
              <Link
                href="/aboutUs"
                onMouseEnter={() => setActiveMenu(null)}
                className="flex items-center gap-[5px] py-[12px] cursor-pointer text-[#292A33] hover:text-[#F57313] transition-colors"
              >
                <span className="text-[13px] font-[400]">
                  گارانتی محصولات
                </span>
              </Link>
              <Link
                href="/page/CorporateSales"
                onMouseEnter={() => setActiveMenu(null)}
                className="flex items-center gap-[5px] py-[12px] cursor-pointer text-[#292A33] hover:text-[#F57313] transition-colors"
              >
                <span className="text-[13px] font-[400]">
                  خرید سازمانی
                </span>
              </Link>
              <Link
                href="/store?category=%D8%A8%D8%B1%D8%AF%20%D9%87%D9%88%D8%B4%D9%85%D9%86%D8%AF"
                onMouseEnter={() => setActiveMenu(null)}
                className="flex items-center gap-[5px] py-[12px] cursor-pointer text-[#292A33] hover:text-[#F57313] transition-colors"
              >
                <span className="text-[13px] font-[400]">
                  برد هوشمند
                </span>
              </Link>
              <div
                className="relative"
                onMouseEnter={() => setActiveMenu("more")}
                onMouseLeave={() => setActiveMenu(null)}
              >
                <div
                  className={`flex items-center gap-[7px] py-[12px] cursor-pointer transition-colors ${
                    activeMenu === "more" ? "text-[#F57313]" : "text-[#292A33] hover:text-[#F57313]"
                  }`}
                >
                  <Image src={dot} alt="dot" />
                  <span className="text-[13px] font-[400]">
                    سایر
                  </span>
                  <Image src={arrowDown} alt="arrowDown" />
                </div>
                {activeMenu === "more" && (
                  <div className="absolute top-full right-0 pt-0 z-50">
                    <MoreMenu setMoreHover={(v) => setActiveMenu(v ? "more" : null)} />
                  </div>
                )}
              </div>
            </div>
            <div
              className="flex gap-[5px] justify-center items-center"
              onMouseEnter={() => setActiveMenu(null)}
            >
              <span className="text-[13px] font-[400] text-[#292A33]">
                پشتیبانی و مشاوره خرید
              </span>
              <a
                href="tel:02191314014"
                className="bg-[#FFF3EB] hover:bg-[#FFE6D5] transition-colors text-nowrap flex items-center justify-center gap-[5px] py-[6px] px-[11px] rounded-[130px]"
              >
                <span dir="ltr" className="font-[600] text-[13px] text-center text-[#F57313]">
                  ۰۲۱-۹۱۳۱۴۰۱۴
                </span>
                <Image
                  src={headphones}
                  alt="headphones"
                  width={24}
                  height={24}
                />
              </a>
            </div>
          </div>

          {/* Full-width Category Mega Menu anchored directly under nav */}
          {activeMenu === "category" && (
            <div className="absolute top-full inset-x-0 px-4 z-50">
              <ProductCategory setIsHovered={(v) => setActiveMenu(v ? "category" : null)} />
            </div>
          )}
        </nav>
      </div>
      <div className="lg:hidden flex flex-col p-4 w-full gap-3">
        <div className="flex justify-between items-center gap-4 w-full">
          <div className="flex gap-[10px]">
            <button
              type="button"
              className="border-[#E6E7EF] border-solid border-[1px] rounded-[10px] p-[10px] cursor-pointer"
              onClick={() => setSideBarMenu((v) => !v)}
            >
              <Image src={sideBar} alt="sideBar" width={24} height={24} />
            </button>
            <button
              type="button"
              onClick={() => setMobileSearchOpen((v) => !v)}
              className="border-[#E6E7EF] border-solid border-[1px] rounded-[10px] p-[10px] cursor-pointer"
              aria-label="جستجو"
            >
              <Image src={search} alt="search" width={24} height={24} />
            </button>
          </div>
          <Link href="/">
            <Image src={daitech} alt="daitech" width={140} height={35} />
          </Link>
          <div className="flex gap-[10px]">
            <Link
              href="/cart"
              className="relative border-[#E6E7EF] border-solid border-[1px] rounded-[10px] p-[10px]"
              aria-label="سبد خرید"
            >
              <Image src={cart} alt="cart" width={24} height={24} />
              {cartCount > 0 && (
                <span className="absolute -top-2 -right-2 min-w-[18px] h-[18px] px-1 rounded-full bg-[#F57313] text-white text-[10px] font-[700] flex items-center justify-center faNum">
                  {cartCount}
                </span>
              )}
            </Link>
            <Link
              href={currentUser ? "/profile" : "/login"}
              className="border-[#E6E7EF] border-solid border-[1px] rounded-[10px] py-[10px] px-[14px]"
              aria-label={currentUser ? "پروفایل کاربری" : "ورود یا ثبت‌نام"}
            >
              <Image src={user} alt="user" width={14} height={14} />
            </Link>
          </div>
        </div>

        {mobileSearchOpen && (
          <div className="bg-white border border-[#E6E7EF] rounded-[14px] p-3 space-y-3 shadow-sm">
            <div className="flex items-center gap-2">
              <input
                type="text"
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                onKeyDown={handleSearchKeyDown}
                placeholder="جستجو در محصولات..."
                className="flex-1 bg-[#F1F1FB] rounded-[10px] px-3 py-2 text-[13px] text-[#292A33] focus:outline-none"
                autoFocus
              />
              <button
                type="button"
                onClick={() => navigateToSearch(searchQuery)}
                className="bg-[#F57313] text-white rounded-[10px] px-3 py-2 text-[12px] font-[500] cursor-pointer"
              >
                جستجو
              </button>
            </div>
            {searchQuery.trim() && (
              <div className="flex flex-col divide-y divide-[#F1F1FB]">
                {isSearching ? (
                  <p className="text-[12px] text-[#6F7285] text-center py-2">در حال جستجو...</p>
                ) : searchResults.length === 0 ? (
                  <p className="text-[12px] text-[#6F7285] text-center py-2">محصولی یافت نشد.</p>
                ) : (
                  searchResults.slice(0, 4).map((p) => (
                    <Link
                      key={p.id}
                      href={`/store/${p.id}`}
                      onClick={() => setMobileSearchOpen(false)}
                      className="flex items-center justify-between py-2 text-[12px]"
                    >
                      <span className="text-[#292A33] truncate">{p.title}</span>
                      <span className="text-[#F57313] font-[600] faNum shrink-0 mr-2">
                        {Number(p.effectivePrice || p.price || 0) > 0
                          ? `${formatPrice(p.effectivePrice || p.price)} تومان`
                          : "تماس بگیرید"}
                      </span>
                    </Link>
                  ))
                )}
              </div>
            )}
          </div>
        )}
        {sideBarMenu && (
          <div className="fixed inset-0 z-50 flex yekanImp">
            <div
              className="fixed inset-0 bg-black/40"
              onClick={() => setSideBarMenu(false)}
            />
            <div className="relative z-10 w-[300px] max-w-[85vw] bg-white h-full overflow-y-auto p-5 flex flex-col gap-4 shadow-xl">
              <div className="flex items-center justify-between border-b border-[#E6E7EF] pb-3">
                <Link href="/" onClick={() => setSideBarMenu(false)}>
                  <Image src={daitech} alt="daitech" width={120} height={30} />
                </Link>
                <button
                  type="button"
                  onClick={() => setSideBarMenu(false)}
                  className="w-8 h-8 rounded-[8px] bg-[#F1F1FB] text-[#292A33] text-sm cursor-pointer"
                  aria-label="بستن منو"
                >
                  ✕
                </button>
              </div>

              <div className="flex flex-col gap-1 text-[13px]">
                <Link
                  href="/store"
                  onClick={() => setSideBarMenu(false)}
                  className="py-2.5 px-3 rounded-[10px] text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313] font-[500]"
                >
                  فروشگاه محصولات
                </Link>
                <Link
                  href="/brands"
                  onClick={() => setSideBarMenu(false)}
                  className="py-2.5 px-3 rounded-[10px] text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313]"
                >
                  برندها
                </Link>
                <Link
                  href="/store?discounted=true"
                  onClick={() => setSideBarMenu(false)}
                  className="py-2.5 px-3 rounded-[10px] text-[#F57313] bg-[#FFF3EB]/70 font-[500]"
                >
                  تخفیف‌های شگفت‌انگیز
                </Link>
                <Link
                  href={currentUser ? "/profile" : "/login"}
                  onClick={() => setSideBarMenu(false)}
                  className="py-2.5 px-3 rounded-[10px] text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313]"
                >
                  {currentUser
                    ? `حساب کاربری (${currentUser.fullName || currentUser.phone})`
                    : "ورود یا ثبت‌نام"}
                </Link>
                <Link
                  href="/cart"
                  onClick={() => setSideBarMenu(false)}
                  className="py-2.5 px-3 rounded-[10px] text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313] flex items-center justify-between"
                >
                  <span>سبد خرید</span>
                  {cartCount > 0 && (
                    <span className="bg-[#F57313] text-white text-[11px] px-2 py-0.5 rounded-full faNum">
                      {cartCount}
                    </span>
                  )}
                </Link>
              </div>

              {mobileCategories.length > 0 && (
                <div className="border-t border-[#E6E7EF] pt-3 space-y-1.5">
                  <p className="text-[12px] font-[600] text-[#6F7285] px-3">
                    دسته‌بندی محصولات
                  </p>
                  <div className="flex flex-col gap-0.5 text-[13px]">
                    {mobileCategories.map((cat) => (
                      <Link
                        key={cat.id}
                        href={`/store?category=${encodeURIComponent(cat.name)}`}
                        onClick={() => setSideBarMenu(false)}
                        className="py-2 px-3 rounded-[8px] text-[#292A33] hover:bg-[#F1F1FB] hover:text-[#F57313]"
                      >
                        {cat.name}
                      </Link>
                    ))}
                  </div>
                </div>
              )}

              <div className="mt-auto border-t border-[#E6E7EF] pt-3 flex items-center justify-between text-[12px] text-[#6F7285]">
                <span>پشتیبانی خرید:</span>
                <span className="text-[#F57313] font-[600] faNum">۰۲۱-۹۱۳۱۴۰۱۴</span>
              </div>
            </div>
          </div>
        )}
      </div>
    </>
  );
};

export default Navbar;
