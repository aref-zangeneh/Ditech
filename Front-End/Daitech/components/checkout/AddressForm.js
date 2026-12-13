"use client";

import React from "react";

export const EMPTY_ADDRESS_FORM = {
  buyerType: "individual", // "individual" (حقیقی) | "legal" (حقوقی)
  firstName: "",
  lastName: "",
  nationalCode: "",
  phoneNumber: "",
  landlinePhone: "",
  company: "",
  economicCode: "",
  companyNationalId: "",
  registrationNumber: "",
  province: "تهران",
  city: "تهران",
  address1: "",
  plaque: "",
  unit: "",
  zipPostalCode: "",
};

export function validateAddressForm(form) {
  if (!form.firstName?.trim() || !form.phoneNumber?.trim() || !form.address1?.trim()) {
    return "نام، شماره موبایل و نشانی کامل پستی الزامی است.";
  }
  if (form.buyerType === "legal" && !form.company?.trim()) {
    return "برای خریدار حقوقی، وارد کردن نام شرکت یا سازمان الزامی است.";
  }
  return "";
}

export function AddressBuyerBadge({ addr }) {
  const isLegal = addr?.buyerType === "legal" || Boolean(addr?.company);
  return (
    <span
      className={`inline-flex items-center px-2 py-0.5 rounded-full text-[10px] font-[500] ${
        isLegal
          ? "bg-[#FFF3EB] text-[#F57313] border border-[#F57313]/30"
          : "bg-[#F1F1FB] text-[#6F7285]"
      }`}
    >
      {isLegal ? "خریدار حقوقی" : "خریدار حقیقی"}
    </span>
  );
}

export function AddressLegalDetails({ addr, className = "" }) {
  const isLegal = addr?.buyerType === "legal" || Boolean(addr?.company);
  if (!isLegal && !addr?.nationalCode) return null;

  return (
    <div className={`flex flex-wrap items-center gap-x-3 gap-y-1 text-[11px] text-[#6F7285] faNum ${className}`}>
      {isLegal && addr?.company && (
        <span>
          شرکت: <strong className="text-[#292A33] font-[500]">{addr.company}</strong>
        </span>
      )}
      {isLegal && addr?.economicCode && <span>کد اقتصادی: {addr.economicCode}</span>}
      {isLegal && addr?.companyNationalId && <span>شناسه ملی: {addr.companyNationalId}</span>}
      {isLegal && addr?.registrationNumber && <span>شماره ثبت: {addr.registrationNumber}</span>}
      {!isLegal && addr?.nationalCode && <span>کد ملی: {addr.nationalCode}</span>}
      {addr?.landlinePhone && <span>تلفن ثابت: {addr.landlinePhone}</span>}
    </div>
  );
}

