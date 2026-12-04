'use client'

import CategoryFilterAccordion from "./CategoryFilterAccordion";
import BrandFilterAccordion from "./BrandFilterAccordion";
import PriceRangeSlider from "./PriceRangeSlider";
import AvailabilityToggle from "./AvailabilityToggle";
import WarrantyToggle from "./WarrantyToggle";
import SearchInput from "./SearchInput.js";
import CategoryTagsFilter from "./CategoryTags";

const FilterSidebar = ({
    filters,
    onFiltersChange,
    onResetAll,
    hasActiveFilters = false,
    maxPriceBound = 160000000,
}) => {
    const selectedTag = filters.category?.length === 1 ? filters.category[0] : '';

    return (
        <div className="space-y-4 yekanImp">
            {/* Figma 457:1329 — Filter Header + Reset All */}
            <div className="flex items-center justify-between px-1 py-1">
                <div className="flex items-center gap-2">
                    <span className="w-[10px] h-[10px] rounded-[3px] bg-[#F57313]" />
                    <span className="text-[16px] font-[600] text-[#292A33]">
                        فیلترها
                    </span>
                </div>
                {hasActiveFilters && onResetAll && (
                    <button
                        type="button"
                        onClick={onResetAll}
                        className="text-[12px] font-[500] text-[#F57313] hover:underline cursor-pointer"
                    >
                        حذف همه
                    </button>
                )}
            </div>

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
                maxBound={maxPriceBound}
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
