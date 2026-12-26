"use client";

import React, { useState, useEffect } from "react";
import {
  useCorporateSalesContent,
  useSubmitCorporateSalesRequest,
} from "@/hooks/useCorporateSales";
import { useCurrentUser } from "@/hooks/useAuth";

const DEFAULT_HERO_IMAGE = "/images/corporate-sales-hero.jpg";

const DEFAULT_CONTENT = {
  heroTitle: "خرید سازمانی و تجهیز حرفه‌ای سالن‌ها با دای‌تک",
  heroDescription:
    "دای‌تک با ارائه مشاوره تخصصی، قیمت‌گذاری همکاری، امکان صدور پیش‌فاکتور و فاکتور رسمی ارزش افزوده، همراه مطمئن پروژه‌های تجهیز سالن‌های کنفرانس، آمفی‌تئاترها و کلاس‌های هوشمند است.",
  heroImageUrl: DEFAULT_HERO_IMAGE,
  heroImageAlt: "خرید سازمانی و تجهیز سالن‌های کنفرانس با دای‌تک",
  consultationLabel: "دریافت مشاوره",
  consultationPhone: "۰۲۱-۹۱۳۱۴۰۱۴",
  benefitsTitle: "مزایای خرید سازمانی از دای‌تک",
  benefits: [
    {
      icon: "repair",
      title: "نصب تخصصی",
      subtitle: "نصب و راه‌اندازی کامل",
    },
    {
      icon: "hot-price",
      title: "قیمت ویژه",
      subtitle: "تخفیف خرید عمده و سازمانی",
    },
    {
      icon: "payment",
      title: "فاکتور رسمی",
      subtitle: "امکان صدور فاکتور رسمی معتبر",
    },
  ],
  introParagraph:
    "ما در دای‌تک تلاش می‌کنیم فراتر از فروش عمل کنیم؛ از بررسی ابعاد فضا و شرایط نوری گرفته تا پیشنهاد مدل مناسب و نصب تخصصی، تمام مراحل را با دقت و همراهی انجام می‌دهیم. هدف ما این است که بهترین تجربه‌ی نمایش تصویر را برای محیط‌های حرفه‌ای فراهم کنیم، بدون پیچیدگی‌های فنی و هزینه‌های اضافی.",
  formTitle: "فرم درخواست خرید سازمانی",
};

function toTelHref(phone) {
  const normalized = String(phone || "")
    .replace(/[۰-۹]/g, (d) => String("۰۱۲۳۴۵۶۷۸۹".indexOf(d)))
    .replace(/[٠-٩]/g, (d) => String("٠١٢٣٤٥٦٧٨٩".indexOf(d)))
    .replace(/[^\d+]/g, "");
  return normalized ? `tel:${normalized}` : "#";
}

function normalizePhoneForValidation(raw) {
  return String(raw || "")
    .replace(/[۰-۹]/g, (d) => String("۰۱۲۳۴۵۶۷۸۹".indexOf(d)))
    .replace(/[٠-٩]/g, (d) => String("٠١٢٣٤٥٦٧٨٩".indexOf(d)))
    .replace(/[\s-]/g, "");
}

/* Crisp HugeIcons SVGs matching Figma 780:6445 */
function TelephoneIcon() {
  return (
    <svg
      width="24"
      height="24"
      viewBox="0 0 24 24"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      className="shrink-0"
      aria-hidden="true"
    >
      <path
        d="M3.77762 11.9424C2.8296 10.2893 2.37185 8.93948 2.09584 7.57121C1.68762 5.54758 2.62181 3.57081 4.16938 2.30947C4.82345 1.77638 5.57323 1.95852 5.96 2.6524L6.83318 4.21891C7.52529 5.46057 7.87134 6.08139 7.8027 6.73959C7.73407 7.39779 7.26737 7.93386 6.33397 9.00601L3.77762 11.9424ZM3.77762 11.9424C5.69651 15.2883 8.70784 18.3013 12.0576 20.2224M12.0576 20.2224C13.7107 21.1704 15.0605 21.6282 16.4288 21.9042C18.4524 22.3124 20.4292 21.3782 21.6905 19.8306C22.2236 19.1766 22.0415 18.4268 21.3476 18.04L19.7811 17.1668C18.5394 16.4747 17.9186 16.1287 17.2604 16.1973C16.6022 16.2659 16.0661 16.7326 14.994 17.666L12.0576 20.2224Z"
        stroke="#F57313"
        strokeWidth="1.5"
        strokeLinejoin="round"
      />
      <path
        d="M14 6.83185C15.4232 7.43624 16.5638 8.57677 17.1682 10M14.654 2C18.1912 3.02076 20.9791 5.80852 22 9.34563"
        stroke="#F57313"
        strokeWidth="1.5"
        strokeLinecap="round"
      />
    </svg>
  );
}