export default function AddressForm({
  value,
  onChange,
  onSubmit,
  isPending = false,
  error = "",
  title = "ثبت اطلاعات گیرنده و نشانی تحویل",
  submitLabel = "ثبت آدرس",
  compact = false,
  mode = "shipping", // "shipping" (Ship To / گیرنده) | "billing" (Bill To)
}) {
  const form = { ...EMPTY_ADDRESS_FORM, ...value };
  const isShippingMode = mode === "shipping";
  const isLegal = !isShippingMode && form.buyerType === "legal";

  const setField = (field) => (e) => {
    onChange({ ...form, [field]: e.target.value });
  };

  const inputClass = `${
    compact ? "h-[40px] text-[12px]" : "h-[42px] text-[13px]"
  } w-full rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[#292A33] placeholder:text-[#9CA0B3] focus:outline-none focus:border-[#F57313] transition-colors`;

  const labelClass = "block text-[12px] font-[500] text-[#292A33] mb-1.5";

  return (
    <form
      onSubmit={onSubmit}
      className={`bg-[#F9F9FD] border border-[#E6E7EF] rounded-[14px] ${
        compact ? "p-4 space-y-3.5" : "p-5 space-y-4"
      } yekanImp`}
    >
      {/* Header — Ship-To (Recipient) is decoupled from Buyer Bill-To legal/individual identity */}
      <div className="flex flex-wrap items-center justify-between gap-3 pb-3 border-b border-[#E6E7EF]">
        <p className="text-[13px] font-[600] text-[#292A33]">{title}</p>

        {!isShippingMode && (
          <div
            className="inline-flex items-center gap-1.5 bg-[#F1F1FB] p-1 rounded-[12px]"
            role="radiogroup"
            aria-label="نوع خریدار"
          >
            <button
              type="button"
              role="radio"
              aria-checked={!isLegal}
              onClick={() => onChange({ ...form, buyerType: "individual" })}
              className={`px-3.5 py-1.5 rounded-[9px] text-[12px] font-[500] transition-all cursor-pointer ${
                !isLegal
                  ? "bg-[#F57313] text-white shadow-xs"
                  : "text-[#6F7285] hover:text-[#292A33]"
              }`}
            >
              خریدار حقیقی
            </button>
            <button
              type="button"
              role="radio"
              aria-checked={isLegal}
              onClick={() => onChange({ ...form, buyerType: "legal" })}
              className={`px-3.5 py-1.5 rounded-[9px] text-[12px] font-[500] transition-all cursor-pointer ${
                isLegal
                  ? "bg-[#F57313] text-white shadow-xs"
                  : "text-[#6F7285] hover:text-[#292A33]"
              }`}
            >
              خریدار حقوقی
            </button>
          </div>
        )}
      </div>

      {error && (
        <div className="bg-red-50 border border-red-200 text-red-600 text-[12px] rounded-[10px] px-3 py-2">
          {error}
        </div>
      )}

      {/* Recipient / Buyer Identity Fields */}
      <div className="space-y-3">
        <p className="text-[12px] font-[600] text-[#6F7285]">
          {isShippingMode
            ? "مشخصات تحویل‌گیرنده مرسوله (Ship To)"
            : isLegal
            ? "اطلاعات خریدار حقوقی (سازمان / شرکت)"
            : "اطلاعات خریدار حقیقی"}
        </p>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
          <div>
            <label className={labelClass}>
              {isShippingMode
                ? "نام تحویل‌گیرنده *"
                : isLegal
                ? "نام نماینده / تحویل‌گیرنده *"
                : "نام *"}
            </label>
            <input
              type="text"
              value={form.firstName}
              onChange={setField("firstName")}
              placeholder="مثال: امیرحسین"
              className={inputClass}
            />
          </div>

          <div>
            <label className={labelClass}>
              {isShippingMode ? "نام خانوادگی تحویل‌گیرنده" : "نام خانوادگی"}
            </label>
            <input
              type="text"
              value={form.lastName}
              onChange={setField("lastName")}
              placeholder="مثال: صفری"
              className={inputClass}
            />
          </div>

          {isLegal && (
            <>
              <div>
                <label className={labelClass}>نام شرکت / سازمان *</label>
                <input
                  type="text"
                  value={form.company}
                  onChange={setField("company")}
                  placeholder="مثال: شرکت دای‌تک"
                  className={inputClass}
                />
              </div>

              <div>
                <label className={labelClass}>کد اقتصادی</label>
                <input
                  type="text"
                  value={form.economicCode}
                  onChange={setField("economicCode")}
                  placeholder="مثال: ۴۱۱۱۲۳۴۵۶۷۸۹"
                  className={`${inputClass} faNum`}
                />
              </div>

              <div>
                <label className={labelClass}>شناسه ملی شرکت</label>
                <input
                  type="text"
                  value={form.companyNationalId}
                  onChange={setField("companyNationalId")}
                  placeholder="شناسه ملی ۱۱ رقمی"
                  className={`${inputClass} faNum`}
                />
              </div>

              <div>
                <label className={labelClass}>شماره ثبت</label>
                <input
                  type="text"
                  value={form.registrationNumber}
                  onChange={setField("registrationNumber")}
                  placeholder="مثال: ۳۵۵۶۵۷"
                  className={`${inputClass} faNum`}
                />
              </div>
            </>
          )}

          <div>
            <label className={labelClass}>شماره موبایل *</label>
            <input
              type="tel"
              value={form.phoneNumber}
              onChange={setField("phoneNumber")}
              placeholder="۰۹۱۲۳۴۵۶۷۸۹"
              className={`${inputClass} faNum`}
            />
          </div>

          <div>
            <label className={labelClass}>
              {isLegal ? "تلفن ثابت شرکت" : "کد ملی"}
            </label>
            {isLegal ? (
              <input
                type="tel"
                value={form.landlinePhone}
                onChange={setField("landlinePhone")}
                placeholder="۰۲۱-۹۱۳۱۴۰۱۴"
                className={`${inputClass} faNum`}
              />
            ) : (
              <input
                type="text"
                value={form.nationalCode}
                onChange={setField("nationalCode")}
                placeholder="کد ملی ۱۰ رقمی"
                className={`${inputClass} faNum`}
              />
            )}
          </div>
        </div>
      </div>

      {/* Address Location Details */}
      <div className="space-y-3 pt-2 border-t border-[#E6E7EF]">
        <p className="text-[12px] font-[600] text-[#6F7285]">جزئیات نشانی</p>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
          <div>
            <label className={labelClass}>استان</label>
            <input
              type="text"
              value={form.province}
              onChange={setField("province")}
              placeholder="تهران"
              className={inputClass}
            />
          </div>
          <div>
            <label className={labelClass}>شهر</label>
            <input
              type="text"
              value={form.city}
              onChange={setField("city")}
              placeholder="تهران"
              className={inputClass}
            />
          </div>
        </div>

        <div>
          <label className={labelClass}>نشانی کامل پستی *</label>
          <textarea
            rows={2}
            value={form.address1}
            onChange={setField("address1")}
            placeholder="خیابان، کوچه، ساختمان..."
            className="w-full rounded-[10px] border border-[#E6E7EF] bg-white p-3 text-[13px] text-[#292A33] placeholder:text-[#9CA0B3] focus:outline-none focus:border-[#F57313] transition-colors"
          />
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
          <div>
            <label className={labelClass}>پلاک</label>
            <input
              type="text"
              value={form.plaque}
              onChange={setField("plaque")}
              placeholder="پلاک"
              className={`${inputClass} faNum`}
            />
          </div>
          <div>
            <label className={labelClass}>واحد</label>
            <input
              type="text"
              value={form.unit}
              onChange={setField("unit")}
              placeholder="واحد"
              className={`${inputClass} faNum`}
            />
          </div>
          <div>
            <label className={labelClass}>کد پستی (۱۰ رقمی)</label>
            <input
              type="text"
              value={form.zipPostalCode}
              onChange={setField("zipPostalCode")}
              placeholder="کد پستی"
              className={`${inputClass} faNum`}
            />
          </div>
        </div>
      </div>

      <div className="flex justify-end pt-1">
        <button
          type="submit"
          disabled={isPending}
          className="px-6 py-2.5 rounded-[10px] bg-[#F57313] hover:bg-[#e0650a] disabled:opacity-60 text-white text-[13px] font-[500] transition-colors cursor-pointer"
        >
          {isPending ? "در حال ذخیره..." : submitLabel}
        </button>
      </div>
    </form>
  );
}
