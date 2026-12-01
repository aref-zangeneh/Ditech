import CustomButton from "../../common/CustomButton";


const CATEGORIES = [
    'پروژکتور اداری',
    'پروژکتور سالنی',
    'پروژکتور گیمینگ',
    'پروژکتور خانگی',
];

const CategoryTagsFilter = ({ selected = '', onChange }) => {
    const handleSelect = (tag) => {
        onChange(tag === selected ? '' : tag);
    };

    return (
        <div className="bg-white rounded-xl p-4 border border-gray-200 shadow-sm space-y-2">
            <h4 className="text-sm font-medium text-gray-800 mb-2">دسته‌بندی‌ها</h4>
            <div className="flex flex-wrap gap-2">
                {CATEGORIES.map((cat) => (
                    <CustomButton
                        key={cat}
                        className={selected === cat ? 'Mui-selected' : ''}
                        onClick={() => handleSelect(cat)}
                    >
                        {cat}
                    </CustomButton>
                ))}
            </div>
        </div>
    );
};

export default CategoryTagsFilter;
