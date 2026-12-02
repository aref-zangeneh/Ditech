"use client";

import React, { useState } from "react";
import Link from "next/link";
import { useParams } from "next/navigation";
import { useProduct } from "@/hooks/useProduct";
import { useProducts } from "@/hooks/useProducts";
import ProductGrid from "@/../components/store/ProductGrid";

export default function ProductDetailPage() {
  const params = useParams();
  const id = params?.id;

  const { data: product, isLoading, isError } = useProduct(id);
  const [activeSection, setActiveSection] = useState("description");
  const [isFavorite, setIsFavorite] = useState(false);
  const [copied, setCopied] = useState(false);
  const [addedNotice, setAddedNotice] = useState(false);
  const [expandDesc, setExpandDesc] = useState(false);
  const [reviewText, setReviewText] = useState("");
  const [reviews, setReviews] = useState([
    {
      id: 1,
      author: "کاربر دای‌تک",
      date: "۱۴۰۴/۰۹/۱۰",
      buyer: true,
      text: "کیفیت تصویر و شدت روشنایی دستگاه فوق‌العاده است و ارسال دای‌تک بسیار سریع انجام شد.",
      likes: 12,
    },
  ]);

  const { data: relatedData } = useProducts({
    page: 1,
    sort: "latest",
    filters: product?.category ? { category: [product.category] } : {},
  });

  const relatedProducts = (relatedData?.products || [])
    .filter((p) => String(p.id) !== String(id))
    .slice(0, 4);

  if (isLoading) {
    return (
      <div className="max-w-[1340px] mx-auto px-4 py-24 text-center text-[#6F7285] yekanImp">
        در حال بارگذاری اطلاعات محصول...
      </div>
    );
  }

  if (isError || !product) {
    return (
      <div className="max-w-[1340px] mx-auto px-4 py-24 text-center space-y-4 yekanImp">
        <p className="text-red-500 text-lg">محصول مورد نظر یافت نشد.</p>
        <Link
          href="/store"
          className="inline-block px-6 py-3 rounded-[10px] bg-[#F57313] text-white text-sm hover:opacity-90"
        >
          بازگشت به فروشگاه
        </Link>
      </div>
    );
  }

  const effectivePrice = Number(product.effectivePrice || product.off || product.price || 0);
  const originalPrice = Number(product.price || 0);
  const hasDiscount = Boolean(product.off && originalPrice > effectivePrice);

  const handleCopyLink = () => {
    if (typeof window !== "undefined" && navigator.clipboard) {
      navigator.clipboard.writeText(window.location.href);
      setCopied(true);
      setTimeout(() => setCopied(false), 2000);
    }
  };

  const handleAddToCart = () => {
    setAddedNotice(true);
    setTimeout(() => setAddedNotice(false), 3000);
  };

  const handleSubmitReview = (e) => {
    e.preventDefault();
    if (!reviewText.trim()) return;
    setReviews((prev) => [
      {
        id: Date.now(),
        author: "شما",
        date: "امروز",
        buyer: false,
        text: reviewText.trim(),
        likes: 0,
      },
      ...prev,
    ]);
    setReviewText("");
  };

  const scrollToSection = (sectionId) => {
    setActiveSection(sectionId);
    const el = document.getElementById(`section-${sectionId}`);
    if (el) {
      el.scrollIntoView({ behavior: "smooth", block: "start" });
    }
  };

  const specRows = [
    { label: "نام محصول", value: product.title },
    { label: "برند سازنده", value: product.brand || "دای‌تک" },
    { label: "دسته‌بندی", value: product.category || "ویدئو پروژکتور" },
    { label: "شناسه کالا (SKU)", value: product.sku || `DT-${product.id}` },
    {
      label: "گارانتی",
      value: product.hasWarranty ? "گارانتی خدمات ۲۴ ماهه دای‌تک" : "گارانتی اصالت و سلامت فیزیکی",
    },
    {
      label: "وضعیت موجودی",
      value: product.isOutOfStock ? "ناموجود" : `موجود (${product.stockQuantity} عدد در انبار)`,
    },
  ];

  return (
    <div className="w-full yekanImp pb-14">
      {/* Hero Wrapper with subtle Figma #F1F1FB bottom band */}
      <div className="relative pt-5 pb-10">
        <div className="hidden lg:block absolute inset-x-0 bottom-0 h-[255px] bg-[#F1F1FB]/70 -z-10" />

        <div className="max-w-[1340px] mx-auto px-4 space-y-5">
          {/* Top Bar: Breadcrumb (Right) + Wishlist & Share (Left) */}
          <div className="flex flex-wrap items-center justify-between gap-3">
            {/* Breadcrumb Pill */}
            <nav className="bg-white border border-[#E6E7EF] rounded-[10px] px-3 py-2.5 flex flex-wrap items-center gap-2 text-[13px]">
              <Link href="/" className="text-[#292A33] hover:text-[#F57313]">
                صفحه اصلی
              </Link>
              <span className="text-[#6F7285]">‹</span>
              <Link href="/store" className="text-[#292A33] hover:text-[#F57313]">
                پروژکتور
              </Link>
              {product.category && (
                <>
                  <span className="text-[#6F7285]">‹</span>
                  <Link
                    href={`/store?category=${encodeURIComponent(product.category)}`}
                    className="text-[#292A33] hover:text-[#F57313]"
                  >
                    {product.category}
                  </Link>
                </>
              )}
              <span className="text-[#6F7285]">‹</span>
              <span className="text-[#6F7285]">{product.title}</span>
            </nav>

            {/* Wishlist & Copy Link Buttons */}
            <div className="flex items-center gap-2.5">
              <button
                type="button"
                onClick={() => setIsFavorite((v) => !v)}
                className={`bg-white border rounded-[10px] px-3 py-2.5 flex items-center gap-2 text-[13px] cursor-pointer transition-colors ${
                  isFavorite
                    ? "border-[#F57313] text-[#F57313] bg-[#FFF3EB]"
                    : "border-[#E6E7EF] text-[#292A33] hover:border-[#F57313]"
                }`}
              >
                <img src="/images/icon/favorite.svg" alt="favorite" className="w-5 h-5" />
                <span>{isFavorite ? "در علاقه‌مندی‌ها" : "اضافه به موردعلاقه"}</span>
              </button>

              <button
                type="button"
                onClick={handleCopyLink}
                title="کپی لینک محصول"
                className="bg-white border border-[#E6E7EF] hover:border-[#F57313] rounded-[10px] h-[44px] px-3 flex items-center justify-center gap-1.5 text-[12px] text-[#292A33] cursor-pointer"
              >
                <span>🔗</span>
                {copied && <span className="text-[#F57313]">کپی شد</span>}
              </button>
            </div>
          </div>

          {/* 3-Column Hero Card (matches Figma Frame 485) */}
          <div className="grid grid-cols-1 lg:grid-cols-12 gap-5 items-stretch">
            {/* Right Column: Product Image Gallery Card */}
            <div className="lg:col-span-3 bg-white border border-[#E6E7EF] rounded-[20px] p-5 relative flex flex-col items-center justify-center min-h-[380px]">
              {product.offPercent && (
                <div className="absolute top-5 right-5 bg-[#F57313] text-white rounded-[10px] w-[48px] h-[48px] flex flex-col items-center justify-center faNumImp">
                  <span className="text-[14px] font-bold leading-none">{product.offPercent}%</span>
                  <span className="text-[11px] font-light mt-0.5">تخفیف</span>
                </div>
              )}
              {product.badge && (
                <div className="absolute top-5 left-5 bg-[#FFF3EB] text-[#F57313] rounded-[8px] px-2.5 py-1 text-[11px] font-medium">
                  {product.badge}
                </div>
              )}
              <img
                src={product.image || "/images/blog1.png"}
                alt={product.title}
                className="max-h-[260px] w-auto object-contain mx-auto"
              />
            </div>

            {/* Center Column: Product Info & Key Features (matches Figma Surface 664px) */}
            <div className="lg:col-span-6 bg-white border border-[#E6E7EF] rounded-[20px] p-[28px] flex flex-col justify-between gap-6">
              {/* Top: Category/Brand Pills + Title + Satisfaction */}
              <div className="flex flex-col sm:flex-row justify-between items-start gap-4">
                <div className="space-y-3 flex-1">
                  {/* Pills */}
                  <div className="flex flex-wrap items-center gap-2">
                    {product.brand && (
                      <span className="bg-[#F1F1FB] text-[#292A33] rounded-[8px] px-3 py-1 text-[12px] font-medium">
                        {product.brand}
                      </span>
                    )}
                    {product.category && (
                      <Link
                        href={`/store?category=${encodeURIComponent(product.category)}`}
                        className="bg-[#F1F1FB] text-[#292A33] hover:text-[#F57313] rounded-[8px] px-3 py-1 text-[12px]"
                      >
                        {product.category}
                      </Link>
                    )}
                  </div>

                  {/* Title */}
                  <h1 className="text-[20px] lg:text-[22px] font-[600] text-[#292A33] leading-snug">
                    {product.title}
                  </h1>

                  {/* Satisfaction & Reviews link */}
                  <div className="flex flex-wrap items-center gap-3 text-[12px] text-[#6F7285] pt-1">
                    <span className="inline-flex items-center gap-1.5 bg-[#F1F1FB] rounded-[8px] px-2.5 py-1 text-[#292A33] faNum">
                      <span>👍</span>
                      <span>امتیاز {product.point || 4.5} از ۵</span>
                    </span>
                    <span className="text-[#E6E7EF]">|</span>
                    <button
                      type="button"
                      onClick={() => scrollToSection("reviews")}
                      className="text-[#F57313] hover:underline flex items-center gap-1 cursor-pointer"
                    >
                      <span>دیدگاه‌های کاربران ({reviews.length})</span>
                      <img src="/images/icon/arrow-left-orange.svg" alt="" className="w-2 h-2" />
                    </button>
                  </div>
                </div>

                {/* Gift Badge Box (from Figma Frame 534) */}
                {product.hasWarranty && (
                  <div className="bg-[#F9F9FD] border border-[#E6E7EF] rounded-[12px] p-2 w-[92px] shrink-0 text-center space-y-1.5">
                    <div className="bg-[#FFF3EB] text-[#F57313] rounded-[8px] py-1.5 px-1 flex flex-col items-center gap-1">
                      <img src="/images/icon/gift.svg" alt="gift" className="w-4 h-4" />
                      <span className="text-[10px] font-medium">به‌همراه هدیه</span>
                    </div>
                    <div className="text-[10px] text-[#6F7285] py-1">تضمین دای‌تک</div>
                  </div>
                )}
              </div>

              <div className="border-t border-[#E6E7EF]" />

              {/* 4 Key Spec Mini-Cards (matches Figma 4-column icon row) */}
              <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
                <div className="bg-[#F9F9FD] border border-[#E6E7EF]/70 rounded-[12px] p-3 flex flex-col items-center text-center gap-1.5">
                  <img src="/images/icon/hugeicons_colors.svg" alt="" className="w-5 h-5" />
                  <span className="text-[11px] text-[#6F7285]">برند</span>
                  <span className="text-[12px] font-[600] text-[#292A33]">{product.brand || "دای‌تک"}</span>
                </div>
                <div className="bg-[#F9F9FD] border border-[#E6E7EF]/70 rounded-[12px] p-3 flex flex-col items-center text-center gap-1.5">
                  <img src="/images/icon/maximize.svg" alt="" className="w-5 h-5" />
                  <span className="text-[11px] text-[#6F7285]">دسته‌بندی</span>
                  <span className="text-[12px] font-[600] text-[#292A33] truncate max-w-full">
                    {product.category || "پروژکتور"}
                  </span>
                </div>
                <div className="bg-[#F9F9FD] border border-[#E6E7EF]/70 rounded-[12px] p-3 flex flex-col items-center text-center gap-1.5">
                  <img src="/images/icon/lamp.svg" alt="" className="w-5 h-5" />
                  <span className="text-[11px] text-[#6F7285]">کد محصول</span>
                  <span className="text-[12px] font-[600] text-[#292A33] faNum truncate max-w-full">
                    {product.sku || `DT-${product.id}`}
                  </span>
                </div>
                <div className="bg-[#F9F9FD] border border-[#E6E7EF]/70 rounded-[12px] p-3 flex flex-col items-center text-center gap-1.5">
                  <img src="/images/icon/resize.svg" alt="" className="w-5 h-5" />
                  <span className="text-[11px] text-[#6F7285]">موجودی انبار</span>
                  <span className="text-[12px] font-[600] text-[#292A33] faNum">
                    {product.isOutOfStock ? "ناموجود" : `${product.stockQuantity} عدد`}
                  </span>
                </div>
              </div>

              {/* 4 Orange-check Highlights (matches Figma 2x2 bullet row) */}
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-2.5 text-[12px] text-[#292A33]">
                <div className="flex items-center gap-2">
                  <span className="w-2 h-2 rounded-full bg-[#F57313] shrink-0" />
                  <span>تضمین اصالت و سلامت فیزیکی کالا</span>
                </div>
                <div className="flex items-center gap-2">
                  <span className="w-2 h-2 rounded-full bg-[#F57313] shrink-0" />
                  <span>مشاوره تخصصی رایگان پیش از خرید</span>
                </div>
                <div className="flex items-center gap-2">
                  <span className="w-2 h-2 rounded-full bg-[#F57313] shrink-0" />
                  <span>ارسال سریع به سراسر کشور</span>
                </div>
                <div className="flex items-center gap-2">
                  <span className="w-2 h-2 rounded-full bg-[#F57313] shrink-0" />
                  <span>پشتیبانی و خدمات پس از فروش دای‌تک</span>
                </div>
              </div>
            </div>

            {/* Left Column: Buy Box Card (matches Figma 318px card 553:951) */}
            <div className="lg:col-span-3 bg-white border border-[#E6E7EF] rounded-[20px] p-[25px] flex flex-col justify-between gap-4">
              {/* Warranty & Stock rows */}
              <div className="space-y-3">
                <div className="flex items-center gap-3">
                  <div className="bg-[#FFF3EB] p-2 rounded-full shrink-0">
                    <img src="/images/icon/guaranty-orange.svg" alt="" className="w-5 h-5" />
                  </div>
                  <span className="text-[13px] text-[#292A33]">
                    {product.hasWarranty
                      ? "گارانتی خدمات ۲۴ ماهه دای‌تک"
                      : "تضمین سلامت فیزیکی کالا"}
                  </span>
                </div>

                <div className="border-t border-[#E6E7EF]" />

                <div className="flex items-center gap-3">
                  <div className="bg-[#FFF3EB] p-2 rounded-full shrink-0">
                    <img src="/images/icon/warehouse.svg" alt="" className="w-5 h-5" />
                  </div>
                  <span
                    className={`text-[13px] ${
                      product.isOutOfStock ? "text-red-500 font-medium" : "text-[#292A33]"
                    }`}
                  >
                    {product.isOutOfStock ? "ناموجود در انبار" : "موجود در انبار فروشگاه"}
                  </span>
                </div>
              </div>

              {/* Price + CTA + Guarantee + Points */}
              <div className="space-y-4 pt-2">
                <div className="flex items-center justify-between gap-2 flex-wrap">
                  {hasDiscount && (
                    <span className="text-[13px] text-[#6F7285] line-through faNum">
                      {originalPrice.toLocaleString()}
                    </span>
                  )}
                  <div className="flex items-baseline gap-1 text-[#F57313] mr-auto">
                    <span className="text-[22px] font-[700] faNum">
                      {effectivePrice.toLocaleString()}
                    </span>
                    <span className="text-[13px]">تومان</span>
                  </div>
                </div>

                <button
                  type="button"
                  disabled={product.isOutOfStock}
                  onClick={handleAddToCart}
                  className="w-full h-[50px] bg-[#F57313] hover:bg-[#e2650c] disabled:bg-gray-300 text-white rounded-[10px] flex items-center justify-center gap-2 text-[13px] font-[600] cursor-pointer transition-colors"
                >
                  <img
                    src="/images/icon/cart.svg"
                    alt=""
                    className="w-5 h-5 brightness-0 invert"
                  />
                  <span>{product.isOutOfStock ? "ناموجود" : "افزودن به سبد خرید"}</span>
                </button>

                {addedNotice && (
                  <div className="text-center text-[12px] text-green-700 bg-green-50 border border-green-200 rounded-[10px] py-2 px-2">
                    به سبد خرید اضافه شد —{" "}
                    <Link href="/cart" className="underline font-bold">
                      مشاهده سبد
                    </Link>
                  </div>
                )}

                <div className="flex items-center gap-2.5">
                  <div className="bg-[#F1F1FB] p-2 rounded-full shrink-0">
                    <img src="/images/icon/checked.svg" alt="" className="w-5 h-5" />
                  </div>
                  <p className="text-[11px] leading-[19px] text-[#6F7285]">
                    تمامی کالاهای این فروشگاه اورجینال و برند بوده و با گارانتی ارائه می‌شوند
                  </p>
                </div>

                <div className="bg-[#FFF3EB] rounded-[8px] px-3 py-2 flex items-center justify-center gap-1.5 text-[11px] text-[#F57313] faNum">
                  <img src="/images/icon/coin.svg" alt="" className="w-4 h-4" />
                  <span>با خرید این محصول ۱۲۰۰ امتیاز دریافت می‌کنید!</span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Main Content + Sticky Sidebar (matches Figma Frame 525) */}
      <div className="max-w-[1340px] mx-auto px-4 mt-8">
        <div className="flex flex-col lg:flex-row gap-6 items-start">
          {/* Right Sticky Sidebar (Anchor Tabs + Mini Buy Card) */}
          <aside className="w-full lg:w-[290px] lg:sticky lg:top-6 space-y-4 shrink-0">
            {/* Navigation Card */}
            <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-4 space-y-2">
              {[
                { key: "description", label: "توضیحات" },
                { key: "specs", label: "مشخصات فنی" },
                { key: "reviews", label: "دیدگاه‌ها" },
              ].map((tab) => (
                <button
                  key={tab.key}
                  type="button"
                  onClick={() => scrollToSection(tab.key)}
                  className={`w-full text-right px-4 py-3 rounded-[10px] text-[13px] cursor-pointer transition-colors ${
                    activeSection === tab.key
                      ? "bg-[#FFF3EB] text-[#F57313] font-[600]"
                      : "text-[#6F7285] hover:bg-[#F9F9FD] hover:text-[#292A33]"
                  }`}
                >
                  {tab.label}
                </button>
              ))}
            </div>

            {/* Sticky Mini Buy Box */}
            <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-4 space-y-4">
              <div className="flex items-center gap-3">
                <img
                  src={product.image || "/images/blog1.png"}
                  alt={product.title}
                  className="w-16 h-16 object-contain rounded-lg bg-[#F9F9FD] p-1 shrink-0"
                />
                <div className="min-w-0 space-y-1">
                  <p className="text-[12px] font-[500] text-[#292A33] line-clamp-2">
                    {product.title}
                  </p>
                  <p className="text-[13px] font-[700] text-[#F57313] faNum">
                    {effectivePrice.toLocaleString()} تومان
                  </p>
                </div>
              </div>

              <div className="border-t border-[#E6E7EF] pt-3 space-y-2 text-[12px] text-[#6F7285]">
                <div className="flex items-center gap-2">
                  <img src="/images/icon/guaranty-orange.svg" alt="" className="w-4 h-4" />
                  <span>گارانتی خدمات ۲۴ ماهه دای‌تک</span>
                </div>
                <div className="flex items-center gap-2">
                  <img src="/images/icon/warehouse.svg" alt="" className="w-4 h-4" />
                  <span>{product.isOutOfStock ? "ناموجود" : "موجود در انبار فروشگاه"}</span>
                </div>
              </div>

              <button
                type="button"
                disabled={product.isOutOfStock}
                onClick={handleAddToCart}
                className="w-full h-[44px] bg-[#F57313] hover:bg-[#e2650c] disabled:bg-gray-300 text-white rounded-[10px] text-[13px] font-[600] cursor-pointer"
              >
                {product.isOutOfStock ? "ناموجود" : "افزودن به سبد"}
              </button>
            </div>
          </aside>

          {/* Left Main Content Sections */}
          <div className="flex-1 w-full space-y-6">
            {/* 1. Description Card */}
            <section
              id="section-description"
              className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-4 scroll-mt-6"
            >
              <h2 className="text-[17px] font-[600] text-[#292A33]">{product.title}</h2>
              <div className="flex flex-col md:flex-row gap-6 items-start">
                <div className="flex-1 space-y-3 text-[13px] leading-8 text-[#6F7285]">
                  <p className={expandDesc ? "" : "line-clamp-4"}>
                    {product.description ||
                      `${product.title} یکی از باکیفیت‌ترین گزینه‌های موجود در دسته ${product.category || "ویدئو پروژکتور"} است که با تضمین اصالت و گارانتی تخصصی توسط فروشگاه دای‌تک عرضه می‌شود. برای دریافت مشاوره خرید و بررسی سازگاری دستگاه با فضای مورد نظر خود می‌توانید با کارشناسان دای‌تک تماس بگیرید.`}
                  </p>
                  <button
                    type="button"
                    onClick={() => setExpandDesc((v) => !v)}
                    className="text-[#F57313] text-[12px] font-medium cursor-pointer"
                  >
                    {expandDesc ? "نمایش کمتر" : "مشاهده بیشتر ⌄"}
                  </button>
                </div>
                <img
                  src={product.image || "/images/blog1.png"}
                  alt={product.title}
                  className="w-36 h-36 object-contain rounded-xl bg-[#F9F9FD] p-2 shrink-0 mx-auto md:mx-0"
                />
              </div>
            </section>

            {/* 2. Technical Specifications Table */}
            <section
              id="section-specs"
              className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-4 scroll-mt-6"
            >
              <h2 className="text-[17px] font-[600] text-[#292A33]">
                مشخصات فنی {product.title}
              </h2>
              <div className="divide-y divide-[#E6E7EF]/70">
                {specRows.map((row, i) => (
                  <div
                    key={i}
                    className="grid grid-cols-1 sm:grid-cols-3 gap-2 py-3 text-[13px]"
                  >
                    <div className="text-[#6F7285]">{row.label}</div>
                    <div className="sm:col-span-2 bg-[#F9F9FD] rounded-[8px] px-4 py-2 text-[#292A33] font-[500] faNum">
                      {row.value}
                    </div>
                  </div>
                ))}
              </div>
            </section>

            {/* 3. Reviews Section */}
            <section
              id="section-reviews"
              className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 scroll-mt-6"
            >
              <div className="grid grid-cols-1 md:grid-cols-12 gap-6">
                {/* Reviews List */}
                <div className="md:col-span-8 space-y-4">
                  <div className="flex items-center justify-between border-b border-[#E6E7EF] pb-3">
                    <h2 className="text-[16px] font-[600] text-[#292A33]">
                      دیدگاه‌ها{" "}
                      <span className="text-[12px] text-[#6F7285] font-normal faNum">
                        ({reviews.length} دیدگاه)
                      </span>
                    </h2>
                  </div>

                  <div className="space-y-4">
                    {reviews.map((rev) => (
                      <div
                        key={rev.id}
                        className="bg-[#F9F9FD] border border-[#E6E7EF]/70 rounded-[14px] p-4 space-y-2"
                      >
                        <div className="flex items-center justify-between text-[12px]">
                          <div className="flex items-center gap-2">
                            <span className="font-[600] text-[#292A33]">{rev.author}</span>
                            <span className="text-[#6F7285] faNum">• {rev.date}</span>
                          </div>
                          {rev.buyer && (
                            <span className="bg-green-100 text-green-700 text-[11px] px-2 py-0.5 rounded-md">
                              خریدار
                            </span>
                          )}
                        </div>
                        <p className="text-[13px] text-[#292A33] leading-7">{rev.text}</p>
                      </div>
                    ))}
                  </div>
                </div>

                {/* Review Form */}
                <form
                  onSubmit={handleSubmitReview}
                  className="md:col-span-4 space-y-3 bg-[#F9F9FD] border border-[#E6E7EF] rounded-[16px] p-4 h-fit"
                >
                  <h3 className="text-[14px] font-[600] text-[#292A33]">
                    دیدگاهتان را اینجا بنویسید
                  </h3>
                  <textarea
                    rows={4}
                    value={reviewText}
                    onChange={(e) => setReviewText(e.target.value)}
                    placeholder="دیدگاه شما درباره این محصول..."
                    className="w-full rounded-[10px] border border-[#E6E7EF] bg-white p-3 text-[13px] text-[#292A33] focus:outline-none focus:border-[#F57313]"
                  />
                  <button
                    type="submit"
                    className="w-full h-[44px] bg-[#F57313] hover:bg-[#e2650c] text-white rounded-[10px] text-[13px] font-[600] cursor-pointer"
                  >
                    ارسال دیدگاه
                  </button>
                </form>
              </div>
            </section>
          </div>
        </div>
      </div>

      {/* Related Products Section (matches Figma Frame 123) */}
      {relatedProducts.length > 0 && (
        <section className="max-w-[1340px] mx-auto px-4 mt-12 space-y-5">
          <div className="flex items-center gap-2">
            <div className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]" />
            <h2 className="text-[18px] font-[600] text-[#292A33]">محصولات مرتبط</h2>
          </div>
          <ProductGrid products={relatedProducts} />
        </section>
      )}
    </div>
  );
}
