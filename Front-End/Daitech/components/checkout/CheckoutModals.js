"use client";

import React, { useEffect, useRef, useState } from "react";
import NeshanMap from "../map/NeshanMap";
import { formatPrice } from "@/lib/formatPrice";
import {
  IRAN_PROVINCES,
  IRAN_CITIES_BY_PROVINCE,
  DEMO_GIFT_CARDS,
  toPersianDigits,
} from "./checkoutDemoData";

function ModalBackdrop({ open, onClose, maxWidth = "max-w-[700px]", children, label }) {
  useEffect(() => {
    if (!open) return;
    const onKey = (e) => {
      if (e.key === "Escape") onClose?.();
    };
    window.addEventListener("keydown", onKey);
    return () => window.removeEventListener("keydown", onKey);
  }, [open, onClose]);

  if (!open) return null;

  return (
    <div
      role="dialog"
      aria-modal="true"
      aria-label={label}
      onClick={onClose}
      className="fixed inset-0 z-50 bg-black/30 flex items-center justify-center p-4 overflow-y-auto yekanImp"
    >
      <div
        onClick={(e) => e.stopPropagation()}
        className={`bg-white border border-[#E6E7EF] rounded-[20px] p-[22px] sm:p-[30px] w-full ${maxWidth} max-h-[90vh] overflow-y-auto flex flex-col gap-[24px] shadow-xl`}
      >
        {children}
      </div>
    </div>
  );
}

