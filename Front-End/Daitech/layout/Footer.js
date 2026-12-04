"use client";

import React from "react";
import Link from "next/link";
import Image from "next/image";

import footericon1 from "../public/images/icon/footericon1.svg";
import footericon2 from "../public/images/icon/footericon2.svg";
import footericon3 from "../public/images/icon/footericon3.svg";
import footericon4 from "../public/images/icon/footericon4.svg";
import logo from "../public/images/daitech_logo.png";
import headphone from "../public/images/icon/headphone.svg";
import arrowTop from "../public/images/icon/arrow-move-top.svg";
import etemad from "../public/images/etemad.png";
import neshanMeli from "../public/images/neshan-meli.png";
import instagram from "../public/images/icon/instagram.svg";
import telegram from "../public/images/icon/telegram_line.svg";
import whatsapp from "../public/images/icon/whatsapp.svg";
import tweeter from "../public/images/icon/tweiter.svg";
import youtube from "../public/images/icon/youtube.svg";
import bgFooter from "../public/images/bg-footer.png";
import { useFooter } from "@/hooks/useFooter";

const FEATURE_ICONS = {
  faq: footericon1,
  support: footericon2,
  shipping: footericon3,
  authenticity: footericon4,
};

const DEFAULT_FOOTER = {
  store: {
    name: "دای‌تک",
    phoneDisplay: "۰۲۱-۹۱۳۱۴۰۱۴",
    telHref: "tel:02191314014",
    aboutDescription:
      "فروشگاه تخصصی دای‌تک ارائه‌دهنده جدیدترین ویدئو پروژکتورهای خانگی، اداری، آموزشی و سالنی، پرده نمایش و لوازم جانبی اورجینال با تضمین اصالت کالا و گارانتی معتبر ۲۴ ماهه است.",
    copyright:
      "تمامی حقوق مادی و معنوی متعلق به مجموعه‌ی دای‌تک می‌باشد — ۱۴۰۳ تا ۱۴۰۵",
  },
  features: [
    {
      key: "faq",
      title: "درمورد ثبت سفارش سوالی داری؟",
      subtitle: "اینجا جوابتو پیدا کن!",
      href: "/page/Faq",
    },
    {
      key: "support",
      title: "پشتیبانی ۷ روزه ۲۴ ساعته",
      subtitle: "۰۲۱-۹۱۳۱۴۰۱۴",
      href: "tel:02191314014",
    },
    {
      key: "shipping",
      title: "ارسال و تحویل سریع",
      subtitle: "زیاد منتظر نمی‌مونی!",
      href: "/page/ShippingInfo",
    },
    {
      key: "authenticity",
      title: "تضمین اصالت محصولات",
      subtitle: "با خیال راحت خرید کن!",
      href: "/aboutUs",
    },
  ],
  column1: {
    title: "دای‌تک",
    links: [
      { title: "درباره ما", href: "/aboutUs" },
      { title: "تماس با ما", href: "/page/ContactUs" },
      { title: "قوانین و مقررات", href: "/rules" },
      { title: "سوالات متداول", href: "/page/Faq" },
      { title: "بلاگ دای‌تک", href: "/blog" },
    ],
  },
  column2: {
    title: "دسترسی سریع",
    links: [
      { title: "رهگیری سفارش", href: "/profile?tab=orders" },
      { title: "خرید سازمانی", href: "/page/CorporateSales" },
      { title: "تنظیمات و نصب دستگاه", href: "/page/DeviceSetup" },
      { title: "فروش و ارسال کالا", href: "/page/ShippingInfo" },
      { title: "حریم خصوصی", href: "/page/PrivacyInfo" },
    ],
  },
  socials: {
    instagram: "https://instagram.com/daitech.ir",
    telegram: "https://t.me/daitech_ir",
    whatsapp: "https://wa.me/982191314014",
    twitter: "https://x.com/daitech_ir",
    youtube: "https://youtube.com/@daitech",
  },
};

