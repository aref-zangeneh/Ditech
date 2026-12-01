'use client';

import { useState } from 'react';
import RadioCheckbox from '@/../components/common/RadioCheckbox'; // assuming this is your shared component

const PaymentMethod = () => {
    const [paymentType, setPaymentType] = useState('online');
    const [selectedGateway, setSelectedGateway] = useState('mellat');
    const [useWallet, setUseWallet] = useState(false);
    const [useInstallment, setUseInstallment] = useState(false);

    const gateways = [
        {
            id: 'mellat',
            name: 'پرداخت ملت',
            icon: '/icons/mellat.svg',
        },
        {
            id: 'saman',
            name: 'سامان کیش',
            icon: '/icons/saman.svg',
        },
    ];

    return (
        <section className="bg-white p-4 rounded-2xl border border-gray-200 space-y-6">
            <h3 className="text-gray-700 font-medium">نحوه پرداخت</h3>

            {/* نوع پرداخت: درگاه آنلاین */}
            <RadioCheckbox
                name="paymentType"
                checked={paymentType === 'online'}
                onChange={() => setPaymentType('online')}
                label={
                    <div className="flex flex-col text-right">
                        <span className="text-sm text-orange-600 font-medium">درگاه‌های پرداخت آنلاین</span>
                        <span className="text-xs text-gray-500">جهت پرداخت، یکی از درگاه‌های زیر را انتخاب کنید</span>
                    </div>
                }
            />

            {/* لیست درگاه‌ها */}
            <div className="flex gap-2 pr-6">
                {gateways.map((gw) => (
                    <button
                        key={gw.id}
                        className={`flex items-center gap-2 px-3 py-2 border rounded-xl transition text-sm
              ${selectedGateway === gw.id ? 'border-orange-500 bg-orange-50 text-orange-600' : 'border-gray-300 text-gray-600'}
            `}
                        onClick={() => setSelectedGateway(gw.id)}
                        type="button"
                    >
                        <img src={gw.icon} alt={gw.name} className="w-5 h-5" />
                        {gw.name}
                    </button>
                ))}
            </div>

            {/* کیف پول */}
            <RadioCheckbox
                name="useWallet"
                checked={useWallet}
                onChange={() => setUseWallet(!useWallet)}
                label={
                    <div className="flex flex-col text-right">
                        <span className="text-sm font-medium">استفاده از کیف پول</span>
                        <span className="text-xs text-gray-500">موجودی: ۱۳۰,۰۰۰ تومان</span>
                    </div>
                }
            />

            {/* اقساطی */}
            <RadioCheckbox
                name="useInstallment"
                checked={useInstallment}
                onChange={() => setUseInstallment(!useInstallment)}
                label={
                    <div className="flex flex-col text-right">
                        <span className="text-sm font-medium">پرداخت اقساطی</span>
                        <span className="text-xs text-gray-500">پرداخت در ۳ قسط بدون پیش‌پرداخت</span>
                    </div>
                }
                icon={<img src="/icons/snapp-pay.svg" alt="snapp pay" className="w-16" />}
            />
        </section>

    );
};

export default PaymentMethod;
