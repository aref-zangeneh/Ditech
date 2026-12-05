"use client";

import React, { useState } from "react";
import {
  useAddresses,
  useCreateAddress,
  useDeleteAddress,
} from "@/hooks/useCheckout";
import AddressForm, {
  EMPTY_ADDRESS_FORM,
  validateAddressForm,
  AddressBuyerBadge,
  AddressLegalDetails,
} from "../../../components/checkout/AddressForm";

export default function ProfileAddresses({ user }) {
  const { data: addresses = [], isLoading } = useAddresses();
  const createAddress = useCreateAddress();
  const deleteAddress = useDeleteAddress();

  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState({
    ...EMPTY_ADDRESS_FORM,
    firstName: user?.firstName || "",
    lastName: user?.lastName || "",
    phoneNumber: user?.phone || "",
  });
  const [error, setError] = useState("");

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError("");
    const validationErr = validateAddressForm(form);
    if (validationErr) {
      setError(validationErr);
      return;
    }
    try {
      await createAddress.mutateAsync(form);
      setForm({
        ...EMPTY_ADDRESS_FORM,
        firstName: user?.firstName || "",
        lastName: user?.lastName || "",
        phoneNumber: user?.phone || "",
      });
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
        <AddressForm
          value={form}
          onChange={setForm}
          onSubmit={handleSubmit}
          isPending={createAddress.isPending}
          error={error}
          title="افزودن آدرس و اطلاعات خریدار"
          submitLabel="ثبت آدرس"
        />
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
              <div className="space-y-1.5">
                <div className="flex flex-wrap items-center gap-2">
                  <AddressBuyerBadge addr={addr} />
                  <p className="font-[600] text-[#292A33]">
                    {addr.receiver}{" "}
                    <span className="font-normal text-[#6F7285] faNum">
                      — {addr.phoneNumber}
                    </span>
                  </p>
                </div>
                <AddressLegalDetails addr={addr} />
                <p className="text-[#6F7285]">
                  {addr.province ? `${addr.province}، ` : ""}
                  {addr.city}، {addr.address1}
                  {addr.address2 ? ` (${addr.address2})` : ""}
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
