'use client'

import { Button } from "@mui/material";
import sortIcon from "../../public/images/icon/sort.svg";
import Image from "next/image";
import React from "react";

const SORT_OPTIONS = [
    { label: "جدیدترین", value: "latest" },
    { label: "پرفروش‌ترین", value: "bestseller" },
    { label: "ارزان‌ترین", value: "cheap" },
    { label: "گران‌ترین", value: "expensive" },
    { label: "پیشنهاد دایتک", value: "recommended" },
];

const SortTabs = ({ current, onChange }) => (
    <div className="flex flex-wrap items-center gap-2 justify-start">
        <div className={'flex flex-row justify-start items-center flex-wrap'}>
            <Image
                src={sortIcon}
                alt="sort"
                width={24}
                height={24}
                className=""
            />
            <span className="text-[16px] text-gray-900 w-fit">مرتب‌سازی بر اساس</span>
        </div>
        <div className={'flex flex-row flex-wrap justify-start items-center gap-2'}>
        {SORT_OPTIONS.map((opt) => (
            <Button
                key={opt.value}
                onClick={() => onChange(opt.value)}
                variant={current === opt.value ? "contained" : "outlined"}
                color={current === opt.value ? "warning" : "gray"}
                size="small"
                className={`rounded-xl! yekanImp text-[13px]! font-400! ${current === opt.value ? 'border-orange-500! text-white!' : 'border-gray-300! text-gray-800!'}`}
                sx={{
                    color: current === opt.value ? '#f97316': '#1F293710'
                }}
            >
                {opt.label}
            </Button>
        ))}
        </div>

    </div>
);

export default SortTabs;
