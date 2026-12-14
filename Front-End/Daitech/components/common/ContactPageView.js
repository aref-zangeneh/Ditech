"use client";

import React, { useEffect, useState } from "react";
import { useCurrentUser } from "@/hooks/useAuth";
import { useContactInfo, useSubmitContactMessage } from "@/hooks/useContact";
import {
  DEFAULT_NESHAN_CENTER,
  getNeshanNavigationUrl,
  useNeshanConfig,
} from "@/hooks/useNeshanMap";
import NeshanMap from "../map/NeshanMap";

const DEFAULT_CONTACT_INFO = {
  heroTitle: "روشنایی دقیق، تصویر بی‌نقص — ما\nدای‌تک هستیم!",
  heroSubtitle:
    "برای دریافت مشاوره تخصصی خرید ویدئو پروژکتور، پیگیری سفارش‌ها یا ارتباط با کارشناسان پشتیبانی، همیشه می‌توانید از راه‌های زیر با تیم دای‌تک در تماس باشید.",
  sectionTitle: "تماس با ما",
  introText:
    "فرقی نمی‌کنه کارشناس فنی باشید یا کاربر خانگی؛ ما باور داریم ارتباط مؤثر، پایه‌ی اعتماد واقعی‌ست. هر پیام شما برای ما ارزشمنده و تلاش می‌کنیم در کوتاه‌ترین زمان ممکن پاسخ‌گو باشیم. اگر به مشاوره تخصصی نیاز دارید، کافی‌ست با ما تماس بگیرید تا بهترین راهکار متناسب با نیازتان را پیشنهاد کنیم.",
  officeAddress:
    "تهران میدان ولیعصر. بلوار کشاورز. بعد از فلسطین. نبش کبکانیان. پ ۳ ط ۳ واحد ۱۳",
  primaryPhone: "۰۲۱-۹۱۳۱۴۰۱۴",
  secondaryPhone: "۰۹۱۹۶۷۸۲۲۵۴",
  workingHours: "شنبه تا چهارشنبه، ساعت ۹ تا ۱۷",
  email: "info@daitech.com",
  formTitle: "فرم ارسال پیام",
};

function toTelHref(phone = "") {
  const digits = String(phone)
    .replace(/[۰-۹]/g, (d) => String("۰۱۲۳۴۵۶۷۸۹".indexOf(d)))
    .replace(/[٠-٩]/g, (d) => String("٠١٢٣٤٥٦٧٨٩".indexOf(d)))
    .replace(/[^0-9+]/g, "");
  return digits ? `tel:${digits}` : "#";
}

function LocationIcon() {
  return (
    <svg
      width="24"
      height="24"
      viewBox="0 0 24 24"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      className="w-[24px] h-[24px] shrink-0 text-[#F57313]"
      aria-hidden="true"
    >
      <path
        d="M14.5 9C14.5 10.3807 13.3807 11.5 12 11.5C10.6193 11.5 9.5 10.3807 9.5 9C9.5 7.61929 10.6193 6.5 12 6.5C13.3807 6.5 14.5 7.61929 14.5 9Z"
        stroke="currentColor"
        strokeWidth="1.5"
      />
      <path
        d="M18.2222 17C19.6167 18.9885 20.2838 20.0475 19.8865 20.8999C19.8466 20.9854 19.7999 21.0679 19.7469 21.1467C19.1724 22 17.6875 22 14.7178 22H9.28223C6.31251 22 4.82765 22 4.25311 21.1467C4.20005 21.0679 4.15339 20.9854 4.11355 20.8999C3.71619 20.0475 4.38326 18.9885 5.77778 17"
        stroke="currentColor"
        strokeWidth="1.5"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
      <path
        d="M13.2574 17.4936C12.9201 17.8184 12.4693 18 12.0002 18C11.531 18 11.0802 17.8184 10.7429 17.4936C7.6543 14.5008 3.51519 11.1575 5.53371 6.30373C6.6251 3.67932 9.24494 2 12.0002 2C14.7554 2 17.3752 3.67933 18.4666 6.30373C20.4826 11.1514 16.3536 14.5111 13.2574 17.4936Z"
        stroke="currentColor"
        strokeWidth="1.5"
      />
    </svg>
  );
}