function SocialLinks({ socials, compact = false }) {
  const items = [
    { key: "youtube", icon: youtube, label: "یوتیوب دای‌تک", href: socials?.youtube },
    { key: "twitter", icon: tweeter, label: "توییتر دای‌تک", href: socials?.twitter },
    { key: "whatsapp", icon: whatsapp, label: "واتساپ دای‌تک", href: socials?.whatsapp },
    { key: "telegram", icon: telegram, label: "تلگرام دای‌تک", href: socials?.telegram },
    { key: "instagram", icon: instagram, label: "اینستاگرام دای‌تک", href: socials?.instagram },
  ].filter((item) => Boolean(item.href));

  if (items.length === 0) return null;

  return (
    <div className={`flex items-center ${compact ? "gap-2.5" : "gap-4"}`}>
      {items.map((item) => (
        <a
          key={item.key}
          href={item.href}
          target="_blank"
          rel="noopener noreferrer"
          aria-label={item.label}
          title={item.label}
          className="inline-flex items-center justify-center opacity-85 hover:opacity-100 hover:scale-110 transition-all"
        >
          <Image
            src={item.icon}
            alt={item.label}
            width={compact ? 20 : 22}
            height={compact ? 20 : 22}
          />
        </a>
      ))}
    </div>
  );
}

