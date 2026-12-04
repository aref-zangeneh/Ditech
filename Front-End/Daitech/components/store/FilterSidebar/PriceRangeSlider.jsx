'use client';

import {
    Accordion,
    AccordionSummary,
    AccordionDetails,
    Slider,
} from '@mui/material';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';

const PriceRangeSlider = ({ min = 0, max, maxBound = 160000000, onChange }) => {
    const safeMaxBound = Number.isFinite(Number(maxBound)) && Number(maxBound) > 0
        ? Number(maxBound)
        : 160000000;
    const safeMin = Math.max(0, Math.min(Number(min) || 0, safeMaxBound));
    const safeMax = max === undefined || max === null || Number(max) <= 0
        ? safeMaxBound
        : Math.max(safeMin, Math.min(Number(max), safeMaxBound));

    const handleSlider = (_, val) => {
        onChange({ min: val[0], max: val[1] });
    };

    return (
        <Accordion
            disableGutters
            elevation={0}
            square={false}
            className="!rounded-xl !bg-white !shadow-[0_4px_12px_rgba(0,0,0,0.03)] !border !border-[#E6E7EF]"
            sx={{
                '&::before': {
                    display: 'none',
                },
            }}
        >
            <AccordionSummary
                expandIcon={<ExpandMoreIcon />}
                className="!text-sm !font-medium !text-[#292A33] yekanImp"
            >
                بازه قیمتی
            </AccordionSummary>

            <AccordionDetails className="space-y-4">
                <div className="px-1">
                    <Slider
                        value={[safeMin, safeMax]}
                        min={0}
                        max={safeMaxBound}
                        step={1000000}
                        onChange={handleSlider}
                        valueLabelDisplay="off"
                        sx={{
                            height: 8,
                            padding: '13px 0',
                            '& .MuiSlider-track': {
                                border: 'none',
                                backgroundColor: 'white',
                                height: 24,
                                boxShadow: '0px 4px 9.1px 0px #0000001A',
                            },
                            '& .MuiSlider-rail': {
                                borderRadius: 100,
                                opacity: 1,
                                height: 44,
                                backgroundColor: '#f3f3fc',
                            },
                            '& .MuiSlider-thumb': {
                                height: 24,
                                width: 24,
                                backgroundColor: '#F57313',
                                boxShadow: '0 2px 4px rgba(0,0,0,0.15)',
                                '&:hover': {
                                    boxShadow: '0 0 0 8px rgba(245,115,19,0.2)',
                                },
                            },
                        }}
                    />
                </div>

                <div className="flex flex-col justify-between items-center text-sm text-[#292A33] w-full">
                    <div className="border-b border-b-[#E6E7EF] py-2 w-full flex flex-row justify-between items-center">
                        <div className="text-xs text-[#6F7285] yekanImp">از</div>
                        <div className="font-[600] text-[#292A33] text-[14px] faNumImp">
                            {safeMin.toLocaleString('fa-IR')} <span className="text-[11px] font-[400] text-[#6F7285] yekanImp">تومان</span>
                        </div>
                    </div>
                    <div className="py-2 w-full flex flex-row justify-between items-center">
                        <div className="text-xs text-[#6F7285] yekanImp">تا</div>
                        <div className="font-[600] text-[#292A33] text-[14px] faNumImp">
                            {safeMax.toLocaleString('fa-IR')} <span className="text-[11px] font-[400] text-[#6F7285] yekanImp">تومان</span>
                        </div>
                    </div>
                </div>
            </AccordionDetails>
        </Accordion>
    );
};

export default PriceRangeSlider;
