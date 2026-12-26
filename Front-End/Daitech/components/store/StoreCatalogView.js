"use client";

import React, { useEffect, useState } from "react";
import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useProducts } from "@/hooks/useProducts";
import { useCategories } from "@/hooks/useCategories";
import { useSearchSuggestions } from "@/hooks/useCompareAndSearch";
import ProductGrid from "./ProductGrid.js";
import PaginationPills from "./PaginationPills";
import SortTabs from "./SortTabs";
import ResultHeader from "./ResultHeader";
import FilterSidebar from "./FilterSidebar";
import OffersHeroBanner from "./OffersHeroBanner";

const VALID_SORTS = ["latest", "bestseller", "cheap", "expensive", "recommended"];

/**
 * Empty folder illustration matching Figma 1442:7896 (`folder-empty-7678378`, 128×128).
 */
function EmptySearchFolderIllustration() {
  return (
    <svg
      width="128"
      height="128"
      viewBox="0 0 128 128"
      fill="none"
      className="w-[110px] h-[110px] sm:w-[128px] sm:h-[128px] shrink-0"
      aria-hidden="true"
    >
      <circle cx="64" cy="64" r="56" fill="#F6F7FC" />
      <path
        d="M28 43C28 38.5817 31.5817 35 36 35H52.3431C54.4649 35 56.4997 35.8429 58 37.3431L62.6569 42C64.1571 43.5003 66.192 44.3431 68.3137 44.3431H92C96.4183 44.3431 100 47.9249 100 52.3431V85C100 89.4183 96.4183 93 92 93H36C31.5817 93 28 89.4183 28 85V43Z"
        fill="#E9EBF6"
        stroke="#CFD3E6"
        strokeWidth="2"
      />
      <path
        d="M24 55.5C24 51.0817 27.5817 47.5 32 47.5H96C100.418 47.5 104 51.0817 104 55.5L99.2 85.5C98.54 89.81 94.83 93 90.47 93H37.53C33.17 93 29.46 89.81 28.8 85.5L24 55.5Z"
        fill="#FFFFFF"
        stroke="#D9DCEB"
        strokeWidth="2"
      />
      {/* Magnifier + subtle X accent */}
      <circle cx="64" cy="68" r="14" fill="#FFF3EB" stroke="#F57313" strokeWidth="2.4" />
      <path
        d="M74.5 78.5L83 87"
        stroke="#F57313"
        strokeWidth="2.8"
        strokeLinecap="round"
      />
      <path
        d="M59.5 63.5L68.5 72.5M68.5 63.5L59.5 72.5"
        stroke="#F57313"
        strokeWidth="2.2"
        strokeLinecap="round"
      />
      {/* Sparkle accents */}
      <circle cx="96" cy="34" r="3" fill="#F57313" fillOpacity="0.45" />
      <circle cx="32" cy="29" r="2.5" fill="#9CA0B5" fillOpacity="0.45" />
    </svg>
  );
}

/**
 * Shared Catalog View powering:
 * - `/store`  (mode="store")
 * - `/offers` (mode="offers", defaultDiscounted=true — Figma 381:1469 & 1001:8598)
 * - `/search` (mode="search" — Figma 1442:7219 & empty 1442:7896)
 */
