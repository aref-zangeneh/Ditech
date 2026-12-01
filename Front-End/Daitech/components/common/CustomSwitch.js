
import { styled } from '@mui/material/styles';
import { Switch } from '@mui/material';

const CustomSwitch = styled(Switch)(({ theme }) => ({
    width: 39,
    height: 24,
    padding: 0,
    display: 'flex',
    '& .MuiSwitch-switchBase': {
        padding: 4,
        '&.Mui-checked': {
            transform: 'translateX(15px)',
            color: '#fff',
            '& + .MuiSwitch-track': {
                backgroundColor: '#f97316',
                opacity: 1,
            },
        },
    },
    '& .MuiSwitch-thumb': {
        boxShadow: 'none',
        width: 16,
        height: 16,
        borderRadius: 4,
    },
    '& .MuiSwitch-track': {
        borderRadius: 6,
        backgroundColor: '#f3f3fc',
        opacity: 1,
        transition: theme.transitions.create(['background-color'], {
            duration: 200,
        }),
    },
}));

export default CustomSwitch;
