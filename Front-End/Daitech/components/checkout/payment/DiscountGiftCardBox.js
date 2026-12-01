'use client';

import {useState} from 'react';

const DiscountGiftCardBox = () => {
    const [discountCode, setDiscountCode] = useState('');
    const [giftCard, setGiftCard] = useState('');
    const [messages, setMessages] = useState([]);

    const handleDiscountApply = () => {
        // Simulated logic
        if (discountCode.trim().toLowerCase() === 'daitech') {
            setMessages((prev) => [...prev, {
                type: 'success',
                text: 'کد تخفیف اعمال شد. مبلغ ۲۰۰,۰۰۰ تومان از مجموع سفارش شما کسر شد!'
            }]);
        } else {
            setMessages((prev) => [...prev, {type: 'error', text: 'کد تخفیف معتبر نیست.'}]);
        }
        setDiscountCode('');
    };

    const handleGiftCardApply = () => {
        if (giftCard.trim()) {
            setMessages((prev) => [...prev, {
                type: 'success',
                text: 'کارت هدیه اعمال شد. مبلغ ۲۰۰,۰۰۰ تومان اعتبار کارت هدیه از سفارش شما کسر شد!'
            }]);
        }
        setGiftCard('');
    };
    const [added, setAdded] = useState(false);
    return (
        <section className="bg-white p-4 rounded-2xl border border-gray-200 space-y-6">
            <div className={'flex justify-start items-center gap-2'}>
                <h3 className="text-gray-700 font-medium">کد تخفیف یا کارت هدیه دارید؟</h3>
                {!added && <button onClick={() => setAdded(true)}
                                   className={'rounded-full bg-orange-100 px-2 py-1 text-orange-500 text-sm'}>
                    افزودن+
                </button>}
            </div>
            {added && <>
                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    {/* Gift Card */}
                    <div className="space-y-2">
                        <p className="text-sm text-gray-500 text-right">کارت هدیه را وارد نمایید</p>
                        <button
                            type="button"
                            onClick={handleGiftCardApply}
                            className="w-full border border-gray-200 text-orange-500 hover:text-orange-600 rounded-xl py-2 text-sm font-medium transition"
                        >
                            انتخاب یا افزودن کارت هدیه
                        </button>
                    </div>

                    {/* Discount Code */}
                    <div className="space-y-2">
                        <p className="text-sm text-gray-500 text-right">کد تخفیف را وارد نمایید</p>
                        <div className="flex items-center gap-2">
                            <input
                                type="text"
                                value={discountCode}
                                onChange={(e) => setDiscountCode(e.target.value)}
                                placeholder=""
                                className="flex-1 bg-gray-50 border border-gray-200 rounded-xl px-4 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-orange-500"
                            />
                            <button
                                type="button"
                                onClick={handleDiscountApply}
                                className="bg-white border border-orange-500 text-orange-500 hover:bg-orange-50 rounded-xl px-4 py-2 text-sm font-medium transition"
                            >
                                بررسی
                            </button>
                        </div>
                    </div>
                </div>
                <div className="space-y-1 text-sm text-right">
                    {messages.map((msg, i) => (
                        <p
                            key={i}
                            className={`${
                                msg.type === 'success' ? 'text-green-600' : 'text-red-500'
                            }`}
                        >
                            {msg.text}
                        </p>
                    ))}
                </div>
            </>}
        </section>
    );
};

export default DiscountGiftCardBox;
