'use client';

import { useState, useEffect } from 'react';
import CartStepIndicator from '@/../components/checkout/CartStepIndicator';
import CartBasketStep from '@/../components/checkout/CartBasketStep';
import CartShippingStep from '@/../components/checkout/ShippingStep';
import CartPaymentStep from '@/../components/checkout/PaymentStep';
import CartSummary from '@/../components/checkout/cart/CartSummary';
import CartRankingBox from '@/../components/checkout/cart/CartRankingBox';
import CartUpsellSuggestions from '@/../components/checkout/cart/CartUpsellSuggestions';

import category1 from '../../../public/images/projector-category-1.png';
import category3 from '../../../public/images/projector-category-3.png';

const CartPage = () => {
    const [step, setStep] = useState('shipping');
    const [cart, setCart] = useState([]);

    useEffect(() => {
        setTimeout(() => {
            setCart([
                {
                    id: 1,
                    title: 'پروژکتور اپتوما مدل HD29',
                    image: category1,
                    price: 999000000,
                    oldPrice: 999800000,
                    quantity: 1,
                    inStock: true,
                    warranty: '۲۴ ماهه دایتک',
                },
                {
                    id: 2,
                    title: 'پروژکتور اپتوما مدل UHD38',
                    image: category3,
                    price: 899000000,
                    oldPrice: 949000000,
                    quantity: 2,
                    inStock: true,
                    warranty: '۲۴ ماهه دایتک',
                },
            ]);
        }, 300);
    }, []);

    const updateQuantity = (id, newQuantity) => { /*...*/ };
    const removeItem = (id) => { /*...*/ };

    return (
        <div className="p-4 space-y-6">
            <CartStepIndicator currentStep={step} onStepChange={setStep} />

                <div className="grid grid-cols-1 lg:grid-cols-3 gap-4">
                    <div className="lg:col-span-2">
                        {step === 'basket' && (
                        <CartBasketStep
                            cart={cart}
                            onUpdateQuantity={updateQuantity}
                            onRemove={removeItem}
                        />
                        )}
                        {step === 'shipping' && <CartShippingStep />}
                        {step === 'payment' && <CartPaymentStep />}
                    </div>
                    <div className="space-y-4">
                        <CartSummary cart={cart} />
                        <CartRankingBox />
                        <CartUpsellSuggestions />
                    </div>
                </div>
        </div>
    );
};

export default CartPage;
