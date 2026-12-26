"use client";
import Image from "next/image";
import Link from "next/link";
import { useRouter } from "next/navigation";
import React, { useEffect, useRef, useState } from "react";
import { useCurrentUser } from "@/hooks/useAuth";
import { useCart } from "@/hooks/useStorefront";
import { useCategories, flattenCategories } from "@/hooks/useCategories";
import { useBrands } from "@/hooks/useBrands";
import { useSearchSuggestions } from "@/hooks/useCompareAndSearch";
import { formatPrice, toPersianDigits } from "@/lib/formatPrice";
import logo from "../public/images/daitech_logo.png";
import login from "../public/images/icon/login.svg";
import cart from "../public/images/icon/cart.svg";
import arrowDown from "../public/images/icon/arrow-down-simple.svg";
import widget2 from "../public/images/icon/widget-2-linear.svg";
import ticket from "../public/images/icon/ticket-sale.svg";
import dot from "../public/images/icon/Frame-dot.svg";
import headphones from "../public/images/icon/headphones.svg";
import { Button } from "@mui/material";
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

const FALLBACK_POPULAR_SEARCHES = [
  "پروژکتور خانگی",
  "پروژکتور اداری",
  "پروژکتور سینمایی",
  "اپسون",
  "پاناسونیک",
  "4K",
];

const MOBILE_MORE_LINKS = [
  { title: "مقایسه محصولات", href: "/compare" },
  { title: "درخواست محصول ناموجود", href: "/product-request" },
  { title: "بلاگ دای‌تک", href: "/blog" },
  { title: "درباره ما", href: "/aboutUs" },
  { title: "تماس با ما", href: "/contact" },
  { title: "سوالات متداول", href: "/page/Faq" },
  { title: "قوانین و مقررات", href: "/rules" },
];

const FALLBACK_PRODUCT_IMG = "/images/portable-projector.png";

function MagnifierIcon({ className = "w-[20px] h-[20px] text-[#6F7285]" }) {
  return (
    <svg
      viewBox="0 0 24 24"
      fill="none"
      className={`shrink-0 ${className}`}
      aria-hidden="true"
    >
      <circle cx="11" cy="11" r="7" stroke="currentColor" strokeWidth="1.8" />
      <path
        d="M16.5 16.5L21 21"
        stroke="currentColor"
        strokeWidth="1.8"
        strokeLinecap="round"
      />
    </svg>
  );
}

function CloseSvg({ size = 20 }) {
  return (
    <svg
      width={size}
      height={size}
      viewBox="0 0 24 24"
      fill="none"
      className="shrink-0"
      aria-hidden="true"
    >
      <path
        d="M6 6L18 18M18 6L6 18"
        stroke="currentColor"
        strokeWidth="1.8"
        strokeLinecap="round"
      />
    </svg>
  );
}

