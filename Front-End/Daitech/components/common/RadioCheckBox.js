'use client'

import React from 'react';
import clsx from 'clsx';
import Image from "next/image"
import checkedIcon from '@/../public/images/icon/checked.svg'
const RadioCheckbox = ({ label, description, checked, onChange }) => {
    return (
        <label className="flex items-start gap-2 cursor-pointer select-none group">
            <div
                className={clsx(
                    {
                        "w-5 h-5 rounded-md border border-gray-300 flex items-center justify-center transition-all": true,
                        "bg-orange-500 border-orange-500": checked,
                        "bg-white": !checked,
                    }
                )}
            >
                {checked && <Image src={checkedIcon} alt={'checked'}/>}
            </div>
            <div className="flex flex-col gap-[2px] text-sm">
                <span className={clsx("text-gray-900 font-normal", checked && 'text-orange-500')}>{label}</span>
                {description && <span className="text-xs text-gray-500">{description}</span>}
            </div>
            <input
                type="radio"
                checked={checked}
                onChange={onChange}
                className="hidden"
            />
        </label>
    );
};

export default RadioCheckbox;
