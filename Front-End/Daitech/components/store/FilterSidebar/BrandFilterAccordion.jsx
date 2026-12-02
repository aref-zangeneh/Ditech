'use client'

import { useState } from 'react';
import {
    Accordion,
    AccordionSummary,
    AccordionDetails,
    Checkbox,
    FormControlLabel,
    Typography,
    InputBase,
    Box,
} from '@mui/material';
import KeyboardArrowDownIcon from '@mui/icons-material/KeyboardArrowDown';
import SearchIcon from '@mui/icons-material/Search';
import { useBrands } from '@/hooks/useBrands';

const BrandFilterAccordion = ({ selected = [], onChange }) => {
    const [search, setSearch] = useState('');
    const { data: brands = [], isLoading } = useBrands();

    const visibleBrands = search.trim()
        ? brands.filter((b) => b.name.includes(search.trim()))
        : brands;

    const handleToggle = (brandName) => {
        if (selected.includes(brandName)) {
            onChange(selected.filter((item) => item !== brandName));
        } else {
            onChange([...selected, brandName]);
        }
    };

    return (
        <Accordion
            defaultExpanded
            disableGutters
            elevation={0}
            className="rounded-xl border border-gray-200 overflow-hidden bg-white"
        >
            <AccordionSummary
                expandIcon={<KeyboardArrowDownIcon className="text-gray-400" />}
                className="px-4 py-3 text-right"
            >
                <Typography className="text-sm font-medium text-gray-800 yekanImp">
                    برندها
                </Typography>
            </AccordionSummary>

            <AccordionDetails className="px-4 pt-0 pb-4 space-y-2">
                <Box className="flex items-center bg-[#f4f4fc] rounded-md px-3 py-1.5">
                    <InputBase
                        value={search}
                        onChange={(e) => setSearch(e.target.value)}
                        placeholder="جستجو در برندها..."
                        className="flex-1 text-xs text-gray-700 yekanImp"
                        inputProps={{ dir: 'rtl' }}
                    />
                    <SearchIcon fontSize="small" className="text-gray-400" />
                </Box>

                {isLoading ? (
                    <Typography className="text-xs text-gray-400 py-2 yekanImp">
                        در حال بارگذاری برندها...
                    </Typography>
                ) : visibleBrands.length === 0 ? (
                    <Typography className="text-xs text-gray-400 py-2 yekanImp">
                        برندی یافت نشد.
                    </Typography>
                ) : (
                    <div className="space-y-1 max-h-56 overflow-y-auto pr-1">
                        {visibleBrands.map((brand) => (
                            <div key={brand.id} className="flex items-center justify-between">
                                <FormControlLabel
                                    control={
                                        <Checkbox
                                            size="small"
                                            checked={selected.includes(brand.name)}
                                            onChange={() => handleToggle(brand.name)}
                                            sx={{
                                                color: '#cbd5e1',
                                                '&.Mui-checked': {
                                                    color: '#f97316',
                                                },
                                            }}
                                        />
                                    }
                                    label={
                                        <span className="text-sm text-gray-700 yekanImp">
                                            {brand.name}
                                        </span>
                                    }
                                    className="w-full justify-between flex-row-reverse m-0"
                                />
                                {brand.productCount > 0 && (
                                    <span className="text-[11px] text-gray-400 faNum">
                                        ({brand.productCount})
                                    </span>
                                )}
                            </div>
                        ))}
                    </div>
                )}
            </AccordionDetails>
        </Accordion>
    );
};

export default BrandFilterAccordion;
