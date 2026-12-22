"use client";

import React, { useEffect, useMemo, useState } from "react";
import Link from "next/link";
import { useParams } from "next/navigation";
import { useProduct } from "@/hooks/useProduct";
import { useProducts } from "@/hooks/useProducts";
import { useBrands } from "@/hooks/useBrands";
import { useCurrentUser } from "@/hooks/useAuth";
import {
  useCart,
  useWishlist,
  useToggleWishlist,
  useAddToCart,
  useProductReviews,
  useSubmitReview,
  useVoteReview,
  useProductSatisfaction,
  useVoteProductSatisfaction,
  useSubmitDissatisfaction,
} from "@/hooks/useStorefront";
import { formatPrice } from "@/lib/formatPrice";
import QuickAccessoriesSection from "@/../components/productDetail/QuickAccessoriesSection";
import ProductDetailsTabsSection from "@/../components/productDetail/ProductDetailsTabsSection";
import RelatedProductsSlider from "@/../components/productDetail/RelatedProductsSlider";
import ShareProductModal from "@/../components/productDetail/ShareProductModal";
import DissatisfactionModal from "@/../components/productDetail/DissatisfactionModal";
import ProductGalleryLightbox from "@/../components/productDetail/ProductGalleryLightbox";
import HomepageSeoText from "@/../components/common/HomepageSeoText";

const PERSIAN_DIGITS = ["۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹"];
const DEFAULT_DISCOUNT_SECONDS = 1 * 86400 + 23 * 3600 + 34 * 60 + 1;

function toPersianDigits(str) {
  return String(str).replace(/\d/g, (d) => PERSIAN_DIGITS[Number(d)]);
}

function formatCountdownPersian(totalSeconds) {
  const safe = Math.max(0, Math.floor(totalSeconds));
  const days = Math.floor(safe / 86400);
  const hours = Math.floor((safe % 86400) / 3600);
  const minutes = Math.floor((safe % 3600) / 60);
  const seconds = safe % 60;
  return [days, hours, minutes, seconds]
    .map((n) => toPersianDigits(String(n).padStart(2, "0")))
    .join(":");
}

