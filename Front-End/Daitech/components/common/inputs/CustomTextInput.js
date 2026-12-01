'use client';

import { TextField } from '@mui/material';
import { styled } from '@mui/material/styles';

const StyledTextField = styled(TextField)(({ theme }) => ({
    '& .MuiOutlinedInput-root': {
        backgroundColor: '#F5F5FC', // light gray background
        borderRadius: '8px',
        fontSize: '14px',
        paddingRight: '8px',
        paddingLeft: '8px',
        '& fieldset': {
            borderColor: '#E0E0E0', // light border
        },
        '&:hover fieldset': {
            borderColor: '#D0D0D0',
        },
        '&.Mui-focused fieldset': {
            borderColor: '#FFA500', // orange on focus
        },
        '& input': {
            direction: 'rtl', // for Persian layout
            textAlign: 'right',
        },
    },
    '& .MuiFormHelperText-root': {
        marginRight: 0,
        textAlign: 'right',
        fontSize: '12px',
    },
}));

const BaseInput = ({
                       value,
                       onChange,
                       placeholder,
                       type = 'text',
                       fullWidth = true,
                       size = 'small',
                       name,
                       onBlur,
                       error,
                       helperText,
                       ...rest
                   }) => {
    return (
        <StyledTextField
            value={value}
            onChange={onChange}
            onBlur={onBlur}
            placeholder={placeholder}
            type={type}
            size={size}
            name={name}
            error={!!error}
            helperText={helperText}
            variant="outlined"
            fullWidth={fullWidth}
            {...rest}
        />
    );
};

export default BaseInput;
