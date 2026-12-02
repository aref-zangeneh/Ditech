"use client";

import React, { useState } from "react";
import Link from "next/link";
import { useParams } from "next/navigation";
import { Button } from "@mui/material";
import { useProduct } from "@/hooks/useProduct";
import { useProducts } from "@/hooks/useProducts";
import ProductGrid from "@/../components/store/ProductGrid";

export default function ProductDetailPage() {
  const params = useParams();
  const id = params?.id;

  const { data: product, isLoading, isError } = useProduct(id);
  const [qty, setQty] = useState(1);
  const [activeTab, setActiveTab] = useState("description");
  const [addedNotice, setAddedNotice] = useState(false);

  const { data: relatedData } = useProducts({
    page: 1,
    sort: "latest",
    filters: product?.category ? { category: [product.category] } : {},
  });

  const relatedProducts = (relatedData?.products || [])
    .filter((p) => String(p.id) !== String(id))
    .slice(0, 3);

  if (isLoading) {
    return (
      <div className="container mx-auto px-4 py-24 text-center text-[#6F7285] yekanImp">
        در حال بارگذاری اطلاعات محصول...
      </div>
    );
  }

  if (isError || !product) {
    return (
      <div className="container mx-auto px-4 py-24 text-center space-y-4 yekanImp">
        <p className="text-red-500 text-lg">محصول مورد نظر یافت نشد.</p>
        <Link
          href="/store"
          className="inline-block px-6 py-3 rounded-xl bg-[#F57313] text-white text-sm hover:opacity-90"
        >
          بازگشت به فروشگاه
        </Link>
      </div>
    );
  }

  const effectivePrice = Number(product.effectivePrice || product.off || product.price || 0);
  const originalPrice = Number(product.price || 0);
  const hasDiscount = Boolean(product.off && originalPrice > effectivePrice);

  const handleAddToCart = () => {
    setAddedNotice(true);
    setTimeout(() => setAddedNotice(false), 2500);
  };

  return (
    <div className="container mx-auto px-4 py-6 space-y-8 yekanImp">
      {/* Breadcrumb */}
      <nav className="flex flex-wrap items-center gap-2 text-[13px] text-[#6F7285]">
        <Link href="/" className="hover:text-[#F57313]">
          صفحه اصلی
        </Link>
        <span>/</span>
        <Link href="/store" className="hover:text-[#F57313]">
          فروشگاه
        </Link>
        {product.category && (
          <>
            <span>/</span>
            <Link
              href={`/store?category=${encodeURIComponent(product.category)}`}
              className="hover:text-[#F57313]"
            >
              {product.category}
            </Link>
          </>
        )}
        <span>/</span>
        <span className="text-[#292A33] font-[500]">{product.title}</span>
      </nav>

      {/* Main Product Section */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 bg-white border border-[#E6E7EF] rounded-2xl p-6">
        {/* Product Image */}
        <div className="lg:col-span-5 flex flex-col items-center justify-center bg-[#F9F9FD] rounded-2xl p-6 relative min-h-[340px]">
          {product.offPercent && (
            <div className="absolute top-4 right-4 bg-[#F57313] text-white rounded-xl px-3 py-1.5 text-center faNumImp">
              <div className="text-sm font-bold">{product.offPercent}%</div>
              <div className="text-[11px]">تخفیف</div>
            </div>
          )}
          {product.badge && (
            <div className="absolute top-4 left-4 bg-[#FFF3EB] text-[#F57313] border border-[#F57313]/30 rounded-xl px-3 py-1 text-xs font-medium">
              {product.badge}
            </div>
          )}
          <img
            src={product.image || "/images/blog1.png"}
            alt={product.title}
            className="max-h-[300px] w-auto object-contain"
          />
        </div>

        {/* Product Info */}
        <div className="lg:col-span-4 flex flex-col justify-between space-y-5">
          <div className="space-y-3">
            <h1 className="text-xl lg:text-2xl font-[600] text-[#292A33] leading-relaxed">
              {product.title}
            </h1>

            <div className="flex flex-wrap items-center gap-3 text-[13px] text-[#6F7285]">
              {product.brand && (
                <span>
                  برند:{" "}
                  <strong className="text-[#292A33] font-[500]">{product.brand}</strong>
                </span>
              )}
              {product.category && (
                <>
                  <span className="text-[#E6E7EF]">|</span>
                  <Link
                    href={`/store?category=${encodeURIComponent(product.category)}`}
                    className="hover:text-[#F57313]"
                  >
                    دسته‌بندی:{" "}
                    <strong className="text-[#292A33] font-[500]">{product.category}</strong>
                  </Link>
                </>
              )}
              {product.sku && (
                <>
                  <span className="text-[#E6E7EF]">|</span>
                  <span className="faNum">کد محصول: {product.sku}</span>
                </>
              )}
            </div>

            {product.point > 0 && (
              <div className="inline-flex items-center gap-1.5 bg-[#FFF9EB] text-[#D97706] px-3 py-1 rounded-lg text-xs faNum">
                <span>★</span>
                <span>امتیاز کاربران: {product.point} از ۵</span>
              </div>
            )}
          </div>

          {/* Key Features / Specs Summary */}
          <div className="bg-[#F1F1FB] rounded-xl p-4 space-y-2.5 text-[13px]">
            <div className="font-[600] text-[#292A33] mb-1">ویژگی‌های کلیدی</div>
            <div className="flex justify-between">
              <span className="text-[#6F7285]">وضعیت گارانتی</span>
              <span className="text-[#292A33] font-[500]">
                {product.hasWarranty ? "گارانتی اصالت و سلامت فیزیکی دای‌تک" : "گارانتی استاندارد"}
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[#6F7285]">وضعیت موجودی</span>
              <span
                className={`font-[500] faNum ${
                  product.isOutOfStock ? "text-red-500" : "text-green-600"
                }`}
              >
                {product.isOutOfStock
                  ? "ناموجود"
                  : `موجود در انبار (${product.stockQuantity} عدد)`}
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[#6F7285]">ارسال</span>
              <span className="text-[#292A33] font-[500]">ارسال سریع به سراسر کشور</span>
            </div>
          </div>
        </div>

        {/* Buy Box */}
        <div className="lg:col-span-3 flex flex-col justify-between bg-[#F9F9FD] border border-[#E6E7EF] rounded-2xl p-5 space-y-5">
          <div className="space-y-3">
            <div className="text-xs text-[#6F7285]">فروشنده: فروشگاه دای‌تک</div>

            <div className="border-t border-[#E6E7EF] pt-4 space-y-1">
              {hasDiscount && (
                <div className="flex items-center justify-between text-xs text-gray-400">
                  <span>قیمت قبل از تخفیف</span>
                  <span className="line-through faNum">
                    {originalPrice.toLocaleString()} تومان
                  </span>
                </div>
              )}
              <div className="flex items-center justify-between">
                <span className="text-sm text-[#6F7285]">قیمت</span>
                <span className="text-xl font-[700] text-[#F57313] faNum">
                  {effectivePrice.toLocaleString()} تومان
                </span>
              </div>
            </div>

            {!product.isOutOfStock && (
              <div className="flex items-center justify-between pt-2">
                <span className="text-xs text-[#6F7285]">تعداد</span>
                <div className="flex items-center gap-3 bg-white border border-[#E6E7EF] rounded-xl px-3 py-1">
                  <button
                    type="button"
                    onClick={() =>
                      setQty((q) => Math.min(product.stockQuantity || 10, q + 1))
                    }
                    className="text-lg text-[#F57313] px-1 cursor-pointer"
                  >
                    +
                  </button>
                  <span className="text-sm font-medium faNum min-w-[20px] text-center">
                    {qty}
                  </span>
                  <button
                    type="button"
                    onClick={() => setQty((q) => Math.max(1, q - 1))}
                    className="text-lg text-[#6F7285] px-1 cursor-pointer"
                  >
                    -
                  </button>
                </div>
              </div>
            )}
          </div>

          <div className="space-y-2">
            <Button
              variant="contained"
              color="warning"
              disabled={product.isOutOfStock}
              onClick={handleAddToCart}
              className="w-full h-[48px] rounded-xl! shadow-none! yekanImp text-[14px]!"
            >
              {product.isOutOfStock ? "ناموجود" : "افزودن به سبد خرید"}
            </Button>

            {addedNotice && (
              <div className="text-center text-xs text-green-600 bg-green-50 border border-green-200 rounded-xl py-2">
                به سبد خرید اضافه شد —{" "}
                <Link href="/cart" className="underline font-bold">
                  مشاهده سبد خرید
                </Link>
              </div>
            )}

            <div className="text-[12px] text-[#6F7285] text-center pt-1">
              مشاوره خرید: <span className="faNum font-medium text-[#292A33]">۰۲۱-۹۱۳۱۴۰۱۴</span>
            </div>
          </div>
        </div>
      </div>

      {/* Tabs: Description & Specifications */}
      <div className="bg-white border border-[#E6E7EF] rounded-2xl p-6 space-y-4">
        <div className="flex gap-4 border-b border-[#E6E7EF] pb-3 text-sm">
          <button
            type="button"
            onClick={() => setActiveTab("description")}
            className={`pb-2 px-2 cursor-pointer transition-colors ${
              activeTab === "description"
                ? "text-[#F57313] border-b-2 border-[#F57313] font-[600]"
                : "text-[#6F7285]"
            }`}
          >
            نقد و بررسی
          </button>
          <button
            type="button"
            onClick={() => setActiveTab("specs")}
            className={`pb-2 px-2 cursor-pointer transition-colors ${
              activeTab === "specs"
                ? "text-[#F57313] border-b-2 border-[#F57313] font-[600]"
                : "text-[#6F7285]"
            }`}
          >
            مشخصات فنی
          </button>
        </div>

        {activeTab === "description" ? (
          <div className="text-sm text-[#292A33] leading-8">
            {product.description || `${product.title} با تضمین اصالت و کیفیت از فروشگاه دای‌تک.`}
          </div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 gap-3 text-sm">
            <div className="flex justify-between bg-[#F9F9FD] rounded-xl px-4 py-3">
              <span className="text-[#6F7285]">نام محصول</span>
              <span className="text-[#292A33] font-[500]">{product.title}</span>
            </div>
            <div className="flex justify-between bg-[#F9F9FD] rounded-xl px-4 py-3">
              <span className="text-[#6F7285]">برند</span>
              <span className="text-[#292A33] font-[500]">{product.brand || "دای‌تک"}</span>
            </div>
            <div className="flex justify-between bg-[#F9F9FD] rounded-xl px-4 py-3">
              <span className="text-[#6F7285]">دسته‌بندی</span>
              <span className="text-[#292A33] font-[500]">{product.category || "-"}</span>
            </div>
            <div className="flex justify-between bg-[#F9F9FD] rounded-xl px-4 py-3">
              <span className="text-[#6F7285]">کد کالا (SKU)</span>
              <span className="text-[#292A33] font-[500] faNum">{product.sku || "-"}</span>
            </div>
          </div>
        )}
      </div>

      {/* Related Products */}
      {relatedProducts.length > 0 && (
        <section className="space-y-4">
          <div className="flex items-center gap-2">
            <div className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]" />
            <h2 className="text-lg font-[600] text-[#292A33]">محصولات مشابه</h2>
          </div>
          <ProductGrid products={relatedProducts} />
        </section>
      )}
    </div>
  );
}
