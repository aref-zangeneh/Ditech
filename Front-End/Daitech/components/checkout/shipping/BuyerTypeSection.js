'use client'

import { useEffect, useState } from 'react';
import RadioCheckbox from '../../common/RadioCheckBox';
// import { FaPen } from 'react-icons/fa6';

const BuyerTypeSection = () => {
    const [buyerType, setBuyerType] = useState('legal'); // 'natural' | 'legal'
    const [profile, setProfile] = useState(null); // simulate API data

    useEffect(() => {
        // Simulate API call
        setTimeout(() => {
            setProfile({
                natural: {
                    name: 'علی رضایی',
                    nationalId: '۰۰۱۲۳۴۵۶۷۸',
                },
                legal: {
                    name: 'شرکت دایتک',
                    nationalId: '۱۴۰۰۱۲۳۴۵۶۷',
                    economicCode: '۴۱۱۱۲۳۴۵۶۷۸۹',
                    representative: 'علی رضایی',
                },
            });
        }, 500);
    }, []);

    const handleTypeChange = (type) => setBuyerType(type);

    return (
        <div className="bg-white rounded-xl p-6 space-y-6">
            <div className="flex flex-col gap-4">
                <RadioCheckbox
                    label="خریدار حقیقی"
                    description="خرید به‌نام خودم"
                    checked={buyerType === 'natural'}
                    onChange={() => handleTypeChange('natural')}
                />

                {profile?.natural && buyerType === 'natural' && (
                    <div className="bg-gray-50 rounded-xl p-4 flex flex-col gap-2 border border-gray-200">
                        <div className="flex justify-between items-center text-sm">
                            <span className="text-gray-700">{profile.natural.name}</span>
                            <span className="text-gray-500">خریدار</span>
                        </div>
                        <div className="flex justify-between items-center text-sm">
                            <span className="text-gray-700">{profile.natural.nationalId}</span>
                            <span className="text-gray-500">شناسه ملی</span>
                        </div>
                        <button className="text-orange-500 text-xs self-end flex items-center gap-1">
                            {/*<FaPen className="w-3 h-3" />*/}
                            ویرایش اطلاعات
                        </button>
                    </div>
                )}

                <RadioCheckbox
                    label="خریدار حقوقی"
                    description="خرید برای شرکت یا سازمان"
                    checked={buyerType === 'legal'}
                    onChange={() => handleTypeChange('legal')}
                />

                {profile?.legal && buyerType === 'legal' && (
                    <div className="bg-gray-50 rounded-xl p-4 flex flex-col gap-2 border border-gray-200">
                        <div className="grid grid-cols-2 md:grid-cols-4 gap-4 text-sm">
                            <div className="flex justify-between">
                                <span className="text-gray-700">{profile.legal.nationalId}</span>
                                <span className="text-gray-500">شناسه ملی</span>
                            </div>
                            <div className="flex justify-between">
                                <span className="text-gray-700">{profile.legal.economicCode}</span>
                                <span className="text-gray-500">کد اقتصادی</span>
                            </div>
                            <div className="flex justify-between">
                                <span className="text-gray-700">{profile.legal.name}</span>
                                <span className="text-gray-500">نام شرکت</span>
                            </div>
                            <div className="flex justify-between">
                                <span className="text-gray-700">{profile.legal.representative}</span>
                                <span className="text-gray-500">خریدار</span>
                            </div>
                        </div>
                        <button className="text-orange-500 text-xs self-end flex items-center gap-1">
                            {/*<FaPen className="w-3 h-3" />*/}
                            ویرایش اطلاعات
                        </button>
                    </div>
                )}

                {!profile?.legal && (
                    <div className="flex justify-end">
                        <button className="flex items-center gap-2 text-orange-500 bg-orange-50 px-3 py-1 rounded-full text-xs font-medium">
                            <span className="text-lg">+</span>
                            افزودن اطلاعات خریدار حقوقی
                        </button>
                    </div>
                )}
            </div>
        </div>
    );
};

export default BuyerTypeSection;
