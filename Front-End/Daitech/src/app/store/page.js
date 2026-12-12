'use client'

import { Suspense, useEffect, useState } from "react";
import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useProducts } from "@/hooks/useProducts";
import { useCategories } from "@/hooks/useCategories";
import ProductGrid from "@/../components/store/ProductGrid.js";
import PaginationPills from "@/../components/store/PaginationPills";
import SortTabs from "@/../components/store/SortTabs";
import ResultHeader from "../../../components/store/ResultHeader";
import FilterSidebar from "@/../components/store/FilterSidebar";

const VALID_SORTS = ["latest", "bestseller", "cheap", "expensive", "recommended"];

function StoreContent() {
    const router = useRouter();
    const searchParams = useSearchParams();
    const categoryParam = searchParams.get("category");
    const brandParam = searchParams.get("brand");
    const tagParam = searchParams.get("tag") || "";
    const discountedParam = searchParams.get("discounted") === "true";
    const minPriceParam = Number(searchParams.get("min_price"));
    const maxPriceParam = Number(searchParams.get("max_price"));
    const hasPriceParam =
        searchParams.has("min_price") || searchParams.has("max_price");
    const initialMin = Number.isFinite(minPriceParam) && minPriceParam > 0 ? minPriceParam : 0;
    const initialMax = Number.isFinite(maxPriceParam) && maxPriceParam > 0 ? maxPriceParam : undefined;
    const qParam = searchParams.get("q") || searchParams.get("search") || "";
    const sortParam = searchParams.get("sort");
    const initialSort = sortParam && VALID_SORTS.includes(sortParam) ? sortParam : "latest";

    const [page, setPage] = useState(1);
    const [sort, setSort] = useState(initialSort);
    const [mobileFiltersOpen, setMobileFiltersOpen] = useState(false);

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
        inStock: false,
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
    }, [categoryParam, brandParam, tagParam, qParam, discountedParam, hasPriceParam, initialMin, initialMax]);

    const { data: categories = [] } = useCategories({ topMenuOnly: true });
    const { data, isLoading, isError } = useProducts({ page, sort, filters });

    const products = Array.isArray(data?.products) ? data.products : [];
    const pagination = data?.pagination || { totalItems: 0, totalPages: 1 };
    const maxPriceBound = Number(data?.facets?.maxPrice) > 0 ? Number(data.facets.maxPrice) : 160000000;

    const quickCategories = Array.isArray(categories) ? categories.slice(0, 5) : [];

    const hasPriceFilter =
        (Number(filters.price?.min) > 0) ||
        (filters.price?.max !== undefined && Number(filters.price?.max) > 0 && Number(filters.price?.max) < maxPriceBound);

    const hasActiveFilters = Boolean(
        filters.search?.trim() ||
        filters.category?.length > 0 ||
        filters.brand?.length > 0 ||
        filters.tag ||
        filters.inStock ||
        filters.hasWarranty ||
        filters.onlyDiscounted ||
        hasPriceFilter
    );

    const resetAllFilters = () => {
        setFilters({
            search: "",
            category: [],
            brand: [],
            tag: "",
            price: { min: 0, max: undefined },
            inStock: false,
            hasWarranty: false,
            onlyDiscounted: false,
        });
        setSort("latest");
        setPage(1);
        router.replace("/store");
    };

    const pageHeading = filters.category?.length === 1
        ? filters.category[0]
        : filters.brand?.length === 1
            ? `محصولات برند ${filters.brand[0]}`
            : filters.tag
                ? `مجموعه ${filters.tag}`
                : filters.onlyDiscounted
                    ? "تخفیف‌های شگفت‌انگیز"
                    : "ویدیو پروژکتور و محصولات دای‌تک";

    return (
        <div className="w-full max-w-[1340px] mx-auto px-4 py-6 yekanImp">
            {/* Figma 457:1028 — Breadcrumb Pill */}
            <nav
                aria-label="مسیر صفحه"
                className="inline-flex flex-wrap items-center gap-2 bg-white border border-[#E6E7EF] rounded-[10px] px-3.5 py-2 text-[12px] text-[#6F7285] mb-5"
            >
                <Link href="/" className="hover:text-[#F57313] transition-colors">
                    صفحه اصلی
                </Link>
                <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" className="text-[#9CA0B5] shrink-0"><path d="m15 18-6-6 6-6" /></svg>
                <Link
                    href="/store"
                    onClick={(e) => {
                        if (hasActiveFilters) {
                            e.preventDefault();
                            resetAllFilters();
                        }
                    }}
                    className={`transition-colors ${
                        filters.category?.length === 1 || filters.brand?.length === 1 || filters.tag
                            ? "hover:text-[#F57313]"
                            : "text-[#292A33] font-[500]"
                    }`}
                >
                    فروشگاه
                </Link>
                {(filters.category?.length === 1 || filters.brand?.length === 1 || filters.tag) && (
                    <>
                        <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" className="text-[#9CA0B5] shrink-0"><path d="m15 18-6-6 6-6" /></svg>
                        <span className="text-[#292A33] font-[500]">
                            {filters.category?.[0] || filters.brand?.[0] || filters.tag}
                        </span>
                    </>
                )}
            </nav>

            {/* Figma 457:1033 — Page Heading & Quick Category Cards */}
            <div className="flex flex-col gap-4 mb-8">
                <div className="flex items-center gap-2.5">
                    <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
                    <h1 className="font-[600] text-[18px] lg:text-[20px] text-[#292A33]">
                        {pageHeading}
                    </h1>
                </div>

                {quickCategories.length > 0 && (
                    <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3 sm:gap-4">
                        {/* Default Unfiltered "All Products" Card — Makes exact 5-card row matching Figma 457:1033 */}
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

            {/* Figma 457:1050 — Main Archive Layout: Sidebar + Product Grid */}
            <div className="flex flex-col lg:flex-row items-start gap-5">
                {/* Mobile/Tablet Filter Toggle */}
                <div className="lg:hidden w-full flex items-center justify-between">
                    <button
                        type="button"
                        onClick={() => setMobileFiltersOpen((v) => !v)}
                        className="w-full py-2.5 px-3.5 sm:px-4 rounded-[12px] bg-white border border-[#E6E7EF] text-[#292A33] text-[12px] sm:text-[13px] font-[500] flex items-center justify-between gap-2 text-right cursor-pointer yekanImp"
                    >
                        <span className="min-w-0 truncate">فیلترهای جستجو (دسته‌بندی، برند، قیمت)</span>
                        <span className="text-[#F57313] shrink-0 whitespace-nowrap">
                            {mobileFiltersOpen ? "بستن ▴" : "مشاهده ▾"}
                        </span>
                    </button>
                </div>

                {/* Filter Sidebar (Figma 457:1328 — 255px) */}
                <aside
                    className={`${
                        mobileFiltersOpen ? "block" : "hidden"
                    } lg:block w-full lg:w-[255px] shrink-0 space-y-4`}
                >
                    <FilterSidebar
                        filters={filters}
                        onFiltersChange={(newFilters) => {
                            setFilters(newFilters);
                            setPage(1);
                        }}
                        onResetAll={resetAllFilters}
                        hasActiveFilters={hasActiveFilters}
                        maxPriceBound={maxPriceBound}
                    />
                </aside>

                {/* Product Area (Figma 457:1051) */}
                <main className="w-full flex-1 min-w-0 space-y-5">
                    {/* Active Filter Chips */}
                    {filters.onlyDiscounted && (
                        <div className="flex items-center justify-between bg-[#FFF3EB] border border-[#F57313]/25 rounded-[10px] px-3.5 py-2 text-[12px]">
                            <span className="text-[#292A33]">
                                نمایش <strong className="text-[#F57313]">تخفیف‌های شگفت‌انگیز</strong>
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
                                <strong className="text-[#F57313]">«{filters.brand.join("، ")}»</strong>
                            </span>
                            <button
                                type="button"
                                onClick={() => {
                                    setFilters((prev) => ({ ...prev, brand: [] }));
                                    setPage(1);
                                    if (categoryParam) {
                                        router.replace(`/store?category=${encodeURIComponent(categoryParam)}`);
                                    } else {
                                        router.replace("/store");
                                    }
                                }}
                                className="text-xs text-[#F57313] hover:underline cursor-pointer"
                            >
                                حذف فیلتر برند ✕
                            </button>
                        </div>
                    )}

                    {filters.search?.trim() && (
                        <div className="flex items-center justify-between bg-[#FFF3EB] border border-[#F57313]/30 rounded-[12px] px-4 py-2.5 text-[13px]">
                            <span className="text-[#292A33]">
                                نتایج جستجو برای:{" "}
                                <strong className="text-[#F57313]">«{filters.search.trim()}»</strong>
                            </span>
                            <button
                                type="button"
                                onClick={() => {
                                    setFilters((prev) => ({ ...prev, search: "" }));
                                    setPage(1);
                                    if (categoryParam) {
                                        router.replace(`/store?category=${encodeURIComponent(categoryParam)}`);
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

                    {/* Sort & Result Count (Figma 457:1052) */}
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
                        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-4">
                            {[0, 1, 2, 3, 4, 5, 6, 7].map((i) => (
                                <div
                                    key={i}
                                    className="h-[360px] rounded-[18px] bg-[#F1F1FB] animate-pulse"
                                />
                            ))}
                        </div>
                    ) : isError ? (
                        <div className="text-center text-red-500 py-20 bg-white border border-[#E6E7EF] rounded-[18px]">
                            خطا در دریافت اطلاعات از سرور
                        </div>
                    ) : products.length === 0 ? (
                        <div className="text-center text-[#6F7285] py-16 bg-white border border-[#E6E7EF] rounded-[18px] flex flex-col items-center gap-4">
                            <p className="text-[15px] font-[500] text-[#292A33]">
                                محصولی با این فیلترها پیدا نشد
                            </p>
                            {hasActiveFilters && (
                                <button
                                    type="button"
                                    onClick={resetAllFilters}
                                    className="px-5 py-2 rounded-[10px] bg-[#FFF3EB] text-[#F57313] text-[13px] font-[500] cursor-pointer"
                                >
                                    حذف همه فیلترها
                                </button>
                            )}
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
        </div>
    );
}

export default function ProductsPage() {
    return (
        <Suspense fallback={<div className="text-center py-20 text-gray-400">در حال بارگذاری فروشگاه...</div>}>
            <StoreContent />
        </Suspense>
    );
}
