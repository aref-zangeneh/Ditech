'use client'

import {useState} from "react";
import Head from "next/head";
import {useProducts} from "@/hooks/useProducts";
import ProductGrid from "@/../components/store/ProductGrid.js";
import PaginationPills from "@/../components/store/PaginationPills";
import SortTabs from "@/../components/store/SortTabs";
import ResultHeader from "../../../components/store/ResultHeader";
import FilterSidebar from "@/../components/store/FilterSidebar";

export default function ProductsPage() {
    const [page, setPage] = useState(1);
    const [sort, setSort] = useState("latest");

    const [filters, setFilters] = useState({
        category: [],
        price: {min: 0, max: 80000000},
        inStock: false,
        hasWarranty: false,
    });

    const {data, isLoading, isError} = useProducts({page, sort, filters});

    const products = data?.products || [];
    const pagination = data?.pagination || {totalItems: 0, totalPages: 1};
    const sampleRow = [
        {
            id: 1,
            title: "پروژکتور خانگی اپتما HD28E",
            image: "/images/blog1.png",
            price: 154900000,
            badge: "پرفروش",
            isOutOfStock: false,
            hasWarranty: true,
            category: "پروژکتور خانگی",
            brand: "اپتما",
            offPercent: 23,
            point: 3.2,
            off: 100900000
        },
        {
            id: 2,
            title: "پروژکتور جیبی شیائومی Mi Smart Projector",
            image: "/images/blog4.png",
            price: 12900000,
            badge: "پیشنهاد دایتک",
            isOutOfStock: false,
            hasWarranty: true,
            category: "پروژکتور خانگی",
            brand: "شیائومی",
        },
        {
            id: 3,
            title: "پروژکتور سالنی BenQ TH685",
            image: "/images/blog3.png",
            price: 19500000,
            badge: "",
            isOutOfStock: true,
            hasWarranty: false,
            category: "پروژکتور سالنی",
            offPercent: 23,
            off: 100900000,
            brand: "بنکیو",
        },
        {
            id: 4,
            title: "پروژکتور اداری اپتما W400LVe",
            image: "/images/blog2.png",
            price: 13900000,
            badge: "",
            isOutOfStock: false,
            hasWarranty: true,
            category: "پروژکتور اداری",
            brand: "اپتما",
        },
        {
            id: 5,
            title: "ویدئو پروژکتور Epson EB-E10",
            image: "/images/blog1.png",
            price: 17800000,
            badge: "پرفروش",
            isOutOfStock: false,
            hasWarranty: false,
            category: "پروژکتور اداری",
            brand: "اپسون",
        },
        {
            id: 6,
            title: "پروژکتور اداری اپتما W400LVe",
            image: "/images/blog2.png",
            price: 13900000,
            badge: "",
            isOutOfStock: false,
            hasWarranty: true,
            category: "پروژکتور اداری",
            brand: "اپتما",
        },
        {
            id: 7,
            title: "ویدئو پروژکتور Epson EB-E10",
            image: "/images/blog1.png",
            price: 17800000,
            badge: "پرفروش",
            isOutOfStock: false,
            hasWarranty: false,
            category: "پروژکتور اداری",
            brand: "اپسون",
        },
    ];
    return (
        <>
            <Head>
                <title>لیست محصولات | فروشگاه دایتک</title>
            </Head>

            <div className="container mx-auto p-4">
                <div className="flex flex-col lg:flex-row gap-6">
                    {/* Filter Sidebar */}
                    <aside className="w-full lg:w-1/4 space-y-4">
                        <FilterSidebar
                            filters={filters}
                            onFiltersChange={(newFilters) => {
                                setFilters(newFilters);
                                setPage(1); // reset page on filter change
                            }}
                        />
                    </aside>

                    {/* Product Area */}
                    <main className="w-full lg:w-3/4 space-y-6">
                        {/* Sort & Result Count */}
                        <div className="flex flex-col sm:flex-row flex-wrap items-center justify-between gap-3">
                            <SortTabs current={sort} onChange={(val) => {
                                setSort(val);
                                setPage(1);
                            }}/>
                            <ResultHeader total={pagination.totalItems}/>
                        </div>
                        <>
                            <ProductGrid products={sampleRow}/>
                            <PaginationPills
                                page={page}
                                count={10 || pagination.totalPages}
                                onChange={(val) => setPage(val)}
                            />
                        </>
                        {/*{isLoading ? (*/}
                        {/*    <div className="text-center py-20 text-gray-400">در حال بارگذاری...</div>*/}
                        {/*) : isError ? (*/}
                        {/*    <div className="text-center text-red-500 py-20">خطا در دریافت اطلاعات</div>*/}
                        {/*) : products.length === 0 ? (*/}
                        {/*    <div className="text-center text-gray-500 py-20">محصولی پیدا نشد</div>*/}
                        {/*) : (*/}
                        {/*    <>*/}
                        {/*        <ProductGrid products={products}/>*/}
                        {/*        <PaginationPills*/}
                        {/*            page={page}*/}
                        {/*            count={pagination.totalPages}*/}
                        {/*            onChange={(val) => setPage(val)}*/}
                        {/*        />*/}
                        {/*    </>*/}
                        {/*)}*/}
                    </main>
                </div>
            </div>
        </>
    );
}