export default function StoreCatalogView({
  defaultDiscounted = false,
  mode = "store",
}) {
  const router = useRouter();
  const searchParams = useSearchParams();
  const categoryParam = searchParams.get("category");
  const brandParam = searchParams.get("brand");
  const tagParam = searchParams.get("tag") || "";
  const discountedParam =
    defaultDiscounted || searchParams.get("discounted") === "true";
  const minPriceParam = Number(searchParams.get("min_price"));
  const maxPriceParam = Number(searchParams.get("max_price"));
  const hasPriceParam =
    searchParams.has("min_price") || searchParams.has("max_price");
  const initialMin =
    Number.isFinite(minPriceParam) && minPriceParam > 0 ? minPriceParam : 0;
  const initialMax =
    Number.isFinite(maxPriceParam) && maxPriceParam > 0
      ? maxPriceParam
      : undefined;
  const qParam = searchParams.get("q") || searchParams.get("search") || "";
  const sortParam = searchParams.get("sort");
  const initialSort =
    sortParam && VALID_SORTS.includes(sortParam) ? sortParam : "latest";

  const [page, setPage] = useState(1);
  const [sort, setSort] = useState(initialSort);
  const [mobileFiltersOpen, setMobileFiltersOpen] = useState(false);
  const [inlineSearch, setInlineSearch] = useState(qParam);

  useEffect(() => {
    setInlineSearch(qParam);
  }, [qParam]);

  useEffect(() => {
    if (sortParam && VALID_SORTS.includes(sortParam)) {
      setSort(sortParam);
    }
  }, [sortParam]);

  const [filters, setFilters] = useState({
    search: qParam,
    category: categoryParam ? [categoryParam] : [],
    brand: brandParam ? [brandParam] : [],
    tag: tagParam,
    price: { min: initialMin, max: initialMax },
    inStock: defaultDiscounted,
    hasWarranty: false,
    onlyDiscounted: discountedParam,
  });

  useEffect(() => {
    setFilters((prev) => ({
      ...prev,
      search: qParam,
      category: categoryParam ? [categoryParam] : [],
      brand: brandParam ? [brandParam] : [],
      tag: tagParam,
      price: hasPriceParam
        ? { min: initialMin, max: initialMax }
        : { min: 0, max: undefined },
      onlyDiscounted: discountedParam,
    }));
    setPage(1);
  }, [
    categoryParam,
    brandParam,
    tagParam,
    qParam,
    discountedParam,
    hasPriceParam,
    initialMin,
    initialMax,
  ]);

  const { data: categories = [] } = useCategories({ topMenuOnly: true });
  const { data, isLoading, isError } = useProducts({ page, sort, filters });
  const isSearchMode = mode === "search" || Boolean(filters.search?.trim());
  const { data: searchMeta } = useSearchSuggestions(
    filters.search || "",
    isSearchMode
  );

  const products = Array.isArray(data?.products) ? data.products : [];
  const pagination = data?.pagination || { totalItems: 0, totalPages: 1 };
  const maxPriceBound =
    Number(data?.facets?.maxPrice) > 0 ? Number(data.facets.maxPrice) : 160000000;

  const quickCategories = Array.isArray(categories) ? categories.slice(0, 5) : [];

  const hasPriceFilter =
    Number(filters.price?.min) > 0 ||
    (filters.price?.max !== undefined &&
      Number(filters.price?.max) > 0 &&
      Number(filters.price?.max) < maxPriceBound);

  const hasNonSearchFilters = Boolean(
    filters.category?.length > 0 ||
      filters.brand?.length > 0 ||
      filters.tag ||
      filters.inStock ||
      filters.hasWarranty ||
      (!defaultDiscounted && filters.onlyDiscounted) ||
      hasPriceFilter
  );

  const hasActiveFilters = Boolean(
    filters.search?.trim() || hasNonSearchFilters
  );

  const resetAllFilters = () => {
    setFilters({
      search: mode === "search" ? "" : "",
      category: [],
      brand: [],
      tag: "",
      price: { min: 0, max: undefined },
      inStock: defaultDiscounted,
      hasWarranty: false,
      onlyDiscounted: defaultDiscounted,
    });
    setInlineSearch("");
    setSort("latest");
    setPage(1);
    router.replace(
      mode === "offers" ? "/offers" : mode === "search" ? "/search" : "/store"
    );
  };

  const handleInlineSearchSubmit = (e) => {
    e.preventDefault();
    const trimmed = inlineSearch.trim();
    setFilters((prev) => ({ ...prev, search: trimmed }));
    setPage(1);
    if (trimmed) {
      router.replace(`/search?q=${encodeURIComponent(trimmed)}`);
    } else {
      router.replace("/search");
    }
  };

  const showOffersBanner = mode === "offers" || filters.onlyDiscounted;
  const trimmedQuery = filters.search?.trim() || "";

  const pageHeading =
    mode === "search"
      ? trimmedQuery
        ? `نتیجه جستجو برای «${trimmedQuery}»`
        : "جستجو در محصولات دای‌تک"
      : filters.category?.length === 1
      ? filters.category[0]
      : filters.brand?.length === 1
      ? `محصولات برند ${filters.brand[0]}`
      : filters.tag
      ? `مجموعه ${filters.tag}`
      : filters.onlyDiscounted
      ? "تخفیف‌های شگفت‌انگیز"
      : "ویدیو پروژکتور و محصولات دای‌تک";

  // Full-width empty state matches Figma 1442:7896 when search query yields 0 results without extra sidebar filters
  const isPureSearchEmpty =
    !isLoading &&
    !isError &&
    products.length === 0 &&
    Boolean(trimmedQuery) &&
    !hasNonSearchFilters;

  const suggestedCategories = Array.isArray(searchMeta?.categories)
    ? searchMeta.categories
    : [];
  const popularSearches = Array.isArray(searchMeta?.popularSearches)
    ? searchMeta.popularSearches
    : ["پروژکتور خانگی", "پروژکتور اداری", "اپسون", "پاناسونیک", "4K"];

  return (
    <div className="w-full yekanImp" dir="rtl">
      {/* Full-width Offers Hero Banner (Figma 381:1469 Desktop / 1001:8598 Mobile) */}
      {showOffersBanner && <OffersHeroBanner />}

      <div className="w-full max-w-[1340px] mx-auto px-4 py-6">
        {/* Breadcrumb Pill */}
        <nav
          aria-label="مسیر صفحه"
          className="inline-flex flex-wrap items-center gap-2 bg-white border border-[#E6E7EF] rounded-[10px] px-3.5 py-2 text-[12px] text-[#6F7285] mb-5"
        >
          <Link href="/" className="hover:text-[#F57313] transition-colors">
            صفحه اصلی
          </Link>
          <svg
            width="14"
            height="14"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            strokeWidth="2"
            strokeLinecap="round"
            strokeLinejoin="round"
            className="text-[#9CA0B5] shrink-0"
            aria-hidden="true"
          >
            <path d="m15 18-6-6 6-6" />
          </svg>

          {mode === "offers" ? (
            <span className="text-[#292A33] font-[500]">
              تخفیف‌های شگفت‌انگیز
            </span>
          ) : mode === "search" ? (
            <>
              <Link
                href="/search"
                onClick={(e) => {
                  if (trimmedQuery || hasActiveFilters) {
                    e.preventDefault();
                    resetAllFilters();
                  }
                }}
                className={
                  trimmedQuery
                    ? "hover:text-[#F57313] transition-colors"
                    : "text-[#292A33] font-[500]"
                }
              >
                نتیجه جستجو
              </Link>
              {trimmedQuery && (
                <>
                  <svg
                    width="14"
                    height="14"
                    viewBox="0 0 24 24"
                    fill="none"
                    stroke="currentColor"
                    strokeWidth="2"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    className="text-[#9CA0B5] shrink-0"
                    aria-hidden="true"
                  >
                    <path d="m15 18-6-6 6-6" />
                  </svg>
                  <span className="text-[#292A33] font-[500] max-w-[200px] sm:max-w-[340px] truncate">
                    {trimmedQuery}
                  </span>
                </>
              )}
            </>
          ) : (
            <>
              <Link
                href="/store"
                onClick={(e) => {
                  if (hasActiveFilters) {
                    e.preventDefault();
                    resetAllFilters();
                  }
                }}
                className={`transition-colors ${
                  filters.category?.length === 1 ||
                  filters.brand?.length === 1 ||
                  filters.tag
                    ? "hover:text-[#F57313]"
                    : "text-[#292A33] font-[500]"
                }`}
              >
                فروشگاه
              </Link>
              {(filters.category?.length === 1 ||
                filters.brand?.length === 1 ||
                filters.tag) && (
                <>
                  <svg
                    width="14"
                    height="14"
                    viewBox="0 0 24 24"
                    fill="none"
                    stroke="currentColor"
                    strokeWidth="2"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    className="text-[#9CA0B5] shrink-0"
                    aria-hidden="true"
                  >
                    <path d="m15 18-6-6 6-6" />
                  </svg>
                  <span className="text-[#292A33] font-[500]">
                    {filters.category?.[0] ||
                      filters.brand?.[0] ||
                      filters.tag}
                  </span>
                </>
              )}
            </>
          )}
        </nav>

        {/* Search Landing Header (Figma 1442:7219) */}
        {mode === "search" && (
          <div className="bg-white border border-[#E6E7EF] rounded-[18px] p-4 sm:p-5 mb-6 space-y-4">
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
              <div className="flex items-center gap-2.5 min-w-0">
                <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
                <h1 className="font-[700] text-[17px] sm:text-[20px] text-[#292A33] leading-snug break-words">
                  {pageHeading}
                </h1>
              </div>

              <form
                onSubmit={handleInlineSearchSubmit}
                className="flex items-center gap-2 w-full md:w-[380px] shrink-0"
              >
                <div className="relative flex-1 min-w-0">
                  <input
                    type="text"
                    value={inlineSearch}
                    onChange={(e) => setInlineSearch(e.target.value)}
                    placeholder="جستجو در نام، برند یا مدل کالا..."
                    className="w-full h-[44px] pr-10 pl-3 rounded-[10px] bg-[#F1F1FB] border border-transparent focus:border-[#F57313] focus:bg-white text-[13px] text-[#292A33] placeholder:text-[#8E92A8] focus:outline-none transition-colors"
                  />
                  <svg
                    width="18"
                    height="18"
                    viewBox="0 0 24 24"
                    fill="none"
                    className="absolute right-3 top-1/2 -translate-y-1/2 text-[#6F7285] pointer-events-none"
                    aria-hidden="true"
                  >
                    <circle
                      cx="11"
                      cy="11"
                      r="7"
                      stroke="currentColor"
                      strokeWidth="1.8"
                    />
                    <path
                      d="M16.5 16.5L21 21"
                      stroke="currentColor"
                      strokeWidth="1.8"
                      strokeLinecap="round"
                    />
                  </svg>
                </div>
                <button
                  type="submit"
                  className="h-[44px] px-4 sm:px-5 rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] text-white text-[13px] font-[500] shrink-0 cursor-pointer transition-colors"
                >
                  جستجو
                </button>
              </form>
            </div>

            {/* Matched Categories or Popular Searches */}
            {suggestedCategories.length > 0 && trimmedQuery ? (
              <div className="flex flex-wrap items-center gap-2 pt-3 border-t border-[#F1F1FB]">
                <span className="text-[12px] text-[#6F7285] ml-1">
                  دسته‌بندی‌های مرتبط:
                </span>
                {suggestedCategories.map((cat) => {
                  const isActive = filters.category?.includes(cat.name);
                  return (
                    <button
                      key={cat.id || cat.name}
                      type="button"
                      onClick={() => {
                        setFilters((prev) => ({
                          ...prev,
                          category: isActive ? [] : [cat.name],
                        }));
                        setPage(1);
                      }}
                      className={`h-[32px] px-3 rounded-[10px] text-[12px] transition-colors cursor-pointer ${
                        isActive
                          ? "bg-[#FFF3EB] text-[#F57313] border border-[#F57313]/40 font-[600]"
                          : "bg-[#F1F1FB] text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313]"
                      }`}
                    >
                      {cat.name}
                    </button>
                  );
                })}
              </div>
            ) : (
              !trimmedQuery && (
                <div className="flex flex-wrap items-center gap-2 pt-3 border-t border-[#F1F1FB]">
                  <span className="text-[12px] text-[#6F7285] ml-1">
                    جستجوهای پرطرفدار:
                  </span>
                  {popularSearches.map((term) => (
                    <button
                      key={term}
                      type="button"
                      onClick={() => {
                        setInlineSearch(term);
                        router.replace(`/search?q=${encodeURIComponent(term)}`);
                      }}
                      className="h-[32px] px-3 rounded-[10px] bg-[#F1F1FB] hover:bg-[#FFF3EB] hover:text-[#F57313] text-[12px] text-[#6F7285] cursor-pointer transition-colors"
                    >
                      {term}
                    </button>
                  ))}
                </div>
              )
            )}
          </div>
        )}

        {/* Store Heading & Quick Category Cards (hidden on Offers banner & Search mode) */}
        {mode === "store" && !showOffersBanner && (
          <div className="flex flex-col gap-4 mb-8">
            <div className="flex items-center gap-2.5">
              <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
              <h1 className="font-[600] text-[18px] lg:text-[20px] text-[#292A33]">
                {pageHeading}
              </h1>
            </div>

            {quickCategories.length > 0 && (
              <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3 sm:gap-4">
                <button
                  type="button"
                  onClick={() => {
                    setFilters((prev) => ({ ...prev, category: [] }));
                    setPage(1);
                    if (categoryParam) {
                      router.replace("/store");
                    }
                  }}
                  className={`col-span-2 sm:col-span-1 h-[64px] sm:h-[96px] lg:h-[108px] px-3 rounded-[16px] border transition-all duration-200 flex flex-col items-center justify-center text-center cursor-pointer ${
                    !filters.category || filters.category.length === 0
                      ? "bg-white border-[#E6E7EF] text-[#292A33] font-[600] shadow-[0_10px_28px_rgba(41,42,51,0.07)]"
                      : "bg-[#F1F1FB]/75 border-transparent text-[#292A33] hover:border-[#E6E7EF] hover:bg-white font-[500]"
                  }`}
                >
                  <span className="text-[13px] lg:text-[14px] leading-snug">
                    همه محصولات
                  </span>
                </button>

                {quickCategories.slice(0, 4).map((cat) => {
                  const isActive = filters.category?.includes(cat.name);
                  return (
                    <button
                      key={cat.id}
                      type="button"
                      onClick={() => {
                        const nextCats = isActive ? [] : [cat.name];
                        setFilters((prev) => ({ ...prev, category: nextCats }));
                        setPage(1);
                      }}
                      className={`h-[72px] sm:h-[96px] lg:h-[108px] px-3 rounded-[16px] border transition-all duration-200 flex flex-col items-center justify-center text-center cursor-pointer ${
                        isActive
                          ? "bg-white border-[#E6E7EF] text-[#292A33] font-[600] shadow-[0_10px_28px_rgba(41,42,51,0.07)]"
                          : "bg-[#F1F1FB]/75 border-transparent text-[#292A33] hover:border-[#E6E7EF] hover:bg-white font-[500]"
                      }`}
                    >
                      <span className="text-[13px] lg:text-[14px] leading-snug">
                        {cat.name}
                      </span>
                    </button>
                  );
                })}
              </div>
            )}
          </div>
        )}

        {/* Full-Width Empty Search Result State (Matches Figma 1442:7896) */}
        {isPureSearchEmpty ? (
          <section
            aria-label="نتیجه‌ای یافت نشد"
            className="w-full min-h-[352px] bg-white border border-[#E6E7EF] rounded-[20px] px-5 py-12 flex flex-col items-center justify-center text-center gap-4"
          >
            <EmptySearchFolderIllustration />
            <h2 className="text-[17px] sm:text-[19px] font-[700] text-[#292A33]">
              کالایی با این عنوان پیدا نکردیم!
            </h2>
            <p className="text-[13px] text-[#6F7285] max-w-[460px] leading-[1.9]">
              برای عبارت{" "}
              <strong className="text-[#292A33]">«{trimmedQuery}»</strong>{" "}
              محصولی در فروشگاه موجود نیست. می‌توانید عبارت دیگری جستجو کنید یا
              درخواست تامین آن را برای تیم دای‌تک ثبت نمایید.
            </p>
            <div className="flex flex-wrap items-center justify-center gap-3 pt-2">
              <Link
                href="/store"
                className="h-[44px] px-5 rounded-[10px] border border-[#E6E7EF] bg-white hover:border-[#F57313] hover:text-[#F57313] text-[#292A33] text-[13px] font-[500] inline-flex items-center justify-center transition-colors"
              >
                مشاهده همه محصولات
              </Link>
              <Link
                href={`/product-request?name=${encodeURIComponent(
                  trimmedQuery
                )}`}
                className="h-[44px] px-5 rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] text-white text-[13px] font-[500] inline-flex items-center justify-center transition-colors"
              >
                ثبت درخواست محصول ناموجود
              </Link>
            </div>
          </section>
        ) : (
          /* Main Archive Layout: Sidebar + Product Grid */
          <div className="flex flex-col lg:flex-row items-start gap-5">
            {/* Mobile/Tablet Filter Toggle */}
            <div className="lg:hidden w-full flex items-center justify-between">
              <button
                type="button"
                onClick={() => setMobileFiltersOpen((v) => !v)}
                className="w-full py-2.5 px-3.5 sm:px-4 rounded-[12px] bg-white border border-[#E6E7EF] text-[#292A33] text-[12px] sm:text-[13px] font-[500] flex items-center justify-between gap-2 text-right cursor-pointer yekanImp"
              >
                <span className="min-w-0 truncate">
                  فیلترهای جستجو (دسته‌بندی، برند، قیمت)
                </span>
                <span className="text-[#F57313] shrink-0 whitespace-nowrap">
                  {mobileFiltersOpen ? "بستن ▴" : "مشاهده ▾"}
                </span>
              </button>
            </div>

            {/* Filter Sidebar (255px Desktop) */}
            <aside
              className={`${
                mobileFiltersOpen ? "block" : "hidden"
              } lg:block w-full lg:w-[255px] shrink-0 space-y-4`}
            >
              <FilterSidebar
                filters={filters}
                onFiltersChange={(newFilters) => {
                  setFilters(
                    defaultDiscounted
                      ? { ...newFilters, onlyDiscounted: true }
                      : newFilters
                  );
                  setPage(1);
                }}
                onResetAll={resetAllFilters}
                hasActiveFilters={hasActiveFilters}
                maxPriceBound={maxPriceBound}
              />
            </aside>

            {/* Product Area */}
            <main className="w-full flex-1 min-w-0 space-y-5">
              {/* Active Filter Chips */}
              {filters.onlyDiscounted && mode !== "offers" && (
                <div className="flex items-center justify-between bg-[#FFF3EB] border border-[#F57313]/25 rounded-[10px] px-3.5 py-2 text-[12px]">
                  <span className="text-[#292A33]">
                    نمایش{" "}
                    <strong className="text-[#F57313]">
                      تخفیف‌های شگفت‌انگیز
                    </strong>
                  </span>
                  <button
                    type="button"
                    onClick={() => {
                      setFilters((prev) => ({ ...prev, onlyDiscounted: false }));
                      setPage(1);
                      router.replace("/store");
                    }}
                    className="text-[11px] text-[#F57313] hover:underline cursor-pointer"
                  >
                    حذف فیلتر ✕
                  </button>
                </div>
              )}

              {filters.tag && (
                <div className="flex items-center justify-between bg-[#FFF3EB] border border-[#F57313]/25 rounded-[10px] px-3.5 py-2 text-[12px]">
                  <span className="text-[#292A33]">
                    فیلتر برچسب:{" "}
                    <strong className="text-[#F57313]">«{filters.tag}»</strong>
                  </span>
                  <button
                    type="button"
                    onClick={() => {
                      setFilters((prev) => ({ ...prev, tag: "" }));
                      setPage(1);
                      router.replace("/store");
                    }}
                    className="text-[11px] text-[#F57313] hover:underline cursor-pointer"
                  >
                    حذف برچسب ✕
                  </button>
                </div>
              )}

              {filters.brand?.length > 0 && (
                <div className="flex items-center justify-between bg-[#F1F1FB] border border-[#E6E7EF] rounded-[12px] px-4 py-2.5 text-[13px]">
                  <span className="text-[#292A33]">
                    محصولات برند:{" "}
                    <strong className="text-[#F57313]">
                      «{filters.brand.join("، ")}»
                    </strong>
                  </span>
                  <button
                    type="button"
                    onClick={() => {
                      setFilters((prev) => ({ ...prev, brand: [] }));
                      setPage(1);
                      if (categoryParam) {
                        router.replace(
                          `/store?category=${encodeURIComponent(categoryParam)}`
                        );
                      } else if (mode === "store") {
                        router.replace("/store");
                      }
                    }}
                    className="text-xs text-[#F57313] hover:underline cursor-pointer"
                  >
                    حذف فیلتر برند ✕
                  </button>
                </div>
              )}

              {trimmedQuery && mode !== "search" && (
                <div className="flex items-center justify-between bg-[#FFF3EB] border border-[#F57313]/30 rounded-[12px] px-4 py-2.5 text-[13px]">
                  <span className="text-[#292A33]">
                    نتایج جستجو برای:{" "}
                    <strong className="text-[#F57313]">«{trimmedQuery}»</strong>
                  </span>
                  <button
                    type="button"
                    onClick={() => {
                      setFilters((prev) => ({ ...prev, search: "" }));
                      setPage(1);
                      if (categoryParam) {
                        router.replace(
                          `/store?category=${encodeURIComponent(categoryParam)}`
                        );
                      } else {
                        router.replace("/store");
                      }
                    }}
                    className="text-xs text-[#F57313] hover:underline cursor-pointer"
                  >
                    پاک کردن جستجو ✕
                  </button>
                </div>
              )}

              {/* Sort & Result Count */}
              <div className="flex flex-col sm:flex-row flex-wrap items-start sm:items-center justify-between gap-3">
                <SortTabs
                  current={sort}
                  onChange={(val) => {
                    setSort(val);
                    setPage(1);
                  }}
                />
                <ResultHeader total={pagination.totalItems} />
              </div>

              {isLoading ? (
                <div className="grid grid-cols-2 md:grid-cols-3 xl:grid-cols-4 gap-3 sm:gap-4">
                  {[0, 1, 2, 3, 4, 5, 6, 7].map((i) => (
                    <div
                      key={i}
                      className="h-[296px] sm:h-[360px] rounded-[14px] sm:rounded-[18px] bg-[#F1F1FB] animate-pulse"
                    />
                  ))}
                </div>
              ) : isError ? (
                <div className="text-center text-red-500 py-20 bg-white border border-[#E6E7EF] rounded-[18px]">
                  خطا در دریافت اطلاعات از سرور
                </div>
              ) : products.length === 0 ? (
                <div className="text-center text-[#6F7285] py-14 bg-white border border-[#E6E7EF] rounded-[18px] flex flex-col items-center gap-4 px-4">
                  <EmptySearchFolderIllustration />
                  <p className="text-[16px] font-[700] text-[#292A33]">
                    کالایی با این مشخصات پیدا نکردیم!
                  </p>
                  <div className="flex flex-wrap items-center justify-center gap-3">
                    {hasActiveFilters && (
                      <button
                        type="button"
                        onClick={resetAllFilters}
                        className="px-5 py-2.5 rounded-[10px] bg-[#FFF3EB] text-[#F57313] text-[13px] font-[500] cursor-pointer"
                      >
                        حذف همه فیلترها
                      </button>
                    )}
                    <Link
                      href={
                        trimmedQuery
                          ? `/product-request?name=${encodeURIComponent(
                              trimmedQuery
                            )}`
                          : "/product-request"
                      }
                      className="px-5 py-2.5 rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] text-white text-[13px] font-[500] transition-colors"
                    >
                      ثبت درخواست محصول ناموجود
                    </Link>
                  </div>
                </div>
              ) : (
                <>
                  <ProductGrid products={products} />
                  {pagination.totalPages > 1 && (
                    <PaginationPills
                      page={page}
                      count={pagination.totalPages || 1}
                      onChange={(val) => setPage(val)}
                    />
                  )}
                </>
              )}
            </main>
          </div>
        )}
      </div>
    </div>
  );
}
