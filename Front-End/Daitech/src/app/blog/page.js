"use client";

import React, { useState, Suspense } from "react";
import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useBlogs } from "@/hooks/useBlogs";

const FALLBACK_IMAGE = "/images/blog1.png";

function BlogArchiveCard({ post }) {
  const [imgSrc, setImgSrc] = useState(post?.image || FALLBACK_IMAGE);

  return (
    <Link
      href={`/blog/${encodeURIComponent(post.slug)}`}
      className="group flex flex-col bg-white border border-[#E6E7EF] hover:border-[#F57313] hover:shadow-[0px_6px_18px_rgba(41,42,51,0.06)] rounded-[18px] overflow-hidden transition-all duration-200"
    >
      <div className="relative w-full aspect-[16/10] bg-[#F1F1FB] overflow-hidden">
        <img
          src={imgSrc}
          alt={post.title}
          loading="lazy"
          onError={() => {
            if (imgSrc !== FALLBACK_IMAGE) setImgSrc(FALLBACK_IMAGE);
          }}
          className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-105"
        />
        {Array.isArray(post.tags) && post.tags.length > 0 && (
          <span className="absolute top-3 right-3 bg-white/95 text-[#292A33] text-[11px] font-[500] px-2.5 py-1 rounded-full">
            {post.tags[0]}
          </span>
        )}
      </div>

      <div className="p-5 flex flex-col justify-between gap-3 flex-1">
        <div className="flex flex-col gap-2">
          <h2 className="text-[15px] sm:text-[16px] font-[600] text-[#292A33] group-hover:text-[#F57313] transition-colors line-clamp-2 leading-[26px]">
            {post.title}
          </h2>
          {post.excerpt && (
            <p className="text-[13px] text-[#6F7285] line-clamp-2 leading-[22px]">
              {post.excerpt}
            </p>
          )}
        </div>

        <div className="pt-3 border-t border-[#F1F1FB] flex items-center justify-between text-[12px] text-[#6F7285] faNum">
          <span>{post.publishedLabel}</span>
          <span>
            {Number(post.readingTimeMinutes || 2).toLocaleString("fa-IR")} دقیقه مطالعه
          </span>
        </div>
      </div>
    </Link>
  );
}

