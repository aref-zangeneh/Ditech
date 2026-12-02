'use client'

import { Suspense, useEffect, useState } from "react";
import { useSearchParams } from "next/navigation";
import { useProducts } from "@/hooks/useProducts";
import ProductGrid from "@/../components/store/ProductGrid.js";
import PaginationPills from "@/../components/store/PaginationPills";
import SortTabs from "@/../components/store/SortTabs";
import ResultHeader from "../../../components/store/ResultHeader";
import FilterSidebar from "@/../components/store/FilterSidebar";

function StoreContent() {
    const searchParams = useSearchParams();
    const categoryParam = searchParams.get("category");

    const [page, setPage] = useState(1);
    const [sort, setSort] = useState("latest");

    const [filters, setFilters] = useState({
        search: "",
        category: categoryParam ? [categoryParam] : [],
        price: { min: 0, max: 200000000 },
        inStock: false,
        hasWarranty: false,
    });

    useEffect(() => {
        setFilters((prev) => ({
            ...prev,
            category: categoryParam ? [categoryParam] : [],
        }));
        setPage(1);
    }, [categoryParam]);

    const { data, isLoading, isError } = useProducts({ page, sort, filters });

    const products = data?.products || [];
    const pagination = data?.pagination || { totalItems: 0, totalPages: 1 };

    return (
        <div className="container mx-auto p-4">
            <div className="flex flex-col lg:flex-row gap-6">
                {/* Filter Sidebar */}
                <aside className="w-full lg:w-1/4 space-y-4">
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
