"use client";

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
  const selectedTag = filters.category?.length === 1 ? filters.category[0] : "";

  return (
    <div className="space-y-3.5 yekanImp">
      {/* Figma 457:1329 — Filter Sliders Icon + فیلترها + حذف همه */}
      <div className="flex items-center justify-between px-1 py-1">
        <div className="flex items-center gap-2">
          <svg
            width="18"
            height="18"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            strokeWidth="1.9"
            strokeLinecap="round"
            strokeLinejoin="round"
            className="text-[#292A33]"
          >
            <line x1="4" x2="4" y1="21" y2="14" />
            <line x1="4" x2="4" y1="10" y2="3" />
            <line x1="12" x2="12" y1="21" y2="12" />
            <line x1="12" x2="12" y1="8" y2="3" />
            <line x1="20" x2="20" y1="21" y2="16" />
            <line x1="20" x2="20" y1="12" y2="3" />
            <line x1="2" x2="6" y1="14" y2="14" />
            <line x1="10" x2="14" y1="8" y2="8" />
            <line x1="18" x2="22" y1="16" y2="16" />
          </svg>
          <span className="text-[15px] font-[600] text-[#292A33]">فیلترها</span>
        </div>
        {onResetAll && (
          <button
            type="button"
            onClick={onResetAll}
            disabled={!hasActiveFilters}
            className={`text-[12px] font-[500] transition-colors ${
              hasActiveFilters
                ? "text-[#F57313] hover:underline cursor-pointer"
                : "text-[#F57313]/50 cursor-default"
            }`}
          >
            حذف همه
          </button>
        )}
      </div>

      <SearchInput
        value={filters.search || ""}
        onChange={(e) => onFiltersChange({ ...filters, search: e.target.value })}
      />

      <CategoryFilterAccordion
        selected={filters.category}
        onChange={(cat) => onFiltersChange({ ...filters, category: cat })}
      />

      <CategoryTagsFilter
        selected={selectedTag}
        onChange={(tag) => onFiltersChange({ ...filters, category: tag ? [tag] : [] })}
      />

      <PriceRangeSlider
        min={filters.price?.min}
        max={filters.price?.max}
        maxBound={maxPriceBound}
        onChange={(range) => onFiltersChange({ ...filters, price: range })}
      />

      <AvailabilityToggle
        value={filters.inStock}
        onChange={(val) => onFiltersChange({ ...filters, inStock: val })}
      />

      <WarrantyToggle
        value={filters.hasWarranty}
        onChange={(val) => onFiltersChange({ ...filters, hasWarranty: val })}
      />

      <BrandFilterAccordion
        selected={filters.brand || []}
        onChange={(brands) => onFiltersChange({ ...filters, brand: brands })}
      />
    </div>
  );
};

export default FilterSidebar;
