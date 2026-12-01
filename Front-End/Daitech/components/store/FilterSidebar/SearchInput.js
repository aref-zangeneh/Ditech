
import SearchIcon from '@mui/icons-material/Search';

const SearchInput = ({ value, onChange, placeholder = 'جستجو از میان نتایج...' }) => {
    return (
        <div className="relative w-full">
            <input
                type="text"
                value={value}
                onChange={onChange}
                placeholder={placeholder}
                className="w-full pr-10 pl-4 py-2 rounded-xl bg-[#F3F3FC] text-sm text-gray-700 placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-orange-400 transition"
            />
            <SearchIcon className="absolute right-3 top-1/2 transform -translate-y-1/2 text-gray-400" fontSize="small" />
        </div>
    );
};

export default SearchInput;
