"use client";

import React, { useState } from "react";
import {
  useAddresses,
  useCreateAddress,
  useDeleteAddress,
} from "@/hooks/useCheckout";

export default function ProfileAddresses({ user }) {
  const { data: addresses = [], isLoading } = useAddresses();
  const createAddress = useCreateAddress();
  const deleteAddress = useDeleteAddress();

  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState({
    firstName: user?.firstName || "",
    lastName: user?.lastName || "",
    phoneNumber: user?.phone || "",
    province: "تهران",
    city: "تهران",
    address1: "",
    zipPostalCode: "",
  });
  const [error, setError] = useState("");

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError("");
    if (!form.firstName.trim() || !form.phoneNumber.trim() || !form.address1.trim()) {
      setError("نام گیرنده، شماره موبایل و نشانی پستی الزامی است.");
      return;
    }
    try {
      await createAddress.mutateAsync(form);
      setForm((p) => ({ ...p, address1: "", zipPostalCode: "" }));
      setShowForm(false);
    } catch (err) {
      setError(err?.response?.data?.message || "خطا در ثبت آدرس.");
    }
  };

  return (
    <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 sm:p-[30px] space-y-5 yekanImp">
      <div className="flex items-center justify-between border-b border-[#E6E7EF] pb-4">
        <h1 className="text-[18px] font-[600] text-[#292A33]">آدرس‌های من</h1>
        <button
          type="button"
          onClick={() => setShowForm((v) => !v)}
          className="px-4 py-2 rounded-[10px] bg-[#FFF3EB] text-[#F57313] text-[12px] font-[500] cursor-pointer"
        >
          {showForm ? "بستن فرم" : "+ افزودن آدرس جدید"}
        </button>
      </div>

      {showForm && (
        <form
          onSubmit={handleSubmit}
          className="bg-[#F9F9FD] border border-[#E6E7EF] rounded-[14px] p-4 space-y-3"
        >
          {error && <p className="text-xs text-red-500">{error}</p>}
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <input
              type="text"
              value={form.firstName}
              onChange={(e) => setForm((p) => ({ ...p, firstName: e.target.value }))}
              placeholder="نام گیرنده *"
              className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[13px]"
            />
            <input
              type="text"
              value={form.lastName}
              onChange={(e) => setForm((p) => ({ ...p, lastName: e.target.value }))}
              placeholder="نام خانوادگی"
              className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[13px]"
            />
            <input
              type="tel"
              value={form.phoneNumber}
              onChange={(e) => setForm((p) => ({ ...p, phoneNumber: e.target.value }))}
              placeholder="شماره موبایل *"
              className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[13px] faNum"
            />
            <input
              type="text"
              value={form.zipPostalCode}
              onChange={(e) => setForm((p) => ({ ...p, zipPostalCode: e.target.value }))}
              placeholder="کد پستی"
              className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[13px] faNum"
            />
            <input
              type="text"
              value={form.province}
              onChange={(e) => setForm((p) => ({ ...p, province: e.target.value }))}
              placeholder="استان"
              className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[13px]"
            />
            <input
              type="text"
              value={form.city}
              onChange={(e) => setForm((p) => ({ ...p, city: e.target.value }))}
              placeholder="شهر"
              className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[13px]"
            />
          </div>
          <textarea
            rows={2}
            value={form.address1}
            onChange={(e) => setForm((p) => ({ ...p, address1: e.target.value }))}
            placeholder="نشانی کامل پستی *"
            className="w-full rounded-[10px] border border-[#E6E7EF] bg-white p-3 text-[13px]"
          />
          <div className="flex justify-end">
            <button
              type="submit"
              disabled={createAddress.isPending}
              className="px-5 py-2 rounded-[10px] bg-[#F57313] text-white text-[12px] font-[500] cursor-pointer"
            >
              {createAddress.isPending ? "در حال ذخیره..." : "ثبت آدرس"}
            </button>
          </div>
        </form>
      )}

      {isLoading ? (
        <p className="py-10 text-center text-[#6F7285] text-[13px]">در حال بارگذاری...</p>
      ) : addresses.length === 0 ? (
        <p className="py-10 text-center text-[#6F7285] text-[13px]">
          هنوز آدرسی ثبت نکرده‌اید.
        </p>
      ) : (
        <div className="space-y-3">
          {addresses.map((addr) => (
            <div
              key={addr.id}
              className="border border-[#E6E7EF] rounded-[14px] p-4 bg-[#F9F9FD] flex items-start justify-between gap-3 text-[13px]"
            >
              <div className="space-y-1">
                <p className="font-[600] text-[#292A33]">
                  {addr.receiver}{" "}
                  <span className="font-normal text-[#6F7285] faNum">
                    — {addr.phoneNumber}
                  </span>
                </p>
                <p className="text-[#6F7285]">
                  {addr.province ? `${addr.province}، ` : ""}
                  {addr.city}، {addr.address1}
                </p>
                {addr.zipPostalCode && (
                  <p className="text-[11px] text-[#6F7285] faNum">
                    کد پستی: {addr.zipPostalCode}
                  </p>
                )}
              </div>
              <button
                type="button"
                onClick={() => deleteAddress.mutate(addr.id)}
                className="text-[12px] text-red-500 hover:underline cursor-pointer shrink-0"
              >
                حذف
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
