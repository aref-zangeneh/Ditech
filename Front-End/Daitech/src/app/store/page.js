'use client'

import { Suspense, useEffect, useState } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { useProducts } from "@/hooks/useProducts";
import ProductGrid from "@/../components/store/ProductGrid.js";
import PaginationPills from "@/../components/store/PaginationPills";
import SortTabs from "@/../components/store/SortTabs";
import ResultHeader from "../../../components/store/ResultHeader";
import FilterSidebar from "@/../components/store/FilterSidebar";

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
    const initialMax = Number.isFinite(maxPriceParam) && maxPriceParam > 0 ? maxPriceParam : 200000000;
    const qParam = searchParams.get("q") || searchParams.get("search") || "";
    const sortParam = searchParams.get("sort");
    const validSorts = ["latest", "bestseller", "cheap", "expensive", "recommended"];
    const initialSort = sortParam && validSorts.includes(sortParam) ? sortParam : "latest";

    const [page, setPage] = useState(1);
    const [sort, setSort] = useState(initialSort);
    const [mobileFiltersOpen, setMobileFiltersOpen] = useState(false);

    useEffect(() => {
        if (sortParam && validSorts.includes(sortParam)) {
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
                : { min: 0, max: 200000000 },
            onlyDiscounted: discountedParam,
        }));
        setPage(1);
    }, [categoryParam, brandParam, tagParam, qParam, discountedParam, hasPriceParam, initialMin, initialMax]);

    const { data, isLoading, isError } = useProducts({ page, sort, filters });

    const products = data?.products || [];
    const pagination = data?.pagination || { totalItems: 0, totalPages: 1 };

    return (
        <div className="container mx-auto p-4">
            <div className="flex flex-col lg:flex-row gap-6">
                {/* Mobile/Tablet Filter Toggle */}
                <div className="lg:hidden flex items-center justify-between">
                    <button
                        type="button"
                        onClick={() => setMobileFiltersOpen((v) => !v)}
                        className="w-full py-2.5 px-4 rounded-[12px] bg-white border border-[#E6E7EF] text-[#292A33] text-[13px] font-[500] flex items-center justify-between cursor-pointer yekanImp"
                    >
                        <span>فیلترهای جستجو (دسته‌بندی، برند، قیمت)</span>
                        <span className="text-[#F57313]">{mobileFiltersOpen ? "بستن ▴" : "مشاهده ▾"}</span>
                    </button>
                </div>

                {/* Filter Sidebar */}
                <aside className={`${mobileFiltersOpen ? "block" : "hidden"} lg:block w-full lg:w-1/4 space-y-4`}>
                    <FilterSidebar
                        filters={filters}
                        onFiltersChange={(newFilters) => {
                            setFilters(newFilters);
                            setPage(1);
                        }}
                    />
                </aside>

                {/* Product Area */}
                <main className="w-full lg:w-3/4 space-y-6">
                    {filters.onlyDiscounted && (
                        <div className="flex items-center justify-between bg-[#FFF3EB] border border-[#F57313]/25 rounded-[10px] px-3.5 py-2 text-[12px] yekanImp">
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

                    {filters.brand?.length > 0 && (
                        <div className="flex items-center justify-between bg-[#F1F1FB] border border-[#E6E7EF] rounded-[12px] px-4 py-2.5 text-[13px] yekanImp">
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

                    {/* Sort & Result Count */}
                    <div className="flex flex-col sm:flex-row flex-wrap items-center justify-between gap-3">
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
                        <div className="text-center py-20 text-gray-400">در حال بارگذاری محصولات از سرور...</div>
                    ) : isError ? (
                        <div className="text-center text-red-500 py-20">خطا در دریافت اطلاعات از سرور</div>
                    ) : products.length === 0 ? (
                        <div className="text-center text-gray-500 py-20">محصولی با این فیلترها پیدا نشد</div>
                    ) : (
                        <>
                            <ProductGrid products={products} />
                            <PaginationPills
                                page={page}
                                count={pagination.totalPages || 1}
                                onChange={(val) => setPage(val)}
                            />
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
