'use client'

import { useState } from 'react';
import CustomModal from "../common/Modal";
import LocationOnIcon from '@mui/icons-material/LocationOn';
import LeafletMap from "../common/LeafletMap";
import AddressForm, { EMPTY_ADDRESS_FORM, validateAddressForm } from "./AddressForm";
import { useCreateAddress } from "@/hooks/useCheckout";

const AddAddressModal = ({ open, onClose, setShowLocationModal, location = null, onSaved }) => {
    const createAddress = useCreateAddress();
    const [form, setForm] = useState({ ...EMPTY_ADDRESS_FORM });
    const [error, setError] = useState("");

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError("");
        const validationError = validateAddressForm(form);
        if (validationError) {
            setError(validationError);
            return;
        }
        try {
            const res = await createAddress.mutateAsync(form);
            setForm({ ...EMPTY_ADDRESS_FORM });
            if (onSaved) onSaved(res?.address);
            onClose();
        } catch (err) {
            setError(err?.response?.data?.message || "خطا در ثبت آدرس.");
        }
    };

    return (
        <CustomModal open={open} onClose={onClose} title="افزودن آدرس">
            <div className="space-y-5">
                {location ? (
                    <div className="grid grid-cols-3 w-full gap-4">
                        <LeafletMap
                            viewOnly
                            className="rounded-lg col-span-2 h-40"
                            position={location}
                        />
                        <div
                            className="col-span-1 bg-orange-50 p-4 rounded-xl flex items-center h-40 justify-center cursor-pointer"
                            onClick={() => setShowLocationModal && setShowLocationModal(true)}
                        >
                            <LocationOnIcon className="text-orange-500 ml-2" />
                            <span className="text-orange-500 font-medium text-sm">
                                تغییر موقعیت مکانی
                            </span>
                        </div>
                    </div>
                ) : setShowLocationModal ? (
                    <div
                        className="bg-orange-50 p-4 rounded-xl flex items-center h-32 justify-center cursor-pointer"
                        onClick={() => setShowLocationModal(true)}
                    >
                        <LocationOnIcon className="text-orange-500 ml-2" />
                        <span className="text-orange-500 font-medium text-sm">
                            انتخاب موقعیت مکانی روی نقشه
                        </span>
                    </div>
                ) : null}

                <AddressForm
                    value={form}
                    onChange={setForm}
                    onSubmit={handleSubmit}
                    isPending={createAddress.isPending}
                    error={error}
                    title="اطلاعات خریدار و آدرس"
                    submitLabel="ثبت آدرس"
                    compact
                />
            </div>
        </CustomModal>
    );
};

export default AddAddressModal;