function TelephoneIcon() {
  return (
    <svg
      width="24"
      height="24"
      viewBox="0 0 24 24"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      className="w-[24px] h-[24px] shrink-0 text-[#F57313]"
      aria-hidden="true"
    >
      <path
        d="M3.77762 11.9424C2.8296 10.2893 2.37185 8.93948 2.09584 7.57121C1.68762 5.54758 2.62181 3.57081 4.16938 2.30947C4.82345 1.77638 5.57323 1.95852 5.96 2.6524L6.83318 4.21891C7.52529 5.46057 7.87134 6.08139 7.8027 6.73959C7.73407 7.39779 7.26737 7.93386 6.33397 9.00601L3.77762 11.9424ZM3.77762 11.9424C5.69651 15.2883 8.70784 18.3013 12.0576 20.2224M12.0576 20.2224C13.7107 21.1704 15.0605 21.6282 16.4288 21.9042C18.4524 22.3124 20.4292 21.3782 21.6905 19.8306C22.2236 19.1766 22.0415 18.4268 21.3476 18.04L19.7811 17.1668C18.5394 16.4747 17.9186 16.1287 17.2604 16.1973C16.6022 16.2659 16.0661 16.7326 14.994 17.666L12.0576 20.2224Z"
        stroke="currentColor"
        strokeWidth="1.5"
        strokeLinejoin="round"
      />
      <path
        d="M14 6.83185C15.4232 7.43624 16.5638 8.57677 17.1682 10M14.654 2C18.1912 3.02076 20.9791 5.80852 22 9.34563"
        stroke="currentColor"
        strokeWidth="1.5"
        strokeLinecap="round"
      />
    </svg>
  );
}

