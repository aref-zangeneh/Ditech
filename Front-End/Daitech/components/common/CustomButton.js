
import { styled } from '@mui/material/styles';
import { Button } from '@mui/material';

const TagButton = styled(Button)(({ theme }) => ({
    borderRadius: '12px',
    fontSize: '13px',
    padding: '4px 12px',
    border: '1px solid #E6E7EF',
    color: '#4B5563',
    backgroundColor: '#F9FAFB',
    textTransform: 'none',
    fontWeight: 400,
    boxShadow: 'none',
    '&:hover': {
        backgroundColor: '#f3f4f6',
        borderColor: '#E6E7EF',
    },
    '&.Mui-selected': {
        backgroundColor: '#f97316',
        color: '#fff',
        borderColor: '#f97316',
    },
}));
export default TagButton;