function SelectChevron() {
  return (
    <svg
      width="16"
      height="16"
      viewBox="0 0 24 24"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      className="pointer-events-none absolute left-[12px] top-1/2 -translate-y-1/2 text-[#6F7285]"
      aria-hidden="true"
    >
      <path
        d="M6 9L12 15L18 9"
        stroke="currentColor"
        strokeWidth="1.7"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function ModalHeader({ title, onClose, leftAction }) {
  return (
    <div className="flex items-center justify-between gap-3 w-full">
      <div className="flex items-center gap-[12px] sm:gap-[18px]">
        <button
          type="button"
          onClick={onClose}
          aria-label="بستن"
          className="w-[24px] h-[24px] shrink-0 flex items-center justify-center cursor-pointer hover:opacity-80 transition-opacity"
        >
          <img
            src="/images/checkout/close-square.svg"
            alt=""
            width={24}
            height={24}
            className="w-[24px] h-[24px]"
          />
        </button>
        <h2 className="text-[16px] sm:text-[18px] font-[600] text-[#292A33]">
          {title}
        </h2>
      </div>
      {leftAction || null}
    </div>
  );
}

/**
 * Modal 1: اطلاعات خریدار — Figma 775:5518 (Individual or Legal Bill-To Identity)
 */
export function BuyerInfoModal({
  open,
  mode = "legal", // "individual" | "legal"
  initialData = {},
  isSaving = false,
  onClose,
  onSave,
}) {
  const [form, setForm] = useState({});
  const [error, setError] = useState("");

  useEffect(() => {
    if (!open) return;
    setError("");
    setForm({
      firstName: initialData.firstName || "",
      lastName: initialData.lastName || "",
      nationalCode: initialData.nationalCode || "",
      phone: initialData.phone || "",
      email: initialData.email || "",
      gender: initialData.gender || "مرد",
      birthDate: initialData.birthDate || "",
      ibanNumber: initialData.ibanNumber || "",
      company: initialData.company || "",
      economicCode: initialData.economicCode || "",
      companyNationalId: initialData.companyNationalId || "",
      registrationNumber: initialData.registrationNumber || "",
      landlinePhone: initialData.landlinePhone || "",
      legalProvince: initialData.legalProvince || "تهران",
      legalCity: initialData.legalCity || "تهران",
      legalAddress: initialData.legalAddress || "",
      legalZipPostalCode: initialData.legalZipPostalCode || "",
    });
  }, [open, initialData, mode]);

  const setField = (k) => (e) => setForm((p) => ({ ...p, [k]: e.target.value }));

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError("");
    if (mode === "legal") {
      if (!form.company?.trim()) {
        setError("لطفاً نام شرکت یا سازمان را وارد کنید.");
        return;
      }
      if (!form.economicCode?.trim() && !form.companyNationalId?.trim()) {
        setError("برای صدور فاکتور رسمی حقوقی، وارد کردن کد اقتصادی یا شناسه ملی شرکت الزامی است.");
        return;
      }
    } else {
      if (!form.firstName?.trim() || !form.lastName?.trim()) {
        setError("لطفاً نام و نام خانوادگی خریدار را وارد کنید.");
        return;
      }
    }
    try {
      await onSave?.(mode, form);
    } catch (err) {
      setError(err?.response?.data?.message || err?.message || "خطا در ذخیره اطلاعات خریدار.");
    }
  };

  const inputCls =
    "w-full h-[44px] rounded-[10px] bg-[#F1F1FB] border border-transparent focus:bg-white focus:border-[#E6E7EF] px-[12px] text-[13px] text-[#292A33] placeholder:text-[#9CA0B3] focus:outline-none transition-colors";
  const labelCls = "block text-[13px] font-[400] text-[#292A33] text-right";

  return (
    <ModalBackdrop open={open} onClose={onClose} label="اطلاعات خریدار">
      <ModalHeader title="اطلاعات خریدار" onClose={onClose} />

      <form onSubmit={handleSubmit} className="flex flex-col gap-[20px] w-full">
        <p className="text-[16px] font-[400] text-[#292A33] leading-[32px]">
          {mode === "legal" ? "خریدار حقوقی" : "خریدار حقیقی"}
        </p>

        {error && (
          <div className="bg-red-50 border border-red-200 text-red-600 rounded-[10px] px-3.5 py-2.5 text-[12px]">
            {error}
          </div>
        )}

        {mode === "legal" ? (
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-x-[24px] gap-y-[20px]">
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>نام</label>
              <input
                type="text"
                value={form.firstName || ""}
                onChange={setField("firstName")}
                placeholder="علی"
                className={inputCls}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>نام خانوادگی</label>
              <input
                type="text"
                value={form.lastName || ""}
                onChange={setField("lastName")}
                placeholder="رضایی"
                className={inputCls}
              />
            </div>

            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>نام شرکت</label>
              <input
                type="text"
                value={form.company || ""}
                onChange={setField("company")}
                placeholder="شرکت دای‌تک"
                className={inputCls}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>کد اقتصادی</label>
              <input
                type="text"
                value={form.economicCode || ""}
                onChange={setField("economicCode")}
                placeholder="۴۱۱۱۲۳۴۵۶۷۸۹"
                className={`${inputCls} faNum`}
              />
            </div>

            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>شناسه ملی شرکت (۱۱ رقمی)</label>
              <input
                type="text"
                value={form.companyNationalId || ""}
                onChange={setField("companyNationalId")}
                placeholder="۱۴۰۰۹۸۷۶۵۴۳"
                className={`${inputCls} faNum`}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>شماره ثبت</label>
              <input
                type="text"
                value={form.registrationNumber || ""}
                onChange={setField("registrationNumber")}
                placeholder="۵۱۲۳۴۰"
                className={`${inputCls} faNum`}
              />
            </div>

            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>شماره تلفن</label>
              <input
                type="tel"
                value={form.phone || ""}
                onChange={setField("phone")}
                placeholder="۰۹۱۲۱۲۳۴۵۶۷"
                className={`${inputCls} faNum`}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>تلفن ثابت شرکت</label>
              <input
                type="tel"
                value={form.landlinePhone || ""}
                onChange={setField("landlinePhone")}
                placeholder="۰۲۱۹۱۳۱۴۰۱۴"
                className={`${inputCls} faNum`}
              />
            </div>

            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>ایمیل</label>
              <input
                type="email"
                dir="ltr"
                value={form.email || ""}
                onChange={setField("email")}
                placeholder="company@example.com"
                className={`${inputCls} text-left`}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>کد پستی شرکت</label>
              <input
                type="text"
                value={form.legalZipPostalCode || ""}
                onChange={setField("legalZipPostalCode")}
                placeholder="۱۴۱۶۷۵۳۹۵۵"
                className={`${inputCls} faNum`}
              />
            </div>
          </div>
        ) : (
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-x-[24px] gap-y-[20px]">
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>نام</label>
              <input
                type="text"
                value={form.firstName || ""}
                onChange={setField("firstName")}
                placeholder="علی"
                className={inputCls}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>نام خانوادگی</label>
              <input
                type="text"
                value={form.lastName || ""}
                onChange={setField("lastName")}
                placeholder="رضایی"
                className={inputCls}
              />
            </div>

            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>شماره تلفن</label>
              <input
                type="tel"
                value={form.phone || ""}
                onChange={setField("phone")}
                placeholder="۰۹۱۲۱۲۳۴۵۶۷"
                className={`${inputCls} faNum`}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>کد ملی</label>
              <input
                type="text"
                value={form.nationalCode || ""}
                onChange={setField("nationalCode")}
                placeholder="۰۰۱۲۳۴۵۶۷۸"
                className={`${inputCls} faNum`}
              />
            </div>

            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>ایمیل</label>
              <input
                type="email"
                dir="ltr"
                value={form.email || ""}
                onChange={setField("email")}
                placeholder="user@example.com"
                className={`${inputCls} text-left`}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>جنسیت</label>
              <div className="relative">
                <select
                  value={form.gender || "مرد"}
                  onChange={setField("gender")}
                  style={{ appearance: "none", WebkitAppearance: "none", MozAppearance: "none", backgroundImage: "none" }}
                  className={`${inputCls} appearance-none bg-none pl-[34px] cursor-pointer`}
                >
                  <option value="مرد">مرد</option>
                  <option value="زن">زن</option>
                </select>
                <SelectChevron />
              </div>
            </div>

            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>شماره شبا</label>
              <input
                type="text"
                dir="ltr"
                value={form.ibanNumber || ""}
                onChange={setField("ibanNumber")}
                placeholder="IR..."
                className={`${inputCls} text-left`}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>تاریخ تولد</label>
              <input
                type="text"
                value={form.birthDate || ""}
                onChange={setField("birthDate")}
                placeholder="۱۵ فروردین ۱۳۷۵"
                className={`${inputCls} faNum`}
              />
            </div>
          </div>
        )}

        <button
          type="submit"
          disabled={isSaving}
          className="w-full h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] disabled:opacity-60 text-white text-[13px] font-[600] flex items-center justify-center transition-colors cursor-pointer mt-1"
        >
          {isSaving ? "در حال ذخیره..." : "ثبت اطلاعات"}
        </button>
      </form>
    </ModalBackdrop>
  );
}

/**
 * Modal 2: انتخاب آدرس — Figma 679:3041 (Ship-To Address Picker)
 */
export function ChooseAddressModal({
  open,
  addresses = [],
  selectedAddressId,
  onClose,
  onSelect,
  onAddNew,
  onEditAddress,
}) {
  return (
    <ModalBackdrop open={open} onClose={onClose} label="انتخاب آدرس">
      <ModalHeader
        title="انتخاب آدرس"
        onClose={onClose}
        leftAction={
          <button
            type="button"
            onClick={onAddNew}
            className="bg-[#FFF3EB] hover:bg-[#ffe7d6] text-[#F57313] h-[36px] px-[12px] py-[6px] rounded-full inline-flex items-center gap-[5px] text-[13px] font-[400] transition-colors cursor-pointer shrink-0"
          >
            <img
              src="/images/checkout/plus-orange.svg"
              alt=""
              width={20}
              height={20}
              className="w-[20px] h-[20px]"
            />
            <span>افزودن آدرس جدید</span>
          </button>
        }
      />

      {addresses.length === 0 ? (
        <div className="py-10 text-center space-y-4">
          <p className="text-[13px] text-[#6F7285]">
            هنوز هیچ آدرس تحویل‌گیرنده‌ای ثبت نکرده‌اید.
          </p>
          <button
            type="button"
            onClick={onAddNew}
            className="inline-flex items-center gap-2 bg-[#F57313] text-white h-[44px] px-6 rounded-[10px] text-[13px] font-[600] cursor-pointer"
          >
            افزودن اولین آدرس
          </button>
        </div>
      ) : (
        <div className="flex flex-col divide-y divide-[#E6E7EF]">
          {addresses.map((addr) => {
            const isSelected = addr.id === selectedAddressId;
            return (
              <div
                key={addr.id}
                onClick={() => {
                  onSelect?.(addr.id);
                  onClose?.();
                }}
                className="py-[20px] first:pt-0 last:pb-0 flex flex-col sm:flex-row items-stretch sm:items-start justify-between gap-[18px] cursor-pointer group"
              >
                {/* Right: Checkbox + Details + Edit Pill */}
                <div className="flex items-start gap-[12px] flex-1 min-w-0">
                  <img
                    src={
                      isSelected
                        ? "/images/checkout/checkbox-checked.svg"
                        : "/images/checkout/checkbox-unchecked.svg"
                    }
                    alt=""
                    width={24}
                    height={24}
                    className="w-[24px] h-[24px] shrink-0 mt-0.5"
                  />

                  <div className="flex flex-col gap-[10px] flex-1 min-w-0 text-right">
                    <div className="flex flex-col gap-[2px]">
                      <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                        گیرنده
                      </span>
                      <span className="text-[13px] font-[400] text-[#292A33]">
                        {addr.receiver || `${addr.firstName || ""} ${addr.lastName || ""}`.trim()}
                      </span>
                    </div>

                    <div className="flex flex-col gap-[2px]">
                      <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                        آدرس پستی
                      </span>
                      <span className="text-[13px] font-[400] text-[#292A33] leading-[22px]">
                        {addr.address1}
                      </span>
                    </div>

                    {addr.zipPostalCode && (
                      <div className="flex flex-col gap-[2px]">
                        <span className="text-[11px] font-[400] text-[#6F7285] leading-[20px]">
                          کد پستی
                        </span>
                        <span className="text-[13px] font-[400] text-[#292A33] faNum">
                          {toPersianDigits(addr.zipPostalCode)}
                        </span>
                      </div>
                    )}

                    <div className="pt-[4px]">
                      <button
                        type="button"
                        onClick={(e) => {
                          e.stopPropagation();
                          onEditAddress?.(addr);
                        }}
                        className="bg-[#FFF3EB] hover:bg-[#ffe7d6] text-[#F57313] h-[36px] px-[12px] py-[6px] rounded-full inline-flex items-center gap-[5px] text-[13px] font-[400] transition-colors cursor-pointer"
                      >
                        <img
                          src="/images/checkout/location-pin.svg"
                          alt=""
                          width={18}
                          height={18}
                          className="w-[18px] h-[18px]"
                        />
                        <span>ویرایش</span>
                      </button>
                    </div>
                  </div>
                </div>

                {/* Left: Neshan Map Thumbnail Box — Figma 190x172px #F1F1FB rounded-[16px] */}
                <NeshanMap
                  mode="thumbnail"
                  address={addr}
                  className="w-full sm:w-[190px] h-[130px] sm:h-[172px]"
                />
              </div>
            );
          })}
        </div>
      )}
    </ModalBackdrop>
  );
}

/**
 * Modal 3b: موقعیت مکانی (نقشه نشان) — Figma 679:3406 (bottom card)
 */
export function LocationPickerModal({ open, initialPosition, onClose, onConfirm }) {
  const [picked, setPicked] = useState(
    initialPosition?.lat && initialPosition?.lng
      ? initialPosition
      : { lat: 35.7097, lng: 51.4046 }
  );

  useEffect(() => {
    if (open && initialPosition?.lat && initialPosition?.lng) {
      setPicked(initialPosition);
    }
  }, [open, initialPosition]);

  return (
    <ModalBackdrop open={open} onClose={onClose} label="موقعیت مکانی روی نقشه نشان">
      <ModalHeader title="انتخاب موقعیت مکانی روی نقشه نشان" onClose={onClose} />

      <div className="w-full h-[360px] sm:h-[420px] rounded-[16px] bg-[#F1F1FB] overflow-hidden relative">
        <NeshanMap
          mode="picker"
          className="w-full h-full min-h-[360px]"
          position={{ lat: picked.lat, lng: picked.lng }}
          showSearch
          showMyLocation
          showAddressBar
          onLocationChange={(loc) => {
            if (loc?.lat && loc?.lng) {
              setPicked((prev) => ({ ...prev, ...loc }));
            }
          }}
        />
      </div>

      <div className="flex flex-wrap items-center justify-between gap-2 text-[12px] text-[#6F7285] faNum">
        <span>مکان مورد نظر را جست‌وجو کنید یا نشانگر را روی نقشه جابه‌جا نمایید.</span>
        <span dir="ltr">
          {toPersianDigits(Number(picked.lat).toFixed(4))},{" "}
          {toPersianDigits(Number(picked.lng).toFixed(4))}
        </span>
      </div>

      <div className="grid grid-cols-2 gap-[16px] w-full">
        <button
          type="button"
          onClick={onClose}
          className="h-[50px] rounded-[10px] border border-[#E6E7EF] bg-white hover:bg-[#F9F9FD] text-[#292A33] text-[13px] font-[500] flex items-center justify-center transition-colors cursor-pointer"
        >
          انصراف
        </button>
        <button
          type="button"
          onClick={() => onConfirm?.(picked)}
          className="h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] text-white text-[13px] font-[600] flex items-center justify-center transition-colors cursor-pointer"
        >
          ثبت موقعیت روی نقشه
        </button>
      </div>
    </ModalBackdrop>
  );
}

/**
 * Modal 3a: افزودن / ویرایش آدرس — Figma 679:3406 (top card)
 */
export function AddEditAddressModal({
  open,
  editingAddress = null,
  isSaving = false,
  onClose,
  onSave,
  onOpenLocationPicker,
  pickedLocation = null,
}) {
  const [form, setForm] = useState({
    firstName: "",
    lastName: "",
    nationalCode: "",
    phoneNumber: "",
    province: "تهران",
    city: "تهران",
    address1: "",
    plaque: "",
    unit: "",
    zipPostalCode: "",
  });
  const [error, setError] = useState("");
  const lastSessionIdRef = useRef(null);

  useEffect(() => {
    if (!open) return;
    setError("");
    const sessionKey = editingAddress ? `edit-${editingAddress.id}` : "new";
    // Preserve typed form values when returning from LocationPickerModal with pickedLocation
    if (lastSessionIdRef.current === sessionKey && pickedLocation) {
      return;
    }
    lastSessionIdRef.current = sessionKey;
    if (editingAddress) {
      setForm({
        firstName: editingAddress.firstName || "",
        lastName: editingAddress.lastName || "",
        nationalCode: editingAddress.nationalCode || "",
        phoneNumber: editingAddress.phoneNumber || "",
        province: editingAddress.province || "تهران",
        city: editingAddress.city || "تهران",
        address1: editingAddress.address1 || "",
        plaque: editingAddress.plaque || "",
        unit: editingAddress.unit || "",
        zipPostalCode: editingAddress.zipPostalCode || "",
      });
    } else {
      setForm({
        firstName: "",
        lastName: "",
        nationalCode: "",
        phoneNumber: "",
        province: "تهران",
        city: "تهران",
        address1: "",
        plaque: "",
        unit: "",
        zipPostalCode: "",
      });
    }
  }, [open, editingAddress]);

  // Auto-fill province, city, and postal address from Neshan Reverse Geocoding
  useEffect(() => {
    if (!pickedLocation) return;
    setForm((prev) => {
      const next = { ...prev };
      if (pickedLocation.province) {
        const matchedProv = IRAN_PROVINCES.find(
          (p) => p === pickedLocation.province || pickedLocation.province.includes(p)
        );
        if (matchedProv) {
          next.province = matchedProv;
          const provCities = IRAN_CITIES_BY_PROVINCE[matchedProv] || [];
          if (pickedLocation.city) {
            const matchedCity = provCities.find(
              (c) => c === pickedLocation.city || pickedLocation.city.includes(c)
            );
            next.city = matchedCity || pickedLocation.city;
          } else if (provCities.length > 0 && !provCities.includes(next.city)) {
            next.city = provCities[0];
          }
        }
      } else if (pickedLocation.city) {
        next.city = pickedLocation.city;
      }
      if (pickedLocation.formattedAddress && !prev.address1?.trim()) {
        next.address1 = pickedLocation.formattedAddress;
      }
      return next;
    });
  }, [pickedLocation]);

  const setField = (k) => (e) => {
    const val = e.target.value;
    setForm((p) => {
      if (k === "province") {
        const cities = IRAN_CITIES_BY_PROVINCE[val] || [val];
        return { ...p, province: val, city: cities[0] || "" };
      }
      return { ...p, [k]: val };
    });
  };

  const cities = IRAN_CITIES_BY_PROVINCE[form.province] || [form.city || "تهران"];

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError("");
    if (!form.firstName?.trim() || !form.phoneNumber?.trim() || !form.address1?.trim()) {
      setError("نام گیرنده، شماره تلفن و آدرس کامل پستی الزامی است.");
      return;
    }
    try {
      const fullAddress = [
        form.address1.trim(),
        form.plaque?.trim() && !form.address1.includes("پلاک") ? `پلاک ${form.plaque.trim()}` : "",
        form.unit?.trim() && !form.address1.includes("واحد") ? `واحد ${form.unit.trim()}` : "",
      ]
        .filter(Boolean)
        .join("، ");
      const effLat = pickedLocation?.lat ?? editingAddress?.latitude ?? editingAddress?.lat ?? null;
      const effLng = pickedLocation?.lng ?? editingAddress?.longitude ?? editingAddress?.lng ?? null;
      await onSave?.(
        {
          ...form,
          address1: fullAddress,
          buyerType: "individual",
          latitude: effLat,
          longitude: effLng,
          lat: effLat,
          lng: effLng,
        },
        editingAddress?.id || null
      );
    } catch (err) {
      setError(err?.response?.data?.message || err?.message || "خطا در ثبت آدرس.");
    }
  };

  const inputCls =
    "w-full h-[44px] rounded-[10px] bg-[#F1F1FB] border border-transparent focus:bg-white focus:border-[#E6E7EF] px-[12px] text-[13px] text-[#292A33] placeholder:text-[#9CA0B3] focus:outline-none transition-colors";
  const labelCls = "block text-[13px] font-[400] text-[#6F7285] text-right";

  return (
    <ModalBackdrop
      open={open}
      onClose={onClose}
      label={editingAddress ? "ویرایش آدرس" : "افزودن آدرس"}
    >
      <ModalHeader
        title={editingAddress ? "ویرایش آدرس" : "افزودن آدرس"}
        onClose={onClose}
      />

      <form onSubmit={handleSubmit} className="flex flex-col gap-[24px] w-full">
        {error && (
          <div className="bg-red-50 border border-red-200 text-red-600 rounded-[10px] px-3.5 py-2.5 text-[12px]">
            {error}
          </div>
        )}

        {/* Section 1: موقعیت مکانی روی نقشه نشان — Figma 679:3650 */}
        <div className="flex flex-col gap-[12px]">
          <div className="flex items-center justify-between gap-2">
            <p className="text-[15px] sm:text-[16px] font-[400] text-[#292A33]">
              موقعیت مکانی روی نقشه نشان
            </p>
            {pickedLocation?.formattedAddress && (
              <button
                type="button"
                onClick={() =>
                  setForm((prev) => ({
                    ...prev,
                    address1: pickedLocation.formattedAddress,
                  }))
                }
                className="text-[11px] font-[500] text-[#F57313] hover:underline cursor-pointer"
              >
                جایگزینی نشانی از نشان
              </button>
            )}
          </div>

          {pickedLocation?.lat && pickedLocation?.lng ? (
            <div className="relative rounded-[14px] overflow-hidden border border-[#F57313]/30">
              <NeshanMap
                mode="thumbnail"
                position={{ lat: pickedLocation.lat, lng: pickedLocation.lng }}
                city={pickedLocation.city || form.city}
                province={pickedLocation.province || form.province}
                onClick={onOpenLocationPicker}
                className="w-full h-[145px] sm:h-[155px]"
              />
              <button
                type="button"
                onClick={onOpenLocationPicker}
                className="absolute top-[10px] left-[10px] z-20 px-[12px] py-[6px] rounded-full bg-white/95 hover:bg-[#FFF3EB] border border-[#E6E7EF] hover:border-[#F57313]/50 text-[#F57313] text-[12px] font-[500] shadow-xs inline-flex items-center gap-[6px] transition-colors cursor-pointer"
              >
                <img
                  src="/images/checkout/map-global.svg"
                  alt=""
                  width={16}
                  height={16}
                  className="w-[16px] h-[16px]"
                />
                <span>تغییر موقعیت روی نشان</span>
              </button>
            </div>
          ) : (
            <button
              type="button"
              onClick={onOpenLocationPicker}
              className="w-full h-[140px] sm:h-[150px] rounded-[12px] bg-[#FFF3EB] hover:bg-[#ffe8d8] border border-dashed border-[#F57313]/40 transition-colors flex flex-col items-center justify-center gap-[8px] cursor-pointer"
            >
              <div className="flex items-center gap-[8px]">
                <img
                  src="/images/checkout/map-global.svg"
                  alt=""
                  width={22}
                  height={22}
                  className="w-[22px] h-[22px]"
                />
                <span className="text-[13px] font-[500] text-[#F57313]">
                  انتخاب موقعیت مکانی روی نقشه نشان
                </span>
              </div>
              <span className="text-[11px] text-[#6F7285]">
                با انتخاب نقطه روی نقشه، استان، شهر و نشانی به‌صورت خودکار پر می‌شود
              </span>
            </button>
          )}
        </div>

        {/* Section 2: مشخصات گیرنده — Figma 679:3659 */}
        <div className="flex flex-col gap-[16px]">
          <p className="text-[15px] sm:text-[16px] font-[400] text-[#292A33]">
            مشخصات گیرنده
          </p>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-x-[24px] gap-y-[18px]">
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>نام</label>
              <input
                type="text"
                value={form.firstName}
                onChange={setField("firstName")}
                placeholder="علی"
                className={inputCls}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>نام خانوادگی</label>
              <input
                type="text"
                value={form.lastName}
                onChange={setField("lastName")}
                placeholder="رضایی"
                className={inputCls}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>کد ملی</label>
              <input
                type="text"
                value={form.nationalCode}
                onChange={setField("nationalCode")}
                placeholder="۰۰۱۲۳۴۵۶۷۸"
                className={`${inputCls} faNum`}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>شماره تلفن</label>
              <input
                type="tel"
                value={form.phoneNumber}
                onChange={setField("phoneNumber")}
                placeholder="۰۹۱۲۱۲۳۴۵۶۷"
                className={`${inputCls} faNum`}
              />
            </div>
          </div>
        </div>

        {/* Section 3: جزئیات آدرس */}
        <div className="flex flex-col gap-[16px]">
          <p className="text-[15px] sm:text-[16px] font-[400] text-[#292A33]">
            جزئیات آدرس
          </p>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-x-[24px] gap-y-[18px]">
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>استان</label>
              <div className="relative">
                <select
                  value={form.province}
                  onChange={setField("province")}
                  style={{ appearance: "none", WebkitAppearance: "none", MozAppearance: "none", backgroundImage: "none" }}
                  className={`${inputCls} appearance-none bg-none pl-[34px] cursor-pointer`}
                >
                  {IRAN_PROVINCES.map((p) => (
                    <option key={p} value={p}>
                      {p}
                    </option>
                  ))}
                </select>
                <SelectChevron />
              </div>
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>شهر</label>
              <div className="relative">
                <select
                  value={form.city}
                  onChange={setField("city")}
                  style={{ appearance: "none", WebkitAppearance: "none", MozAppearance: "none", backgroundImage: "none" }}
                  className={`${inputCls} appearance-none bg-none pl-[34px] cursor-pointer`}
                >
                  {cities.map((c) => (
                    <option key={c} value={c}>
                      {c}
                    </option>
                  ))}
                </select>
                <SelectChevron />
              </div>
            </div>
          </div>

          <div className="flex flex-col gap-[8px]">
            <label className={labelCls}>آدرس</label>
            <input
              type="text"
              value={form.address1}
              onChange={setField("address1")}
              placeholder="خیابان، کوچه، ساختمان..."
              className={inputCls}
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-[16px]">
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>پلاک</label>
              <input
                type="text"
                value={form.plaque}
                onChange={setField("plaque")}
                placeholder="۳"
                className={`${inputCls} faNum`}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>واحد</label>
              <input
                type="text"
                value={form.unit}
                onChange={setField("unit")}
                placeholder="۱۳"
                className={`${inputCls} faNum`}
              />
            </div>
            <div className="flex flex-col gap-[8px]">
              <label className={labelCls}>کد پستی</label>
              <input
                type="text"
                value={form.zipPostalCode}
                onChange={setField("zipPostalCode")}
                placeholder="۱۴۱۵۵۱۲۳۴۵"
                className={`${inputCls} faNum`}
              />
            </div>
          </div>
        </div>

        <button
          type="submit"
          disabled={isSaving}
          className="w-full h-[50px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] disabled:opacity-60 text-white text-[13px] font-[600] flex items-center justify-center transition-colors cursor-pointer"
        >
          {isSaving ? "در حال ثبت..." : "ثبت آدرس"}
        </button>
      </form>
    </ModalBackdrop>
  );
}

