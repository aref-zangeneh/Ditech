"use client";

import React, { useMemo, useState } from "react";
import {
  useAddresses,
  useCreateAddress,
  useUpdateAddress,
  useSetDefaultAddress,
  useDeleteAddress,
} from "@/hooks/useCheckout";
import AddressForm, {
  EMPTY_ADDRESS_FORM,
  validateAddressForm,
} from "../../../components/checkout/AddressForm";
import {
  DEMO_ADDRESSES,
  toPersianDigits,
} from "../../../components/profile/profileDemoData";

function PlusOrangeIcon() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path d="M12 5V19M5 12H19" stroke="#F57313" strokeWidth="1.8" strokeLinecap="round" />
    </svg>
  );
}

function LocationEditIcon() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path
        d="M12 20.5C12 20.5 18 15.3 18 10.2C18 6.89 15.31 4.2 12 4.2C8.69 4.2 6 6.89 6 10.2C6 15.3 12 20.5 12 20.5Z"
        stroke="#F57313"
        strokeWidth="1.6"
        strokeLinejoin="round"
      />
      <circle cx="12" cy="10.2" r="2.1" stroke="#F57313" strokeWidth="1.6" />
    </svg>
  );
}

function TrashIcon() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <path
        d="M4 7H20M9 7V5C9 4.45 9.45 4 10 4H14C14.55 4 15 4.45 15 5V7M6 7L7 19C7.05 19.55 7.5 20 8.05 20H15.95C16.5 20 16.95 19.55 17 19L18 7"
        stroke="#6F7285"
        strokeWidth="1.6"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

function DefaultCheckbox({ checked }) {
  if (checked) {
    return (
      <span className="w-[22px] h-[22px] rounded-[6px] bg-[#F57313] flex items-center justify-center shrink-0">
        <svg width="14" height="14" viewBox="0 0 16 16" fill="none" aria-hidden="true">
          <path
            d="M3.5 8.2L6.5 11.2L12.5 5.2"
            stroke="#FFFFFF"
            strokeWidth="2"
            strokeLinecap="round"
            strokeLinejoin="round"
          />
        </svg>
      </span>
    );
  }
  return (
    <span className="w-[22px] h-[22px] rounded-[6px] bg-[#E6E7EF] border border-[#D4D6E4] flex items-center justify-center shrink-0" />
  );
}

function MinimalMapPreview({ city = "تهران" }) {
  return (
    <div className="w-full md:w-[250px] min-h-[160px] md:min-h-[210px] shrink-0 rounded-[16px] bg-[#F1F1FB] relative overflow-hidden flex items-center justify-center">
      {/* Subtle architectural street grid inside Figma #F1F1FB map container */}
      <svg
        viewBox="0 0 250 210"
        className="absolute inset-0 w-full h-full opacity-55"
        fill="none"
        aria-hidden="true"
      >
        <path d="M0 45H250M0 115H250M0 175H250" stroke="#E0E2F2" strokeWidth="6" />
        <path d="M55 0V210M135 0V210M205 0V210" stroke="#E0E2F2" strokeWidth="6" />
        <path d="M18 195L232 25" stroke="#E6E7EF" strokeWidth="4" />
        <rect x="70" y="60" width="48" height="38" rx="6" fill="#E7E8F5" />
        <rect x="150" y="130" width="42" height="32" rx="6" fill="#E7E8F5" />
      </svg>

      <div className="relative z-10 flex flex-col items-center gap-1.5">
        <span className="w-[40px] h-[40px] rounded-full bg-[#FFF3EB] border border-[#F57313]/30 flex items-center justify-center shadow-xs">
          <LocationEditIcon />
        </span>
        <span className="px-2.5 py-0.5 rounded-full bg-white/90 text-[11px] text-[#6F7285] border border-[#E6E7EF]">
          {city || "تهران"}
        </span>
      </div>
    </div>
  );
}