export default function ProductDetailPage() {
  const params = useParams();
  const id = params?.id;

  const { data: product, isLoading, isError } = useProduct(id);
  const { data: brandsData } = useBrands();
  const { data: currentUser } = useCurrentUser();
  const { data: wishlistData } = useWishlist();
  const toggleWishlist = useToggleWishlist();
  const addToCart = useAddToCart();
  const { data: reviewsData } = useProductReviews(id);
  const submitReview = useSubmitReview(id);
  const voteReview = useVoteReview(id);
  const { data: satisfactionData } = useProductSatisfaction(id);
  const voteSatisfaction = useVoteProductSatisfaction(id);
  const submitDissatisfaction = useSubmitDissatisfaction(id);

  const [selectedImageIdx, setSelectedImageIdx] = useState(0);
  const [bundlePreviewIdx, setBundlePreviewIdx] = useState(-1);
  const [selectedAttrs, setSelectedAttrs] = useState({});
  const [shareOpen, setShareOpen] = useState(false);
  const [lightboxOpen, setLightboxOpen] = useState(false);
  const [dissatisfiedOpen, setDissatisfiedOpen] = useState(false);
  const [brandLogoFailed, setBrandLogoFailed] = useState(false);
  const [remainingSeconds, setRemainingSeconds] = useState(DEFAULT_DISCOUNT_SECONDS);
  const [cartFeedback, setCartFeedback] = useState(null);
  const [wishlistFeedback, setWishlistFeedback] = useState(null);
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

  useEffect(() => {
    setBrandLogoFailed(false);
    setBundlePreviewIdx(-1);
    setSelectedImageIdx(0);
  }, [product?.id, product?.brand]);

  useEffect(() => {
    const rawEnd = product?.specialPriceEndDateUtc || product?.discountEndDateUtc;
    const parsedEnd = rawEnd ? Date.parse(rawEnd) : NaN;
    const targetMs =
      Number.isFinite(parsedEnd) && parsedEnd > Date.now()
        ? parsedEnd
        : Date.now() + DEFAULT_DISCOUNT_SECONDS * 1000;

    const updateRemaining = () => {
      const diffSec = Math.max(0, Math.floor((targetMs - Date.now()) / 1000));
      setRemainingSeconds(diffSec);
      return diffSec;
    };

    updateRemaining();
    const intervalId = setInterval(() => {
      if (updateRemaining() <= 0) {
        clearInterval(intervalId);
      }
    }, 1000);

    return () => clearInterval(intervalId);
  }, [product?.id, product?.specialPriceEndDateUtc, product?.discountEndDateUtc]);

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

  const { data: cartData } = useCart();
  const inCartQty = useMemo(() => {
    const items = Array.isArray(cartData?.items) ? cartData.items : [];
    return items
      .filter((item) => Number(item.productId) === Number(product?.id))
      .reduce((sum, item) => sum + Number(item.quantity || 0), 0);
  }, [cartData, product?.id]);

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

  const bundleItems = Array.isArray(product.bundleItems) ? product.bundleItems : [];
  const isBundle = Boolean(product.isBundle && bundleItems.length > 0);
  const productCategories =
    Array.isArray(product.categories) && product.categories.length > 0
      ? product.categories
      : product.category
      ? [product.category]
      : [];
  const bundleIndividualSum = bundleItems.reduce(
    (sum, item) => sum + Number(item.effectivePrice ?? item.price ?? 0),
    0
  );
  const bundleSavings =
    Number(product.bundleSavings) > 0
      ? Number(product.bundleSavings)
      : bundleIndividualSum > effectivePrice && effectivePrice > 0
      ? bundleIndividualSum - effectivePrice
      : hasDiscount
      ? originalPrice - effectivePrice
      : 0;
  const clubPoints =
    Number(product.customerClubPoint) > 0 ? Number(product.customerClubPoint) : 1200;

  const matchedBrand = Array.isArray(brandsData) && product.brand
    ? brandsData.find(
        (b) =>
          b?.name &&
          b.name.trim().toLowerCase() === product.brand.trim().toLowerCase()
      )
    : null;
  const brandLogoUrl =
    (typeof product.brandImage === "string" && product.brandImage.trim()) ||
    (typeof matchedBrand?.image === "string" && matchedBrand.image.trim()) ||
    "";
  const showBrandLogo = Boolean(brandLogoUrl) && !brandLogoFailed;

  const userSatisfactionVote = satisfactionData?.userVote || null;
  const likedProduct = userSatisfactionVote === "like";
  const dislikedProduct = userSatisfactionVote === "dislike";
  const satisfiedCount =
    typeof satisfactionData?.satisfiedCount === "number"
      ? satisfactionData.satisfiedCount
      : typeof product.satisfiedCount === "number" && product.satisfiedCount > 0
      ? product.satisfiedCount
      : Math.max(12, Math.round((product.point || 4.7) * 9));

  const productHighlights =
    Array.isArray(product.highlights) && product.highlights.length > 0
      ? product.highlights
      : [
          "پروژکتور لیزری مینی هوشمند",
          "Google TV و اسپیکر بلوتوث",
          "۱۰۰۰ لومن و نمایشگر ۱۵۰ اینچی",
          "پایه قابل تنظیم داخلی",
        ];

  const showGiftBox = Boolean(product.hasGift);
  const giftProductId = product.giftProductId || product.giftProducts?.[0]?.id || null;
  const giftTitle = product.giftTitle || product.giftProducts?.[0]?.title || "به‌همراه هدیه";
  const giftImage = product.giftImage || product.giftProducts?.[0]?.image || "/images/portable-projector.png";

  const quickAccessoryProducts =
    Array.isArray(product.quickAccessories) && product.quickAccessories.length > 0
      ? product.quickAccessories
      : null;

  const images =
    Array.isArray(product.images) && product.images.length > 0
      ? product.images.filter(Boolean)
      : [product.image || "/images/blog1.png"];
  const activeImage = matchedCombo?.pictureUrl || images[selectedImageIdx] || images[0];

  const isFavorite = (wishlistData?.productIds || []).includes(Number(product.id));
  const reviews = reviewsData?.reviews || [];

  // Related products: Admin-configured RelatedProductIds first, then same-category, then remaining store products (up to 7 so 4/5-card sliders stay full & scrollable)
  const adminRelatedIds = product.relatedProductIds || [];
  let relatedProducts = [];
  if (adminRelatedIds.length > 0 && allProductsData?.products) {
    relatedProducts = allProductsData.products.filter((p) =>
      adminRelatedIds.includes(p.id)
    );
  }
  const seenRelated = new Set([String(id), ...relatedProducts.map((p) => String(p.id))]);
  for (const p of relatedData?.products || []) {
    if (!seenRelated.has(String(p.id))) {
      seenRelated.add(String(p.id));
      relatedProducts.push(p);
    }
  }
  if (relatedProducts.length < 7 && allProductsData?.products) {
    for (const p of allProductsData.products) {
      if (!seenRelated.has(String(p.id))) {
        seenRelated.add(String(p.id));
        relatedProducts.push(p);
      }
      if (relatedProducts.length >= 7) break;
    }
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
    {
      icon: "/images/icon/hugeicons_colors.svg",
      label: "تکنولوژی نمایش",
      value: "با منبع نور لیزری 3LCD",
    },
    {
      icon: "/images/icon/maximize.svg",
      label: "رزولوشن",
      value: "3840 × 2160",
    },
    {
      icon: "/images/icon/lamp.svg",
      label: "شدت روشنایی",
      value: "۴۵۰۰ لومن",
    },
    {
      icon: "/images/icon/resize.svg",
      label: "کنتراست داینامیک",
      value: "بیش از 1:2,500,000",
    },
  ];
  for (const card of defaultHeroCards) {
    if (heroSpecCards.length >= 4) break;
    if (!heroSpecCards.some((c) => c.label === card.label)) {
      heroSpecCards.push(card);
    }
  }

  // Full technical specs table (base fields + Admin SpecificationAttributes, or optical defaults when admin specs aren't populated yet)
  const fallbackOpticalSpecs =
    adminSpecs.length > 0
      ? adminSpecs.map((s) => ({ label: s.name, value: s.value }))
      : defaultHeroCards.map((c) => ({ label: c.label, value: c.value }));

  const metricSpecRows = [];
  if (Number(product.weight) > 0) {
    metricSpecRows.push({
      label: "وزن",
      value: `${toPersianDigits(Number(product.weight))} ${product.weightUnit || "کیلوگرم"}`,
    });
  }
  if (
    Number(product.length) > 0 ||
    Number(product.width) > 0 ||
    Number(product.height) > 0
  ) {
    const dims = [product.length, product.width, product.height]
      .filter((v) => Number(v) > 0)
      .map((v) => toPersianDigits(Number(v)))
      .join(" × ");
    if (dims) {
      metricSpecRows.push({
        label: "ابعاد",
        value: `${dims} ${product.dimensionUnit || "سانتی‌متر"}`,
      });
    }
  }

  const specRows = [
    { label: "نام محصول", value: product.title },
    { label: "برند سازنده", value: product.brand || "دای‌تک" },
    { label: "دسته‌بندی", value: product.category || "ویدئو پروژکتور" },
    { label: "شناسه کالا (SKU)", value: activeSku },
    ...fallbackOpticalSpecs,
    ...metricSpecRows,
    { label: "گارانتی", value: product.warrantyTitle || "گارانتی خدمات ۲۴ ماهه دای‌تک" },
    {
      label: "وضعیت موجودی",
      value: activeOutOfStock ? "ناموجود" : "موجود در انبار",
    },
  ];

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

  const handleSubmitReview = async ({ author, text, rating = 5, replyToReviewId, replyToAuthor }) => {
    if (!text?.trim()) return false;
    try {
      const res = await submitReview.mutateAsync({
        author: author?.trim() || "کاربر دای‌تک",
        text: text.trim(),
        rating,
        replyToReviewId,
        replyToAuthor,
      });
      setReviewFeedback({
        ok: true,
        msg:
          res?.message ||
          "دیدگاه شما با موفقیت ثبت شد و پس از تایید مدیر در سایت نمایش داده خواهد شد.",
      });
      setTimeout(() => setReviewFeedback(null), 6000);
      return true;
    } catch (err) {
      setReviewFeedback({
        ok: false,
        msg: err?.response?.data?.message || "خطا در ثبت دیدگاه",
      });
      setTimeout(() => setReviewFeedback(null), 3500);
      return false;
    }
  };

  const handleSubmitDissatisfaction = async (reason) => {
    if (!reason?.trim()) return false;
    try {
      await submitDissatisfaction.mutateAsync({
        reason: reason.trim(),
        author:
          currentUser?.fullName ||
          [currentUser?.firstName, currentUser?.lastName].filter(Boolean).join(" ") ||
          currentUser?.username ||
          "",
      });
      return true;
    } catch {
      return false;
    }
  };

  const scrollToSection = (sectionId) => {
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
      {/* Hero Wrapper — Clean white background matching Figma 553:924 */}
      <div className="relative pt-5 pb-6 bg-white">
        <div className="max-w-[1340px] mx-auto px-4 space-y-5">
          {/* Top Bar: Breadcrumb + Wishlist & Copy Link */}
          <div className="flex flex-wrap items-center justify-between gap-3">
            <nav className="bg-white border border-[#E6E7EF] rounded-[10px] px-3 py-2.5 flex flex-wrap items-center gap-2 text-[13px]">
              <Link href="/" className="text-[#292A33] hover:text-[#F57313]">
                صفحه اصلی
              </Link>
              <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" className="text-[#9CA0B5] shrink-0"><path d="m15 18-6-6 6-6" /></svg>
              <Link href="/store" className="text-[#292A33] hover:text-[#F57313]">
                پروژکتور
              </Link>
              {product.category && (
                <>
                  <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" className="text-[#9CA0B5] shrink-0"><path d="m15 18-6-6 6-6" /></svg>
                  <Link
                    href={`/store?category=${encodeURIComponent(product.category)}`}
                    className="text-[#292A33] hover:text-[#F57313]"
                  >
                    {product.category}
                  </Link>
                </>
              )}
              <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" className="text-[#9CA0B5] shrink-0"><path d="m15 18-6-6 6-6" /></svg>
              <span className="text-[#6F7285]">{product.title}</span>
            </nav>

            <div className="flex items-center gap-2.5">
              {/* Compare Button — Opens /compare with current product */}
              <Link
                href={`/compare?ids=${product.id}`}
                onClick={() => {
                  try {
                    const prev = JSON.parse(localStorage.getItem("daitech_compare_ids") || "[]");
                    const merged = [
                      Number(product.id),
                      ...(Array.isArray(prev) ? prev.map(Number) : []),
                    ]
                      .filter((v, idx, arr) => Number.isInteger(v) && v > 0 && arr.indexOf(v) === idx)
                      .slice(0, 4);
                    localStorage.setItem("daitech_compare_ids", JSON.stringify(merged));
                  } catch {
                    // ignore
                  }
                }}
                title="مقایسه محصول"
                aria-label="مقایسه محصول"
                className="bg-white border border-[#E6E7EF] hover:border-[#F57313] rounded-[10px] h-[44px] px-3 flex items-center justify-center gap-1.5 text-[12px] font-[500] text-[#292A33] hover:text-[#F57313] cursor-pointer transition-colors"
              >
                <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                  <path d="M16 3h5v5M4 20L21 3M21 16v5h-5M15 15l6 6M4 4l5 5" />
                </svg>
                <span className="hidden sm:inline">مقایسه</span>
              </Link>

              {/* Share Button FIRST (Right) — Opens Figma 930:6905 Share Modal */}
              <button
                type="button"
                onClick={() => setShareOpen(true)}
                title="اشتراک‌گذاری محصول"
                aria-label="اشتراک‌گذاری محصول"
                className="bg-white border border-[#E6E7EF] hover:border-[#F57313] rounded-[10px] h-[44px] w-[44px] flex items-center justify-center text-[#292A33] hover:text-[#F57313] cursor-pointer transition-colors"
              >
                <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.9" strokeLinecap="round" strokeLinejoin="round">
                  <path d="M9 17H7A5 5 0 0 1 7 7h2" />
                  <path d="M15 7h2a5 5 0 1 1 0 10h-2" />
                  <line x1="8" x2="16" y1="12" y2="12" />
                </svg>
              </button>

              {/* Wishlist Button SECOND (Left, Heart on Left) — Matches Figma 553:924 */}
              {!product.disableWishlistButton && (
                <button
                  type="button"
                  disabled={toggleWishlist.isPending}
                  onClick={handleToggleWishlist}
                  aria-pressed={isFavorite}
                  className={`border rounded-[10px] h-[44px] px-3.5 flex items-center gap-2 text-[13px] cursor-pointer transition-colors ${
                    isFavorite
                      ? "border-[#F57313] text-[#F57313] bg-[#FFF3EB] font-[500]"
                      : "bg-white border-[#E6E7EF] text-[#292A33] hover:border-[#F57313]"
                  }`}
                >
                  <span>
                    {toggleWishlist.isPending
                      ? "در حال ذخیره..."
                      : isFavorite
                      ? "در علاقه‌مندی‌ها"
                      : "اضافه به موردعلاقه"}
                  </span>
                  <svg
                    width="19"
                    height="19"
                    viewBox="0 0 24 24"
                    fill={isFavorite ? "#F57313" : "none"}
                    stroke={isFavorite ? "#F57313" : "currentColor"}
                    strokeWidth="1.6"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    className="shrink-0 transition-all duration-200"
                    aria-hidden="true"
                  >
                    <path d="M18.2822 13.7949C19.6194 12.4846 20.9746 10.9141 20.9746 8.85889C20.9746 7.54977 20.4546 6.29427 19.5289 5.36858C18.6032 4.4429 17.3477 3.92285 16.0386 3.92285C14.459 3.92285 13.3462 4.37158 12 5.71777C10.6538 4.37158 9.54096 3.92285 7.96143 3.92285C6.65231 3.92285 5.39681 4.4429 4.47112 5.36858C3.54544 6.29427 3.02539 7.54977 3.02539 8.85889C3.02539 10.923 4.37158 12.4936 5.71777 13.7949L12 20.0771L18.2822 13.7949Z" />
                  </svg>
                </button>
              )}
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

          {/* 3-Column Hero Card — Single (553:924) & Bundle (403:467) */}
          <div
            className={`grid grid-cols-1 lg:grid-cols-12 gap-5 ${
              isBundle ? "items-start" : "items-stretch"
            }`}
          >
            {/* Right Column: Gallery Card (2x2 Bundle Collage 429:637 or Single Gallery 553:924) */}
            {isBundle ? (
              <div className="lg:col-span-3 bg-white border border-[#E6E7EF] rounded-[20px] p-5 lg:p-[25px] flex flex-col gap-5">
                <div className="w-full aspect-square flex items-center justify-center relative">
                  {bundlePreviewIdx === -1 ? (
                    <div
                      className="grid grid-cols-2 gap-2.5 w-full h-full"
                      aria-label="تصاویر محصولات داخل باندل"
                    >
                      {bundleItems.slice(0, 4).map((bItem, bIdx) => (
                        <button
                          key={bItem.id}
                          type="button"
                          onClick={() => setBundlePreviewIdx(bIdx)}
                          title={bItem.title}
                          className="rounded-[12px] bg-[#F9F9FD] hover:bg-white border border-transparent hover:border-[#F57313]/50 p-2 flex items-center justify-center overflow-hidden cursor-pointer transition-all"
                        >
                          <img
                            src={bItem.image || "/images/blog1.png"}
                            alt={bItem.title}
                            className="max-w-full max-h-full w-auto h-auto object-contain rounded-[8px]"
                          />
                        </button>
                      ))}
                    </div>
                  ) : (
                    <div className="w-full h-full flex flex-col items-center justify-center gap-2 p-2 rounded-[14px] bg-[#F9F9FD]">
                      <img
                        src={bundleItems[bundlePreviewIdx]?.image || activeImage}
                        alt={bundleItems[bundlePreviewIdx]?.title || product.title}
                        className="max-h-[205px] max-w-full w-auto object-contain rounded-[10px]"
                      />
                      <span className="text-[11px] font-[500] text-[#292A33] text-center line-clamp-1 px-2">
                        {bundleItems[bundlePreviewIdx]?.title}
                      </span>
                    </div>
                  )}
                </div>

                {/* 4-Thumbnail Bundle Gallery Strip — Exact Figma 429:674 */}
                <div className="grid grid-cols-4 gap-3 w-full">
                  <button
                    type="button"
                    onClick={() => setBundlePreviewIdx(-1)}
                    aria-label="نمایش کلاژ کامل باندل"
                    title="کلاژ کامل باندل"
                    className={`aspect-square rounded-[10px] border p-1 cursor-pointer grid grid-cols-2 gap-0.5 overflow-hidden transition-all ${
                      bundlePreviewIdx === -1
                        ? "bg-white border-[#F57313] ring-1 ring-[#F57313]/30"
                        : "bg-[#F1F1FB] border-transparent hover:border-[#F57313]/50"
                    }`}
                  >
                    {bundleItems.slice(0, 4).map((bItem) => (
                      <img
                        key={bItem.id}
                        src={bItem.image || "/images/blog1.png"}
                        alt=""
                        className="w-full h-full object-contain rounded-[3px] bg-white"
                      />
                    ))}
                  </button>

                  {bundleItems.slice(0, 3).map((bItem, bIdx) => {
                    const isCurrent = bundlePreviewIdx === bIdx;
                    return (
                      <button
                        key={bItem.id}
                        type="button"
                        onClick={() => setBundlePreviewIdx(bIdx)}
                        aria-label={`پیش‌نمایش ${bItem.title}`}
                        title={bItem.title}
                        className={`aspect-square rounded-[10px] border p-1.5 cursor-pointer flex items-center justify-center overflow-hidden transition-all ${
                          isCurrent
                            ? "bg-white border-[#F57313] ring-1 ring-[#F57313]/30"
                            : "bg-[#F1F1FB] border-transparent hover:border-[#F57313]/50"
                        }`}
                      >
                        <img
                          src={bItem.image || "/images/blog1.png"}
                          alt=""
                          className="w-full h-full object-contain rounded-[6px]"
                        />
                      </button>
                    );
                  })}
                </div>
              </div>
            ) : (
              <div className="lg:col-span-3 bg-white border border-[#E6E7EF] rounded-[20px] p-5 relative flex flex-col items-center justify-between min-h-[380px] gap-4">
                {activeOffPercent > 0 && (
                  <div className="absolute top-5 right-5 z-10 bg-[#F57313] text-white rounded-[10px] w-[46px] h-[46px] flex flex-col items-center justify-center">
                    <span className="text-[14px] font-bold leading-none">
                      {Number(activeOffPercent).toLocaleString("fa-IR")}٪
                    </span>
                    <span className="text-[10px] font-light mt-0.5">تخفیف</span>
                  </div>
                )}
                {activeOffPercent > 0 && remainingSeconds > 0 && (
                  <div
                    className="absolute top-6 left-5 z-10 flex items-center gap-1.5 text-[#F57313] text-[13px] font-[600] tabular-nums"
                    aria-label="زمان باقی‌مانده تخفیف"
                  >
                    <span dir="ltr">{formatCountdownPersian(remainingSeconds)}</span>
                    <img src="/images/icon/clock.svg" alt="" className="w-[15px] h-[15px]" />
                  </div>
                )}
                <button
                  type="button"
                  onClick={() => setLightboxOpen(true)}
                  aria-label="بزرگنمایی تصویر محصول"
                  className="group flex-1 flex items-center justify-center w-full pt-8 pb-2 relative cursor-zoom-in"
                >
                  <img
                    src={activeImage}
                    alt={product.title}
                    className="max-h-[210px] max-w-full w-auto object-contain mx-auto rounded-[12px] transition-all duration-200 group-hover:scale-[1.03]"
                  />
                  <span className="absolute bottom-2 left-2 opacity-80 sm:opacity-0 sm:group-hover:opacity-100 transition-opacity w-[32px] h-[32px] rounded-[9px] bg-white/95 border border-[#E6E7EF] text-[#6F7285] group-hover:text-[#F57313] flex items-center justify-center shadow-sm">
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round">
                      <circle cx="11" cy="11" r="7" />
                      <path d="M21 21l-4.35-4.35M11 8v6M8 11h6" />
                    </svg>
                  </span>
                </button>

                {/* 4-Thumbnail Gallery Strip — Matches Figma 553:924 */}
                <div className="grid grid-cols-4 gap-2 w-full pt-2">
                  {images.slice(0, 4).map((imgUrl, idx) => {
                    const isCurrent = selectedImageIdx === idx;
                    return (
                      <button
                        key={idx}
                        type="button"
                        onClick={() => setSelectedImageIdx(idx)}
                        aria-label={`تصویر ${Number(idx + 1).toLocaleString("fa-IR")} محصول`}
                        className={`aspect-square rounded-[10px] border p-1.5 cursor-pointer flex items-center justify-center overflow-hidden transition-all ${
                          isCurrent
                            ? "bg-white border-[#F57313] ring-1 ring-[#F57313]/30"
                            : "bg-[#F1F1FB] border-transparent hover:border-[#F57313]/50"
                        }`}
                      >
                        <img
                          src={imgUrl}
                          alt=""
                          className="w-full h-full object-contain rounded-[6px]"
                        />
                      </button>
                    );
                  })}
                </div>
              </div>
            )}

            {/* Center Column: Product Info & Key Features / Included Bundle Items (403:1202) */}
            <div className="lg:col-span-6 bg-white border border-[#E6E7EF] rounded-[20px] p-5 sm:p-[28px] lg:p-[30px] flex flex-col justify-between gap-6">
              <div className="flex flex-col sm:flex-row justify-between items-start gap-4">
                <div className="space-y-3 flex-1">
                  <div className="flex flex-wrap items-center gap-2">
                    {!isBundle && product.brand && (
                      <Link
                        href={`/store?brand=${encodeURIComponent(product.brand)}`}
                        title={product.brand}
                        aria-label={`محصولات برند ${product.brand}`}
                        className="bg-[#F1F1FB] text-[#292A33] hover:text-[#F57313] hover:ring-1 hover:ring-[#F57313]/30 rounded-[8px] px-3.5 h-[32px] inline-flex items-center justify-center text-[12px] font-medium transition-all"
                      >
                        {showBrandLogo ? (
                          <img
                            src={brandLogoUrl}
                            alt={product.brand}
                            onError={() => setBrandLogoFailed(true)}
                            className="h-[20px] max-w-[96px] w-auto object-contain mix-blend-multiply"
                          />
                        ) : (
                          <span>{product.brand}</span>
                        )}
                      </Link>
                    )}
                    {productCategories.map((catName) => (
                      <Link
                        key={catName}
                        href={`/store?category=${encodeURIComponent(catName)}`}
                        className={`bg-[#F1F1FB] hover:text-[#F57313] inline-flex items-center transition-colors ${
                          isBundle
                            ? "text-[#6F7285] rounded-full px-3 h-[32px] text-[11px]"
                            : "text-[#292A33] rounded-[8px] px-3.5 h-[32px] text-[12px]"
                        }`}
                      >
                        {catName}
                      </Link>
                    ))}
                  </div>

                  <h1 className="text-[20px] lg:text-[22px] font-[600] text-[#292A33] leading-snug">
                    {product.title}
                  </h1>

                  <div className="flex flex-wrap items-center gap-3 text-[13px] text-[#6F7285] pt-1">
                    {/* Like / Dislike Pill + Satisfaction Count — Exact Figma 792:6056 */}
                    <div className="inline-flex items-center gap-4 sm:gap-5">
                      <div className="h-[32px] w-[76px] rounded-full bg-white border border-[#E6E7EF] inline-flex items-center justify-between px-2.5 shrink-0">
                        <button
                          type="button"
                          disabled={voteSatisfaction.isPending}
                          onClick={() => voteSatisfaction.mutate("like")}
                          aria-pressed={likedProduct}
                          aria-label="از این کالا راضی هستم"
                          title="از این کالا راضی هستم"
                          className="inline-flex items-center justify-center rounded-full p-0.5 cursor-pointer transition-transform hover:scale-110 text-[#14C753] disabled:opacity-50"
                        >
                          <svg
                            width="18"
                            height="18"
                            viewBox="0 0 24 24"
                            fill={likedProduct ? "#14C753" : "none"}
                            fillOpacity={likedProduct ? "0.22" : "0"}
                            stroke="currentColor"
                            strokeWidth="1.75"
                            strokeLinecap="round"
                            strokeLinejoin="round"
                          >
                            <path d="M3.9809 12.4006C3.9809 11.9752 4.14987 11.5673 4.45065 11.2665C4.75142 10.9657 5.15936 10.7968 5.58473 10.7968C6.22277 10.7968 6.83468 11.0502 7.28584 11.5014C7.73701 11.9526 7.99047 12.5645 7.99047 13.2025V16.4102C7.99047 17.0482 7.73701 17.6601 7.28584 18.1113C6.83468 18.5625 6.22277 18.8159 5.58473 18.8159C5.15936 18.8159 4.75142 18.6469 4.45065 18.3462C4.14987 18.0454 3.9809 17.6375 3.9809 17.2121V12.4006ZM14.7899 8.63642L14.5758 9.32606C14.401 9.89141 14.3136 10.1737 14.3809 10.3974C14.4376 10.5789 14.557 10.7344 14.7177 10.8361C14.919 10.9628 15.2229 10.9628 15.8324 10.9628H16.1564C18.2173 10.9628 19.2477 10.9628 19.7345 11.5722C19.7901 11.6423 19.8396 11.7163 19.8829 11.7944C20.2574 12.4744 19.8315 13.391 18.9799 15.2241C18.1988 16.9066 17.8075 17.7478 17.0826 18.2425C17.012 18.2907 16.9398 18.3361 16.8661 18.3789C16.1026 18.8159 15.1564 18.8159 13.2639 18.8159H12.8541C10.5606 18.8159 9.41467 18.8159 8.70257 18.1263C7.99047 17.4358 7.99047 16.3252 7.99047 14.1039V13.3228C7.99047 12.156 7.99047 11.5722 8.19736 11.0373C8.40506 10.5033 8.80121 10.0646 9.5951 9.18573L12.8757 5.55305C12.9583 5.46164 12.9992 5.41673 13.0361 5.38465C13.2001 5.24324 13.413 5.17169 13.6292 5.18533C13.8453 5.19897 14.0475 5.29672 14.1925 5.45763C14.2246 5.49371 14.259 5.54423 14.3288 5.64528C14.4371 5.80245 14.4908 5.88104 14.5381 5.95963C14.9615 6.65809 15.089 7.48807 14.8958 8.27716C14.8741 8.36457 14.846 8.45518 14.7899 8.63642Z" />
                          </svg>
                        </button>

                        <span className="w-[1px] h-[12px] bg-[#E6E7EF] shrink-0" />

                        <button
                          type="button"
                          onClick={() => setDissatisfiedOpen(true)}
                          aria-pressed={dislikedProduct}
                          aria-label="از خریدتان ناراضی هستید؟"
                          title="ثبت گزارش نارضایتی"
                          className={`inline-flex items-center justify-center rounded-full p-0.5 cursor-pointer transition-all hover:scale-110 ${
                            dislikedProduct
                              ? "text-[#F57313]"
                              : "text-[#6F7285] hover:text-[#F57313]"
                          }`}
                        >
                          <svg
                            width="18"
                            height="18"
                            viewBox="0 0 24 24"
                            fill={dislikedProduct ? "#F57313" : "none"}
                            fillOpacity={dislikedProduct ? "0.18" : "0"}
                            stroke="currentColor"
                            strokeWidth="1.75"
                            strokeLinecap="round"
                            strokeLinejoin="round"
                            className="-scale-y-100"
                          >
                            <path d="M3.9809 12.4006C3.9809 11.9752 4.14987 11.5673 4.45065 11.2665C4.75142 10.9657 5.15936 10.7968 5.58473 10.7968C6.22277 10.7968 6.83468 11.0502 7.28584 11.5014C7.73701 11.9526 7.99047 12.5645 7.99047 13.2025V16.4102C7.99047 17.0482 7.73701 17.6601 7.28584 18.1113C6.83468 18.5625 6.22277 18.8159 5.58473 18.8159C5.15936 18.8159 4.75142 18.6469 4.45065 18.3462C4.14987 18.0454 3.9809 17.6375 3.9809 17.2121V12.4006ZM14.7899 8.63642L14.5758 9.32606C14.401 9.89141 14.3136 10.1737 14.3809 10.3974C14.4376 10.5789 14.557 10.7344 14.7177 10.8361C14.919 10.9628 15.2229 10.9628 15.8324 10.9628H16.1564C18.2173 10.9628 19.2477 10.9628 19.7345 11.5722C19.7901 11.6423 19.8396 11.7163 19.8829 11.7944C20.2574 12.4744 19.8315 13.391 18.9799 15.2241C18.1988 16.9066 17.8075 17.7478 17.0826 18.2425C17.012 18.2907 16.9398 18.3361 16.8661 18.3789C16.1026 18.8159 15.1564 18.8159 13.2639 18.8159H12.8541C10.5606 18.8159 9.41467 18.8159 8.70257 18.1263C7.99047 17.4358 7.99047 16.3252 7.99047 14.1039V13.3228C7.99047 12.156 7.99047 11.5722 8.19736 11.0373C8.40506 10.5033 8.80121 10.0646 9.5951 9.18573L12.8757 5.55305C12.9583 5.46164 12.9992 5.41673 13.0361 5.38465C13.2001 5.24324 13.413 5.17169 13.6292 5.18533C13.8453 5.19897 14.0475 5.29672 14.1925 5.45763C14.2246 5.49371 14.259 5.54423 14.3288 5.64528C14.4371 5.80245 14.4908 5.88104 14.5381 5.95963C14.9615 6.65809 15.089 7.48807 14.8958 8.27716C14.8741 8.36457 14.846 8.45518 14.7899 8.63642Z" />
                          </svg>
                        </button>
                      </div>

                      <span className="text-[#6F7285]">
                        {Number(satisfiedCount).toLocaleString("fa-IR")}{" "}
                        نفر از این کالا راضی بودند
                      </span>
                    </div>

                    <span className="hidden sm:inline-block w-[1px] h-[12px] bg-[#E6E7EF] shrink-0" />

                    <button
                      type="button"
                      onClick={() => scrollToSection("reviews")}
                      className="text-[#656A83] hover:text-[#F57313] inline-flex items-center gap-1.5 cursor-pointer transition-colors"
                    >
                      <span>دیدگاه‌های کاربران</span>
                      <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.1" strokeLinecap="round" strokeLinejoin="round"><path d="m15 18-6-6 6-6" /></svg>
                    </button>
                  </div>
                </div>

                {showGiftBox && (
                  <Link
                    href={giftProductId ? `/store/${giftProductId}` : "#"}
                    title={`هدیه این محصول: ${giftTitle}`}
                    className="bg-white border border-[#E6E7EF] hover:border-[#F57313] rounded-[14px] p-2 w-[108px] shrink-0 text-center space-y-1.5 shadow-[0_2px_8px_rgba(41,42,51,0.03)] transition-colors block"
                  >
                    <div className="bg-[#FFF3EB] text-[#F57313] rounded-[8px] py-1.5 px-1 flex flex-col items-center gap-1">
                      <img src="/images/icon/gift.svg" alt="gift" className="w-4 h-4" />
                      <span className="text-[10px] font-[600]">به‌همراه هدیه</span>
                    </div>
                    <div className="h-[46px] flex items-center justify-center px-1">
                      <img
                        src={giftImage}
                        alt={giftTitle}
                        className="max-h-full max-w-full object-contain rounded-[4px]"
                      />
                    </div>
                    <p className="text-[10px] font-[500] text-[#292A33] leading-[15px] line-clamp-2 px-0.5">
                      {giftTitle}
                    </p>
                  </Link>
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

              {/* Bundle Included Products Grid (Exact Figma 553:1907) OR 4 Key Spec Strip (Single 553:924) */}
              {isBundle ? (
                <div className="space-y-5 border-b border-[#E6E7EF] pb-6">
                  <div className="flex flex-wrap items-center justify-between gap-2">
                    <span className="text-[13px] font-[600] text-[#F57313]">
                      باندل شامل {bundleItems.length.toLocaleString("fa-IR")} محصول:
                    </span>
                    {bundleSavings > 0 && (
                      <span className="text-[11px] sm:text-[12px] text-[#6F7285]">
                        با خرید باندلی{" "}
                        <strong className="text-[13px] font-[600] text-[#292A33]">
                          {formatPrice(bundleSavings)} تومان
                        </strong>{" "}
                        ارزونتر می‌خری!
                      </span>
                    )}
                  </div>

                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-3.5">
                    {bundleItems.map((bItem) => (
                      <Link
                        key={bItem.id}
                        href={`/store/${bItem.id}`}
                        title={bItem.title}
                        className="min-h-[60px] bg-white border border-[#E6E7EF] hover:border-[#F57313] hover:shadow-[0_3px_12px_rgba(245,115,19,0.08)] rounded-[10px] px-2.5 sm:px-3 py-2 flex items-center gap-2 sm:gap-2.5 transition-all"
                      >
                        <img
                          src={bItem.image || "/images/blog1.png"}
                          alt={bItem.title}
                          className="w-[40px] h-[40px] object-contain rounded-[6px] shrink-0"
                        />
                        <span className="flex-1 min-w-0 text-[11px] font-[500] text-[#292A33] leading-[18px] line-clamp-2">
                          {bItem.title}
                        </span>
                        <span className="shrink-0 text-[11px] text-[#6F7285] whitespace-nowrap">
                          {formatPrice(bItem.effectivePrice ?? bItem.price)}{" "}
                          <span>تومان</span>
                        </span>
                      </Link>
                    ))}
                  </div>
                </div>
              ) : (
                <div className="grid grid-cols-2 sm:grid-cols-4 gap-y-4 gap-x-2 border-y border-[#E6E7EF] py-4">
                  {heroSpecCards.map((card, i) => (
                    <div
                      key={i}
                      className="px-2 flex flex-col items-center text-center gap-1.5"
                    >
                      <img src={card.icon} alt="" className="w-[22px] h-[22px]" />
                      <span className="text-[11px] text-[#8E91A4]">{card.label}</span>
                      <span className="text-[12px] font-[600] text-[#292A33] leading-snug">
                        {card.value}
                      </span>
                    </div>
                  ))}
                </div>
              )}

              {/* 4 Orange Checkmark Technical Highlights — Backed by Product API */}
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-[12px] text-[#6F7285]">
                {productHighlights.slice(0, 4).map((item, idx) => (
                  <div key={idx} className="flex items-center gap-2">
                    <span className="w-[16px] h-[16px] rounded-full bg-[#F57313] text-white flex items-center justify-center shrink-0">
                      <svg width="10" height="10" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="3" strokeLinecap="round" strokeLinejoin="round">
                        <polyline points="20 6 9 17 4 12" />
                      </svg>
                    </span>
                    <span>{item}</span>
                  </div>
                ))}
              </div>

              {/* Bundle Return Seal Policy Notice — Exact Figma 792:6003 */}
              {isBundle && (
                <>
                  <div className="border-t border-[#E6E7EF]" />
                  <div className="flex items-center gap-2 text-[11px] sm:text-[12px] text-[#656A83]">
                    <svg
                      width="22"
                      height="22"
                      viewBox="0 0 24 24"
                      fill="none"
                      stroke="#6F7285"
                      strokeWidth="1.5"
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      className="shrink-0"
                      aria-hidden="true"
                    >
                      <path d="M21 7V12M3 7V17.161C3 18.544 4.946 19.366 8.837 21.009C10.4 21.67 11.182 22 12 22V11.355" />
                      <path d="M6 12L8 13M17 4L7 9M8.326 9.691L5.405 8.278C3.802 7.502 3 7.114 3 6.5C3 5.886 3.802 5.498 5.405 4.722L8.325 3.309C10.13 2.436 11.03 2 12 2C12.97 2 13.871 2.436 15.674 3.309L18.595 4.722C20.198 5.498 21 5.886 21 6.5C21 7.114 20.198 7.502 18.595 8.278L15.675 9.691C13.87 10.564 12.97 11 12 11C11.03 11 10.129 10.564 8.326 9.691Z" />
                      <path d="M20.7588 14.9303V16.4751C20.7589 16.4963 20.7524 16.517 20.7402 16.5343C20.7281 16.5517 20.7109 16.5649 20.6909 16.5721C20.671 16.5793 20.6493 16.5802 20.6289 16.5746C20.6084 16.569 20.5902 16.5572 20.5767 16.5409C20.2697 16.1971 19.8935 15.9221 19.4727 15.7339C19.0519 15.5458 18.5961 15.4488 18.1352 15.4492C16.3262 15.4492 14.8598 16.9156 14.8598 18.7246C14.8598 20.5336 16.3262 22 18.1352 22C19.9442 22 21.4106 20.5336 21.4106 18.7246" />
                    </svg>
                    <span>امکان برگشت کالا تنها در صورتی مورد قبول است که پلمپ کالا باز نشده باشد</span>
                  </div>
                </>
              )}
            </div>

            {/* Left Column: Buy Box Card — Exact Figma 403:1161 */}
            <div
              className={`lg:col-span-3 bg-white border border-[#E6E7EF] rounded-[20px] p-[25px] flex flex-col gap-[18px] ${
                isBundle ? "lg:self-start" : ""
              }`}
            >
              {/* Top Info Group — Figma 451:855 (gap 10px, divider #E3E6F8) */}
              <div className="flex flex-col gap-[10px]">
                <div className="flex items-center gap-[10px] py-[5px]">
                  <div className="w-[36px] h-[36px] rounded-full bg-[#FFF3EB] flex items-center justify-center shrink-0">
                    <img
                      src="/images/icon/guaranty-orange.svg"
                      alt=""
                      width={20}
                      height={20}
                      className="w-[20px] h-[20px]"
                    />
                  </div>
                  <span className="text-[13px] font-[400] text-[#292A33] leading-snug">
                    {product.warrantyTitle || "گارانتی خدمات ۲۴ ماهه دای‌تک"}
                  </span>
                </div>

                <div className="w-full h-[1px] bg-[#E3E6F8]" aria-hidden="true" />

                <div className="flex items-center gap-[10px] py-[5px]">
                  <div className="w-[36px] h-[36px] rounded-full bg-[#FFF3EB] flex items-center justify-center shrink-0">
                    <img
                      src="/images/icon/warehouse.svg"
                      alt=""
                      width={20}
                      height={20}
                      className="w-[20px] h-[20px]"
                    />
                  </div>
                  <span
                    className={`text-[13px] font-[400] leading-snug faNum ${
                      activeOutOfStock ? "text-red-500 font-[500]" : "text-[#292A33]"
                    }`}
                  >
                    {activeOutOfStock
                      ? "ناموجود در انبار"
                      : "موجود در انبار فروشگاه"}
                  </span>
                </div>

                {selectedVariantParts.length > 0 && (
                  <>
                    <div className="w-full h-[1px] bg-[#E3E6F8]" aria-hidden="true" />
                    <div className="flex flex-wrap items-center gap-2 text-[12px] text-[#292A33] pt-1">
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

              {/* Action, Authenticity & Loyalty Group — Figma 451:857 (gap 18px) */}
              <div className="flex flex-col gap-[18px]">
                {product.callForPrice ? (
                  <div className="text-center text-[15px] font-[600] text-[#F57313] py-1">
                    تماس برای استعلام قیمت
                  </div>
                ) : (
                  <div className="flex items-center justify-end gap-[10px] flex-wrap">
                    {hasDiscount && (
                      <>
                        <span className="text-[13px] font-[400] text-[#6F7285] line-through faNum">
                          {formatPrice(originalPrice)}
                        </span>
                        <span
                          className="w-[1px] h-[18px] bg-[#E3E6F8] shrink-0"
                          aria-hidden="true"
                        />
                      </>
                    )}
                    <div className="flex items-baseline gap-[3px] text-[#F57313]">
                      <span className="text-[22px] xl:text-[24px] font-[600] leading-none faNum">
                        {formatPrice(effectivePrice)}
                      </span>
                      <span className="text-[13px] font-[400]">تومان</span>
                    </div>
                  </div>
                )}

                <button
                  type="button"
                  disabled={buyDisabled || addToCart.isPending}
                  onClick={handleAddToCart}
                  className="w-full h-[50px] bg-[#F57313] hover:bg-[#e2650c] disabled:bg-gray-300 text-white rounded-[10px] px-[15px] flex items-center justify-center gap-[8px] text-[13px] font-[600] cursor-pointer transition-colors"
                >
                  <span>{buyButtonLabel}</span>
                  <img
                    src="/images/icon/cart.svg"
                    alt=""
                    width={22}
                    height={22}
                    className="w-[22px] h-[22px] brightness-0 invert"
                  />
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

                {/* Authenticity Guarantee Row — Figma 433:902 (solar:verified-check-linear) */}
                <div className="flex items-center gap-[10px] py-[5px]">
                  <div className="w-[36px] h-[36px] rounded-full bg-[#F1F1FB] flex items-center justify-center shrink-0">
                    <img
                      src="/images/icon/verified-check-gray.svg"
                      alt="تضمین اصالت کالا"
                      width={20}
                      height={20}
                      className="w-[20px] h-[20px]"
                    />
                  </div>
                  <p className="flex-1 text-[11px] font-[400] leading-[20px] text-[#6F7285] text-right">
                    تمامی کالاهای این فروشگاه اورجینال و برند بوده و با گارانتی ارائه می‌شوند
                  </p>
                </div>

                {/* Customer Club Points Pill — Figma 784:7139 */}
                <div className="w-full min-h-[30px] bg-[#FFF3EB] rounded-[8px] px-[8px] py-[4px] flex items-center justify-center gap-[4px] text-[#F57313] text-center">
                  <img
                    src="/images/icon/coin.svg"
                    alt=""
                    width={18}
                    height={18}
                    className="w-[17px] h-[17px] shrink-0"
                  />
                  <span className="text-[10.5px] xl:text-[11px] font-[400] leading-[20px] sm:whitespace-nowrap">
                    با خرید این محصول{" "}
                    <strong className="text-[11.5px] xl:text-[12.5px] font-[600]">
                      {clubPoints.toLocaleString("fa-IR")} امتیاز
                    </strong>{" "}
                    دریافت می‌کنی!
                  </span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Quick Accessories Bundle Section — Backed by Product QuickAccessories API */}
      <QuickAccessoriesSection products={quickAccessoryProducts || relatedProducts} />

      {/* On Bundle Pages (Figma 403:467), Related Products appears above Tabs */}
      {isBundle && <RelatedProductsSlider products={relatedProducts} />}

      {/* Main Content + Sticky Sidebar — Matches Figma 553:1208 & Bundle 431:818 */}
      <ProductDetailsTabsSection
        product={product}
        activeImage={activeImage}
        effectivePrice={effectivePrice}
        originalPrice={originalPrice}
        hasDiscount={hasDiscount}
        activeOutOfStock={activeOutOfStock}
        buyDisabled={buyDisabled}
        addToCartPending={addToCart.isPending}
        onAddToCart={handleAddToCart}
        cartFeedback={cartFeedback}
        inCartQty={inCartQty}
        specRows={specRows}
        bundleItems={bundleItems}
        reviews={reviews}
        currentUser={currentUser}
        onSubmitReview={handleSubmitReview}
        submitReviewPending={submitReview.isPending}
        reviewFeedback={reviewFeedback}
        onVoteReview={(reviewId) =>
          voteReview.mutate({ reviewId, isHelpful: true })
        }
      />

      {/* Related Products 5-Card Slider (for standard single products) + Bottom SEO Text */}
      {!isBundle && <RelatedProductsSlider products={relatedProducts} />}
      <div className="mt-12 pb-[88px] lg:pb-0">
        <HomepageSeoText />
      </div>

      {/* Mobile Sticky Buy Bar — Figma 1040:12100 (408x76, safe-area aware) */}
      <div
        dir="rtl"
        className="fixed bottom-0 inset-x-0 z-40 lg:hidden bg-white/95 backdrop-blur-md border-t border-[#E6E7EF] shadow-[0_-6px_24px_rgba(41,42,51,0.08)] px-[16px] pt-[10px]"
        style={{ paddingBottom: "max(10px, env(safe-area-inset-bottom))" }}
      >
        <div className="max-w-[440px] mx-auto flex items-center justify-between gap-[12px]">
          <button
            type="button"
            disabled={buyDisabled || addToCart.isPending}
            onClick={handleAddToCart}
            className="flex-1 h-[48px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] active:scale-[0.99] disabled:bg-[#D7D9E4] disabled:text-[#6F7285] text-white text-[13px] font-[600] flex items-center justify-center gap-[8px] transition-all cursor-pointer"
          >
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" aria-hidden="true">
              <path
                d="M3 4H5.2L7.4 14.5C7.6 15.4 8.4 16 9.3 16H17.5C18.4 16 19.2 15.4 19.4 14.5L21 7.5H6.5"
                stroke="currentColor"
                strokeWidth="1.7"
                strokeLinecap="round"
                strokeLinejoin="round"
              />
              <circle cx="9.5" cy="19.5" r="1.25" fill="currentColor" />
              <circle cx="17" cy="19.5" r="1.25" fill="currentColor" />
            </svg>
            <span>
              {activeOutOfStock
                ? "ناموجود"
                : addToCart.isPending
                ? "در حال افزودن..."
                : "افزودن به سبد خرید"}
            </span>
          </button>

          <div className="flex flex-col items-end shrink-0">
            {hasDiscount && (
              <span className="text-[11px] text-[#9FA2B4] line-through leading-[16px] faNum">
                {formatPrice(originalPrice)}
              </span>
            )}
            <div className="flex items-center gap-[4px]">
              <span className="text-[16px] font-[700] text-[#F57313] leading-[24px] faNum">
                {formatPrice(effectivePrice)}
              </span>
              <span className="text-[11px] font-[400] text-[#6F7285]">تومان</span>
            </div>
          </div>
        </div>
      </div>

      <ProductGalleryLightbox
        isOpen={lightboxOpen}
        onClose={() => setLightboxOpen(false)}
        images={images}
        activeIndex={selectedImageIdx}
        onSelectIndex={setSelectedImageIdx}
        productTitle={product.title}
      />

      <ShareProductModal
        open={shareOpen}
        onClose={() => setShareOpen(false)}
        title={product.title}
      />

      <DissatisfactionModal
        open={dissatisfiedOpen}
        onClose={() => setDissatisfiedOpen(false)}
        isPending={submitDissatisfaction.isPending}
        onSubmit={handleSubmitDissatisfaction}
      />
    </div>
  );
}
