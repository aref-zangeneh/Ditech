'use client'

import CategoryFilterAccordion from "./CategoryFilterAccordion";
import PriceRangeSlider from "./PriceRangeSlider";
import AvailabilityToggle from "./AvailabilityToggle";
import WarrantyToggle from "./WarrantyToggle";
import SearchInput from "./SearchInput.js";
import CategoryTagsFilter from "./CategoryTags";
import {useState} from "react";

const FilterSidebar = ({ filters, onFiltersChange }) => {
    const [selectedTag, setSelectedTag] = useState('');

    return (
        <div className="space-y-4">
            <SearchInput />

            <CategoryFilterAccordion
                selected={filters.category}
                onChange={(cat) =>
                    onFiltersChange({ ...filters, category: cat })
                }
            />

            <PriceRangeSlider
                min={filters.price?.min}
                max={filters.price?.max}
                onChange={(range) =>
                    onFiltersChange({ ...filters, price: range })
                }
            />
            <CategoryTagsFilter selected={selectedTag} onChange={setSelectedTag} />

            <AvailabilityToggle
                value={filters.inStock}
                onChange={(val) =>
                    onFiltersChange({ ...filters, inStock: val })
                }
            />

            <WarrantyToggle
                value={filters.hasWarranty}
                onChange={(val) =>
                    onFiltersChange({ ...filters, hasWarranty: val })
                }
            />
        </div>
    );
};

export default FilterSidebar;
