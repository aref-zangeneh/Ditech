"use client";

import React, { useEffect, useState } from "react";
import Link from "next/link";
import { useParams } from "next/navigation";
import { useProduct } from "@/hooks/useProduct";
import { useProducts } from "@/hooks/useProducts";
import {
  useWishlist,
  useToggleWishlist,
  useAddToCart,
  useProductReviews,
  useSubmitReview,
  useVoteReview,
} from "@/hooks/useStorefront";
import ProductGrid from "@/../components/store/ProductGrid";

function formatPersianDate(iso) {
  if (!iso) return "";
  try {
    return new Intl.DateTimeFormat("fa-IR", {
      year: "numeric",
      month: "long",
      day: "numeric",
    }).format(new Date(iso));
  } catch {
    return "";
  }
}

export default function ProductDetailPage() {
  const params = useParams();
  const id = params?.id;

  const { data: product, isLoading, isError } = useProduct(id);
  const { data: wishlistData } = useWishlist();
  const toggleWishlist = useToggleWishlist();
  const addToCart = useAddToCart();
  const { data: reviewsData } = useProductReviews(id);
  const submitReview = useSubmitReview(id);
  const voteReview = useVoteReview(id);

  const [activeSection, setActiveSection] = useState("description");
  const [selectedImageIdx, setSelectedImageIdx] = useState(0);
  const [selectedAttrs, setSelectedAttrs] = useState({});
  const [copied, setCopied] = useState(false);
  const [cartFeedback, setCartFeedback] = useState(null);
  const [wishlistFeedback, setWishlistFeedback] = useState(null);
  const [expandDesc, setExpandDesc] = useState(false);

  const [reviewAuthor, setReviewAuthor] = useState("");
  const [reviewRating, setReviewRating] = useState(5);
  const [reviewText, setReviewText] = useState("");
  const [reviewFeedback, setReviewFeedback] = useState(null);

  useEffect(() => {
    if (!product?.attributes || product.attributes.length === 0) {
      setSelectedAttrs({});
      return;
    }
    const defaults = {};
    for (const attr of product.attributes) {
      const vals = attr.values || [];
      if (vals.length === 0) continue;
      const pre = vals.find((v) => v.isPreSelected) || vals[0];
      defaults[attr.mappingId] = pre.id;
    }
    setSelectedAttrs(defaults);
  }, [product?.id, product?.attributes]);

  const { data: relatedData } = useProducts({
    page: 1,
    sort: "latest",
    filters: product?.category ? { category: [product.category] } : {},
  });

  const { data: allProductsData } = useProducts({
    page: 1,
    sort: "latest",
    filters: {},
  });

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

  const productAttributes = product.attributes || [];
  const productCombinations = product.combinations || [];

  const selectedValueIds = Object.values(selectedAttrs)
    .filter((v) => v !== undefined && v !== null && Number.isFinite(Number(v)))
    .map(Number)
    .sort((a, b) => a - b);

  const matchedCombo =
    selectedValueIds.length > 0
      ? productCombinations.find((c) => {
          const cIds = [...(c.valueIds || [])].map(Number).sort((a, b) => a - b);
          return (
            cIds.length === selectedValueIds.length &&
            cIds.every((v, idx) => v === selectedValueIds[idx])
          );
        }) || null
      : null;

  const baseEffectivePrice = Number(product.effectivePrice || product.off || product.price || 0);
  let attrPriceAdjustment = 0;
  const selectedVariantParts = [];
  for (const attr of productAttributes) {
    const valId = selectedAttrs[attr.mappingId];
    const val = (attr.values || []).find((v) => v.id === valId);
    if (val) {
      selectedVariantParts.push({ name: attr.name, value: val.name, colorRgb: val.colorRgb });
      if (val.priceAdjustment) {
        attrPriceAdjustment += val.priceAdjustmentUsePercentage
          ? (baseEffectivePrice * Number(val.priceAdjustment)) / 100
          : Number(val.priceAdjustment);
      }
    }
  }

  const effectivePrice =
    matchedCombo?.overriddenPrice != null && Number(matchedCombo.overriddenPrice) > 0
      ? Number(matchedCombo.overriddenPrice)
      : Math.max(0, baseEffectivePrice + attrPriceAdjustment);

  const originalPrice =
    matchedCombo?.oldPrice != null && Number(matchedCombo.oldPrice) > 0
      ? Number(matchedCombo.oldPrice)
      : Number(product.price || 0);

  const hasDiscount = Boolean(originalPrice > effectivePrice && effectivePrice > 0);
  const activeOffPercent = hasDiscount
    ? Math.round(((originalPrice - effectivePrice) / originalPrice) * 100)
    : product.offPercent;

  const activeStock = matchedCombo
    ? Number(matchedCombo.stockQuantity ?? 0)
    : Number(product.stockQuantity ?? 0);

  const activeOutOfStock = matchedCombo
    ? activeStock <= 0 && !matchedCombo.allowOutOfStockOrders
    : Boolean(product.isOutOfStock);

  const activeSku = matchedCombo?.sku || product.sku || `DT-${product.id}`;

  const images =
    Array.isArray(product.images) && product.images.length > 0
      ? product.images
      : [product.image || "/images/blog1.png"];
  const activeImage = matchedCombo?.pictureUrl || images[selectedImageIdx] || images[0];

  const isFavorite = (wishlistData?.productIds || []).includes(Number(product.id));
  const reviews = reviewsData?.reviews || [];

  // Related products: Admin-configured RelatedProductIds first, then same-category fallback
  const adminRelatedIds = product.relatedProductIds || [];
  let relatedProducts = [];
  if (adminRelatedIds.length > 0 && allProductsData?.products) {
    relatedProducts = allProductsData.products.filter((p) =>
      adminRelatedIds.includes(p.id)
    );
  }
  if (relatedProducts.length === 0) {
    relatedProducts = (relatedData?.products || [])
      .filter((p) => String(p.id) !== String(id))
      .slice(0, 4);
  }

  // Hero 4 key spec cards: prefer Admin Highlight specs, fallback to core fields
  const adminSpecs = product.specifications || [];
  const highlightedSpecs = adminSpecs.filter((s) => s.highlight);
  const heroSpecCards = [
    ...highlightedSpecs.slice(0, 4).map((s, idx) => ({
      icon: [
        "/images/icon/hugeicons_colors.svg",
        "/images/icon/maximize.svg",
        "/images/icon/lamp.svg",
        "/images/icon/resize.svg",
      ][idx % 4],
      label: s.name,
      value: s.value,
    })),
  ];
  const defaultHeroCards = [
    { icon: "/images/icon/hugeicons_colors.svg", label: "برند", value: product.brand || "دای‌تک" },
    { icon: "/images/icon/maximize.svg", label: "دسته‌بندی", value: product.category || "پروژکتور" },
    { icon: "/images/icon/lamp.svg", label: "کد محصول", value: activeSku },
    {
      icon: "/images/icon/resize.svg",
      label: "موجودی انبار",
      value: activeOutOfStock ? "ناموجود" : `${activeStock} عدد`,
    },
  ];
  for (const card of defaultHeroCards) {
    if (heroSpecCards.length >= 4) break;
    if (!heroSpecCards.some((c) => c.label === card.label)) {
      heroSpecCards.push(card);
    }
  }

  // Full technical specs table (base fields + all Admin SpecificationAttributes)
  const specRows = [
    { label: "نام محصول", value: product.title },
    { label: "برند سازنده", value: product.brand || "دای‌تک" },
    { label: "دسته‌بندی", value: product.category || "ویدئو پروژکتور" },
    { label: "شناسه کالا (SKU)", value: activeSku },
    { label: "گارانتی", value: product.warrantyTitle || "گارانتی خدمات ۲۴ ماهه دای‌تک" },
    {
      label: "وضعیت موجودی",
      value: activeOutOfStock ? "ناموجود" : `موجود (${activeStock} عدد در انبار)`,
    },
    ...adminSpecs.map((s) => ({ label: s.name, value: s.value })),
  ];

  const handleCopyLink = () => {
    if (typeof window === "undefined") return;
    const url = window.location.href;
    if (navigator.clipboard && window.isSecureContext) {
      navigator.clipboard.writeText(url).catch(() => {});
    } else {
      const input = document.createElement("textarea");
      input.value = url;
      document.body.appendChild(input);
      input.select();
      document.execCommand("copy");
      document.body.removeChild(input);
    }
    setCopied(true);
    setTimeout(() => setCopied(false), 2000);
  };

  const handleToggleWishlist = async () => {
    if (product.disableWishlistButton) return;
    try {
      const res = await toggleWishlist.mutateAsync(product.id);
      setWishlistFeedback(
        res.isFavorite
          ? { ok: true, msg: "به لیست علاقه‌مندی‌ها اضافه شد" }
          : { ok: true, msg: "از لیست علاقه‌مندی‌ها حذف شد" }
      );
      setTimeout(() => setWishlistFeedback(null), 2500);
    } catch (err) {
      setWishlistFeedback({
        ok: false,
        msg: err?.response?.data?.message || "خطا در ثبت علاقه‌مندی",
      });
      setTimeout(() => setWishlistFeedback(null), 3000);
    }
  };

  const handleAddToCart = async () => {
    if (activeOutOfStock || product.disableBuyButton || product.callForPrice) return;
    try {
      await addToCart.mutateAsync({
        productId: product.id,
        quantity: 1,
        selectedAttributeValueIds: selectedValueIds,
      });
      setCartFeedback({ ok: true, msg: "به سبد خرید اضافه شد" });
      setTimeout(() => setCartFeedback(null), 3500);
    } catch (err) {
      setCartFeedback({
        ok: false,
        msg: err?.response?.data?.message || "خطا در افزودن به سبد خرید",
      });
      setTimeout(() => setCartFeedback(null), 3500);
    }
  };

  const handleSubmitReview = async (e) => {
    e.preventDefault();
    if (!reviewText.trim()) return;
    try {
      await submitReview.mutateAsync({
        author: reviewAuthor.trim() || "کاربر دای‌تک",
        text: reviewText.trim(),
        rating: reviewRating,
      });
      setReviewText("");
      setReviewAuthor("");
      setReviewRating(5);
      setReviewFeedback({ ok: true, msg: "دیدگاه شما با موفقیت ثبت شد" });
      setTimeout(() => setReviewFeedback(null), 3000);
    } catch (err) {
      setReviewFeedback({
        ok: false,
        msg: err?.response?.data?.message || "خطا در ثبت دیدگاه",
      });
      setTimeout(() => setReviewFeedback(null), 3500);
    }
  };

  const scrollToSection = (sectionId) => {
    setActiveSection(sectionId);
    const el = document.getElementById(`section-${sectionId}`);
    if (el) el.scrollIntoView({ behavior: "smooth", block: "start" });
  };

  const buyDisabled = activeOutOfStock || product.disableBuyButton || product.callForPrice;
  const buyButtonLabel = product.callForPrice
    ? "تماس برای قیمت: ۰۲۱-۹۱۳۱۴۰۱۴"
    : product.disableBuyButton
    ? "فروش غیرفعال"
    : activeOutOfStock
    ? "ناموجود"
    : addToCart.isPending
    ? "در حال افزودن..."
    : "افزودن به سبد خرید";

  return (
    <div className="w-full yekanImp pb-14">
      {/* Hero Wrapper with subtle Figma #F1F1FB bottom band */}
      <div className="relative pt-5 pb-10">
        <div className="hidden lg:block absolute inset-x-0 bottom-0 h-[255px] bg-[#F1F1FB]/70 -z-10" />

        <div className="max-w-[1340px] mx-auto px-4 space-y-5">
          {/* Top Bar: Breadcrumb + Wishlist & Copy Link */}
          <div className="flex flex-wrap items-center justify-between gap-3">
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

            <div className="flex items-center gap-2.5">
              {!product.disableWishlistButton && (
                <button
                  type="button"
                  disabled={toggleWishlist.isPending}
                  onClick={handleToggleWishlist}
                  className={`border rounded-[10px] px-3 py-2.5 flex items-center gap-2 text-[13px] cursor-pointer transition-colors ${
                    isFavorite
                      ? "border-[#F57313] text-[#F57313] bg-[#FFF3EB] font-[500]"
                      : "bg-white border-[#E6E7EF] text-[#292A33] hover:border-[#F57313]"
                  }`}
                >
                  <img src="/images/icon/favorite.svg" alt="favorite" className="w-5 h-5" />
                  <span>
                    {toggleWishlist.isPending
                      ? "در حال ذخیره..."
                      : isFavorite
                      ? "در علاقه‌مندی‌ها ✓"
                      : "اضافه به موردعلاقه"}
                  </span>
                </button>
              )}

              <button
                type="button"
                onClick={handleCopyLink}
                title="کپی لینک محصول"
                className="bg-white border border-[#E6E7EF] hover:border-[#F57313] rounded-[10px] h-[44px] px-3 flex items-center justify-center gap-1.5 text-[12px] text-[#292A33] cursor-pointer"
              >
                <span>🔗</span>
                {copied && <span className="text-[#F57313]">کپی شد!</span>}
              </button>
            </div>
          </div>

          {wishlistFeedback && (
            <div
              className={`text-xs rounded-[10px] px-4 py-2 border ${
                wishlistFeedback.ok
                  ? "bg-green-50 border-green-200 text-green-700"
                  : "bg-red-50 border-red-200 text-red-600"
              }`}
            >
              {wishlistFeedback.msg} —{" "}
              <Link href="/profile" className="underline font-semibold">
                مشاهده علاقه‌مندی‌ها
              </Link>
            </div>
          )}

          {/* 3-Column Hero Card */}
          <div className="grid grid-cols-1 lg:grid-cols-12 gap-5 items-stretch">
            {/* Right Column: Gallery Card */}
            <div className="lg:col-span-3 bg-white border border-[#E6E7EF] rounded-[20px] p-5 relative flex flex-col items-center justify-between min-h-[380px] gap-4">
              {activeOffPercent > 0 && (
                <div className="absolute top-5 right-5 bg-[#F57313] text-white rounded-[10px] w-[48px] h-[48px] flex flex-col items-center justify-center faNumImp">
                  <span className="text-[14px] font-bold leading-none">{activeOffPercent}%</span>
                  <span className="text-[11px] font-light mt-0.5">تخفیف</span>
                </div>
              )}
              {product.badge && (
                <div className="absolute top-5 left-5 bg-[#FFF3EB] text-[#F57313] rounded-[8px] px-2.5 py-1 text-[11px] font-medium">
                  {product.badge}
                </div>
              )}
              <div className="flex-1 flex items-center justify-center w-full pt-6">
                <img
                  src={activeImage}
                  alt={product.title}
                  className="max-h-[250px] w-auto object-contain mx-auto"
                />
              </div>

              {images.length > 1 && (
                <div className="flex items-center justify-center gap-2 flex-wrap pt-2 border-t border-[#E6E7EF] w-full">
                  {images.map((imgUrl, idx) => (
                    <button
                      key={idx}
                      type="button"
                      onClick={() => setSelectedImageIdx(idx)}
                      className={`w-12 h-12 rounded-lg border p-1 cursor-pointer bg-[#F9F9FD] ${
                        selectedImageIdx === idx
                          ? "border-[#F57313]"
                          : "border-[#E6E7EF] hover:border-[#F57313]/50"
                      }`}
                    >
                      <img src={imgUrl} alt="" className="w-full h-full object-contain" />
                    </button>
                  ))}
                </div>
              )}
            </div>

            {/* Center Column: Product Info & Key Features */}
            <div className="lg:col-span-6 bg-white border border-[#E6E7EF] rounded-[20px] p-[28px] flex flex-col justify-between gap-6">
              <div className="flex flex-col sm:flex-row justify-between items-start gap-4">
                <div className="space-y-3 flex-1">
                  <div className="flex flex-wrap items-center gap-2">
                    {product.brand && (
                      <Link
                        href={`/store?brand=${encodeURIComponent(product.brand)}`}
                        className="bg-[#F1F1FB] text-[#292A33] hover:text-[#F57313] rounded-[8px] px-3 py-1 text-[12px] font-medium transition-colors"
                      >
                        {product.brand}
                      </Link>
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

                  <h1 className="text-[20px] lg:text-[22px] font-[600] text-[#292A33] leading-snug">
                    {product.title}
                  </h1>

                  <div className="flex flex-wrap items-center gap-3 text-[12px] text-[#6F7285] pt-1">
                    <span className="inline-flex items-center gap-1.5 bg-[#F1F1FB] rounded-[8px] px-2.5 py-1 text-[#292A33] faNum">
                      <span>★</span>
                      <span>امتیاز {product.point || 4.5} از ۵</span>
                    </span>
                    <span className="text-[#E6E7EF]">|</span>
                    <button
                      type="button"
                      onClick={() => scrollToSection("reviews")}
                      className="text-[#F57313] hover:underline flex items-center gap-1 cursor-pointer faNum"
                    >
                      <span>دیدگاه‌های کاربران ({reviews.length})</span>
                      <img src="/images/icon/arrow-left-orange.svg" alt="" className="w-2 h-2" />
                    </button>
                  </div>
                </div>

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

              {/* Product Attributes / Variant Selector (e.g. Color, Capacity) */}
              {productAttributes.length > 0 && (
                <div className="space-y-3">
                  {productAttributes.map((attr) => {
                    const currentValId = selectedAttrs[attr.mappingId];
                    const currentVal = (attr.values || []).find((v) => v.id === currentValId);
                    return (
                      <div key={attr.mappingId} className="space-y-2">
                        <div className="flex items-center gap-2 text-[13px]">
                          <span className="text-[#6F7285]">{attr.name}:</span>
                          {currentVal && (
                            <span className="font-[600] text-[#292A33]">{currentVal.name}</span>
                          )}
                        </div>
                        <div className="flex flex-wrap items-center gap-2">
                          {(attr.values || []).map((val) => {
                            const isSelected = val.id === currentValId;
                            return (
                              <button
                                key={val.id}
                                type="button"
                                onClick={() =>
                                  setSelectedAttrs((prev) => ({
                                    ...prev,
                                    [attr.mappingId]: val.id,
                                  }))
                                }
                                className={`flex items-center gap-2 px-3 py-2 rounded-[10px] border text-[12px] cursor-pointer transition-all ${
                                  isSelected
                                    ? "border-[#F57313] bg-[#FFF3EB] text-[#F57313] font-[600] ring-1 ring-[#F57313]/30"
                                    : "border-[#E6E7EF] bg-[#F9F9FD] text-[#292A33] hover:border-[#F57313]/60"
                                }`}
                              >
                                {val.colorRgb && (
                                  <span
                                    className="w-4 h-4 rounded-full border border-black/15 shrink-0"
                                    style={{ backgroundColor: val.colorRgb }}
                                  />
                                )}
                                <span>{val.name}</span>
                              </button>
                            );
                          })}
                        </div>
                      </div>
                    );
                  })}
                </div>
              )}

              {/* 4 Key Spec Mini-Cards */}
              <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
                {heroSpecCards.map((card, i) => (
                  <div
                    key={i}
                    className="bg-[#F9F9FD] border border-[#E6E7EF]/70 rounded-[12px] p-3 flex flex-col items-center text-center gap-1.5"
                  >
                    <img src={card.icon} alt="" className="w-5 h-5" />
                    <span className="text-[11px] text-[#6F7285]">{card.label}</span>
                    <span className="text-[12px] font-[600] text-[#292A33] faNum truncate max-w-full">
                      {card.value}
                    </span>
                  </div>
                ))}
              </div>

              {/* 4 Orange-dot Highlights */}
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

            {/* Left Column: Buy Box Card */}
            <div className="lg:col-span-3 bg-white border border-[#E6E7EF] rounded-[20px] p-[25px] flex flex-col justify-between gap-4">
              <div className="space-y-3">
                <div className="flex items-center gap-3">
                  <div className="bg-[#FFF3EB] p-2 rounded-full shrink-0">
                    <img src="/images/icon/guaranty-orange.svg" alt="" className="w-5 h-5" />
                  </div>
                  <span className="text-[13px] text-[#292A33]">
                    {product.warrantyTitle || "گارانتی خدمات ۲۴ ماهه دای‌تک"}
                  </span>
                </div>

                <div className="border-t border-[#E6E7EF]" />

                <div className="flex items-center gap-3">
                  <div className="bg-[#FFF3EB] p-2 rounded-full shrink-0">
                    <img src="/images/icon/warehouse.svg" alt="" className="w-5 h-5" />
                  </div>
                  <span
                    className={`text-[13px] faNum ${
                      activeOutOfStock ? "text-red-500 font-medium" : "text-[#292A33]"
                    }`}
                  >
                    {activeOutOfStock
                      ? "ناموجود در انبار"
                      : `موجود در انبار فروشگاه (${activeStock} عدد)`}
                  </span>
                </div>

                {selectedVariantParts.length > 0 && (
                  <>
                    <div className="border-t border-[#E6E7EF]" />
                    <div className="flex flex-wrap items-center gap-2 text-[12px] text-[#292A33]">
                      {selectedVariantParts.map((vp, idx) => (
                        <span
                          key={idx}
                          className="inline-flex items-center gap-1.5 bg-[#F9F9FD] border border-[#E6E7EF] rounded-[8px] px-2.5 py-1"
                        >
                          {vp.colorRgb && (
                            <span
                              className="w-3 h-3 rounded-full border border-black/15"
                              style={{ backgroundColor: vp.colorRgb }}
                            />
                          )}
                          <span className="text-[#6F7285]">{vp.name}:</span>
                          <span className="font-[600]">{vp.value}</span>
                        </span>
                      ))}
                    </div>
                  </>
                )}
              </div>

              <div className="space-y-4 pt-2">
                {product.callForPrice ? (
                  <div className="text-center text-[15px] font-[600] text-[#F57313] py-1">
                    تماس برای استعلام قیمت
                  </div>
                ) : (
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
                )}

                <button
                  type="button"
                  disabled={buyDisabled || addToCart.isPending}
                  onClick={handleAddToCart}
                  className="w-full h-[50px] bg-[#F57313] hover:bg-[#e2650c] disabled:bg-gray-300 text-white rounded-[10px] flex items-center justify-center gap-2 text-[13px] font-[600] cursor-pointer transition-colors"
                >
                  <img
                    src="/images/icon/cart.svg"
                    alt=""
                    className="w-5 h-5 brightness-0 invert"
                  />
                  <span>{buyButtonLabel}</span>
                </button>

                {cartFeedback && (
                  <div
                    className={`text-center text-[12px] rounded-[10px] py-2 px-2 border ${
                      cartFeedback.ok
                        ? "text-green-700 bg-green-50 border-green-200"
                        : "text-red-600 bg-red-50 border-red-200"
                    }`}
                  >
                    {cartFeedback.msg}
                    {cartFeedback.ok && (
                      <>
                        {" "}
                        —{" "}
                        <Link href="/cart" className="underline font-bold">
                          مشاهده سبد خرید
                        </Link>
                      </>
                    )}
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

      {/* Main Content + Sticky Sidebar */}
      <div className="max-w-[1340px] mx-auto px-4 mt-8">
        <div className="flex flex-col lg:flex-row gap-6 items-start">
          {/* Right Sticky Sidebar */}
          <aside className="w-full lg:w-[290px] lg:sticky lg:top-6 space-y-4 shrink-0">
            <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-4 space-y-2">
              {[
                { key: "description", label: "توضیحات" },
                { key: "specs", label: "مشخصات فنی" },
                { key: "reviews", label: `دیدگاه‌ها (${reviews.length})` },
              ].map((tab) => (
                <button
                  key={tab.key}
                  type="button"
                  onClick={() => scrollToSection(tab.key)}
                  className={`w-full text-right px-4 py-3 rounded-[10px] text-[13px] cursor-pointer transition-colors faNum ${
                    activeSection === tab.key
                      ? "bg-[#FFF3EB] text-[#F57313] font-[600]"
                      : "text-[#6F7285] hover:bg-[#F9F9FD] hover:text-[#292A33]"
                  }`}
                >
                  {tab.label}
                </button>
              ))}
            </div>

            <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-4 space-y-4">
              <div className="flex items-center gap-3">
                <img
                  src={activeImage}
                  alt={product.title}
                  className="w-16 h-16 object-contain rounded-lg bg-[#F9F9FD] p-1 shrink-0"
                />
                <div className="min-w-0 space-y-1">
                  <p className="text-[12px] font-[500] text-[#292A33] line-clamp-2">
                    {product.title}
                  </p>
                  <p className="text-[13px] font-[700] text-[#F57313] faNum">
                    {product.callForPrice
                      ? "تماس برای قیمت"
                      : `${effectivePrice.toLocaleString()} تومان`}
                  </p>
                </div>
              </div>

              <div className="border-t border-[#E6E7EF] pt-3 space-y-2 text-[12px] text-[#6F7285]">
                <div className="flex items-center gap-2">
                  <img src="/images/icon/guaranty-orange.svg" alt="" className="w-4 h-4" />
                  <span>{product.warrantyTitle || "گارانتی خدمات ۲۴ ماهه دای‌تک"}</span>
                </div>
                <div className="flex items-center gap-2">
                  <img src="/images/icon/warehouse.svg" alt="" className="w-4 h-4" />
                  <span className="faNum">
                    {activeOutOfStock ? "ناموجود" : `موجود در انبار (${activeStock} عدد)`}
                  </span>
                </div>
              </div>

              <button
                type="button"
                disabled={buyDisabled || addToCart.isPending}
                onClick={handleAddToCart}
                className="w-full h-[44px] bg-[#F57313] hover:bg-[#e2650c] disabled:bg-gray-300 text-white rounded-[10px] text-[13px] font-[600] cursor-pointer"
              >
                {buyButtonLabel}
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
                  <div
                    className={expandDesc ? "" : "line-clamp-4"}
                    dangerouslySetInnerHTML={{
                      __html:
                        product.description ||
                        `${product.title} یکی از باکیفیت‌ترین گزینه‌های موجود در دسته ${product.category || "ویدئو پروژکتور"} است که با تضمین اصالت و گارانتی تخصصی توسط فروشگاه دای‌تک عرضه می‌شود.`,
                    }}
                  />
                  <button
                    type="button"
                    onClick={() => setExpandDesc((v) => !v)}
                    className="text-[#F57313] text-[12px] font-medium cursor-pointer"
                  >
                    {expandDesc ? "نمایش کمتر" : "مشاهده بیشتر ⌄"}
                  </button>
                </div>
                <img
                  src={activeImage}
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

            {/* 3. Reviews Section (Connected to PostgreSQL & Admin Product Reviews) */}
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

                  {reviews.length === 0 ? (
                    <div className="text-center py-10 text-[13px] text-[#6F7285]">
                      هنوز دیدگاهی برای این محصول ثبت نشده است. اولین نفر باشید!
                    </div>
                  ) : (
                    <div className="space-y-4">
                      {reviews.map((rev) => (
                        <div
                          key={rev.id}
                          className="bg-[#F9F9FD] border border-[#E6E7EF]/70 rounded-[14px] p-4 space-y-2.5"
                        >
                          <div className="flex items-center justify-between text-[12px]">
                            <div className="flex items-center gap-2">
                              <span className="font-[600] text-[#292A33]">{rev.author}</span>
                              <span className="text-[#6F7285] faNum">
                                • {formatPersianDate(rev.createdOnUtc)}
                              </span>
                            </div>
                            <span className="text-[#F57313] text-xs faNum">
                              {"★".repeat(Math.max(1, Math.min(5, rev.rating || 5)))}
                            </span>
                          </div>
                          <p className="text-[13px] text-[#292A33] leading-7">{rev.text}</p>

                          {rev.replyText && (
                            <div className="bg-[#FFF3EB] border border-[#F57313]/20 rounded-[10px] p-3 text-[12px] text-[#292A33]">
                              <span className="font-[600] text-[#F57313]">پاسخ پشتیبانی دای‌تک: </span>
                              {rev.replyText}
                            </div>
                          )}

                          <div className="flex items-center gap-2 pt-1">
                            <button
                              type="button"
                              onClick={() =>
                                voteReview.mutate({ reviewId: rev.id, isHelpful: true })
                              }
                              className="text-[11px] bg-white border border-[#E6E7EF] hover:border-[#F57313] rounded-lg px-2.5 py-1 text-[#6F7285] hover:text-[#F57313] cursor-pointer faNum"
                            >
                              👍 مفید بود ({rev.helpfulYesTotal || 0})
                            </button>
                          </div>
                        </div>
                      ))}
                    </div>
                  )}
                </div>

                {/* Review Form */}
                <div className="md:col-span-4 space-y-3 bg-[#F9F9FD] border border-[#E6E7EF] rounded-[16px] p-4 h-fit">
                  <h3 className="text-[14px] font-[600] text-[#292A33]">
                    دیدگاهتان را اینجا بنویسید
                  </h3>
                  {product.allowCustomerReviews === false ? (
                    <p className="text-[12px] text-[#6F7285] leading-6">
                      ثبت دیدگاه برای این محصول توسط مدیریت غیرفعال شده است.
                    </p>
                  ) : (
                    <form onSubmit={handleSubmitReview} className="space-y-3">
                      <input
                        type="text"
                        value={reviewAuthor}
                        onChange={(e) => setReviewAuthor(e.target.value)}
                        placeholder="نام شما (اختیاری)"
                        className="w-full rounded-[10px] border border-[#E6E7EF] bg-white px-3 py-2 text-[13px] text-[#292A33] focus:outline-none focus:border-[#F57313]"
                      />

                      <div className="flex items-center justify-between text-[12px] text-[#6F7285]">
                        <span>امتیاز شما:</span>
                        <div className="flex items-center gap-1">
                          {[1, 2, 3, 4, 5].map((star) => (
                            <button
                              key={star}
                              type="button"
                              onClick={() => setReviewRating(star)}
                              className={`text-lg cursor-pointer ${
                                star <= reviewRating ? "text-[#F57313]" : "text-gray-300"
                              }`}
                            >
                              ★
                            </button>
                          ))}
                        </div>
                      </div>

                      <textarea
                        rows={4}
                        value={reviewText}
                        onChange={(e) => setReviewText(e.target.value)}
                        placeholder="دیدگاه شما درباره این محصول..."
                        className="w-full rounded-[10px] border border-[#E6E7EF] bg-white p-3 text-[13px] text-[#292A33] focus:outline-none focus:border-[#F57313]"
                      />

                      <button
                        type="submit"
                        disabled={submitReview.isPending || !reviewText.trim()}
                        className="w-full h-[44px] bg-[#F57313] hover:bg-[#e2650c] disabled:bg-gray-300 text-white rounded-[10px] text-[13px] font-[600] cursor-pointer"
                      >
                        {submitReview.isPending ? "در حال ارسال..." : "ارسال دیدگاه"}
                      </button>

                      {reviewFeedback && (
                        <div
                          className={`text-[12px] text-center rounded-lg py-1.5 px-2 ${
                            reviewFeedback.ok
                              ? "bg-green-50 text-green-700"
                              : "bg-red-50 text-red-600"
                          }`}
                        >
                          {reviewFeedback.msg}
                        </div>
                      )}
                    </form>
                  )}
                </div>
              </div>
            </section>
          </div>
        </div>
      </div>

      {/* Related Products Section */}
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
