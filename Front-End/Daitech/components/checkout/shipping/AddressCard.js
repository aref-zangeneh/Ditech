'use client'

import RadioCheckbox from "../../common/RadioCheckBox";
import Image from "next/image";
import locationIcon from "@/../public/images/icon/location.svg";

const AddressCard = ({ address, isSelected, onSelect }) => {
    return (
        <div
            className="flex gap-4 p-4 border border-gray-200 rounded-xl bg-white items-start"
        >

            <div className="flex justify-between items-center mb-1">
                <RadioCheckbox
                    checked={isSelected}
                    onChange={onSelect}
                    styleOverride
                />
            </div>
            {/*<div className="flex-0 w-28 h-28 bg-gray-100 rounded-md"/>*/}
            <div className="flex-1">
                <span className="text-sm text-gray-500">گیرنده</span>
                <div className="text-sm text-gray-600 font-medium">{address.name}</div>
                <div className="text-sm text-gray-500 mt-1">{address.fullAddress}</div>
                <div className="text-sm text-gray-500 mt-1">کدپستی: {address.postalCode}</div>
                <button
                    className="mt-2 flex items-center text-orange-500 text-sm gap-1 bg-orange-100 px-3 py-1 rounded-full">
                    <Image src={locationIcon} width={16} height={16} alt="loc"/>
                    ویرایش
                </button>
            </div>

        </div>
    );
};

export default AddressCard;
