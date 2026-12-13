"use client";

import React, { useState, useEffect } from "react";
import { useSearchParams } from "next/navigation";
import {
  useProductRequestContent,
  useSubmitProductRequest,
} from "@/hooks/useProductRequest";
import { useCurrentUser } from "@/hooks/useAuth";

const DEFAULT_HERO_IMAGE = "/images/product-request-hero.jpg";

const DEFAULT_CONTENT = {
  heroImageUrl: DEFAULT_HERO_IMAGE,
  heroImageAlt: "درخواست تأمین محصول ناموجود در دای‌تک",
  heroTitle: "محصول مورد نظرتان را پیدا نکردید؟\nما برایتان تأمین می‌کنیم!",
  heroDescription:
    "اگر مدل خاصی از ویدئو پروژکتور، برد هوشمند، پرده نمایش یا لوازم جانبی مد نظرتان است که در حال حاضر در فروشگاه دای‌تک موجود نیست، کافیست مشخصات آن را در فرم زیر ثبت کنید. تیم تأمین و کارشناسان فروش دای‌تک موجودی و قیمت دقیق آن را بررسی کرده و در کوتاه‌ترین زمان با شما تماس می‌گیرند.",
  consultationLabel: "دریافت مشاوره",
  consultationPhone: "۰۲۱-۹۱۳۱۴۰۱۴",
  formTitle: "فرم درخواست محصول",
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

/**
 * Pixel-perfect Product Request page matching Figma:
 * - Desktop: 1504:8468 (1332px split: Right 709px Illustration+Text+CTA | 1px divider mx-[50px] | Left 523px 5-Field Form)
 * - Mobile:  1504:8963 (Stacked: Centered Illustration+Text+CTA -> Horizontal Divider -> 5-Field Form)
 */
export default function ProductRequestPageView() {
  const searchParams = useSearchParams();
  const { data: cmsData } = useProductRequestContent();
  const { data: currentUser } = useCurrentUser();
  const submitMutation = useSubmitProductRequest();

  const content = {
    ...DEFAULT_CONTENT,
    ...(cmsData || {}),
  };

  const [imgSrc, setImgSrc] = useState(content.heroImageUrl || DEFAULT_HERO_IMAGE);

  useEffect(() => {
    setImgSrc(content.heroImageUrl || DEFAULT_HERO_IMAGE);
  }, [content.heroImageUrl]);

  const initialQueryName = searchParams?.get("name") || searchParams?.get("q") || "";

  const [form, setForm] = useState({
    productName: initialQueryName,
    productUrl: "",
    phone: "",
    email: "",
    description: "",
  });

  const [errorMsg, setErrorMsg] = useState("");
  const [submittedTicket, setSubmittedTicket] = useState(null);

  useEffect(() => {
    if (!currentUser) return;
    setForm((prev) => ({
      ...prev,
      phone: prev.phone || currentUser.phone || "",
      email: prev.email || currentUser.email || "",
    }));
  }, [currentUser]);

  const setField = (key) => (e) => {
    setForm((prev) => ({ ...prev, [key]: e.target.value }));
    if (errorMsg) setErrorMsg("");
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setErrorMsg("");

    const productName = form.productName.trim();
    const productUrl = form.productUrl.trim();
    const phoneNormalized = normalizePhoneForValidation(form.phone);
    const email = form.email.trim();
    const description = form.description.trim();

    if (productName.length < 2) {
      setErrorMsg("لطفاً نام یا مدل محصول مورد نظر را وارد کنید.");
      return;
    }

    if (!/^0\d{9,10}$/.test(phoneNormalized)) {
      setErrorMsg("شماره تماس معتبر نیست (مثال: ۰۹۱۲۳۴۵۶۷۸۹ یا ۰۲۱۹۱۳۱۴۰۱۴).");
      return;
    }

    if (email && !/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(email)) {
      setErrorMsg("نشانی ایمیل واردشده معتبر نیست.");
      return;
    }

    try {
      const res = await submitMutation.mutateAsync({
        productName,
        productUrl,
        phone: form.phone.trim(),
        email,
        description,
      });

      setSubmittedTicket({
        trackingCode: res?.trackingCode || "",
        confirmationMessage:
          res?.confirmationMessage ||
          "درخواست محصول شما با موفقیت ثبت شد. تیم تأمین دای‌تک موجودی و قیمت این محصول را بررسی کرده و در کوتاه‌ترین زمان به شما اطلاع می‌دهد.",
      });
      setForm((prev) => ({
        ...prev,
        productName: "",
        productUrl: "",
        description: "",
      }));
    } catch (err) {
      setErrorMsg(
        err?.response?.data?.message ||
          "خطا در ثبت درخواست محصول. لطفاً مجدداً تلاش کنید."
      );
    }
  };

  const inputClass =
    "w-full h-[50px] bg-[#F4F5FA] rounded-[10px] px-[16px] text-[13px] font-[400] text-[#292A33] placeholder:text-[#9FA2B4] outline-none border border-transparent focus:border-[#F57313] focus:bg-white transition-colors";
  const labelClass =
    "text-[13px] font-[400] text-[#292A33] leading-[20px] text-right";

  return (
    <main
      dir="rtl"
      className="w-full max-w-[1332px] mx-auto px-[16px] lg:px-0 pt-[20px] lg:pt-[40px] pb-[60px] lg:pb-[70px]"
    >
      {/* Main 1332px Split Container — Figma 1504:8866 (Desktop RTL: Right 709px Info | Divider | Left 523px Form; Mobile: Top Info -> Divider -> Bottom Form) */}
      <div className="w-full flex flex-col lg:flex-row items-stretch">
        {/* RIGHT COLUMN (Desktop 709px) / TOP (Mobile): Illustration + Heading + Description + Consultation Pill — Figma 1504:8909 */}
        <section
          aria-label="توضیحات درخواست محصول"
          className="w-full lg:flex-1 lg:max-w-[709px] flex flex-col justify-center items-center lg:items-start text-center lg:text-right py-[10px] lg:py-[40px]"
        >
          {/* Illustration / Hero Graphic — Figma Group 1000003455 (222x99) */}
          <div className="mb-[20px] flex justify-center lg:justify-start w-full">
            <img
              src={imgSrc}
              alt={content.heroImageAlt || content.heroTitle}
              onError={() => {
                if (imgSrc !== DEFAULT_HERO_IMAGE) {
                  setImgSrc(DEFAULT_HERO_IMAGE);
                }
              }}
              className="h-[99px] max-w-[260px] w-auto object-contain rounded-[12px]"
            />
          </div>

          <div className="flex flex-col gap-[20px] items-center lg:items-start w-full">
            <h1 className="text-[24px] lg:text-[36px] font-[700] text-[#292A33] leading-[1.6] lg:leading-[1.55] max-w-[580px] whitespace-pre-line">
              {content.heroTitle}
            </h1>

            <p className="text-[13px] font-[400] text-[#6F7285] leading-[30px] whitespace-pre-line">
              {content.heroDescription}
            </p>

            {/* Consultation Phone Pill CTA — Figma 1504:8924 (221x44) */}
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
        </section>

        {/* CENTER DIVIDER — Mobile horizontal (Line 19) / Desktop vertical (Line 20, mx-[50px]) */}
        <div
          className="w-full h-[1px] my-[40px] lg:w-[1px] lg:h-auto lg:my-0 lg:mx-[50px] bg-[#E6E7EF] shrink-0"
          aria-hidden="true"
        />

        {/* LEFT COLUMN (Desktop 523px) / BOTTOM (Mobile): 5-Field Product Request Form — Figma 1504:8934 / 1504:9237 */}
        <section
          aria-label="فرم درخواست محصول"
          className="w-full lg:w-[523px] shrink-0 flex flex-col gap-[20px]"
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
                <span>درخواست محصول شما با موفقیت ثبت شد!</span>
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

          <form
            onSubmit={handleSubmit}
            className="flex flex-col gap-[20px] lg:gap-[20px] w-full"
          >
            {/* Field 1: نام محصول — Figma 1504:8936 */}
            <div className="flex flex-col gap-[12px]">
              <label htmlFor="pr-productName" className={labelClass}>
                نام محصول
              </label>
              <input
                id="pr-productName"
                name="productName"
                type="text"
                value={form.productName}
                onChange={setField("productName")}
                placeholder="نام یا مدل دقیق محصول را وارد کنید"
                className={inputClass}
              />
            </div>

            {/* Field 2: لینک محصول (در سایت تولید کننده یا سایر فروشگاه‌ها) — Figma 1504:8940 */}
            <div className="flex flex-col gap-[12px]">
              <label htmlFor="pr-productUrl" className={labelClass}>
                لینک محصول (در سایت تولید کننده یا سایر فروشگاه‌ها)
              </label>
              <input
                id="pr-productUrl"
                name="productUrl"
                type="text"
                dir="ltr"
                value={form.productUrl}
                onChange={setField("productUrl")}
                placeholder="https://example.com/product"
                className={`${inputClass} text-right`}
              />
            </div>

            {/* Field 3: شماره تماس — Figma 1504:8944 */}
            <div className="flex flex-col gap-[12px]">
              <label htmlFor="pr-phone" className={labelClass}>
                شماره تماس
              </label>
              <input
                id="pr-phone"
                name="phone"
                type="tel"
                dir="ltr"
                value={form.phone}
                onChange={setField("phone")}
                placeholder="۰۹۱۲۳۴۵۶۷۸۹"
                className={`${inputClass} text-right`}
              />
            </div>

            {/* Field 4: ایمیل — Figma 1504:8948 */}
            <div className="flex flex-col gap-[12px]">
              <label htmlFor="pr-email" className={labelClass}>
                ایمیل
              </label>
              <input
                id="pr-email"
                name="email"
                type="email"
                dir="ltr"
                value={form.email}
                onChange={setField("email")}
                placeholder="example@email.com"
                className={`${inputClass} text-right`}
              />
            </div>

            {/* Field 5: توضیحات — Figma 1504:8952 */}
            <div className="flex flex-col gap-[12px]">
              <label htmlFor="pr-description" className={labelClass}>
                توضیحات
              </label>
              <input
                id="pr-description"
                name="description"
                type="text"
                value={form.description}
                onChange={setField("description")}
                placeholder="تعداد مورد نیاز، رنگ، گارانتی یا توضیحات تکمیلی..."
                className={inputClass}
              />
            </div>

            {/* Submit Button — Figma 1504:8956 (523x50) */}
            <button
              type="submit"
              disabled={submitMutation.isPending}
              className="w-full h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] active:scale-[0.99] disabled:opacity-60 text-white text-[13px] font-[500] transition-all cursor-pointer flex items-center justify-center"
            >
              {submitMutation.isPending ? "در حال ثبت درخواست..." : "ثبت درخواست"}
            </button>
          </form>
        </section>
      </div>
    </main>
  );
}
