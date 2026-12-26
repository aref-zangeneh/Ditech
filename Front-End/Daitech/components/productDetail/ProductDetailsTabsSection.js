"use client";

import React, { useEffect, useMemo, useRef, useState } from "react";
import Link from "next/link";
import { formatPrice } from "@/lib/formatPrice";
import sanitizeHtml from "@/utils/sanitizeHtml";

const REVIEWS_PER_PAGE = 4;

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

function TabIcon({ type, active }) {
  const color = active ? "#F57313" : "#6F7285";
  if (type === "description") {
    return (
      <svg width="22" height="22" viewBox="0 0 24 24" fill="none" className="shrink-0">
        <path
          d="M8.25 14.75H12.25M8.25 9.75H16.25M3.75 15.75V8.75C3.75 5.922 3.75 4.507 4.629 3.629C5.507 2.75 6.922 2.75 9.75 2.75H14.75C17.578 2.75 18.993 2.75 19.871 3.629C20.75 4.507 20.75 5.922 20.75 8.75V11.75C20.75 16.464 20.75 18.821 19.285 20.285C17.822 21.75 15.465 21.75 10.75 21.75H9.75C6.922 21.75 5.507 21.75 4.629 20.871C3.75 19.993 3.75 18.578 3.75 15.75Z"
          stroke={color}
          strokeWidth="1.5"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
        <path
          d="M20.75 14.25C20.75 14.5783 20.6853 14.9034 20.5597 15.2067C20.4341 15.51 20.2499 15.7856 20.0178 16.0178C19.7856 16.2499 19.51 16.4341 19.2067 16.5597C18.9034 16.6853 18.5783 16.75 18.25 16.75C17.75 16.75 17.162 16.663 16.677 16.793C16.465 16.8498 16.2717 16.9614 16.1165 17.1165C15.9614 17.2717 15.8498 17.465 15.793 17.677C15.663 18.162 15.75 18.751 15.75 19.25C15.75 19.913 15.4866 20.5489 15.0178 21.0178C14.5489 21.4866 13.913 21.75 13.25 21.75"
          stroke={color}
          strokeWidth="1.5"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
      </svg>
    );
  }
  if (type === "specs") {
    return (
      <svg width="22" height="22" viewBox="0 0 24 24" fill="none" className="shrink-0">
        <path
          d="M3 5.5H13M3 12H13M3 18.5H13M18.6 16.893C17.533 17.607 17 17.964 17 18.5C17 19.036 17.533 19.393 18.6 20.107C19.667 20.822 20.2 21.179 20.6 20.911C21 20.643 21 19.929 21 18.5C21 17.071 21 16.357 20.6 16.089C20.2 15.821 19.667 16.179 18.6 16.893ZM18.6 3.893C17.533 4.607 17 4.964 17 5.5C17 6.036 17.533 6.393 18.6 7.107C19.667 7.822 20.2 8.179 20.6 7.911C21 7.643 21 6.93 21 5.5C21 4.07 21 3.357 20.6 3.089C20.2 2.821 19.667 3.179 18.6 3.893Z"
          stroke={color}
          strokeWidth="1.5"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
      </svg>
    );
  }
  return (
    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" className="shrink-0">
      <path
        d="M8 13.5H16M8 8.5H12M6.099 19C4.79967 18.872 3.824 18.4813 3.172 17.828C2 16.657 2 14.771 2 11V10.5C2 6.729 2 4.843 3.172 3.672C4.344 2.501 6.229 2.5 10 2.5H14C17.771 2.5 19.657 2.5 20.828 3.672C21.999 4.844 22 6.729 22 10.5V11C22 14.771 22 16.657 20.828 17.828C19.656 18.999 17.771 19 14 19C13.44 19.012 12.993 19.055 12.555 19.155C11.356 19.431 10.246 20.045 9.15 20.579C7.587 21.341 6.806 21.722 6.316 21.365C5.378 20.667 6.295 18.502 6.5 17.5"
        stroke={color}
        strokeWidth="1.5"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function ThumbsUpIcon({ className = "w-5 h-5" }) {
  return (
    <svg viewBox="0 0 24 24" fill="none" className={className} aria-hidden="true">
      <path
        d="M3.9809 12.4006C3.9809 11.9752 4.14987 11.5673 4.45065 11.2665C4.75142 10.9657 5.15936 10.7968 5.58473 10.7968C6.22277 10.7968 6.83468 11.0502 7.28584 11.5014C7.73701 11.9526 7.99047 12.5645 7.99047 13.2025V16.4102C7.99047 17.0482 7.73701 17.6601 7.28584 18.1113C6.83468 18.5625 6.22277 18.8159 5.58473 18.8159C5.15936 18.8159 4.75142 18.6469 4.45065 18.3462C4.14987 18.0454 3.9809 17.6375 3.9809 17.2121V12.4006ZM14.7899 8.63642L14.5758 9.32606C14.401 9.89141 14.3136 10.1737 14.3809 10.3974C14.4376 10.5789 14.557 10.7344 14.7177 10.8361C14.919 10.9628 15.2229 10.9628 15.8324 10.9628H16.1564C18.2173 10.9628 19.2477 10.9628 19.7345 11.5722C19.7901 11.6423 19.8396 11.7163 19.8829 11.7944C20.2574 12.4744 19.8315 13.391 18.9799 15.2241C18.1988 16.9066 17.8075 17.7478 17.0826 18.2425C17.012 18.2907 16.9398 18.3361 16.8661 18.3789C16.1026 18.8159 15.1564 18.8159 13.2639 18.8159H12.8541C10.5606 18.8159 9.41467 18.8159 8.70257 18.1263C7.99047 17.4358 7.99047 16.3252 7.99047 14.1039V13.3228C7.99047 12.156 7.99047 11.5722 8.19736 11.0373C8.40506 10.5033 8.80121 10.0646 9.5951 9.18573L12.8757 5.55305C12.9583 5.46164 12.9992 5.41673 13.0361 5.38465C13.2001 5.24324 13.413 5.17169 13.6292 5.18533C13.8453 5.19897 14.0475 5.29672 14.1925 5.45763C14.2246 5.49371 14.259 5.54423 14.3288 5.64528C14.4371 5.80245 14.4908 5.88104 14.5381 5.95963C14.9615 6.65809 15.089 7.48807 14.8958 8.27716C14.8741 8.36457 14.846 8.45518 14.7899 8.63642Z"
        stroke="currentColor"
        strokeWidth="1.35"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function CommentAddIcon({ className = "w-5 h-5" }) {
  return (
    <svg viewBox="0 0 24 24" fill="none" className={className} aria-hidden="true">
      <path
        d="M13.4395 7.68165H19.1973M16.3184 4.80274V10.5606M7.75289 17.398C6.81773 17.3058 6.11552 17.0247 5.64625 16.5544C4.80273 15.7116 4.80273 14.3542 4.80273 11.6401V11.2803C4.80273 8.56619 4.80273 7.20879 5.64625 6.36599C6.48977 5.52319 7.84646 5.52247 10.5605 5.52247H11.6401M8.0415 16.3184C7.89396 17.0395 7.23397 18.597 7.90907 19.1001C8.26174 19.3571 8.82385 19.0828 9.94878 18.5344C10.7376 18.1494 11.5365 17.7082 12.3994 17.5095C12.7147 17.4375 13.0364 17.4066 13.4395 17.398C16.1535 17.398 17.5109 17.398 18.3537 16.5544C19.1591 15.7498 19.1958 14.4759 19.1973 12"
        stroke="currentColor"
        strokeWidth="1.35"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function SupportBadgeIcon() {
  return (
    <svg width="15" height="15" viewBox="0 0 18 18" fill="none" aria-hidden="true" className="shrink-0">
      <path
        d="M7.00595 11.8694L7.00481 11.8659L6.78765 11.7951C5.75486 11.43 4.84875 10.7758 4.17722 9.91041C3.6342 9.21115 3.26108 8.39528 3.08729 7.52715C2.91351 6.65903 2.9438 5.7624 3.17579 4.90799C3.40778 4.05358 3.83512 3.26475 4.4241 2.60374C5.01309 1.94272 5.7476 1.4276 6.56971 1.099C7.39181 0.770393 8.27903 0.637299 9.16137 0.710214C10.0437 0.783129 10.897 1.06006 11.654 1.51916C12.4111 1.97826 13.051 2.60697 13.5235 3.3557C13.996 4.10443 14.2881 4.9527 14.3767 5.83361C14.4075 6.14791 14.1481 6.40393 13.8326 6.40393C13.5172 6.40393 13.2646 6.14677 13.2269 5.83361C13.1249 5.02537 12.8088 4.25907 12.3112 3.61399C11.8137 2.96892 11.1528 2.46851 10.397 2.16453C9.64121 1.86056 8.8179 1.76407 8.01228 1.88504C7.20667 2.00601 6.44801 2.34006 5.81481 2.85261C5.1816 3.36516 4.69686 4.0376 4.41074 4.80035C4.12461 5.5631 4.0475 6.38845 4.18737 7.191C4.32725 7.99355 4.67903 8.74415 5.20633 9.36513C5.73362 9.98611 6.41727 10.4549 7.18653 10.723C7.38058 10.3691 7.69326 10.095 8.06953 9.94899C8.4458 9.80296 8.86153 9.79437 9.24352 9.92473C9.6255 10.0551 9.94924 10.316 10.1577 10.6616C10.3662 11.0072 10.4461 11.4153 10.3833 11.814C10.3205 12.2127 10.119 12.5765 9.81439 12.8412C9.50975 13.106 9.12146 13.2548 8.7179 13.2614C8.31434 13.268 7.92139 13.132 7.60823 12.8774C7.29507 12.6228 7.0818 12.2658 7.00595 11.8694ZM6.09962 12.7551C4.98025 12.2981 4.0016 11.5533 3.26288 10.5962C3.07512 10.8778 2.9749 11.2086 2.97487 11.5471V12.1185C2.97487 14.3712 5.1007 16.6902 8.68948 16.6902C12.2783 16.6902 14.4041 14.3712 14.4041 12.1185V11.5471C14.4041 11.0924 14.2235 10.6563 13.902 10.3348C13.5804 10.0133 13.1444 9.83269 12.6897 9.83269H10.9753C11.215 10.1528 11.3849 10.5197 11.4738 10.9097C11.5628 11.2996 11.5689 11.7038 11.4918 12.0963C11.4147 12.4887 11.256 12.8606 11.0261 13.1878C10.7962 13.5151 10.5001 13.7904 10.1571 13.9961C9.81406 14.2017 9.43168 14.333 9.03469 14.3815C8.63769 14.43 8.23494 14.3946 7.85248 14.2777C7.47002 14.1607 7.11638 13.9647 6.81443 13.7025C6.51249 13.4402 6.26896 13.1175 6.09962 12.7551ZM12.1182 6.40393C12.1182 5.3593 11.6508 4.42324 10.9136 3.79464C10.5537 3.48976 10.1347 3.26243 9.6829 3.12686C9.2311 2.9913 8.75618 2.95041 8.28786 3.00676C7.81954 3.06311 7.36788 3.21549 6.96113 3.45436C6.55438 3.69323 6.2013 4.01346 5.92396 4.39502C5.64662 4.77658 5.451 5.21125 5.34932 5.67187C5.24764 6.13248 5.24209 6.60911 5.33303 7.07197C5.42396 7.53482 5.60942 7.97393 5.8778 8.36184C6.14619 8.74975 6.49173 9.07811 6.8928 9.32638C7.40102 8.91437 8.03523 8.68925 8.68948 8.68863C9.34344 8.6886 9.97763 8.91291 10.4861 9.32409C10.9849 9.01723 11.3968 8.58774 11.6825 8.07656C11.9682 7.56537 12.1182 6.98953 12.1182 6.40393Z"
        fill="#F57313"
      />
    </svg>
  );
}

export default function ProductDetailsTabsSection({
  product,
  activeImage,
  effectivePrice,
  originalPrice,
  hasDiscount,
  activeOutOfStock,
  buyDisabled,
  addToCartPending,
  onAddToCart,
  cartFeedback = null,
  inCartQty = 0,
  specRows = [],
  bundleItems = [],
  reviews = [],
  currentUser = null,
  onSubmitReview,
  submitReviewPending = false,
  reviewFeedback = null,
  onVoteReview,
}) {
  const [activeSection, setActiveSection] = useState("description");
  const [expandDesc, setExpandDesc] = useState(false);
  const [expandSpecs, setExpandSpecs] = useState(false);
  const [selectedBundleSpecIdx, setSelectedBundleSpecIdx] = useState(0);

  const [reviewSort, setReviewSort] = useState("newest");
  const [sortMenuOpen, setSortMenuOpen] = useState(false);
  const [reviewPage, setReviewPage] = useState(1);
  const [showAllReviews, setShowAllReviews] = useState(false);
  const [votedIds, setVotedIds] = useState(() => new Set());
  const [replyingTo, setReplyingTo] = useState(null);
  const [reviewText, setReviewText] = useState("");
  const [reviewRating, setReviewRating] = useState(5);
  const [reviewValidationError, setReviewValidationError] = useState("");
  const textareaRef = useRef(null);
  const sortMenuRef = useRef(null);

  // Sync persisted per-customer review helpfulness votes from backend
  useEffect(() => {
    if (!Array.isArray(reviews)) return;
    const serverVoted = new Set(
      reviews.filter((r) => r?.userVotedHelpful).map((r) => r.id)
    );
    setVotedIds(serverVoted);
  }, [reviews]);

  useEffect(() => {
    const onDocClick = (e) => {
      if (sortMenuRef.current && !sortMenuRef.current.contains(e.target)) {
        setSortMenuOpen(false);
      }
    };
    document.addEventListener("mousedown", onDocClick);
    return () => document.removeEventListener("mousedown", onDocClick);
  }, []);

  useEffect(() => {
    const sections = ["description", "specs", "reviews"];
    const elements = sections
      .map((key) => document.getElementById(`section-${key}`))
      .filter(Boolean);
    if (elements.length === 0 || typeof IntersectionObserver === "undefined") return;

    const observer = new IntersectionObserver(
      (entries) => {
        const visible = entries
          .filter((e) => e.isIntersecting)
          .sort((a, b) => a.boundingClientRect.top - b.boundingClientRect.top);
        if (visible.length > 0) {
          const id = visible[0].target.id.replace("section-", "");
          setActiveSection(id);
        }
      },
      { rootMargin: "-15% 0px -65% 0px", threshold: 0.05 }
    );

    elements.forEach((el) => observer.observe(el));
    return () => observer.disconnect();
  }, []);

  const scrollToSection = (sectionId) => {
    setActiveSection(sectionId);
    const el = document.getElementById(`section-${sectionId}`);
    if (el) el.scrollIntoView({ behavior: "smooth", block: "start" });
  };

  const isBundle = Array.isArray(bundleItems) && bundleItems.length > 0;
  const safeBundleIdx = isBundle
    ? Math.min(selectedBundleSpecIdx, bundleItems.length - 1)
    : 0;
  const selectedBundleItem = isBundle ? bundleItems[safeBundleIdx] : null;

  const activeSpecRows = useMemo(() => {
    if (!selectedBundleItem) return specRows;
    const itemSpecs = Array.isArray(selectedBundleItem.specifications)
      ? selectedBundleItem.specifications
      : [];
    return [
      ...(selectedBundleItem.title ? [{ label: "نام محصول", value: selectedBundleItem.title }] : []),
      ...(selectedBundleItem.brand ? [{ label: "برند سازنده", value: selectedBundleItem.brand }] : []),
      ...(selectedBundleItem.category ? [{ label: "دسته‌بندی", value: selectedBundleItem.category }] : []),
      ...(selectedBundleItem.sku ? [{ label: "شناسه کالا (SKU)", value: selectedBundleItem.sku }] : []),
      ...itemSpecs.map((s) => ({ label: s.name, value: s.value })),
      ...(selectedBundleItem.effectivePrice || selectedBundleItem.price
        ? [
            {
              label: "قیمت تکی محصول",
              value: `${formatPrice(selectedBundleItem.effectivePrice || selectedBundleItem.price)} تومان`,
            },
          ]
        : []),
      ...(selectedBundleItem.warrantyTitle ? [{ label: "گارانتی", value: selectedBundleItem.warrantyTitle }] : []),
      {
        label: "وضعیت موجودی",
        value: selectedBundleItem.isOutOfStock ? "ناموجود" : "موجود در انبار",
      },
    ];
  }, [selectedBundleItem, specRows]);

  const visibleSpecs = expandSpecs ? activeSpecRows : activeSpecRows.slice(0, 6);

  const sortedReviews = useMemo(() => {
    const list = [...reviews];
    if (reviewSort === "helpful") {
      return list.sort((a, b) => (b.helpfulYesTotal || 0) - (a.helpfulYesTotal || 0));
    }
    if (reviewSort === "oldest") {
      return list.sort(
        (a, b) => new Date(a.createdOnUtc || 0).getTime() - new Date(b.createdOnUtc || 0).getTime()
      );
    }
    return list.sort(
      (a, b) => new Date(b.createdOnUtc || 0).getTime() - new Date(a.createdOnUtc || 0).getTime()
    );
  }, [reviews, reviewSort]);

  const totalPages = Math.max(1, Math.ceil(sortedReviews.length / REVIEWS_PER_PAGE));
  const safePage = Math.min(reviewPage, totalPages);
  const displayedReviews = showAllReviews
    ? sortedReviews
    : sortedReviews.slice((safePage - 1) * REVIEWS_PER_PAGE, safePage * REVIEWS_PER_PAGE);

  const handleVote = async (reviewId) => {
    setVotedIds((prev) => {
      const next = new Set(prev);
      if (next.has(reviewId)) next.delete(reviewId);
      else next.add(reviewId);
      return next;
    });
    try {
      await onVoteReview?.(reviewId);
    } catch {
      setVotedIds((prev) => {
        const next = new Set(prev);
        if (next.has(reviewId)) next.delete(reviewId);
        else next.add(reviewId);
        return next;
      });
    }
  };

  const handleReplyClick = (rev) => {
    setReplyingTo(rev);
    if (textareaRef.current) {
      textareaRef.current.focus();
      textareaRef.current.scrollIntoView({ behavior: "smooth", block: "center" });
    } else {
      const composeBox = document.getElementById("comment-compose-box");
      if (composeBox) composeBox.scrollIntoView({ behavior: "smooth", block: "center" });
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const cleaned = reviewText.trim();
    if (!cleaned) {
      setReviewValidationError("لطفاً متن دیدگاه خود را وارد کنید.");
      textareaRef.current?.focus();
      return;
    }
    setReviewValidationError("");
    const finalText = replyingTo
      ? `در پاسخ به ${replyingTo.author}: ${cleaned}`
      : cleaned;
    const authorName =
      currentUser?.fullName ||
      [currentUser?.firstName, currentUser?.lastName].filter(Boolean).join(" ") ||
      currentUser?.username ||
      currentUser?.phone ||
      "کاربر دای‌تک";

    const ok = await onSubmitReview?.({
      author: authorName,
      text: finalText,
      rating: reviewRating,
      replyToReviewId: replyingTo?.id,
      replyToAuthor: replyingTo?.author,
    });
    if (ok !== false) {
      setReviewText("");
      setReviewRating(5);
      setReplyingTo(null);
      setReviewPage(1);
    }
  };

  const sidebarJustAdded = Boolean(cartFeedback?.ok);
  const sidebarBuyLabel = product.callForPrice
    ? "تماس برای قیمت"
    : product.disableBuyButton
    ? "فروش غیرفعال"
    : activeOutOfStock
    ? "ناموجود"
    : addToCartPending
    ? "در حال افزودن..."
    : sidebarJustAdded
    ? "به سبد خرید اضافه شد"
    : inCartQty > 0
    ? "افزودن یک عدد دیگر"
    : "افزودن به سبد";

  const sortLabels = {
    newest: "جدیدترین",
    helpful: "مفیدترین",
    oldest: "قدیمی‌ترین",
  };

  const hasDescription = Boolean(
    product.description && product.description.replace(/<[^>]*>/g, "").trim()
  );

  return (
    <div className="max-w-[1340px] mx-auto px-4 mt-8 yekanImp">
      <div className="flex flex-col lg:flex-row gap-5 items-start">
        {/* Right Sticky Sidebar — Exact Figma 553:1437 */}
        <aside className="w-full lg:w-[318px] lg:sticky lg:top-6 space-y-5 shrink-0">
          {/* Card 1: Section Navigation Tabs (553:1438) */}
          <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-5 lg:p-[25px] space-y-2.5">
            {[
              { key: "description", label: "توضیحات" },
              { key: "specs", label: "مشخصات فنی" },
              { key: "reviews", label: "دیدگاه‌ها" },
            ].map((tab) => {
              const isActive = activeSection === tab.key;
              return (
                <button
                  key={tab.key}
                  type="button"
                  onClick={() => scrollToSection(tab.key)}
                  className={`w-full h-[44px] px-[11px] rounded-[10px] flex items-center justify-between gap-2 text-[13px] cursor-pointer transition-colors ${
                    isActive
                      ? "bg-[#FFF3EB] text-[#F57313] font-[500]"
                      : "bg-white text-[#6F7285] hover:bg-[#F9F9FD] hover:text-[#292A33]"
                  }`}
                >
                  <span className="flex items-center gap-2.5">
                    <TabIcon type={tab.key} active={isActive} />
                    <span>{tab.label}</span>
                  </span>
                  {isActive && (
                    <svg
                      width="14"
                      height="14"
                      viewBox="0 0 24 24"
                      fill="none"
                      stroke="#F57313"
                      strokeWidth="2.2"
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      className="shrink-0"
                    >
                      <path d="m15 18-6-6 6-6" />
                    </svg>
                  )}
                </button>
              );
            })}
          </div>

          {/* Card 2: Sticky Mini Product Card (553:1455) */}
          <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-5 lg:p-[25px] space-y-5">
            <div className="flex items-start gap-3.5">
              {isBundle && bundleItems.length >= 4 ? (
                <div className="w-[88px] h-[88px] rounded-[10px] grid grid-cols-2 gap-1 p-1 bg-[#F9F9FD] border border-[#E6E7EF] shrink-0">
                  {bundleItems.slice(0, 4).map((bItem) => (
                    <img
                      key={bItem.id}
                      src={bItem.image || "/images/blog1.png"}
                      alt={bItem.title}
                      className="w-full h-full object-contain rounded-[4px] bg-white"
                    />
                  ))}
                </div>
              ) : (
                <img
                  src={activeImage}
                  alt={product.title}
                  className="w-[88px] h-[88px] object-contain rounded-[10px] shrink-0"
                />
              )}
              <div className="flex-1 min-w-0 flex flex-col justify-between min-h-[88px] gap-1">
                <p className="text-[13px] font-[500] text-[#292A33] leading-[22px] line-clamp-2">
                  {product.title}
                </p>
                {product.callForPrice ? (
                  <p className="text-[12px] font-[600] text-[#F57313] self-end">
                    تماس برای قیمت
                  </p>
                ) : (
                  <div className="flex flex-col items-end self-end">
                    {hasDiscount && (
                      <span className="text-[11px] text-[#6F7285] line-through leading-[18px]">
                        {formatPrice(originalPrice)}
                      </span>
                    )}
                    <div className="flex items-baseline gap-1 text-[#F57313]">
                      <span className="text-[13px] font-[700]">
                        {formatPrice(effectivePrice)}
                      </span>
                      <span className="text-[11px]">تومان</span>
                    </div>
                  </div>
                )}
              </div>
            </div>

            <div className="border-t border-[#E6E7EF] divide-y divide-[#E6E7EF]">
              {product.warrantyTitle && (
                <div className="flex items-center gap-2.5 py-3">
                  <span className="w-[32px] h-[32px] rounded-full bg-[#FFF3EB] flex items-center justify-center shrink-0">
                    <img src="/images/icon/guaranty-orange.svg" alt="" className="w-[18px] h-[18px]" />
                  </span>
                  <span className="text-[11px] text-[#292A33] leading-[20px]">
                    {product.warrantyTitle}
                  </span>
                </div>
              )}

              <div className="flex items-center gap-2.5 pt-3">
                <span className="w-[32px] h-[32px] rounded-full bg-[#FFF3EB] flex items-center justify-center shrink-0">
                  <img src="/images/icon/warehouse.svg" alt="" className="w-[18px] h-[18px]" />
                </span>
                <span
                  className={`text-[11px] leading-[20px] ${
                    activeOutOfStock ? "text-red-500 font-[500]" : "text-[#292A33]"
                  }`}
                >
                  {activeOutOfStock ? "ناموجود در انبار" : "موجود در انبار فروشگاه"}
                </span>
              </div>
            </div>

            <div className="space-y-2.5">
              <button
                type="button"
                disabled={buyDisabled || addToCartPending}
                onClick={onAddToCart}
                className={`w-full h-[50px] disabled:bg-gray-300 text-white rounded-[10px] text-[13px] font-[600] cursor-pointer transition-all duration-200 flex items-center justify-center gap-2 ${
                  sidebarJustAdded
                    ? "bg-[#14C753] hover:bg-[#12b34a]"
                    : "bg-[#F57313] hover:bg-[#e2650c]"
                }`}
              >
                {sidebarJustAdded && (
                  <svg
                    width="17"
                    height="17"
                    viewBox="0 0 24 24"
                    fill="none"
                    stroke="currentColor"
                    strokeWidth="2.6"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    className="shrink-0"
                    aria-hidden="true"
                  >
                    <path d="M20 6 9 17l-5-5" />
                  </svg>
                )}
                <span>{sidebarBuyLabel}</span>
              </button>

              {inCartQty > 0 && (
                <div className="flex items-center justify-between gap-2 rounded-[10px] bg-[#ECFDF3] border border-[#BBF7D0] px-3 py-2.5 text-[12px]">
                  <span className="inline-flex items-center gap-1.5 font-[500] text-[#15803D]">
                    <svg
                      width="15"
                      height="15"
                      viewBox="0 0 24 24"
                      fill="none"
                      stroke="currentColor"
                      strokeWidth="2.4"
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      className="shrink-0"
                      aria-hidden="true"
                    >
                      <path d="M20 6 9 17l-5-5" />
                    </svg>
                    <span>در سبد شما ({formatPrice(inCartQty)} عدد)</span>
                  </span>
                  <Link
                    href="/cart"
                    className="inline-flex items-center gap-0.5 font-[600] text-[#F57313] hover:underline whitespace-nowrap"
                  >
                    <span>مشاهده سبد</span>
                    <svg
                      width="13"
                      height="13"
                      viewBox="0 0 24 24"
                      fill="none"
                      stroke="currentColor"
                      strokeWidth="2.2"
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      className="shrink-0"
                      aria-hidden="true"
                    >
                      <path d="m15 18-6-6 6-6" />
                    </svg>
                  </Link>
                </div>
              )}

              {cartFeedback && !cartFeedback.ok && (
                <div className="text-center text-[12px] rounded-[10px] py-2 px-2.5 border text-red-600 bg-red-50 border-red-200">
                  {cartFeedback.msg}
                </div>
              )}
            </div>
          </div>
        </aside>

        {/* Left Main Content Sections — Exact Figma 553:1209 */}
        <div className="flex-1 min-w-0 w-full space-y-5">
          {/* 1. Description Card (553:1210) */}
          <section
            id="section-description"
            className="bg-white border border-[#E6E7EF] rounded-[18px] p-5 sm:p-[30px] space-y-5 scroll-mt-6"
          >
            <h2 className="text-[16px] sm:text-[17px] font-[600] text-[#292A33]">
              {product.title}
            </h2>

            <div className="flex flex-col md:flex-row gap-6 items-start">
              <div className="flex-1 min-w-0 space-y-4">
                {hasDescription ? (
                  <>
                    <div
                      className={`text-[13px] leading-[30px] text-[#6F7285] whitespace-pre-line ${
                        expandDesc ? "" : "line-clamp-6"
                      }`}
                      dangerouslySetInnerHTML={{ __html: sanitizeHtml(product.description) }}
                    />
                    {product.description.replace(/<[^>]*>/g, "").trim().length >= 240 && (
                      <button
                        type="button"
                        onClick={() => setExpandDesc((v) => !v)}
                        className="inline-flex items-center gap-1.5 text-[#F57313] hover:opacity-80 text-[13px] font-[500] cursor-pointer transition-opacity"
                      >
                        <span>{expandDesc ? "نمایش کمتر" : "مشاهده بیشتر"}</span>
                        <svg
                          width="14"
                          height="14"
                          viewBox="0 0 24 24"
                          fill="none"
                          stroke="currentColor"
                          strokeWidth="2.2"
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          className={`transition-transform duration-200 ${expandDesc ? "rotate-180" : ""}`}
                        >
                          <path d="m6 9 6 6 6-6" />
                        </svg>
                      </button>
                    )}
                  </>
                ) : (
                  <p className="text-[13px] leading-[28px] text-[#8E91A4]">
                    توضیحاتی برای این محصول ثبت نشده است.
                  </p>
                )}
              </div>

              <div className="w-[190px] h-[190px] sm:w-[220px] sm:h-[220px] lg:w-[240px] lg:h-[240px] shrink-0 mx-auto md:mx-0 flex items-center justify-center">
                {isBundle && bundleItems.length >= 4 ? (
                  <div className="w-full h-full grid grid-cols-2 gap-2.5 p-2 rounded-[16px] bg-[#F9F9FD] border border-[#E6E7EF]">
                    {bundleItems.slice(0, 4).map((bItem) => (
                      <div
                        key={bItem.id}
                        className="bg-white rounded-[10px] p-1.5 flex items-center justify-center overflow-hidden"
                      >
                        <img
                          src={bItem.image || "/images/blog1.png"}
                          alt={bItem.title}
                          className="max-w-full max-h-full w-auto h-auto object-contain rounded-[6px]"
                        />
                      </div>
                    ))}
                  </div>
                ) : (
                  <img
                    src={activeImage}
                    alt={product.title}
                    className="max-w-full max-h-full w-auto h-auto object-contain rounded-[12px]"
                  />
                )}
              </div>
            </div>
          </section>

          {/* 2. Technical Specifications Card (553:1219 / Bundle 449:582) */}
          <section
            id="section-specs"
            className="bg-white border border-[#E6E7EF] rounded-[18px] p-5 sm:p-[30px] space-y-6 scroll-mt-6"
          >
            <div className="flex flex-wrap items-center justify-between gap-3">
              <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
                {selectedBundleItem ? selectedBundleItem.title : product.title}
              </h2>

              {selectedBundleItem && (
                <Link
                  href={`/store/${selectedBundleItem.id}`}
                  className="inline-flex items-center gap-1 text-[12px] text-[#F57313] hover:opacity-80 transition-opacity"
                >
                  <span>مشاهده صفحه این محصول</span>
                  <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.2" strokeLinecap="round" strokeLinejoin="round">
                    <path d="m15 18-6-6 6-6" />
                  </svg>
                </Link>
              )}
            </div>

            {/* Interactive Per-Product Bundle Spec Selector — Exact Figma 936:7089 */}
            {isBundle && (
              <div
                className="flex flex-wrap items-center gap-3 sm:gap-4"
                role="tablist"
                aria-label="انتخاب محصول داخل باندل برای مشاهده مشخصات فنی"
              >
                {bundleItems.map((bItem, idx) => {
                  const isActiveItem = idx === safeBundleIdx;
                  return (
                    <button
                      key={bItem.id}
                      type="button"
                      role="tab"
                      aria-selected={isActiveItem}
                      title={bItem.title}
                      onClick={() => {
                        setSelectedBundleSpecIdx(idx);
                        setExpandSpecs(false);
                      }}
                      className={`h-[56px] rounded-[10px] bg-white flex items-center shrink-0 cursor-pointer transition-all ${
                        isActiveItem
                          ? "border-2 border-[#F57313] px-3 py-2 gap-2.5 max-w-full w-[195px] sm:w-[225px] shadow-[0_2px_10px_rgba(245,115,19,0.08)]"
                          : "border border-[#E6E7EF] hover:border-[#F57313]/60 p-2 w-[56px] justify-center"
                      }`}
                    >
                      <img
                        src={bItem.image || "/images/blog1.png"}
                        alt={bItem.title}
                        className="w-[40px] h-[40px] object-contain rounded-[6px] shrink-0"
                      />
                      {isActiveItem && (
                        <span className="text-[11px] font-[500] text-[#292A33] leading-[18px] text-right line-clamp-2 flex-1 min-w-0">
                          {bItem.title}
                        </span>
                      )}
                    </button>
                  );
                })}
              </div>
            )}

            <div className="divide-y divide-[#E6E7EF]">
              {visibleSpecs.map((row, idx) => (
                <div
                  key={idx}
                  className="flex flex-col sm:flex-row sm:items-center gap-1.5 sm:gap-6 py-3.5 text-[13px]"
                >
                  <div className="sm:w-[220px] shrink-0 text-[#6F7285] font-[400]">
                    {row.label}
                  </div>
                  <div className="flex-1 text-[#292A33] font-[600] faNum">
                    {row.value}
                  </div>
                </div>
              ))}
            </div>

            {activeSpecRows.length > 6 && (
              <button
                type="button"
                onClick={() => setExpandSpecs((v) => !v)}
                className="inline-flex items-center gap-1.5 text-[#F57313] hover:opacity-80 text-[13px] font-[500] cursor-pointer transition-opacity"
              >
                <span>{expandSpecs ? "نمایش کمتر" : "مشاهده بیشتر"}</span>
                <svg
                  width="14"
                  height="14"
                  viewBox="0 0 24 24"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="2.2"
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  className={`transition-transform duration-200 ${expandSpecs ? "rotate-180" : ""}`}
                >
                  <path d="m6 9 6 6 6-6" />
                </svg>
              </button>
            )}
          </section>

          {/* 3. Reviews / Comments Card — Exact Figma 792:6066 (With Comments) & 553:1417 (Empty) */}
          <section
            id="section-reviews"
            className="bg-white border border-[#E6E7EF] rounded-[18px] p-5 sm:p-[30px] scroll-mt-6"
          >
            <div className="flex flex-col-reverse lg:flex-row gap-8 lg:gap-[40px] items-start">
              {/* Right Column: Reviews Header + List / Empty State */}
              <div className="flex-1 min-w-0 w-full space-y-6">
                {/* Header Row */}
                <div className="flex items-center justify-between gap-3">
                  <div className="flex items-center gap-3">
                    <h2 className="text-[18px] font-[600] text-[#292A33]">دیدگاه‌ها</h2>
                    <span className="text-[13px] text-[#6F7285]">
                      {reviews.length.toLocaleString("fa-IR")} دیدگاه
                    </span>
                  </div>

                  {/* Sort Dropdown — Shown only when comments exist (Matches Figma 792:6078 vs 553:1426) */}
                  {reviews.length > 0 && (
                    <div ref={sortMenuRef} className="relative">
                      <button
                        type="button"
                        onClick={() => setSortMenuOpen((v) => !v)}
                        className="h-[37px] px-3 bg-white border border-[#E6E7EF] hover:border-[#F57313] rounded-[10px] inline-flex items-center gap-2 text-[13px] text-[#6F7285] cursor-pointer transition-colors"
                      >
                        <span>{sortLabels[reviewSort]}</span>
                        <svg
                          width="13"
                          height="13"
                          viewBox="0 0 24 24"
                          fill="none"
                          stroke="#F57313"
                          strokeWidth="2.2"
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          className={`transition-transform ${sortMenuOpen ? "rotate-180" : ""}`}
                        >
                          <path d="m6 9 6 6 6-6" />
                        </svg>
                      </button>

                      {sortMenuOpen && (
                        <div className="absolute left-0 top-[42px] z-20 min-w-[132px] bg-white border border-[#E6E7EF] rounded-[10px] shadow-[0_8px_24px_rgba(41,42,51,0.1)] p-1.5 space-y-0.5">
                          {Object.entries(sortLabels).map(([key, label]) => (
                            <button
                              key={key}
                              type="button"
                              onClick={() => {
                                setReviewSort(key);
                                setReviewPage(1);
                                setSortMenuOpen(false);
                              }}
                              className={`w-full text-right px-3 py-1.5 rounded-[7px] text-[12px] cursor-pointer transition-colors ${
                                reviewSort === key
                                  ? "bg-[#FFF3EB] text-[#F57313] font-[500]"
                                  : "text-[#6F7285] hover:bg-[#F9F9FD] hover:text-[#292A33]"
                              }`}
                            >
                              {label}
                            </button>
                          ))}
                        </div>
                      )}
                    </div>
                  )}
                </div>

                {/* Empty Comments State — Exact Figma 553:1429 */}
                {reviews.length === 0 ? (
                  <div className="py-5 flex flex-col items-center justify-center gap-3 text-center">
                    <img
                      src="/images/empty-comments.png"
                      alt=""
                      width={64}
                      height={64}
                      className="w-[64px] h-[64px] object-contain"
                    />
                    <p className="text-[13px] text-[#292A33]">
                      هنوز دیدگاهی برای این محصول ثبت نشده!
                    </p>
                  </div>
                ) : (
                  /* Populated Comments List — Exact Figma 792:6084 */
                  <div className="space-y-6">
                    <div className="divide-y divide-[#E6E7EF]">
                      {displayedReviews.map((rev, idx) => {
                        const isVoted = votedIds.has(rev.id);
                        const isBuyer = Boolean(rev.isBuyer || rev.verifiedPurchase);
                        const helpfulCount = Number(rev.helpfulYesTotal || 0);

                        return (
                          <article
                            key={rev.id || idx}
                            className="py-6 first:pt-0 last:pb-0 space-y-5"
                          >
                            {/* Main Comment */}
                            <div className="space-y-2.5">
                              <div className="flex flex-wrap items-center justify-between gap-2">
                                <div className="flex items-center gap-3 text-[13px] text-[#6F7285]">
                                  <span className="font-[600]">{rev.author || "کاربر دای‌تک"}</span>
                                  <span className="w-[6px] h-[6px] rounded-[1.5px] bg-[#F57313] shrink-0" />
                                  <span>{formatPersianDate(rev.createdOnUtc)}</span>
                                </div>

                                {isBuyer && (
                                  <span className="bg-[#D0FFD8] text-[#1F9A11] text-[12px] rounded-full px-2.5 py-0.5 leading-snug">
                                    خریدار
                                  </span>
                                )}
                              </div>

                              <p className="text-[13px] text-[#292A33] leading-[30px]">
                                {rev.text}
                              </p>

                              {/* Bottom Action Row: Thumbs-up on Right + Reply on Left */}
                              <div className="flex items-center justify-between pt-1">
                                <button
                                  type="button"
                                  onClick={() => handleVote(rev.id)}
                                  aria-label="مفید بود"
                                  className={`h-[30px] px-2.5 rounded-[7px] inline-flex items-center gap-1.5 text-[13px] cursor-pointer transition-colors ${
                                    isVoted
                                      ? "bg-[#F57313] text-white"
                                      : "bg-[#F1F1FB] text-[#6F7285] hover:bg-[#FFF3EB] hover:text-[#F57313]"
                                  }`}
                                >
                                  <ThumbsUpIcon className="w-[18px] h-[18px]" />
                                  <span>{helpfulCount.toLocaleString("fa-IR")}</span>
                                </button>

                                {product.allowCustomerReviews !== false && (
                                  <button
                                    type="button"
                                    onClick={() => handleReplyClick(rev)}
                                    className="h-[30px] px-2.5 rounded-[7px] bg-[#F1F1FB] hover:bg-[#FFF3EB] text-[#6F7285] hover:text-[#F57313] inline-flex items-center gap-1.5 text-[12px] cursor-pointer transition-colors"
                                  >
                                    <CommentAddIcon className="w-[18px] h-[18px]" />
                                    <span>ثبت پاسخ</span>
                                  </button>
                                )}
                              </div>
                            </div>

                            {/* Support / Admin Threaded Reply — Exact Figma 792:6105 */}
                            {rev.replyText && (
                              <div className="pr-5 sm:pr-7 mr-2 sm:mr-4 border-r border-[#E6E7EF] space-y-2.5">
                                <div className="flex flex-wrap items-center gap-2.5 text-[13px] text-[#6F7285]">
                                  <span className="font-[600]">پشتیبانی دای‌تک</span>
                                  <span className="h-[24px] px-2 rounded-[7px] bg-[#FFF3EB] text-[#F57313] inline-flex items-center gap-1 text-[11px]">
                                    <SupportBadgeIcon />
                                    <span>پشتیبانی</span>
                                  </span>
                                </div>

                                <p className="text-[13px] text-[#292A33] leading-[30px]">
                                  {rev.replyText}
                                </p>
                              </div>
                            )}
                          </article>
                        );
                      })}
                    </div>

                    {/* Show More Link (Matches Figma 792:6162) */}
                    {sortedReviews.length > REVIEWS_PER_PAGE && (
                      <button
                        type="button"
                        onClick={() => setShowAllReviews((v) => !v)}
                        className="inline-flex items-center gap-1.5 text-[#F57313] hover:opacity-80 text-[13px] font-[500] cursor-pointer transition-opacity"
                      >
                        <span>{showAllReviews ? "نمایش صفحه‌بندی" : "مشاهده بیشتر"}</span>
                        <svg
                          width="14"
                          height="14"
                          viewBox="0 0 24 24"
                          fill="none"
                          stroke="currentColor"
                          strokeWidth="2.2"
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          className={`transition-transform duration-200 ${showAllReviews ? "rotate-180" : ""}`}
                        >
                          <path d="m6 9 6 6 6-6" />
                        </svg>
                      </button>
                    )}

                    {/* Pagination Pills (Matches Figma 792:6166) */}
                    {!showAllReviews && totalPages > 1 && (
                      <div className="flex flex-wrap items-center justify-center gap-2 pt-2">
                        <button
                          type="button"
                          disabled={safePage >= totalPages}
                          onClick={() => setReviewPage((p) => Math.min(totalPages, p + 1))}
                          className="w-[94px] h-[37px] rounded-[10px] bg-[#F57313] hover:bg-[#e2650c] disabled:bg-[#F1F1FB] disabled:text-[#9CA0B5] text-white text-[13px] cursor-pointer transition-colors"
                        >
                          بعدی
                        </button>

                        {Array.from({ length: totalPages }, (_, i) => i + 1).map((pageNum) => {
                          const isCurrent = pageNum === safePage;
                          return (
                            <button
                              key={pageNum}
                              type="button"
                              onClick={() => setReviewPage(pageNum)}
                              className={`w-[37px] h-[37px] rounded-[10px] border text-[13px] cursor-pointer transition-colors ${
                                isCurrent
                                  ? "bg-[#F1F1FB] border-[#E6E7EF] text-[#292A33] font-[600]"
                                  : "bg-white border-[#E6E7EF] text-[#6F7285] hover:border-[#F57313] hover:text-[#F57313]"
                              }`}
                            >
                              {pageNum.toLocaleString("fa-IR")}
                            </button>
                          );
                        })}

                        <button
                          type="button"
                          disabled={safePage <= 1}
                          onClick={() => setReviewPage((p) => Math.max(1, p - 1))}
                          className="w-[94px] h-[37px] rounded-[10px] bg-white border border-[#E6E7EF] hover:border-[#F57313] disabled:opacity-50 text-[#6F7285] hover:text-[#F57313] text-[13px] cursor-pointer transition-colors"
                        >
                          قبلی
                        </button>
                      </div>
                    )}
                  </div>
                )}
              </div>

              {/* Left Column: Write Comment Panel — Exact Figma 792:6068 (Logged-in) & 553:1419 (Guest) */}
              <div id="comment-compose-box" className="w-full lg:w-[318px] shrink-0 space-y-5">
                <h3 className="text-[16px] font-[600] text-[#292A33]">
                  دیدگاه‌تان را اینجا بنویسید
                </h3>

                {product.allowCustomerReviews === false ? (
                  <p className="text-[13px] text-[#6F7285] leading-7">
                    ثبت دیدگاه برای این محصول توسط مدیریت غیرفعال شده است.
                  </p>
                ) : !currentUser ? (
                  /* Guest State — Exact Figma 553:1419 */
                  <div className="space-y-5">
                    <p className="text-[13px] text-[#292A33] leading-7">
                      برای ارسال نظر باید به حساب کاربری‌تون وارد بشید!
                    </p>
                    <Link
                      href={`/login?redirect=${encodeURIComponent(`/store/${product.id}#section-reviews`)}`}
                      className="w-full h-[48px] bg-[#F57313] hover:bg-[#e2650c] text-white rounded-[10px] text-[13px] font-[500] flex items-center justify-center transition-colors"
                    >
                      ورود و ارسال دیدگاه
                    </Link>
                  </div>
                ) : (
                  /* Logged-In State — Exact Figma 792:6068 */
                  <form onSubmit={handleSubmit} className="space-y-5">
                    {replyingTo && (
                      <div className="flex items-center justify-between gap-2 bg-[#FFF3EB] text-[#F57313] rounded-[10px] px-3 py-2 text-[12px]">
                        <span className="truncate">
                          پاسخ به دیدگاه {replyingTo.author}
                        </span>
                        <button
                          type="button"
                          onClick={() => setReplyingTo(null)}
                          className="shrink-0 font-[700] cursor-pointer hover:opacity-75"
                          aria-label="انصراف از پاسخ"
                        >
                          ×
                        </button>
                      </div>
                    )}

                    <div className="space-y-2">
                      <span className="block text-[13px] text-[#292A33]">
                        امتیاز شما به این محصول
                      </span>
                      <div className="flex items-center gap-1.5" role="radiogroup" aria-label="امتیاز محصول">
                        {[1, 2, 3, 4, 5].map((star) => (
                          <button
                            key={star}
                            type="button"
                            onClick={() => setReviewRating(star)}
                            aria-label={`${star} ستاره`}
                            aria-checked={reviewRating === star}
                            role="radio"
                            className="p-0.5 cursor-pointer transition-transform hover:scale-110"
                          >
                            <svg
                              width="22"
                              height="22"
                              viewBox="0 0 24 24"
                              fill={star <= reviewRating ? "#F57313" : "none"}
                              stroke={star <= reviewRating ? "#F57313" : "#CBD5E1"}
                              strokeWidth="1.8"
                            >
                              <polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2" />
                            </svg>
                          </button>
                        ))}
                      </div>
                    </div>

                    <div className="space-y-2.5">
                      <label
                        htmlFor="product-review-textarea"
                        className="block text-[13px] text-[#292A33]"
                      >
                        دیدگاه شما
                      </label>
                      <textarea
                        ref={textareaRef}
                        id="product-review-textarea"
                        rows={4}
                        value={reviewText}
                        onChange={(e) => {
                          setReviewText(e.target.value);
                          if (reviewValidationError) setReviewValidationError("");
                        }}
                        className="w-full h-[108px] rounded-[10px] bg-[#F1F1FB] border border-transparent focus:border-[#F57313] focus:bg-white p-4 text-[13px] text-[#292A33] focus:outline-none resize-none transition-colors"
                      />
                      {reviewValidationError && (
                        <p className="text-[12px] text-red-500">{reviewValidationError}</p>
                      )}
                    </div>

                    <button
                      type="submit"
                      disabled={submitReviewPending}
                      className="w-full h-[48px] bg-[#F57313] hover:bg-[#e2650c] disabled:opacity-60 text-white rounded-[10px] text-[13px] font-[500] cursor-pointer transition-colors"
                    >
                      {submitReviewPending ? "در حال ارسال..." : "ارسال دیدگاه"}
                    </button>

                    {reviewFeedback && (
                      <div
                        className={`text-[12px] text-center rounded-[10px] py-2 px-3 ${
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
  );
}