function ProjectorIconSvg({ size = 24 }) {
  return (
    <svg
      width={size}
      height={size}
      viewBox="0 0 25 25"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      className="shrink-0"
      aria-hidden="true"
    >
      <path
        d="M18.0859 6.517C19.6389 6.564 20.5659 6.737 21.2069 7.379C22.0859 8.257 22.0859 9.672 22.0859 12.5C22.0859 15.328 22.0859 16.743 21.2069 17.621C20.3289 18.5 18.9139 18.5 16.0859 18.5H8.08594C5.25794 18.5 3.84294 18.5 2.96494 17.621C2.08594 16.743 2.08594 15.328 2.08594 12.5C2.08594 9.672 2.08594 8.257 2.96494 7.379C3.84294 6.5 5.25794 6.5 8.08594 6.5H10.0859"
        stroke="currentColor"
        strokeWidth="1.5"
      />
      <path
        d="M18.4169 20.835C18.4578 20.9281 18.5172 21.0118 18.5914 21.0812C18.6656 21.1506 18.7532 21.2041 18.8488 21.2386C18.9444 21.2731 19.046 21.2879 19.1474 21.2819C19.2488 21.276 19.348 21.2495 19.4389 21.204C19.5298 21.1586 19.6105 21.0951 19.6761 21.0176C19.7417 20.94 19.7909 20.8499 19.8206 20.7527C19.8504 20.6555 19.8601 20.5533 19.8491 20.4523C19.8381 20.3513 19.8068 20.2536 19.7569 20.165L18.4169 20.835ZM17.4169 18.835L18.4169 20.835L19.7569 20.165L18.7569 18.165L17.4169 18.835ZM5.7569 20.835C5.716 20.9281 5.65663 21.0118 5.58239 21.0812C5.50815 21.1506 5.42058 21.2041 5.32501 21.2386C5.22943 21.2731 5.12784 21.2879 5.0264 21.2819C4.92496 21.276 4.82579 21.2495 4.7349 21.204C4.64402 21.1586 4.56331 21.0951 4.49769 21.0176C4.43207 20.94 4.38289 20.8499 4.35315 20.7527C4.32341 20.6555 4.31373 20.5533 4.32469 20.4523C4.33564 20.3513 4.36701 20.2536 4.4169 20.165L5.7569 20.835ZM6.7569 18.835L5.7569 20.835L4.4169 20.165L5.4169 18.165L6.7569 18.835Z"
        fill="currentColor"
      />
      <path
        d="M14.0859 14.5C16.8474 14.5 19.0859 12.2614 19.0859 9.5C19.0859 6.73858 16.8474 4.5 14.0859 4.5C11.3245 4.5 9.08594 6.73858 9.08594 9.5C9.08594 12.2614 11.3245 14.5 14.0859 14.5Z"
        stroke="currentColor"
        strokeWidth="1.5"
      />
      <path
        d="M12.0859 9.5C12.0859 9.89556 12.2032 10.2822 12.423 10.6111C12.6428 10.94 12.9551 11.1964 13.3206 11.3478C13.686 11.4991 14.0882 11.5387 14.4761 11.4616C14.8641 11.3844 15.2204 11.1939 15.5002 10.9142C15.7799 10.6345 15.9703 10.2781 16.0475 9.89018C16.1247 9.50222 16.0851 9.10009 15.9337 8.73463C15.7823 8.36918 15.526 8.05682 15.1971 7.83706C14.8682 7.6173 14.4815 7.5 14.0859 7.5"
        stroke="currentColor"
        strokeWidth="1.5"
        strokeLinecap="round"
      />
      <path
        d="M5.58594 10V11.5"
        stroke="currentColor"
        strokeWidth="1.5"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function NavArrowDownSvg() {
  return (
    <svg
      width="13"
      height="25"
      viewBox="0 0 13 25"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      className="shrink-0"
      aria-hidden="true"
    >
      <path
        d="M10.0685 10.793L6.086 14.2065L2.10352 10.793"
        stroke="currentColor"
        strokeWidth="1.5"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function ChevronDownSvg({ rotated = false }) {
  return (
    <svg
      width="16"
      height="16"
      viewBox="0 0 24 24"
      fill="none"
      className={`shrink-0 transition-transform duration-200 ${
        rotated ? "rotate-180 text-[#F57313]" : "text-[#6F7285]"
      }`}
      aria-hidden="true"
    >
      <path
        d="M6 9L12 15L18 9"
        stroke="currentColor"
        strokeWidth="1.8"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

const Navbar = () => {
  const router = useRouter();
  const { data: currentUser } = useCurrentUser();
  const { data: cartData } = useCart();
  const { data: catTree = [] } = useCategories({ topMenuOnly: true });
  const { data: brands = [] } = useBrands();
  const mobileCategories = flattenCategories(catTree);
  const cartCount = cartData?.totalItems || 0;

  const [activeMenu, setActiveMenu] = useState(null);
  const [focused, setFocused] = useState(false);
  const [sideBarMenu, setSideBarMenu] = useState(false);
  const [mobileSearchOpen, setMobileSearchOpen] = useState(false);
  const [drawerSection, setDrawerSection] = useState("categories");

  const [searchQuery, setSearchQuery] = useState("");
  const [debouncedQuery, setDebouncedQuery] = useState("");
  const [headerVisible, setHeaderVisible] = useState(true);
  const [isScrolled, setIsScrolled] = useState(false);

  const searchBoxRef = useRef(null);
  const searchInputRef = useRef(null);
  const mobileSearchInputRef = useRef(null);
  const lastScrollYRef = useRef(0);

  // Smart sticky header: hide on scroll down past header, reveal immediately on scroll up from anywhere
  useEffect(() => {
    if (typeof window === "undefined") return;
    lastScrollYRef.current = Math.max(0, window.scrollY || 0);

    const handleScroll = () => {
      const currentY = Math.max(0, window.scrollY || 0);
      const delta = currentY - lastScrollYRef.current;

      setIsScrolled(currentY > 12);

      if (currentY <= 120) {
        setHeaderVisible(true);
        lastScrollYRef.current = currentY;
        return;
      }

      if (delta > 6) {
        setHeaderVisible(false);
        setFocused(false);
        setActiveMenu(null);
        lastScrollYRef.current = currentY;
      } else if (delta < -4) {
        setHeaderVisible(true);
        lastScrollYRef.current = currentY;
      }
    };

    window.addEventListener("scroll", handleScroll, { passive: true });
    return () => window.removeEventListener("scroll", handleScroll);
  }, []);

  const shouldShowHeader =
    headerVisible || focused || Boolean(activeMenu) || sideBarMenu || mobileSearchOpen;

  // Debounce search query for live suggestions API
  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedQuery(searchQuery.trim());
    }, 180);
    return () => clearTimeout(timer);
  }, [searchQuery]);

  const {
    data: suggestions,
    isLoading: isSuggestionsLoading,
    isFetching: isSuggestionsFetching,
  } = useSearchSuggestions(debouncedQuery, focused || mobileSearchOpen);

  const popularSearches =
    Array.isArray(suggestions?.popularSearches) &&
    suggestions.popularSearches.length > 0
      ? suggestions.popularSearches
      : FALLBACK_POPULAR_SEARCHES;
  const matchedCategories = Array.isArray(suggestions?.categories)
    ? suggestions.categories
    : [];
  const matchedBrands = Array.isArray(suggestions?.brands)
    ? suggestions.brands
    : [];
  const matchedProducts = Array.isArray(suggestions?.products)
    ? suggestions.products
    : [];
  const searchTotal = Number(suggestions?.totalProducts || 0);
  const isSearching =
    Boolean(debouncedQuery) && (isSuggestionsLoading || isSuggestionsFetching);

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

  // Auto-focus expanded input when opening desktop dropdown or mobile search overlay
  useEffect(() => {
    if (focused && searchInputRef.current) {
      searchInputRef.current.focus();
    }
  }, [focused]);

  useEffect(() => {
    if (mobileSearchOpen && mobileSearchInputRef.current) {
      mobileSearchInputRef.current.focus();
    }
  }, [mobileSearchOpen]);

  // Lock background scroll when mobile search overlay or mobile drawer is open
  useEffect(() => {
    if (typeof document === "undefined") return;
    if (sideBarMenu || mobileSearchOpen) {
      const prev = document.body.style.overflow;
      document.body.style.overflow = "hidden";
      return () => {
        document.body.style.overflow = prev;
      };
    }
  }, [sideBarMenu, mobileSearchOpen]);

  // Listen for MobileBottomNav "categories" trigger
  useEffect(() => {
    const openDrawerHandler = () => {
      setDrawerSection("categories");
      setSideBarMenu(true);
    };
    window.addEventListener("daitech:open-mobile-drawer", openDrawerHandler);
    return () =>
      window.removeEventListener("daitech:open-mobile-drawer", openDrawerHandler);
  }, []);

  const navigateToSearch = (term) => {
    const q = (term ?? searchQuery).trim();
    setFocused(false);
    setMobileSearchOpen(false);
    if (q) {
      setSearchQuery(q);
      router.push(`/search?q=${encodeURIComponent(q)}`);
    } else {
      router.push("/search");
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

  const renderProductPriceOrStatus = (p) => {
    const status =
      p.availabilityStatus ||
      (p.availableForPreOrder
        ? "coming_soon"
        : p.isOutOfStock
        ? "out_of_stock"
        : "in_stock");

    if (status === "sourcing") {
      return (
        <span className="text-[11px] font-[500] text-[#F57313] whitespace-nowrap shrink-0">
          {p.availabilityLabel || "درحال تامین"}
        </span>
      );
    }
    if (status === "coming_soon") {
      return (
        <span className="text-[11px] font-[500] text-[#F57313] whitespace-nowrap shrink-0">
          {p.availabilityLabel || "به‌زودی"}
        </span>
      );
    }
    if (status === "out_of_stock") {
      return (
        <span className="text-[11px] font-[500] text-[#6F7285] whitespace-nowrap shrink-0">
          {p.availabilityLabel || "ناموجود"}
        </span>
      );
    }
    const effective = Number(p.effectivePrice || p.off || p.price || 0);
    return (
      <span className="text-[12px] font-[600] text-[#F57313] whitespace-nowrap faNum shrink-0">
        {effective > 0 ? `${formatPrice(effective)} تومان` : "تماس بگیرید"}
      </span>
    );
  };

  const renderSearchBody = ({ onClose, maxProductsHeight = "max-h-[260px]" }) => {
    const trimmed = searchQuery.trim();

    if (!trimmed) {
      // Figma Idle State (Desktop 732:7645 / Mobile 1118:7684)
      return (
        <div className="space-y-3">
          <div className="flex items-center justify-between gap-2">
            <p className="text-[12px] text-[#6F7285] font-[500]">
              جستجوهای پرطرفدار
            </p>
            <Link
              href="/store"
              onClick={onClose}
              className="inline-flex items-center gap-1.5 text-[12px] text-[#F57313] font-[500] hover:opacity-80"
            >
              <span>مشاهده فروشگاه</span>
              <Image src={arrowOrange} alt="" width={6} height={10} />
            </Link>
          </div>
          <div className="flex flex-wrap gap-2">
            {popularSearches.map((item) => (
              <button
                key={item}
                type="button"
                onClick={() => navigateToSearch(item)}
                className="h-[32px] px-3 rounded-[10px] bg-[#F1F1FB] hover:bg-[#FFF3EB] hover:text-[#F57313] text-[12px] font-[400] text-[#292A33] cursor-pointer transition-colors"
              >
                {item}
              </button>
            ))}
          </div>
        </div>
      );
    }

    // Figma Typing State (Desktop 732:7942 / Mobile 1118:7326)
    return (
      <div className="space-y-3.5">
        {/* Top Row: جستجو برای ... | مشاهده نتایج ← */}
        <div className="flex items-center justify-between gap-3">
          <div className="flex items-center gap-1.5 min-w-0 text-right">
            <span className="text-[12px] text-[#6F7285] shrink-0">
              جستجو برای
            </span>
            <span className="text-[13px] font-[600] text-[#292A33] truncate">
              «{trimmed}»
            </span>
          </div>
          <button
            type="button"
            onClick={() => navigateToSearch(trimmed)}
            className="inline-flex items-center gap-1.5 text-[12px] sm:text-[13px] font-[500] text-[#F57313] hover:opacity-80 shrink-0 cursor-pointer"
          >
            <span>
              {isSearching
                ? "در حال جستجو..."
                : searchTotal > 0
                ? `مشاهده نتایج (${toPersianDigits(searchTotal)})`
                : "مشاهده نتایج"}
            </span>
            <Image src={arrowOrange} alt="" width={6} height={10} />
          </button>
        </div>

        {/* Matched Categories & Brands Pills (Figma Frame 829) */}
        {(matchedCategories.length > 0 || matchedBrands.length > 0) && (
          <>
            <div className="border-t border-[#E6E7EF] w-full" />
            <div className="space-y-2.5">
              <p className="text-[12px] text-[#6F7285] font-[500]">
                دسته‌بندی‌ها
              </p>
              <div className="flex flex-wrap gap-2">
                {matchedCategories.map((cat) => (
                  <Link
                    key={`cat-${cat.id || cat.name}`}
                    href={`/store?category=${encodeURIComponent(cat.name)}`}
                    onClick={onClose}
                    className="h-[32px] px-3 rounded-[10px] bg-[#F1F1FB] hover:bg-[#FFF3EB] hover:text-[#F57313] text-[12px] text-[#292A33] inline-flex items-center transition-colors"
                  >
                    {cat.name}
                  </Link>
                ))}
                {matchedBrands.map((brand) => (
                  <Link
                    key={`brand-${brand.id || brand.name}`}
                    href={`/store?brand=${encodeURIComponent(brand.name)}`}
                    onClick={onClose}
                    className="h-[32px] px-3 rounded-[10px] bg-[#FFF3EB]/75 hover:bg-[#FFF3EB] text-[12px] text-[#F57313] inline-flex items-center transition-colors"
                  >
                    برند {brand.name}
                  </Link>
                ))}
              </div>
            </div>
          </>
        )}

        {/* Matched Products List (Figma Frame 830 — 45×45 thumbnails) */}
        <div className="border-t border-[#E6E7EF] w-full" />
        <div className="space-y-2">
          <p className="text-[12px] text-[#6F7285] font-[500]">محصولات</p>

          {isSearching ? (
            <div className="space-y-2 py-1">
              {[0, 1, 2].map((i) => (
                <div
                  key={i}
                  className="h-[52px] rounded-[10px] bg-[#F6F7FC] animate-pulse"
                />
              ))}
            </div>
          ) : matchedProducts.length === 0 ? (
            <div className="py-4 px-2 text-center space-y-2.5">
              <p className="text-[12px] text-[#6F7285]">
                کالایی با عنوان «{trimmed}» پیدا نشد.
              </p>
              <Link
                href={`/product-request?name=${encodeURIComponent(trimmed)}`}
                onClick={onClose}
                className="inline-flex items-center justify-center h-[36px] px-4 rounded-[10px] bg-[#FFF3EB] hover:bg-[#F57313] text-[#F57313] hover:text-white text-[12px] font-[500] transition-colors"
              >
                ثبت درخواست محصول ناموجود
              </Link>
            </div>
          ) : (
            <div
              className={`flex flex-col divide-y divide-[#F1F1FB] ${maxProductsHeight} overflow-y-auto`}
            >
              {matchedProducts.map((p) => (
                <Link
                  key={p.id}
                  href={`/store/${p.id}`}
                  onClick={onClose}
                  className="flex items-center justify-between gap-3 py-2.5 px-2 rounded-[10px] hover:bg-[#F9F9FD] transition-colors"
                >
                  <div className="flex items-center gap-3 min-w-0">
                    <img
                      src={p.image || FALLBACK_PRODUCT_IMG}
                      alt={p.title}
                      onError={(e) => {
                        e.currentTarget.src = FALLBACK_PRODUCT_IMG;
                      }}
                      className="w-[45px] h-[45px] rounded-[8px] object-contain bg-[#F6F7FC] border border-[#E6E7EF]/60 p-1 shrink-0"
                    />
                    <div className="min-w-0 text-right">
                      <p className="text-[13px] text-[#292A33] font-[500] line-clamp-2 leading-[1.5]">
                        {p.title}
                      </p>
                      {(p.brand || p.category) && (
                        <p className="text-[11px] text-[#6F7285] truncate mt-0.5">
                          {[p.brand, p.category].filter(Boolean).join(" • ")}
                        </p>
                      )}
                    </div>
                  </div>
                  {renderProductPriceOrStatus(p)}
                </Link>
              ))}
            </div>
          )}
        </div>
      </div>
    );
  };

  return (
    <>
      {/* ==================== DESKTOP HEADER ==================== */}
      <header
        data-testid="desktop-site-header"
        data-header-visible={shouldShowHeader ? "true" : "false"}
        className={`sticky top-0 lg:block hidden border-b border-[#E6E7EF] bg-white z-40 yekanImp transition-transform duration-300 ease-out will-change-transform ${
          shouldShowHeader
            ? isScrolled
              ? "translate-y-0 shadow-[0_6px_24px_rgba(41,42,51,0.08)]"
              : "translate-y-0"
            : "-translate-y-full pointer-events-none"
        }`}
        onMouseLeave={() => setActiveMenu(null)}
      >
        <nav className="relative max-w-[1340px] flex flex-col gap-[10px] mx-auto px-4 pt-5 pb-1">
          <div className="flex items-center justify-between gap-6 w-full">
            <div className="flex gap-[24px] items-center relative flex-1 min-w-0">
              <Link href="/" className="shrink-0">
                <Image src={logo} alt="دای‌تک" width={175} height={38} />
              </Link>

              {/* Desktop Search Box + Floating Live Dropdown (Figma 732:7645 & 732:7942) */}
              <div
                ref={searchBoxRef}
                className="relative flex-1 max-w-[626px] h-[44px]"
              >
                <div
                  onClick={() => setFocused(true)}
                  className={`flex items-center gap-2.5 w-full h-[44px] px-4 rounded-[10px] bg-[#F1F1FB] border border-transparent hover:border-[#E6E7EF] cursor-text transition-colors ${
                    focused ? "opacity-0 pointer-events-none" : "opacity-100"
                  }`}
                >
                  <MagnifierIcon />
                  <input
                    type="text"
                    value={searchQuery}
                    onChange={(e) => setSearchQuery(e.target.value)}
                    onFocus={() => setFocused(true)}
                    onKeyDown={handleSearchKeyDown}
                    placeholder="جستجو در نام، برند، کد کالا، رنگ یا مشخصات فنی..."
                    aria-label="جستجو در محصولات دای‌تک"
                    className="w-full bg-transparent text-[13px] text-[#292A33] placeholder:text-[#6F7285] focus:outline-none"
                  />
                </div>

                {focused && (
                  <div className="absolute top-0 left-0 right-0 bg-white border border-[#E6E7EF] rounded-[16px] shadow-[0_12px_32px_rgba(41,42,51,0.12)] z-50 overflow-hidden">
                    {/* Input Row */}
                    <div className="flex items-center gap-2.5 h-[48px] px-4 border-b border-[#E6E7EF]">
                      <MagnifierIcon className="w-[20px] h-[20px] text-[#F57313]" />
                      <input
                        ref={searchInputRef}
                        type="text"
                        value={searchQuery}
                        onChange={(e) => setSearchQuery(e.target.value)}
                        onKeyDown={handleSearchKeyDown}
                        placeholder="جستجو در نام، برند، کد کالا، رنگ یا مشخصات فنی..."
                        aria-label="عبارت جستجو"
                        className="flex-1 min-w-0 bg-transparent text-[13px] text-[#292A33] placeholder:text-[#8E92A8] focus:outline-none"
                      />
                      {searchQuery && (
                        <button
                          type="button"
                          onClick={() => {
                            setSearchQuery("");
                            searchInputRef.current?.focus();
                          }}
                          className="w-[28px] h-[28px] rounded-[8px] hover:bg-[#F1F1FB] text-[#6F7285] hover:text-[#F57313] flex items-center justify-center cursor-pointer transition-colors"
                          aria-label="پاک کردن متن جستجو"
                        >
                          <CloseSvg size={15} />
                        </button>
                      )}
                    </div>

                    {/* Dropdown Content */}
                    <div className="px-5 py-4">
                      {renderSearchBody({
                        onClose: () => setFocused(false),
                        maxProductsHeight: "max-h-[260px]",
                      })}
                    </div>
                  </div>
                )}
              </div>
            </div>

            {/* Right Actions: Cart + Profile / Login */}
            <div className="flex gap-3 items-center justify-end shrink-0">
              <div
                className="relative"
                onMouseEnter={() => setActiveMenu("cart")}
                onMouseLeave={() => setActiveMenu(null)}
              >
                <Link
                  href="/cart"
                  aria-label="سبد خرید"
                  className="relative inline-flex items-center justify-center w-[44px] h-[44px] text-[#292A33] border border-[#E6E7EF] hover:bg-[#F1F1FB] rounded-[10px] cursor-pointer transition-colors"
                >
                  <Image src={cart} alt="سبد خرید" width={22} height={22} />
                  {cartCount > 0 && (
                    <span className="absolute -top-2 -right-2 min-w-[20px] h-[20px] px-1 rounded-full bg-[#F57313] text-white text-[11px] font-[700] flex items-center justify-center faNum">
                      {toPersianDigits(cartCount)}
                    </span>
                  )}
                </Link>
                {activeMenu === "cart" && (
                  <div className="absolute top-full left-0 pt-2 z-50">
                    <CartMenu
                      setCartHover={(v) => setActiveMenu(v ? "cart" : null)}
                    />
                  </div>
                )}
              </div>

              {currentUser ? (
                <div
                  className="relative"
                  onMouseEnter={() => setActiveMenu("profile")}
                  onMouseLeave={() => setActiveMenu(null)}
                >
                  <Link
                    href="/profile"
                    className="inline-flex items-center gap-2 h-[44px] px-3.5 rounded-[10px] border border-[#F57313]/40 bg-[#FFF3EB] hover:bg-[#FFE6D5] text-[#F57313] text-[13px] font-[500] transition-colors max-w-[200px]"
                  >
                    <Image
                      src={user}
                      alt="کاربر"
                      width={16}
                      height={16}
                      className="shrink-0"
                    />
                    <span className="truncate">
                      {currentUser.fullName ||
                        currentUser.phone ||
                        currentUser.email ||
                        "پروفایل من"}
                    </span>
                    <ChevronDownSvg rotated={activeMenu === "profile"} />
                  </Link>
                  {activeMenu === "profile" && (
                    <div className="absolute top-full left-0 pt-2 z-50">
                      <ProfileMenu
                        setProfileHover={(v) =>
                          setActiveMenu(v ? "profile" : null)
                        }
                        user={currentUser}
                      />
                    </div>
                  )}
                </div>
              ) : (
                <Link href="/login">
                  <Button
                    variant="outlined"
                    startIcon={
                      <Image src={login} alt="ورود" className="ml-2" />
                    }
                    sx={{
                      color: "#292A33",
                      fontFamily: "Yekan Bakh",
                      border: "1px solid #E6E7EF",
                      padding: "10px 12px",
                      borderRadius: "10px",
                      whiteSpace: "nowrap",
                      height: "44px",
                      "&:hover": {
                        borderColor: "#F57313",
                        backgroundColor: "#FFF3EB",
                        color: "#F57313",
                      },
                    }}
                  >
                    ورود یا ثبت‌نام
                  </Button>
                </Link>
              )}
            </div>
          </div>

          {/* Desktop Navigation Bar */}
          <div className="flex justify-between items-center gap-4 w-full">
            <div className="flex items-center gap-[22px] whitespace-nowrap">
              <Link
                href="/store"
                className={`flex items-center gap-[7px] py-[12px] cursor-pointer transition-colors ${
                  activeMenu === "category"
                    ? "text-[#F57313]"
                    : "text-[#292A33] hover:text-[#F57313]"
                }`}
                onMouseEnter={() => setActiveMenu("category")}
              >
                <ProjectorIconSvg size={24} />
                <span className="text-[13px] font-[500]">
                  دسته‌بندی محصولات
                </span>
                <NavArrowDownSvg />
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
                    activeMenu === "brand"
                      ? "text-[#F57313]"
                      : "text-[#292A33] hover:text-[#F57313]"
                  }`}
                >
                  <Image src={widget2} alt="برندها" width={24} height={24} />
                  <span className="text-[13px] font-[400]">برندها</span>
                  <NavArrowDownSvg />
                </Link>
                {activeMenu === "brand" && (
                  <div className="absolute top-full right-0 pt-0 z-50">
                    <BrandMenu
                      setBrandHover={(v) => setActiveMenu(v ? "brand" : null)}
                    />
                  </div>
                )}
              </div>
              <Link
                href="/offers"
                onMouseEnter={() => setActiveMenu(null)}
                className="flex items-center gap-[5px] py-[12px] cursor-pointer text-[#292A33] hover:text-[#F57313] transition-colors"
              >
                <Image src={ticket} alt="تخفیف‌ها" width={24} height={24} />
                <span className="text-[13px] font-[400]">
                  تخفیف‌های شگفت‌انگیز
                </span>
              </Link>
              <Link
                href="/page/Warranty"
                onMouseEnter={() => setActiveMenu(null)}
                className="flex items-center gap-[5px] py-[12px] cursor-pointer text-[#292A33] hover:text-[#F57313] transition-colors"
              >
                <span className="text-[13px] font-[400]">گارانتی محصولات</span>
              </Link>
              <Link
                href="/corporate-sales"
                onMouseEnter={() => setActiveMenu(null)}
                className="flex items-center gap-[5px] py-[12px] cursor-pointer text-[#292A33] hover:text-[#F57313] transition-colors"
              >
                <span className="text-[13px] font-[400]">خرید سازمانی</span>
              </Link>
              <Link
                href="/store?category=%D8%A8%D8%B1%D8%AF%20%D9%87%D9%88%D8%B4%D9%85%D9%86%D8%AF"
                onMouseEnter={() => setActiveMenu(null)}
                className="flex items-center gap-[5px] py-[12px] cursor-pointer text-[#292A33] hover:text-[#F57313] transition-colors"
              >
                <span className="text-[13px] font-[400]">برد هوشمند</span>
              </Link>
              <div
                className="relative"
                onMouseEnter={() => setActiveMenu("more")}
                onMouseLeave={() => setActiveMenu(null)}
              >
                <div
                  className={`flex items-center gap-[7px] py-[12px] cursor-pointer transition-colors ${
                    activeMenu === "more"
                      ? "text-[#F57313]"
                      : "text-[#292A33] hover:text-[#F57313]"
                  }`}
                >
                  <Image src={dot} alt="سایر" />
                  <span className="text-[13px] font-[400]">سایر</span>
                  <NavArrowDownSvg />
                </div>
                {activeMenu === "more" && (
                  <div className="absolute top-full right-0 pt-0 z-50">
                    <MoreMenu
                      setMoreHover={(v) => setActiveMenu(v ? "more" : null)}
                    />
                  </div>
                )}
              </div>
            </div>

            <div
              className="flex gap-[8px] justify-center items-center shrink-0"
              onMouseEnter={() => setActiveMenu(null)}
            >
              <span className="text-[13px] font-[400] text-[#292A33]">
                پشتیبانی و مشاوره خرید
              </span>
              <a
                href="tel:02191314014"
                className="bg-[#FFF3EB] hover:bg-[#FFE6D5] transition-colors text-nowrap flex items-center justify-center gap-[5px] py-[6px] px-[11px] rounded-[130px]"
              >
                <span
                  dir="ltr"
                  className="font-[600] text-[13px] text-center text-[#F57313]"
                >
                  ۰۲۱-۹۱۳۱۴۰۱۴
                </span>
                <Image
                  src={headphones}
                  alt="پشتیبانی"
                  width={22}
                  height={22}
                />
              </a>
            </div>
          </div>

          {/* Full-width Category Mega Menu anchored directly under nav */}
          {activeMenu === "category" && (
            <div className="absolute top-full inset-x-0 px-4 z-50">
              <ProductCategory
                setIsHovered={(v) => setActiveMenu(v ? "category" : null)}
              />
            </div>
          )}
        </nav>
      </header>

      {/* ==================== MOBILE / TABLET HEADER ==================== */}
      <header
        data-testid="mobile-site-header"
        data-header-visible={shouldShowHeader ? "true" : "false"}
        className={`sticky top-0 z-40 lg:hidden flex flex-col px-4 py-3 w-full bg-white border-b border-[#E6E7EF] yekanImp transition-transform duration-300 ease-out will-change-transform ${
          shouldShowHeader
            ? isScrolled
              ? "translate-y-0 shadow-[0_6px_24px_rgba(41,42,51,0.08)]"
              : "translate-y-0"
            : "-translate-y-full pointer-events-none"
        }`}
      >
        <div className="flex justify-between items-center gap-2 w-full h-[52px]">
          {/* Right: Menu Drawer + Search Trigger (44×44 touch targets per Figma 1447:11580) */}
          <div className="flex items-center gap-2 shrink-0">
            <button
              type="button"
              aria-label="باز کردن منو"
              className="w-[44px] h-[44px] border border-[#E6E7EF] hover:border-[#F57313] rounded-[10px] flex items-center justify-center cursor-pointer transition-colors"
              onClick={() => setSideBarMenu(true)}
            >
              <Image src={sideBar} alt="منو" width={22} height={22} />
            </button>
            <button
              type="button"
              onClick={() => setMobileSearchOpen(true)}
              className="w-[44px] h-[44px] border border-[#E6E7EF] hover:border-[#F57313] rounded-[10px] flex items-center justify-center cursor-pointer transition-colors"
              aria-label="جستجو"
            >
              <Image src={search} alt="جستجو" width={22} height={22} />
            </button>
          </div>

          {/* Center: Daitech Logo */}
          <Link href="/" className="shrink-0">
            <Image
              src={daitech}
              alt="دای‌تک"
              width={132}
              height={34}
              className="w-[118px] sm:w-[136px] h-auto"
            />
          </Link>

          {/* Left: Cart + Account (44×44 touch targets) */}
          <div className="flex items-center gap-2 shrink-0">
            <Link
              href="/cart"
              className="relative w-[44px] h-[44px] border border-[#E6E7EF] hover:border-[#F57313] rounded-[10px] flex items-center justify-center transition-colors"
              aria-label="سبد خرید"
            >
              <Image src={cart} alt="سبد خرید" width={22} height={22} />
              {cartCount > 0 && (
                <span className="absolute -top-1.5 -right-1.5 min-w-[18px] h-[18px] px-1 rounded-full bg-[#F57313] text-white text-[10px] font-[700] flex items-center justify-center faNum">
                  {toPersianDigits(cartCount)}
                </span>
              )}
            </Link>
            <Link
              href={currentUser ? "/profile" : "/login"}
              className={`w-[44px] h-[44px] border rounded-[10px] flex items-center justify-center transition-colors ${
                currentUser
                  ? "border-[#F57313]/40 bg-[#FFF3EB]"
                  : "border-[#E6E7EF] hover:border-[#F57313]"
              }`}
              aria-label={currentUser ? "پروفایل کاربری" : "ورود یا ثبت‌نام"}
            >
              <Image src={user} alt="حساب کاربری" width={16} height={16} />
            </Link>
          </div>
        </div>
      </header>

        {/* ==================== MOBILE FULL-SCREEN SEARCH OVERLAY (Figma 1118:7684 & 1118:7326) ==================== */}
        {mobileSearchOpen && (
          <div
            role="dialog"
            aria-modal="true"
            aria-label="جستجو در دای‌تک"
            className="fixed inset-0 z-[70] bg-white flex flex-col h-[100vh] h-[100dvh] yekanImp"
            dir="rtl"
          >
            {/* Top Bar — 76px matching Figma Frame 20 */}
            <div className="h-[76px] shrink-0 px-4 border-b border-[#E6E7EF] flex items-center gap-3">
              <div className="flex-1 min-w-0 h-[44px] px-3 rounded-[10px] bg-[#F1F1FB] flex items-center gap-2">
                <MagnifierIcon className="w-[20px] h-[20px] text-[#F57313]" />
                <input
                  ref={mobileSearchInputRef}
                  type="text"
                  value={searchQuery}
                  onChange={(e) => setSearchQuery(e.target.value)}
                  onKeyDown={handleSearchKeyDown}
                  placeholder="جستجو در محصولات..."
                  className="flex-1 min-w-0 bg-transparent text-[14px] text-[#292A33] placeholder:text-[#8E92A8] focus:outline-none"
                />
                {searchQuery && (
                  <button
                    type="button"
                    onClick={() => {
                      setSearchQuery("");
                      mobileSearchInputRef.current?.focus();
                    }}
                    className="w-[28px] h-[28px] rounded-[8px] text-[#6F7285] hover:text-[#F57313] flex items-center justify-center cursor-pointer"
                    aria-label="پاک کردن"
                  >
                    <CloseSvg size={16} />
                  </button>
                )}
              </div>

              <button
                type="button"
                onClick={() => setMobileSearchOpen(false)}
                aria-label="بستن جستجو"
                className="w-[44px] h-[44px] shrink-0 rounded-[10px] border border-[#E6E7EF] text-[#292A33] hover:border-[#F57313] hover:text-[#F57313] flex items-center justify-center cursor-pointer transition-colors"
              >
                <CloseSvg size={20} />
              </button>
            </div>

            {/* Scrollable Suggestions Body */}
            <div className="flex-1 overflow-y-auto px-4 py-5 pb-[calc(24px+env(safe-area-inset-bottom))]">
              {renderSearchBody({
                onClose: () => setMobileSearchOpen(false),
                maxProductsHeight: "max-h-none",
              })}
            </div>
          </div>
        )}

        {/* ==================== MOBILE DRAWER (Figma 1116:12109) ==================== */}
        {sideBarMenu && (
          <div
            role="dialog"
            aria-modal="true"
            aria-label="منوی اصلی"
            className="fixed inset-0 z-[70] flex yekanImp"
            dir="rtl"
          >
            <div
              className="fixed inset-0 bg-[#292A33]/45 backdrop-blur-[2px]"
              onClick={() => setSideBarMenu(false)}
            />
            <div className="relative z-10 w-[308px] max-w-[86vw] bg-white h-[100vh] h-[100dvh] flex flex-col shadow-2xl overflow-hidden">
              {/* Drawer Header */}
              <div className="flex items-center justify-between px-5 py-4 border-b border-[#E6E7EF] shrink-0">
                <Link href="/" onClick={() => setSideBarMenu(false)}>
                  <Image src={daitech} alt="دای‌تک" width={118} height={30} />
                </Link>
                <button
                  type="button"
                  onClick={() => setSideBarMenu(false)}
                  className="w-[36px] h-[36px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] text-[#292A33] hover:text-[#F57313] flex items-center justify-center cursor-pointer"
                  aria-label="بستن منو"
                >
                  <CloseSvg size={18} />
                </button>
              </div>

              {/* Scrollable Content */}
              <div className="flex-1 overflow-y-auto px-5 py-4 space-y-3 pb-[calc(24px+env(safe-area-inset-bottom))]">
                {/* Support Bar (Figma 1118:7313) */}
                <div className="flex items-center justify-between gap-2 pb-3 border-b border-[#E6E7EF]">
                  <span className="text-[12px] font-[500] text-[#292A33]">
                    پشتیبانی و مشاوره خرید
                  </span>
                  <a
                    href="tel:02191314014"
                    className="inline-flex items-center gap-1.5 h-[34px] px-2.5 rounded-full bg-[#FFF3EB] text-[#F57313] text-[12px] font-[600] shrink-0"
                  >
                    <span dir="ltr">۰۲۱-۹۱۳۱۴۰۱۴</span>
                    <Image src={headphones} alt="" width={18} height={18} />
                  </a>
                </div>

                {/* Collapsible Categories (Figma 1116:12442) */}
                <div className="border-b border-[#E6E7EF] pb-2">
                  <button
                    type="button"
                    onClick={() =>
                      setDrawerSection((prev) =>
                        prev === "categories" ? "" : "categories"
                      )
                    }
                    className={`w-full h-[44px] flex items-center justify-between text-[13px] font-[500] transition-colors cursor-pointer ${
                      drawerSection === "categories"
                        ? "text-[#F57313]"
                        : "text-[#292A33] hover:text-[#F57313]"
                    }`}
                  >
                    <span className="flex items-center gap-2">
                      <ProjectorIconSvg size={20} />
                      <span>دسته‌بندی محصولات</span>
                    </span>
                    <ChevronDownSvg rotated={drawerSection === "categories"} />
                  </button>
                  {drawerSection === "categories" && (
                    <div className="pr-2 pb-2 space-y-1">
                      <Link
                        href="/store"
                        onClick={() => setSideBarMenu(false)}
                        className="block py-2 px-3 rounded-[8px] text-[12px] font-[500] text-[#F57313] bg-[#FFF3EB]/70"
                      >
                        مشاهده همه محصولات
                      </Link>
                      {mobileCategories.map((cat) => (
                        <Link
                          key={cat.id}
                          href={`/store?category=${encodeURIComponent(
                            cat.name
                          )}`}
                          onClick={() => setSideBarMenu(false)}
                          className="block py-2 px-3 rounded-[8px] text-[13px] text-[#292A33] hover:bg-[#F1F1FB] hover:text-[#F57313]"
                        >
                          {cat.name}
                        </Link>
                      ))}
                    </div>
                  )}
                </div>

                {/* Collapsible Brands (Figma 1116:12469) */}
                <div className="border-b border-[#E6E7EF] pb-2">
                  <button
                    type="button"
                    onClick={() =>
                      setDrawerSection((prev) =>
                        prev === "brands" ? "" : "brands"
                      )
                    }
                    className="w-full h-[44px] flex items-center justify-between text-[13px] font-[500] text-[#292A33] cursor-pointer"
                  >
                    <span className="flex items-center gap-2">
                      <Image src={widget2} alt="" width={20} height={20} />
                      <span>برندها</span>
                    </span>
                    <ChevronDownSvg rotated={drawerSection === "brands"} />
                  </button>
                  {drawerSection === "brands" && (
                    <div className="pr-2 pb-2 space-y-1">
                      <Link
                        href="/brands"
                        onClick={() => setSideBarMenu(false)}
                        className="block py-2 px-3 rounded-[8px] text-[12px] font-[500] text-[#F57313] bg-[#FFF3EB]/70"
                      >
                        مشاهده همه برندها
                      </Link>
                      {brands.slice(0, 8).map((brand) => (
                        <Link
                          key={brand.id}
                          href={`/store?brand=${encodeURIComponent(
                            brand.name
                          )}`}
                          onClick={() => setSideBarMenu(false)}
                          className="block py-2 px-3 rounded-[8px] text-[13px] text-[#292A33] hover:bg-[#F1F1FB] hover:text-[#F57313]"
                        >
                          {brand.name}
                        </Link>
                      ))}
                    </div>
                  )}
                </div>

                {/* Collapsible More (Figma 1116:12495) */}
                <div className="border-b border-[#E6E7EF] pb-2">
                  <button
                    type="button"
                    onClick={() =>
                      setDrawerSection((prev) =>
                        prev === "more" ? "" : "more"
                      )
                    }
                    className="w-full h-[44px] flex items-center justify-between text-[13px] font-[500] text-[#292A33] cursor-pointer"
                  >
                    <span className="flex items-center gap-2">
                      <Image src={dot} alt="" width={18} height={18} />
                      <span>سایر</span>
                    </span>
                    <ChevronDownSvg rotated={drawerSection === "more"} />
                  </button>
                  {drawerSection === "more" && (
                    <div className="pr-2 pb-2 space-y-1">
                      {MOBILE_MORE_LINKS.map((item) => (
                        <Link
                          key={item.href}
                          href={item.href}
                          onClick={() => setSideBarMenu(false)}
                          className="block py-2 px-3 rounded-[8px] text-[13px] text-[#292A33] hover:bg-[#F1F1FB] hover:text-[#F57313]"
                        >
                          {item.title}
                        </Link>
                      ))}
                    </div>
                  )}
                </div>

                {/* Direct Links (Figma 1116:12483 - 1118:7223) */}
                <div className="divide-y divide-[#E6E7EF]">
                  <Link
                    href="/offers"
                    onClick={() => setSideBarMenu(false)}
                    className="h-[46px] flex items-center gap-2.5 text-[13px] font-[500] text-[#F57313]"
                  >
                    <Image src={ticket} alt="" width={20} height={20} />
                    <span>تخفیف‌های شگفت‌انگیز</span>
                  </Link>
                  <Link
                    href="/page/Warranty"
                    onClick={() => setSideBarMenu(false)}
                    className="h-[46px] flex items-center text-[13px] text-[#292A33] hover:text-[#F57313]"
                  >
                    گارانتی محصولات
                  </Link>
                  <Link
                    href="/corporate-sales"
                    onClick={() => setSideBarMenu(false)}
                    className="h-[46px] flex items-center text-[13px] text-[#292A33] hover:text-[#F57313]"
                  >
                    خرید سازمانی
                  </Link>
                  <Link
                    href="/store?category=%D8%A8%D8%B1%D8%AF%20%D9%87%D9%88%D8%B4%D9%85%D9%86%D8%AF"
                    onClick={() => setSideBarMenu(false)}
                    className="h-[46px] flex items-center text-[13px] text-[#292A33] hover:text-[#F57313]"
                  >
                    برد هوشمند
                  </Link>
                </div>

                {/* Account & Cart Quick Actions */}
                <div className="pt-3 border-t border-[#E6E7EF] space-y-2">
                  <Link
                    href={currentUser ? "/profile" : "/login"}
                    onClick={() => setSideBarMenu(false)}
                    className="w-full h-[42px] px-3 rounded-[10px] bg-[#F1F1FB] hover:bg-[#FFF3EB] text-[#292A33] hover:text-[#F57313] text-[13px] font-[500] flex items-center justify-between transition-colors"
                  >
                    <span className="truncate">
                      {currentUser
                        ? `حساب کاربری (${
                            currentUser.fullName || currentUser.phone
                          })`
                        : "ورود یا ثبت‌نام"}
                    </span>
                    <Image src={user} alt="" width={15} height={15} />
                  </Link>
                  <Link
                    href="/cart"
                    onClick={() => setSideBarMenu(false)}
                    className="w-full h-[42px] px-3 rounded-[10px] bg-[#FFF3EB] text-[#F57313] text-[13px] font-[500] flex items-center justify-between"
                  >
                    <span>سبد خرید</span>
                    <span className="bg-[#F57313] text-white text-[11px] px-2 py-0.5 rounded-full faNum">
                      {toPersianDigits(cartCount)} کالا
                    </span>
                  </Link>
                </div>
              </div>
            </div>
          </div>
        )}
    </>
  );
};

export default Navbar;
