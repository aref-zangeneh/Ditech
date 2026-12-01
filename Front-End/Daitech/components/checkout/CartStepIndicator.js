'use client';

const steps = [
    { key: 'basket', label: 'سبد خرید', icon: ''},
    { key: 'shipping', label: 'اطلاعات ارسال', icon: '' },
    { key: 'payment', label: 'پرداخت' ,icon: ''},
];

const CartStepIndicator = ({ currentStep, onStepChange }) => (
    <div className="flex items-center justify-center py-4">
        {steps.map((s, i) => (
            <div className={'flex flex-row justify-center items-center gap-0 w-fit'} key={i}>
                <button
                    key={s.key}
                    onClick={() => onStepChange(s.key)}
                    disabled={s.key === currentStep}
                    className={`px-4 py-2 rounded-md border text-sm w-[160px] ${
                        currentStep === s.key
                            ? 'bg-white border-gray-200 text-black'
                            : 'bg-gray-200 text-gray-600 border-gray-200'
                    }`}
                >
                    {/*<Image src={s.icon} alt={s.name} />*/}
                    {s.label}
                </button>
                { i !== steps?.length -1 &&
                    <div className={'w-[20px] h-[1px] bg-gray-200'}/>
                }
            </div>
        ))}
    </div>
);

export default CartStepIndicator;
