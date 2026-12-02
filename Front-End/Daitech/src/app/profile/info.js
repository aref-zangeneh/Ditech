"use client";

import React, { useEffect, useState } from "react";
import { useUpdateProfile } from "@/hooks/useAuth";

export default function ProfileInfo({ user }) {
  const updateProfile = useUpdateProfile();

  const [useLegalInfo, setUseLegalInfo] = useState(Boolean(user?.useLegalInfo));
  const [firstName, setFirstName] = useState(user?.firstName || "");
  const [lastName, setLastName] = useState(user?.lastName || "");
  const [phone, setPhone] = useState(user?.phone || "");
  const [email, setEmail] = useState(user?.email || "");
  const [nationalCode, setNationalCode] = useState(user?.nationalCode || "");
  const [ibanNumber, setIbanNumber] = useState(user?.ibanNumber || "");
  const [gender, setGender] = useState(user?.gender || "");
  const [company, setCompany] = useState(user?.company || "");
  const [economicCode, setEconomicCode] = useState(user?.economicCode || "");
  const [feedback, setFeedback] = useState(null);

  useEffect(() => {
    if (!user) return;
    setUseLegalInfo(Boolean(user.useLegalInfo));
    setFirstName(user.firstName || "");
    setLastName(user.lastName || "");
    setPhone(user.phone || "");
    setEmail(user.email || "");
    setNationalCode(user.nationalCode || "");
    setIbanNumber(user.ibanNumber || "");
    setGender(user.gender || "");
    setCompany(user.company || "");
    setEconomicCode(user.economicCode || "");
  }, [user]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setFeedback(null);
    try {
      const res = await updateProfile.mutateAsync({
        firstName,
        lastName,
        phone,
        email,
        nationalCode,
        ibanNumber,
        gender,
        useLegalInfo,
        company: useLegalInfo ? company : "",
        economicCode: useLegalInfo ? economicCode : "",
      });
      setFeedback({
        ok: true,
        msg: res?.message || "اطلاعات کاربری با موفقیت ذخیره شد.",
      });
    } catch (err) {
      setFeedback({
        ok: false,
        msg: err?.response?.data?.message || "خطا در ذخیره اطلاعات کاربری.",
      });
    }
  };

  return (
    <form
      onSubmit={handleSubmit}
      className="bg-white flex flex-col gap-6 rounded-[20px] p-6 sm:p-[30px] border border-[#E6E7EF] yekanImp"
    >
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-[18px] font-[600] text-[#292A33]">اطلاعات کاربری</h1>

        <div className="flex gap-2 items-center">
          <button
            type="button"
            onClick={() => setUseLegalInfo(false)}
            className={`rounded-[10px] px-4 py-2 text-[13px] cursor-pointer transition-colors ${
              !useLegalInfo
                ? "bg-[#F57313] text-white font-[500]"
                : "bg-[#F1F1FB] text-[#6F7285] hover:text-[#292A33]"
            }`}
          >
            خریدار حقیقی
          </button>
          <button
            type="button"
            onClick={() => setUseLegalInfo(true)}
            className={`rounded-[10px] px-4 py-2 text-[13px] cursor-pointer transition-colors ${
              useLegalInfo
                ? "bg-[#F57313] text-white font-[500]"
                : "bg-[#F1F1FB] text-[#6F7285] hover:text-[#292A33]"
            }`}
          >
            خریدار حقوقی
          </button>
        </div>
      </div>

      {feedback && (
        <div
          className={`rounded-[10px] px-4 py-2.5 text-[13px] border ${
            feedback.ok
              ? "bg-green-50 border-green-200 text-green-700"
              : "bg-red-50 border-red-200 text-red-600"
          }`}
        >
          {feedback.msg}
        </div>
      )}

      <div className="grid grid-cols-1 md:grid-cols-2 gap-5">
        <div className="space-y-1.5">
          <label className="block text-[#292A33] text-right font-[400] text-[13px]">
            نام
          </label>
          <input
            type="text"
            value={firstName}
            onChange={(e) => setFirstName(e.target.value)}
            className="w-full border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white rounded-[10px] px-3.5 py-2.5 text-[13px] text-[#292A33] focus:outline-none focus:border-[#F57313]"
          />
        </div>

        <div className="space-y-1.5">
          <label className="block text-[#292A33] text-right font-[400] text-[13px]">
            نام خانوادگی
          </label>
          <input
            type="text"
            value={lastName}
            onChange={(e) => setLastName(e.target.value)}
            className="w-full border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white rounded-[10px] px-3.5 py-2.5 text-[13px] text-[#292A33] focus:outline-none focus:border-[#F57313]"
          />
        </div>

        <div className="space-y-1.5">
          <label className="block text-[#292A33] text-right font-[400] text-[13px]">
            شماره موبایل
          </label>
          <input
            type="tel"
            value={phone}
            onChange={(e) => setPhone(e.target.value)}
            className="w-full border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white rounded-[10px] px-3.5 py-2.5 text-[13px] text-[#292A33] focus:outline-none focus:border-[#F57313] faNum"
          />
        </div>

        <div className="space-y-1.5">
          <label className="block text-[#292A33] text-right font-[400] text-[13px]">
            ایمیل
          </label>
          <input
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            className="w-full border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white rounded-[10px] px-3.5 py-2.5 text-[13px] text-[#292A33] focus:outline-none focus:border-[#F57313]"
          />
        </div>

        <div className="space-y-1.5">
          <label className="block text-[#292A33] text-right font-[400] text-[13px]">
            کد ملی
          </label>
          <input
            type="text"
            value={nationalCode}
            onChange={(e) => setNationalCode(e.target.value)}
            placeholder="مثلاً 0012345678"
            className="w-full border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white rounded-[10px] px-3.5 py-2.5 text-[13px] text-[#292A33] focus:outline-none focus:border-[#F57313] faNum"
          />
        </div>

        <div className="space-y-1.5">
          <label className="block text-[#292A33] text-right font-[400] text-[13px]">
            شماره شبا
          </label>
          <input
            type="text"
            value={ibanNumber}
            onChange={(e) => setIbanNumber(e.target.value)}
            placeholder="IR..."
            className="w-full border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white rounded-[10px] px-3.5 py-2.5 text-[13px] text-[#292A33] focus:outline-none focus:border-[#F57313] faNum"
          />
        </div>

        <div className="space-y-1.5">
          <label className="block text-[#292A33] text-right font-[400] text-[13px]">
            جنسیت
          </label>
          <select
            value={gender}
            onChange={(e) => setGender(e.target.value)}
            className="w-full border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white rounded-[10px] px-3.5 py-2.5 text-[13px] text-[#292A33] focus:outline-none focus:border-[#F57313]"
          >
            <option value="">انتخاب کنید</option>
            <option value="M">مرد</option>
            <option value="F">زن</option>
          </select>
        </div>

        {useLegalInfo && (
          <>
            <div className="space-y-1.5">
              <label className="block text-[#292A33] text-right font-[400] text-[13px]">
                نام شرکت
              </label>
              <input
                type="text"
                value={company}
                onChange={(e) => setCompany(e.target.value)}
                className="w-full border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white rounded-[10px] px-3.5 py-2.5 text-[13px] text-[#292A33] focus:outline-none focus:border-[#F57313]"
              />
            </div>

            <div className="space-y-1.5">
              <label className="block text-[#292A33] text-right font-[400] text-[13px]">
                کد اقتصادی
              </label>
              <input
                type="text"
                value={economicCode}
                onChange={(e) => setEconomicCode(e.target.value)}
                className="w-full border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white rounded-[10px] px-3.5 py-2.5 text-[13px] text-[#292A33] focus:outline-none focus:border-[#F57313] faNum"
              />
            </div>
          </>
        )}
      </div>

      <div className="flex justify-end pt-2">
        <button
          type="submit"
          disabled={updateProfile.isPending}
          className="px-6 h-[46px] bg-[#F57313] hover:bg-[#e2650c] disabled:bg-gray-300 text-white rounded-[10px] text-[13px] font-[600] cursor-pointer transition-colors"
        >
          {updateProfile.isPending ? "در حال ذخیره..." : "ذخیره تغییرات"}
        </button>
      </div>
    </form>
  );
}
