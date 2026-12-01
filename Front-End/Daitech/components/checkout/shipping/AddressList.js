'use client'

import AddressCard from "./AddressCard";
import { useState } from "react";

const mockAddresses = [
    {
        id: 1,
        name: "امیرحسین صفری",
        fullAddress: "تهران میدان ولیعصر، بلوار کشاورز، نیش کیکانیان، پلاک ۳ طبقه ۳ واحد ۱۳",
        postalCode: "۶۷۱۷۶۹۷۲۵۷"
    },
    {
        id: 2,
        name: "امیرحسین صفری",
        fullAddress: "تهران میدان ولیعصر، بلوار کشاورز، نیش کیکانیان، پلاک ۵ طبقه ۲",
        postalCode: "۶۷۱۷۶۹۷۲۵۸"
    },
    {
        id: 3,
        name: "امیرحسین صفری",
        fullAddress: "تهران میدان ولیعصر، بلوار کشاورز، نیش کیکانیان، پلاک ۵ طبقه ۲",
        postalCode: "۶۷۱۷۶۹۷۲۵۸"
    }
];

const AddressList = ({ onSelect, setShowAddAddressModal }) => {
    const [selectedId, setSelectedId] = useState(mockAddresses[0].id);

    return (
        <div className="space-y-4">
            <div className="flex justify-between items-center mb-2">
                <h2 className="font-medium text-gray-800">انتخاب آدرس</h2>
                <button
                    onClick={() => setShowAddAddressModal(true)}
                    className="bg-orange-100 text-orange-500 text-sm px-3 py-1 rounded-full"
                >
                    افزودن آدرس جدید +
                </button>
            </div>
            {mockAddresses.map(address => (
                <AddressCard
                    key={address.id}
                    address={address}
                    isSelected={selectedId === address.id}
                    onSelect={() => {
                        setSelectedId(address.id);
                        onSelect(address);
                    }}
                />
            ))}
        </div>
    );
};

export default AddressList;
