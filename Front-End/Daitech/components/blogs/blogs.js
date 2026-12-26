"use client";

import React, { useState, useEffect } from "react";
import Link from "next/link";
import Image from "next/image";
import { Swiper, SwiperSlide } from "swiper/react";
import "swiper/css";
import "swiper/css/navigation";
import { Navigation, Mousewheel } from "swiper/modules";

import leftArrow from "../../public/images/icon/left-arrow-orange.svg";
import arrowLeft from "../../public/images/icon/arrow-left-swiper.svg";
import arrowRight from "../../public/images/icon/arrow-right-swiper.svg";
import { useBlogs } from "@/hooks/useBlogs";

const FALLBACK_IMAGE = "/images/blog1.png";

const DEFAULT_BLOG_POSTS = [
  {
    id: "default-1",
    slug: "guide-to-buying-home-projector",
    title: "راهنمای جامع خرید ویدئو پروژکتور خانگی و نکات انتخاب بهترین مدل",
    image: "/images/blog1.png",
    publishedLabel: "جدید",
    readingTimeMinutes: 4,
    tags: ["راهنمای خرید"],
  },
  {
    id: "default-2",
    slug: "dlp-vs-3lcd-projectors",
    title: "مقایسه فناوری DLP و 3LCD در ویدئو پروژکتورها؛ کدام مناسب‌تر است؟",
    image: "/images/blog2.png",
    publishedLabel: "جدید",
    readingTimeMinutes: 5,
    tags: ["مقایسه فنی"],
  },
  {
    id: "default-3",
    slug: "ansi-lumens-explained",
    title: "شدت روشنایی انسی لومن چیست و برای هر فضا چقدر روشنایی نیاز است؟",
    image: "/images/blog3.png",
    publishedLabel: "جدید",
    readingTimeMinutes: 3,
    tags: ["آموزش"],
  },
  {
    id: "default-4",
    slug: "gaming-projector-input-lag",
    title: "بهترین تنظیمات ویدئو پروژکتور گیمینگ و اهمیت Input Lag در بازی‌ها",
    image: "/images/blog4.png",
    publishedLabel: "جدید",
    readingTimeMinutes: 4,
    tags: ["گیمینگ"],
  },
];

function BlogSlideCard({ post, compact = false }) {
  const initialImg =
    post && typeof post.image === "string" && post.image.trim()
      ? post.image.trim()
      : FALLBACK_IMAGE;

  const [imgSrc, setImgSrc] = useState(initialImg);

  useEffect(() => {
    setImgSrc(initialImg);
  }, [initialImg]);

  if (!post || !post.slug) return null;

  return (
    <Link
      href={`/blog/${encodeURIComponent(post.slug)}`}
      className="group flex flex-col w-full h-full gap-3.5 text-right focus:outline-none focus-visible:ring-2 focus-visible:ring-[#F57313] rounded-[16px]"
    >
      {/* Cover Image — Matches Figma 322x210 (Desktop) & 266x173 (Mobile) */}
      <div
        className={`relative w-full overflow-hidden bg-[#F1F1FB] shrink-0 ${
          compact
            ? "aspect-[266/173] rounded-[12px]"
            : "aspect-[322/210] rounded-[16px]"
        }`}
      >
        <img
          src={imgSrc}
          alt={post.title || "مقاله دای‌تک"}
          onError={() => {
            if (imgSrc !== FALLBACK_IMAGE) setImgSrc(FALLBACK_IMAGE);
          }}
          className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-105"
        />
      </div>

      {/* Title & Meta — Matches Figma 350:2988 */}
      <div className="flex flex-col justify-between gap-2 px-1 flex-1">
        <h3
          className={`text-[#292A33] group-hover:text-[#F57313] transition-colors line-clamp-2 ${
            compact
              ? "text-[13px] font-[600] leading-[22px] min-h-[44px]"
              : "text-[15px] font-[500] leading-[26px] min-h-[52px]"
          }`}
        >
          {post.title}
        </h3>

        <div className="flex items-center justify-between gap-2 text-[#6F7285] faNum">
          <span className={compact ? "text-[11px]" : "text-[13px]"}>
            {post.publishedLabel}
          </span>
          {post.readingTimeMinutes > 0 && (
            <span className={compact ? "text-[11px]" : "text-[12px]"}>
              {Number(post.readingTimeMinutes).toLocaleString("fa-IR")} دقیقه مطالعه
            </span>
          )}
        </div>
      </div>
    </Link>
  );
}

