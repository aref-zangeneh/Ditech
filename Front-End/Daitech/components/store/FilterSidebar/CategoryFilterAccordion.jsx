'use client';

import {
    Accordion,
    AccordionSummary,
    AccordionDetails,
    FormControlLabel,
    Checkbox,
} from '@mui/material';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import SearchInput from './SearchInput';

const CATEGORIES = ['پروژکتور خانگی', 'پروژکتور سالنی', 'پروژکتور اداری'];

const CategoryFilterAccordion = ({ selected = [], onChange }) => {
    const toggle = (cat) => {
        const updated = selected.includes(cat)
            ? selected.filter((c) => c !== cat)
            : [...selected, cat];
        onChange(updated);
    };

    return (
        <Accordion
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
                <SearchInput placeholder="جستجو..." />

                {CATEGORIES.map((cat) => (
                    <FormControlLabel
                        key={cat}
                        control={
                            <Checkbox
                                size="small"
                                checked={selected.includes(cat)}
                                onChange={() => toggle(cat)}
                            />
                        }
                        label={<span className="text-sm text-gray-700">{cat}</span>}
                        className="!mr-0 !w-full"
                    />
                ))}
            </AccordionDetails>
        </Accordion>
    );
};

export default CategoryFilterAccordion;