function BenefitIcon({ type }) {
  const key = (type || "repair").toLowerCase();

  if (key === "hot-price") {
    return (
      <svg
        width="24"
        height="24"
        viewBox="0 0 24 24"
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
        className="shrink-0"
        aria-hidden="true"
      >
        <path
          d="M12.5 2.5C12.5 2.5 14 5.5 12 8C10 10.5 11.5 12 11.5 12C11.5 12 14.5 11.5 15 8.5C15 8.5 19 10.5 19 15C19 18.866 15.866 22 12 22C8.13401 22 5 18.866 5 15C5 11 7.5 6.5 12.5 2.5Z"
          stroke="#F57313"
          strokeWidth="1.5"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
        <path
          d="M9.5 17.5L14.5 12.5"
          stroke="#F57313"
          strokeWidth="1.5"
          strokeLinecap="round"
        />
        <circle cx="9.75" cy="13.25" r="1" fill="#F57313" />
        <circle cx="14.25" cy="17.25" r="1" fill="#F57313" />
      </svg>
    );
  }

  if (key === "payment") {
    return (
      <svg
        width="24"
        height="24"
        viewBox="0 0 24 24"
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
        className="shrink-0"
        aria-hidden="true"
      >
        <rect
          x="2.5"
          y="4.5"
          width="19"
          height="15"
          rx="3"
          stroke="#F57313"
          strokeWidth="1.5"
        />
        <path
          d="M2.5 9.5H21.5"
          stroke="#F57313"
          strokeWidth="1.5"
          strokeLinecap="round"
        />
        <path
          d="M6.5 14.5H10.5"
          stroke="#F57313"
          strokeWidth="1.5"
          strokeLinecap="round"
        />
        <path
          d="M15 14.5H17.5"
          stroke="#F57313"
          strokeWidth="1.5"
          strokeLinecap="round"
        />
      </svg>
    );
  }

  // Default: hugeicons:repair
  return (
    <svg
      width="24"
      height="24"
      viewBox="0 0 24 24"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      className="shrink-0"
      aria-hidden="true"
    >
      <path
        d="M14.7 6.3a1 1 0 0 0 0 1.4l1.6 1.6a1 1 0 0 0 1.4 0l3.77-3.77a6 6 0 0 1-7.94 7.94l-6.91 6.91a2.12 2.12 0 0 1-3-3l6.91-6.91a6 6 0 0 1 7.94-7.94l-3.76 3.76Z"
        stroke="#F57313"
        strokeWidth="1.5"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

export default function CorporateSalesPageView() {
  const { data: cmsData } = useCorporateSalesContent();
  const { data: user } = useCurrentUser();
  const submitMutation = useSubmitCorporateSalesRequest();

  const content = {
    ...DEFAULT_CONTENT,
    ...(cmsData || {}),
    benefits:
      Array.isArray(cmsData?.benefits) && cmsData.benefits.length > 0
        ? cmsData.benefits
        : DEFAULT_CONTENT.benefits,
  };

  const [imgSrc, setImgSrc] = useState(content.heroImageUrl || DEFAULT_HERO_IMAGE);

  useEffect(() => {
    setImgSrc(content.heroImageUrl || DEFAULT_HERO_IMAGE);
  }, [content.heroImageUrl]);

  const [form, setForm] = useState({
    organizationName: "",
    phone: "",
    activityType: "",
    message: "",
  });

  const [errorMsg, setErrorMsg] = useState("");
  const [submittedTicket, setSubmittedTicket] = useState(null);

  // Pre-fill organization/phone if user is signed in with legal/profile info
  useEffect(() => {
    if (!user) return;
    setForm((prev) => ({
      ...prev,
      organizationName: prev.organizationName || user.company || user.companyName || "",
      phone: prev.phone || user.phone || "",
    }));
  }, [user]);

  const setField = (key) => (e) => {
    setForm((prev) => ({ ...prev, [key]: e.target.value }));
    if (errorMsg) setErrorMsg("");
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setErrorMsg("");

    const organizationName = form.organizationName.trim();
    const phone = normalizePhoneForValidation(form.phone);
    const activityType = form.activityType.trim();
    const message = form.message.trim();

    if (organizationName.length < 2) {
      setErrorMsg("لطفاً نام سازمان یا شرکت خود را به‌درستی وارد کنید.");
      return;
    }
    if (!/^(09\d{9}|0\d{10})$/.test(phone)) {
      setErrorMsg("شماره تماس معتبر نیست (مثال: ۰۹۱۲۳۴۵۶۷۸۹ یا ۰۲۱۹۱۳۱۴۰۱۴).");
      return;
    }
    if (activityType.length < 2) {
      setErrorMsg("لطفاً نوع فعالیت سازمان یا شرکت را وارد کنید.");
      return;
    }
    if (message.length < 5) {
      setErrorMsg("لطفاً متن پیام خود را کامل‌تر (حداقل ۵ کاراکتر) وارد کنید.");
      return;
    }

    try {
      const res = await submitMutation.mutateAsync({
        organizationName,
        phone: form.phone.trim(),
        activityType,
        message,
      });

      setSubmittedTicket({
        trackingCode: res?.trackingCode || "",
        confirmationMessage:
          res?.confirmationMessage ||
          "درخواست خرید سازمانی شما با موفقیت ثبت شد. کارشناسان فروش سازمانی دای‌تک در کوتاه‌ترین زمان با شما تماس خواهند گرفت.",
      });
      setForm((prev) => ({
        ...prev,
        activityType: "",
        message: "",
      }));
    } catch (err) {
      setErrorMsg(
        err?.response?.data?.message ||
          "خطا در ارسال درخواست. لطفاً مجدداً تلاش کنید."
      );
    }
  };

  const inputClass =
    "w-full h-[50px] bg-[#F4F5FA] rounded-[10px] px-[16px] text-[13px] font-[400] text-[#292A33] placeholder:text-[#9FA2B4] outline-none border border-transparent focus:border-[#F57313] focus:bg-white transition-colors";
  const labelClass =
    "text-[13px] font-[400] text-[#292A33] leading-[17px] text-right";

  return (
    <main
      dir="rtl"
      className="w-full max-w-[1332px] mx-auto px-[16px] lg:px-0 pt-[20px] lg:pt-[40px] pb-[60px] lg:pb-[70px] flex flex-col"
    >
      {/* SECTION 1: Hero Split — Figma 780:6906 (Desktop 1332x650: Right 632px Text+Benefits | 50px gap | Left 650x650 Image; Mobile: Image Top -> Text -> Benefits) */}
      <section className="w-full flex flex-col lg:flex-row items-center lg:items-center gap-[30px] lg:gap-[50px]">
        {/* Hero Square Image (Top on Mobile, Left 650x650 on Desktop) — Figma 780:6905 / 1115:11901 */}
        <div className="order-1 lg:order-2 w-full lg:w-[650px] aspect-square shrink-0 rounded-[20px] overflow-hidden bg-[#F4F5FA]">
          <img
            src={imgSrc}
            alt={content.heroImageAlt || content.heroTitle}
            onError={() => {
              if (imgSrc !== DEFAULT_HERO_IMAGE) {
                setImgSrc(DEFAULT_HERO_IMAGE);
              }
            }}
            className="w-full h-full object-cover"
          />
        </div>

        {/* Hero Copy, Consultation CTA & 3 Benefits (Below Image on Mobile, Right 632px on Desktop) — Figma 780:6450 */}
        <div className="order-2 lg:order-1 w-full lg:flex-1 lg:max-w-[632px] flex flex-col">
          {/* Top Block — Figma 780:6966 */}
          <div className="flex flex-col gap-[20px] items-center lg:items-start text-center lg:text-right">
            <h1 className="text-[24px] lg:text-[36px] font-[700] text-[#292A33] leading-[1.6] lg:leading-[1.55] whitespace-pre-line">
              {content.heroTitle}
            </h1>

            <p className="text-[13px] font-[400] text-[#6F7285] leading-[30px] whitespace-pre-line">
              {content.heroDescription}
            </p>

            {/* Consultation Phone CTA Pill — Figma 780:6907 (221x44) */}
            <a
              href={toTelHref(content.consultationPhone)}
              className="mt-[4px] inline-flex items-center justify-center gap-[10px] h-[44px] px-[14px] rounded-[10px] bg-[#FEF1E7] hover:bg-[#fde3cf] transition-colors"
            >
              <TelephoneIcon />
              <span className="text-[12px] font-[400] text-[#292A33] whitespace-nowrap">
                {content.consultationLabel}
              </span>
              <span
                dir="ltr"
                className="text-[13px] font-[600] text-[#F57313] faNum whitespace-nowrap"
              >
                {content.consultationPhone}
              </span>
            </a>
          </div>

          {/* Hairline Horizontal Divider — Figma 782:7006 */}
          <div
            className="w-full h-[1px] bg-[#E6E7EF] my-[36px] lg:my-[40px]"
            aria-hidden="true"
          />

          {/* Benefits Block — Figma 782:7005 / 1115:11844 */}
          <div className="w-full flex flex-col gap-[20px]">
            <h2 className="text-[16px] lg:text-[18px] font-[600] text-[#292A33] text-center lg:text-right">
              {content.benefitsTitle}
            </h2>

            <div className="grid grid-cols-3 gap-[12px] lg:flex lg:flex-wrap lg:items-start lg:justify-between lg:gap-[20px]">
              {content.benefits.slice(0, 3).map((benefit, idx) => (
                <div
                  key={`${benefit.title}-${idx}`}
                  className="flex flex-col lg:flex-row items-center lg:items-center text-center lg:text-right gap-[8px] lg:gap-[10px]"
                >
                  <BenefitIcon type={benefit.icon} />
                  <div className="flex flex-col gap-[3px] min-w-0">
                    <span className="text-[12px] lg:text-[13px] font-[600] text-[#292A33] leading-[20px]">
                      {benefit.title}
                    </span>
                    {benefit.subtitle && (
                      <span className="text-[11px] font-[400] text-[#6F7285] leading-[17px]">
                        {benefit.subtitle}
                      </span>
                    )}
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>
      </section>

      {/* SECTION 2: Middle Explanatory Paragraph & 4-Field Request Form — Figma 780:6785 / 1115:11878 */}
      <section className="w-full max-w-[983px] mx-auto mt-[60px] lg:mt-[120px] flex flex-col items-center gap-[30px] lg:gap-[50px]">
        {/* Explanatory Paragraph — Figma 780:6815 */}
        {content.introParagraph && (
          <p className="w-full text-[13px] font-[400] text-[#6F7285] leading-[30px] text-center whitespace-pre-line">
            {content.introParagraph}
          </p>
        )}

        {/* Centered 523px Form — Figma 780:6854 / 1115:11880 */}
        <div
          aria-label="فرم درخواست خرید سازمانی"
          className="w-full max-w-[523px] mx-auto flex flex-col gap-[24px] lg:gap-[30px]"
        >
          <h2 className="text-[16px] font-[600] text-[#292A33] leading-[21px] text-right">
            {content.formTitle}
          </h2>

          {submittedTicket && (
            <div className="bg-[#14C753]/10 border border-[#14C753]/30 rounded-[12px] p-[16px] flex flex-col gap-[8px] text-right">
              <div className="flex items-center gap-[8px] text-[#14C753] font-[600] text-[13px]">
                <svg
                  width="20"
                  height="20"
                  viewBox="0 0 24 24"
                  fill="none"
                  xmlns="http://www.w3.org/2000/svg"
                  aria-hidden="true"
                >
                  <circle cx="12" cy="12" r="10" fill="#14C753" />
                  <path
                    d="M8 12.5L10.5 15L16 9.5"
                    stroke="#FFFFFF"
                    strokeWidth="2"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                  />
                </svg>
                <span>درخواست شما با موفقیت ثبت شد!</span>
              </div>
              <p className="text-[12px] text-[#292A33] leading-[22px]">
                {submittedTicket.confirmationMessage}
                {submittedTicket.trackingCode && (
                  <>
                    {" "}
                    کد پیگیری درخواست:{" "}
                    <strong
                      dir="ltr"
                      className="inline-block whitespace-nowrap text-[#F57313] font-[600]"
                    >
                      {submittedTicket.trackingCode}
                    </strong>
                  </>
                )}
              </p>
            </div>
          )}

          {errorMsg && (
            <div className="bg-red-50 border border-red-200 text-red-600 rounded-[10px] px-[14px] py-[10px] text-[12px] text-right">
              {errorMsg}
            </div>
          )}

          <form onSubmit={handleSubmit} className="flex flex-col gap-[24px] lg:gap-[30px] w-full">
            {/* Field 1: نام سازمان / شرکت — Figma 780:6864 */}
            <div className="flex flex-col gap-[12px]">
              <label htmlFor="corp-organizationName" className={labelClass}>
                نام سازمان / شرکت
              </label>
              <input
                id="corp-organizationName"
                name="organizationName"
                type="text"
                value={form.organizationName}
                onChange={setField("organizationName")}
                placeholder="نام سازمان یا شرکت خود را وارد کنید"
                className={inputClass}
              />
            </div>

            {/* Field 2: شماره همراه — Figma 780:6860 */}
            <div className="flex flex-col gap-[12px]">
              <label htmlFor="corp-phone" className={labelClass}>
                شماره همراه
              </label>
              <input
                id="corp-phone"
                name="phone"
                type="tel"
                dir="ltr"
                value={form.phone}
                onChange={setField("phone")}
                placeholder="۰۹۱۲۳۴۵۶۷۸۹"
                className={`${inputClass} text-right`}
              />
            </div>

            {/* Field 3: نوع فعالیت — Figma 780:6868 */}
            <div className="flex flex-col gap-[12px]">
              <label htmlFor="corp-activityType" className={labelClass}>
                نوع فعالیت
              </label>
              <input
                id="corp-activityType"
                name="activityType"
                type="text"
                value={form.activityType}
                onChange={setField("activityType")}
                placeholder="مثلاً: آموزشی، اداری، همایش، شرکتی..."
                className={inputClass}
              />
            </div>

            {/* Field 4: متن پیام — Figma 780:6872 */}
            <div className="flex flex-col gap-[12px]">
              <label htmlFor="corp-message" className={labelClass}>
                متن پیام
              </label>
              <textarea
                id="corp-message"
                name="message"
                value={form.message}
                onChange={setField("message")}
                placeholder="توضیحات پروژه، تعداد دستگاه یا نیازهای سازمانی خود را اینجا بنویسید..."
                className="w-full h-[155px] bg-[#F4F5FA] rounded-[10px] p-[16px] text-[13px] font-[400] text-[#292A33] placeholder:text-[#9FA2B4] outline-none border border-transparent focus:border-[#F57313] focus:bg-white transition-colors resize-none leading-[26px]"
              />
            </div>

            {/* Submit Button — Figma 780:6876 (523x50) */}
            <button
              type="submit"
              disabled={submitMutation.isPending}
              className="w-full h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] active:scale-[0.99] disabled:opacity-60 text-white text-[13px] font-[500] transition-all cursor-pointer flex items-center justify-center"
            >
              {submitMutation.isPending ? "در حال ارسال..." : "ارسال پیام"}
            </button>
          </form>
        </div>
      </section>
    </main>
  );
}