const Blogs = () => {
  const { data, isLoading, isError } = useBlogs({
    page: 1,
    pageSize: 8,
    featuredOnly: true,
  });

  const apiPosts = Array.isArray(data?.posts) ? data.posts : [];
  const posts = apiPosts.length > 0 ? apiPosts : DEFAULT_BLOG_POSTS;

  return (
    <section
      className="w-full max-w-[1340px] mx-auto px-4 yekanImp"
      aria-label="مطالب منتخب بلاگ"
    >
      <div className="flex flex-col gap-5 lg:gap-7">
        {/* Section Header — Matches Figma 350:2976 */}
        <div className="flex items-center justify-between gap-3">
          <div className="flex items-center gap-2.5 lg:gap-4">
            <div className="flex items-center gap-2.5">
              <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
              <h2 className="font-[600] text-[16px] lg:text-[18px] text-[#292A33] whitespace-nowrap">
                مطالب منتخب بلاگ
              </h2>
            </div>

            <Link
              href="/blog"
              className="bg-[#FFF3EB] hover:bg-[#FFE6D5] py-[6px] px-[11px] rounded-[130px] flex items-center gap-[5px] transition-colors shrink-0"
            >
              <span className="font-[400] text-[11px] lg:text-[13px] text-[#F57313] whitespace-nowrap">
                مشاهده بیشتر
              </span>
              <Image
                src={leftArrow}
                alt="مشاهده همه مطالب بلاگ"
                width={10}
                height={10}
                className="w-[10px] h-[10px]"
              />
            </Link>
          </div>
        </div>

        {/* Loading Skeleton */}
        {isLoading ? (
          <>
            <div className="hidden lg:grid grid-cols-4 gap-4">
              {[0, 1, 2, 3].map((i) => (
                <div key={i} className="flex flex-col gap-3">
                  <div className="aspect-[322/210] rounded-[16px] bg-[#F1F1FB] animate-pulse" />
                  <div className="h-4 w-5/6 rounded bg-[#F1F1FB] animate-pulse" />
                  <div className="h-3 w-1/3 rounded bg-[#F1F1FB] animate-pulse" />
                </div>
              ))}
            </div>
            <div className="flex lg:hidden gap-3.5 overflow-hidden">
              {[0, 1].map((i) => (
                <div key={i} className="w-[266px] shrink-0 flex flex-col gap-3">
                  <div className="aspect-[266/173] rounded-[12px] bg-[#F1F1FB] animate-pulse" />
                  <div className="h-4 w-5/6 rounded bg-[#F1F1FB] animate-pulse" />
                </div>
              ))}
            </div>
          </>
        ) : (
          <>
            {/* Desktop (lg+) — Flanking 44x44 Arrows + 4-Card Slider (Matches Figma 350:2975) */}
            <div className="hidden lg:flex items-center gap-4">
              <button
                type="button"
                aria-label="مطلب قبلی"
                className="custom-next-blog w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors shrink-0"
              >
                <Image src={arrowRight} alt="قبلی" />
              </button>

              <div className="flex-1 min-w-0">
                <Swiper
                  modules={[Navigation, Mousewheel]}
                  mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
                  grabCursor={true}
                  navigation={{
                    prevEl: ".custom-next-blog",
                    nextEl: ".custom-prev-blog",
                  }}
                  slidesPerView={3}
                  spaceBetween={16}
                  breakpoints={{
                    1024: { slidesPerView: 3, spaceBetween: 16 },
                    1280: { slidesPerView: 4, spaceBetween: 18 },
                  }}
                  className="blogSwiper w-full"
                >
                  {posts.map((post) => (
                    <SwiperSlide key={post.id} className="!flex">
                      <BlogSlideCard post={post} />
                    </SwiperSlide>
                  ))}
                </Swiper>
              </div>

              <button
                type="button"
                aria-label="مطلب بعدی"
                className="custom-prev-blog w-[44px] h-[44px] bg-[#F1F1FB] hover:bg-[#FFF3EB] flex justify-center items-center rounded-[10px] cursor-pointer transition-colors shrink-0"
              >
                <Image src={arrowLeft} alt="بعدی" />
              </button>
            </div>

            {/* Mobile & Tablet (< lg) — Smooth Horizontal Cards (266x173 / 290px) */}
            <div className="block lg:hidden">
              <Swiper
                modules={[Mousewheel]}
                mousewheel={{ forceToAxis: true, releaseOnEdges: true }}
                grabCursor={true}
                slidesPerView="auto"
                spaceBetween={14}
                className="blogSwiper w-full"
              >
                {posts.map((post) => (
                  <SwiperSlide
                    key={post.id}
                    className="!w-[266px] sm:!w-[290px] !flex"
                  >
                    <BlogSlideCard post={post} compact />
                  </SwiperSlide>
                ))}
              </Swiper>
            </div>
          </>
        )}
      </div>
    </section>
  );
};

export default Blogs;
