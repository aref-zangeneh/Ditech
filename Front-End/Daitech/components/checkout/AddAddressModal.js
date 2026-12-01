'use client'

import {useState} from 'react';
import CustomModal from "../common/Modal";
import InputWrapper from "../common/inputs/InputWrapper";
import CustomInput from "../common/inputs/CustomTextInput";
import LocationOnIcon from '@mui/icons-material/LocationOn';
import LeafletMap from "../common/LeafletMap";

const AddAddressModal = ({open, onClose, setShowLocationModal, location = null}) => {
    const [form, setForm] = useState({
        firstName: '',
        lastName: '',
        nationalId: '',
        phone: '',
        state: '',
        city: '',
        address: '',
        postalCode: '',
        unit: '',
        plaque: '',
    });

    const handleChange = (field) => (e) => {
        setForm({...form, [field]: e.target.value});
    };

    const handleSubmit = () => {
        console.log("Form submitted:", form);
        onClose(); // Close modal after save
    };

    return (
        <CustomModal open={open} onClose={onClose} title="افزودن آدرس">
            <div className="space-y-6">

                {/* Location map selection block */}

                {location
                    ? <div className={'grid grid-cols-3 w-full gap-4'}>
                        <LeafletMap viewOnly className={'rounded-lg col-span-2 h-40'}
                                    position={location}/>
                        <div
                            className="col-span-1 bg-orange-50 p-4 rounded-xl flex items-center h-40 justify-center cursor-pointer"
                            onClick={() => setShowLocationModal(true)}>
                            <LocationOnIcon className="text-orange-500 ml-2"/>
                            <span className="text-orange-500 font-medium text-sm">انتخاب موقعیت مکانی</span>
                        </div>
                    </div>
                    : <div className="bg-orange-50 p-4 rounded-xl flex items-center h-40 justify-center cursor-pointer"
                           onClick={() => setShowLocationModal(true)}>
                        <LocationOnIcon className="text-orange-500 ml-2"/>
                        <span className="text-orange-500 font-medium text-sm">تغییر موقعیت مکانی</span>
                    </div>
                }
                {/* Recipient Info */}
                <h4 className="text-right font-medium text-gray-700">مشخصات گیرنده</h4>
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                    <InputWrapper label="نام">
                        <CustomInput value={form.firstName} onChange={handleChange('firstName')}
                                     placeholder="مثال: امیرحسین"/>
                    </InputWrapper>
                    <InputWrapper label="نام خانوادگی">
                        <CustomInput value={form.lastName} onChange={handleChange('lastName')}
                                     placeholder="مثال: صفری"/>
                    </InputWrapper>
                    <InputWrapper label="کد ملی">
                        <CustomInput value={form.nationalId} onChange={handleChange('nationalId')}
                                     placeholder="مثال: 1234567890"/>
                    </InputWrapper>
                    <InputWrapper label="شماره تلفن">
                        <CustomInput value={form.phone} onChange={handleChange('phone')}
                                     placeholder="مثال: 09123456789"/>
                    </InputWrapper>
                </div>

                {/* Address Details */}
                <h4 className="text-right font-medium text-gray-700">جزئیات آدرس</h4>
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                    <InputWrapper label="استان">
                        <CustomInput value={form.state} onChange={handleChange('state')}
                                     placeholder="استان را وارد کنید"/>
                    </InputWrapper>
                    <InputWrapper label="شهر">
                        <CustomInput value={form.city} onChange={handleChange('city')} placeholder="شهر را وارد کنید"/>
                    </InputWrapper>
                </div>

                <InputWrapper label="آدرس">
                    <CustomInput value={form.address} onChange={handleChange('address')} placeholder="آدرس دقیق"/>
                </InputWrapper>

                <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
                    <InputWrapper label="پلاک">
                        <CustomInput value={form.plaque} onChange={handleChange('plaque')}/>
                    </InputWrapper>
                    <InputWrapper label="واحد">
                        <CustomInput value={form.unit} onChange={handleChange('unit')}/>
                    </InputWrapper>
                    <InputWrapper label="کد پستی">
                        <CustomInput value={form.postalCode} onChange={handleChange('postalCode')}/>
                    </InputWrapper>
                </div>

                {/* Submit */}
                <button
                    onClick={handleSubmit}
                    className="w-full bg-orange-500 hover:bg-orange-600 text-white font-medium py-3 rounded-xl transition duration-200"
                >
                    ثبت آدرس
                </button>
            </div>
        </CustomModal>
    );
};

export default AddAddressModal;
