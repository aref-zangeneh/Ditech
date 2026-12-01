'use client';

const InputWrapper = ({ label, error, children }) => {
    return (
        <div className="flex flex-col gap-1 w-full">
            {label && <label className="text-sm text-gray-600">{label}</label>}
            {children}
            {error && <span className="text-xs text-red-500 mt-1">{error}</span>}
        </div>
    );
};

export default InputWrapper;
