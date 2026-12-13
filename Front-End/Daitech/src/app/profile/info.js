"use client";

import React, { useEffect, useState } from "react";
import { useUpdateProfile } from "@/hooks/useAuth";
import { DEMO_USER } from "../../../components/profile/profileDemoData";

function SelectChevronSvg() {
  return (
    <svg
      width="12"
      height="12"
      viewBox="0 0 12 12"
      fill="none"
      className="pointer-events-none shrink-0"
      aria-hidden="true"
    >
      <path
        d="M2.5 4.25L6 7.75L9.5 4.25"
        stroke="#6F7285"
        strokeWidth="1.5"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

const Info = ({ user, demoMode = false, onDemoUserUpdate }) => {
  const updateProfile = useUpdateProfile();
  const sourceUser = user || (demoMode ? DEMO_USER : null);

  const [buyerType, setBuyerType] = useState(
    sourceUser?.buyerType || (sourceUser?.useLegalInfo ? "legal" : "individual")
  );
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [company, setCompany] = useState("");
  const [economicCode, setEconomicCode] = useState("");
  const [companyNationalId, setCompanyNationalId] = useState("");
  const [registrationNumber, setRegistrationNumber] = useState("");
  const [landlinePhone, setLandlinePhone] = useState("");
  const [phone, setPhone] = useState("");
  const [nationalCode, setNationalCode] = useState("");
  const [email, setEmail] = useState("");
  const [gender, setGender] = useState("male");
  const [genderOpen, setGenderOpen] = useState(false);
  const [shebaNumber, setShebaNumber] = useState("");
  const [birthDate, setBirthDate] = useState("");
  const [statusMessage, setStatusMessage] = useState("");
  const [errorMessage, setErrorMessage] = useState("");

  useEffect(() => {
    if (!sourceUser) return;
    setFirstName(sourceUser.firstName || "");
    setLastName(sourceUser.lastName || "");
    setPhone(sourceUser.phone || "");
    setEmail(sourceUser.email || "");
    setNationalCode(sourceUser.nationalCode || "");
    setGender(sourceUser.gender || "male");
    setShebaNumber(sourceUser.ibanNumber || sourceUser.shebaNumber || "");
    setBirthDate(sourceUser.birthDate || "");
    setCompany(sourceUser.company || sourceUser.legalProfile?.company || "");
    setEconomicCode(
      sourceUser.economicCode || sourceUser.legalProfile?.economicCode || ""
    );
    setCompanyNationalId(
      sourceUser.companyNationalId ||
        sourceUser.nationalId ||
        sourceUser.legalProfile?.companyNationalId ||
        ""
    );
    setRegistrationNumber(
      sourceUser.registrationNumber ||
        sourceUser.legalProfile?.registrationNumber ||
        ""
    );
    setLandlinePhone(
      sourceUser.landlinePhone || sourceUser.legalProfile?.landlinePhone || ""
    );
    if (sourceUser.buyerType) {
      setBuyerType(sourceUser.buyerType);
    } else if (typeof sourceUser.useLegalInfo === "boolean") {
      setBuyerType(sourceUser.useLegalInfo ? "legal" : "individual");
    }
  }, [sourceUser]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setStatusMessage("");
    setErrorMessage("");

    if (!firstName.trim()) {
      setErrorMessage("وارد کردن نام الزامی است.");
      return;
    }

    if (buyerType === "legal" && !company.trim()) {
      setErrorMessage("برای خریدار حقوقی، وارد کردن نام شرکت الزامی است.");
      return;
    }

    // Non-destructive payload: Individual & Legal identities coexist on the single Buyer (Bill-To) account.
    // Saving Individual fields never wipes stored Legal fields, and saving Legal never wipes Individual!
    const updatedPayload = {
      firstName: firstName.trim(),
      lastName: lastName.trim(),
      phone: phone.trim(),
      email: email.trim(),
      nationalCode: nationalCode.trim(),
      gender,
      ibanNumber: shebaNumber.trim(),
      shebaNumber: shebaNumber.trim(),
      birthDate: birthDate.trim(),
      buyerType,
      useLegalInfo: buyerType === "legal",
      ...(buyerType === "legal"
        ? {
            company: company.trim(),
            economicCode: economicCode.trim(),
            companyNationalId: companyNationalId.trim(),
            registrationNumber: registrationNumber.trim(),
            landlinePhone: landlinePhone.trim(),
          }
        : {}),
    };

    if (demoMode || !user?.id) {
      onDemoUserUpdate?.({
        ...sourceUser,
        ...updatedPayload,
        fullName: `${updatedPayload.firstName} ${updatedPayload.lastName}`.trim(),
      });
      setStatusMessage("اطلاعات کاربری با موفقیت ثبت شد.");
      return;
    }

    try {
      await updateProfile.mutateAsync(updatedPayload);
      setStatusMessage("اطلاعات کاربری با موفقیت به‌روزرسانی شد.");
    } catch (err) {
      setErrorMessage(
        err?.response?.data?.message || "خطا در ذخیره اطلاعات کاربری."
      );
    }
  };

  const inputClass =
    "w-full h-[44px] rounded-[10px] bg-[#F1F1FB] border border-transparent px-[11px] text-[13px] text-[#292A33] placeholder:text-[#9CA0B3] focus:bg-white focus:border-[#E6E7EF] focus:outline-none transition-colors";
  const labelClass = "text-[13px] font-[400] text-[#292A33] text-right leading-none";

  return (
    <div className="w-full flex flex-col gap-[24px] yekanImp" dir="rtl">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-[18px] font-[600] text-[#292A33] leading-none">
          اطلاعات کاربری
        </h1>

        {statusMessage && (
          <div className="inline-flex items-center gap-[8px] text-[#14C753] text-[12px] font-[500]">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" aria-hidden="true">
              <circle cx="12" cy="12" r="10" fill="#14C753" />
              <path
                d="M8.5 12.2L10.8 14.5L15.8 9.5"
                stroke="#FFFFFF"
                strokeWidth="2"
                strokeLinecap="round"
                strokeLinejoin="round"
              />
            </svg>
            <span>{statusMessage}</span>
          </div>
        )}
      </div>

      {errorMessage && (
        <div className="bg-red-50 border border-red-200 text-red-600 rounded-[10px] px-4 py-2.5 text-[13px]">
          {errorMessage}
        </div>
      )}

      {/* Buyer Type Toggle — Exact Figma 775:5724 / 775:5768 */}
      <div className="flex items-center gap-[12px]" role="radiogroup" aria-label="نوع خریدار">
        <button
          type="button"
          role="radio"
          aria-checked={buyerType === "individual"}
          onClick={() => setBuyerType("individual")}
          className={`h-[44px] px-[14px] rounded-[10px] text-[13px] font-[400] transition-colors cursor-pointer ${
            buyerType === "individual"
              ? "bg-[#F57313] text-white border border-[#F57313]"
              : "bg-[#F1F1FB] text-[#6F7285] border border-[#E6E7EF] hover:text-[#292A33]"
          }`}
        >
          خریدار حقیقی
        </button>

        <button
          type="button"
          role="radio"
          aria-checked={buyerType === "legal"}
          onClick={() => setBuyerType("legal")}
          className={`h-[44px] px-[14px] rounded-[10px] text-[13px] font-[400] transition-colors cursor-pointer ${
            buyerType === "legal"
              ? "bg-[#F57313] text-white border border-[#F57313]"
              : "bg-[#F1F1FB] text-[#6F7285] border border-[#E6E7EF] hover:text-[#292A33]"
          }`}
        >
          خریدار حقوقی
        </button>
      </div>

      {/* Form Fields — Exact 2-Column Figma Grid (gap 24px) */}
      <form onSubmit={handleSubmit} className="w-full flex flex-col gap-[24px]">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-[24px]">
          <div className="flex flex-col gap-[8px]">
            <label htmlFor="profile-firstName" className={labelClass}>
              نام
            </label>
            <input
              id="profile-firstName"
              type="text"
              value={firstName}
              onChange={(e) => setFirstName(e.target.value)}
              placeholder="مثال: امیرحسین"
              className="w-full h-[44px] rounded-[10px] bg-white border border-[#E6E7EF] px-[11px] text-[13px] text-[#292A33] placeholder:text-[#9CA0B3] focus:border-[#F57313] focus:outline-none transition-colors"
            />
          </div>

          <div className="flex flex-col gap-[8px]">
            <label htmlFor="profile-lastName" className={labelClass}>
              نام خانوادگی
            </label>
            <input
              id="profile-lastName"
              type="text"
              value={lastName}
              onChange={(e) => setLastName(e.target.value)}
              placeholder="مثال: صفری"
              className={inputClass}
            />
          </div>

          {buyerType === "legal" && (
            <>
              <div className="flex flex-col gap-[8px]">
                <label htmlFor="profile-company" className={labelClass}>
                  نام شرکت
                </label>
                <input
                  id="profile-company"
                  type="text"
                  value={company}
                  onChange={(e) => setCompany(e.target.value)}
                  placeholder="نام شرکت یا سازمان"
                  className={inputClass}
                />
              </div>

              <div className="flex flex-col gap-[8px]">
                <label htmlFor="profile-economicCode" className={labelClass}>
                  کد اقتصادی
                </label>
                <input
                  id="profile-economicCode"
                  type="text"
                  value={economicCode}
                  onChange={(e) => setEconomicCode(e.target.value)}
                  placeholder="کد اقتصادی شرکت"
                  className={`${inputClass} faNum`}
                />
              </div>

              <div className="flex flex-col gap-[8px]">
                <label htmlFor="profile-companyNationalId" className={labelClass}>
                  شناسه ملی شرکت
                </label>
                <input
                  id="profile-companyNationalId"
                  type="text"
                  value={companyNationalId}
                  onChange={(e) => setCompanyNationalId(e.target.value)}
                  placeholder="شناسه ملی ۱۱ رقمی"
                  className={`${inputClass} faNum`}
                />
              </div>

              <div className="flex flex-col gap-[8px]">
                <label htmlFor="profile-registrationNumber" className={labelClass}>
                  شماره ثبت
                </label>
                <input
                  id="profile-registrationNumber"
                  type="text"
                  value={registrationNumber}
                  onChange={(e) => setRegistrationNumber(e.target.value)}
                  placeholder="شماره ثبت شرکت"
                  className={`${inputClass} faNum`}
                />
              </div>
            </>
          )}

          <div className="flex flex-col gap-[8px]">
            <label htmlFor="profile-phone" className={labelClass}>
              شماره تلفن
            </label>
            <input
              id="profile-phone"
              type="tel"
              dir="ltr"
              value={phone}
              onChange={(e) => setPhone(e.target.value)}
              placeholder="۰۹۱۲۳۴۵۶۷۸۹"
              className={`${inputClass} faNum text-right`}
            />
          </div>

          <div className="flex flex-col gap-[8px]">
            <label htmlFor="profile-nationalCode" className={labelClass}>
              کد ملی
            </label>
            <input
              id="profile-nationalCode"
              type="text"
              value={nationalCode}
              onChange={(e) => setNationalCode(e.target.value)}
              placeholder="کد ملی ۱۰ رقمی"
              className={`${inputClass} faNum`}
            />
          </div>

          <div className="flex flex-col gap-[8px]">
            <label htmlFor="profile-email" className={labelClass}>
              ایمیل
            </label>
            <input
              id="profile-email"
              type="email"
              dir="ltr"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="example@email.com"
              className={`${inputClass} text-right`}
            />
          </div>

          <div className="flex flex-col gap-[8px]">
            <label htmlFor="profile-gender" className={labelClass}>
              جنسیت
            </label>
            <div className="relative">
              <button
                id="profile-gender"
                type="button"
                aria-haspopup="listbox"
                aria-expanded={genderOpen}
                onClick={() => setGenderOpen((prev) => !prev)}
                className="w-full h-[44px] rounded-[10px] bg-[#F1F1FB] border border-transparent hover:border-[#E6E7EF] focus:bg-white focus:border-[#E6E7EF] px-[11px] text-[13px] text-[#292A33] flex items-center justify-between transition-colors cursor-pointer"
              >
                <span>
                  {gender === "female"
                    ? "زن"
                    : gender === "unspecified"
                    ? "مشخص نشده"
                    : "مرد"}
                </span>
                <SelectChevronSvg />
              </button>

              {genderOpen && (
                <div
                  role="listbox"
                  className="absolute z-30 top-[48px] inset-x-0 bg-white border border-[#E6E7EF] rounded-[10px] shadow-md overflow-hidden py-1"
                >
                  {[
                    { value: "male", label: "مرد" },
                    { value: "female", label: "زن" },
                    { value: "unspecified", label: "مشخص نشده" },
                  ].map((opt) => (
                    <button
                      key={opt.value}
                      type="button"
                      role="option"
                      aria-selected={gender === opt.value}
                      onClick={() => {
                        setGender(opt.value);
                        setGenderOpen(false);
                      }}
                      className={`w-full px-[12px] py-[9px] text-right text-[13px] transition-colors cursor-pointer ${
                        gender === opt.value
                          ? "bg-[#FFF3EB] text-[#F57313] font-[500]"
                          : "text-[#292A33] hover:bg-[#F1F1FB]"
                      }`}
                    >
                      {opt.label}
                    </button>
                  ))}
                </div>
              )}
            </div>
          </div>

          <div className="flex flex-col gap-[8px]">
            <label htmlFor="profile-sheba" className={labelClass}>
              شماره شبا
            </label>
            <input
              id="profile-sheba"
              type="text"
              dir="ltr"
              value={shebaNumber}
              onChange={(e) => setShebaNumber(e.target.value)}
              placeholder="IR000000000000000000000000"
              className={`${inputClass} text-right`}
            />
          </div>

          <div className="flex flex-col gap-[8px]">
            <label htmlFor="profile-birthDate" className={labelClass}>
              تاریخ تولد
            </label>
            <input
              id="profile-birthDate"
              type="text"
              value={birthDate}
              onChange={(e) => setBirthDate(e.target.value)}
              placeholder="مثال: ۱۲ بهمن ۱۳۷۷"
              className={`${inputClass} faNum`}
            />
          </div>
        </div>

        <div className="flex justify-end pt-2">
          <button
            type="submit"
            disabled={updateProfile.isPending}
            className="w-full sm:w-[160px] h-[48px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650a] disabled:opacity-60 text-white text-[13px] font-[400] transition-colors cursor-pointer"
          >
            {updateProfile.isPending ? "در حال ثبت..." : "ثبت تغییرات"}
          </button>
        </div>
      </form>
    </div>
  );
};

export default Info;
