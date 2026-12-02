'use client';

import CustomButton from "../../common/CustomButton";
import { useCategories, flattenCategories } from "@/hooks/useCategories";

const CategoryTagsFilter = ({ selected = '', onChange }) => {
    const { data: categoryTree = [] } = useCategories();
    const categories = flattenCategories(categoryTree);

    const handleSelect = (tag) => {
        onChange(tag === selected ? '' : tag);
    };

    if (categories.length === 0) return null;

    return (
        <div className="bg-white rounded-xl p-4 border border-gray-200 shadow-sm space-y-2">
            <h4 className="text-sm font-medium text-gray-800 mb-2">دسته‌بندی‌ها</h4>
            <div className="flex flex-wrap gap-2">
                {categories.map((cat) => (
                    <CustomButton
                        key={cat.id}
                        className={selected === cat.name ? 'Mui-selected' : ''}
                        onClick={() => handleSelect(cat.name)}
                    >
                        {cat.name}
                    </CustomButton>
                ))}
            </div>
        </div>
    );
};

export default CategoryTagsFilter;
