"use client";

import React from "react";
import Link from "next/link";
import { useTopic } from "@/hooks/useTopic";

export default function TopicPageView({
  systemName,
  fallbackTitle = "دای‌تک",
  fallbackSubtitle = "فروشگاه تخصصی ویدئو پروژکتور و تجهیزات سینمای خانگی",
}) {
  const { data: topic, isLoading, isError } = useTopic(systemName);

  const title = topic?.title?.trim() || fallbackTitle;
  const subtitle = topic?.metaDescription?.trim() || fallbackSubtitle;

  return (
    <main className="w-full max-w-[1040px] mx-auto px-4 py-8 lg:py-12 yekanImp">
      {/* Breadcrumb */}
      <nav className="flex items-center gap-2 text-[12px] text-[#6F7285] mb-6">
        <Link href="/" className="hover:text-[#F57313] transition-colors">
          صفحه اصلی
        </Link>
        <span>/</span>
        <span className="text-[#292A33] font-[500]">{title}</span>
      </nav>

      {/* Orange Hero Banner */}
      <div className="rounded-[20px] py-10 px-6 lg:py-12 lg:px-10 bg-[#F57313] text-white text-center flex flex-col items-center gap-3 mb-8">
        <h1 className="font-[700] text-[22px] sm:text-[28px] lg:text-[32px] leading-[1.4]">
          {title}
        </h1>
        {subtitle && (
          <p className="font-[400] text-[13px] sm:text-[14px] text-white/95 max-w-[700px] leading-[26px]">
            {subtitle}
          </p>
        )}
      </div>

      {/* Content Card */}
      {isLoading ? (
        <div className="bg-white border border-[#E6E7EF] rounded-[18px] p-6 lg:p-10 space-y-4">
          <div className="h-6 w-1/3 rounded bg-[#F1F1FB] animate-pulse" />
          <div className="h-4 w-full rounded bg-[#F1F1FB] animate-pulse" />
          <div className="h-4 w-5/6 rounded bg-[#F1F1FB] animate-pulse" />
          <div className="h-4 w-4/6 rounded bg-[#F1F1FB] animate-pulse" />
        </div>
      ) : isError || !topic?.body ? (
        <div className="bg-white border border-[#E6E7EF] rounded-[18px] p-8 text-center flex flex-col items-center gap-4">
          <p className="text-[15px] font-[600] text-[#292A33]">
            صفحه مورد نظر در دسترس نیست.
          </p>
          <Link
            href="/"
            className="px-5 py-2.5 rounded-[12px] bg-[#F57313] text-white text-[13px] font-[500]"
          >
            بازگشت به صفحه اصلی
          </Link>
        </div>
      ) : (
        <article className="bg-white border border-[#E6E7EF] rounded-[18px] p-6 sm:p-8 lg:p-10">
          <div
            className="text-[#292A33] text-[14px] sm:text-[15px] leading-[32px] space-y-4 [&_h2]:text-[18px] [&_h2]:sm:text-[20px] [&_h2]:font-[700] [&_h2]:text-[#292A33] [&_h2]:mt-5 [&_h2]:mb-2 [&_h3]:text-[15px] [&_h3]:sm:text-[16px] [&_h3]:font-[600] [&_h3]:text-[#292A33] [&_h3]:mt-4 [&_ul]:list-disc [&_ul]:pr-6 [&_ul]:space-y-2 [&_strong]:font-[600] [&_strong]:text-[#292A33] [&_a]:text-[#F57313] [&_a]:underline"
            dangerouslySetInnerHTML={{ __html: topic.body }}
          />
        </article>
      )}
    </main>
  );
}
