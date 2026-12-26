"use client";

import React, { useState, useEffect } from "react";
import Link from "next/link";
import { useParams } from "next/navigation";
import { useBlogPost } from "@/hooks/useBlogs";
import sanitizeHtml from "@/utils/sanitizeHtml";

const FALLBACK_IMAGE = "/images/blog1.png";

export default function BlogDetailPage() {
  const params = useParams();
  const slug = Array.isArray(params?.slug) ? params.slug[0] : params?.slug;
  const { data: post, isLoading, isError } = useBlogPost(slug);

  const [imgSrc, setImgSrc] = useState(FALLBACK_IMAGE);

  useEffect(() => {
    if (post?.image) setImgSrc(post.image);
  }, [post?.image]);

  if (isLoading) {
    return (
      <main className="w-full max-w-[960px] mx-auto px-4 py-10 yekanImp">
        <div className="h-6 w-48 rounded bg-[#F1F1FB] animate-pulse mb-6" />
        <div className="h-10 w-3/4 rounded bg-[#F1F1FB] animate-pulse mb-6" />
        <div className="aspect-[16/9] w-full rounded-[18px] bg-[#F1F1FB] animate-pulse mb-8" />
        <div className="space-y-3">
          <div className="h-4 w-full rounded bg-[#F1F1FB] animate-pulse" />
          <div className="h-4 w-5/6 rounded bg-[#F1F1FB] animate-pulse" />
          <div className="h-4 w-4/6 rounded bg-[#F1F1FB] animate-pulse" />
        </div>
      </main>
    );
  }

  if (isError || !post) {
    return (
      <main className="w-full max-w-[960px] mx-auto px-4 py-16 text-center yekanImp">
        <div className="bg-white border border-[#E6E7EF] rounded-[18px] p-10 flex flex-col items-center gap-4">
          <h1 className="text-[20px] font-[700] text-[#292A33]">
            مقاله مورد نظر یافت نشد
          </h1>
          <p className="text-[14px] text-[#6F7285]">
            ممکن است این مطلب حذف شده یا آدرس آن تغییر کرده باشد.
          </p>
          <Link
            href="/blog"
            className="px-6 py-2.5 rounded-[12px] bg-[#F57313] hover:bg-[#e0650a] text-white text-[13px] font-[500] transition-colors"
          >
            بازگشت به بلاگ دای‌تک
          </Link>
        </div>
      </main>
    );
  }

  const relatedPosts = Array.isArray(post.relatedPosts) ? post.relatedPosts : [];

  return (
    <main className="w-full max-w-[1040px] mx-auto px-4 py-8 lg:py-12 yekanImp">
      {/* Breadcrumb */}
      <nav className="flex flex-wrap items-center gap-2 text-[12px] text-[#6F7285] mb-6">
        <Link href="/" className="hover:text-[#F57313] transition-colors">
          صفحه اصلی
        </Link>
        <span>/</span>
        <Link href="/blog" className="hover:text-[#F57313] transition-colors">
          بلاگ دای‌تک
        </Link>
        <span>/</span>
        <span className="text-[#292A33] font-[500] line-clamp-1">{post.title}</span>
      </nav>

      <article className="bg-white border border-[#E6E7EF] rounded-[20px] p-5 sm:p-8 lg:p-10">
        {/* Tags */}
        {Array.isArray(post.tags) && post.tags.length > 0 && (
          <div className="flex flex-wrap items-center gap-2 mb-4">
            {post.tags.map((t) => (
              <Link
                key={t}
                href={`/blog?tag=${encodeURIComponent(t)}`}
                className="bg-[#FFF3EB] hover:bg-[#FFE6D5] text-[#F57313] text-[12px] font-[500] px-3 py-1 rounded-full transition-colors"
              >
                {t}
              </Link>
            ))}
          </div>
        )}

        {/* Title */}
        <h1 className="text-[20px] sm:text-[26px] font-[700] text-[#292A33] leading-[1.6] mb-4">
          {post.title}
        </h1>

        {/* Meta */}
        <div className="flex flex-wrap items-center gap-4 text-[13px] text-[#6F7285] faNum pb-6 mb-6 border-b border-[#E6E7EF]">
          <span>انتشار: {post.publishedLabel}</span>
          <span>•</span>
          <span>
            زمان مطالعه:{" "}
            {Number(post.readingTimeMinutes || 2).toLocaleString("fa-IR")} دقیقه
          </span>
        </div>

        {/* Cover Image */}
        <div className="w-full aspect-[16/9] max-h-[440px] rounded-[16px] overflow-hidden bg-[#F1F1FB] mb-8">
          <img
            src={imgSrc}
            alt={post.title}
            onError={() => {
              if (imgSrc !== FALLBACK_IMAGE) setImgSrc(FALLBACK_IMAGE);
            }}
            className="w-full h-full object-cover"
          />
        </div>

        {/* Article Rich HTML Body */}
        <div
          className="text-[#292A33] text-[15px] leading-[32px] space-y-4 [&_h2]:text-[18px] [&_h2]:sm:text-[20px] [&_h2]:font-[700] [&_h2]:text-[#292A33] [&_h2]:mt-6 [&_h2]:mb-2 [&_h3]:text-[16px] [&_h3]:font-[600] [&_h3]:mt-4 [&_ul]:list-disc [&_ul]:pr-6 [&_ul]:space-y-2 [&_ol]:list-decimal [&_ol]:pr-6 [&_ol]:space-y-2 [&_strong]:font-[600] [&_strong]:text-[#292A33] [&_img]:rounded-[14px] [&_img]:my-4 [&_img]:max-w-full [&_a]:text-[#F57313] [&_a]:underline"
          dangerouslySetInnerHTML={{ __html: sanitizeHtml(post.body || "") }}
        />

        {/* Store CTA */}
        <div className="mt-10 p-5 sm:p-6 rounded-[16px] bg-[#FAFAFD] border border-[#E6E7EF] flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
          <div>
            <p className="text-[15px] font-[600] text-[#292A33]">
              آماده انتخاب ویدئو پروژکتور مناسب خود هستید؟
            </p>
            <p className="text-[13px] text-[#6F7285] mt-1">
              جدیدترین مدل‌های اورجینال را با گارانتی ۲۴ ماهه دای‌تک مشاهده و مقایسه کنید.
            </p>
          </div>
          <Link
            href="/store"
            className="px-6 py-3 rounded-[12px] bg-[#F57313] hover:bg-[#e0650a] text-white text-[13px] font-[500] text-center transition-colors shrink-0"
          >
            مشاهده فروشگاه محصولات
          </Link>
        </div>
      </article>

      {/* Related Articles */}
      {relatedPosts.length > 0 && (
        <section className="mt-12" aria-label="مطالب مرتبط بلاگ">
          <div className="flex items-center justify-between mb-5">
            <div className="flex items-center gap-2.5">
              <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313]" />
              <h2 className="text-[17px] font-[600] text-[#292A33]">
                مطالب مرتبط
              </h2>
            </div>
            <Link
              href="/blog"
              className="text-[13px] text-[#F57313] hover:underline"
            >
              همه مطالب بلاگ
            </Link>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-5">
            {relatedPosts.map((rel) => (
              <Link
                key={rel.id}
                href={`/blog/${encodeURIComponent(rel.slug)}`}
                className="group bg-white border border-[#E6E7EF] hover:border-[#F57313] rounded-[16px] overflow-hidden transition-colors flex flex-col"
              >
                <div className="aspect-[16/10] bg-[#F1F1FB] overflow-hidden">
                  <img
                    src={rel.image || FALLBACK_IMAGE}
                    alt={rel.title}
                    onError={(e) => {
                      if (e.currentTarget.src !== FALLBACK_IMAGE) {
                        e.currentTarget.src = FALLBACK_IMAGE;
                      }
                    }}
                    className="w-full h-full object-cover group-hover:scale-105 transition-transform duration-300"
                  />
                </div>
                <div className="p-4 flex flex-col justify-between gap-2 flex-1">
                  <h3 className="text-[13px] font-[600] text-[#292A33] group-hover:text-[#F57313] line-clamp-2 leading-[22px]">
                    {rel.title}
                  </h3>
                  <span className="text-[11px] text-[#6F7285] faNum">
                    {rel.publishedLabel}
                  </span>
                </div>
              </Link>
            ))}
          </div>
        </section>
      )}
    </main>
  );
}
