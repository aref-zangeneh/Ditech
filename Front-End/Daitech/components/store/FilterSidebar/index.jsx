'use client'

import CategoryFilterAccordion from "./CategoryFilterAccordion";
import BrandFilterAccordion from "./BrandFilterAccordion";
import PriceRangeSlider from "./PriceRangeSlider";
import AvailabilityToggle from "./AvailabilityToggle";
import WarrantyToggle from "./WarrantyToggle";
import SearchInput from "./SearchInput.js";
import CategoryTagsFilter from "./CategoryTags";

const FilterSidebar = ({ filters, onFiltersChange }) => {
    const selectedTag = filters.category?.length === 1 ? filters.category[0] : '';

    return (
        <div className="space-y-4">
            <SearchInput
                value={filters.search || ''}
                onChange={(e) =>
                    onFiltersChange({ ...filters, search: e.target.value })
                }
            />

            <CategoryFilterAccordion
                selected={filters.category}
                onChange={(cat) =>
                    onFiltersChange({ ...filters, category: cat })
                }
            />

            <BrandFilterAccordion
                selected={filters.brand || []}
                onChange={(brands) =>
                    onFiltersChange({ ...filters, brand: brands })
                }
            />

            <PriceRangeSlider
                min={filters.price?.min}
                max={filters.price?.max}
                onChange={(range) =>
                    onFiltersChange({ ...filters, price: range })
                }
            />

            <CategoryTagsFilter
                selected={selectedTag}
                onChange={(tag) =>
                    onFiltersChange({ ...filters, category: tag ? [tag] : [] })
                }
            />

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
