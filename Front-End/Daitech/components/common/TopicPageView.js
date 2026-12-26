"use client";

import React from "react";
import Link from "next/link";
import { useTopic } from "@/hooks/useTopic";
import sanitizeHtml from "@/utils/sanitizeHtml";

/**
 * Pixel-perfect CMS Text Page Template matching Figma:
 * - Desktop: 777:5351 ("Text Templates": 1340px orange hero banner + 983px clean stacked sections)
 * - Mobile: 1115:10802 (px-4 rounded-[20px] orange hero + px-[30px] stacked sections)
 */
export default function TopicPageView({
  systemName,
  fallbackTitle = "دای‌تک",
  fallbackSubtitle = "فروشگاه تخصصی ویدئو پروژکتور و تجهیزات سینمای خانگی",
}) {
  const { data: topic, isLoading, isError } = useTopic(systemName);

  const heroTitle =
    topic?.heroTitle?.trim() || topic?.title?.trim() || fallbackTitle;
  const heroSubtitle =
    topic?.heroSubtitle?.trim() ||
    topic?.metaDescription?.trim() ||
    fallbackSubtitle;

  const sections = Array.isArray(topic?.sections)
    ? topic.sections.filter(
        (sec) => sec && (sec.title?.trim() || sec.content?.trim())
      )
    : [];

  return (
    <main className="w-full max-w-[1340px] mx-auto px-[16px] lg:px-0 pt-[20px] lg:pt-[40px] pb-[48px] lg:pb-[70px] flex flex-col items-center gap-[20px] lg:gap-[40px] yekanImp">
      {/* Orange Rounded Hero Banner — Figma 780:6083 (Desktop 1340x274) & 1115:11160 (Mobile 408px) */}
      <header className="w-full rounded-[20px] bg-[#F57313] px-[20px] py-[40px] lg:px-[40px] lg:py-[50px] flex flex-col items-center justify-center gap-[20px] text-center">
        {isLoading ? (
          <>
            <div className="h-[34px] lg:h-[44px] w-[260px] sm:w-[440px] rounded-[10px] bg-white/25 animate-pulse" />
            <div className="h-[20px] w-full max-w-[640px] rounded-[8px] bg-white/20 animate-pulse" />
          </>
        ) : (
          <>
            <h1 className="font-[600] text-[24px] lg:text-[36px] text-white text-center leading-[1.35] max-w-[660px] whitespace-pre-line">
              {heroTitle}
            </h1>
            {heroSubtitle && (
              <p className="font-[400] text-[13px] text-white text-center leading-[30px] max-w-[800px] whitespace-pre-line">
                {heroSubtitle}
              </p>
            )}
          </>
        )}
      </header>

      {/* Clean Stacked Text Sections — Figma 780:6077 (Desktop 983px centered) & 1115:11142 (Mobile) */}
      {isLoading ? (
        <div className="w-full max-w-[983px] mx-auto px-[14px] sm:px-[24px] lg:px-0 flex flex-col gap-[30px]">
          {[1, 2, 3].map((item) => (
            <div key={item} className="flex flex-col gap-[16px]">
              <div className="h-[22px] w-[200px] rounded bg-[#E6E7EF] animate-pulse" />
              <div className="space-y-2.5">
                <div className="h-[14px] w-full rounded bg-[#F1F1FB] animate-pulse" />
                <div className="h-[14px] w-[95%] rounded bg-[#F1F1FB] animate-pulse" />
                <div className="h-[14px] w-[82%] rounded bg-[#F1F1FB] animate-pulse" />
              </div>
            </div>
          ))}
        </div>
      ) : isError || (sections.length === 0 && !topic?.body) ? (
        <div className="w-full max-w-[983px] mx-auto px-[14px] sm:px-[24px] lg:px-0 py-10 text-center flex flex-col items-center gap-[20px]">
          <p className="text-[16px] font-[600] text-[#292A33]">
            صفحه مورد نظر در دسترس نیست.
          </p>
          <Link
            href="/"
            className="h-[46px] px-[28px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] text-white text-[13px] font-[600] inline-flex items-center justify-center transition-colors"
          >
            بازگشت به صفحه اصلی
          </Link>
        </div>
      ) : sections.length > 0 ? (
        <article className="w-full max-w-[983px] mx-auto px-[14px] sm:px-[24px] lg:px-0 flex flex-col gap-[30px]">
          {sections.map((sec, idx) => (
            <section
              key={idx}
              className="flex flex-col gap-[20px] w-full text-right"
            >
              {sec.title && (
                <h2 className="text-[16px] font-[600] text-[#292A33] leading-[24px]">
                  {sec.title}
                </h2>
              )}
              {sec.content && (
                <div className="text-[13px] font-[400] text-[#6F7285] leading-[30px] whitespace-pre-line">
                  {sec.content}
                </div>
              )}
            </section>
          ))}
        </article>
      ) : (
        <article className="w-full max-w-[983px] mx-auto px-[14px] sm:px-[24px] lg:px-0">
          <div
            className="text-[#6F7285] text-[13px] font-[400] leading-[30px] text-right flex flex-col gap-[16px] [&_h2]:text-[16px] [&_h2]:font-[600] [&_h2]:text-[#292A33] [&_h2]:leading-[24px] [&_h2]:mt-[14px] first:[&_h2]:mt-0 [&_h3]:text-[15px] [&_h3]:font-[600] [&_h3]:text-[#292A33] [&_h3]:mt-[10px] [&_ul]:list-disc [&_ul]:pr-5 [&_ul]:space-y-2 [&_strong]:font-[600] [&_strong]:text-[#292A33] [&_a]:text-[#F57313] [&_a]:underline"
            dangerouslySetInnerHTML={{ __html: sanitizeHtml(topic.body) }}
          />
        </article>
      )}
    </main>
  );
}