function DateTimeIcon() {
  return (
    <svg
      width="24"
      height="24"
      viewBox="0 0 24 24"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      className="w-[24px] h-[24px] shrink-0 text-[#F57313]"
      aria-hidden="true"
    >
      <circle cx="12" cy="12" r="9.5" stroke="currentColor" strokeWidth="1.5" />
      <path
        d="M12 7.5V12L15 13.5"
        stroke="currentColor"
        strokeWidth="1.5"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function MailAtIcon() {
  return (
    <svg
      width="24"
      height="24"
      viewBox="0 0 24 24"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      className="w-[24px] h-[24px] shrink-0 text-[#F57313]"
      aria-hidden="true"
    >
      <path
        d="M16 12C16 14.2091 14.2091 16 12 16C9.79086 16 8 14.2091 8 12C8 9.79086 9.79086 8 12 8C14.2091 8 16 9.79086 16 12ZM16 12V13.5C16 14.8807 17.1193 16 18.5 16C19.8807 16 21 14.8807 21 13.5V12C21 7.02944 16.9706 3 12 3C7.02944 3 3 7.02944 3 12C3 16.9706 7.02944 21 12 21C14.25 21 16.3069 20.1743 17.8842 18.809"
        stroke="currentColor"
        strokeWidth="1.5"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

/**
 * Pixel-perfect Contact Us page matching Figma:
 * - Desktop: 780:6093 (1340px Orange Hero + 983px split: 360px Contact Info | 1px divider | 523px Form)
 * - Mobile: 1115:11220 (Stacked: Orange Hero -> Contact Info -> Form)
 */
export default function ContactPageView() {
  const { data: currentUser } = useCurrentUser();
  const { data: remoteInfo } = useContactInfo();
  const { data: neshanConfig } = useNeshanConfig();
  const submitMessage = useSubmitContactMessage();

  const storeLoc = neshanConfig?.storeLocation || {
    ...DEFAULT_NESHAN_CENTER,
    label: "فروشگاه تخصصی دای‌تک",
    address: DEFAULT_CONTACT_INFO.officeAddress,
  };

  const info = {
    ...DEFAULT_CONTACT_INFO,
    ...(remoteInfo || {}),
  };

  const [form, setForm] = useState({
    fullName: "",
    phone: "",
    email: "",
    subject: "",
    message: "",
  });
  const [errorMsg, setErrorMsg] = useState("");
  const [submittedTicket, setSubmittedTicket] = useState(null);

  useEffect(() => {
    if (!currentUser) return;
    const derivedName =
      currentUser.fullName ||
      `${currentUser.firstName || ""} ${currentUser.lastName || ""}`.trim();
    setForm((prev) => ({
      ...prev,
      fullName: prev.fullName || derivedName,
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

    const fullName = form.fullName.trim();
    const phone = form.phone.trim();
    const email = form.email.trim();
    const subject = form.subject.trim();
    const message = form.message.trim();

    if (fullName.length < 2) {
      setErrorMsg("لطفاً نام و نام خانوادگی خود را وارد کنید.");
      return;
    }
    if (!phone) {
      setErrorMsg("لطفاً شماره همراه خود را وارد کنید.");
      return;
    }
    if (subject.length < 2) {
      setErrorMsg("لطفاً موضوع پیام را وارد کنید.");
      return;
    }
    if (message.length < 5) {
      setErrorMsg("لطفاً متن پیام خود را کامل‌تر وارد کنید.");
      return;
    }

    try {
      const res = await submitMessage.mutateAsync({
        fullName,
        phone,
        email,
        subject,
        message,
      });
      setSubmittedTicket(res?.ticket || { trackingCode: "ثبت شد" });
      setForm((prev) => ({ ...prev, subject: "", message: "" }));
    } catch (err) {
      setErrorMsg(
        err?.response?.data?.message ||
          "خطا در ارسال پیام. لطفاً اطلاعات را بررسی و مجدداً تلاش کنید."
      );
    }
  };

  const inputClass =
    "w-full h-[50px] rounded-[10px] bg-[#F1F1FB] border border-transparent focus:bg-white focus:border-[#F57313] px-[14px] text-[13px] font-[400] text-[#292A33] placeholder:text-[#9CA0B3] focus:outline-none transition-colors";
  const labelClass = "block text-[13px] font-[400] text-[#292A33] text-right";

  return (
    <main className="w-full max-w-[1340px] mx-auto px-[16px] lg:px-0 pt-[20px] lg:pt-[40px] pb-[56px] lg:pb-[70px] flex flex-col items-center gap-[20px] lg:gap-[40px] yekanImp">
      {/* Orange Rounded Hero Banner — Figma 780:6098 (1340x274) */}
      <header className="w-full rounded-[20px] bg-[#F57313] px-[20px] py-[40px] lg:px-[40px] lg:py-[50px] flex flex-col items-center justify-center gap-[20px] text-center">
        <h1 className="font-[600] text-[24px] lg:text-[36px] text-white text-center leading-[1.35] max-w-[660px] whitespace-pre-line">
          {info.heroTitle}
        </h1>
        {info.heroSubtitle && (
          <p className="font-[400] text-[13px] text-white text-center leading-[30px] max-w-[800px] whitespace-pre-line">
            {info.heroSubtitle}
          </p>
        )}
      </header>

      {/* Main 983px Split Container — Figma 780:6343 (Desktop RTL: Right 360px Info | Divider | Left 523px Form) */}
      <div className="w-full max-w-[983px] mx-auto flex flex-col lg:flex-row items-stretch gap-[40px] lg:gap-0">
        {/* RIGHT COLUMN (Desktop 360px) / TOP (Mobile): Contact Information — Figma 780:6371 */}
        <section
          aria-label="اطلاعات تماس با ما"
          className="w-full lg:w-[360px] shrink-0 flex flex-col gap-[20px] text-right"
        >
          <h2 className="text-[16px] font-[600] text-[#292A33] leading-[21px]">
            {info.sectionTitle}
          </h2>

          <p className="text-[13px] font-[400] text-[#6F7285] leading-[30px]">
            {info.introText}
          </p>

          {/* 4 Divided Contact Info Rows — Figma 780:6374 */}
          <div className="flex flex-col divide-y divide-[#E6E7EF] w-full">
            {/* 1. دفتر اداری */}
            <div className="pb-[14px] flex items-start gap-[14px]">
              <LocationIcon />
              <div className="flex flex-col gap-[8px] flex-1 min-w-0">
                <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                  دفتر اداری
                </span>
                <p className="text-[13px] font-[400] text-[#292A33] leading-[30px]">
                  {info.officeAddress}
                </p>
              </div>
            </div>

            {/* 2. شماره تماس */}
            <div className="py-[14px] flex items-start gap-[14px]">
              <TelephoneIcon />
              <div className="flex flex-col gap-[8px] flex-1 min-w-0">
                <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                  شماره تماس
                </span>
                <div className="flex flex-wrap items-center gap-[12px] text-[13px] font-[400] text-[#292A33] faNum">
                  <a
                    href={toTelHref(info.primaryPhone)}
                    dir="ltr"
                    className="hover:text-[#F57313] transition-colors"
                  >
                    {info.primaryPhone}
                  </a>
                  {info.secondaryPhone && (
                    <>
                      <span
                        className="w-[1px] h-[12px] bg-[#E6E7EF] shrink-0"
                        aria-hidden="true"
                      />
                      <a
                        href={toTelHref(info.secondaryPhone)}
                        dir="ltr"
                        className="hover:text-[#F57313] transition-colors"
                      >
                        {info.secondaryPhone}
                      </a>
                    </>
                  )}
                </div>
              </div>
            </div>

            {/* 3. ساعات پاسخ‌گویی */}
            <div className="py-[14px] flex items-start gap-[14px]">
              <DateTimeIcon />
              <div className="flex flex-col gap-[8px] flex-1 min-w-0">
                <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                  ساعات پاسخ‌گویی
                </span>
                <p className="text-[13px] font-[400] text-[#292A33] leading-[20px] faNum">
                  {info.workingHours}
                </p>
              </div>
            </div>

            {/* 4. ایمیل */}
            <div className="pt-[14px] flex items-start gap-[14px]">
              <MailAtIcon />
              <div className="flex flex-col gap-[8px] flex-1 min-w-0">
                <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                  ایمیل
                </span>
                <a
                  href={`mailto:${info.email}`}
                  dir="ltr"
                  className="text-[13px] font-[400] text-[#292A33] hover:text-[#F57313] transition-colors w-fit"
                >
                  {info.email}
                </a>
              </div>
            </div>
          </div>
        </section>

        {/* CENTER VERTICAL HAIRLINE DIVIDER — Figma 780:6370 (50px margin on each side) */}
        <div
          className="hidden lg:block w-[1px] bg-[#E6E7EF] mx-[50px] shrink-0"
          aria-hidden="true"
        />

        {/* LEFT COLUMN (Desktop 523px) / BOTTOM (Mobile): Message Form — Figma 780:6344 */}
        <section
          aria-label="فرم ارسال پیام"
          className="w-full lg:w-[523px] shrink-0 flex flex-col gap-[20px]"
        >
          <h2 className="text-[16px] font-[600] text-[#292A33] leading-[21px] text-right">
            {info.formTitle}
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
                <span>پیام شما با موفقیت ثبت شد!</span>
              </div>
              <p className="text-[12px] text-[#292A33] leading-[22px]">
                کارشناسان دای‌تک در کوتاه‌ترین زمان پیام شما را بررسی و پاسخ خواهند داد.
                {submittedTicket.trackingCode && (
                  <>
                    {" "}
                    کد پیگیری پیام:{" "}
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

          <form onSubmit={handleSubmit} className="flex flex-col gap-[20px] w-full">
            {/* Row 1: نام و نام خانوادگی (Right) + شماره همراه (Left) — Figma 780:6346 */}
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-[20px]">
              <div className="flex flex-col gap-[12px]">
                <label htmlFor="contact-fullName" className={labelClass}>
                  نام و نام خانوادگی
                </label>
                <input
                  id="contact-fullName"
                  name="fullName"
                  type="text"
                  value={form.fullName}
                  onChange={setField("fullName")}
                  placeholder="نام و نام خانوادگی خود را وارد کنید"
                  className={inputClass}
                />
              </div>

              <div className="flex flex-col gap-[12px]">
                <label htmlFor="contact-phone" className={labelClass}>
                  شماره همراه
                </label>
                <input
                  id="contact-phone"
                  name="phone"
                  type="tel"
                  value={form.phone}
                  onChange={setField("phone")}
                  placeholder="۰۹۱۲۳۴۵۶۷۸۹"
                  className={`${inputClass} faNum`}
                />
              </div>
            </div>

            {/* Row 2: ایمیل (Right) + موضوع پیام (Left) — Figma 780:6355 */}
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-[20px]">
              <div className="flex flex-col gap-[12px]">
                <label htmlFor="contact-email" className={labelClass}>
                  ایمیل
                </label>
                <input
                  id="contact-email"
                  name="email"
                  type="email"
                  dir="ltr"
                  value={form.email}
                  onChange={setField("email")}
                  placeholder="example@email.com"
                  className={`${inputClass} text-left`}
                />
              </div>

              <div className="flex flex-col gap-[12px]">
                <label htmlFor="contact-subject" className={labelClass}>
                  موضوع پیام
                </label>
                <input
                  id="contact-subject"
                  name="subject"
                  type="text"
                  value={form.subject}
                  onChange={setField("subject")}
                  placeholder="موضوع پیام خود را بنویسید"
                  className={inputClass}
                />
              </div>
            </div>

            {/* Row 3: متن پیام — Figma 780:6364 (178px height on desktop, 163px on mobile) */}
            <div className="flex flex-col gap-[10px]">
              <label htmlFor="contact-message" className={labelClass}>
                متن پیام
              </label>
              <textarea
                id="contact-message"
                name="message"
                rows={5}
                value={form.message}
                onChange={setField("message")}
                placeholder="متن پیام خود را اینجا بنویسید..."
                className="w-full h-[163px] lg:h-[178px] rounded-[10px] bg-[#F1F1FB] border border-transparent focus:bg-white focus:border-[#F57313] p-[16px] text-[13px] font-[400] text-[#292A33] placeholder:text-[#9CA0B3] leading-[26px] focus:outline-none transition-colors resize-none"
              />
            </div>

            {/* Submit Button — Figma 780:6368 (523x50px, rounded-[10px], #F57313) */}
            <button
              type="submit"
              disabled={submitMessage.isPending}
              className="w-full h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] active:scale-[0.99] disabled:opacity-60 text-white text-[13px] font-[600] flex items-center justify-center transition-all cursor-pointer"
            >
              {submitMessage.isPending ? "در حال ارسال پیام..." : "ارسال پیام"}
            </button>
          </form>
        </section>
      </div>

      {/* Interactive DaiTech Office Location on Neshan Maps Platform */}
      <section
        aria-label="موقعیت دفتر دای‌تک روی نقشه نشان"
        className="w-full max-w-[983px] mx-auto bg-white border border-[#E6E7EF] rounded-[20px] p-[18px] lg:p-[24px] flex flex-col gap-[16px]"
      >
        <div className="flex flex-wrap items-center justify-between gap-[12px]">
          <div className="flex items-center gap-[10px] text-right">
            <span className="w-[38px] h-[38px] rounded-[12px] bg-[#FFF3EB] flex items-center justify-center shrink-0">
              <LocationIcon />
            </span>
            <div className="flex flex-col gap-[2px]">
              <h2 className="text-[15px] lg:text-[16px] font-[600] text-[#292A33]">
                موقعیت دفتر دای‌تک روی نقشه نشان
              </h2>
              <p className="text-[12px] text-[#6F7285] leading-[22px]">
                {info.officeAddress || storeLoc.address}
              </p>
            </div>
          </div>

          <a
            href={getNeshanNavigationUrl(storeLoc.lat, storeLoc.lng)}
            target="_blank"
            rel="noopener noreferrer"
            className="h-[38px] px-[16px] rounded-[10px] bg-[#FFF3EB] hover:bg-[#ffe5d2] text-[#F57313] text-[12px] font-[500] inline-flex items-center gap-[6px] transition-colors"
          >
            <span>مسیریابی با نشان</span>
          </a>
        </div>

        <div className="w-full h-[300px] lg:h-[360px] rounded-[16px] overflow-hidden">
          <NeshanMap
            mode="view"
            position={{ lat: storeLoc.lat, lng: storeLoc.lng }}
            markerTitle={storeLoc.label || "فروشگاه تخصصی دای‌تک"}
            markerAddress={info.officeAddress || storeLoc.address}
            showNeshanNavButton
            className="w-full h-full min-h-[300px]"
          />
        </div>
      </section>
    </main>
  );
}
