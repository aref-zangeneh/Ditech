'use client';

import {
    Accordion,
    AccordionSummary,
    AccordionDetails,
    Slider,
    Typography,
    Divider,
} from '@mui/material';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';

const PriceRangeSlider = ({ min = 0, max = 80000000, onChange }) => {
    const handleSlider = (_, val) => {
        onChange({ min: val[0], max: val[1] });
    };

    return (
        <Accordion
            disableGutters
            elevation={0}
            square={false}
            className="!rounded-xl !bg-white !shadow-[0_4px_12px_rgba(0,0,0,0.03)] !border !border-gray-200"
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
                بازه قیمتی
            </AccordionSummary>

            <AccordionDetails className="space-y-4">
                <div className="px-1">
                    <Slider
                        value={[min, max]}
                        min={0}
                        max={80000000}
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
                                boxShadow: '0px 4px 9.1px 0px #0000001A'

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
                                backgroundColor: '#f97316',
                                boxShadow: '0 2px 4px rgba(0,0,0,0.15)',
                                '&:hover': {
                                    boxShadow: '0 0 0 8px rgba(249,115,22,0.2)',
                                },
                            },
                        }}
                    />
                </div>

                <div className="flex flex-col justify-between items-center text-sm text-gray-800 w-full">
                    <div className="text-end w-1/2 border-b border-b-gray-200 py-2 w-full flex flex-row justify-between">
                        <div className="text-xs text-gray-500 yekanImp">از</div>
                        <div className="font-bold text-gray-500 text-base faNumImp fonnt-light">
                            {min.toLocaleString()} <span className="text-xs yekanImp">تومان</span>
                        </div>
                    </div>
                    <div className="text-end w-1/2 text-gray-500 py-2 faNumImp w-full flex flex-row justify-between">
                        <div className="text-xs text-gray-500 yekanImp">تا</div>
                        <div className="font-bold text-gray-500 text-base faNumImp font-ligth">
                            {max.toLocaleString()} <span className="text-xs yekanImp">تومان</span>
                        </div>
                    </div>
                </div>
            </AccordionDetails>
        </Accordion>
    );
};

export default PriceRangeSlider;