const Addresses = ({ demoMode = false, demoState = "filled" }) => {
  const { data: apiAddresses = [], isLoading } = useAddresses();
  const createAddress = useCreateAddress();
  const updateAddress = useUpdateAddress();
  const setDefaultAddress = useSetDefaultAddress();
  const deleteAddress = useDeleteAddress();

  const [demoList, setDemoList] = useState(() =>
    demoState === "empty" ? [] : DEMO_ADDRESSES
  );
  const [defaultAddressId, setDefaultAddressId] = useState(
    DEMO_ADDRESSES[0]?.id || null
  );
  const [modalOpen, setModalOpen] = useState(false);
  const [editingId, setEditingId] = useState(null);
  const [form, setForm] = useState(EMPTY_ADDRESS_FORM);
  const [error, setError] = useState("");

  const addresses = useMemo(() => {
    if (demoMode) {
      return demoState === "empty" && demoList === DEMO_ADDRESSES
        ? []
        : demoList;
    }
    return apiAddresses;
  }, [demoMode, demoState, demoList, apiAddresses]);

  const effectiveDefaultId = useMemo(() => {
    if (!addresses.length) return null;
    if (addresses.some((a) => a.id === defaultAddressId)) {
      return defaultAddressId;
    }
    const marked = addresses.find((a) => a.isDefault);
    return marked ? marked.id : addresses[0].id;
  }, [addresses, defaultAddressId]);

  const openAddModal = () => {
    setEditingId(null);
    setForm(EMPTY_ADDRESS_FORM);
    setError("");
    setModalOpen(true);
  };

  const openEditModal = (addr) => {
    setEditingId(addr.id);
    setForm({
      ...EMPTY_ADDRESS_FORM,
      buyerType: addr.buyerType || (addr.company ? "legal" : "individual"),
      firstName: addr.firstName || "",
      lastName: addr.lastName || "",
      nationalCode: addr.nationalCode || "",
      phoneNumber: addr.phoneNumber || "",
      landlinePhone: addr.landlinePhone || "",
      company: addr.company || "",
      economicCode: addr.economicCode || "",
      companyNationalId: addr.companyNationalId || "",
      registrationNumber: addr.registrationNumber || "",
      province: addr.province || "تهران",
      city: addr.city || "تهران",
      address1: addr.address1 || "",
      plaque: addr.plaque || "",
      unit: addr.unit || "",
      zipPostalCode: addr.zipPostalCode || "",
    });
    setError("");
    setModalOpen(true);
  };

  const handleSelectDefault = (id) => {
    setDefaultAddressId(id);
    if (!demoMode) {
      setDefaultAddress.mutate(id);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError("");

    const validationError = validateAddressForm({ ...form, buyerType: "individual" });
    if (validationError) {
      setError(validationError);
      return;
    }

    const composedAddress = [
      form.address1.trim(),
      form.plaque?.trim() ? `پلاک ${form.plaque.trim()}` : "",
      form.unit?.trim() ? `واحد ${form.unit.trim()}` : "",
    ]
      .filter(Boolean)
      .join("، ");

    if (demoMode) {
      if (editingId) {
        setDemoList((prev) =>
          prev.map((a) =>
            a.id === editingId
              ? { ...a, ...form, buyerType: "individual", address1: composedAddress }
              : a
          )
        );
      } else {
        const newId = Date.now();
        const created = {
          id: newId,
          ...form,
          buyerType: "individual",
          address1: composedAddress,
          isDefault: demoList.length === 0,
        };
        setDemoList((prev) => [created, ...prev]);
        if (demoList.length === 0) setDefaultAddressId(newId);
      }
      setModalOpen(false);
      setForm(EMPTY_ADDRESS_FORM);
      return;
    }

    const payload = {
      firstName: form.firstName.trim(),
      lastName: form.lastName.trim(),
      phoneNumber: form.phoneNumber.trim(),
      city: form.city.trim(),
      province: form.province.trim(),
      address1: composedAddress,
      zipPostalCode: form.zipPostalCode.trim(),
      buyerType: "individual",
      nationalCode: form.nationalCode.trim(),
      landlinePhone: form.landlinePhone.trim(),
    };

    try {
      if (editingId) {
        await updateAddress.mutateAsync({ id: editingId, ...payload });
      } else {
        await createAddress.mutateAsync(payload);
      }
      setModalOpen(false);
      setForm(EMPTY_ADDRESS_FORM);
    } catch (err) {
      setError(err?.response?.data?.message || "خطا در ثبت آدرس");
    }
  };

  const handleDelete = (id) => {
    if (demoMode) {
      setDemoList((prev) => prev.filter((a) => a.id !== id));
      return;
    }
    deleteAddress.mutate(id);
  };

  return (
    <div className="w-full flex flex-col gap-[24px] yekanImp" dir="rtl">
      {/* Header Row — Exact Figma 687:8828 */}
      <div className="flex flex-wrap items-center justify-between gap-[18px] w-full">
        <h1 className="text-[18px] font-[600] text-[#292A33] leading-none">
          آدرس‌ها
        </h1>
        <button
          type="button"
          onClick={openAddModal}
          className="bg-[#FFF3EB] hover:bg-[#FFE4D1] text-[#F57313] rounded-full px-[12px] py-[6px] inline-flex items-center gap-[5px] text-[13px] font-[400] transition-colors cursor-pointer"
        >
          <PlusOrangeIcon />
          <span>افزودن آدرس جدید</span>
        </button>
      </div>

      {/* Loading */}
      {!demoMode && isLoading ? (
        <div className="py-16 text-center text-[#6F7285] text-[13px]">
          در حال دریافت آدرس‌ها...
        </div>
      ) : addresses.length === 0 ? (
        /* Empty State — Exact Figma 687:9017 */
        <div className="flex-1 min-h-[380px] flex flex-col items-center justify-center gap-[24px] py-10">
          <img
            src="/images/profile/empty-addresses.svg"
            alt="هنوز هیچ آدرسی ثبت نکرده‌اید"
            className="w-[128px] h-[128px] object-contain"
          />
          <p className="text-[13px] font-[400] text-[#292A33] text-center">
            هنوز هیچ آدرسی ثبت نکرده‌اید!
          </p>
        </div>
      ) : (
        /* Filled Address Rows — Exact Figma 687:8827 */
        <div className="flex flex-col gap-[24px] w-full">
          {addresses.map((addr, index) => {
            const isDefault = addr.id === effectiveDefaultId;
            const recipientName =
              `${addr.firstName || ""} ${addr.lastName || ""}`.trim() ||
              "گیرنده";

            return (
              <React.Fragment key={addr.id}>
                <div className="flex flex-col md:flex-row gap-[18px] items-stretch w-full">
                  {/* Right Content Column */}
                  <div className="flex-1 min-w-0 flex flex-col gap-[20px] items-start justify-between">
                    <div className="w-full flex flex-col gap-[10px] text-right">
                      <div className="flex flex-col gap-[2px]">
                        <span className="text-[11px] leading-[20px] text-[#6F7285]">
                          گیرنده
                        </span>
                        <span className="text-[13px] text-[#292A33]">
                          {recipientName}
                          {addr.company ? ` (${addr.company})` : ""}
                        </span>
                      </div>

                      <div className="flex flex-col gap-[2px]">
                        <span className="text-[11px] leading-[20px] text-[#6F7285]">
                          آدرس پستی
                        </span>
                        <p className="text-[13px] leading-[28px] text-[#292A33]">
                          {addr.address1}
                        </p>
                      </div>

                      {addr.zipPostalCode && (
                        <div className="flex flex-col gap-[2px]">
                          <span className="text-[11px] leading-[20px] text-[#6F7285]">
                            کد پستی
                          </span>
                          <span className="text-[13px] text-[#292A33] faNum">
                            {toPersianDigits(addr.zipPostalCode)}
                          </span>
                        </div>
                      )}
                    </div>

                    {/* Edit Pill Button */}
                    <button
                      type="button"
                      onClick={() => openEditModal(addr)}
                      className="bg-[#FFF3EB] hover:bg-[#FFE4D1] text-[#F57313] rounded-full px-[12px] py-[6px] inline-flex items-center gap-[5px] text-[13px] font-[400] transition-colors cursor-pointer"
                    >
                      <LocationEditIcon />
                      <span>ویرایش</span>
                    </button>

                    {/* Default Checkbox + Delete Button Row */}
                    <div className="w-full flex items-center justify-between gap-[12px]">
                      <button
                        type="button"
                        onClick={() => handleSelectDefault(addr.id)}
                        className="inline-flex items-center gap-[10px] text-right cursor-pointer"
                      >
                        <DefaultCheckbox checked={isDefault} />
                        <span
                          className={
                            isDefault
                              ? "text-[14px] font-[600] text-[#F57313]"
                              : "text-[13px] font-[400] text-[#292A33]"
                          }
                        >
                          انتخاب به عنوان آدرس پیش‌فرض
                        </span>
                      </button>

                      <button
                        type="button"
                        onClick={() => handleDelete(addr.id)}
                        disabled={deleteAddress.isPending}
                        aria-label="حذف آدرس"
                        title="حذف آدرس"
                        className="w-[37px] h-[37px] shrink-0 rounded-[10px] bg-[#F1F1FB] border border-[#E6E7EF] hover:bg-red-50 hover:border-red-200 flex items-center justify-center transition-colors cursor-pointer"
                      >
                        <TrashIcon />
                      </button>
                    </div>
                  </div>

                  {/* Left Map Preview Box (250px wide on desktop) */}
                  <MinimalMapPreview city={addr.city || addr.province} />
                </div>

                {index < addresses.length - 1 && (
                  <div className="w-full h-px bg-[#E6E7EF]" />
                )}
              </React.Fragment>
            );
          })}
        </div>
      )}

      {/* Add / Edit Address Modal */}
      {modalOpen && (
        <div
          className="fixed inset-0 z-50 bg-black/40 backdrop-blur-[2px] flex items-center justify-center p-4"
          onClick={() => setModalOpen(false)}
        >
          <div
            className="w-full max-w-[680px] max-h-[90vh] overflow-y-auto bg-white rounded-[20px] border border-[#E6E7EF] p-5 shadow-xl"
            onClick={(e) => e.stopPropagation()}
          >
            <div className="flex items-center justify-between mb-4">
              <h2 className="text-[16px] font-[600] text-[#292A33]">
                {editingId ? "ویرایش آدرس" : "افزودن آدرس جدید"}
              </h2>
              <button
                type="button"
                onClick={() => setModalOpen(false)}
                aria-label="بستن"
                className="w-[34px] h-[34px] rounded-[10px] border border-[#E6E7EF] flex items-center justify-center text-[#6F7285] hover:text-[#292A33] cursor-pointer"
              >
                <svg width="16" height="16" viewBox="0 0 16 16" fill="none" aria-hidden="true">
                  <path d="M4 4L12 12M12 4L4 12" stroke="currentColor" strokeWidth="1.6" strokeLinecap="round" />
                </svg>
              </button>
            </div>

            <AddressForm
              value={form}
              onChange={setForm}
              onSubmit={handleSubmit}
              isPending={createAddress.isPending || updateAddress.isPending}
              error={error}
              mode="shipping"
              title={editingId ? "ویرایش اطلاعات گیرنده و نشانی" : "ثبت اطلاعات گیرنده و نشانی جدید"}
              submitLabel={editingId ? "ذخیره تغییرات" : "ثبت آدرس"}
              compact
            />
          </div>
        </div>
      )}
    </div>
  );
};

export default Addresses;
