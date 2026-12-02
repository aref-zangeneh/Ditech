'use client';

import { useState } from 'react';
import {
    Accordion,
    AccordionSummary,
    AccordionDetails,
    FormControlLabel,
    Checkbox,
} from '@mui/material';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import SearchInput from './SearchInput';
import { useCategories, flattenCategories } from '@/hooks/useCategories';

const CategoryFilterAccordion = ({ selected = [], onChange }) => {
    const [search, setSearch] = useState('');
    const { data: categoryTree = [], isLoading } = useCategories();
    const allCategories = flattenCategories(categoryTree);

    const visibleCategories = search.trim()
        ? allCategories.filter((c) => c.name.includes(search.trim()))
        : allCategories;

    const toggle = (catName) => {
        const updated = selected.includes(catName)
            ? selected.filter((c) => c !== catName)
            : [...selected, catName];
        onChange(updated);
    };

    return (
        <Accordion
            defaultExpanded
            disableGutters
            elevation={0}
            square={false}
            className="!rounded-xl !bg-white !shadow-[0_4px_12px_rgba(0,0,0,0.03)] !border !border-gray-200 !before:content-none"
            sx={{
                '&::before': {
                    display: 'none',
                },
            }}
        >
            <AccordionSummary
                expandIcon={<ExpandMoreIcon />}
                className="!text-sm !font-medium !text-gray-800"
            >
                دسته‌بندی‌ها
            </AccordionSummary>

            <AccordionDetails className="space-y-2">
                <SearchInput
                    value={search}
                    onChange={(e) => setSearch(e.target.value)}
                    placeholder="جستجو در دسته‌بندی..."
                />

                {isLoading ? (
                    <div className="text-xs text-gray-400 py-2">در حال بارگذاری...</div>
                ) : visibleCategories.length === 0 ? (
                    <div className="text-xs text-gray-400 py-2">دسته‌بندی‌ای یافت نشد</div>
                ) : (
                    visibleCategories.map((cat) => (
                        <FormControlLabel
                            key={cat.id}
                            control={
                                <Checkbox
                                    size="small"
                                    checked={selected.includes(cat.name)}
                                    onChange={() => toggle(cat.name)}
                                />
                            }
                            label={
                                <span
                                    className="text-sm text-gray-700"
                                    style={{ paddingRight: `${cat.depth * 12}px` }}
                                >
                                    {cat.name}
                                </span>
                            }
                            className="!mr-0 !w-full"
                        />
                    ))
                )}
            </AccordionDetails>
        </Accordion>
    );
};

export default CategoryFilterAccordion;