/**
 * Modal 4: کارت هدیه — Figma 1105:8157 (427px modal)
 */
export function GiftCardModal({
  open,
  giftCardInput = "",
  onGiftCardInputChange,
  onVerifyGiftCardCode,
  onSelectSavedCard,
  isVerifying = false,
  giftCardMsg = null,
  savedCards = DEMO_GIFT_CARDS,
  onClose,
}) {
  return (
    <ModalBackdrop
      open={open}
      onClose={onClose}
      maxWidth="max-w-[427px]"
      label="کارت هدیه"
    >
      <ModalHeader title="کارت هدیه" onClose={onClose} />

      {/* Enter Gift Card Code */}
      <form
        onSubmit={(e) => {
          e.preventDefault();
          onVerifyGiftCardCode?.(e);
        }}
        className="flex flex-col gap-[12px] w-full"
      >
        <p className="text-[14px] sm:text-[15px] font-[400] text-[#292A33]">
          کد کارت هدیه‌ات رو اینجا وارد کن!
        </p>
        <div className="flex items-center gap-[8px] w-full">
          <input
            type="text"
            value={giftCardInput}
            onChange={(e) => onGiftCardInputChange?.(e.target.value)}
            placeholder="مثلاً GIFT500"
            className="flex-1 h-[44px] rounded-[10px] bg-[#F1F1FB] border border-transparent focus:bg-white focus:border-[#E6E7EF] px-[12px] text-[13px] text-[#292A33] focus:outline-none"
          />
          <button
            type="submit"
            disabled={isVerifying}
            className="h-[44px] px-[16px] rounded-[10px] border border-[#E6E7EF] hover:border-[#F57313] bg-white text-[#F57313] text-[13px] font-[400] transition-colors cursor-pointer shrink-0"
          >
            {isVerifying ? "..." : "بررسی"}
          </button>
        </div>
        {giftCardMsg && (
          <p
            className={`text-[12px] font-[500] ${
              giftCardMsg.ok ? "text-[#14C753]" : "text-red-500"
            }`}
          >
            {giftCardMsg.text}
          </p>
        )}
      </form>

      {/* My Gift Cards — Figma 1106:8275 */}
      <div className="flex flex-col gap-[16px] w-full">
        <p className="text-[15px] font-[400] text-[#292A33]">کارت‌های هدیه من</p>

        <div className="flex flex-col gap-[16px]">
          {savedCards.map((card) => {
            const rawStatus = String(card.status || "valid").toLowerCase();
            const isCardValid =
              rawStatus === "valid" || rawStatus === "معتبر" || rawStatus === "active";
            const statusLabel =
              rawStatus === "used"
                ? "استفاده‌شده"
                : rawStatus === "expired"
                ? "منقضی‌شده"
                : isCardValid
                ? "معتبر"
                : card.status;
            const statusClasses = isCardValid
              ? "bg-[#14C753]/10 text-[#14C753]"
              : "bg-[#F1F1FB] text-[#6F7285]";
            const cardTitle = card.name || card.title || "کارت هدیه دای‌تک";
            const cardAmount = Number(card.remainingAmount ?? card.amount ?? 0);
            const cardExpiry = card.expiryDate || card.expiresAt || "بدون محدودیت";

            return (
              <div
                key={card.id}
                className="bg-white border border-[#E6E7EF] rounded-[16px] p-[16px] sm:p-[20px] flex flex-col gap-[36px]"
              >
                {/* Top Row: Gift Icon + Title + Status Badge + Expiry */}
                <div className="flex flex-col gap-[8px]">
                  <div className="flex items-center justify-between gap-[8px]">
                    <div className="flex items-center gap-[8px]">
                      <img
                        src="/images/checkout/gift-card.svg"
                        alt=""
                        width={22}
                        height={18}
                        className="w-[22px] h-[18px] shrink-0"
                      />
                      <span className="text-[13px] font-[400] text-[#292A33]">
                        {cardTitle}
                      </span>
                    </div>
                    <span
                      className={`${statusClasses} h-[24px] px-[8px] rounded-[8px] inline-flex items-center text-[11px] font-[400]`}
                    >
                      {statusLabel}
                    </span>
                  </div>
                  <p className="text-[11px] font-[400] text-[#6F7285] leading-[20px] faNum">
                    تاریخ انقضا: {cardExpiry}
                  </p>
                </div>

                {/* Bottom: Amount + Orange CTA */}
                <div className="flex flex-col gap-[16px]">
                  <div className="flex items-baseline justify-end gap-[4px] text-[#F57313]">
                    <span className="text-[22px] sm:text-[24px] font-[600] leading-none">
                      {formatPrice(cardAmount)}
                    </span>
                    <span className="text-[13px] font-[400]">تومان</span>
                  </div>
                  <button
                    type="button"
                    disabled={!isCardValid || cardAmount <= 0}
                    onClick={() => onSelectSavedCard?.(card)}
                    className="w-full h-[44px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] disabled:bg-[#E6E7EF] disabled:text-[#6F7285] disabled:cursor-not-allowed text-white text-[13px] font-[600] flex items-center justify-center transition-colors cursor-pointer"
                  >
                    {isCardValid && cardAmount > 0 ? "پرداخت از کارت" : "غیرقابل استفاده"}
                  </button>
                </div>
              </div>
            );
          })}
        </div>
      </div>
    </ModalBackdrop>
  );
}