const Footer = () => {
  const { data } = useFooter();

  const store = data?.store || DEFAULT_FOOTER.store;
  const features =
    Array.isArray(data?.features) && data.features.length > 0
      ? data.features
      : DEFAULT_FOOTER.features;
  const column1 = data?.column1 || DEFAULT_FOOTER.column1;
  const column2 = data?.column2 || DEFAULT_FOOTER.column2;
  const socials = data?.socials || DEFAULT_FOOTER.socials;

  const scrollToTop = () => {
    if (typeof window !== "undefined") {
      window.scrollTo({ top: 0, behavior: "smooth" });
    }
  };

  return (
    <footer className="relative w-full overflow-hidden border-t border-[#E6E7EF]/70 yekanImp">
      {/* Background Pattern (Desktop) */}
      <div className="hidden lg:block absolute inset-0 -z-10 pointer-events-none">
        <Image
          src={bgFooter}
          alt=""
          fill
          className="object-cover"
          quality={90}
        />
      </div>

      <div className="w-full max-w-[1340px] mx-auto px-4 py-8 lg:py-10 flex flex-col gap-8 lg:gap-10">
        {/* Top 4 Service Highlights Bar */}
        <div className="bg-white border border-[#E6E7EF] rounded-[18px] p-4 sm:p-5 lg:py-6 lg:px-4 grid grid-cols-2 lg:grid-cols-4 gap-y-5 lg:gap-y-0">
          {features.map((feat, idx) => {
            const icon = FEATURE_ICONS[feat.key] || footericon1;
            const isExternalTel =
              typeof feat.href === "string" && feat.href.startsWith("tel:");
            const borderClass =
              idx < features.length - 1
                ? "lg:border-l lg:border-[#E6E7EF]"
                : "";
            const mobileBorderClass =
              idx % 2 === 0 ? "border-l border-[#E6E7EF] lg:border-l" : "";

            const inner = (
              <div className="flex flex-col items-center justify-center gap-1.5 px-2 sm:px-4 text-center group">
                <Image
                  src={icon}
                  alt={feat.title}
                  width={36}
                  height={36}
                  className="w-[30px] h-[30px] lg:w-[36px] lg:h-[36px] object-contain"
                />
                <span className="text-[12px] sm:text-[13px] lg:text-[15px] font-[500] text-[#292A33] group-hover:text-[#F57313] transition-colors leading-snug">
                  {feat.title}
                </span>
                <span
                  dir={isExternalTel ? "ltr" : undefined}
                  className="faNum text-[11px] sm:text-[12px] lg:text-[13px] font-[400] text-[#6F7285]"
                >
                  {feat.subtitle}
                </span>
              </div>
            );

            return (
              <div
                key={feat.key || idx}
                className={`flex items-center justify-center py-1 ${mobileBorderClass} ${borderClass}`}
              >
                {isExternalTel ? (
                  <a href={feat.href} className="w-full">
                    {inner}
                  </a>
                ) : (
                  <Link href={feat.href || "/"} className="w-full">
                    {inner}
                  </Link>
                )}
              </div>
            );
          })}
        </div>

        {/* Main Footer Grid: About, Col 1, Col 2, Support & Trust Badges */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-12 gap-8 lg:gap-6 items-start">
          {/* Store Logo + About Description */}
          <div className="lg:col-span-4 flex flex-col gap-3.5 items-start">
            <div className="w-full flex items-center justify-between">
              <Link href="/" aria-label={store.name || "دای‌تک"}>
                <Image
                  src={logo}
                  alt={store.name || "دای‌تک"}
                  width={166}
                  height={44}
                  className="w-[140px] lg:w-[166px] h-auto object-contain"
                />
              </Link>
              <div className="lg:hidden">
                <SocialLinks socials={socials} compact />
              </div>
            </div>

            <p className="text-[13px] font-[400] text-[#6F7285] leading-[26px] text-right">
              {store.aboutDescription}
            </p>
          </div>

          {/* Dynamic Footer Column 1 & Column 2 */}
          <div className="lg:col-span-5 grid grid-cols-2 gap-6 sm:gap-10">
            <div className="flex flex-col gap-3.5 items-start">
              <h3 className="text-[#292A33] text-[15px] lg:text-[16px] font-[600]">
                {column1.title}
              </h3>
              <ul className="flex flex-col gap-3">
                {(column1.links || []).map((item, idx) => (
                  <li key={`${item.href}-${idx}`}>
                    <Link
                      href={item.href}
                      className="text-[#292A33] hover:text-[#F57313] text-[13px] font-[400] transition-colors"
                    >
                      {item.title}
                    </Link>
                  </li>
                ))}
              </ul>
            </div>

            <div className="flex flex-col gap-3.5 items-start">
              <h3 className="text-[#292A33] text-[15px] lg:text-[16px] font-[600]">
                {column2.title}
              </h3>
              <ul className="flex flex-col gap-3">
                {(column2.links || []).map((item, idx) => (
                  <li key={`${item.href}-${idx}`}>
                    <Link
                      href={item.href}
                      className="text-[#292A33] hover:text-[#F57313] text-[13px] font-[400] transition-colors"
                    >
                      {item.title}
                    </Link>
                  </li>
                ))}
              </ul>
            </div>
          </div>

          {/* Support Phone + Trust Badges */}
          <div className="lg:col-span-3 flex flex-row md:flex-col items-center justify-between lg:items-end gap-5">
            <div className="flex flex-col sm:flex-row lg:flex-row items-start sm:items-center gap-2.5">
              <span className="text-[12px] lg:text-[13px] font-[400] text-[#292A33] whitespace-nowrap">
                پشتیبانی و مشاوره خرید
              </span>
              <a
                href={store.telHref || "tel:02191314014"}
                className="inline-flex items-center justify-center py-[6px] px-[12px] gap-[6px] rounded-[130px] bg-[#F57313] hover:bg-[#e0650a] transition-colors shrink-0"
                aria-label={`تماس با پشتیبانی ${store.phoneDisplay}`}
              >
                <span
                  dir="ltr"
                  className="faNum font-[500] text-[13px] text-white leading-none whitespace-nowrap"
                >
                  {store.phoneDisplay}
                </span>
                <Image
                  src={headphone}
                  alt="تماس"
                  width={22}
                  height={22}
                  className="w-[20px] h-[20px] lg:w-[22px] lg:h-[22px]"
                />
              </a>
            </div>

            <div className="flex items-center gap-2.5">
              <div className="bg-white border border-[#E6E7EF] rounded-[14px] p-2 flex items-center justify-center">
                <Image
                  src={neshanMeli}
                  alt="نشان ملی ثبت رسانه‌های دیجیتال"
                  width={105}
                  height={114}
                  className="w-[74px] sm:w-[92px] lg:w-[105px] h-auto object-contain"
                />
              </div>
              <div className="bg-white border border-[#E6E7EF] rounded-[14px] p-2 flex items-center justify-center">
                <Image
                  src={etemad}
                  alt="نماد اعتماد الکترونیکی"
                  width={105}
                  height={114}
                  className="w-[74px] sm:w-[92px] lg:w-[105px] h-auto object-contain"
                />
              </div>
            </div>
          </div>
        </div>

        {/* Bottom Bar: Scroll-to-Top + Copyright + Socials */}
        <div className="pt-5 border-t border-[#E6E7EF] flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4">
          <div className="flex items-center gap-3.5">
            <button
              type="button"
              onClick={scrollToTop}
              aria-label="بازگشت به بالای صفحه"
              title="بازگشت به بالای صفحه"
              className="rounded-[10px] p-2.5 bg-[#F57313] hover:bg-[#e0650a] transition-colors cursor-pointer shrink-0"
            >
              <Image
                src={arrowTop}
                alt="بالا"
                width={20}
                height={20}
                className="w-[20px] h-[20px]"
              />
            </button>
            <p className="text-[#6F7285] text-[12px] lg:text-[13px] font-[400] leading-[22px]">
              {store.copyright}
            </p>
          </div>

          <div className="hidden lg:flex items-center gap-5">
            <span className="text-[#6F7285] text-[13px] font-[400]">
              دای‌تک در شبکه‌های اجتماعی
            </span>
            <SocialLinks socials={socials} />
          </div>
        </div>
      </div>
    </footer>
  );
};

export default Footer;
