'use client';

import { Dialog, DialogTitle, DialogContent, IconButton, Slide } from '@mui/material';
import CloseIcon from '@mui/icons-material/Close';
import { forwardRef } from 'react';
import { twMerge } from 'tailwind-merge';

const Transition = forwardRef(function Transition(props, ref) {
    return <Slide direction="up" ref={ref} {...props} />;
});

const CustomModal = ({
                         open,
                         onClose,
                         title,
                         children,
                         maxWidth = 'md',
                         showClose = true,
                         className = '',
                     }) => {
    return (
        <Dialog
            open={open}
            onClose={onClose}
            TransitionComponent={Transition}
            fullWidth
            maxWidth={maxWidth}
            keepMounted
            PaperProps={{
                className: twMerge(
                    'rounded-2xl p-4 bg-white',
                    'shadow-lg overflow-visible',
                    className
                ),
            }}
            BackdropProps={{
                className: 'bg-black/30 backdrop-blur-sm',
            }}
        >
            <div className="flex items-center justify-between pb-2 border-b border-gray-100">
                <DialogTitle className="text-gray-800 text-base font-semibold">
                    {title}
                </DialogTitle>
                {showClose && (
                    <IconButton
                        onClick={onClose}
                        className="!text-gray-500 hover:!text-gray-700"
                        size="small"
                    >
                        <CloseIcon />
                    </IconButton>
                )}
            </div>

            <DialogContent className="pt-4">
                {children}
            </DialogContent>
        </Dialog>
    );
};

export default CustomModal;