function BlogArchiveContent() {
  const searchParams = useSearchParams();
  const initialTag = searchParams.get("tag") || "";
  const [searchInput, setSearchInput] = useState("");
  const [query, setQuery] = useState("");
  const [selectedTag, setSelectedTag] = useState(initialTag);
  const [page, setPage] = useState(1);

  const { data, isLoading, isError } = useBlogs({
    page,
    pageSize: 9,
    q: query,
    tag: selectedTag,
  });

  const posts = Array.isArray(data?.posts) ? data.posts : [];
  const tags = Array.isArray(data?.tags) ? data.tags : [];
  const pagination = data?.pagination || { page: 1, totalPages: 1, totalItems: 0 };

  const handleSearch = (e) => {
    e.preventDefault();
    setQuery(searchInput.trim());
    setPage(1);
  };

  return (
    <main className="w-full max-w-[1340px] mx-auto px-4 py-8 lg:py-12 yekanImp">
      {/* Breadcrumb — Exact Figma Pill */}
      <nav
        aria-label="مسیر صفحه"
        className="inline-flex flex-wrap items-center gap-2 bg-white border border-[#E6E7EF] rounded-[10px] px-3.5 py-2 text-[12px] text-[#6F7285] mb-6"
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
        <span className="text-[#292A33] font-[500]">بلاگ دای‌تک</span>
      </nav>

      {/* Header + Search */}
      <div className="bg-white border border-[#E6E7EF] rounded-[18px] p-5 lg:p-8 mb-8 flex flex-col lg:flex-row lg:items-center lg:justify-between gap-5">
        <div className="flex flex-col gap-2">
          <div className="flex items-center gap-2.5">
            <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
            <h1 className="text-[20px] lg:text-[24px] font-[700] text-[#292A33]">
              مجله و بلاگ تخصصی دای‌تک
            </h1>
          </div>
          <p className="text-[13px] lg:text-[14px] text-[#6F7285]">
            راهنمای خرید، نقد و بررسی تخصصی و آموزش نگهداری انواع ویدئو پروژکتور و تجهیزات سینمای خانگی
          </p>
        </div>

        <form onSubmit={handleSearch} className="flex items-center gap-2 w-full lg:w-[360px]">
          <input
            type="text"
            value={searchInput}
            onChange={(e) => {
              setSearchInput(e.target.value);
              if (e.target.value === "") {
                setQuery("");
                setPage(1);
              }
            }}
            placeholder="جستجو در مقالات بلاگ..."
            className="flex-1 h-[44px] px-4 rounded-[12px] border border-[#E6E7EF] focus:border-[#F57313] focus:outline-none text-[13px] text-[#292A33] bg-[#FAFAFD]"
          />
          <button
            type="submit"
            className="h-[44px] px-5 rounded-[12px] bg-[#F57313] hover:bg-[#e0650a] text-white text-[13px] font-[500] transition-colors shrink-0 cursor-pointer"
          >
            جستجو
          </button>
        </form>
      </div>

      {/* Tag Filter Pills */}
      {tags.length > 0 && (
        <div className="flex flex-wrap items-center gap-2 mb-7">
          <button
            type="button"
            onClick={() => {
              setSelectedTag("");
              setPage(1);
            }}
            className={`px-3.5 py-1.5 rounded-full text-[12px] font-[500] transition-colors cursor-pointer ${
              selectedTag === ""
                ? "bg-[#F57313] text-white"
                : "bg-[#F1F1FB] text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313]"
            }`}
          >
            همه مطالب
          </button>
          {tags.map((t) => (
            <button
              key={t}
              type="button"
              onClick={() => {
                setSelectedTag(t === selectedTag ? "" : t);
                setPage(1);
              }}
              className={`px-3.5 py-1.5 rounded-full text-[12px] font-[500] transition-colors cursor-pointer ${
                selectedTag === t
                  ? "bg-[#F57313] text-white"
                  : "bg-[#F1F1FB] text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313]"
              }`}
            >
              {t}
            </button>
          ))}
        </div>
      )}

      {/* Articles Grid */}
      {isLoading ? (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
          {[0, 1, 2, 3, 4, 5].map((i) => (
            <div
              key={i}
              className="h-[340px] rounded-[18px] bg-[#F1F1FB] animate-pulse"
            />
          ))}
        </div>
      ) : isError ? (
        <div className="bg-white border border-[#E6E7EF] rounded-[18px] p-10 text-center text-[#6F7285] text-[14px]">
          خطایی در بارگذاری مطالب بلاگ رخ داد. لطفاً کمی بعد دوباره تلاش کنید.
        </div>
      ) : posts.length === 0 ? (
        <div className="bg-white border border-[#E6E7EF] rounded-[18px] p-10 text-center flex flex-col items-center gap-3">
          <p className="text-[15px] font-[600] text-[#292A33]">
            مقاله‌ای با این مشخصات یافت نشد.
          </p>
          <button
            type="button"
            onClick={() => {
              setSearchInput("");
              setQuery("");
              setSelectedTag("");
              setPage(1);
            }}
            className="px-4 py-2 rounded-[10px] bg-[#FFF3EB] text-[#F57313] text-[13px] font-[500] cursor-pointer"
          >
            نمایش همه مقالات
          </button>
        </div>
      ) : (
        <>
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
            {posts.map((post) => (
              <BlogArchiveCard key={post.id} post={post} />
            ))}
          </div>

          {/* Pagination */}
          {pagination.totalPages > 1 && (
            <div className="flex items-center justify-center gap-2 mt-10 faNum">
              {Array.from({ length: pagination.totalPages }, (_, i) => i + 1).map(
                (p) => (
                  <button
                    key={p}
                    type="button"
                    onClick={() => setPage(p)}
                    className={`w-10 h-10 rounded-[10px] text-[13px] font-[600] transition-colors cursor-pointer ${
                      p === page
                        ? "bg-[#F57313] text-white"
                        : "bg-[#F1F1FB] text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313]"
                    }`}
                  >
                    {p.toLocaleString("fa-IR")}
                  </button>
                )
              )}
            </div>
          )}
        </>
      )}
    </main>
  );
}

export default function BlogPage() {
  return (
    <Suspense
      fallback={
        <div className="w-full max-w-[1340px] mx-auto px-4 py-12">
          <div className="h-[340px] rounded-[18px] bg-[#F1F1FB] animate-pulse" />
        </div>
      }
    >
      <BlogArchiveContent />
    </Suspense>
  );
}
