"use client";

import React, { useState } from "react";
import NeshanMap from "../map/NeshanMap";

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
  latitude: null,
  longitude: null,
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
  const [mapOpen, setMapOpen] = useState(false);
  const [lastPickedAddr, setLastPickedAddr] = useState("");
  const isShippingMode = mode === "shipping";
  const isLegal = !isShippingMode && form.buyerType === "legal";

  const hasCoords = Boolean(form.latitude && form.longitude);

  const handleNeshanLocationChange = (loc) => {
    if (!loc?.lat || !loc?.lng) return;
    if (loc.formattedAddress) setLastPickedAddr(loc.formattedAddress);
    onChange({
      ...form,
      latitude: loc.lat,
      longitude: loc.lng,
      province: loc.province || form.province,
      city: loc.city || form.city,
      address1:
        !form.address1?.trim() && loc.formattedAddress
          ? loc.formattedAddress
          : form.address1,
    });
  };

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
            ? "مشخصات گیرنده"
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

      {/* Address Location Details + Interactive Neshan Map Picker */}
      <div className="space-y-3 pt-2 border-t border-[#E6E7EF]">
        <div className="flex flex-wrap items-center justify-between gap-2">
          <p className="text-[12px] font-[600] text-[#6F7285]">جزئیات نشانی و موقعیت روی نقشه نشان</p>
          <button
            type="button"
            onClick={() => setMapOpen((prev) => !prev)}
            className="inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-[#FFF3EB] hover:bg-[#ffe5d2] text-[#F57313] text-[11px] font-[500] transition-colors cursor-pointer"
          >
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" aria-hidden="true">
              <path
                d="M12 21C12 21 18.5 15.6 18.5 10.2C18.5 6.61 15.59 3.7 12 3.7C8.41 3.7 5.5 6.61 5.5 10.2C5.5 15.6 12 21 12 21Z"
                stroke="currentColor"
                strokeWidth="1.8"
                strokeLinejoin="round"
              />
              <circle cx="12" cy="10.2" r="2.2" fill="currentColor" />
            </svg>
            <span>
              {mapOpen
                ? "بستن نقشه نشان"
                : hasCoords
                ? "ویرایش موقعیت روی نقشه نشان"
                : "انتخاب موقعیت روی نقشه نشان"}
            </span>
          </button>
        </div>

        {mapOpen && (
          <div className="space-y-2">
            <div className="w-full h-[290px] rounded-[14px] overflow-hidden">
              <NeshanMap
                mode="picker"
                position={
                  hasCoords
                    ? { lat: Number(form.latitude), lng: Number(form.longitude) }
                    : undefined
                }
                showSearch
                showMyLocation
                showAddressBar
                onLocationChange={handleNeshanLocationChange}
                className="w-full h-full min-h-[290px]"
              />
            </div>
            {lastPickedAddr && (
              <div className="flex items-center justify-between gap-2 bg-white border border-[#E6E7EF] rounded-[10px] px-3 py-2 text-[11px]">
                <span className="text-[#6F7285] truncate">
                  نشانی پیشنهادی نشان: <strong className="text-[#292A33] font-[500]">{lastPickedAddr}</strong>
                </span>
                <button
                  type="button"
                  onClick={() => onChange({ ...form, address1: lastPickedAddr })}
                  className="text-[#F57313] font-[500] shrink-0 hover:underline cursor-pointer"
                >
                  اعمال در نشانی
                </button>
              </div>
            )}
          </div>
        )}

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
