'use client';


import CustomSwitch from "../../common/CustomSwitch.js";

const AvailabilityToggle = ({ value, onChange }) => (
    <div className="flex justify-between items-center px-4 py-2 bg-white rounded-xl border border-gray-200 shadow-sm">
        <span className="text-sm text-gray-700">فقط محصولات دارای گارانتی</span>
        <CustomSwitch
            checked={value}
            onChange={(e) => onChange(e.target.checked)}
        />
    </div>
);

export default AvailabilityToggle;
