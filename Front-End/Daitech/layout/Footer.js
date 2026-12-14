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
import SocialIcon from "../components/common/SocialIcon";
import { useFooter } from "@/hooks/useFooter";
import { useSocialLinks } from "@/hooks/useSocialLinks";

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
      "فروشگاه تخصصی دای‌تک ارائه‌دهنده جدیدترین ویدئو پروژکتورهای خانگی، اداری، آموزشی و سالنی، پرده نمایش و لوازم جانبی اورجینال با تضمین کیفیت و اصالت کالا است. هدف ما ایجاد تجربه‌ای مطمئن، آسان و لذت‌بخش برای مشتریان عزیز است.",
    copyrightLine1: "تمامی حقوق مادی و معنوی متعلق به مجموعه‌ی دای‌تک می‌باشد",
    copyrightLine2: "دای‌تک ۱۴۰۳ - ۱۴۰۵",
  },
  features: [
    {
      key: "faq",
      title: "درمورد ثبت سفارش سوالی داری؟",
      subtitle: "اینجا جوابتو پیدا کن!",
      href: "/page/Faq",
      hasChevron: true,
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
      { title: "تماس با ما", href: "/contact" },
      { title: "قوانین و مقررات", href: "/rules" },
      { title: "سوالات متداول", href: "/page/Faq" },
      { title: "بلاگ دای‌تک", href: "/blog" },
    ],
  },
  column2: {
    title: "دسترسی سریع",
    links: [
      { title: "رهگیری سفارش", href: "/profile?tab=orders" },
      { title: "خرید سازمانی", href: "/corporate-sales" },
      { title: "قوانین و مقررات", href: "/rules" },
      { title: "تنظیمات دستگاه", href: "/page/DeviceSetup" },
      { title: "فروش و ارسال کالا", href: "/page/ShippingInfo" },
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

function isBoilerplateText(value = "") {
  const s = String(value).toLowerCase();
  return (
    s.includes("your store") ||
    s.includes("12345678901") ||
    s.includes("456-78901") ||
    s.includes("۴۵۶-۷۸۹۰۱") ||
    s.includes("sitegeek") ||
    s.includes("shipping & returns") ||
    s.includes("privacy notice") ||
    s.includes("conditions of use") ||
    s.includes("about us")
  );
}

function hasValidPersianLinks(links) {
  if (!Array.isArray(links) || links.length < 3) return false;
  return !links.some((l) => isBoilerplateText(l?.title));
}

function SocialLinks({ socialItems, socials, compact = false }) {
  const items =
    Array.isArray(socialItems) && socialItems.length > 0
      ? socialItems
          .filter((item) => Boolean(item?.url) && !isBoilerplateText(item.url))
          .map((item) => ({
            key: item.id || item.platform,
            platform: item.platform || item.id || "custom",
            label: item.title || item.platform || "شبکه اجتماعی دای‌تک",
            href: item.url,
          }))
      : [
          { key: "instagram", platform: "instagram", label: "اینستاگرام دای‌تک", href: socials?.instagram },
          { key: "telegram", platform: "telegram", label: "تلگرام دای‌تک", href: socials?.telegram },
          { key: "whatsapp", platform: "whatsapp", label: "واتساپ دای‌تک", href: socials?.whatsapp },
          { key: "twitter", platform: "twitter", label: "توییتر دای‌تک", href: socials?.twitter },
          { key: "youtube", platform: "youtube", label: "یوتیوب دای‌تک", href: socials?.youtube },
        ].filter((item) => Boolean(item.href));

  if (items.length === 0) return null;

  return (
    <div className={`flex items-center ${compact ? "gap-3" : "gap-4"}`}>
      {items.map((item) => (
        <a
          key={item.key}
          href={item.href}
          target="_blank"
          rel="noopener noreferrer"
          aria-label={item.label}
          title={item.label}
          className="inline-flex items-center justify-center text-[#292A33] hover:text-[#F57313] hover:scale-110 transition-all"
        >
          <SocialIcon name={item.platform} size={compact ? 20 : 22} />
        </a>
      ))}
    </div>
  );
}

const Footer = () => {
  const { data } = useFooter();
  const { data: socialData } = useSocialLinks({ placement: "footer" });

  const apiStore = data?.store;
  const store = {
    name:
      apiStore?.name && !isBoilerplateText(apiStore.name)
        ? apiStore.name
        : DEFAULT_FOOTER.store.name,
    phoneDisplay:
      apiStore?.phoneDisplay && !isBoilerplateText(apiStore.phoneDisplay)
        ? apiStore.phoneDisplay
        : DEFAULT_FOOTER.store.phoneDisplay,
    telHref:
      apiStore?.telHref && !isBoilerplateText(apiStore.telHref)
        ? apiStore.telHref
        : DEFAULT_FOOTER.store.telHref,
    supportLabel:
      apiStore?.supportLabel && !isBoilerplateText(apiStore.supportLabel)
        ? apiStore.supportLabel
        : "پشتیبانی و مشاوره خرید",
    socialHeading:
      apiStore?.socialHeading && !isBoilerplateText(apiStore.socialHeading)
        ? apiStore.socialHeading
        : "دای‌تک در شبکه‌های اجتماعی",
    aboutDescription:
      apiStore?.aboutDescription && !isBoilerplateText(apiStore.aboutDescription)
        ? apiStore.aboutDescription
        : DEFAULT_FOOTER.store.aboutDescription,
    copyrightLine1:
      apiStore?.copyrightLine1 && !isBoilerplateText(apiStore.copyrightLine1)
        ? apiStore.copyrightLine1
        : DEFAULT_FOOTER.store.copyrightLine1,
    copyrightLine2:
      apiStore?.copyrightLine2 !== undefined && apiStore?.copyrightLine2 !== null
        ? apiStore.copyrightLine2
        : DEFAULT_FOOTER.store.copyrightLine2,
    showEnamad: apiStore?.showEnamad !== false,
    enamadHref: apiStore?.enamadHref || "",
    showSamandehi: apiStore?.showSamandehi !== false,
    samandehiHref: apiStore?.samandehiHref || "",
  };

  const apiFeatures = Array.isArray(data?.features) ? data.features : [];
  const features =
    apiFeatures.length > 0 &&
    !apiFeatures.some((f) => isBoilerplateText(f?.subtitle) || isBoilerplateText(f?.href))
      ? apiFeatures
      : DEFAULT_FOOTER.features;

  const apiSections = Array.isArray(data?.sections)
    ? data.sections.filter((sec) => sec && sec.title && !isBoilerplateText(sec.title))
    : [];

  const column1 = hasValidPersianLinks(data?.column1?.links)
    ? data.column1
    : DEFAULT_FOOTER.column1;

  const column2 = hasValidPersianLinks(data?.column2?.links)
    ? data.column2
    : DEFAULT_FOOTER.column2;

  const dynamicSections =
    apiSections.length > 0
      ? apiSections
      : [
          { id: "sec-1", title: column1.title, description: "", links: column1.links || [] },
          { id: "sec-2", title: column2.title, description: "", links: column2.links || [] },
        ];

  const sectionCount = dynamicSections.length;
  const brandColSpan = sectionCount >= 3 ? "lg:col-span-3" : "lg:col-span-4";
  const linksColSpan = sectionCount >= 3 ? "lg:col-span-6" : "lg:col-span-4";
  const supportColSpan = sectionCount >= 3 ? "lg:col-span-3" : "lg:col-span-4";
  const linksGridCols =
    sectionCount === 1
      ? "grid-cols-1"
      : sectionCount === 2
      ? "grid-cols-2"
      : sectionCount === 3
      ? "grid-cols-2 sm:grid-cols-3"
      : "grid-cols-2 sm:grid-cols-3 xl:grid-cols-4";

  const dynamicSocialItems =
    Array.isArray(socialData?.items) && socialData.items.length > 0
      ? socialData.items
      : Array.isArray(data?.socialLinks) && data.socialLinks.length > 0
      ? data.socialLinks
      : null;

  const apiSocials = data?.socials || {};
  const socials = {
    instagram:
      apiSocials.instagram && !isBoilerplateText(apiSocials.instagram)
        ? apiSocials.instagram
        : DEFAULT_FOOTER.socials.instagram,
    telegram:
      apiSocials.telegram && !isBoilerplateText(apiSocials.telegram)
        ? apiSocials.telegram
        : DEFAULT_FOOTER.socials.telegram,
    whatsapp:
      apiSocials.whatsapp && !isBoilerplateText(apiSocials.whatsapp)
        ? apiSocials.whatsapp
        : DEFAULT_FOOTER.socials.whatsapp,
    twitter:
      apiSocials.twitter && !isBoilerplateText(apiSocials.twitter)
        ? apiSocials.twitter
        : DEFAULT_FOOTER.socials.twitter,
    youtube:
      apiSocials.youtube && !isBoilerplateText(apiSocials.youtube)
        ? apiSocials.youtube
        : DEFAULT_FOOTER.socials.youtube,
  };

  const scrollToTop = () => {
    if (typeof window !== "undefined") {
      window.scrollTo({ top: 0, behavior: "smooth" });
    }
  };

  return (
    <footer className="relative w-full mt-12 lg:mt-16 yekanImp">
      {/* Light gray background starts halfway behind the floating feature bar — Matches Figma 381:1459 */}
      <div
        aria-hidden="true"
        className="absolute inset-x-0 top-[56px] lg:top-[64px] bottom-0 bg-[#F6F6FA] -z-10"
      />

      <div className="w-full max-w-[1340px] mx-auto px-4 pb-8 lg:pb-10 flex flex-col gap-10 lg:gap-12">
        {/* Top Floating 4 Service Highlights Bar — Matches Figma 381:1459 */}
        <div className="bg-white border border-[#E6E7EF] rounded-[20px] px-4 py-5 lg:py-7 grid grid-cols-2 lg:grid-cols-4 gap-y-6 lg:gap-y-0 shadow-[0_4px_20px_rgba(41,42,51,0.03)]">
          {features.map((feat, idx) => {
            const icon = FEATURE_ICONS[feat.key] || footericon1;
            const isExternalTel =
              typeof feat.href === "string" && feat.href.startsWith("tel:");
            const desktopDivider =
              idx < features.length - 1
                ? "lg:border-l lg:border-[#E6E7EF]"
                : "";
            const mobileDivider =
              idx % 2 === 0 ? "border-l border-[#E6E7EF] lg:border-l" : "";

            const inner = (
              <div className="flex flex-col items-center justify-center gap-2 px-2 sm:px-4 text-center group">
                <div className="w-[42px] h-[42px] rounded-[12px] bg-[#FFF3EB]/70 flex items-center justify-center">
                  <Image
                    src={icon}
                    alt={feat.title}
                    width={26}
                    height={26}
                    className="w-[24px] h-[24px] lg:w-[26px] lg:h-[26px] object-contain"
                  />
                </div>
                <span className="text-[12px] sm:text-[13px] lg:text-[15px] font-[600] text-[#292A33] group-hover:text-[#F57313] transition-colors leading-snug">
                  {feat.title}
                </span>
                <span
                  dir={isExternalTel ? "ltr" : undefined}
                  className="inline-flex items-center gap-1 text-[11px] sm:text-[12px] lg:text-[13px] font-[400] text-[#6F7285]"
                >
                  <span>{feat.subtitle}</span>
                  {(feat.hasChevron || feat.key === "faq") && (
                    <svg
                      width="13"
                      height="13"
                      viewBox="0 0 24 24"
                      fill="none"
                      stroke="#F57313"
                      strokeWidth="2.3"
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      className="shrink-0"
                      aria-hidden="true"
                    >
                      <path d="m15 18-6-6 6-6" />
                    </svg>
                  )}
                </span>
              </div>
            );

            return (
              <div
                key={feat.key || idx}
                className={`flex items-center justify-center py-1 ${mobileDivider} ${desktopDivider}`}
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

        {/* Main Dynamic Footer Grid — Matches Figma 381:1459 and adapts seamlessly to Admin-added sections */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-12 gap-8 lg:gap-8 items-start">
          {/* Col 1 (Right): Logo + About */}
          <div className={`${brandColSpan} flex flex-col gap-4 items-start`}>
            <div className="w-full flex flex-wrap items-center justify-between gap-3">
              <Link href="/" aria-label={store.name}>
                <Image
                  src={logo}
                  alt={store.name}
                  width={166}
                  height={44}
                  className="w-[116px] sm:w-[140px] lg:w-[160px] h-auto object-contain"
                />
              </Link>
              <div className="lg:hidden">
                <SocialLinks socialItems={dynamicSocialItems} socials={socials} compact />
              </div>
            </div>

            <p className="text-[13px] font-[400] text-[#6F7285] leading-[28px] text-right max-w-[360px]">
              {store.aboutDescription}
            </p>
          </div>

          {/* Middle Dynamic Sections (Columns + Optional Text + Links) */}
          <div className={`${linksColSpan} grid ${linksGridCols} gap-6 sm:gap-8`}>
            {dynamicSections.map((section, sIdx) => (
              <div key={section.id || `sec-${sIdx}`} className="flex flex-col gap-3 items-start">
                <h3 className="text-[#292A33] text-[15px] lg:text-[16px] font-[700]">
                  {section.title}
                </h3>
                {section.description && (
                  <p className="text-[#6F7285] text-[12px] leading-[22px] text-right">
                    {section.description}
                  </p>
                )}
                {Array.isArray(section.links) && section.links.length > 0 && (
                  <ul className="flex flex-col gap-3">
                    {section.links.map((item, idx) => {
                      const href = item.href || "/";
                      const isExternal =
                        item.openInNewTab ||
                        href.startsWith("http://") ||
                        href.startsWith("https://") ||
                        href.startsWith("tel:") ||
                        href.startsWith("mailto:");
                      return (
                        <li key={item.id || `${href}-${idx}`}>
                          {isExternal ? (
                            <a
                              href={href}
                              target={item.openInNewTab ? "_blank" : undefined}
                              rel={item.openInNewTab ? "noopener noreferrer" : undefined}
                              className="text-[#4B4E5E] hover:text-[#F57313] text-[13px] font-[400] transition-colors"
                            >
                              {item.title}
                            </a>
                          ) : (
                            <Link
                              href={href}
                              className="text-[#4B4E5E] hover:text-[#F57313] text-[13px] font-[400] transition-colors"
                            >
                              {item.title}
                            </Link>
                          )}
                        </li>
                      );
                    })}
                  </ul>
                )}
              </div>
            ))}
          </div>

          {/* Left Column: Support Phone + Trust Badges */}
          <div className={`${supportColSpan} flex flex-col items-start lg:items-end gap-5`}>
            <div className="flex flex-wrap items-center gap-3">
              <span className="text-[13px] font-[500] text-[#292A33] whitespace-nowrap">
                {store.supportLabel}
              </span>
              <a
                href={store.telHref}
                className="inline-flex items-center justify-center py-[8px] px-[16px] gap-2 rounded-full bg-[#F57313] hover:bg-[#e0650a] transition-colors shrink-0"
                aria-label={`تماس با پشتیبانی ${store.phoneDisplay}`}
              >
                <span
                  dir="ltr"
                  className="font-[600] text-[13px] text-white leading-none whitespace-nowrap"
                >
                  {store.phoneDisplay}
                </span>
                <Image
                  src={headphone}
                  alt="تماس"
                  width={20}
                  height={20}
                  className="w-[18px] h-[18px] lg:w-[20px] lg:h-[20px]"
                />
              </a>
            </div>

            {(store.showSamandehi || store.showEnamad) && (
              <div className="flex items-center gap-3">
                {store.showSamandehi &&
                  (store.samandehiHref ? (
                    <a
                      href={store.samandehiHref}
                      target="_blank"
                      rel="noopener noreferrer"
                      className="bg-white border border-[#E6E7EF] rounded-[14px] p-2.5 flex items-center justify-center shadow-[0_2px_8px_rgba(0,0,0,0.03)] hover:border-[#F57313]/40 transition-colors"
                    >
                      <Image
                        src={neshanMeli}
                        alt="نشان ملی ثبت رسانه‌های دیجیتال"
                        width={95}
                        height={104}
                        className="w-[76px] sm:w-[88px] lg:w-[95px] h-auto object-contain"
                      />
                    </a>
                  ) : (
                    <div className="bg-white border border-[#E6E7EF] rounded-[14px] p-2.5 flex items-center justify-center shadow-[0_2px_8px_rgba(0,0,0,0.03)]">
                      <Image
                        src={neshanMeli}
                        alt="نشان ملی ثبت رسانه‌های دیجیتال"
                        width={95}
                        height={104}
                        className="w-[76px] sm:w-[88px] lg:w-[95px] h-auto object-contain"
                      />
                    </div>
                  ))}
                {store.showEnamad &&
                  (store.enamadHref ? (
                    <a
                      href={store.enamadHref}
                      target="_blank"
                      rel="noopener noreferrer"
                      className="bg-white border border-[#E6E7EF] rounded-[14px] p-2.5 flex items-center justify-center shadow-[0_2px_8px_rgba(0,0,0,0.03)] hover:border-[#F57313]/40 transition-colors"
                    >
                      <Image
                        src={etemad}
                        alt="نماد اعتماد الکترونیکی"
                        width={95}
                        height={104}
                        className="w-[76px] sm:w-[88px] lg:w-[95px] h-auto object-contain"
                      />
                    </a>
                  ) : (
                    <div className="bg-white border border-[#E6E7EF] rounded-[14px] p-2.5 flex items-center justify-center shadow-[0_2px_8px_rgba(0,0,0,0.03)]">
                      <Image
                        src={etemad}
                        alt="نماد اعتماد الکترونیکی"
                        width={95}
                        height={104}
                        className="w-[76px] sm:w-[88px] lg:w-[95px] h-auto object-contain"
                      />
                    </div>
                  ))}
              </div>
            )}
          </div>
        </div>

        {/* Bottom Copyright & Social Bar — Matches Figma 381:1459 */}
        <div className="pt-6 border-t border-[#E6E7EF] flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4">
          <div className="flex items-center gap-3.5">
            <button
              type="button"
              onClick={scrollToTop}
              aria-label="بازگشت به بالای صفحه"
              title="بازگشت به بالای صفحه"
              className="w-[42px] h-[42px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650a] flex items-center justify-center transition-colors cursor-pointer shrink-0"
            >
              <Image
                src={arrowTop}
                alt="بالا"
                width={18}
                height={18}
                className="w-[18px] h-[18px]"
              />
            </button>
            <div className="flex flex-col gap-0.5 text-[#6F7285] text-[12px] lg:text-[13px] font-[400] leading-[22px]">
              <span>{store.copyrightLine1}</span>
              {store.copyrightLine2 && (
                <span className="text-[11px] text-[#8E91A4]">{store.copyrightLine2}</span>
              )}
            </div>
          </div>

          <div className="hidden lg:flex items-center gap-5">
            <span className="text-[#6F7285] text-[13px] font-[400]">
              {store.socialHeading}
            </span>
            <SocialLinks socialItems={dynamicSocialItems} socials={socials} />
          </div>
        </div>
      </div>
    </footer>
  );
};

export default Footer;
